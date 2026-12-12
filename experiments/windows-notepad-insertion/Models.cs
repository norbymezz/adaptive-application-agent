using System.Text.Json.Serialization;

namespace WindowsNotepadInsertion;

public enum LineEndingPolicy { Exact, UiAObserved }
public enum Outcome { Passed, NotExecuted, Failed, PartiallyApplied, Indeterminate }
public enum ConditionStatus { Passed, Failed, Unknown }

public sealed record FixtureDefinition(
    string TestId,
    string Description,
    string InitialFile,
    string InsertFile,
    string ExpectedFile,
    int CaretOffset,
    string Encoding,
    LineEndingPolicy LineEndingPolicy);

public sealed record LoadedFixture(
    FixtureDefinition Definition,
    string Directory,
    byte[] InitialBytes,
    byte[] InsertBytes,
    byte[] ExpectedBytes,
    string InitialText,
    string InsertText,
    string ExpectedText);

public sealed record TargetIdentity(
    int ProcessId,
    string ProcessExecutable,
    long WindowHandle,
    string EditorRuntimeId,
    string DocumentIdentity);

public sealed class DocumentSnapshot
{
    public TargetIdentity? Target { get; init; }
    public DateTimeOffset ObservedAt { get; init; }
    public string? DocumentText { get; init; }
    public int? Utf16Length { get; init; }
    public int? SelectionRangeCount { get; init; }
    public int? SelectionStart { get; init; }
    public int? SelectionEnd { get; init; }
    public bool? SelectionIsDegenerate { get; init; }
    public int? CaretOffset { get; init; }
    public bool? IsEditable { get; init; }
    public bool? IsForegroundWindow { get; init; }
    public bool? IsEditorFocused { get; init; }
    public bool? CaretRangeIsActive { get; init; }
    public List<string> ObservationErrors { get; init; } = [];
}

public sealed record PreconditionCondition(
    string ConditionId,
    string Expected,
    string Observed,
    ConditionStatus Status,
    string Evidence,
    string? Reason = null);

public sealed class InputExecutionResult
{
    public int RequestedEventCount { get; init; }
    public int AcceptedEventCount { get; init; }
    public bool SubmissionStarted { get; init; }
    public bool SubmissionCompleted { get; init; }
    public int NativeErrorCode { get; init; }
    public bool CleanupAttempted { get; init; }
    public int CleanupAccepted { get; init; }
    public int CleanupErrorCode { get; init; }
    public DateTimeOffset? SubmittedAt { get; init; }
    public List<string> Diagnostics { get; init; } = [];
    public List<string> EventTrace { get; init; } = [];
}

public sealed record TextDifference(
    int Utf16Position,
    string ExpectedCharacter,
    string ActualCharacter,
    string ExpectedContext,
    string ActualContext);

public sealed class VerificationResult
{
    public string ExpectedText { get; init; } = "";
    public string? ActualText { get; init; }
    public int ExpectedUtf16Length { get; init; }
    public int? ActualUtf16Length { get; init; }
    public bool IsExactMatch { get; init; }
    public bool PrefixPreserved { get; init; }
    public bool SuffixPreserved { get; init; }
    public bool InsertedContentMatched { get; init; }
    public List<TextDifference> Differences { get; init; } = [];
}

public sealed class TestExecutionReport
{
    public string RunId { get; init; } = "";
    public string TestId { get; init; } = "";
    public DateTimeOffset StartedAt { get; init; }
    public string FixtureDirectory { get; init; } = "";
    public string? FixtureLoadStatus { get; set; }
    public string Encoding { get; init; } = "UTF-8";
    public LineEndingPolicy LineEndingPolicy { get; init; }
    public int CaretOffsetUtf16 { get; init; }
    public string? InitialExpectedText { get; init; }
    public string? RequestedText { get; init; }
    public string? ExpectedText { get; init; }
    public int InitialFileByteLength { get; init; }
    public int InsertFileByteLength { get; init; }
    public int ExpectedFileByteLength { get; init; }
    public string? InitialFileSha256 { get; init; }
    public string? InsertFileSha256 { get; init; }
    public string? ExpectedFileSha256 { get; init; }
    public string? InitialFileBytesBase64 { get; init; }
    public string? InsertFileBytesBase64 { get; init; }
    public string? ExpectedFileBytesBase64 { get; init; }
    public DocumentSnapshot? InitialObservation { get; set; }
    public List<PreconditionCondition> InitialValidations { get; init; } = [];
    public bool AuthorizationGranted { get; set; }
    public DocumentSnapshot? FinalPreSubmissionObservation { get; set; }
    public List<PreconditionCondition> FinalValidations { get; init; } = [];
    public InputExecutionResult? InputExecution { get; set; }
    public DocumentSnapshot? PostActionObservation { get; set; }
    public VerificationResult? Verification { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Outcome Outcome { get; set; }
    public List<string> Diagnostics { get; init; } = [];
}
