namespace WindowsNotepadDiscovery.Models;

public sealed class DocumentTextInfo
{
    public string? DocumentName { get; init; }

    public string Text { get; init; } = string.Empty;

    // .NET string length: UTF-16 code units, not necessarily UIA text positions.
    public int Utf16Length { get; init; }

    public bool IsEnabled { get; init; }

    public bool IsKeyboardFocusable { get; init; }

    public bool HasValuePattern { get; init; }

    // Null means that editability could not be determined through ValuePattern.
    public bool? IsReadOnly { get; init; }

    public string? RetrievalError { get; init; }

    public string? EditabilityError { get; init; }
}
