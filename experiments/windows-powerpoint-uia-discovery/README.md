# Windows PowerPoint UI Automation discovery experiment

**Status:** the passive UIA discovery runner, including read-only selection-state queries and selection summaries/comparisons, has been built and executed on the project owner's Windows environment. The observations and limitations from the manual selection tests are recorded below.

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
artifacts/powerpoint-uia-discovery/<run-id>/
  inspection.json
  selection-summary.json
  selection-comparison.json   # when a previous inspection exists
```

- `inspection.json` preserves the complete UIA trees and all recorded observations.
- `selection-summary.json` extracts only selected elements, selection containers with selected items, keyboard-focused elements, and directly reported property errors.
- `selection-comparison.json` compares the current inspection with the immediately preceding run directory. It reports additions, removals, and unchanged counts for selected elements, selection containers, and focused elements.

The comparison is structural: UIA element identity is approximated by window handle, view, tree path, AutomationId, ControlType, and Name. A changed tree can therefore appear as an addition/removal even if the underlying application object is the same. The comparison is a diagnostic aid, not proof of object identity.

The full report keeps each view independent and records property-level and traversal errors. A property access error is not interpreted as an empty value. Raw View may contain substantially more elements than Control View or Content View.

## Interpretation

- A pattern listed for an element indicates that UIA reports the pattern as supported; it does not prove that invoking it would succeed or be safe in every state.
- Pattern availability is not authorization.
- UIA elements are not assumed to correspond one-to-one with COM shapes.
- The three trees are separate observations; this experiment does not merge them or use COM to fill UIA gaps.
- Window discovery is limited to top-level windows owned by processes named `POWERPNT`; it does not enumerate every desktop window.
- Tree limits may truncate a view. Inspect the report's `truncated` and `traversal_errors` fields.
- Selection state and keyboard focus are recorded as separate UIA observations. Their coverage is limited to the tested application states; the findings below document the observed behavior. No direct COM/UIA object correlation is claimed.

## Validation performed

The revised runner was executed repeatedly against the test presentation. The recorded runs include manual selection changes involving a chart and a picture, and inspection of the slide-4 editing area. The complete `inspection.json` files and the derived summaries were reviewed. The findings and their interpretation are documented below. The experiment remains passive: no state-changing UIA patterns were invoked.

## Observed selection and accessibility findings

**Owner-environment observations — 2026-12-14.** The revised runner was executed repeatedly against the test presentation. The following findings are limited to the observed PowerPoint build, presentation, and interface states; they are not a claim about every PowerPoint version or configuration.

- In runs where a chart or picture was selected, UIA exposed selection-related state for the selected element or its containing slide. The chart selection disappeared and an unnamed `ControlType.Image` appeared after the user selected a picture. The slide thumbnail remained selected. This demonstrates that selection observations can change with the user's interaction, but the structural tree paths were unstable between runs; the comparison's `unchanged_count: 0` must not be interpreted as every object having changed identity.
- On slide 4, UIA reported the slide thumbnail as selected. In the editing area, the `SlidePane` contained a `Custom` element named `Diapositiva 4`; its `SelectionPattern` was available, but `GetSelection()` returned an empty collection. That element had no child elements in the inspected Control, Content, or Raw view trees. The corresponding run did not expose individual slide objects as UIA descendants.
- An independent COM inspection of slide 4 identified five shapes. In particular, `TextBox 7` was a text box (`Type = 17`, `HasTextFrame = true`, `HasText = true`) and COM recovered its exact text: `Prueba text box uia`.
- In the UIA run associated with the empty slide selection, the user had not selected that text box. Therefore, these observations do **not** establish a direct COM/UIA identity correspondence for `TextBox 7`. They establish that COM exposed the slide's semantic objects while the inspected UIA tree did not expose individual objects in that editing-area state.

**Interpretation:** for this observed state, UIA provides useful information about windows, panes, thumbnails, focus, and some selection state, but it does not provide a complete object-level representation of the slide. COM and UIA remain independent and complementary observation channels. The object-level correspondence status for `TextBox 7` is **not established**, not contradictory.

The findings are evidence about this experiment only. They do not establish that UIA never exposes PowerPoint slide objects, nor that selection patterns are universally reliable or executable. No state-changing UIA pattern was invoked by the inspector.
