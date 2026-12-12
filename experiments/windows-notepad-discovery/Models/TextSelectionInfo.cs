namespace WindowsNotepadDiscovery.Models;

public sealed class TextSelectionInfo
{
    public string? DocumentName { get; init; }

    public int RangeCount { get; init; }

    public IReadOnlyList<bool> IsDegenerate { get; init; }
        = Array.Empty<bool>();

    public IReadOnlyList<string> SelectedTexts { get; init; }
        = Array.Empty<string>();

    public IReadOnlyList<int> StartPositions { get; init; }
        = Array.Empty<int>();

    public IReadOnlyList<int> EndPositions { get; init; }
        = Array.Empty<int>();
}