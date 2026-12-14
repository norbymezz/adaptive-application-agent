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

        string summaryPath = Path.Combine(outputDirectory, "selection-summary.json");
        using (JsonDocument currentDocument = JsonDocument.Parse(File.ReadAllText(jsonPath)))
        {
            object summary = BuildSelectionSummary(currentDocument.RootElement);
            File.WriteAllText(summaryPath,
                JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true }),
                new UTF8Encoding(false));
        }

        string? previousReportPath = FindPreviousReport(
            Path.GetDirectoryName(outputDirectory)!, runId);
        string? comparisonPath = null;
        if (previousReportPath is not null)
        {
            using JsonDocument previousDocument = JsonDocument.Parse(File.ReadAllText(previousReportPath));
            using JsonDocument currentDocument = JsonDocument.Parse(File.ReadAllText(jsonPath));
            object comparison = BuildSelectionComparison(
                previousDocument.RootElement, currentDocument.RootElement);
            comparisonPath = Path.Combine(outputDirectory, "selection-comparison.json");
            File.WriteAllText(comparisonPath,
                JsonSerializer.Serialize(comparison, new JsonSerializerOptions { WriteIndented = true }),
                new UTF8Encoding(false));
        }

        Console.WriteLine("WINDOWS POWERPOINT UI AUTOMATION DISCOVERY");
        Console.WriteLine($"Estado: {report["status"]}");
        Console.WriteLine($"Ventanas encontradas: {report.GetValueOrDefault("window_count") ?? 0}");
        Console.WriteLine($"Informe completo: {jsonPath}");
        Console.WriteLine($"Resumen de selección: {summaryPath}");
        if (comparisonPath is not null)
            Console.WriteLine($"Comparación con ejecución anterior: {comparisonPath}");
        Console.WriteLine("No se ejecutaron patrones UIA que modifiquen el estado ni se envió entrada.");
        return Equals(report["status"], "inspection_failed") ? 1 : 0;
    }

    private static string? FindPreviousReport(string parentDirectory, string currentRunId)
    {
        return Directory.GetDirectories(parentDirectory)
            .Select(Path.GetFileName)
            .Where(name => name is not null && string.CompareOrdinal(name, currentRunId) < 0)
            .OrderByDescending(name => name, StringComparer.Ordinal)
            .Select(name => Path.Combine(parentDirectory, name!, "inspection.json"))
            .FirstOrDefault(File.Exists);
    }

    private static object BuildSelectionSummary(JsonElement report)
    {
        var selected = new List<Dictionary<string, object?>>();
        var containers = new List<Dictionary<string, object?>>();
        var focused = new List<Dictionary<string, object?>>();
        var errors = new List<Dictionary<string, object?>>();

        if (report.TryGetProperty("windows", out JsonElement windows))
        {
            foreach (JsonElement window in windows.EnumerateArray())
            {
                string hwnd = GetString(window, "hwnd") ?? "";
                string title = GetString(window, "title") ?? "";
                if (!window.TryGetProperty("views", out JsonElement views)) continue;

                foreach (JsonProperty view in views.EnumerateObject())
                {
                    if (!view.Value.TryGetProperty("nodes", out JsonElement nodes)) continue;
                    int index = 0;
                    foreach (JsonElement node in nodes.EnumerateArray())
                        CollectSelection(node, hwnd, title, view.Name, (index++).ToString(),
                            selected, containers, focused, errors);
                }
            }
        }

        return new
        {
            run_id = GetString(report, "run_id"),
            status = GetString(report, "status"),
            window_count = report.TryGetProperty("window_count", out JsonElement count) ? count.GetInt32() : 0,
            selected_elements = selected,
            selection_containers = containers,
            focused_elements = focused,
            property_errors = errors
        };
    }

    private static void CollectSelection(
        JsonElement node, string hwnd, string windowTitle, string view, string path,
        List<Dictionary<string, object?>> selected,
        List<Dictionary<string, object?>> containers,
        List<Dictionary<string, object?>> focused,
        List<Dictionary<string, object?>> errors)
    {
        if (node.TryGetProperty("element", out JsonElement element))
        {
            var identity = new Dictionary<string, object?>
            {
                ["window_hwnd"] = hwnd,
                ["window_title"] = windowTitle,
                ["view"] = view,
                ["path"] = path,
                ["name"] = GetString(element, "name"),
                ["automation_id"] = GetString(element, "automation_id"),
                ["control_type"] = GetString(element, "control_type"),
                ["class_name"] = GetString(element, "class_name"),
                ["process_id"] = GetInt(element, "process_id")
            };

            if (IsTrue(element, "has_keyboard_focus"))
                focused.Add(new Dictionary<string, object?>(identity));

            if (element.TryGetProperty("selection_item_state", out JsonElement itemState) &&
                IsTrue(itemState, "is_selected"))
                selected.Add(new Dictionary<string, object?>(identity));

            if (element.TryGetProperty("selection_container_state", out JsonElement containerState) &&
                containerState.ValueKind == JsonValueKind.Object &&
                containerState.TryGetProperty("supported", out JsonElement supported) &&
                supported.ValueKind == JsonValueKind.True)
            {
                int selectedCount = containerState.TryGetProperty("selected_items", out JsonElement items) &&
                    items.ValueKind == JsonValueKind.Array ? items.GetArrayLength() : 0;
                if (selectedCount > 0)
                {
                    var entry = new Dictionary<string, object?>(identity)
                    {
                        ["selected_item_count"] = selectedCount,
                        ["selected_items"] = items.EnumerateArray()
                            .Select(item => JsonSerializer.Deserialize<object>(item.GetRawText()))
                            .ToArray()
                    };
                    containers.Add(entry);
                }
            }

            CollectPropertyErrors(element, identity, errors);
        }

        if (node.TryGetProperty("children", out JsonElement children) &&
            children.ValueKind == JsonValueKind.Array)
        {
            int index = 0;
            foreach (JsonElement child in children.EnumerateArray())
                CollectSelection(child, hwnd, windowTitle, view, $"{path}/{index++}",
                    selected, containers, focused, errors);
        }
    }

    private static void CollectPropertyErrors(
        JsonElement element, Dictionary<string, object?> identity,
        List<Dictionary<string, object?>> errors)
    {
        ScanErrors(element, "", identity, errors);
    }

    private static void ScanErrors(
        JsonElement value, string propertyPath,
        Dictionary<string, object?> identity,
        List<Dictionary<string, object?>> errors)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            if (value.TryGetProperty("unavailable", out JsonElement unavailable) &&
                unavailable.ValueKind == JsonValueKind.True)
            {
                var entry = new Dictionary<string, object?>(identity)
                {
                    ["property"] = propertyPath,
                    ["error"] = GetString(value, "error")
                };
                errors.Add(entry);
                return;
            }

            foreach (JsonProperty property in value.EnumerateObject())
                ScanErrors(property.Value,
                    string.IsNullOrEmpty(propertyPath) ? property.Name : $"{propertyPath}.{property.Name}",
                    identity, errors);
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            int index = 0;
            foreach (JsonElement item in value.EnumerateArray())
                ScanErrors(item, $"{propertyPath}[{index++}]", identity, errors);
        }
    }

    private static object BuildSelectionComparison(JsonElement previous, JsonElement current)
    {
        using JsonDocument previousSummary = JsonDocument.Parse(
            JsonSerializer.Serialize(BuildSelectionSummary(previous)));
        using JsonDocument currentSummary = JsonDocument.Parse(
            JsonSerializer.Serialize(BuildSelectionSummary(current)));

        var categories = new[] { "selected_elements", "selection_containers", "focused_elements" };
        var differences = new Dictionary<string, object>();
        foreach (string category in categories)
        {
            var before = ReadIdentitySet(previousSummary.RootElement, category);
            var after = ReadIdentitySet(currentSummary.RootElement, category);
            differences[category] = new
            {
                added = after.Except(before).OrderBy(x => x).ToArray(),
                removed = before.Except(after).OrderBy(x => x).ToArray(),
                unchanged_count = before.Intersect(after).Count()
            };
        }

        return new
        {
            previous_run_id = GetString(previous, "run_id"),
            current_run_id = GetString(current, "run_id"),
            previous_status = GetString(previous, "status"),
            current_status = GetString(current, "status"),
            differences
        };
    }

    private static HashSet<string> ReadIdentitySet(JsonElement summary, string property)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        if (!summary.TryGetProperty(property, out JsonElement items) ||
            items.ValueKind != JsonValueKind.Array) return result;

        foreach (JsonElement item in items.EnumerateArray())
        {
            string identity = string.Join("|", new[]
            {
                GetString(item, "window_hwnd"), GetString(item, "view"),
                GetString(item, "path"), GetString(item, "automation_id"),
                GetString(item, "control_type"), GetString(item, "name")
            });
            result.Add(identity);
        }
        return result;
    }

    private static string? GetString(JsonElement element, string property) =>
        element.TryGetProperty(property, out JsonElement value) &&
        value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int? GetInt(JsonElement element, string property) =>
        element.TryGetProperty(property, out JsonElement value) &&
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number)
            ? number : null;

    private static bool IsTrue(JsonElement element, string property) =>
        element.TryGetProperty(property, out JsonElement value) &&
        value.ValueKind == JsonValueKind.True;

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
