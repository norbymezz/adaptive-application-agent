# PowerPoint observation design

**Status:** approved conceptual and experimental design; not implemented.  
**Scope:** Windows desktop PowerPoint.  
**Related general model:** [Concepts and terminology](../concepts.md).

## 1. Purpose

This document records the application-specific design for observing a PowerPoint presentation and its user interface. It applies the general concepts of capabilities, discovery, evidence, traceability, learning, experimentation, perception, and verification already defined in `docs/concepts.md`.

It does not define a new general architecture. It also does not select a programming language, library, COM wrapper, UI Automation implementation, storage format, protocol, or code organization.

The experiment has two independent observation channels:

- **PowerPoint object model through COM:** the semantic structure and content of the presentation.
- **Windows UI Automation (UIA):** the accessible structure and current interaction state of the application interface.

The channels remain independent during acquisition. Their results may be correlated only when supporting evidence is sufficient.

## 2. Experimental scope

The initial target is the desktop version of PowerPoint running on Windows, with a presentation already open.

The test presentation contains four slides:

1. **Slide 1:** title, subtitle, text box, and geometric shapes.
2. **Slide 2:** image, table, and chart.
3. **Slide 3:** multiple objects, overlapping objects, grouped objects, and different Z-order positions.
4. **Slide 4:** *Image Sources*, including a picture, source text boxes, and an additional text box used in UIA/COM inspection.

Speaker notes and animations are deferred to a later stage.

The experiment aims to characterize both:

- the internal document model: presentation, slides, shapes, text, tables, charts, images, and relevant properties;
- the accessible interface: windows, panes, ribbon controls, thumbnails, editing area, selection, and focus.

A correlation between an internal object and an accessible UI element is not assumed merely because their labels or positions appear similar.

## 3. COM observation channel

COM inspection is intended to query the PowerPoint object model without changing the presentation or intentionally changing the application interface.

### 3.1 P1 — Connect to an existing PowerPoint instance

The inspector will:

- locate an already running PowerPoint instance through the Running Object Table / `GetActiveObject`;
- not start a new PowerPoint process;
- read application identity and version information, including `Application.Name`, `Version`, and `Build` when available;
- enumerate open presentations through `Presentations.Count` and the presentation collection;
- identify `ActivePresentation` when at least one presentation is open;
- record presentation name and path where available;
- distinguish the active presentation from the full set of open presentations.

The inspector must handle PowerPoint being closed, running without an open presentation, running with one presentation, and running with several presentations. Property-access errors must be recorded separately from empty values.

**Boundary:** support for multiple independent PowerPoint processes or instances is not guaranteed by this experiment and remains an open investigation.

### 3.2 P2 — Inventory slides

For each presentation, inspect `Presentation.Slides` and record `Slides.Count`.

For each slide, collect the available values of:

- `SlideID`;
- `SlideIndex`;
- `Name`;
- `SlideNumber`;
- `Layout`.

The proposed slide identity is:

`SlideIdentity = (PresentationIdentity, SlideID)`

`SlideIndex` is a mutable position, not an identity. Reordering slides may change the index while preserving the slide ID.

This stage is read-only. It must not call methods such as `Add`, `Delete`, `MoveTo`, `Duplicate`, or `Select`.

### 3.3 P3 — Inventory shapes and objects

For each slide, inspect `Slide.Shapes` and record `Shapes.Count`.

For each shape, collect available general properties:

- `Id`, `Name`, and `Type`;
- `Left`, `Top`, `Width`, and `Height`;
- `Rotation` and `Visible`;
- `ZOrderPosition`.

The inventory must recognize, where exposed, text boxes, placeholders, auto-shapes, pictures and linked pictures, tables, charts, groups, lines, freeforms, SmartArt/graphic objects, and other shape types.

Groups must be inspected recursively through their group items without ungrouping them. The inventory must preserve group membership and nesting paths.

The proposed shape identity is:

`ShapeIdentity = (PresentationIdentity, SlideID, Shape.Id)`

For grouped members, retain the hierarchical path that identifies their group context. Z-order is recorded within its applicable ordering context.

The inspector must not infer an object's semantic purpose (for example, that a large rear shape is a background) from geometry or Z-order alone.

Tables and charts are identified at this stage; their internal content is examined in P4.

### 3.4 P4 — Inspect content and object-specific structure

P4 extends the P3 inventory. All extracted information remains associated with its `ShapeIdentity`.

**Text and formatting**

For shapes that expose text, inspect `HasTextFrame` and `HasText`, and retrieve `TextFrame.TextRange.Text`. Preserve structure rather than reducing all content to one undifferentiated string:

- paragraph boundaries through `TextRange.Paragraphs`;
- homogeneous formatting segments through `TextRange.Runs`;
- accessible character and paragraph formatting properties.

A shape may contain text while also having another object type; these characteristics must not be treated as mutually exclusive categories.

**Tables**

Inspect `Table.Rows`, `Table.Columns`, and `Table.Cell(row, column)`. Preserve the row/column structure, cell coordinates, cell text, and basic formatting properties that are accessible.

**Charts**

Characterize the accessible chart structure, including chart type, title, axes, legends, series, categories, labels, and values. Inspect series information such as `Chart.SeriesCollection` and `Series.Values` when available.

Distinguish chart values from access to the underlying chart-data workbook. `ChartData` may represent embedded or linked data, but accessing its workbook can require additional actions or activate a window. Such access is not assumed to be passive or safe. Methods such as `Activate`, `ActivateChartDataWindow`, `BreakLink`, or `Refresh` are outside this read-only inspection. Whether underlying workbook data can be obtained without changing interface state requires separate validation.

**Images**

Collect accessible image properties and metadata, including alternative text, link information, crop values, brightness, contrast, and other relevant `PictureFormat` properties. Geometry is already captured in P3.

Retrieving original image files or analyzing image pixels is outside this stage.

**General rules**

- A property that cannot be accessed is not equivalent to an empty property.
- Linked and embedded data must be distinguished when evidence allows.
- Do not invent unavailable values or infer them as observed facts.
- Record which properties were recovered, unavailable, or produced errors.
- Do not write, update, select, activate, open auxiliary windows, or otherwise modify the presentation or its interface.

## 4. UI Automation observation channel

UIA inspection observes the accessible Windows interface associated with the PowerPoint process. It does not use COM data to fill gaps in the UIA tree.

### 4.1 P5 — Inspect windows and interface structure

Identify PowerPoint-related windows and distinguish the main window, presentation windows, secondary windows, dialogs, and auxiliary windows. Record available identifiers and properties, including:

- `HWND`, where available;
- `ProcessId`;
- `Name`;
- `ClassName`;
- `ControlType`;
- hierarchical parent/child relationships.

Inspect the UIA tree using the following views:

| View | Purpose |
|---|---|
| Control View | Primary inspection of interactive interface structure |
| Content View | Inspection of elements exposed as content |
| Raw View | Targeted investigation of elements omitted from the other views |

The inspection is scoped to windows associated with PowerPoint, not the entire desktop.

Identify accessible components where present:

- ribbon tabs, groups, and controls;
- slide thumbnail/navigation pane;
- editing area;
- task panes such as selection or formatting panes;
- status bar;
- dialogs and auxiliary windows.

For each accessible element, collect relevant properties where available, including `Name`, `AutomationId`, `ControlType`, `ClassName`, `BoundingRectangle`, `IsEnabled`, `IsOffscreen`, `HasKeyboardFocus`, `IsKeyboardFocusable`, `FrameworkId`, and `ProcessId`.

Record which control patterns are available, but do not invoke them. In particular, do not execute patterns such as `Invoke`, `Select`, `ExpandCollapse`, or `SetFocus`.

The tree may vary by PowerPoint version, view, configuration, and current state. Missing names, identifiers, or accessible elements must be recorded as limitations rather than reconstructed without evidence.

**Passive-inspection restriction:** do not change the PowerPoint view, open a closed pane, reveal hidden components, move focus, or otherwise manipulate the interface to make an element available. Record the interface as found.

### 4.2 P6 — Observe interaction state

Observe, without changing it:

- the active slide, using UIA thumbnail selection and COM active-view information when available;
- selected object or objects in the editing area;
- keyboard focus and the element receiving it;
- current view, active pane, and relevant interaction context.

Keep these concepts distinct:

- the active slide does not imply that an object is selected;
- object selection does not imply keyboard focus;
- keyboard focus may be on the ribbon, thumbnails, a task pane, or the editing area;
- multiple objects may be selected at once.

UIA may not expose every selected object. Record unavailable or ambiguous selection information instead of assuming that no selection exists.

P6 does not change the selected slide, selected objects, keyboard focus, or any other interface state.

## 5. Correlation between COM and UIA

### 5.1 P7 — Evidence-based correspondence

After independent acquisition, evaluate possible correspondences such as:

| COM entity or property | UIA evidence |
|---|---|
| Active presentation | Associated application/presentation window |
| Active slide | Selected thumbnail or visible slide context |
| Shape/object | Corresponding accessible element |
| Shape text | Text exposed by an accessible element |
| Shape geometry | Accessible element bounding rectangle |
| Object selection | Selected accessible elements |

Evidence may include identity, type, text, geometry, slide context, selection state, and temporal proximity of observations.

A text match alone is insufficient when the same text may occur in multiple objects. Geometry alone is also insufficient when layout, scaling, clipping, or coordinate systems differ.

Each proposed correspondence has one of four statuses:

- **Confirmed:** sufficient consistent evidence supports the correspondence.
- **Probable:** relevant evidence supports it, but is not conclusive.
- **Not established:** evidence is insufficient.
- **Contradictory:** available observations conflict.

Retain the evidence supporting each status. Do not force a correspondence when the UIA tree does not expose the relevant object.

### 5.2 Temporal consistency

COM and UIA observations may be acquired at different times. Every observation therefore records its acquisition time and source. A state change between acquisitions is not automatically a contradiction.

When observations may refer to different application states, obtain a fresh observation where appropriate or leave the correspondence unestablished.

## 6. Experimental validation

### 6.1 P8 — Validate the observation design

Use the four-slide test presentation described in Section 2 to validate:

- P1: application and presentation identification;
- P2: slide inventory and identity;
- P3: shape/object inventory, geometry, order, and group hierarchy;
- P4: text, formatting, tables, charts, and image properties;
- P5: windows, accessible interface structure, and UIA views;
- P6: active slide, object selection, and keyboard focus;
- P7: evidence-based COM/UIA correspondence.

Also observe user-driven state changes without having the inspector perform them:

- navigate to another slide;
- select one shape;
- select multiple objects;
- move focus among thumbnails, ribbon, and editing area;
- open and close a task pane.

For each test, record expected result, recovered information, evidence, missing information, errors, limitations, and validation status.

Classify each capability or test outcome as verified, partially verified, not verified, or inaccessible through the mechanism examined. A successful inspection of one presentation or PowerPoint version does not establish universal compatibility.

### 6.2 Acceptance criteria

The experiment is successful when it can produce an evidence-backed representation of:

1. the target PowerPoint instance and open presentations;
2. slide identities and ordering;
3. objects, types, geometry, Z-order, and group hierarchy;
4. accessible text and object-specific structure;
5. the interface windows and accessible components;
6. active slide, selection, and keyboard focus where exposed;
7. justified correspondences between COM and UIA observations;
8. unavailable, ambiguous, contradictory, and failed observations.

The inspector must not modify the presentation or interface during passive observation. User-driven state changes used as test scenarios are external experimental actions and must be distinguished from inspector actions.

## 7. Observation records and knowledge

### 7.1 P9 — Common conceptual representation

COM and UIA observations use a common conceptual record structure, without requiring identical source-specific properties.

An observation record includes:

- `observation_id`: observation identifier;
- `source`: COM or UIA;
- `timestamp`: acquisition time;
- `entity_type`: observed entity type;
- `entity_identity`: identity when one can be established;
- `properties`: recovered properties and values;
- `status`: outcome of the observation;
- `errors`: access errors and limitations.

Keep three kinds of information distinct:

- **Observations:** information directly obtained from a source.
- **Relations:** correspondences or other relationships supported by evidence.
- **Inferences:** conclusions derived from observations and relations.

For example, two shapes' measured rectangles are observations; their common slide membership is a relation; the conclusion that their areas overlap is an inference.

Preserve source, time, entity, conditions, and supporting evidence. Do not replace source observations with inferred conclusions.

The proposed identities from P1–P3 remain associated with the relevant records. This conceptual model does not select JSON, SQLite, another storage technology, or a persistence architecture.

### 7.2 P10 — Observation lifecycle and freshness

Distinguish observation purposes:

- **Initial observation:** establish the application, presentation, slide, and object inventory.
- **Point observation:** inspect a specific entity or property.
- **Update observation:** compare a later state with an earlier observation.
- **Verification observation:** check a condition relevant to a requested operation or experiment.

Compare successive observations to identify new entities, entities no longer observed, changed properties, changed focus or selection, and changes to the active presentation or slide.

An entity that was not observed in a later pass must not automatically be classified as deleted.

Information freshness is property-dependent. A slide's identity may remain valid while its index changes; focus and selection may become stale immediately after user interaction.

Use these conceptual freshness states:

- **Current:** supported by a sufficiently recent observation for the relevant property.
- **Stale:** a later observation or known change may have invalidated it.
- **Unknown:** there is insufficient evidence to assess its current value.
- **Invalid:** evidence establishes that the reference no longer identifies the intended entity or state.

Updates may combine on-demand queries, re-observation after relevant operations, change notifications when available, and periodic inspection when justified. No polling interval, event subscription, or notification guarantee is established here.

The system must not act on a reference whose freshness is inadequate for the operation. The appropriate check depends on the property, task, and consequences.

## 8. Boundaries and deferred work

This design covers observation and experimental validation. It does not yet define:

- implementation language, libraries, COM bindings, or UIA framework;
- technical module boundaries or code structure;
- concrete serialized schemas or persistence technology;
- a complete implementation of application control or semantic operations;
- automated manipulation of slides or objects;
- speaker notes, animations, original image-file extraction, or pixel-level image analysis;
- guaranteed access to every UI element or every chart-data workbook;
- support for multiple independent PowerPoint processes.

General execution contracts, authorization, risk, recovery, learning, and traceability remain governed by `docs/concepts.md`. This document adds only the PowerPoint-specific observation design and its experimental constraints.
