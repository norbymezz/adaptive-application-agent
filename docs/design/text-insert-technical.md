# Technical Design Proposal: Windows/Notepad `text.insert`

## Status and purpose

**Status:** technical design proposal with selected observation and identity rules adopted for the experiment. The isolated runner has been built and its C1-C3 input diagnostics have been executed on the project owner's Windows/Notepad environment; the D1 diagnostic has also been executed and failed to resolve the mixed-input substitution; D2/D3 and broader compatibility cases remain pending. An isolated clipboard/paste diagnostic E1 passed on the project owner's Windows/Notepad environment for plain ASCII insertion, with exact document comparison and clipboard-format-list restoration. E2 passed on the project owner's Windows/Notepad environment for a fixed payload containing Latin diacritics, symbols, and supplementary Unicode characters without line breaks. Ctrl+V accepted 4/4 events (native error 0), the complete UIA-observed document matched exactly, and clipboard format-list restoration was confirmed. The report is `artifacts/notepad-insertion/clipboard/runs/20261212-220004-305/E2.json`. E3 passed on the project owner's Windows/Notepad environment for one CRLF line break in an ASCII clipboard payload. Ctrl+V accepted 4/4 events (native error 0), clipboard readback matched the exact CRLF payload, the complete UIA-observed document matched exactly with the inserted line break exposed as CR, and clipboard format-list restoration was confirmed. Run ID: `20261212-220519-471`. The post-staging UIA revalidation guard was subsequently built and validated by a successful E3 repeat on the owner's Windows/Notepad environment (run `20261213-122447-954`). Tabs and broader compatibility remain untested. The semantic `text.insert` operation and a production implementation remain unimplemented.

This document translates the functional contract in [`text-insert.md`](text-insert.md) into a candidate technical realization for the first experiment: one insertion into the active, editable Notepad document on Windows.

It deliberately distinguishes:
- **Existing functional decisions:** requirements already adopted in `text-insert.md` and `docs/concepts.md`.
- **Technical proposals:** candidate APIs, component boundaries, and execution sequence described here.
- **Validation requirements:** facts that must be tested on the actual supported Notepad/Windows configuration before an implementation can claim compatibility.
- **Deferred decisions:** choices that cannot be settled responsibly until the repository's implementation language/runtime and target environment are established.

This is not a commitment to a programming language, package structure, process topology, persistence technology, or test framework.

## 1. Scope and invariants

The first technical realization must support only:
- Windows desktop;
- one explicitly identified Notepad instance and its active document;
- one insertion of the requested text at the existing caret;
- no non-empty selection;
- no focus switching, caret repositioning, selection changes, saving, file operations, or unrelated edits;
- post-action observation and verification.

The implementation must preserve the functional invariant:

> Insert the requested text once, into the intended active document, at the established caret position, without replacing selected content or altering unrelated content; claim success only when sufficient post-action evidence establishes that result.

If the required state cannot be observed reliably, the operation is not ready and must not execute.

## 2. Proposed component boundaries

The proposal uses logical components. These are responsibilities, not a prescribed one-class-per-component or one-process-per-component structure.

### 2.1 Operation coordinator (core)

Responsibilities:
- receive the resolved `text.insert` request;
- request observations from the application adapter;
- evaluate preconditions, compatibility, readiness, and authorization;
- request one bounded execution from the input adapter;
- request post-action observation;
- compare actual and expected effects;
- classify the outcome and preserve traceability.

The coordinator must not call Windows APIs directly or contain Notepad-specific selectors.

### 2.2 Windows desktop observation adapter

Responsibilities:
- discover candidate top-level windows;
- identify the Notepad process/window and active document control;
- inspect focus, editability, text, selection, and caret;
- return evidence with provenance and observation time;
- report unsupported or unavailable properties as unknown, never as safe defaults.

This adapter is Windows-specific. Its output must use application-independent semantic facts.

### 2.3 Windows text-input adapter

Responsibilities:
- accept a fully resolved target identity and text payload;
- confirm that the target is still the foreground/focused target immediately before injection;
- translate the payload into a bounded input-event sequence;
- submit the sequence once;
- report the exact number of events accepted and any API-level error information.

It must not discover intent, choose a document, move the caret, clear a selection, or decide that the operation succeeded.

### 2.4 Verification and record handling

Verification belongs to the operation's general logic and consumes observations from the adapter. Record handling preserves the request, observations, capability/implementation identity, authorization, execution report, evidence, and outcome.

Neither responsibility requires a particular database or logging framework at this stage.

### 2.5 Notepad compatibility profile

A compatibility profile records which Notepad variants and versions have been tested, which UI Automation elements/patterns they expose, supported text cases, and known limitations.

A profile is evidence about a tested provider/version/environment combination. It is not a general claim that every Notepad installation behaves identically.

## 3. Implementation sequencing constraint

The repository README states that initial implementation work should establish reliable elementary perception and actions before composing higher-level operations. This design preserves that sequence.

The eventual implementation should therefore validate, in isolation:
1. elementary window/process discovery and UIA property retrieval;
2. elementary document-text, selection, caret, and editability observations;
3. elementary Unicode keyboard-event submission and its reported result;
4. independent post-action observation and content comparison.

Only after those primitives have been characterized and validated should they be composed into the end-to-end `text.insert` operation. This is an implementation-order constraint, not a requirement to create separate packages, services, or processes.

## 3. Candidate Windows mechanisms

### 3.1 Observation: Microsoft UI Automation (UIA)

**Proposal:** use Windows UI Automation as the primary observation mechanism.

Relevant UIA facilities:
- top-level window and process properties to identify the candidate application window;
- the focused-element query to establish the current keyboard target;
- `TextPattern` to obtain the document range, current selection, and text;
- `TextPattern.GetSelection` to obtain the current selection range;
- the text range's `GetText` operation to read document content;
- the `IsReadOnly` text attribute, together with enabled/control properties, to assess editability.

The adapter should not assume that a Notepad control exposes every pattern. UIA defines these contracts, but provider support is application- and version-dependent. Missing patterns, null ranges, provider errors, ambiguous elements, or unsupported properties produce an **unknown** observation and block execution.

The initial implementation must validate the actual Notepad variants in scope. The existence of `TextPattern2` on supported Windows versions does not prove that a particular Notepad editor control exposes it.

### 3.2 Actuation: Win32 `SendInput`

**Proposal:** use `SendInput` with keyboard input events as the initial text-injection mechanism, subject to validation.

For ordinary Unicode text, the candidate is `KEYEVENTF_UNICODE` using paired key-down/key-up events. Logical line breaks require an explicitly tested mapping to the target editor's line-break behavior. Other control characters (for example tab) must have a validated mapping; otherwise the payload is incompatible and must not be sent.

**Current experiment-specific mapping:** the B6 fixture represents line breaks as isolated CR characters because that is the representation previously observed through UIA. The runner maps each isolated CR to a `VK_RETURN` key-down/key-up pair. It rejects LF-containing payloads (including CRLF) before submission; it does not rewrite fixture bytes or expected text. This mapping is limited to the current experiment and is not a general `text.insert` or production-adapter decision.

Submit the complete event sequence in one `SendInput` call when its size is within API and implementation limits. Windows documents that events in one call are inserted serially rather than interspersed with other keyboard or mouse input events. This reduces interleaving during the submitted sequence; it does not make the preceding observation and subsequent execution an atomic transaction.

The adapter must:
- require the foreground window and focused UIA element to match the observed target immediately before submission;
- refuse to proceed while relevant modifier keys are already down;
- verify that the API reports the full event count;
- treat zero or partial insertion as an uncertain/partial execution requiring a fresh observation;
- never resend the text automatically;
- if a partial count leaves a known synthetic key-down unmatched, attempt only the corresponding key-up cleanup, never another text event;
- report that UIPI may block injection and that the API return/error information does not reliably identify UIPI as the cause.

A full `SendInput` count means the input events were accepted into the system input stream. It does **not** prove that Notepad inserted the text.

### 3.3 Mechanisms deliberately excluded from the first realization

- **Clipboard paste:** excluded because it changes shared clipboard state and can overwrite user data; preserving and restoring the clipboard introduces additional state, races, and side effects.
- **UIA `ValuePattern.SetValue` or whole-document assignment:** excluded because it can replace the document value rather than insert at the current caret, and therefore does not directly satisfy the operation contract.
- **Direct window-message or process-memory manipulation:** excluded because it bypasses the normal focused-input behavior and would require a separate compatibility and safety justification.
- **Automatic focus activation or caret repositioning:** excluded by the functional contract.

These exclusions do not prohibit considering another mechanism in a later design if evidence shows the proposed mechanism cannot meet an essential requirement. Any replacement must preserve the same semantic contract.

## 4. Target identity and observation model

### 4.1 Document identity rule adopted for the experiment

The target must be identified through the Notepad process, top-level window, and UIA editor element. A window title alone is insufficient.

When the Notepad variant exposes multiple tabs within one window, the active tab/document relationship must also be established. If the active document cannot be distinguished unambiguously, the experiment is blocked. A separate document identifier is not required when the tested variant has one document per identified window and the process/window/editor combination uniquely identifies it.


The adapter should identify the target using a combination of:
- process identity (including executable identity and process ID);
- top-level window handle;
- the UIA identity of the active document/editor element (including its runtime identity while valid);
- active-tab/document relationship when the tested Notepad variant uses tabs;
- current foreground window and focused UIA element.

Window title alone is insufficient: it can change and may not uniquely identify a document. A process name alone is also insufficient when multiple Notepad instances or documents exist.

The exact identity fields are a technical representation decision. The semantic result returned to the core must distinguish:
- application identity;
- document identity;
- editor/control identity;
- whether the target is currently foreground and focused;
- whether the identity is still valid.

An observation snapshot must provide, at minimum:
- target identity and evidence;
- observation timestamp and freshness;
- document text, complete rather than silently truncated;
- insertion position derived from the valid, degenerate `TextPattern.GetSelection` range, in a documented logical text-index convention;
- selection state: `empty`, `non-empty`, or `unknown`;
- editability: `editable`, `not editable`, or `unknown`;
- focus/foreground state;
- provider/pattern availability and any errors.

The core must not treat missing values as empty text, an empty selection, or an editable document.

### 4.2 Selection and insertion-position determination

The candidate UIA procedure is:
1. Obtain the editor's `TextPattern`.
2. Read `GetSelection`.
3. Require exactly one valid range representing the current insertion point.
4. Determine whether that range is degenerate (zero length). A non-degenerate range means a non-empty selection and blocks the operation.
5. Determine the insertion offset from the selection range's document-relative start/end position and validate that it is within the observed document text.

`TextPattern2.GetCaretRange` may be queried for diagnostics when available, but neither its `IsActive` value nor its returned range is a precondition or a required cross-check. The tested Notepad provider returned a range while `IsActive` remained `False`, including when a selection was visibly present; that result was not reliable evidence of caret activity.

If `GetSelection` is unavailable, does not return exactly one valid range, or its endpoints cannot be resolved reliably, the relevant state is unknown and execution is blocked. A null range is not evidence of an empty selection.

### 4.3 Document content and editability

Read the full document through the UIA document text range. The adapter must detect truncation, provider failure, or incomplete retrieval. A partial visible-text range is not a substitute for the full document baseline required by the functional contract.

Read the text range's `IsReadOnly` attribute and relevant control enabled state. If the provider does not report editability reliably, do not infer it from the fact that text appears on screen.

The first experiment should prefer modest document sizes for practical validation, but must not silently truncate or redefine the functional contract. If a technical/resource limit is reached, return an explicit unsupported/blocked result.

### 4.4 Line-ending representation

The experiment distinguishes two explicit policies:

- **Exact:** compare the observed text representation without line-ending conversion.
- **UiAObserved:** use the representation returned by the UI Automation provider as the comparison representation, while retaining the fixture's original bytes and recording the observed representation.

No implicit conversion between CR, LF, and CRLF is permitted. The tested Notepad provider exposed isolated CR characters for a document whose status bar identified the file format as Windows (CRLF). This is an observed provider representation difference, not a general rule about Notepad storage or the semantic contract of `text.insert`.

The experiment must record fixture bytes, decoded text, provider-observed text, and the selected policy. Any discrepancy from the declared policy is reported, not silently corrected.

### 4.5 Logical insertion position

The core needs a stable logical insertion position relative to the observed document text, not a screen coordinate.

The adapter must translate UIA text-range endpoints into a documented logical offset and verify that the offset is within the observed document. The indexing convention must be explicit about UTF-16 code units versus Unicode scalar values and line-ending normalization. The core must not compare offsets produced under different conventions.

If a reliable logical position cannot be derived, the operation is not ready.

## 5. Proposed execution protocol

The coordinator follows this sequence:

1. **Resolve target.** Identify exactly one supported Notepad document/editor. Do not activate another window or tab.
2. **Observe baseline.** Capture target identity, full text, caret, selection, editability, focus, and timestamps.
3. **Evaluate readiness.** Require all essential facts to be known and compatible; require exactly one valid degenerate selection range, a valid insertion offset, an editable document, current authorization, and a validated implementation profile.
4. **Re-observe immediately before actuation.** Confirm the same target identity, same full document text, same insertion offset derived from `GetSelection`, exactly one valid degenerate selection range, editability, foreground window, and focused editor. Any material difference invalidates readiness.
5. **Build input sequence.** Encode the requested payload using the validated character and line-break mapping. Do not modify the clipboard or document state as preparation.
6. **Submit once.** Call `SendInput` once for the complete sequence. Do not retry on timeout, missing acknowledgment, zero count, or partial count.
7. **Observe after actuation.** Re-identify the target and read the full document, caret, selection, and focus again.
8. **Verify.** Compute the expected document by inserting the requested logical text at the observed baseline caret position. Compare the complete actual document with that expected result, applying only the line-ending equivalence explicitly permitted by the functional contract.
9. **Classify and record.** Report `Succeeded` only when all required postconditions and preservation invariants are established. Otherwise use the functional outcome classifications and preserve the evidence.

The pre-actuation re-observation narrows the time-of-check/time-of-use window but cannot eliminate it. Generic desktop input is not a transaction bound atomically to a particular document. If target continuity cannot be established immediately before injection, the adapter must refuse to act. If continuity is lost during or after injection, it must stop further input where possible and classify from a fresh observation.

## 6. Verification strategy

Given baseline document text `D`, logical caret offset `p`, and requested text `T`, the expected logical result is:

`Expected = D[0:p] + T + D[p:]`

Verification requires:
- the same target document identity;
- complete post-action document content;
- exact expected insertion at the established position;
- unchanged prefix and suffix;
- no unexpected duplicate or additional content;
- no prohibited selection replacement or unrelated edit.

If the provider's text representation normalizes line endings, normalize only the line-ending representation permitted by the functional contract. Do not normalize spaces, punctuation, ordering, or other meaningful characters.

A successful API return is execution evidence only. A visible fragment or partial text read is partial evidence. If full post-action content or target identity cannot be established, success cannot be claimed.

## 7. Failure handling and outcome mapping

| Technical condition | Required behavior |
|---|---|
| No unique Notepad target/editor | Do not execute; report target unresolved. |
| UIA pattern unavailable or provider error | Treat affected facts as unknown; do not execute. |
| Selection non-empty or unknown | Do not execute. |
| `GetSelection` unavailable, invalid, ambiguous, non-degenerate, or inconsistent with the observed document | Do not execute. |
| Editability unknown or read-only | Do not execute. |
| Foreground/focused target mismatch | Do not activate or focus it; do not execute. |
| Modifier key already down | Do not inject; wait for a fresh observation. |
| Baseline changes before injection | Discard readiness and observe again; do not reuse stale state. |
| `SendInput` reports full count | Observe and verify; do not yet report success. |
| `SendInput` reports zero or partial count | Observe immediately; classify from actual state; never resend blindly. |
| Post-action target cannot be identified | Outcome is indeterminate unless other evidence establishes the result. |
| Actual document differs from expected | Classify as failed, partially applied, or indeterminate according to observed evidence; do not auto-correct. |

The technical adapter must preserve the distinction between:
- refusal before any input was submitted;
- API-level submission with no confirmed document effect;
- partial input submission;
- observed partial document modification;
- complete verified insertion;
- indeterminate result.

These distinctions map to, but do not replace, the functional outcome categories in `text-insert.md`.

## 8. Technical risks and limitations

### 8.1 UI Automation provider variability

UIA patterns and properties are provider capabilities, not universal guarantees. Notepad variants and versions may expose different control trees or text patterns. A version that cannot provide complete text, a valid selection range/insertion position, and editability evidence is unsupported for this operation until another observation mechanism is designed and validated.

### 8.2 Focus and concurrent user activity

The generic input stream targets the currently focused desktop control, not an immutable document handle. Rechecking foreground and focused identity immediately before injection reduces but does not eliminate races. The first experiment must document this limitation and test focus changes and concurrent user input. It must never compensate by stealing focus or moving the caret.

### 8.3 Integrity levels and input state

`SendInput` is subject to User Interface Privilege Isolation (UIPI). Injection may be blocked when the target runs at a higher integrity level; the API does not reliably identify UIPI as the reason. Already-held modifier keys may also interfere. The implementation must fail closed rather than elevate privileges or attempt alternate input paths automatically.

### 8.4 Text encoding and line breaks

Unicode input, supplementary characters, tabs, and line breaks require explicit tests. The implementation must not claim general text fidelity from tests limited to basic ASCII. Unsupported characters or mappings block the operation rather than being silently dropped or rewritten.

### 8.5 Document size and observation cost

UIA text-range calls cross process boundaries. Retrieving a full document is necessary for the strongest preservation check but may incur latency or provider limitations. The adapter must use bounded, explicit calls, detect truncation/failure, and never substitute a partial visible range for the full baseline.

## 9. Validation plan before implementation is considered compatible

The following tests validate the proposed mechanism, not merely the functional concept:

1. Identify the Notepad process, top-level window, active tab/document, and editor control when exactly one target exists.
2. Distinguish multiple Notepad windows and multiple tabs; reject ambiguous identity.
3. Read complete content for empty, short, multiline, and larger documents; detect failed or truncated reads.
4. Determine caret positions at document start, middle, and end.
5. Distinguish empty selection, non-empty selection, unsupported selection, and missing caret.
6. Determine editability and reject read-only/disabled states.
7. Confirm foreground and focused editor identity; reject a different foreground window or focused control.
8. Insert ASCII, accented characters, non-Latin text, and supplementary Unicode characters without loss or substitution.
9. Verify spaces, punctuation, tabs, and each supported line-ending form.
10. Confirm that insertion preserves prefix and suffix exactly and does not replace a selection.
11. Change the document, caret, selection, tab, or focus between baseline observation and actuation; verify that stale readiness is rejected.
12. Exercise concurrent user input and focus changes during the execution window; record what can and cannot be detected.
13. Simulate zero and partial `SendInput` counts; verify outcome classification and absence of text retries.
14. Test integrity-level mismatch and held modifier keys; verify fail-closed behavior.
15. For the isolated E1 experiment, confirm that the original clipboard formats are restored after temporary clipboard use; separately confirm that no save/file operation occurs.
16. Verify that API acceptance alone never produces a `Succeeded` result.

A passing result applies only to the exact tested Windows build, Notepad variant/version, provider behavior, and input conditions.

## 10. Decisions and questions still open

### Adopted technical rules for this experiment

- Use `TextPattern.GetSelection` as the authoritative source for selection state and insertion position in the tested Notepad environment.
- Treat `TextPattern2.GetCaretRange` as optional diagnostic evidence only; `IsActive=True` and cross-checking against its range are not required.
- Identify the target through process, window, and UIA editor; additionally establish the active tab/document relationship when multiple tabs share a window.
- Use the explicit `Exact` or `UiAObserved` line-ending policy; do not convert line endings implicitly.
- In the isolated insertion runner only, map an isolated CR payload character to a `VK_RETURN` key-down/key-up pair. Reject LF-containing payloads, including CRLF, before submission. This does not alter the fixture's stored or expected representation.

### Remaining technical proposals (not yet adopted)

- UI Automation as the primary observation mechanism beyond the specific tested Notepad behavior recorded above.
- Win32 `SendInput` with Unicode keyboard events for actuation.
- One complete input submission per attempt, followed by independent observation.
- No clipboard use in the ordinary B1-B7 runner path, whole-document assignment, automatic focus activation, or automatic retry. E1 is a separate diagnostic that temporarily uses the clipboard and attempts to restore it; this does not select clipboard/paste for production.

### Deferred decisions

- Production implementation language and runtime. The isolated experiment runner currently uses C#/.NET 9 with a Windows target; this does not settle the production runtime.
- Exact supported Windows build and Notepad variant/version.
- Whether the selected Notepad provider exposes the required UIA patterns and properties reliably.
- Exact UIA-to-logical-text offset mapping, including the relationship between UTF-16 offsets and provider-exposed line-ending representation.
- Exact mapping for tabs, control characters, and supplementary Unicode characters.
- Maximum practical payload/document size and API batching limits.
- Whether UIA events or low-level input observation are necessary beyond immediate re-observation.
- COM apartment/threading and lifecycle details for the chosen runtime.
- Concrete record representation and persistence.

A deferred item must be resolved before the implementation depends on it. It must not be silently guessed in code.

## 11. Consistency review against existing agreements

This proposal does not redefine the semantic meaning of `text.insert`, the core's modality independence, or the distinction between capability, implementation, provider, authorization, and procedure.

The proposed Windows mechanisms remain external application-interaction implementations. The core consumes normalized observations and execution reports; it does not depend on UIA, Win32, Notepad controls, or keyboard events.

The fail-closed behavior preserves the functional requirements when UIA cannot establish selection, insertion position, editability, target identity, or complete content. It does not weaken the operation contract to accommodate a deficient provider.

**The observation procedure has been reconciled with the experiment's measured behavior and the adopted caret-evidence decision.** `TextPattern.GetSelection` is the required source for selection state and insertion position; `TextPattern2.GetCaretRange.IsActive` is diagnostic only. The principal technical limitation remains the non-atomic relationship between desktop observation and generic input injection. This is a limitation to validate and report, not a reason to claim stronger guarantees than the mechanism provides.

## References

- Microsoft Learn — [UI Automation TextPattern2 / GetCaretRange](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationclient/nn-uiautomationclient-iuiautomationtextpattern2)
- Microsoft Learn — [TextPattern.GetSelection](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationclient/nf-uiautomationclient-iuiautomationtextpattern-getselection)
- Microsoft Learn — [TextRange.GetText](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationclient/nf-uiautomationclient-iuiautomationtextrange-gettext)
- Microsoft Learn — [SendInput](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-sendinput)
- Microsoft Learn — [KEYBDINPUT and KEYEVENTF_UNICODE](https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-keybdinput)
- Microsoft Learn — [UI Automation text and text range patterns](https://learn.microsoft.com/en-us/windows/win32/winauto/uiauto-about-text-and-textrange-patterns)


## 12. Experimental insertion runner status

The isolated harness is implemented under [`experiments/windows-notepad-insertion/`](../../experiments/windows-notepad-insertion/README.md).

It includes seven UTF-8 fixtures, strict fixture consistency checks, Notepad process/window/editor inspection, selection and caret validation, a five-second authorization-to-actuation countdown, one `SendInput` submission for each ordinary B1-B7 test, post-action document retrieval, exact comparison, outcome classification, and JSON/CSV reports. The separate D1-D3 diagnostics can submit two calls when testing call boundaries.

The harness is an implementation of the experiment protocol, not evidence that the candidate mechanism works. Its current input mapping sends isolated CR as `VK_RETURN`; LF and CRLF payloads are blocked. In particular:

- C#/.NET 9 is the runner's implementation choice only; production runtime remains open.
- UIA observations and `SendInput` have been exercised together in C1-C3 and in the B1-B5 insertion fixtures on the owner's Windows/Notepad environment. C1 and C2 passed; C3 reproduced the mixed-event substitution failure.
- The D1-D3 follow-up sequence diagnostics still require owner-side build and execution. Tabs and broader line-ending compatibility remain unverified; B6's current line-break mapping failed in the tested mixed sequence.
- The runner does not implement the general agent core, application-independent adapter contracts, capability registration, or production `text.insert`.

The ordinary B1-B7 runner and the D1-D3 diagnostics remain separate from the new E1 experiment. E1 uses the same UIA target/caret validation, temporary clipboard text, one Ctrl+V submission, post-action UIA verification, and clipboard restoration. It is an experimental candidate only; it does not establish a production input mechanism.


### 12.1 C1-C3 results: isolated input-event controls

The owner executed the three diagnostics on the tested Windows/Notepad environment:

- **C1 — Unicode only:** Passed. All 26 events were accepted; exact UIA-observed document comparison succeeded (41/41 UTF-16 units).
- **C2 — isolated Enter:** Passed. Both VK_RETURN events were accepted; exact comparison succeeded (29/29 UTF-16 units).
- **C3 — Enter followed by Unicode in one call:** Failed. All 28 events were accepted, but the 13 requested letters in INSERTED-LINE appeared as 13 repeated E characters. The line break, prefix, suffix, and total UTF-16 length were otherwise preserved.

The C3 report confirmed that target identity, document, caret, empty selection, editability, foreground, and editor focus were valid immediately before submission. It does not identify why the substitution occurs.

These observations establish that each event type works in isolation in the tested conditions, while the mixed sequence in one call reproduces the failure. They do not establish a general Windows input rule or a production-compatible mechanism.

### 12.2 Follow-up sequence diagnostics D1-D3

The runner extends --input-diagnostics with three independently authorized tests using the same initial document and caret:

- **D1:** submit isolated CR as VK_RETURN in one SendInput call, then submit INSERTED-LINE as Unicode in a second consecutive call.
- **D2:** same two calls as D1, with a 150 ms pause between them.
- **D3:** submit INSERTED-LINE followed by isolated CR in one call, reversing the event order from C3.

D1 tests whether separating the two input types into different API calls changes the result. D2 tests whether a short delay between those calls changes it. D3 tests whether the failure depends on event order within a single call. The pause is diagnostic only and does not imply a production timing requirement.

Each test uses a fresh initial document and caret, separate authorization, the existing countdown and final precondition checks, and exact post-action UIA comparison. Reports preserve each API call and its event trace separately. If a call is not started, later calls are not attempted. If a call has partial acceptance, later calls are not attempted and the document is still observed. No retry or automatic document restoration occurs.

The D1-D3 implementation is an experiment extension only. Its build and execution on the owner's Windows environment remain pending. The results will help isolate the observed input interaction; they do not settle the production input mechanism.


### 12.3 D1 result: separate Enter and Unicode submissions

The owner executed D1 using two consecutive `SendInput` calls: isolated `VK_RETURN`, followed by the 13-character Unicode payload `INSERTED-LINE`.

Both calls accepted all requested events (2/2 and 26/26), with native error code 0. The pre-submission target, document, caret, empty selection, editability, foreground, and editor-focus validations passed. The post-action UIA document preserved the prefix and suffix and had the expected total length (42 UTF-16 units), but the requested payload appeared as thirteen repeated `E` characters. D1 therefore Failed.

Separating the two input types into consecutive API calls did not resolve the substitution. This result does not identify its cause. D2 and D3 remain unexecuted; E1 was selected as a different actuation candidate rather than continuing the same input-event sequence diagnostics.

### 12.4 E1: isolated clipboard/paste candidate

E1, E2, and E3 are separate, explicitly authorized diagnostics. They do not change the ordinary B1-B7 runner or the `text.insert` semantic contract.

The tests use the same initial document and caret as C1-C3/D1-D3. E1 inserts plain ASCII `INSERTED-LINE`; E2 inserts a fixed Unicode payload containing Latin diacritics, symbols, and supplementary characters without line breaks; E3 inserts two ASCII lines separated by a CRLF clipboard payload. Each test captures the current WPF clipboard data object and its available formats, stages and reads back the exact Unicode text, revalidates the Notepad target and focus after clipboard staging, sends Ctrl+V at most once, restores the captured clipboard data object in a `finally` path, and verifies the complete document through UIA. E3 records the CRLF clipboard payload separately from the CR representation observed by UIA; no runtime normalization is performed.

The owner executed E1, E2, and E3 successfully on the tested Windows/Notepad environment. Each complete-document comparison matched exactly, and clipboard format-list restoration was confirmed. E2 additionally covered the fixed Unicode payload; E3 covered one CRLF line break. These results apply only to those payloads and that environment. Format-list equality is a limited restoration check; it is not a byte-for-byte guarantee for proprietary or delayed-rendered formats.

Clipboard staging revalidation was added after review identified that focus could change between the original validation and the global Ctrl+V submission. The new snapshot checks target identity, document text, caret, empty selection, editability, foreground window, and focused editor against the pre-staging snapshot. If any check fails or is unknown, paste is skipped. The owner rebuilt the updated branch successfully and repeated E3 with the guard: Ctrl+V accepted 4/4 events (native error 0), the clipboard payload readback was exact, the complete UIA-observed document matched exactly, and clipboard format-list restoration was confirmed. Run ID: `20261213-122447-954`. This does not adopt clipboard/paste as the production mechanism.

### 12.5 Clipboard staging revalidation

A review identified a time-of-check/time-of-use gap: the initial foreground/focus validation occurred before the clipboard snapshot, replacement, and readback, while Ctrl+V is global input. The E1/E2/E3 diagnostic now takes another UIA snapshot after the clipboard payload has been staged and read back, immediately before submitting Ctrl+V.

The second validation compares the same target identity, complete initial document, caret position, single empty selection, editability, foreground window, and focused editor against the pre-staging snapshot. If any required value is failed or unknown, the paste is skipped, the outcome remains `NotExecuted`, and the original clipboard restoration path still runs. The report retains this staging snapshot and its individual validation results.

This narrows the race window but does not make global keyboard input atomic with the target document or eliminate a focus change between the final observation and `SendInput`. The updated code has been built and E3 has been repeated successfully on the owner's Windows/Notepad environment (run `20261213-122447-954`). This validates the guard in that execution; it does not eliminate the residual race or adopt clipboard/paste as the production mechanism.
