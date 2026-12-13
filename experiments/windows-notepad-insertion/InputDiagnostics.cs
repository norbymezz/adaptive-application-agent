using System.IO;
using System.Text;
using System.Text.Json;

namespace WindowsNotepadInsertion;

internal static class InputDiagnostics
{
    private const string InitialText = "LINE-ONE\rLINE-TWO\rLINE-THREE";
    private const int CaretOffset = 17;
    private const string UnicodePayload = "INSERTED-LINE";

    private sealed record DiagnosticCase(
        string Id,
        string Description,
        string Payload,
        string[] SubmissionPayloads,
        int DelayBetweenSubmissionsMs)
    {
        public string ExpectedText => InitialText.Insert(CaretOffset, Payload);
    }

    private sealed class DiagnosticReport
    {
        public string RunId { get; init; } = "";
        public string TestId { get; init; } = "";
        public string Description { get; init; } = "";
        public DateTimeOffset StartedAt { get; init; }
        public string InitialExpectedText { get; init; } = "";
        public int CaretOffsetUtf16 { get; init; }
        public string RequestedText { get; init; } = "";
        public string ExpectedText { get; init; } = "";
        public DocumentSnapshot? InitialObservation { get; set; }
        public List<PreconditionCondition> InitialValidations { get; } = [];
        public bool AuthorizationGranted { get; set; }
        public DocumentSnapshot? FinalPreSubmissionObservation { get; set; }
        public List<PreconditionCondition> FinalValidations { get; } = [];
        public List<InputExecutionResult> InputExecutions { get; } = [];
        public DocumentSnapshot? PostActionObservation { get; set; }
        public string? ActualText { get; set; }
        public int? ActualUtf16Length { get; set; }
        public bool? ExactMatch { get; set; }
        public int? FirstDifferenceUtf16 { get; set; }
        public string Outcome { get; set; } = "NotExecuted";
        public List<string> Diagnostics { get; } = [];
    }

    // ------------------------------------------------------------
    // 1. Diagnostic cases and interactive entry point
    // ------------------------------------------------------------
    public static int Run()
    {
        Console.WriteLine();
        Console.WriteLine("INPUT SEQUENCE DIAGNOSTICS — D1/D2/D3");
        Console.WriteLine("D1: VK_RETURN y Unicode en dos llamadas consecutivas.");
        Console.WriteLine("D2: VK_RETURN y Unicode en dos llamadas, con pausa de 150 ms.");
        Console.WriteLine("D3: Unicode seguido de VK_RETURN en una única llamada.");
        Console.Write("Seleccioná prueba (D1/D2/D3): ");
        string? selected = Console.ReadLine()?.Trim().ToUpperInvariant();

        DiagnosticCase? test = selected switch
        {
            "D1" => new DiagnosticCase(
                "D1", "VK_RETURN y luego Unicode en dos llamadas consecutivas",
                "\r" + UnicodePayload, ["\r", UnicodePayload], 0),
            "D2" => new DiagnosticCase(
                "D2", "VK_RETURN y luego Unicode en dos llamadas con pausa de 150 ms",
                "\r" + UnicodePayload, ["\r", UnicodePayload], 150),
            "D3" => new DiagnosticCase(
                "D3", "Unicode seguido de VK_RETURN en una única llamada",
                UnicodePayload + "\r", [UnicodePayload + "\r"], 0),
            _ => null
        };

        if (test is null)
        {
            Console.WriteLine("Selección inválida. No se inspeccionó Notepad ni se envió entrada.");
            return 2;
        }

        IReadOnlyList<NotepadWindow> windows = NotepadInspector.FindWindows();
        if (windows.Count == 0)
        {
            Console.WriteLine("No se encontraron ventanas visibles de Notepad.");
            return 2;
        }

        NotepadWindow? target = SelectWindow(windows);
        if (target is null) return 2;

        return Execute(test, target);
    }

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
    // 2. Independent test lifecycle and initial validation
    // ------------------------------------------------------------
    private static int Execute(DiagnosticCase test, NotepadWindow target)
    {
        string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        var report = new DiagnosticReport
        {
            RunId = runId,
            TestId = test.Id,
            Description = test.Description,
            StartedAt = DateTimeOffset.Now,
            InitialExpectedText = InitialText,
            CaretOffsetUtf16 = CaretOffset,
            RequestedText = test.Payload,
            ExpectedText = test.ExpectedText
        };

        Console.WriteLine();
        Console.WriteLine("Prepará en Notepad exactamente este documento:");
        Console.WriteLine(Escape(InitialText));
        Console.WriteLine($"Caret UTF-16: {CaretOffset} (después de LINE-TWO y antes del CR siguiente).");
        Console.WriteLine("No debe haber selección.");
        Console.WriteLine();
        Console.WriteLine($"Prueba {test.Id}: {test.Description}");
        Console.WriteLine("Payload (escapado): " + Escape(test.Payload));
        Console.WriteLine("Resultado esperado (escapado): " + Escape(test.ExpectedText));

        Console.Write("Cuando el documento y el caret estén preparados, presioná Enter para inspeccionar: ");
        Console.ReadLine();

        DocumentSnapshot initial = NotepadInspector.Observe(target);
        report.InitialObservation = initial;
        report.InitialValidations.AddRange(Validate(initial, reference: null, requireFocus: false));

        if (!Ready(report.InitialValidations))
        {
            report.Outcome = "NotExecuted";
            report.Diagnostics.Add("La observación inicial no satisface todas las precondiciones; no se envió entrada.");
            Save(report);
            Print(report);
            return 1;
        }

        Console.WriteLine();
        Console.WriteLine("Se enviará exactamente el payload indicado arriba.");
        Console.Write("Autorizás esta prueba? Enter = autorizar; otra tecla + Enter = cancelar: ");
        report.AuthorizationGranted = Console.ReadLine() == "";
        if (!report.AuthorizationGranted)
        {
            report.Outcome = "NotExecuted";
            report.Diagnostics.Add("Autorización no concedida.");
            Save(report);
            Print(report);
            return 1;
        }

        // ------------------------------------------------------------
        // 3. Countdown and final fail-closed validation
        // ------------------------------------------------------------
        Console.WriteLine("Countdown: cambiá a Notepad y no toques teclado ni mouse.");
        for (int seconds = 5; seconds >= 1; seconds--)
        {
            Console.Write($"{seconds} ");
            Thread.Sleep(1000);
        }
        Console.WriteLine();

        DocumentSnapshot final = NotepadInspector.Observe(target);
        report.FinalPreSubmissionObservation = final;
        report.FinalValidations.AddRange(Validate(final, initial, requireFocus: true));
        if (!Ready(report.FinalValidations))
        {
            report.Outcome = "NotExecuted";
            report.Diagnostics.Add("La validación final bloqueó el envío; no se llamó a SendInput.");
            Save(report);
            Print(report);
            return 1;
        }

        // ------------------------------------------------------------
        // 4. Execute the authorized submission plan without retries
        // ------------------------------------------------------------
        for (int i = 0; i < test.SubmissionPayloads.Length; i++)
        {
            if (i > 0 && test.DelayBetweenSubmissionsMs > 0)
            {
                report.Diagnostics.Add($"Pausa explícita entre llamadas SendInput: {test.DelayBetweenSubmissionsMs} ms.");
                Thread.Sleep(test.DelayBetweenSubmissionsMs);
            }

            InputExecutionResult execution = InputExecutor.SubmitUnicode(
                test.SubmissionPayloads[i], captureEventTrace: true);
            report.InputExecutions.Add(execution);
            report.Diagnostics.AddRange(execution.Diagnostics);

            if (!execution.SubmissionStarted)
            {
                report.Diagnostics.Add($"La llamada SendInput {i + 1} no comenzó; no se enviarán pasos posteriores.");
                break;
            }

            if (!execution.SubmissionCompleted)
            {
                report.Diagnostics.Add($"La llamada SendInput {i + 1} tuvo aceptación incompleta; no se enviarán pasos posteriores.");
                break;
            }
        }

        if (report.InputExecutions.Count == 0 || !report.InputExecutions.Any(item => item.SubmissionStarted))
        {
            report.Outcome = "NotExecuted";
            Save(report);
            Print(report);
            return 1;
        }

        Thread.Sleep(500);
        DocumentSnapshot after = NotepadInspector.Observe(target);
        report.PostActionObservation = after;

        // ------------------------------------------------------------
        // 5. Exact post-action verification and outcome
        // ------------------------------------------------------------
        if (after.Target is null || !Equals(after.Target, final.Target) || after.DocumentText is null)
        {
            report.Outcome = "Indeterminate";
            report.Diagnostics.Add("No se pudo reidentificar el mismo editor y recuperar el documento completo.");
            report.Diagnostics.AddRange(after.ObservationErrors);
        }
        else
        {
            report.ActualText = after.DocumentText;
            report.ActualUtf16Length = after.DocumentText.Length;
            report.ExactMatch = string.Equals(test.ExpectedText, after.DocumentText, StringComparison.Ordinal);
            report.FirstDifferenceUtf16 = FirstDifference(test.ExpectedText, after.DocumentText);
            report.Outcome = report.ExactMatch.Value ? "Passed" : "Failed";
            for (int i = 0; i < report.InputExecutions.Count; i++)
            {
                InputExecutionResult execution = report.InputExecutions[i];
                if (!execution.SubmissionCompleted)
                    report.Diagnostics.Add($"SendInput llamada {i + 1}: aceptó {execution.AcceptedEventCount} de {execution.RequestedEventCount} eventos.");
            }
        }

        Save(report);
        Print(report);
        return report.Outcome == "Passed" ? 0 : 1;
    }

    // ------------------------------------------------------------
    // 6. Explicit readiness conditions
    // ------------------------------------------------------------
    private static List<PreconditionCondition> Validate(
        DocumentSnapshot observed, DocumentSnapshot? reference, bool requireFocus)
    {
        var conditions = new List<PreconditionCondition>();
        Add("TargetIdentity", observed.Target is null ? ConditionStatus.Unknown : ConditionStatus.Passed,
            "proceso, ventana y editor identificados", observed.Target?.ToString() ?? "Unknown");
        Add("InitialDocumentExact", observed.DocumentText is null ? ConditionStatus.Unknown :
            observed.DocumentText == InitialText ? ConditionStatus.Passed : ConditionStatus.Failed,
            "coincidencia ordinal exacta con documento diagnóstico",
            observed.DocumentText is null ? "Unknown" : observed.DocumentText == InitialText ? "Exact match" : "Different text");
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
            observed.CaretOffset == CaretOffset ? ConditionStatus.Passed : ConditionStatus.Failed,
            CaretOffset.ToString(), observed.CaretOffset?.ToString() ?? "Unknown");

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
                CaretOffset.ToString(), observed.CaretOffset?.ToString() ?? "Unknown");
        }

        foreach (string error in observed.ObservationErrors)
        {
            if (!requireFocus && error.StartsWith("Focus:", StringComparison.Ordinal))
                continue;
            Add("ObservationError", ConditionStatus.Unknown, "ningún error en un dato requerido", error);
        }

        return conditions;

        void Add(string id, ConditionStatus status, string expected, string actual) =>
            conditions.Add(new PreconditionCondition(
                id, expected, actual, status, "UI Automation snapshot",
                status == ConditionStatus.Failed ? "La precondición no coincide con el valor requerido." :
                status == ConditionStatus.Unknown ? "La evidencia necesaria no está disponible." : null));
    }

    private static bool Ready(IEnumerable<PreconditionCondition> conditions) =>
        conditions.All(condition => condition.Status == ConditionStatus.Passed);

    // ------------------------------------------------------------
    // 7. Report persistence and concise console summary
    // ------------------------------------------------------------
    private static void Save(DiagnosticReport report)
    {
        string root = Path.Combine(Environment.CurrentDirectory, "artifacts", "notepad-insertion", "diagnostics", "runs", report.RunId);
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, $"{report.TestId}.json");
        File.WriteAllText(path, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
        Console.WriteLine($"Informe diagnóstico: {path}");
    }

    private static void Print(DiagnosticReport report)
    {
        Console.WriteLine();
        Console.WriteLine($"Resultado {report.TestId}: {report.Outcome}");
        foreach (var condition in report.InitialValidations.Concat(report.FinalValidations)
                     .Where(condition => condition.Status != ConditionStatus.Passed))
            Console.WriteLine($"Precondición {condition.ConditionId}: {condition.Status} | {condition.Observed}");
        for (int i = 0; i < report.InputExecutions.Count; i++)
        {
            InputExecutionResult execution = report.InputExecutions[i];
            Console.WriteLine($"SendInput llamada {i + 1}: {execution.AcceptedEventCount}/{execution.RequestedEventCount} | Error={execution.NativeErrorCode}");
            foreach (string item in execution.EventTrace)
                Console.WriteLine("  " + item);
        }
        if (report.ExactMatch.HasValue)
            Console.WriteLine($"Exact match: {report.ExactMatch} | Longitudes UTF-16 expected/actual: {report.ExpectedText.Length}/{report.ActualUtf16Length}");
        if (report.FirstDifferenceUtf16.HasValue)
            Console.WriteLine($"Primera diferencia UTF-16: {report.FirstDifferenceUtf16}");
        foreach (string diagnostic in report.Diagnostics)
            Console.WriteLine("Diagnóstico: " + diagnostic);
    }

    private static int? FirstDifference(string expected, string actual)
    {
        int commonLength = Math.Min(expected.Length, actual.Length);
        for (int i = 0; i < commonLength; i++)
            if (expected[i] != actual[i]) return i;
        return expected.Length == actual.Length ? null : commonLength;
    }

    private static string Escape(string text) =>
        text.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("\t", "\\t", StringComparison.Ordinal);
}
