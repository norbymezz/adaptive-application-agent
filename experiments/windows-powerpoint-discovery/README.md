# Windows PowerPoint discovery experiment

**Status:** first experimental runner; not yet executed or validated on the project owner's machine.

This experiment performs a best-effort, read-only inspection of an already running Microsoft PowerPoint instance through its COM object model. It does not start PowerPoint and does not intentionally change document or interface state.

## Scope of this first increment

- P1: connect to a running PowerPoint COM object and identify the application and open presentations.
- P2: enumerate presentations and slides, recording slide identifiers and properties.
- P3: enumerate slide shapes, recording identity, type, geometry, visibility, and Z-order; recurse into group members.
- P4 (initial coverage): attempt to read shape text, table cell text, chart metadata/series, and picture-related metadata where exposed.

This is an exploratory inspector, not an application agent and not an operation executor. It does not discover UIA controls or invoke application capabilities. That is a separate experimental stage.

## Safety boundary

The runner uses the PowerPoint CLSID with the Windows Running Object Table through the COM `GetActiveObject` API. It does not use `Activator.CreateInstance`, `New-Object -ComObject`, or another activation path that could launch PowerPoint.

The runner only reads COM properties and collections. It does not call methods such as `Select`, `Activate`, `Add`, `Delete`, `MoveTo`, `Ungroup`, or `Save`. Some PowerPoint properties may have provider-specific side effects or fail; this is an experimental assumption to be checked. Chart data workbook activation is deliberately excluded.

A property access failure is recorded as an unavailable/error value, not silently converted to an empty value. The report may contain partial results.

## Requirements

- Windows 10/11.
- Desktop Microsoft PowerPoint installed and already running.
- The test presentation open in that instance.
- .NET SDK 9.0.
- Run PowerShell in the same user session and with a compatible integrity level as PowerPoint.

## Build and run

From the repository root:

```powershell
dotnet --info
dotnet build .\experiments\windows-powerpoint-discovery\WindowsPowerPointDiscovery.csproj
dotnet run --project .\experiments\windows-powerpoint-discovery\WindowsPowerPointDiscovery.csproj
```

The command does not take a presentation path: it attaches to the registered running PowerPoint instance. If no instance is registered, the connection step fails and no new instance is created.

## Output

Each execution creates a unique directory:

```text
artifacts/powerpoint-discovery/<run-id>/inspection.json
```

The JSON report contains the application identity, open presentations, active presentation when readable, slide inventory, shape inventory, and best-effort object-specific content. Individual property errors are retained.

The artifacts directory is local experimental output and should not be committed unless a specific result is intentionally selected for documentation.

## First validation procedure

1. Open `Banco de Pruebas UI Automation.pptx` in desktop PowerPoint.
2. Leave the presentation on slide 1. No object needs to be selected.
3. Run the build and execution commands above.
4. Share the console output and `inspection.json` (or its contents) for review.
5. Do not change slides or select objects while the first run is executing.

## Interpretation

- A successful COM connection confirms access to a registered running PowerPoint object; it does not prove support for multiple independent PowerPoint processes.
- A listed property with an error is not equivalent to a missing or empty property.
- A shape type number is the numeric PowerPoint Office constant; mapping and interpretation will be refined from observed evidence.
- Chart series values are best-effort COM representations; their serialization must be checked against the fixture's known values.
- This increment does not establish that any discovered UI action is executable or authorized.

## Known limitations

- No UI Automation inspection yet.
- No event-driven observation or continuous refresh.
- Chart categories, axes, and full chart-data workbook contents are not yet extracted.
- Text formatting runs/paragraph structure and complete table formatting are not yet extracted.
- Picture crop/brightness/contrast and link metadata may be incomplete.
- COM access and property behavior have not yet been verified on the target machine.
