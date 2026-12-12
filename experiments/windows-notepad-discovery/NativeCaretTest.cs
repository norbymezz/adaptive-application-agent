
using System;
using System.Runtime.InteropServices;

internal static class NativeCaretTest
{
    private const int DocumentControlType = 50030;
    private const int TextPattern2Id = 10024;
    private const int TreeScopeDescendants = 4;

    private static readonly Guid AutomationClsid =
        new("FF48DBA4-60EF-4201-AA87-54103EEF594E");

    private static readonly Guid TextPattern2Iid =
        new("506A921A-FCC9-409F-B23B-37EB74106872");

    public static void Run(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero)
            throw new ArgumentException("El HWND no puede ser cero.", nameof(hwnd));
        // HWND observado durante la prueba anterior.

        IntPtr root = IntPtr.Zero;
        IntPtr condition = IntPtr.Zero;
        IntPtr array = IntPtr.Zero;
        IntPtr document = IntPtr.Zero;
        IntPtr pattern = IntPtr.Zero;

        try
        {
            Type automationType = Type.GetTypeFromCLSID(
                AutomationClsid
            ) ?? throw new InvalidOperationException(
                "No se encontró CUIAutomation."
            );

            object automationObject =
                Activator.CreateInstance(automationType)
                ?? throw new InvalidOperationException(
                    "No se pudo crear CUIAutomation."
                );

            IUIAutomationNative automation =
                (IUIAutomationNative)automationObject;

            int hr = automation.ElementFromHandle(hwnd, out root);

            CheckHRESULT(hr, "ElementFromHandle");

            hr = automation.CreateTrueCondition(out condition);

            CheckHRESULT(hr, "CreateTrueCondition");

            IUIAutomationElementNative rootElement =
                (IUIAutomationElementNative)
                Marshal.GetObjectForIUnknown(root);

            hr = rootElement.FindAll(
                TreeScopeDescendants,
                condition,
                out array
            );

            CheckHRESULT(hr, "FindAll");

            IUIAutomationElementArrayNative elements =
                (IUIAutomationElementArrayNative)
                Marshal.GetObjectForIUnknown(array);

            hr = elements.get_Length(out int count);

            CheckHRESULT(hr, "ElementArray.get_Length");

            Console.WriteLine($"Descendants: {count}");

            for (int i = 0; i < count; i++)
            {
                IntPtr candidate = IntPtr.Zero;

                hr = elements.GetElement(i, out candidate);

                if (hr < 0 || candidate == IntPtr.Zero)
                    continue;

                try
                {
                    IUIAutomationElementNative element =
                        (IUIAutomationElementNative)
                        Marshal.GetObjectForIUnknown(candidate);

                    hr = element.get_CurrentControlType(
                        out int controlType
                    );

                    if (hr != 0)
                        continue;

                    if (controlType == DocumentControlType)
                    {
                        document = candidate;
                        candidate = IntPtr.Zero;

                        Console.WriteLine(
                            $"Document encontrado: índice {i}"
                        );

                        break;
                    }
                }
                finally
                {
                    if (candidate != IntPtr.Zero)
                        Marshal.Release(candidate);
                }
            }

            if (document == IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    "No se encontró ningún elemento Document en la ventana."
                );
            }

            IUIAutomationElementNative documentElement =
                (IUIAutomationElementNative)
                Marshal.GetObjectForIUnknown(document);

            Guid iid = TextPattern2Iid;

            hr = documentElement.GetCurrentPatternAs(
                TextPattern2Id,
                ref iid,
                out pattern
            );

            CheckHRESULT(hr, "GetCurrentPatternAs(TextPattern2)");

            Console.WriteLine(
                "TextPattern2 obtenido correctamente."
            );

            IUIAutomationTextPattern2Native textPattern =
                (IUIAutomationTextPattern2Native)
                Marshal.GetObjectForIUnknown(pattern);

            hr = textPattern.GetCaretRange(
                out bool isActive,
                out IntPtr range
            );

            CheckHRESULT(hr, "GetCaretRange");

            try
            {
                if (range == IntPtr.Zero)
                {
                    throw new InvalidOperationException(
                        "GetCaretRange devolvió un rango nulo."
                    );
                }

                Console.WriteLine($"IsActive: {isActive}");
                Console.WriteLine("Range obtenido: True");
            }
            finally
            {
                if (range != IntPtr.Zero)
                    Marshal.Release(range);
            }
        }
        finally
        {
            if (pattern != IntPtr.Zero)
                Marshal.Release(pattern);

            if (document != IntPtr.Zero)
                Marshal.Release(document);

            if (array != IntPtr.Zero)
                Marshal.Release(array);

            if (condition != IntPtr.Zero)
                Marshal.Release(condition);

            if (root != IntPtr.Zero)
                Marshal.Release(root);
        }
    }

    private static void CheckHRESULT(int hr, string operation)
    {
        if (hr < 0)
        {
            throw new COMException(
                $"{operation} falló. HRESULT: 0x{hr:X8}",
                hr
            );
        }
    }
}

[ComImport]
[Guid("30CBE57D-D9D0-452A-AB13-7AC5AC4825EE")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IUIAutomationNative
{
    [PreserveSig]
    int CompareElements(IntPtr a, IntPtr b, out int same);

    [PreserveSig]
    int CompareRuntimeIds(IntPtr a, IntPtr b, out int same);

    [PreserveSig]
    int GetRootElement(out IntPtr element);

    [PreserveSig]
    int ElementFromHandle(IntPtr hwnd, out IntPtr element);

    [PreserveSig] int Slot07();
    [PreserveSig] int Slot08();
    [PreserveSig] int Slot09();
    [PreserveSig] int Slot10();
    [PreserveSig] int Slot11();
    [PreserveSig] int Slot12();
    [PreserveSig] int Slot13();
    [PreserveSig] int Slot14();
    [PreserveSig] int Slot15();
    [PreserveSig] int Slot16();
    [PreserveSig] int Slot17();
    [PreserveSig] int Slot18();
    [PreserveSig] int Slot19();
    [PreserveSig] int Slot20();

    [PreserveSig]
    int CreateTrueCondition(out IntPtr condition);
}

[ComImport]
[Guid("D22108AA-8AC5-49A5-837B-37BBB3D7591E")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IUIAutomationElementNative
{
    [PreserveSig] int Slot03();
    [PreserveSig] int Slot04();
    [PreserveSig] int Slot05();

    [PreserveSig]
    int FindAll(int scope, IntPtr condition, out IntPtr array);

    [PreserveSig] int Slot07();
    [PreserveSig] int Slot08();
    [PreserveSig] int Slot09();
    [PreserveSig] int Slot10();
    [PreserveSig] int Slot11();
    [PreserveSig] int Slot12();
    [PreserveSig] int Slot13();

    [PreserveSig]
    int GetCurrentPatternAs(
        int patternId,
        ref Guid iid,
        out IntPtr pattern
    );

    [PreserveSig] int Slot15();
    [PreserveSig] int Slot16();
    [PreserveSig] int Slot17();
    [PreserveSig] int Slot18();
    [PreserveSig] int Slot19();
    [PreserveSig] int Slot20();

    [PreserveSig]
    int get_CurrentControlType(out int controlType);
}

[ComImport]
[Guid("14314595-B4BC-4055-95F2-58F2E42C9855")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IUIAutomationElementArrayNative
{
    [PreserveSig]
    int get_Length(out int length);

    [PreserveSig]
    int GetElement(int index, out IntPtr element);
}

[ComImport]
[Guid("506A921A-FCC9-409F-B23B-37EB74106872")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IUIAutomationTextPattern2Native
{
    // IUIAutomationTextPattern: seis métodos heredados.
    [PreserveSig] int Slot03();
    [PreserveSig] int Slot04();
    [PreserveSig] int Slot05();
    [PreserveSig] int Slot06();
    [PreserveSig] int Slot07();
    [PreserveSig] int Slot08();

    [PreserveSig]
    int RangeFromAnnotation(IntPtr annotation, out IntPtr range);

    [PreserveSig]
    int GetCaretRange(
        [MarshalAs(UnmanagedType.Bool)] out bool isActive,
        out IntPtr range
    );
}
