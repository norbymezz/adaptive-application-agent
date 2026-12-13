using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace WindowsNotepadInsertion;

internal static class ClipboardDiagnostics
{
    private const string InitialText = "LINE-ONE\rLINE-TWO\rLINE-THREE";
    private const string InsertTextE1 = "INSERTED-LINE";
    private const string InsertTextE2 = "áéíóú ñ Ñ ü Ü | € Ω © | 😀 𐐷 🧪 𝄞";
    // E3 deliberately tests a conventional Windows CRLF clipboard payload.
    private const string InsertTextE3 = "INSERTED-FIRST\r\nINSERTED-SECOND";
    private const string ExpectedUiAInsertionE3 = "INSERTED-FIRST\rINSERTED-SECOND";
    private const string InsertTextE4 = "TAB-A\tTAB-B\t\tTAB-C";
    private const string InsertTextE5 = "E5-RESTORE-CHECK";
    private const string InsertTextE6 = "E6-FOCUS-GUARD";
    private const int CaretOffset = 17;
    private const int PasteTimeoutMs = 5000;

    private sealed class DiagnosticReport
    {
        public string RunId { get; init; } = "";
        public string TestId { get; init; } = "E1";
        public string Description { get; init; } = "Inserción mediante portapapeles y Ctrl+V";
        public DateTimeOffset StartedAt { get; init; }
        public string InitialExpectedText { get; init; } = InitialText;
        public int CaretOffsetUtf16 { get; init; } = CaretOffset;
        public string RequestedText { get; init; } = InsertTextE1;
        public string? ClipboardTextReadBack { get; set; }
        public bool? ClipboardPayloadExact { get; set; }
        public string? LineEndingPolicy { get; init; }
        public string ExpectedText { get; init; } = InitialText.Insert(CaretOffset, InsertTextE1);
        public DocumentSnapshot? InitialObservation { get; set; }
        public List<PreconditionCondition> InitialValidations { get; } = [];
        public bool AuthorizationGranted { get; set; }
        public DocumentSnapshot? FinalPreSubmissionObservation { get; set; }
        public List<PreconditionCondition> FinalValidations { get; } = [];
        public DocumentSnapshot? ClipboardStagingObservation { get; set; }
        public List<PreconditionCondition> ClipboardStagingValidations { get; } = [];
        public List<string> ClipboardFormatsBefore { get; } = [];
        public List<string> ClipboardFormatsAfter { get; } = [];
        public bool ClipboardFormatsMatch { get; set; }
        public Dictionary<string, string> ClipboardPayloadsBefore { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, string> ClipboardPayloadsAfter { get; } = new(StringComparer.Ordinal);
        public bool? ClipboardPayloadsMatch { get; set; }
        public bool? SyntheticClipboardBaselineExact { get; set; }
        public List<string> UserClipboardFormatsBefore { get; } = [];
        public List<string> UserClipboardFormatsAfter { get; } = [];
        public bool? UserClipboardRestorationSucceeded { get; set; }
        public bool? DocumentUnchanged { get; set; }
        public bool? FocusGuardBlockedSubmission { get; set; }
        public bool? FocusLossDetected { get; set; }
        public bool? DiagnosticExpectationMet { get; set; }
        public bool ClipboardSnapshotCaptured { get; set; }
        public bool ClipboardReplacementCompleted { get; set; }
        public int RequestedEventCount { get; set; }
        public int AcceptedEventCount { get; set; }
        public int NativeErrorCode { get; set; }
        public bool SubmissionStarted { get; set; }
        public bool SubmissionCompleted { get; set; }
        public bool ClipboardRestorationAttempted { get; set; }
        public bool ClipboardRestorationSucceeded { get; set; }
        public string? ClipboardRestorationError { get; set; }
        public DocumentSnapshot? PostActionObservation { get; set; }
        public string? ActualText { get; set; }
        public int? ActualUtf16Length { get; set; }
        public bool? ExactMatch { get; set; }
        public int? FirstDifferenceUtf16 { get; set; }
        public string Outcome { get; set; } = "NotExecuted";
        public List<string> Diagnostics { get; } = [];
    }

    // ------------------------------------------------------------
    // 1. Interactive E1-E6 entry point and target selection
    // ------------------------------------------------------------
    public static int Run(string testId = "E1")
    {
        if (testId is not ("E1" or "E2" or "E3" or "E4" or "E5" or "E6"))
            throw new ArgumentOutOfRangeException(nameof(testId), testId, "Diagnóstico no reconocido.");
        Console.WriteLine();
        Console.WriteLine($"CLIPBOARD PASTE DIAGNOSTIC — {testId}");
        Console.WriteLine(testId switch
        {
            "E1" => "Método: guardar portapapeles, copiar INSERTED-LINE, Ctrl+V y restaurar.",
            "E2" => "Método: guardar portapapeles, copiar payload Unicode, Ctrl+V y restaurar.",
            "E3" => "Método: guardar portapapeles, copiar payload multilínea CRLF, Ctrl+V y restaurar.",
            "E4" => "Método: insertar tabulaciones simples y consecutivas mediante Ctrl+V.",
            "E5" => "Método: verificar restauración de un portapapeles sintético multiformato.",
            _ => "Método: provocar cambio de foco y verificar que la guardia bloquee Ctrl+V."
        });
        IReadOnlyList<NotepadWindow> windows = NotepadInspector.FindWindows();
        if (windows.Count == 0)
        {
            Console.WriteLine("No se encontraron ventanas visibles de Notepad.");
            return 2;
        }

        NotepadWindow? target = SelectWindow(windows);
        if (target is null) return 2;
        return Execute(target, testId);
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

        Console.WriteLine("Selección inválida. No se ejecutará la prueba.");
        return null;
    }

    // ------------------------------------------------------------
    // 2. Initial observation, preconditions, and explicit authorization
    // ------------------------------------------------------------
    private static int Execute(NotepadWindow target, string testId)
    {
        string insertText = testId switch
        {
            "E1" => InsertTextE1,
            "E2" => InsertTextE2,
            "E3" => InsertTextE3,
            "E4" => InsertTextE4,
            "E5" => InsertTextE5,
            _ => InsertTextE6
        };
        string expectedInsertion = testId == "E3" ? ExpectedUiAInsertionE3 : insertText;
        string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        var report = new DiagnosticReport
        {
            RunId = runId,
            TestId = testId,
            Description = testId switch
            {
                "E1" => "Inserción ASCII mediante portapapeles y Ctrl+V",
                "E2" => "Inserción Unicode mediante portapapeles y Ctrl+V",
                "E3" => "Inserción multilínea mediante portapapeles y Ctrl+V",
                "E4" => "Inserción de tabulaciones mediante portapapeles y Ctrl+V",
                "E5" => "Restauración de contenidos de portapapeles sintético multiformato",
                _ => "Guardia de foco ante cambio de ventana durante staging"
            },
            RequestedText = insertText,
            ExpectedText = InitialText.Insert(CaretOffset, expectedInsertion),
            LineEndingPolicy = testId == "E3" ? "Clipboard payload CRLF; expected UIA representation CR; no runtime normalization." : null,
            StartedAt = DateTimeOffset.Now
        };

        Console.WriteLine();
        Console.WriteLine("Prepará en Notepad exactamente este documento:");
        Console.WriteLine(Escape(InitialText));
        Console.WriteLine($"Caret UTF-16: {CaretOffset} (después de LINE-TWO y antes del CR siguiente).");
        Console.WriteLine("No debe haber selección.");
        Console.WriteLine($"Texto que se pegará: {Escape(insertText)}");
        Console.WriteLine($"Documento esperado: {Escape(report.ExpectedText)}");
        Console.Write("Cuando esté preparado, presioná Enter para inspeccionar: ");
        Console.ReadLine();

        DocumentSnapshot initial = NotepadInspector.Observe(target);
        report.InitialObservation = initial;
        report.InitialValidations.AddRange(Validate(initial, null, requireFocus: false));
        if (!Ready(report.InitialValidations))
        {
            report.Outcome = "NotExecuted";
            report.Diagnostics.Add("La observación inicial no satisface todas las precondiciones; no se modificó el portapapeles ni se envió entrada.");
            Save(report);
            Print(report);
            return 1;
        }

        Console.WriteLine();
        Console.WriteLine($"{testId} modificará temporalmente el portapapeles y pegará el texto indicado.");
        Console.WriteLine(testId == "E5"
            ? "E5 usará datos sintéticos multiformato y restaurará después el portapapeles real del usuario."
            : "El contenido anterior del portapapeles se conservará en memoria para intentar restaurarlo al terminar.");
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
            report.Diagnostics.Add("La validación final bloqueó la prueba; no se modificó el portapapeles ni se envió entrada.");
            Save(report);
            Print(report);
            return 1;
        }

        // ------------------------------------------------------------
        // 4. Clipboard snapshot, temporary payload, paste, and restoration
        // ------------------------------------------------------------
        IDataObject? originalClipboard = null;
        IDataObject? userClipboard = null;
        bool clipboardWasReplaced = false;

        try
        {
            if (testId == "E5")
            {
                // Preserve the real user clipboard outside the synthetic save/restore test.
                userClipboard = Clipboard.GetDataObject();
                if (userClipboard is not null)
                    report.UserClipboardFormatsBefore.AddRange(userClipboard.GetFormats(autoConvert: false));
                IDataObject synthetic = CreateSyntheticClipboard();
                Clipboard.SetDataObject(synthetic, copy: true);
                originalClipboard = Clipboard.GetDataObject();
                if (originalClipboard is null)
                    throw new InvalidOperationException("No se pudo recuperar el portapapeles sintético.");
                report.ClipboardPayloadsBefore.Clear();
                CopyClipboardPayloads(originalClipboard, report.ClipboardPayloadsBefore);
                report.ClipboardFormatsBefore.AddRange(originalClipboard.GetFormats(autoConvert: false));
                report.SyntheticClipboardBaselineExact = DictionariesEqual(
                    CreateSyntheticClipboardExpectedPayloads(), report.ClipboardPayloadsBefore);
                if (report.SyntheticClipboardBaselineExact != true)
                    throw new InvalidOperationException("El portapapeles sintético no expuso exactamente los cinco formatos y contenidos previstos.");
            }
            else
            {
                originalClipboard = Clipboard.GetDataObject();
                if (originalClipboard is not null)
                    report.ClipboardFormatsBefore.AddRange(originalClipboard.GetFormats(autoConvert: false));
            }
            report.ClipboardSnapshotCaptured = true;

            Clipboard.SetText(insertText, TextDataFormat.UnicodeText);
            clipboardWasReplaced = true;
            report.ClipboardTextReadBack = Clipboard.ContainsText(TextDataFormat.UnicodeText)
                ? Clipboard.GetText(TextDataFormat.UnicodeText)
                : null;
            report.ClipboardPayloadExact = string.Equals(report.ClipboardTextReadBack, insertText, StringComparison.Ordinal);
            report.ClipboardReplacementCompleted = report.ClipboardPayloadExact == true;

            if (!report.ClipboardReplacementCompleted)
            {
                report.Diagnostics.Add("No se pudo confirmar que el portapapeles contenga exactamente el texto solicitado.");
            }
            else
            {
                if (testId == "E6")
                {
                    Console.WriteLine("E6: cambiá el foco a otra ventana y luego volvé a PowerShell para confirmar la continuación.");
                    Console.Write("Presioná Enter cuando el foco esté fuera de Notepad: ");
                    Console.ReadLine();
                }

                // Revalidate after clipboard staging, immediately before global Ctrl+V input.
                // Any target, document, caret, selection, editability, or focus change blocks paste.
                DocumentSnapshot staged = NotepadInspector.Observe(target);
                report.ClipboardStagingObservation = staged;
                report.ClipboardStagingValidations.AddRange(Validate(staged, final, requireFocus: true));

                if (!Ready(report.ClipboardStagingValidations))
                {
                    report.Diagnostics.Add(
                        "La revalidación posterior a preparar el portapapeles bloqueó Ctrl+V; no se envió entrada.");
                    if (testId == "E6")
                    {
                        report.FocusLossDetected = report.ClipboardStagingValidations.Any(condition =>
                            (condition.ConditionId == "Foreground" || condition.ConditionId == "EditorFocus") &&
                            condition.Status == ConditionStatus.Failed);
                        report.FocusGuardBlockedSubmission = true;
                    }
                }
                else
                {
                    InputSubmission submission = PasteExecutor.SubmitCtrlV();
                    report.RequestedEventCount = submission.RequestedEventCount;
                    report.AcceptedEventCount = submission.AcceptedEventCount;
                    report.NativeErrorCode = submission.NativeErrorCode;
                    report.SubmissionStarted = submission.SubmissionStarted;
                    report.SubmissionCompleted = submission.SubmissionCompleted;
                    report.Diagnostics.AddRange(submission.Diagnostics);

                    if (submission.SubmissionStarted)
                    {
                        // Poll only for the expected result; never issue a second paste.
                        DateTime deadline = DateTime.UtcNow.AddMilliseconds(PasteTimeoutMs);
                        while (DateTime.UtcNow < deadline)
                        {
                            DocumentSnapshot current = NotepadInspector.Observe(target);
                            if (current.Target is not null &&
                                Equals(current.Target, final.Target) &&
                                string.Equals(current.DocumentText, report.ExpectedText, StringComparison.Ordinal))
                                break;
                            Thread.Sleep(100);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            report.Diagnostics.Add($"{testId}: {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            if (report.ClipboardSnapshotCaptured)
            {
                report.ClipboardRestorationAttempted = true;
                try
                {
                    if (originalClipboard is null)
                        Clipboard.Clear();
                    else
                        Clipboard.SetDataObject(originalClipboard, copy: true);

                    IDataObject? restoredClipboard = Clipboard.GetDataObject();
                    if (restoredClipboard is not null)
                        report.ClipboardFormatsAfter.AddRange(restoredClipboard.GetFormats(autoConvert: false));

                    report.ClipboardFormatsMatch = report.ClipboardFormatsBefore
                        .OrderBy(format => format, StringComparer.Ordinal)
                        .SequenceEqual(report.ClipboardFormatsAfter.OrderBy(format => format, StringComparer.Ordinal), StringComparer.Ordinal);
                    if (testId == "E5" && restoredClipboard is not null)
                    {
                        CopyClipboardPayloads(restoredClipboard, report.ClipboardPayloadsAfter);
                        report.ClipboardPayloadsMatch = DictionariesEqual(report.ClipboardPayloadsBefore, report.ClipboardPayloadsAfter);
                    }
                    report.ClipboardRestorationSucceeded = report.ClipboardFormatsMatch &&
                        (testId != "E5" || report.ClipboardPayloadsMatch == true);
                    if (!report.ClipboardRestorationSucceeded)
                    {
                        report.ClipboardRestorationError = "Los formatos disponibles después de restaurar no coinciden con los formatos originales.";
                        report.Diagnostics.Add(report.ClipboardRestorationError);
                    }
                }
                catch (Exception ex)
                {
                    report.ClipboardRestorationError = $"{ex.GetType().Name}: {ex.Message}";
                    report.Diagnostics.Add("No se pudo restaurar el portapapeles original: " + report.ClipboardRestorationError);
                }
            }
            else if (clipboardWasReplaced)
            {
                report.Diagnostics.Add("El portapapeles fue modificado, pero no se obtuvo una instantánea restaurable.");
            }

            if (testId == "E5")
            {
                // Restore the real clipboard after the synthetic multi-format baseline was checked.
                try
                {
                    if (userClipboard is null) Clipboard.Clear();
                    else Clipboard.SetDataObject(userClipboard, copy: true);
                    IDataObject? userRestored = Clipboard.GetDataObject();
                    if (userRestored is not null)
                        report.UserClipboardFormatsAfter.AddRange(userRestored.GetFormats(autoConvert: false));
                    report.UserClipboardRestorationSucceeded = report.UserClipboardFormatsBefore
                        .OrderBy(format => format, StringComparer.Ordinal)
                        .SequenceEqual(report.UserClipboardFormatsAfter.OrderBy(format => format, StringComparer.Ordinal), StringComparer.Ordinal);
                    if (report.UserClipboardRestorationSucceeded != true)
                        report.Diagnostics.Add("La restauración del portapapeles real no pudo confirmarse por lista de formatos.");
                }
                catch (Exception ex)
                {
                    report.UserClipboardRestorationSucceeded = false;
                    report.Diagnostics.Add("Error al restaurar el portapapeles real: " + ex.Message);
                }
            }
        }

        // ------------------------------------------------------------
        // 5. Final UIA observation and exact document verification
        // ------------------------------------------------------------
        DocumentSnapshot after = NotepadInspector.Observe(target);
        report.PostActionObservation = after;
        if (after.DocumentText is not null)
        {
            report.ActualText = after.DocumentText;
            report.ActualUtf16Length = after.DocumentText.Length;
            report.DocumentUnchanged = string.Equals(InitialText, after.DocumentText, StringComparison.Ordinal);
        }

        if (!report.SubmissionStarted)
        {
            report.Outcome = "NotExecuted";
            report.Diagnostics.Add("No se inició el envío de Ctrl+V; no se intentó ningún reenvío.");
        }
        else if (after.Target is null || !Equals(after.Target, final.Target) || after.DocumentText is null)
        {
            report.Outcome = "Indeterminate";
            report.Diagnostics.Add("No se pudo reidentificar el mismo editor y recuperar el documento completo.");
            report.Diagnostics.AddRange(after.ObservationErrors);
        }
        else
        {
            report.ActualText = after.DocumentText;
            report.ActualUtf16Length = after.DocumentText.Length;
            report.ExactMatch = string.Equals(report.ExpectedText, after.DocumentText, StringComparison.Ordinal);
            report.FirstDifferenceUtf16 = FirstDifference(report.ExpectedText, after.DocumentText);

            report.Outcome = report.ExactMatch.Value && report.ClipboardRestorationSucceeded &&
                (testId != "E5" || report.UserClipboardRestorationSucceeded == true)
                ? "Passed"
                : "Failed";

            if (!report.ExactMatch.Value)
                report.Diagnostics.Add("El documento final no coincide exactamente con el resultado esperado.");
            if (!report.ClipboardRestorationSucceeded)
                report.Diagnostics.Add("La inserción puede haberse aplicado, pero la restauración del portapapeles no quedó confirmada.");
        }

        if (testId == "E6")
        {
            if (report.SubmissionStarted) report.Outcome = "Failed";
            report.DiagnosticExpectationMet = report.FocusGuardBlockedSubmission == true &&
                report.FocusLossDetected == true && report.SubmissionStarted == false && report.DocumentUnchanged == true &&
                report.ClipboardRestorationSucceeded;
            if (!report.DiagnosticExpectationMet.Value)
                report.Diagnostics.Add("E6 no confirmó el bloqueo esperado, la integridad del documento y la restauración del portapapeles.");
        }

        Save(report);
        Print(report);
        return testId == "E6"
            ? (report.DiagnosticExpectationMet == true ? 0 : 1)
            : (report.Outcome == "Passed" ? 0 : 1);
    }

    // ------------------------------------------------------------
    // 6. Fail-closed validation shared with the diagnostic contract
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
    // 7. Report persistence and console summary
    // ------------------------------------------------------------
    private static void Save(DiagnosticReport report)
    {
        string root = Path.Combine(Environment.CurrentDirectory, "artifacts", "notepad-insertion", "clipboard", "runs", report.RunId);
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, report.TestId + ".json");
        File.WriteAllText(path, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
        Console.WriteLine($"Informe: {path}");
    }

    private static void Print(DiagnosticReport report)
    {
        Console.WriteLine();
        Console.WriteLine($"Resultado {report.TestId}: {report.Outcome}");
        Console.WriteLine($"Ctrl+V: {report.AcceptedEventCount}/{report.RequestedEventCount} eventos aceptados; error nativo={report.NativeErrorCode}");
        Console.WriteLine($"Coincidencia exacta: {report.ExactMatch}");
        if (report.TestId == "E3")
        {
            Console.WriteLine($"Payload del portapapeles exacto: {report.ClipboardPayloadExact}");
            if (report.ClipboardTextReadBack is not null)
                Console.WriteLine("Texto leído del portapapeles: " + Escape(report.ClipboardTextReadBack));
        }
        Console.WriteLine($"Restauración del portapapeles (formatos): {report.ClipboardRestorationSucceeded}");
        if (report.TestId == "E5")
        {
            Console.WriteLine($"Baseline sintético exacto: {report.SyntheticClipboardBaselineExact}");
            Console.WriteLine($"Restauración de contenidos sintéticos: {report.ClipboardPayloadsMatch}");
            Console.WriteLine($"Restauración del portapapeles real (formatos): {report.UserClipboardRestorationSucceeded}");
        }
        if (report.TestId == "E6")
            Console.WriteLine($"Pérdida de foco detectada: {report.FocusLossDetected}; guardia bloqueó Ctrl+V: {report.FocusGuardBlockedSubmission}; documento intacto: {report.DocumentUnchanged}");
        if (report.ActualText is not null)
            Console.WriteLine("Documento observado: " + Escape(report.ActualText));
        foreach (string diagnostic in report.Diagnostics)
            Console.WriteLine("Diagnóstico: " + diagnostic);
    }


    // ------------------------------------------------------------
    // 8. Synthetic multi-format clipboard fixture and exact snapshot
    // ------------------------------------------------------------
    private static IDataObject CreateSyntheticClipboard()
    {
        var data = new DataObject();
        data.SetData(DataFormats.UnicodeText, "SYNTHETIC-UNICODE-BASELINE", autoConvert: false);
        data.SetData(DataFormats.Text, "SYNTHETIC-ASCII-BASELINE", autoConvert: false);
        data.SetData("HTML Format", Encoding.UTF8.GetBytes("<html><body><b>SYNTHETIC-HTML</b></body></html>"), autoConvert: false);
        data.SetData(DataFormats.Rtf, Encoding.ASCII.GetBytes(@"{\rtf1\ansi SYNTHETIC-RTF}"), autoConvert: false);
        data.SetData("AdaptiveApplicationAgent.BinaryFixture", new byte[] { 0x00, 0x17, 0x7F, 0x80, 0xFE, 0xFF }, autoConvert: false);
        return data;
    }

    private static Dictionary<string, string> CreateSyntheticClipboardExpectedPayloads() => new(StringComparer.Ordinal)
    {
        [DataFormats.UnicodeText] = "System.String:SYNTHETIC-UNICODE-BASELINE",
        [DataFormats.Text] = "System.String:SYNTHETIC-ASCII-BASELINE",
        ["HTML Format"] = "base64:PGh0bWw+PGJvZHk+PGI+U1lOVEhFVElDLUhUTUw8L2I+PC9ib2R5PjwvaHRtbD4=",
        [DataFormats.Rtf] = "base64:e1xydGYxXGFuc2kgU1lOVEhFVElDLVJURn0=" ,
        ["AdaptiveApplicationAgent.BinaryFixture"] = "base64:ABd/gP7/"
    };

    private static void CopyClipboardPayloads(IDataObject data, IDictionary<string, string> destination)
    {
        foreach (string format in data.GetFormats(autoConvert: false).OrderBy(value => value, StringComparer.Ordinal))
        {
            object? value = data.GetData(format, autoConvert: false);
            if (value is null)
            {
                destination[format] = "<null>";
            }
            else if (value is byte[] bytes)
            {
                destination[format] = "base64:" + Convert.ToBase64String(bytes);
            }
            else if (value is MemoryStream stream)
            {
                destination[format] = "base64:" + Convert.ToBase64String(stream.ToArray());
            }
            else if (value is Stream readable)
            {
                using var copy = new MemoryStream();
                readable.CopyTo(copy);
                destination[format] = "base64:" + Convert.ToBase64String(copy.ToArray());
            }
            else
            {
                destination[format] = value.GetType().FullName + ":" + Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
            }
        }
    }

    private static bool DictionariesEqual(
        IReadOnlyDictionary<string, string> expected,
        IReadOnlyDictionary<string, string> actual) =>
        expected.Count == actual.Count &&
        expected.All(pair => actual.TryGetValue(pair.Key, out string? value) &&
            string.Equals(pair.Value, value, StringComparison.Ordinal));

    private static int? FirstDifference(string expected, string actual)
    {
        int common = Math.Min(expected.Length, actual.Length);
        for (int i = 0; i < common; i++)
            if (expected[i] != actual[i]) return i;
        return expected.Length == actual.Length ? null : common;
    }

    private static string Escape(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("\t", "\\t", StringComparison.Ordinal);
}

internal sealed record InputSubmission(
    int RequestedEventCount,
    int AcceptedEventCount,
    bool SubmissionStarted,
    bool SubmissionCompleted,
    int NativeErrorCode,
    List<string> Diagnostics);

internal static class PasteExecutor
{
    private const ushort VirtualKeyControl = 0x11;
    private const ushort VirtualKeyV = 0x56;
    private const uint KeyUp = 0x0002;
    private static readonly int[] ModifierKeys = [0x10, 0x11, 0x12, 0x5B, 0x5C];

    public static InputSubmission SubmitCtrlV()
    {
        var diagnostics = new List<string>();
        foreach (int key in ModifierKeys)
        {
            if ((Native.GetAsyncKeyState(key) & 0x8000) != 0)
                diagnostics.Add($"Tecla modificadora mantenida (VK=0x{key:X2}); envío bloqueado.");
        }

        if (diagnostics.Count > 0)
            return new InputSubmission(4, 0, false, false, 0, diagnostics);

        var inputs = new[]
        {
            Create(VirtualKeyControl, flags: 0),
            Create(VirtualKeyV, flags: 0),
            Create(VirtualKeyV, flags: KeyUp),
            Create(VirtualKeyControl, flags: KeyUp)
        };

        int size = Marshal.SizeOf<Native.INPUT>();
        int expectedSize = IntPtr.Size == 8 ? 40 : 28;
        if (size != expectedSize)
        {
            diagnostics.Add($"Tamaño inesperado de INPUT: {size}; esperado: {expectedSize}. Ctrl+V bloqueado.");
            return new InputSubmission(4, 0, false, false, 0, diagnostics);
        }

        uint accepted = Native.SendInput((uint)inputs.Length, inputs, size);
        int error = Marshal.GetLastWin32Error();

        // Release only modifiers whose key-down events were accepted; never repeat the paste.
        if (accepted > 0 && accepted < inputs.Length)
        {
            var cleanup = new List<Native.INPUT>();
            if (accepted >= 2 && accepted < 3) cleanup.Add(Create(VirtualKeyV, KeyUp));
            if (accepted >= 1 && accepted < 4) cleanup.Add(Create(VirtualKeyControl, KeyUp));
            if (cleanup.Count > 0)
            {
                uint cleanupAccepted = Native.SendInput((uint)cleanup.Count, cleanup.ToArray(), size);
                diagnostics.Add($"Limpieza de modificadores: {cleanupAccepted}/{cleanup.Count} key-up aceptados.");
            }
        }

        diagnostics.Add("Atajo enviado: Ctrl+V mediante una única llamada SendInput; no se reintenta.");
        return new InputSubmission(4, (int)accepted, true, accepted == inputs.Length, error, diagnostics);
    }

    private static Native.INPUT Create(ushort key, uint flags) => new()
    {
        Type = 1,
        Data = new Native.InputUnion
        {
            Keyboard = new Native.KEYBDINPUT
            {
                VirtualKey = key,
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
