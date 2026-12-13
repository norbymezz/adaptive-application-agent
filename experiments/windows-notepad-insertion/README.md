# Windows Notepad insertion experiment

## Status

Experimental runner for the isolated characterization of Unicode text insertion in Windows Notepad.

- Runtime: .NET 9, Windows.
- Observation: UI Automation, reusing the behavior characterized by `windows-notepad-discovery`.
- Ordinary B1-B7 input candidate: Win32 `SendInput` with `KEYEVENTF_UNICODE`; isolated CR is mapped to `VK_RETURN`.
- Separate E1-E6 diagnostic candidates: temporary Unicode clipboard text followed by Ctrl+V, then clipboard restoration or guarded non-execution.
- E4-E6 have been executed on the owner's Windows/Notepad environment; results and unresolved limitations are recorded in the corresponding sections below. No production `text.insert` implementation is claimed.
- E1 (ASCII) and E2 (Unicode, no line breaks) passed on the owner's Windows/Notepad environment with exact full-document comparison and clipboard-format-list restoration.
- E3 (one CRLF line break in an ASCII clipboard payload) passed on the owner's Windows/Notepad environment. Ctrl+V accepted 4/4 events (native error 0); clipboard readback matched the exact CRLF payload; the complete UIA-observed document matched exactly with the inserted line break exposed as CR; clipboard format-list restoration was confirmed. Run ID: `20261212-220519-471`.
- The post-staging target/focus revalidation guard was subsequently built and exercised by repeating E3 successfully. Run ID: `20261213-122447-954`.
- No production `text.insert` implementation is claimed.
- The runner does not open, save, close, restore, or modify fixture documents except for the one explicitly authorized insertion.

## Contents

- `fixtures/B1-ascii` through `fixtures/B7-tabs`: independent fixtures.
- `FixtureLoader`: strict UTF-8 loading and fixture consistency checks.
- `NotepadInspector`: target, document, selection, caret, editability, and focus observations.
- `InputExecutor`: one Unicode `SendInput` call for ordinary B1-B7 tests; no retry.
- `ClipboardDiagnostics`: isolated E1-E6 clipboard/paste diagnostics; they do not change the ordinary runner path.
- `Verification`: exact document comparison and outcome classification.
- `ReportManager`: immutable per-test JSON reports and cumulative CSV summary.

## Run

From this directory in PowerShell:

```powershell
dotnet build
dotnet run -- --validate-fixtures
```

The validation-only command checks all seven fixture files and exits without requiring Notepad or sending input. To start an interactive test session:

```powershell
dotnet run
```

The interactive application first validates all fixture files. Then choose an individual test or the complete battery and select the Notepad window to inspect.

For each test, prepare Notepad manually:

1. Use an editable document.
2. Set its complete content to the fixture's `initial.txt` representation.
3. Place the caret at the fixture's `caret_offset` (UTF-16 code units).
4. Ensure there is no non-empty selection.
5. Do not leave a dialog open.

For an individual test, the runner inspects the initial state before displaying the insertion payload and requesting authorization. For a batch, authorization is requested once; each fixture is then prepared and validated independently. A failed or uncertain test stops the batch. Remaining tests are pending, not failed.

After authorization, a five-second countdown allows switching to Notepad. The runner then rechecks target identity, complete document content, caret, selection, editability, foreground window, and focused editor. If any condition is false or unknown, it does not call `SendInput`.

The runner does not bring Notepad to the foreground or move the caret. The ordinary B1-B7 path does not use the clipboard.

## Isolated input-sequence diagnostics (D1-D3)

The initial C1-C3 tests established that Unicode-only input and an isolated Enter event each pass independently, while Enter followed by Unicode in one call reproduces the substitution failure. D1-D3 isolate call boundaries, a short delay, and event ordering without changing fixtures B1-B7 or the ordinary runner path.

Run from this directory:

```powershell
dotnet run -- --input-diagnostics
```

Select exactly one test per invocation. Each test requires its own manual preparation, authorization, five-second countdown, final focus/state validation, the specified SendInput call sequence, and post-action UIA observation. A test result never authorizes the next test.

Use this exact initial document for all three tests:

```text
LINE-ONE
LINE-TWO
LINE-THREE
```

Place the caret at UTF-16 offset 17: immediately after LINE-TWO and before the existing line break preceding LINE-THREE. There must be no non-empty selection.

| Test | Submission sequence | Expected UIA-observed document |
|---|---|---|
| D1 | Call 1: isolated CR to VK_RETURN; immediately call 2: INSERTED-LINE to Unicode events. | LINE-ONE\rLINE-TWO\rINSERTED-LINE\rLINE-THREE |
| D2 | Same two calls as D1, with a 150 ms pause between calls. | LINE-ONE\rLINE-TWO\rINSERTED-LINE\rLINE-THREE |
| D3 | One call: INSERTED-LINE followed by CR; Unicode events precede the VK_RETURN pair. | LINE-ONE\rLINE-TWOINSERTED-LINE\r\rLINE-THREE |

D1 distinguishes one SendInput call from two consecutive calls. D2 tests whether a 150 ms separation changes the result. D3 tests the reverse event order in one call. The pause is a diagnostic variable, not a proposed production delay.

Each JSON report records every SendInput call separately, including requested/accepted event counts, native error, and the exact constructed event trace. It also records the initial/final snapshots, expected and actual text, exact-match result, and first differing UTF-16 position. Reports are stored under:

```text
artifacts/notepad-insertion/diagnostics/runs/<run-id>/<D1-D3>.json
```

Run D1, D2, and D3 separately, restoring the exact initial document and caret before each test. If any test is Failed, NotExecuted, or Indeterminate, stop and inspect its report before deciding whether another test should be run. No document restoration, retry, or automatic continuation occurs.

## Isolated clipboard/paste diagnostic (E1)

E1 tests a different actuation path without changing B1-B7, C1-C3, or D1-D3.

Run from this directory in PowerShell:

```powershell
dotnet run -- --clipboard-diagnostics
```

Prepare the same initial document used by C1-C3 and D1-D3:

```text
LINE-ONE
LINE-TWO
LINE-THREE
```

Place the caret at UTF-16 offset 17: immediately after LINE-TWO and before the existing line break preceding LINE-THREE. Ensure there is no non-empty selection.

E1 inserts only `INSERTED-LINE` (ASCII, no line break). After the usual explicit authorization, five-second countdown, and final UIA validation, it:

1. Captures the current WPF clipboard data object and records its available formats.
2. Places exactly `INSERTED-LINE` on the clipboard as Unicode text and verifies an ordinal exact readback.
3. Re-observes the same Notepad target through UIA immediately after clipboard staging. It revalidates target identity, complete document text, caret, empty selection, editability, foreground window, and focused editor against the pre-staging snapshot.
4. Sends Ctrl+V once through a single `SendInput` call only if every staging revalidation passes; otherwise it skips the paste and records `NotExecuted`.
5. Waits up to five seconds for the expected complete document to become observable; it never repeats the paste.
6. Restores the captured clipboard data object in a `finally` path, including when paste or observation fails.
7. Re-observes the document through UIA and compares the complete text ordinally with the expected result.

The report records the clipboard formats before and after restoration, plus the post-staging UIA snapshot and individual revalidation results. Matching format lists are a restoration check, not a byte-for-byte proof of every proprietary or delayed-rendered clipboard format. A restoration exception or format mismatch prevents E1 from being classified as Passed. The runner's main entry point is STA, as required by WPF clipboard access. Do not interact with the clipboard during the test.

E1 is deliberately limited to plain ASCII text without line breaks. E1, E2, and E3 have passed on the owner's tested Windows/Notepad environment; their payload-specific results and limitations are recorded below. The post-staging revalidation guard was also built and validated by a successful repeat E3 execution (run `20261213-122447-954`). These diagnostics do not select clipboard/paste as the production mechanism for `text.insert`.

Reports are written under:

```text
artifacts/notepad-insertion/clipboard/runs/<run-id>/E1.json
```

## Isolated Unicode clipboard/paste diagnostic (E2)

E2 extends the successful E1 path with a Unicode payload while keeping the document, caret position, paste shortcut, and clipboard-restoration procedure unchanged. It does not modify E1 or the ordinary B1-B7 runner.

Run from this directory in PowerShell:

```powershell
dotnet run -- --clipboard-unicode-diagnostics
```

Prepare exactly the same initial document as E1:

```text
LINE-ONE
LINE-TWO
LINE-THREE
```

Place the caret at UTF-16 offset 17, immediately after LINE-TWO and before the existing line break. Ensure there is no non-empty selection.

The exact payload is:

```text
áéíóú ñ Ñ ü Ü | € Ω © | 😀 𐐷 🧪 𝄞
```

There are no line breaks or tabs in this payload. It covers Latin characters with diacritics, euro and Greek/copyright symbols, and supplementary Unicode characters (including emoji and musical notation). E2 uses the same explicit authorization, five-second countdown, final UIA validation, one Ctrl+V submission, bounded observation, and clipboard restoration as E1. It compares the complete UIA-observed document ordinally against the exact expected text.

The report is stored as `artifacts/notepad-insertion/clipboard/runs/<run-id>/E2.json`. E2 passed on the owner's Windows/Notepad environment on 2026-12-12: Ctrl+V accepted 4/4 events (native error 0), the complete UIA-observed document matched exactly, and clipboard format-list restoration was confirmed. The report is `artifacts/notepad-insertion/clipboard/runs/20261212-220004-305/E2.json`. This establishes only the tested payload/configuration; it does not characterize line breaks, tabs, arbitrary Unicode, or a production insertion mechanism.

## Isolated multiline clipboard/paste diagnostic (E3)

E3 tests a single line break inside an ASCII clipboard payload. It keeps the E1/E2 target, initial document, caret, Ctrl+V path, authorization, countdown, UIA checks, and clipboard restoration procedure unchanged. It does not modify E1, E2, or the ordinary B1-B7 runner.

Run from this directory in PowerShell:

```powershell
dotnet run -- --clipboard-multiline-diagnostics
```

Prepare exactly the same initial document as E1 and E2:

```text
LINE-ONE
LINE-TWO
LINE-THREE
```

Place the caret at UTF-16 offset 17, immediately after LINE-TWO and before the existing line break. Ensure there is no non-empty selection.

The exact clipboard payload is two ASCII lines separated by CRLF:

```text
INSERTED-FIRST
INSERTED-SECOND
```

The test records the clipboard text read back and requires an ordinal exact match with the CRLF payload before sending Ctrl+V. For post-action verification, the expected UIA document explicitly represents the inserted line break as an isolated CR, consistent with the representation observed in the earlier Notepad document-inspection experiment. This is a declared test expectation, not an automatic conversion: the report records the clipboard payload, read-back text, line-ending policy, and complete UIA-observed document. Any mismatch is retained as evidence and is not normalized or retried.

The report is stored as `artifacts/notepad-insertion/clipboard/runs/<run-id>/E3.json`. E3 isolates one CRLF line break; it does not test tabs, mixed line-ending sequences, or establish a production insertion mechanism. A Passed result applies only to this tested Windows/Notepad configuration.


## Isolated tab clipboard/paste diagnostic (E4)

E4 checks whether a clipboard paste preserves tab characters, including consecutive tabs. It does not modify E1-E3 or B1-B7.

Run from this directory:

\`\`\`powershell
dotnet run -- --clipboard-tabs-diagnostics
\`\`\`

Prepare the same initial Notepad document as E1-E3:

\`\`\`text
LINE-ONE
LINE-TWO
LINE-THREE
\`\`\`

Place the caret at UTF-16 offset 17, immediately after LINE-TWO and before the existing line break. Ensure there is no non-empty selection.

The exact payload is TAB-A<TAB>TAB-B<TAB><TAB>TAB-C; each <TAB> represents one U+0009 character, not the literal marker. The runner displays escaped tabs as \`\\t\`. After authorization and the five-second countdown, it stages the payload, revalidates the same Notepad target and focus, sends one Ctrl+V, restores the clipboard, and compares the complete UIA-observed document ordinally with the expected text. It does not normalize tabs or whitespace.

The report is stored under \`artifacts/notepad-insertion/clipboard/runs/<run-id>/E4.json\`. A passing result characterizes only this payload in the tested Windows/Notepad environment.

**Owner-side execution (2026-12-13):** run `20261213-181705-290` inserted the complete tab payload exactly: the UIA-observed document matched the expected document and Ctrl+V accepted 4/4 events (native error 0). Clipboard restoration failed with `CLIPBRD_E_CANT_OPEN`; the report recorded an empty post-restoration format list. An earlier E4 execution that day had confirmed format-list restoration, so the restoration failure is intermittent. E4 is therefore only partially validated: tab insertion passed in the later run, but the full diagnostic did not.

## Synthetic multi-format clipboard restoration diagnostic (E5)

E5 tests whether the diagnostic's clipboard save/restore path preserves the contents of a known synthetic clipboard object across a paste. It does not use the user's real clipboard as the test baseline.

Run:

\`\`\`powershell
dotnet run -- --clipboard-multiformat-diagnostics
\`\`\`

Prepare the same initial Notepad document and caret position as E1-E4. The inserted payload is E5-RESTORE-CHECK.

After authorization and final Notepad validation, the runner:
1. Retains the real user clipboard object in memory.
2. Places a synthetic clipboard object containing UnicodeText, Text, HTML Format, Rich Text Format, and a custom binary format.
3. Reads and records the exact contents of those formats as the restoration baseline.
4. Replaces the synthetic clipboard with the temporary insertion payload, verifies the readback, revalidates Notepad, and sends Ctrl+V once.
5. Restores the synthetic object and compares both the available format list and the captured format contents.
6. Restores the real user clipboard object and checks its available format list.

The JSON report records the synthetic format contents before and after restoration, the real clipboard format lists before and after the test, and the complete document verification. The synthetic baseline comparison is exact for the values exposed by the WPF data object. The final restoration check for the real clipboard compares format names only; it is not a byte-for-byte guarantee for arbitrary delayed-rendered or proprietary formats. The test does not characterize every OLE clipboard provider or format.

The expected document insertion and synthetic clipboard restoration must both succeed for E5 to be Passed.

**Owner-side execution (2026-12-13):** run `20261213-182800-764` ended `NotExecuted`. The synthetic baseline exposed the five expected format names, but its exact content validation failed before clipboard staging or Ctrl+V; the document remained unchanged. The real user's clipboard format list was restored and matched its initial list. The report represents HTML and RTF payload readback as `System.String:System.Byte[]`, but this observation alone does not establish the root cause. E5's synthetic-baseline validation remains unresolved; the paste and synthetic restoration stages were not exercised. The report is stored under \`artifacts/notepad-insertion/clipboard/runs/<run-id>/E5.json\`.

## Focus-change guard diagnostic (E6)

E6 verifies that the post-staging UIA guard blocks Ctrl+V when focus has moved away from Notepad. It is expected to finish with Outcome: NotExecuted; that is the intended safe result, not a failed paste.

Run:

\`\`\`powershell
dotnet run -- --clipboard-focus-guard-diagnostics
\`\`\`

Prepare the same initial Notepad document and caret position as E1-E4. After authorization and the countdown, the runner stages E6-FOCUS-GUARD on the clipboard and pauses. When prompted, switch to another window, then return to PowerShell and press Enter. The runner observes Notepad without bringing it to the foreground. If the guard detects the changed foreground/editor focus, it must not call Ctrl+V. It then restores the clipboard and verifies that the Notepad document is unchanged.

The report is stored under \`artifacts/notepad-insertion/clipboard/runs/<run-id>/E6.json\`. The diagnostic expectation is satisfied only when the guard blocked submission, SubmissionStarted is false, the complete document is unchanged, and clipboard restoration is confirmed. The process exits successfully when those conditions hold, while the report retains Outcome: NotExecuted.

E6 verifies detection of a focus change that occurs before the final validation. It does not eliminate the residual race between the final observation and global input injection.

**Owner-side execution (2026-12-13):** run `20261213-183148-518` detected focus loss and blocked submission (`FocusLossDetected=true`, `FocusGuardBlockedSubmission=true`, `SubmissionStarted=false`). The complete document remained unchanged. Clipboard restoration failed with `CLIPBRD_E_CANT_OPEN`, so `DiagnosticExpectationMet=false` and the overall diagnostic was not passed. The focus guard behavior itself was observed to work in this run; clipboard restoration remains an independent unresolved defect.

## Fixture format

Each fixture contains:

- `initial.txt`: exact initial document content.
- `insert.txt`: exact requested insertion.
- `expected.txt`: exact expected document after insertion.
- `test.json`: fixture metadata, UTF-16 caret offset, encoding, and line-ending policy.

All text files are UTF-8 without BOM. Decoding is strict. No newline conversion, Unicode normalization, trimming, or whitespace normalization occurs. The loader verifies:

```text
expected == initial.Insert(caret_offset, insert)
```

The document prefix before the caret is restricted to ASCII in this first battery so the absolute UIA range offset maps unambiguously to the declared UTF-16 offset. Text after the caret is not subject to that offset restriction. B4 exercises supplementary characters in the inserted payload.

`Exact` compares the UIA-observed representation literally. `UiAObserved` is an explicit fixture declaration for cases where the expected file contains the provider representation established for that experiment. Neither policy authorizes implicit conversion. B6 uses isolated CR characters in its fixture files, reflecting the representation previously observed from UIA; this is an experiment-specific test input, not a general Notepad line-ending rule.

## Input and safety behavior

- Ordinary text is submitted as UTF-16 code units using Unicode keyboard events.
- Supplementary characters are emitted as their ordered surrogate code units.
- An isolated CR (`\r`) is mapped explicitly to a `VK_RETURN` key-down/key-up pair. This is an input mapping for the experiment; fixture bytes and expected UIA text remain unchanged.
- LF (`\n`), including CRLF payloads, is rejected before submission in this version. No newline conversion is performed.
- Tabs remain on the Unicode-event path and are not yet characterized.
- A held Shift, Ctrl, Alt, or Windows key blocks submission.
- The runner makes one `SendInput` call for the complete payload.
- It records requested and accepted event counts and the native error code.
- It never retries or completes a partial submission, changes focus, moves the caret, or uses the clipboard. If an odd partial event count leaves a synthetic Unicode key-down unmatched, it sends only that key's key-up as cleanup and records the cleanup result.
- Full event acceptance is not treated as proof of insertion.

## Outcome classification

| Outcome | Meaning |
|---|---|
| `Passed` | Complete post-action document exactly equals `expected.txt`. |
| `NotExecuted` | Authorization or a precondition blocked submission. |
| `Failed` | Post-action document was observed but does not match expected and no exact partial-prefix insertion was established. |
| `PartiallyApplied` | A non-empty prefix of the requested text was inserted at the declared position while original prefix and suffix remain intact. |
| `Indeterminate` | The post-action target or complete document could not be established. |

A partial `SendInput` count does not by itself mean `PartiallyApplied`; classification is based on the observed document. A full count does not by itself mean `Passed`.

## Reports

Reports are written beneath:

```text
artifacts/notepad-insertion/
  batch-summary.csv
  runs/
    <run-id>/
      B1.json
```

Each JSON report retains the initial snapshot, precondition evaluations, authorization, final pre-submission snapshot, native input result, post-action snapshot, exact verification, differences, and final outcome. The cumulative CSV is reconstructible from individual reports.

## Known experimental limitations

- The UIA document/editor identity is the combination of process, top-level window, and editor RuntimeId. If a window exposes more than one Document element, the test is blocked rather than guessing the active tab.
- Caret offsets are compared against UIA range offsets. The fixture's initial text is ASCII to avoid uncharacterized offset mappings before the insertion point.
- Generic desktop input is not atomically bound to a document. The final focus check narrows but cannot eliminate the race between observation and injection.
- The first version does not validate every Windows/Notepad version or every UIA provider.
- Tabs and untested control characters remain uncharacterized. Supplementary Unicode was exercised by E2, and one CRLF clipboard line break was exercised by E3; neither result establishes general compatibility for all payloads or Notepad versions.
- The owner-side E3 repeat validates the added staging guard on the tested Windows/Notepad configuration; it does not establish compatibility across other Windows/Notepad versions.

## Relationship to the design

The runner implements the agreed isolated experiment protocol. It does not broaden the functional contract in `docs/design/text-insert.md` and does not establish that `SendInput` is suitable for the eventual application adapter.
