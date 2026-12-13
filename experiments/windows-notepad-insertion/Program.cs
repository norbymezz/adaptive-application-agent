using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WindowsNotepadInsertion;

internal static class Program
{
    private static readonly string FixturesRoot = Path.Combine(AppContext.BaseDirectory, "fixtures");
    private static readonly string ReportsRoot = Path.Combine(Environment.CurrentDirectory, "artifacts", "notepad-insertion");

    // ------------------------------------------------------------
    // 1. Entry point and fixture-only validation
    // ------------------------------------------------------------
    [STAThread]
    private static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        Console.InputEncoding = new UTF8Encoding(false);
        if (!OperatingSystem.IsWindows())
        {
            Console.Error.WriteLine("Este runner requiere Windows.");
            return 2;
        }

        try
        {
            // Run focused input diagnostics without loading or depending on fixtures B1-B7.
            if (args.Contains("--input-diagnostics", StringComparer.OrdinalIgnoreCase))
                return InputDiagnostics.Run();

            // Run the isolated multiline clipboard/paste diagnostic without loading fixtures B1-B7.
            if (args.Contains("--clipboard-multiline-diagnostics", StringComparer.OrdinalIgnoreCase))
                return ClipboardDiagnostics.Run("E3");

            // Run the isolated tab clipboard/paste diagnostic without loading fixtures B1-B7.
            if (args.Contains("--clipboard-tabs-diagnostics", StringComparer.OrdinalIgnoreCase))
                return ClipboardDiagnostics.Run("E4");

            // Run the synthetic multi-format clipboard restoration diagnostic without loading fixtures B1-B7.
            if (args.Contains("--clipboard-multiformat-diagnostics", StringComparer.OrdinalIgnoreCase))
                return ClipboardDiagnostics.Run("E5");

            // Run the post-staging focus-change guard diagnostic without loading fixtures B1-B7.
            if (args.Contains("--clipboard-focus-guard-diagnostics", StringComparer.OrdinalIgnoreCase))
                return ClipboardDiagnostics.Run("E6");

            // Run the isolated Unicode clipboard/paste diagnostic without loading fixtures B1-B7.
            if (args.Contains("--clipboard-unicode-diagnostics", StringComparer.OrdinalIgnoreCase))
                return ClipboardDiagnostics.Run("E2");

            // Run the isolated ASCII clipboard/paste experiment without loading fixtures B1-B7.
            if (args.Contains("--clipboard-diagnostics", StringComparer.OrdinalIgnoreCase))
                return ClipboardDiagnostics.Run("E1");

            string fixtures = Directory.Exists(FixturesRoot) ? FixturesRoot : Path.Combine(Environment.CurrentDirectory, "fixtures");
            var loaded = FixtureLoader.Discover(fixtures).Select(FixtureLoader.Load).ToArray();
            if (loaded.Length != 7)
                throw new InvalidOperationException($"Se esperaban siete fixtures; se encontraron {loaded.Length}.");

            Console.WriteLine("WINDOWS NOTEPAD INSERTION EXPERIMENT");
            Console.WriteLine($"Fixtures: {fixtures}");
            foreach (var fixture in loaded)
                Console.WriteLine($"{fixture.Definition.TestId}: {fixture.Definition.Description}");

            if (args.Contains("--validate-fixtures", StringComparer.OrdinalIgnoreCase))
            {
                Console.WriteLine();
                foreach (var fixture in loaded)
                    Console.WriteLine($"{fixture.Definition.TestId}: valid | initial={fixture.InitialText.Length} UTF-16 | insert={fixture.InsertText.Length} UTF-16 | expected={fixture.ExpectedText.Length} UTF-16 | caret={fixture.Definition.CaretOffset} | policy={fixture.Definition.LineEndingPolicy}");
                Console.WriteLine("Los siete fixtures son válidos. No se inspeccionó Notepad ni se envió entrada.");
                return 0;
            }

            Console.WriteLine();
            Console.WriteLine("1. Prueba individual");
            Console.WriteLine("2. Batería completa");
            Console.Write("Seleccioná modo (1/2): ");
            string? mode = Console.ReadLine();

            var windows = NotepadInspector.FindWindows();
            if (windows.Count == 0)
                throw new InvalidOperationException("No se encontraron ventanas principales visibles de Notepad.");

            NotepadWindow? target = SelectWindow(windows);
            if (target is null) return 2;

            return mode switch
            {
                "1" => RunSingle(loaded, target),
                "2" => RunBatch(loaded, target),
                _ => throw new InvalidOperationException("Modo no válido.")
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.GetType().Name}: {ex.Message}");
            return 1;
        }
    }

    // ------------------------------------------------------------
    // 2. Target window selection
    // ------------------------------------------------------------
    private static NotepadWindow? SelectWindow(IReadOnlyList<NotepadWindow> windows)
    {
        Console.WriteLine();
        Console.WriteLine("Ventanas Notepad detectadas:");
        for (int i = 0; i < windows.Count; i++)
            Console.WriteLine($"{i + 1}. {windows[i].Title} | PID {windows[i].ProcessId} | HWND 0x{windows[i].Handle.ToInt64():X}");
        if (windows.Count == 1) return windows[0];

        Console.Write("Elegí la ventana objetivo: ");
        if (int.TryParse(Console.ReadLine(), out int selected) && selected >= 1 && selected <= windows.Count)
            return windows[selected - 1];

        Console.WriteLine("Selección inválida. No se ejecutará ninguna prueba.");
        return null;
    }

    // ------------------------------------------------------------
    // 3. Individual test lifecycle
    // ------------------------------------------------------------
    private static int RunSingle(LoadedFixture[] fixtures, NotepadWindow target)
    {
        Console.Write("ID de prueba (B1-B7): ");
        string? id = Console.ReadLine()?.Trim();
        LoadedFixture? fixture = fixtures.FirstOrDefault(item =>
            string.Equals(item.Definition.TestId, id, StringComparison.OrdinalIgnoreCase));
        if (fixture is null) throw new InvalidOperationException("Fixture no encontrado.");

        string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        var report = NewReport(runId, fixture);
        report.FixtureLoadStatus = "Loaded";

        DocumentSnapshot initial = NotepadInspector.Observe(target);
        report.InitialObservation = initial;
        report.InitialValidations.AddRange(Validate(fixture, initial, null, requireFocus: false));
        if (!Ready(report.InitialValidations))
        {
            report.Outcome = Outcome.NotExecuted;
            report.Diagnostics.Add("Las precondiciones iniciales no se cumplieron; no se envió texto.");
            ReportManager.Save(ReportsRoot, report);
            PrintOutcome(report);
            return 1;
        }

        PrintAuthorization(fixture);
        Console.Write("Autorizás esta inserción experimental? Enter = autorizar; otra tecla + Enter = cancelar: ");
        report.AuthorizationGranted = Console.ReadLine() == "";
        if (!report.AuthorizationGranted)
        {
            report.Outcome = Outcome.NotExecuted;
            report.Diagnostics.Add("Autorización no concedida.");
            ReportManager.Save(ReportsRoot, report);
            PrintOutcome(report);
            return 1;
        }

        ExecuteAfterAuthorization(fixture, target, report, initial);
        ReportManager.Save(ReportsRoot, report);
        PrintOutcome(report);
        return report.Outcome == Outcome.Passed ? 0 : 1;
    }

    // ------------------------------------------------------------
    // 4. Authorized batch lifecycle
    // ------------------------------------------------------------
    private static int RunBatch(LoadedFixture[] fixtures, NotepadWindow target)
    {
        Console.WriteLine();
        Console.WriteLine("La batería ejecutará cada fixture como una prueba independiente.");
        Console.WriteLine("Revisá los contenidos que se enviarán en cada prueba:");
        foreach (var fixture in fixtures)
            PrintAuthorization(fixture);
        Console.WriteLine();
        Console.WriteLine("Deberás preparar manualmente en Notepad el documento inicial y el caret de cada prueba.");
        Console.WriteLine("No se restaurará ni modificará automáticamente ningún documento.");
        Console.Write("Autorizás iniciar esta batería completa? Escribí BATERIA para confirmar: ");
        if (Console.ReadLine() != "BATERIA")
        {
            Console.WriteLine("Batería cancelada.");
            return 1;
        }

        string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        foreach (var fixture in fixtures)
        {
            var report = NewReport(runId, fixture);
            report.FixtureLoadStatus = "Loaded";
            report.AuthorizationGranted = true;

            Console.WriteLine();
            Console.WriteLine($"Preparación de {fixture.Definition.TestId}: cargá initial.txt y ubicá el caret en CaretOffset.");
            Console.Write("Cuando esté listo, presioná Enter para inspeccionar: ");
            Console.ReadLine();

            DocumentSnapshot initial = NotepadInspector.Observe(target);
            report.InitialObservation = initial;
            report.InitialValidations.AddRange(Validate(fixture, initial, null, requireFocus: false));
            if (!Ready(report.InitialValidations))
            {
                report.Outcome = Outcome.NotExecuted;
                report.Diagnostics.Add("Precondiciones iniciales no satisfechas. La batería se interrumpe.");
                ReportManager.Save(ReportsRoot, report);
                PrintOutcome(report);
                return 1;
            }

            ExecuteAfterAuthorization(fixture, target, report, initial);
            ReportManager.Save(ReportsRoot, report);
            PrintOutcome(report);
            if (report.Outcome != Outcome.Passed)
            {
                Console.WriteLine("Batería interrumpida. Las pruebas restantes quedan pendientes.");
                return 1;
            }
        }

        Console.WriteLine("Batería completada: todos los fixtures resultaron Passed.");
        return 0;
    }

    // ------------------------------------------------------------
    // 5. Shared countdown, final validation, submission and verification
    // ------------------------------------------------------------
    private static void ExecuteAfterAuthorization(LoadedFixture fixture, NotepadWindow target, TestExecutionReport report, DocumentSnapshot initial)
    {
        Console.WriteLine("Countdown: cambiá a Notepad y no toques teclado ni mouse.");
        for (int seconds = 5; seconds >= 1; seconds--)
        {
            Console.Write($"{seconds} ");
            Thread.Sleep(1000);
        }
        Console.WriteLine();

        DocumentSnapshot final = NotepadInspector.Observe(target);
        report.FinalPreSubmissionObservation = final;
        report.FinalValidations.AddRange(Validate(fixture, final, initial, requireFocus: true));
        if (!Ready(report.FinalValidations))
        {
            report.Outcome = Outcome.NotExecuted;
            report.Diagnostics.Add("La validación final bloqueó el envío; no se llamó a SendInput.");
            return;
        }

        report.InputExecution = InputExecutor.SubmitUnicode(fixture.InsertText);
        if (!report.InputExecution.SubmissionStarted)
        {
            report.Outcome = Outcome.NotExecuted;
            report.Diagnostics.AddRange(report.InputExecution.Diagnostics);
            return;
        }

        Thread.Sleep(500);
        DocumentSnapshot after = NotepadInspector.Observe(target);
        report.PostActionObservation = after;
        if (after.Target is null || !Equals(after.Target, final.Target) || after.DocumentText is null)
        {
            report.Outcome = Outcome.Indeterminate;
            report.Diagnostics.Add("No fue posible establecer con certeza el mismo editor y recuperar el documento completo después del envío.");
            report.Diagnostics.AddRange(after.ObservationErrors);
            return;
        }

        report.Verification = Verification.Compare(fixture, after.DocumentText);
        report.Outcome = Verification.Classify(fixture, report.Verification);
        if (!report.InputExecution.SubmissionCompleted)
            report.Diagnostics.Add($"SendInput aceptó {report.InputExecution.AcceptedEventCount} de {report.InputExecution.RequestedEventCount} eventos; la clasificación se basa en el documento observado.");
        report.Diagnostics.AddRange(report.InputExecution.Diagnostics);
    }

    // ------------------------------------------------------------
    // 6. Explicit precondition evaluation
    // ------------------------------------------------------------
    private static List<PreconditionCondition> Validate(LoadedFixture fixture, DocumentSnapshot observed, DocumentSnapshot? reference, bool requireFocus)
    {
        var conditions = new List<PreconditionCondition>();
        Add("TargetIdentity", observed.Target is null ? ConditionStatus.Unknown : ConditionStatus.Passed,
            "proceso, ventana y editor identificados", observed.Target?.ToString() ?? "Unknown");
        Add("InitialDocumentExact", observed.DocumentText is null ? ConditionStatus.Unknown :
            observed.DocumentText == fixture.InitialText ? ConditionStatus.Passed : ConditionStatus.Failed,
            "coincidencia ordinal exacta con initial.txt",
            observed.DocumentText is null ? "Unknown" : observed.DocumentText == fixture.InitialText ? "Exact match" : "Different text");
        Add("Editable", observed.IsEditable is null ? ConditionStatus.Unknown :
            observed.IsEditable.Value ? ConditionStatus.Passed : ConditionStatus.Failed,
            "documento editable", observed.IsEditable?.ToString() ?? "Unknown");
        Add("SingleSelection", observed.SelectionRangeCount is null ? ConditionStatus.Unknown :
            observed.SelectionRangeCount == 1 ? ConditionStatus.Passed : ConditionStatus.Failed,
            "exactamente un rango", observed.SelectionRangeCount?.ToString() ?? "Unknown");
        Add("EmptySelection", observed.SelectionIsDegenerate is null ? ConditionStatus.Unknown :
            observed.SelectionIsDegenerate.Value ? ConditionStatus.Passed : ConditionStatus.Failed,
            "rango degenerado", observed.SelectionIsDegenerate?.ToString() ?? "Unknown");
        Add("CaretOffset", observed.CaretOffset is null ? ConditionStatus.Unknown :
            observed.CaretOffset == fixture.Definition.CaretOffset ? ConditionStatus.Passed : ConditionStatus.Failed,
            fixture.Definition.CaretOffset.ToString(), observed.CaretOffset?.ToString() ?? "Unknown");

        if (requireFocus)
        {
            Add("Foreground", observed.IsForegroundWindow is null ? ConditionStatus.Unknown :
                observed.IsForegroundWindow.Value ? ConditionStatus.Passed : ConditionStatus.Failed,
                "ventana Notepad en foreground", observed.IsForegroundWindow?.ToString() ?? "Unknown");
            Add("EditorFocus", observed.IsEditorFocused is null ? ConditionStatus.Unknown :
                observed.IsEditorFocused.Value ? ConditionStatus.Passed : ConditionStatus.Failed,
                "foco dentro del editor objetivo", observed.IsEditorFocused?.ToString() ?? "Unknown");
        }

        if (reference is not null)
        {
            bool sameTarget = Equals(reference.Target, observed.Target);
            bool sameText = string.Equals(reference.DocumentText, observed.DocumentText, StringComparison.Ordinal);
            bool sameCaret = reference.CaretOffset == observed.CaretOffset;
            Add("TargetUnchanged", sameTarget ? ConditionStatus.Passed : ConditionStatus.Failed,
                "misma identidad proceso/ventana/editor", sameTarget ? "Unchanged" : "Changed");
            Add("DocumentUnchanged", sameText ? ConditionStatus.Passed : ConditionStatus.Failed,
                "documento sin cambios", sameText ? "Unchanged" : "Changed");
            Add("CaretUnchanged", sameCaret ? ConditionStatus.Passed : ConditionStatus.Failed,
                fixture.Definition.CaretOffset.ToString(), observed.CaretOffset?.ToString() ?? "Unknown");
        }

        foreach (string error in observed.ObservationErrors)
        {
            // Initial focus is deliberately not a readiness condition: the console owns focus during preparation.
            if (!requireFocus && error.StartsWith("Focus:", StringComparison.Ordinal))
                continue;
            Add("ObservationError", ConditionStatus.Unknown, "ningún error en un dato requerido", error);
        }

        return conditions;

        void Add(string id, ConditionStatus status, string expected, string actual)
        {
            conditions.Add(new PreconditionCondition(
                id, expected, actual, status, "UI Automation snapshot",
                status == ConditionStatus.Failed ? "La precondición no coincide con el valor requerido." :
                status == ConditionStatus.Unknown ? "La evidencia necesaria no está disponible." : null));
        }
    }

    // ------------------------------------------------------------
    // 7. Report construction and console presentation
    // ------------------------------------------------------------
    private static bool Ready(IEnumerable<PreconditionCondition> conditions) =>
        conditions.All(condition => condition.Status == ConditionStatus.Passed);

    private static TestExecutionReport NewReport(string runId, LoadedFixture fixture) => new()
    {
        RunId = runId,
        TestId = fixture.Definition.TestId,
        StartedAt = DateTimeOffset.Now,
        FixtureDirectory = fixture.Directory,
        Encoding = fixture.Definition.Encoding,
        LineEndingPolicy = fixture.Definition.LineEndingPolicy,
        CaretOffsetUtf16 = fixture.Definition.CaretOffset,
        InitialExpectedText = fixture.InitialText,
        RequestedText = fixture.InsertText,
        ExpectedText = fixture.ExpectedText,
        InitialFileByteLength = fixture.InitialBytes.Length,
        InsertFileByteLength = fixture.InsertBytes.Length,
        ExpectedFileByteLength = fixture.ExpectedBytes.Length,
        InitialFileSha256 = Convert.ToHexString(SHA256.HashData(fixture.InitialBytes)),
        InsertFileSha256 = Convert.ToHexString(SHA256.HashData(fixture.InsertBytes)),
        ExpectedFileSha256 = Convert.ToHexString(SHA256.HashData(fixture.ExpectedBytes)),
        InitialFileBytesBase64 = Convert.ToBase64String(fixture.InitialBytes),
        InsertFileBytesBase64 = Convert.ToBase64String(fixture.InsertBytes),
        ExpectedFileBytesBase64 = Convert.ToBase64String(fixture.ExpectedBytes),
        Outcome = Outcome.NotExecuted
    };

    private static void PrintAuthorization(LoadedFixture fixture)
    {
        Console.WriteLine();
        Console.WriteLine($"{fixture.Definition.TestId} — {fixture.Definition.Description}");
        Console.WriteLine($"CaretOffset UTF-16: {fixture.Definition.CaretOffset}");
        Console.WriteLine($"LineEndingPolicy: {fixture.Definition.LineEndingPolicy}");
        int caret = fixture.Definition.CaretOffset;
        Console.WriteLine("Documento inicial esperado (|<CARET>| marca la posición):");
        Console.WriteLine(EscapeForDisplay(fixture.InitialText[..caret]) + "|<CARET>|" + EscapeForDisplay(fixture.InitialText[caret..]));
        Console.WriteLine("Texto que se enviará:");
        Console.WriteLine("----- BEGIN INSERT -----");
        Console.WriteLine(fixture.InsertText.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t"));
        Console.WriteLine("----- END INSERT -----");
    }

    private static string EscapeForDisplay(string text) =>
        text.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("\t", "\\t", StringComparison.Ordinal);

    private static void PrintOutcome(TestExecutionReport report)
    {
        Console.WriteLine();
        Console.WriteLine($"Resultado {report.TestId}: {report.Outcome}");
        foreach (var condition in report.InitialValidations.Concat(report.FinalValidations)
                     .Where(condition => condition.Status != ConditionStatus.Passed))
            Console.WriteLine($"Precondición {condition.ConditionId}: {condition.Status} | esperado={condition.Expected} | observado={condition.Observed} | {condition.Reason}");
        foreach (string diagnostic in report.Diagnostics)
            Console.WriteLine($"Diagnóstico: {diagnostic}");

        if (report.Verification is not null)
        {
            Console.WriteLine($"Exact match: {report.Verification.IsExactMatch}");
            Console.WriteLine($"Longitudes UTF-16 expected/actual: {report.Verification.ExpectedUtf16Length}/{report.Verification.ActualUtf16Length}");
            foreach (var difference in report.Verification.Differences)
                Console.WriteLine($"Primera diferencia UTF-16 {difference.Utf16Position}: expected={difference.ExpectedCharacter}, actual={difference.ActualCharacter}");
        }
    }
}
