
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace WindowsNotepadDiscovery.Win32;

public sealed record WindowInfo(
    nint Handle,
    uint ProcessId,
    string ProcessName,
    string? ExecutablePath,
    string Title,
    string ClassName,
    bool IsVisible,
    bool IsForeground
);

public static class WindowDiscovery
{
    public static IReadOnlyList<WindowInfo> FindNotepadWindows()
    {
        var windows = new List<WindowInfo>();
        nint foreground = NativeMethods.GetForegroundWindow();

        EnumWindowsProc callback = (handle, _) =>
        {
            NativeMethods.GetWindowThreadProcessId(handle, out uint processId);

            if (processId == 0)
                return true;

            try
            {
                using var process = Process.GetProcessById((int)processId);

                if (!process.ProcessName.Equals(
                    "Notepad",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                string? executablePath = null;

                try
                {
                    executablePath = process.MainModule?.FileName;
                }
                catch (Win32Exception)
                {
                    // La ruta puede no estar disponible.
                }
                catch (InvalidOperationException)
                {
                    // El proceso puede haber terminado.
                }

                int titleLength = NativeMethods.GetWindowTextLength(handle);
                var titleBuffer = new StringBuilder(Math.Max(titleLength + 1, 256));

                NativeMethods.GetWindowText(
                    handle,
                    titleBuffer,
                    titleBuffer.Capacity);

                var classBuffer = new StringBuilder(256);

                NativeMethods.GetClassName(
                    handle,
                    classBuffer,
                    classBuffer.Capacity);

                windows.Add(new WindowInfo(
                    handle,
                    processId,
                    process.ProcessName,
                    executablePath,
                    titleBuffer.ToString(),
                    classBuffer.ToString(),
                    NativeMethods.IsWindowVisible(handle),
                    handle == foreground
                ));
            }
            catch (ArgumentException)
            {
                // El proceso pudo terminar durante la enumeración.
            }
            catch (InvalidOperationException)
            {
                // El proceso dejó de estar disponible.
            }

            return true;
        };

        if (!NativeMethods.EnumWindows(callback, 0))
            throw new Win32Exception(Marshal.GetLastWin32Error());

        GC.KeepAlive(callback);

        return windows;
    }

    public static IReadOnlyList<WindowInfo> FindNotepadMainWindows()
    {
        return FindNotepadWindows()
            .Where(window =>
                window.IsVisible &&
                window.ClassName.Equals(
                    "Notepad",
                    StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    public static nint GetForegroundWindow()
    {
        return NativeMethods.GetForegroundWindow();
    }

    private delegate bool EnumWindowsProc(nint handle, nint lParam);

    private static class NativeMethods
    {
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(
            EnumWindowsProc callback,
            nint lParam);

        [DllImport("user32.dll")]
        public static extern nint GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(
            nint handle,
            out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextLength(nint handle);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(
            nint handle,
            StringBuilder text,
            int maxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(
            nint handle,
            StringBuilder className,
            int maxCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(nint handle);
    }
}
