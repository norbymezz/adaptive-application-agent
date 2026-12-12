
# Experiment: Windows Notepad discovery and text selection inspection

## Status and scope

This document records the observed results of an exploratory experiment using Windows Notepad.

The experiment investigates:
- discovery of Notepad windows;
- inspection of document elements through Microsoft UI Automation (UIA);
- retrieval of document selection ranges;
- determination of caret positions through text-range endpoints;
- preliminary inspection of the native UIA `TextPattern2.GetCaretRange` interface.

The experiment does not implement or execute `text.insert`. It does not modify document content.

Results apply only to the tested environment and must not be generalized to other applications or UIA providers without further validation.

## 1. Experimental environment

- Operating system: Windows.
- Application: Windows Notepad.
- Runtime: .NET 9, Windows target.
- UI automation: Microsoft UI Automation.
- Native inspection: CUIAutomation COM interfaces.

The experiment is implemented under:

`experiments/windows-notepad-discovery/`

## 2. Window discovery

The experiment successfully identified two Notepad windows belonging to the same process:

| Window | Document title | HWND |
|---|---|---|
| 1 | `*hola norby, como estás - Notepad` | `0xD0914` |
| 2 | `quick start guide.txt - Notepad` | `0x70A26` |

The discovery mechanism retrieves window handles, process identity, executable information, titles, class names, visibility, and foreground state.

Both windows were independently inspected.

## 3. UI Automation document inspection

The experiment successfully located the document element and obtained its `TextPattern`.

For each document, it retrieved:
- selection range count;
- whether each range was degenerate;
- selected text;
- range start position relative to the document start;
- range end position relative to the document start.

The range endpoints were obtained using `CompareEndpoints`.

A degenerate range represents a zero-length selection. In the tested cases, this corresponded to the caret position.

## 4. Validation results

### Test 1 — Caret at document start

The caret was placed at the beginning of the first document, with no selected text.

Observed result:

| Property | Value |
|---|---:|
| Range count | 1 |
| Degenerate | True |
| Selected text | Empty |
| Start position | 0 |
| End position | 0 |

**Outcome:** Passed.

### Test 2 — Caret at an intermediate position

The caret was placed ten character positions after the beginning of the document, with no selected text.

Observed result:

| Property | Value |
|---|---:|
| Range count | 1 |
| Degenerate | True |
| Selected text | Empty |
| Start position | 10 |
| End position | 10 |

**Outcome:** Passed.

### Test 3 — Non-empty text selection

The text `estás` was selected in the first document.

Observed result:

| Property | Value |
|---|---:|
| Range count | 1 |
| Degenerate | False |
| Selected text | `estás` |
| Start position | 17 |
| End position | 22 |
| Range length | 5 |

The retrieved text matched the actual selection. The difference between the end and start positions was equal to the selected text length.

**Outcome:** Passed.

### Second document

Throughout the tests, the second document consistently returned:

| Property | Value |
|---|---:|
| Range count | 1 |
| Degenerate | True |
| Selected text | Empty |
| Start position | 395 |
| End position | 395 |

This result remained stable while the first document's caret and selection were changed.

## 5. Native TextPattern2.GetCaretRange inspection

A separate native inspection used the `TextPattern2` COM interface and invoked `GetCaretRange`.

Observed output:

```text
Descendants: 44
Document encontrado: índice 1
TextPattern2 obtenido correctamente.
IsActive: False
Range obtenido: True
Prueba nativa completada correctamente.
```

The call successfully returned a range.

However, `IsActive` consistently returned `False`, including when a selection was visibly present.

**Conclusion:** successful range retrieval was observed, but the meaning and reliability of `IsActive` for the tested Notepad provider remain unresolved. This value must not be interpreted as proof that no caret or selection exists.

The native result is therefore not used as the validated source of caret and selection positions in this experiment.

## 6. Verified findings

The experiment establishes the following behaviors in the tested Notepad environment:

1. Notepad windows can be discovered and distinguished by their window handles.
2. UI Automation can locate the document element and obtain its `TextPattern`.
3. `GetSelection` returns a range for the tested documents.
4. A zero-length range can represent a caret position.
5. A non-zero range exposes the selected text and its document-relative endpoints.
6. The observed endpoints matched the tested caret positions and selection boundaries.
7. The retrieved selected text matched the actual selected text.

These findings validate document and selection inspection in the tested environment. They do not establish insertion capability.

## 7. Document text retrieval — validated in the tested environment

The experiment includes a separate document-text inspection path.

For each discovered Notepad window, it:
- locates descendant elements with the Document control type;
- requires the TextPattern to be available;
- requests the complete provider-exposed document range with DocumentRange.GetText(-1);
- records the returned text length as .NET UTF-16 code units;
- writes the returned text, without application-level normalization, to a UTF-8 file under the run's documents directory;
- records the document element's IsEnabled and IsKeyboardFocusable properties;
- checks whether ValuePattern is available and, only when available, records ValuePattern.Current.IsReadOnly.

A missing ValuePattern is reported as unknown editability. IsEnabled and IsKeyboardFocusable are observations about the UIA element; neither alone establishes that the document can be edited.

### Validation results

The following tests were executed by the project owner on Windows using the experiment. The results apply to the tested Windows/Notepad environment.

| Test | Observed result | Outcome |
|---|---|---|
| Empty document (run `20261212-171904-787`) | Text retrieval succeeded; UTF-16 length 0; exported file size 0 bytes; Notepad status bar reported 0 characters. | Passed |
| Multiline document with accented and symbolic characters (run `20261212-171435-080`) | Text retrieval succeeded; UTF-16 length 106, matching Notepad's character count; content and line sequence were recognized. The exported UIA text contained four isolated CR characters and no LF characters, while Notepad displayed `Windows (CRLF)` in its status bar. | Passed, with line-ending representation difference |
| Earlier document (run `20261212-170932-358`) | Text retrieval succeeded; UTF-16 length 3,186, matching Notepad's character count; recognizable beginning and ending content were present. | Passed |
| Large document (run `20261212-172657-580`) | Text retrieval succeeded; UTF-16 length 1,219,423, matching Notepad's status-bar count. The exported file was 1,311,262 bytes. Unique markers were found at UTF-16 positions 0 (beginning), 609,729 (middle), and 1,219,330 (end), in the expected order. | Passed |

For the empty, multiline, and large-document reports, the document element reported `IsEnabled=True`, `IsKeyboardFocusable=True`, `ValuePattern` available, and `IsReadOnly=False`.

The large-document test establishes successful retrieval at the tested size and confirms recognizable content at the beginning, middle, and end. The length also matches Notepad's displayed character count. The test did not compare every character against an independently retained original document, so it is not a character-by-character proof of identity.

### Interpretation and limits

- In the tested cases, `DocumentRange.GetText(-1)` successfully returned empty, multiline, and large document text.
- The large-document result provides evidence against truncation at approximately 1.2 million UTF-16 code units in this environment. It does not establish a universal size limit or behavior for every provider/version.
- The isolated CR characters returned for the multiline test differ from Notepad's `Windows (CRLF)` status-bar label. This establishes a difference in the representation exposed through UI Automation; it does not establish the document's internal storage representation.
- `ValuePattern.IsReadOnly=False` is a provider-reported editability property. It is not proof that a text mutation will succeed; no mutation was performed in this stage.
- `TextPattern2.GetCaretRange` returned a range in the tests, but `IsActive=False` persisted. That property is not treated as validated evidence of an active caret.

### Remaining limitations and open questions

The experiment has not yet established:
- the indexing convention for all Unicode characters, including supplementary characters;
- behavior with multiple simultaneous selections;
- reliability across Notepad versions and Windows builds;
- reliability of the reported editability property under all document states;
- stability under concurrent user interaction;
- whether observed information remains valid between observation and a later action;
- the cause of an earlier execution in which no Notepad windows were discovered, despite successful subsequent runs.

These points require separate validation where relevant to a later operation. They do not invalidate the document-retrieval results above.

## 9. Relationship to text.insert

The results provide experimental evidence for part of the observation requirements defined in:

- `docs/design/text-insert.md`
- `docs/design/text-insert-technical.md`

In particular, the experiment supports the feasibility of inspecting caret position and selection state through UI Automation in the tested Notepad environment.

It does not validate:
- the complete `text.insert` preconditions;
- text injection;
- preservation of surrounding document content;
- post-insertion verification;
- the end-to-end semantic operation.

No implementation or functional guarantee for `text.insert` should be inferred from these results.
