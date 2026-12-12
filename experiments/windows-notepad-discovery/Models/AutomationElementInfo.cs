
namespace WindowsNotepadDiscovery.Models;

public sealed class AutomationElementInfo
{
    // Identificación del elemento
    public string ControlType { get; init; } = string.Empty;
    public string? Name { get; init; }
    public string? AutomationId { get; init; }
    public string? ClassName { get; init; }

    // Estado del elemento
    public bool IsEnabled { get; init; }
    public bool IsOffscreen { get; init; }
    public bool IsKeyboardFocusable { get; init; }

    // Patrones de automatización disponibles
    public IReadOnlyList<string> AvailablePatterns { get; init; }
        = Array.Empty<string>();

    // Estado de selección, cuando corresponde
    public bool? IsSelected { get; init; }

    // Elementos descendientes
    public IReadOnlyList<AutomationElementInfo> Children { get; init; }
        = Array.Empty<AutomationElementInfo>();
}
