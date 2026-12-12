
using System.Windows.Automation;
using WindowsNotepadDiscovery.Models;
using System.Windows.Automation.Text;
using System.Runtime.InteropServices;
namespace WindowsNotepadDiscovery.UIAutomation;

public static class AutomationInspector
{
    public static AutomationElementInfo InspectWindow(nint hwnd)
    {
        var window = AutomationElement.FromHandle(hwnd);

        if (window is null)
        {
            throw new InvalidOperationException(
                $"No se pudo obtener el elemento UIA para HWND {hwnd}.");
        }

        return InspectElement(window);
    }

    public static IReadOnlyList<DocumentTextInfo> InspectDocumentText(nint hwnd)
    {
        var window = AutomationElement.FromHandle(hwnd);

        if (window is null)
        {
            throw new InvalidOperationException(
                $"No se pudo obtener el elemento UIA para HWND {hwnd}.");
        }

        var documents = window.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(
                AutomationElement.ControlTypeProperty,
                ControlType.Document));

        var results = new List<DocumentTextInfo>();

        foreach (AutomationElement document in documents)
        {
            if (!document.TryGetCurrentPattern(
                TextPattern.Pattern,
                out var pattern))
            {
                continue;
            }

            var textPattern = (TextPattern)pattern;
            string text = string.Empty;
            string? retrievalError = null;

            try
            {
                // -1 requests the complete text exposed by the provider.
                text = textPattern.DocumentRange.GetText(-1);
            }
            catch (Exception ex)
            {
                retrievalError = $"{ex.GetType().Name}: {ex.Message}";
            }

            bool hasValuePattern = false;
            bool? isReadOnly = null;
            string? editabilityError = null;

            try
            {
                hasValuePattern = document.TryGetCurrentPattern(
                    ValuePattern.Pattern,
                    out var valuePattern);

                if (hasValuePattern)
                {
                    isReadOnly = ((ValuePattern)valuePattern).Current.IsReadOnly;
                }
            }
            catch (Exception ex)
            {
                editabilityError = $"{ex.GetType().Name}: {ex.Message}";
            }

            var current = document.Current;

            results.Add(new DocumentTextInfo
            {
                DocumentName = current.Name,
                Text = text,
                Utf16Length = text.Length,
                IsEnabled = current.IsEnabled,
                IsKeyboardFocusable = current.IsKeyboardFocusable,
                HasValuePattern = hasValuePattern,
                IsReadOnly = isReadOnly,
                RetrievalError = retrievalError,
                EditabilityError = editabilityError
            });
        }

        return results;
    }

    public static IReadOnlyList<TextSelectionInfo> InspectTextSelection(
        nint hwnd)
    {
        var window = AutomationElement.FromHandle(hwnd);

        if (window is null)
        {
            throw new InvalidOperationException(
                $"No se pudo obtener el elemento UIA para HWND {hwnd}.");
        }

        var documents = window.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(
                AutomationElement.ControlTypeProperty,
                ControlType.Document));

        var results = new List<TextSelectionInfo>();

        foreach (AutomationElement document in documents)
        {
            if (!document.TryGetCurrentPattern(
                TextPattern.Pattern,
                out var pattern))
            {
                continue;
            }

            var textPattern = (TextPattern)pattern;

            if (textPattern is not null)
            {
                var documentRange = textPattern.DocumentRange;

                var ranges = textPattern.GetSelection();

                var degenerateRanges = new List<bool>();
                var selectedTexts = new List<string>();
                var startPositions = new List<int>();
                var endPositions = new List<int>();

                foreach (var range in ranges)
                {
                    int comparison = range.CompareEndpoints(
                        TextPatternRangeEndpoint.Start,
                        range,
                        TextPatternRangeEndpoint.End);

                    degenerateRanges.Add(comparison == 0);
                    selectedTexts.Add(range.GetText(-1));

                    startPositions.Add(range.CompareEndpoints(
                        TextPatternRangeEndpoint.Start,
                        documentRange,
                        TextPatternRangeEndpoint.Start));

                    endPositions.Add(range.CompareEndpoints(
                        TextPatternRangeEndpoint.End,
                        documentRange,
                        TextPatternRangeEndpoint.Start));
                }

                results.Add(new TextSelectionInfo
                {
                    DocumentName = document.Current.Name,
                    RangeCount = ranges.Length,
                    IsDegenerate = degenerateRanges,
                    SelectedTexts = selectedTexts,
                    StartPositions = startPositions,
                    EndPositions = endPositions
                });
            }
        }

        return results;
    }
    private static AutomationElementInfo InspectElement(
        AutomationElement element)
    {
        var current = element.Current;

        var patterns = element.GetSupportedPatterns()
            .Select(pattern => pattern.ProgrammaticName)
            .ToArray();

        bool? isSelected = null;

        if (element.TryGetCurrentPattern(
            SelectionItemPattern.Pattern,
            out var selectionPattern))
        {
            isSelected =
                ((SelectionItemPattern)selectionPattern).Current.IsSelected;
        }

        var children = new List<AutomationElementInfo>();

        var walker = TreeWalker.ControlViewWalker;
        var child = walker.GetFirstChild(element);

        while (child is not null)
        {
            children.Add(InspectElement(child));

            child = walker.GetNextSibling(child);
        }

        return new AutomationElementInfo
        {
            ControlType = current.ControlType.ProgrammaticName,
            Name = current.Name,
            AutomationId = current.AutomationId,
            ClassName = current.ClassName,
            IsEnabled = current.IsEnabled,
            IsOffscreen = current.IsOffscreen,
            IsKeyboardFocusable = current.IsKeyboardFocusable,
            AvailablePatterns = patterns,
            IsSelected = isSelected,
            Children = children
        };
    }
}
