# Windows PowerPoint UI Automation discovery experiment

**Status:** the initial passive UIA discovery runner has been executed on the project owner's Windows environment. This revision adds read-only selection-state queries; the revised runner still requires a Windows build and execution.

This is a separate, passive experiment for P5 of the approved PowerPoint observation design. It complements the COM inspector without sharing or merging their observations.

## Scope

The runner:

- locates running processes named `POWERPNT`;
- enumerates top-level windows belonging to those processes;
- obtains a UI Automation root for each window;
- independently traverses Control View, Content View, and Raw View;
- records accessible element properties, including Name, AutomationId, ControlType, ClassName, BoundingRectangle, IsEnabled, IsOffscreen, HasKeyboardFocus, IsKeyboardFocusable, FrameworkId, and ProcessId;
- records supported UIA patterns as metadata;
- queries `SelectionItemPattern.IsSelected` and `SelectionItemPattern.SelectionContainer` where supported;
- queries `SelectionPattern.CanSelectMultiple`, `IsSelectionRequired`, and `GetSelection()` where supported;
- records keyboard focus separately from selection state.

Supported patterns are discovered and listed. Selection-related patterns are queried read-only to observe current selection; the runner does **not** call `Select`, `AddToSelection`, `RemoveFromSelection`, `Invoke`, `ExpandCollapse`, `SetFocus`, or any other state-changing pattern method. It does not send keyboard or mouse input, change the active window, open panes, or alter selection or focus.

## Requirements

- Windows 10/11.
- Desktop Microsoft PowerPoint installed and running.
- .NET SDK 9.0.
- Run in the same interactive Windows session as PowerPoint.

## Build and run

From the repository root:

```powershell
dotnet --info
dotnet build .\experiments\windows-powerpoint-uia-discovery\WindowsPowerPointUiaDiscovery.csproj
dotnet run --project .\experiments\windows-powerpoint-uia-discovery\WindowsPowerPointUiaDiscovery.csproj
```

Optional traversal limits:

```powershell
dotnet run --project .\experiments\windows-powerpoint-uia-discovery\WindowsPowerPointUiaDiscovery.csproj -- --max-depth 10 --max-nodes 5000
```

Defaults are depth 14 and 12,000 nodes per view and window. Limits prevent an unexpectedly large Raw View tree from producing an unbounded report. A report marks a traversal as truncated when a limit is reached.

## Output

Each run creates:

```text
artifacts/powerpoint-uia-discovery/<run-id>/inspection.json
```

The report keeps each view independent and records property-level and traversal errors. A property access error is not interpreted as an empty value. Raw View may contain substantially more elements than Control View or Content View.

## Interpretation

- A pattern listed for an element indicates that UIA reports the pattern as supported; it does not prove that invoking it would succeed or be safe in every state.
- Pattern availability is not authorization.
- UIA elements are not assumed to correspond one-to-one with COM shapes.
- The three trees are separate observations; this experiment does not merge them or use COM to fill UIA gaps.
- Window discovery is limited to top-level windows owned by processes named `POWERPNT`; it does not enumerate every desktop window.
- Tree limits may truncate a view. Inspect the report's `truncated` and `traversal_errors` fields.
- Selection state and keyboard focus are recorded as separate UIA observations. Their reliability and coverage must be validated against controlled manual changes; no COM/UIA object correlation is claimed.

## Next step

Run the experiment while the test presentation is open in PowerPoint. Review the JSON report and use the actual tree structure and pattern availability to determine the next targeted observation tests. The runner may query selection state through read-only UIA properties and `GetSelection()`. Do not invoke state-changing patterns during this observation pass.
