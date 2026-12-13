using System.Runtime.InteropServices;

namespace WindowsNotepadInsertion;

public static class InputExecutor
{
    private const uint InputKeyboard = 1;
    private const uint KeyEventUnicode = 0x0004;
    private const uint KeyEventKeyUp = 0x0002;
    private const ushort VirtualKeyReturn = 0x0D;
    private static readonly int[] ModifierKeys = [0x10, 0x11, 0x12, 0x5B, 0x5C];

    public static InputExecutionResult SubmitUnicode(string text, bool captureEventTrace = false)
    {
        var diagnostics = new List<string>();

        // The current experiment maps isolated CR to Enter. LF is rejected so CRLF
        // cannot accidentally produce two Enter presses or an implicit conversion.
        if (text.Contains('\n'))
        {
            diagnostics.Add("El payload contiene LF; esta versión experimental solo admite CR aislado como salto de línea. Envío bloqueado.");
            return new InputExecutionResult
            {
                RequestedEventCount = checked(text.Length * 2),
                Diagnostics = diagnostics
            };
        }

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

        // Preserve each UTF-16 code unit. CR is represented by a physical Enter
        // key pair; printable characters and tabs retain Unicode keyboard events.
        foreach (char codeUnit in text)
        {
            if (codeUnit == '\r')
            {
                inputs[index++] = CreateVirtualKeyInput(VirtualKeyReturn, KeyEventNone);
                inputs[index++] = CreateVirtualKeyInput(VirtualKeyReturn, KeyEventKeyUp);
            }
            else
            {
                inputs[index++] = CreateUnicodeInput(codeUnit, KeyEventUnicode);
                inputs[index++] = CreateUnicodeInput(codeUnit, KeyEventUnicode | KeyEventKeyUp);
            }
        }

        // Preserve the exact native event representation for diagnostic reports.
        var eventTrace = captureEventTrace
            ? inputs.Select((input, eventIndex) =>
            {
                Native.KEYBDINPUT keyboard = input.Data.Keyboard;
                return $"[{eventIndex}] Type={input.Type} VK=0x{keyboard.VirtualKey:X4} ScanCode=0x{keyboard.ScanCode:X4} Flags=0x{keyboard.Flags:X8}";
            }).ToList()
            : new List<string>();

        uint accepted = Native.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Native.INPUT>());
        int submissionError = Marshal.GetLastWin32Error();

        bool cleanupAttempted = false;
        int cleanupAccepted = 0;
        int cleanupError = 0;

        // If the accepted prefix ends after a key-down event, release that exact
        // key using the same input mode (Unicode or virtual key); never resend text.
        if ((accepted % 2) == 1)
        {
            cleanupAttempted = true;
            Native.INPUT cleanupInput = inputs[(int)accepted - 1];
            Native.KEYBDINPUT keyboard = cleanupInput.Data.Keyboard;
            keyboard.Flags |= KeyEventKeyUp;
            cleanupInput.Data.Keyboard = keyboard;

            uint cleanupResult = Native.SendInput(1, new[] { cleanupInput }, Marshal.SizeOf<Native.INPUT>());
            cleanupAccepted = (int)cleanupResult;
            cleanupError = Marshal.GetLastWin32Error();

            if (cleanupResult != 1)
                diagnostics.Add("No se pudo confirmar la liberación de la última tecla sintética aceptada.");
        }

        if (text.Contains('\r'))
            diagnostics.Add("Mapeo aplicado: CR aislado → VK_RETURN (key-down/key-up).");
        if (text.Any(codeUnit => codeUnit != '\r'))
            diagnostics.Add("Los demás caracteres se enviaron mediante KEYEVENTF_UNICODE.");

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
            Diagnostics = diagnostics,
            EventTrace = eventTrace
        };
    }

    private const uint KeyEventNone = 0;

    private static Native.INPUT CreateUnicodeInput(char character, uint flags) => new()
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

    private static Native.INPUT CreateVirtualKeyInput(ushort virtualKey, uint flags) => new()
    {
        Type = InputKeyboard,
        Data = new Native.InputUnion
        {
            Keyboard = new Native.KEYBDINPUT
            {
                VirtualKey = virtualKey,
                ScanCode = 0,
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
