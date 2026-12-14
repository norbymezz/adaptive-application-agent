using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows.Automation;

internal static class Program
{
    private const int DefaultMaxDepth = 14;
    private const int DefaultMaxNodesPerView = 12000;

    private static readonly string[] ViewNames =
        ["ControlView", "ContentView", "RawView"];

    private static int Main(string[] args)
    {
        int maxDepth = ReadLimit(args, "--max-depth", DefaultMaxDepth);
        int maxNodes = ReadLimit(args, "--max-nodes", DefaultMaxNodesPerView);
        string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        string outputDirectory = Path.Combine(
            Environment.CurrentDirectory, "artifacts",
            "powerpoint-uia-discovery", runId);
        Directory.CreateDirectory(outputDirectory);

        var report = new Dictionary<string, object?>
        {
            ["experiment"] = "Windows PowerPoint UI Automation discovery",
            ["run_id"] = runId,
            ["started_at"] = DateTimeOffset.Now,
            ["scope"] = "Passive UIA inspection; supported patterns are listed but never invoked",
            ["limits"] = new { max_depth = maxDepth, max_nodes_per_view = maxNodes }
        };

        try
        {
            Process[] processes = Process.GetProcessesByName("POWERPNT");
            var processIds = processes.Select(p => p.Id).ToHashSet();
            report["powerpoint_processes"] = processes.Select(p => new
            {
                process_id = p.Id,
                process_name = Safe(() => p.ProcessName),
                main_window_handle = Safe(() => p.MainWindowHandle.ToInt64().ToString("X"))
            }).ToArray();

            var windows = EnumerateWindows(processIds);
            report["window_count"] = windows.Count;
            report["windows"] = windows.Select(window =>
                InspectWindow(window, maxDepth, maxNodes)).ToArray();
            report["status"] = processes.Length == 0
                ? "no_powerpoint_process_found"
                : windows.Count == 0
                    ? "process_found_but_no_top_level_windows_found"
                    : "completed_with_property_level_errors_recorded";
            report["finished_at"] = DateTimeOffset.Now;
        }
        catch (Exception ex)
        {
            report["status"] = "inspection_failed";
            report["fatal_error"] = Error(ex);
            report["finished_at"] = DateTimeOffset.Now;
        }

        string jsonPath = Path.Combine(outputDirectory, "inspection.json");
        File.WriteAllText(jsonPath,
            JsonSerializer.Serialize(report, new JsonSerializerOptions
            {
                WriteIndented = true
            }),
            new UTF8Encoding(false));

        Console.WriteLine("WINDOWS POWERPOINT UI AUTOMATION DISCOVERY");
        Console.WriteLine($"Estado: {report["status"]}");
        Console.WriteLine($"Ventanas encontradas: {report.GetValueOrDefault("window_count") ?? 0}");
        Console.WriteLine($"Informe: {jsonPath}");
        Console.WriteLine("No se ejecutaron patrones UIA que modifiquen el estado ni se envió entrada.");
        return Equals(report["status"], "inspection_failed") ? 1 : 0;
    }

    private static int ReadLimit(string[] args, string name, int fallback)
    {
        int index = Array.IndexOf(args, name);
        if (index < 0) return fallback;
        if (index + 1 >= args.Length ||
            !int.TryParse(args[index + 1], out int value) || value < 1)
            throw new ArgumentException($"Invalid value for {name}.");
        return value;
    }

    private static List<WindowInfo> EnumerateWindows(HashSet<int> processIds)
    {
        var windows = new List<WindowInfo>();
        EnumWindows((handle, _) =>
        {
            GetWindowThreadProcessId(handle, out uint processId);
            if (processIds.Contains(unchecked((int)processId)))
            {
                int length = GetWindowTextLength(handle);
                var title = new StringBuilder(Math.Max(length + 1, 2));
                GetWindowText(handle, title, title.Capacity);
                windows.Add(new WindowInfo(
                    handle,
                    unchecked((int)processId),
                    title.ToString(),
                    IsWindowVisible(handle)));
            }
            return true;
        }, IntPtr.Zero);
        return windows;
    }

    private static object InspectWindow(WindowInfo window, int maxDepth, int maxNodes)
    {
        var result = new Dictionary<string, object?>
        {
            ["hwnd"] = $"0x{window.Handle.ToInt64():X}",
            ["process_id"] = window.ProcessId,
            ["title"] = window.Title,
            ["is_visible"] = window.IsVisible
        };

        try
        {
            AutomationElement root = AutomationElement.FromHandle(window.Handle);
            result["uia_root"] = InspectElement(root);
            var views = new Dictionary<string, object?>();

            foreach (string viewName in ViewNames)
            {
                TreeWalker walker = viewName switch
                {
                    "ControlView" => TreeWalker.ControlViewWalker,
                    "ContentView" => TreeWalker.ContentViewWalker,
                    _ => TreeWalker.RawViewWalker
                };

                var state = new TraversalState(maxDepth, maxNodes);
                var tree = new List<object?>();
                try
                {
                    AutomationElement? first = walker.GetFirstChild(root);
                    while (first is not null && state.Count < maxNodes)
                    {
                        tree.Add(Walk(first, walker, 1, state));
                        first = walker.GetNextSibling(first);
                    }
                    if (first is not null) state.Truncated = true;
                }
                catch (Exception ex)
                {
                    state.Errors.Add(Error(ex));
                }

                views[viewName] = new
                {
                    nodes = tree,
                    node_count = state.Count,
                    truncated = state.Truncated,
                    traversal_errors = state.Errors
                };
            }

            result["views"] = views;
        }
        catch (Exception ex)
        {
            result["uia_error"] = Error(ex);
        }

        return result;
    }

    private static object Walk(
        AutomationElement element,
        TreeWalker walker,
        int depth,
        TraversalState state)
    {
        state.Count++;
        var node = new Dictionary<string, object?>
        {
            ["depth"] = depth,
            ["element"] = InspectElement(element)
        };

        if (depth >= state.MaxDepth)
        {
            try
            {
                if (walker.GetFirstChild(element) is not null)
                {
                    node["children_omitted"] = "maximum_depth_reached";
                    state.Truncated = true;
                }
                else
                {
                    node["children"] = new List<object?>();
                }
            }
            catch (Exception ex)
            {
                state.Errors.Add($"depth {depth}: {Error(ex)}");
            }
            return node;
        }

        var children = new List<object?>();
        try
        {
            AutomationElement? child = walker.GetFirstChild(element);
            while (child is not null)
            {
                if (state.Count >= state.MaxNodes)
                {
                    state.Truncated = true;
                    break;
                }

                children.Add(Walk(child, walker, depth + 1, state));
                child = walker.GetNextSibling(child);
            }
        }
        catch (Exception ex)
        {
            state.Errors.Add($"depth {depth}: {Error(ex)}");
        }

        node["children"] = children;
        return node;
    }

    private static Dictionary<string, object?> InspectElement(AutomationElement element)
    {
        var properties = new Dictionary<string, object?>
        {
            ["name"] = Read(() => element.Current.Name),
            ["automation_id"] = Read(() => element.Current.AutomationId),
            ["control_type"] = Read(() => element.Current.ControlType.ProgrammaticName),
            ["class_name"] = Read(() => element.Current.ClassName),
            ["bounding_rectangle"] = Read(() =>
            {
                var r = element.Current.BoundingRectangle;
                bool isFinite = double.IsFinite(r.X) &&
                    double.IsFinite(r.Y) &&
                    double.IsFinite(r.Width) &&
                    double.IsFinite(r.Height);

                return new
                {
                    x = FiniteOrNull(r.X),
                    y = FiniteOrNull(r.Y),
                    width = FiniteOrNull(r.Width),
                    height = FiniteOrNull(r.Height),
                    is_finite = isFinite
                };
            }),
            ["is_enabled"] = Read(() => element.Current.IsEnabled),
            ["is_offscreen"] = Read(() => element.Current.IsOffscreen),
            ["has_keyboard_focus"] = Read(() => element.Current.HasKeyboardFocus),
            ["is_keyboard_focusable"] = Read(() => element.Current.IsKeyboardFocusable),
            ["framework_id"] = Read(() => element.Current.FrameworkId),
            ["process_id"] = Read(() => element.Current.ProcessId),
            ["native_window_handle"] = Read(() =>
                $"0x{element.Current.NativeWindowHandle:X}")
        };

        properties["supported_patterns"] = Read(() =>
            element.GetSupportedPatterns()
                .Select(pattern => pattern.ProgrammaticName)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray());

        properties["selection_item_state"] = Read(() => ReadSelectionItemState(element));
        properties["selection_container_state"] = Read(() => ReadSelectionContainerState(element));

        return properties;
    }

    private static object ReadSelectionItemState(AutomationElement element)
    {
        if (!element.TryGetCurrentPattern(
                SelectionItemPattern.Pattern, out object patternObject))
            return new { supported = false };

        var pattern = (SelectionItemPattern)patternObject;
        return new
        {
            supported = true,
            is_selected = Read(() => pattern.Current.IsSelected),
            selection_container = Read(() =>
                pattern.Current.SelectionContainer is AutomationElement container
                    ? DescribeElement(container)
                    : null)
        };
    }

    private static object ReadSelectionContainerState(AutomationElement element)
    {
        if (!element.TryGetCurrentPattern(
                SelectionPattern.Pattern, out object patternObject))
            return new { supported = false };

        var pattern = (SelectionPattern)patternObject;
        return new
        {
            supported = true,
            can_select_multiple = Read(() => pattern.Current.CanSelectMultiple),
            is_selection_required = Read(() => pattern.Current.IsSelectionRequired),
            selected_items = Read(() => pattern.Current.GetSelection()
                .Select(DescribeElement)
                .ToArray())
        };
    }

    private static object DescribeElement(AutomationElement element) => new
    {
        name = Read(() => element.Current.Name),
        automation_id = Read(() => element.Current.AutomationId),
        control_type = Read(() => element.Current.ControlType.ProgrammaticName),
        class_name = Read(() => element.Current.ClassName),
        process_id = Read(() => element.Current.ProcessId),
        native_window_handle = Read(() =>
            $"0x{element.Current.NativeWindowHandle:X}")
    };

    private static double? FiniteOrNull(double value) =>
        double.IsFinite(value) ? value : null;

    private static object? Read<T>(Func<T> read)
    {
        try { return read(); }
        catch (Exception ex)
        {
            return new { unavailable = true, error = Error(ex) };
        }
    }

    private static object? Safe<T>(Func<T> read)
    {
        try { return read(); }
        catch (Exception ex) { return $"unavailable: {Error(ex)}"; }
    }

    private static string Error(Exception ex)
    {
        Exception actual = ex is TargetInvocationException &&
            ex.InnerException is not null ? ex.InnerException : ex;
        return $"{actual.GetType().Name}: {actual.Message}";
    }

    private sealed record WindowInfo(
        IntPtr Handle, int ProcessId, string Title, bool IsVisible);

    private sealed class TraversalState(int maxDepth, int maxNodes)
    {
        public int MaxDepth { get; } = maxDepth;
        public int MaxNodes { get; } = maxNodes;
        public int Count { get; set; }
        public bool Truncated { get; set; }
        public List<string> Errors { get; } = [];
    }

    private delegate bool EnumWindowsCallback(IntPtr handle, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetWindowThreadProcessId(IntPtr handle, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetWindowText(IntPtr handle, StringBuilder text, int maxCount);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowTextLength(IntPtr handle);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr handle);
}
