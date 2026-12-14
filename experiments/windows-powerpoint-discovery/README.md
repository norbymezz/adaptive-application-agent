# Windows PowerPoint discovery experiment

**Status:** the initial read-only COM discovery runner has been built and executed successfully on the project owner's Windows environment. Its first experimental coverage of P1–P4 is partially verified; this is not a complete implementation of the approved observation design.

This experiment inspects an already running Microsoft PowerPoint instance through its COM object model. It does not start PowerPoint and does not intentionally change document or interface state.

## Scope of this increment

- **P1 — Connection and identification:** attach to a running PowerPoint COM instance and identify the application and open presentations.
- **P2 — Slide inventory:** enumerate presentations and slides, recording slide identifiers and properties.
- **P3 — Shape inventory:** enumerate slide shapes, recording identity, type, geometry, visibility, and Z-order; recurse into group members.
- **P4 — Initial content inspection:** read shape text, table cell text, chart metadata and series, and selected picture-related metadata where exposed.

This is an exploratory inspector, not an application agent or operation executor. It does not discover UI Automation controls or invoke application capabilities. UIA inspection is a separate experimental stage.

## Verified execution

The project owner built and ran the experiment on Windows using PowerShell 5.1 and the installed .NET SDK/runtime. The project targets `net9.0-windows`.

Observed results include:

- Successful attachment to an already running PowerPoint instance (PowerPoint 15.0, Build 5579).
- Identification of the open test presentation and enumeration of its four slides.
- Enumeration of slide shapes, including a table and its cell contents.
- Recognition of a chart and extraction of its chart type, title/legend state, series names, formulas, values, and X-values.
- Recognition of a grouped shape and recursive inspection of its two member shapes.
- JSON output retaining property-level errors rather than silently treating inaccessible properties as empty values.

The chart-series extraction was verified against both a simple default chart and the chart in `Banco de Pruebas UI Automation.pptx`. In the latter, all three series returned their formulas, values, and X-values.

These results verify the exercised scenarios only. They do not establish complete coverage of every PowerPoint shape type, property, document state, or COM behavior.

## Safety boundary

The runner uses the PowerPoint CLSID with the Windows Running Object Table through the COM `GetActiveObject` API. It does not use `Activator.CreateInstance`, `New-Object -ComObject`, or another activation path that could launch PowerPoint.

The runner reads COM properties and collections. It does not call methods such as `Select`, `Activate`, `Add`, `Delete`, `MoveTo`, `Ungroup`, or `Save`. Chart data workbook activation is deliberately excluded.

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

## Interpretation and current limitations

- A successful COM connection confirms access to a registered running PowerPoint object; it does not prove support for multiple independent PowerPoint processes.
- A listed property with an error is not equivalent to a missing or empty property.
- A shape type number is the numeric PowerPoint Office constant; mapping and interpretation will be refined from observed evidence.
- Chart series extraction is verified for the tested charts, but chart axes, complete formatting, and full chart-data workbook contents are not yet extracted.
- Text formatting runs/paragraph structure and complete table formatting are not yet extracted.
- Picture crop/brightness/contrast and link metadata may be incomplete.
- Some individual properties (including the tested `Application.HWND` and `Shape.Description` accesses) still return COM errors. These do not prevent the verified inventory and content extraction above; their access mechanism has not yet been investigated.
- No UI Automation inspection, event-driven observation, or continuous refresh is implemented.
- This increment does not establish that any discovered UI action is executable or authorized.

## Next experimental stage

Continue with a separate UI Automation inspector. Keep COM and UIA observations independent; correlate them only when the collected evidence supports the relationship.
