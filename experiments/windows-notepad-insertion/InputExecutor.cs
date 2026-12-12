using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WindowsNotepadInsertion;

public static class InputExecutor
{
    private const uint InputKeyboard = 1;
    private const uint KeyEventUnicode = 0x0004;
    private const uint KeyEventKeyUp = 0x0002;
    private static readonly int[] ModifierKeys = [0x10, 0x11, 0x12, 0x5B, 0x5C];

    public static InputExecutionResult SubmitUnicode(string text)
    {
        var diagnostics = new List<string>();
        foreach (int key in ModifierKeys)
        {
            if ((Native.GetAsyncKeyState(key) & 0x8000) != 0)
                diagnostics.Add($"Tecla modificadora mantenida (VK=0x{key:X2}); envío bloqueado.");
        }

        int eventCount = checked(text.Length * 2);
        if (diagnostics.Count > 0)
        {
            return new InputExecutionResult
            {
                RequestedEventCount = eventCount,
                Diagnostics = diagnostics
            };
        }

        var inputs = new Native.INPUT[eventCount];
        int index = 0;

        // Send each UTF-16 code unit as a Unicode down/up pair. Surrogate pairs remain ordered.
        foreach (char codeUnit in text)
        {
            inputs[index++] = CreateInput(codeUnit, KeyEventUnicode);
            inputs[index++] = CreateInput(codeUnit, KeyEventUnicode | KeyEventKeyUp);
        }

        uint accepted = Native.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Native.INPUT>());
        int error = Marshal.GetLastWin32Error();

        return new InputExecutionResult
        {
            RequestedEventCount = eventCount,
            AcceptedEventCount = (int)accepted,
            SubmissionStarted = true,
            SubmissionCompleted = accepted == inputs.Length,
            NativeErrorCode = error,
            SubmittedAt = DateTimeOffset.UtcNow,
            Diagnostics = diagnostics
        };
    }

    private static Native.INPUT CreateInput(char character, uint flags) => new()
    {
        Type = InputKeyboard,
        Data = new Native.InputUnion
        {
            Keyboard = new Native.KEYBDINPUT
            {
                VirtualKey = 0,
                ScanCode = character,
                Flags = flags,
                Time = 0,
                ExtraInfo = 0
            }
        }
    };

    private static class Native
    {
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern uint SendInput(uint count, INPUT[] inputs, int size);

        [DllImport("user32.dll")]
        internal static extern short GetAsyncKeyState(int virtualKey);

        [StructLayout(LayoutKind.Sequential)]
        internal struct INPUT
        {
            public uint Type;
            public InputUnion Data;
        }

        [StructLayout(LayoutKind.Explicit)]
        internal struct InputUnion
        {
            [FieldOffset(0)] public KEYBDINPUT Keyboard;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct KEYBDINPUT
        {
            public ushort VirtualKey;
            public ushort ScanCode;
            public uint Flags;
            public uint Time;
            public nuint ExtraInfo;
        }
    }
}
