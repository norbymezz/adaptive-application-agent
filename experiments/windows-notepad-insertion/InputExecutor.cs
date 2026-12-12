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

        int inputSize = Marshal.SizeOf<Native.INPUT>();
        int expectedInputSize = IntPtr.Size == 8 ? 40 : 28;
        if (inputSize != expectedInputSize)
        {
            diagnostics.Add($"Tamaño inesperado de INPUT: {inputSize}; esperado para esta arquitectura: {expectedInputSize}. Envío bloqueado.");
            return new InputExecutionResult { RequestedEventCount = eventCount, Diagnostics = diagnostics };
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
        int submissionError = Marshal.GetLastWin32Error();

        bool cleanupAttempted = false;
        int cleanupAccepted = 0;
        int cleanupError = 0;

        // If the accepted prefix ends after a key-down event, release only that key.
        // This is cleanup, not completion or retry of the text payload.
        if ((accepted % 2) == 1)
        {
            cleanupAttempted = true;
            char lastAcceptedCodeUnit = (char)inputs[(int)accepted - 1].Data.Keyboard.ScanCode;
            var keyUp = CreateInput(lastAcceptedCodeUnit, KeyEventUnicode | KeyEventKeyUp);
            uint cleanupResult = Native.SendInput(1, new[] { keyUp }, Marshal.SizeOf<Native.INPUT>());
            cleanupAccepted = (int)cleanupResult;
            cleanupError = Marshal.GetLastWin32Error();

            if (cleanupResult != 1)
                diagnostics.Add("No se pudo confirmar la liberación del último modificador Unicode sintético.");
        }

        return new InputExecutionResult
        {
            RequestedEventCount = eventCount,
            AcceptedEventCount = (int)accepted,
            SubmissionStarted = true,
            SubmissionCompleted = accepted == inputs.Length,
            NativeErrorCode = submissionError,
            SubmittedAt = DateTimeOffset.UtcNow,
            CleanupAttempted = cleanupAttempted,
            CleanupAccepted = cleanupAccepted,
            CleanupErrorCode = cleanupError,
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
            [FieldOffset(0)] public MOUSEINPUT Mouse;
            [FieldOffset(0)] public KEYBDINPUT Keyboard;
            [FieldOffset(0)] public HARDWAREINPUT Hardware;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct MOUSEINPUT
        {
            public int Dx;
            public int Dy;
            public uint MouseData;
            public uint Flags;
            public uint Time;
            public nuint ExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct HARDWAREINPUT
        {
            public uint Message;
            public ushort ParameterLow;
            public ushort ParameterHigh;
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
