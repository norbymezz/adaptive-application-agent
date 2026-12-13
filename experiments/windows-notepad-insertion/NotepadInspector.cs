using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Automation;
using System.Windows.Automation.Text;

namespace WindowsNotepadInsertion;

public sealed record NotepadWindow(nint Handle, int ProcessId, string Executable, string Title);

public static class NotepadInspector
{
    public static IReadOnlyList<NotepadWindow> FindWindows()
    {
        var found = new List<NotepadWindow>();
        nint foreground = Native.GetForegroundWindow();

        EnumWindowsCallback callback = (handle, _) =>
        {
            if (!Native.IsWindowVisible(handle)) return true;
            Native.GetWindowThreadProcessId(handle, out uint pid);
            if (pid == 0) return true;

            try
            {
                using Process process = Process.GetProcessById((int)pid);
                if (!string.Equals(process.ProcessName, "Notepad", StringComparison.OrdinalIgnoreCase))
                    return true;

                var className = new StringBuilder(256);
                Native.GetClassName(handle, className, className.Capacity);
                if (!string.Equals(className.ToString(), "Notepad", StringComparison.OrdinalIgnoreCase))
                    return true;

                string executable;
                try { executable = process.MainModule?.FileName ?? process.ProcessName; }
                catch (System.ComponentModel.Win32Exception) { executable = process.ProcessName; }

                int length = Native.GetWindowTextLength(handle);
                var title = new StringBuilder(Math.Max(length + 1, 256));
                Native.GetWindowText(handle, title, title.Capacity);
                found.Add(new NotepadWindow(handle, (int)pid, executable, title.ToString()));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                // A process may exit while the top-level windows are being enumerated.
            }
            return true;
        };

        if (!Native.EnumWindows(callback, 0))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        GC.KeepAlive(callback);

        return found.OrderByDescending(window => window.Handle == foreground).ToArray();
    }

    public static DocumentSnapshot Observe(NotepadWindow window)
    {
        var snapshot = new DocumentSnapshot { ObservedAt = DateTimeOffset.UtcNow };

        try
        {
            AutomationElement root = AutomationElement.FromHandle(window.Handle)
                ?? throw new InvalidOperationException("No se obtuvo el elemento UIA de la ventana.");

            var documents = root.FindAll(
                TreeScope.Descendants,
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Document));

            if (documents.Count != 1)
                throw new InvalidOperationException(
                    $"Se esperó un único editor/documento UIA; se encontraron {documents.Count}. " +
                    "La identidad del documento activo no es inequívoca.");

            AutomationElement editor = documents[0];
            if (!editor.TryGetCurrentPattern(TextPattern.Pattern, out object textPatternObject))
                throw new InvalidOperationException("El elemento Document no expone TextPattern.");

            var textPattern = (TextPattern)textPatternObject;
            string documentText = textPattern.DocumentRange.GetText(-1);

            string runtimeIdentity = RuntimeId(editor);
            string documentName = editor.Current.Name ?? "";
            int? selectionCount = null;
            int? selectionStart = null;
            int? selectionEnd = null;
            bool? selectionDegenerate = null;
            int? caretOffset = null;
            var errors = new List<string>();

            try
            {
                TextPatternRange[] selections = textPattern.GetSelection();
                selectionCount = selections.Length;
                if (selections.Length == 1)
                {
                    var range = selections[0];
                    selectionStart = range.CompareEndpoints(
                        TextPatternRangeEndpoint.Start,
                        textPattern.DocumentRange,
                        TextPatternRangeEndpoint.Start);
                    selectionEnd = range.CompareEndpoints(
                        TextPatternRangeEndpoint.End,
                        textPattern.DocumentRange,
                        TextPatternRangeEndpoint.Start);
                    int endpoints = range.CompareEndpoints(
                        TextPatternRangeEndpoint.Start,
                        range,
                        TextPatternRangeEndpoint.End);
                    selectionDegenerate = endpoints == 0;
                    if (selectionDegenerate == true && selectionStart == selectionEnd)
                        caretOffset = selectionStart;
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Selection: {ex.GetType().Name}: {ex.Message}");
            }

            bool? editable = null;
            try
            {
                if (editor.TryGetCurrentPattern(ValuePattern.Pattern, out object valuePatternObject))
                {
                    bool readOnly = ((ValuePattern)valuePatternObject).Current.IsReadOnly;
                    editable = editor.Current.IsEnabled && editor.Current.IsKeyboardFocusable && !readOnly;
                }
                else
                {
                    errors.Add("ValuePattern no disponible; editabilidad desconocida.");
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Editability: {ex.GetType().Name}: {ex.Message}");
            }

            if (caretOffset.HasValue && (caretOffset.Value < 0 || caretOffset.Value > documentText.Length))
            {
                errors.Add($"CaretOffset UIA fuera del documento: {caretOffset.Value}.");
                caretOffset = null;
            }

            bool foreground = Native.GetForegroundWindow() == window.Handle;
            bool? editorFocused = null;
            try { editorFocused = IsEditorOrDescendantFocused(editor, window.ProcessId); }
            catch (Exception ex) { errors.Add($"Focus: {ex.GetType().Name}: {ex.Message}"); }

            return new DocumentSnapshot
            {
                Target = new TargetIdentity(
                    window.ProcessId, window.Executable, window.Handle.ToInt64(),
                    runtimeIdentity, documentName),
                ObservedAt = DateTimeOffset.UtcNow,
                DocumentText = documentText,
                Utf16Length = documentText.Length,
                SelectionRangeCount = selectionCount,
                SelectionStart = selectionStart,
                SelectionEnd = selectionEnd,
                SelectionIsDegenerate = selectionDegenerate,
                CaretOffset = caretOffset,
                IsEditable = editable,
                IsForegroundWindow = foreground,
                IsEditorFocused = editorFocused,
                ObservationErrors = errors
            };
        }
        catch (Exception ex)
        {
            snapshot.ObservationErrors.Add($"{ex.GetType().Name}: {ex.Message}");
            return snapshot;
        }
    }

    private static bool IsEditorOrDescendantFocused(AutomationElement editor, int processId)
    {
        AutomationElement? focused = AutomationElement.FocusedElement;
        if (focused is null || focused.Current.ProcessId != processId) return false;

        string editorId = RuntimeId(editor);
        AutomationElement? current = focused;
        var walker = TreeWalker.RawViewWalker;

        for (int depth = 0; current is not null && depth < 32; depth++)
        {
            if (RuntimeId(current) == editorId) return true;
            current = walker.GetParent(current);
        }
        return false;
    }

    private static string RuntimeId(AutomationElement element) =>
        string.Join(".", element.GetRuntimeId());

    private delegate bool EnumWindowsCallback(nint handle, nint parameter);

    private static class Native
    {
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool EnumWindows(EnumWindowsCallback callback, nint parameter);
        [DllImport("user32.dll")]
        internal static extern nint GetForegroundWindow();
        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(nint handle, out uint processId);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsWindowVisible(nint handle);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowTextLength(nint handle);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowText(nint handle, StringBuilder text, int maxCount);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetClassName(nint handle, StringBuilder className, int maxCount);
    }
}
