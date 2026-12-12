
using WindowsNotepadDiscovery.Models;
using WindowsNotepadDiscovery.UIAutomation;
using WindowsNotepadDiscovery.Win32;
using System.IO;
using System.Text;

string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");

string outputDirectory = Path.Combine(
    Environment.CurrentDirectory,
    "artifacts",
    "notepad-inspection",
    runId
);

Directory.CreateDirectory(outputDirectory);

string outputPath = Path.Combine(outputDirectory, "inspection.txt");

// ------------------------------------------------------------
// 1. DESCUBRIMIENTO
// ------------------------------------------------------------

var windows = WindowDiscovery.FindNotepadWindows();

var mainWindows = windows
    .Where(window =>
        window.IsVisible &&
        string.Equals(
            window.ClassName,
            "Notepad",
            StringComparison.OrdinalIgnoreCase
        )
    )
    .ToList();

nint foreground = WindowDiscovery.GetForegroundWindow();

var foregroundWindows = mainWindows
    .Where(window => window.IsForeground)
    .ToArray();

// ------------------------------------------------------------
// 2. SELECCIÓN DE VENTANA
// ------------------------------------------------------------

WindowInfo? selectedWindow = null;

if (foregroundWindows.Length == 1)
{
    selectedWindow = foregroundWindows[0];
}
else if (mainWindows.Count == 1)
{
    selectedWindow = mainWindows[0];
}
else if (mainWindows.Count > 1)
{
    Console.WriteLine();
    Console.WriteLine("VENTANAS DE NOTEPAD");
    Console.WriteLine();

    for (int i = 0; i < mainWindows.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {mainWindows[i].Title} " +
            $"(HWND: 0x{mainWindows[i].Handle.ToInt64():X})"
        );
    }

    Console.WriteLine();
    Console.Write("Seleccioná una ventana: ");

    string? input = Console.ReadLine();

    if (int.TryParse(input, out int selection) &&
        selection >= 1 &&
        selection <= mainWindows.Count)
    {
        selectedWindow = mainWindows[selection - 1];
    }
}

// ------------------------------------------------------------
// 3. GENERACIÓN DEL INFORME
// ------------------------------------------------------------

TextWriter originalOut = Console.Out;
TextWriter originalError = Console.Error;

string caretTestStatus = "No ejecutada";

try
{
    using var writer = new StreamWriter(
        outputPath,
        false,
        new UTF8Encoding(false)
    );

    Console.SetOut(writer);
    Console.SetError(writer);

    // --------------------------------------------------------
    // RESUMEN
    // --------------------------------------------------------

    Console.WriteLine("NOTEPAD DISCOVERY");
    Console.WriteLine($"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    Console.WriteLine($"Foreground HWND: 0x{foreground.ToInt64():X}");
    Console.WriteLine();

    // --------------------------------------------------------
    // ENUMERACIÓN DE VENTANAS
    // --------------------------------------------------------

    Console.WriteLine("==================================================");
    Console.WriteLine("1. ENUMERACIÓN DE VENTANAS");
    Console.WriteLine("==================================================");

    Console.WriteLine($"Ventanas detectadas: {windows.Count}");
    Console.WriteLine($"Ventanas principales: {mainWindows.Count}");
    Console.WriteLine();

    foreach (var window in windows)
    {
        Console.WriteLine($"HWND:       0x{window.Handle.ToInt64():X}");
        Console.WriteLine($"PID:        {window.ProcessId}");
        Console.WriteLine($"Proceso:    {window.ProcessName}");
        Console.WriteLine($"Ejecutable: {window.ExecutablePath ?? "(no disponible)"}");
        Console.WriteLine($"Título:     {window.Title}");
        Console.WriteLine($"Clase:      {window.ClassName}");
        Console.WriteLine($"Visible:    {window.IsVisible}");
        Console.WriteLine($"Foreground: {window.IsForeground}");
        Console.WriteLine();
    }

    // --------------------------------------------------------
    // VENTANA SELECCIONADA
    // --------------------------------------------------------

    Console.WriteLine("==================================================");
    Console.WriteLine("2. VENTANA SELECCIONADA");
    Console.WriteLine("==================================================");

    if (selectedWindow is null)
    {
        Console.WriteLine("No se seleccionó una ventana válida.");
    }
    else
    {
        Console.WriteLine($"Título: {selectedWindow.Title}");
        Console.WriteLine($"HWND:   0x{selectedWindow.Handle.ToInt64():X}");
        Console.WriteLine($"PID:    {selectedWindow.ProcessId}");
    }

    Console.WriteLine();

    // --------------------------------------------------------
    // PRUEBA NATIVA DEL CARET
    // --------------------------------------------------------

    Console.WriteLine("==================================================");
    Console.WriteLine("3. PRUEBA NATIVA DEL CARET");
    Console.WriteLine("==================================================");

    if (selectedWindow is not null)
    {
        try
        {
            NativeCaretTest.Run(selectedWindow.Handle);
            caretTestStatus = "Completada";

            Console.WriteLine();
            Console.WriteLine("Prueba nativa completada correctamente.");
        }
        catch (Exception ex)
        {
            caretTestStatus = "Fallida";

            Console.WriteLine("Error durante la prueba nativa:");
            Console.WriteLine(ex);
        }
    }
    else
    {
        Console.WriteLine("Prueba no ejecutada: no hay ventana seleccionada.");
    }
    Console.WriteLine();

    // --------------------------------------------------------
    // POSICIÓN DE SELECCIÓN
    // --------------------------------------------------------

    Console.WriteLine("==================================================");
    Console.WriteLine("4. POSICIÓN DE SELECCIÓN DEL DOCUMENTO");
    Console.WriteLine("==================================================");

    foreach (var window in mainWindows)
    {
        Console.WriteLine($"Ventana: {window.Title}");
        Console.WriteLine($"HWND: 0x{window.Handle.ToInt64():X}");

        try
        {
            var selections = AutomationInspector.InspectTextSelection(
                window.Handle
            );

            foreach (var selection in selections)
            {
                Console.WriteLine($"Documento: {selection.DocumentName}");
                Console.WriteLine($"Rangos: {selection.RangeCount}");
                Console.WriteLine($"Degenerados: {string.Join(", ", selection.IsDegenerate)}");
                Console.WriteLine($"Textos seleccionados: {string.Join(" | ", selection.SelectedTexts)}");
                Console.WriteLine($"Posiciones iniciales: {string.Join(", ", selection.StartPositions)}");
                Console.WriteLine($"Posiciones finales: {string.Join(", ", selection.EndPositions)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error durante la inspección: {ex}");
        }

        Console.WriteLine();
    }

    // --------------------------------------------------------
    // TEXTO COMPLETO Y METADATOS DE EDITABILIDAD
    // --------------------------------------------------------

    Console.WriteLine("==================================================");
    Console.WriteLine("5. TEXTO COMPLETO DEL DOCUMENTO");
    Console.WriteLine("==================================================");

    string documentsDirectory = Path.Combine(outputDirectory, "documents");
    Directory.CreateDirectory(documentsDirectory);

    foreach (var window in mainWindows)
    {
        Console.WriteLine($"Ventana: {window.Title}");
        Console.WriteLine($"HWND: 0x{window.Handle.ToInt64():X}");

        try
        {
            var documents = AutomationInspector.InspectDocumentText(
                window.Handle
            );

            if (documents.Count == 0)
            {
                Console.WriteLine("No se encontró un documento con TextPattern.");
            }

            for (int i = 0; i < documents.Count; i++)
            {
                var document = documents[i];
                string fileName =
                    $"document-{window.Handle.ToInt64():X}-{i + 1}.txt";
                string documentPath = Path.Combine(
                    documentsDirectory,
                    fileName
                );

                if (document.RetrievalError is null)
                {
                    File.WriteAllText(
                        documentPath,
                        document.Text,
                        new UTF8Encoding(false)
                    );
                }

                Console.WriteLine($"Documento: {document.DocumentName}");
                Console.WriteLine($"Recuperación: {(document.RetrievalError is null ? "Correcta" : "Fallida")}");
                Console.WriteLine($"Longitud .NET (unidades UTF-16): {document.Utf16Length}");
                Console.WriteLine($"IsEnabled: {document.IsEnabled}");
                Console.WriteLine($"IsKeyboardFocusable: {document.IsKeyboardFocusable}");
                Console.WriteLine($"ValuePattern disponible: {document.HasValuePattern}");
                Console.WriteLine($"IsReadOnly: {document.IsReadOnly?.ToString() ?? "Desconocido"}");
                if (document.EditabilityError is not null)
                {
                    Console.WriteLine($"Error de editabilidad: {document.EditabilityError}");
                }

                if (document.RetrievalError is not null)
                {
                    Console.WriteLine($"Error: {document.RetrievalError}");
                }
                else
                {
                    Console.WriteLine($"Archivo de texto: {documentPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error durante la recuperación del documento: {ex}");
        }

        Console.WriteLine();
    }

    // --------------------------------------------------------
    // ÁRBOLES UI AUTOMATION
    // --------------------------------------------------------

    Console.WriteLine("==================================================");
    Console.WriteLine("6. ÁRBOLES UI AUTOMATION");
    Console.WriteLine("==================================================");

    foreach (var window in windows)
    {
        Console.WriteLine();
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"VENTANA: {window.Title}");
        Console.WriteLine($"HWND: 0x{window.Handle.ToInt64():X}");
        Console.WriteLine($"CLASE: {window.ClassName}");
        Console.WriteLine("--------------------------------------------------");

        try
        {
            AutomationElementInfo root =
                AutomationInspector.InspectWindow(window.Handle);

            PrintElement(root, 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error durante la inspección UIA: {ex}");
        }
    }
}
finally
{
    Console.SetOut(originalOut);
    Console.SetError(originalError);
}

// ------------------------------------------------------------
// 4. RESUMEN EN CONSOLA
// ------------------------------------------------------------

Console.WriteLine();
Console.WriteLine("NOTEPAD DISCOVERY");
Console.WriteLine("-----------------");
Console.WriteLine($"Ventanas principales: {mainWindows.Count}");

if (selectedWindow is not null)
{
    Console.WriteLine($"Ventana seleccionada: {selectedWindow.Title}");
    Console.WriteLine($"Prueba de caret: {caretTestStatus}");
}
else
{
    Console.WriteLine("Ventana seleccionada: ninguna");
}

Console.WriteLine();
Console.WriteLine("Informe generado:");
Console.WriteLine(outputPath);

// ------------------------------------------------------------
// IMPRESIÓN RECURSIVA DEL ÁRBOL UIA
// ------------------------------------------------------------

static void PrintElement(AutomationElementInfo element, int depth)
{
    string indent = new(' ', depth * 2);

    Console.WriteLine($"{indent}{element.ControlType}");
    Console.WriteLine($"{indent}  Name: {element.Name}");
    Console.WriteLine($"{indent}  AutomationId: {element.AutomationId}");
    Console.WriteLine($"{indent}  ClassName: {element.ClassName}");
    Console.WriteLine($"{indent}  Enabled: {element.IsEnabled}");
    Console.WriteLine($"{indent}  Offscreen: {element.IsOffscreen}");
    Console.WriteLine($"{indent}  KeyboardFocusable: {element.IsKeyboardFocusable}");

    if (element.IsSelected.HasValue)
    {
        Console.WriteLine($"{indent}  Selected: {element.IsSelected}");
    }

    Console.WriteLine(
        $"{indent}  Patterns: " +
        (element.AvailablePatterns.Count > 0
            ? string.Join(", ", element.AvailablePatterns)
            : "(ninguno)")
    );

    foreach (var child in element.Children)
    {
        PrintElement(child, depth + 1);
    }
}
