# Design: first semantic operation — text.insert

## Status and scope

This document defines the functional design for the first end-to-end experimental operation of the Adaptive Application Agent: inserting user-requested text into the active document in Windows Notepad.

It is a design specification. It does not claim that the operation exists or has been implemented. It does not select a programming language, framework, automation mechanism, API, protocol, data schema, package structure, or deployment topology.

The design is constrained by the current agreements in `README.md`, `AGENTS.md`, and `docs/concepts.md`. Notepad is an experimental environment, not an architectural boundary.

### Status vocabulary

- **Agreed:** already established in the project or explicitly accepted for this operation.
- **Design definition:** a behavioral rule specified here to make the first experiment determinate. It is proposed for review as part of this design.
- **Open:** intentionally left for the later technical design because it does not change the functional contract.

## Batch 1 — Semantic operation contract

### 1. Purpose

**Agreed:** `text.insert` inserts the requested textual content into the active Notepad document at the current insertion point (the caret position).

It does not replace selected text. It does not intentionally alter any other existing document content. If the target document or insertion point cannot be established with sufficient confidence, the operation does not execute.

The operation concerns the in-memory document state. Saving the file, creating or opening files, closing the document, and other file-management actions are outside its scope.

### 2. Inputs

The operation requires the following semantic inputs:

1. **Content:** the text to insert, as determined by intent interpretation.
2. **Target context:** the application and document context to which the request applies.
3. **Insertion-point context:** evidence identifying the current caret position in that target document.
4. **Execution context:** the current relevant application state, capability knowledge, applicable constraints, and authorization.

The insertion point is contextual state, not a user-supplied coordinate. The user does not need to specify screen coordinates or an internal document offset.

The content must be determined before execution. If speech recognition, transcription, interpretation, or contextual resolution leaves material uncertainty about the text itself, the agent must clarify rather than silently choose a variant.

An empty string is not a meaningful insertion request and must not be treated as a successful no-op. Whitespace-only content is valid when that is what the user requested.

### 3. Target identity

For the initial experiment, the target is the active editable document in the intended Notepad instance.

The agent must establish that:
- the application is Notepad in the supported experimental environment;
- the relevant window/document is the one intended by the current request;
- the document is available for editing;
- the target has not changed between the observation used for resolution and the point at which execution is authorized to begin.

A window being foregrounded is not, by itself, proof that its document is the intended target. If more than one plausible target exists, the agent must not choose arbitrarily.

### 4. Preconditions

All of the following must hold immediately before execution:

- The requested content is sufficiently determined.
- The target application and document are identified with sufficient confidence.
- The target document is editable and not in a state that prevents insertion.
- The current insertion point is established for that document.
- No non-empty text selection is active.
- The relevant application state has not materially changed since it was observed and resolved.
- A compatible, characterized execution implementation is available for the current context.
- The operation's required effects and limitations are understood.
- The user has authorized this insertion, and that authorization still applies to the current target, content, and scope.
- No applicable policy, obligation, or safety constraint blocks execution.

A failed or unknown precondition blocks execution. The agent must not convert missing evidence into an assumption of readiness.

### 5. Selection rule

A non-empty selection is a blocking condition.

The operation must not use insertion as an implicit replacement command. It must not delete, overwrite, or replace selected content. The first experimental design does not attempt to infer whether a selection was accidental or whether the user intended replacement.

If the selection state cannot be determined, it is treated as unknown, not as absent. The agent must obtain sufficient evidence or ask the user to resolve the state before proceeding.

A collapsed selection (zero-length selection) is equivalent to a caret position only when the position itself is reliably established.

### 6. Effects

The intended effect is the insertion of the requested content at the established caret position.

Let the pre-operation document content be represented as a sequence of logical text units, and let the established insertion position divide it into a prefix and suffix. The intended post-operation content is:

`prefix + requested_content + suffix`

The prefix and suffix must retain their original values and relative order. No other document content is intentionally changed.

The operation does not promise persistence to disk. A successful in-memory insertion does not imply that the document has been saved.

The content is interpreted as text, not as commands. Text observed in the document must never be executed or treated as an instruction to the agent merely because it resembles one.

#### Text fidelity

The semantic requirement is to preserve the requested textual content, including meaningful spaces, punctuation, and line breaks. The design does not authorize paraphrasing, normalization of wording, omission, or addition.

A platform-specific representation of line endings may differ from the user's input representation. Such representation differences are acceptable only if the resulting document has the same logical line-break content and no text is lost, added, or reordered. Any other transformation is a fidelity failure.

The operation must not silently append an extra newline, trim whitespace, normalize punctuation, or alter character case.

### 7. Postconditions

The operation may be considered successful only when all applicable postconditions are established:

- The requested content appears in the target document.
- It appears at the insertion position resolved before execution.
- The original prefix and suffix are preserved in value and order.
- No selected content was replaced.
- No unrelated document content was modified.
- The observed result is attributable to this operation rather than an unrelated concurrent change.

The document may remain modified and unsaved. Saving is neither a postcondition nor an implied follow-up action.

### 8. Result classification

The operation must produce a semantic outcome that distinguishes at least:

- **Succeeded:** all required postconditions are supported by sufficient evidence.
- **Not executed:** a precondition or authorization requirement was not met.
- **Failed:** evidence establishes that the intended effect did not occur or that an unintended effect occurred.
- **Partially applied:** some, but not all, requested content was inserted or the resulting document violates a required invariant.
- **Indeterminate:** available evidence cannot establish whether, how much, or where the content was inserted.

These outcomes must not be collapsed into a simple success/failure flag when doing so would hide uncertainty or partial effects.

## Batch 2 — Operational lifecycle and state control

### 9. Functional sequence

The first end-to-end operation follows the project's general cycle:

1. **Interpret the request.** Resolve the requested content and the intended outcome.
2. **Observe the environment.** Identify the relevant Notepad instance, document, editability, current content context, caret, selection state, and other conditions relevant to insertion.
3. **Resolve the operation.** Select the semantic operation `text.insert` and an implementation known to satisfy its contract in the observed context.
4. **Evaluate readiness.** Check preconditions, applicable constraints, capability compatibility, and authorization.
5. **Establish execution readiness.** Confirm that the target and insertion context remain valid immediately before acting.
6. **Execute.** Request the bounded insertion effect.
7. **Observe again.** Obtain post-action evidence from the target document.
8. **Verify.** Compare the observed result with the expected effect and invariants.
9. **Record.** Preserve the relevant intent, observations, decisions, execution result, and verification evidence.

The sequence is functional, not a prescription for separate software modules or a fixed technical pipeline. Observation and verification may require more than one observation. If new evidence invalidates an earlier determination, the agent must reassess before proceeding.

### 10. Observation requirements

The initial design requires enough information to establish:

- target application identity;
- target document identity within the current application context;
- whether the document is editable;
- whether a non-empty selection exists;
- the caret's logical position in the document;
- sufficient document content or contextual evidence to verify the intended insertion;
- whether relevant state has changed since the observation used for planning.

The design does not prescribe how these facts are observed. It does require that the evidence be appropriate to the determination being made. A visual indication may be sufficient for some facts but insufficient for exact content preservation.

### 11. State freshness and concurrent change

Observations are time-bound evidence. A previously observed caret position, selection state, focus state, or document content must not be assumed to remain valid indefinitely.

If the user or another process changes the target document, moves the caret, changes the selection, switches the active document, or changes relevant application state after observation but before execution, the agent must invalidate the affected determinations and observe again.

If a material change occurs during execution, the agent must not continue as though the original preconditions still held. It must stop further action when safely possible, observe the resulting state, and classify the outcome.

The agent must not attempt to restore focus, move the caret, or alter a selection as an unapproved side effect merely to make the operation executable. Such preparatory actions require their own defined scope and authorization if they are introduced in a later design.

### 12. Focus and target continuity

The target document must remain the target throughout the operation. A focus change is material when it could redirect input to another application, window, control, or document.

If target continuity cannot be established, execution must not begin. If continuity is lost after execution begins, the agent must stop issuing further input and determine what effect, if any, occurred.

The initial operation does not include searching for another document, opening a new one, switching among multiple candidate documents, or recovering a previous editing session.

### 13. Execution boundary

Execution is limited to causing the requested text to be inserted once at the established insertion point.

The operation does not include:
- selecting or deleting existing text;
- moving the caret to a different location;
- changing document formatting or settings;
- issuing save, save-as, close, or file-creation commands;
- responding to unrelated dialogs;
- executing text found in the document;
- performing additional edits to compensate for an uncertain result.

Any such behavior would require a separate operation, procedure, or explicit extension of scope.

## Batch 3 — Capability, compatibility, and authorization

### 14. Semantic operation and concrete implementation

`text.insert` is a semantic operation, not a keyboard command or an application-control technique.

The operation may have one or more concrete implementations supplied by external application-interaction components. The core resolves the semantic request against the capabilities available in the current context; it does not depend on a particular automation technology.

A concrete implementation is suitable only when its known behavior satisfies the requirements relevant to this invocation. The existence of a mechanism capable of sending text does not establish that it can preserve the target, caret position, selection state, content fidelity, or verification requirements.

### 15. Capability knowledge and readiness

The agent must keep distinct:

- **Capability existence:** whether an implementation can perform text insertion.
- **Knowledge status:** whether the implementation has been identified, characterized, and validated.
- **Current applicability:** whether it is compatible with this application, document state, content, and environment.
- **Readiness:** whether all invocation-specific preconditions currently hold.
- **Authorization:** whether this particular action is permitted.

A hypothesized or merely identified capability is not sufficient for an operation whose effects and limitations are not yet understood. The first experiment requires a characterized implementation and validation evidence appropriate to the contract.

Validation is scoped. Evidence that an implementation works in one Notepad version, environment, or state must not automatically be generalized to every context.

### 16. Compatibility requirements

For this operation, compatibility must be evaluated against at least:

- correct target application and document;
- insertion at the established caret position;
- refusal to replace non-empty selections;
- preservation of surrounding content;
- fidelity of requested text, including spaces and line breaks;
- bounded effects without implicit saving or unrelated edits;
- ability to return execution information and sufficient evidence for verification.

An implementation that can insert text but cannot establish or preserve one of these essential conditions is not fully compatible with the first experiment.

Partial compatibility must be represented honestly. It may be used only if the unmet requirement is genuinely optional for the current invocation; the essential requirements above are not optional for claiming successful completion of this operation.

### 17. Authorization scope

The user's request to insert specified text authorizes only the insertion described by the resolved goal, subject to the project's policy and authorization model.

The authorization is bounded by:
- the resolved target document;
- the requested content;
- the established insertion position;
- the defined insertion effect;
- the current execution context.

It does not authorize replacement of selected content, edits elsewhere, saving, file creation, opening or closing documents, responding to unrelated dialogs, or other consequential actions.

If the target, content, insertion point, or intended effect changes materially, the existing authorization must be reevaluated. Authorization must not be inferred from technical capability, prior successful use, or the mere presence of an active window.

## Batch 4 — Verification, failure, and recovery

### 18. Verification principle

Issuing an execution request, receiving an acknowledgment from an execution mechanism, or observing a brief visual change does not by itself prove that the document contains the requested text correctly.

Verification must evaluate the actual post-operation state against the expected effect and the preservation invariants.

### 19. Evidence levels

The design distinguishes evidence by what it can establish:

- **Strong content evidence:** a post-action observation of the document content, with sufficient context to establish the inserted text, its location, and preservation of the surrounding content. Where a reliable pre-action baseline exists, compare the relevant before-and-after content.
- **Partial evidence:** evidence of a state change or visible text that does not establish the complete requested content, its exact location, or preservation of surrounding content.
- **Execution-only evidence:** confirmation that an input or execution request was issued or accepted, without observing the resulting document state.
- **Contradictory evidence:** observation showing missing, altered, duplicated, misplaced, or otherwise unexpected content.

Only evidence sufficient to establish all required postconditions supports the **Succeeded** outcome. Partial or execution-only evidence cannot be promoted to success by assumption.

### 20. Before-and-after comparison

When sufficient content observation is available, verification should establish:
- the pre-operation document content and insertion position;
- the expected content obtained by inserting the requested text at that position;
- the actual post-operation document content;
- whether the actual result matches the expected result;
- whether any unrelated difference occurred.

The comparison must account for an explicitly accepted platform representation of line endings, but must not disregard differences in meaningful text, whitespace, ordering, or content.

If a complete pre-operation baseline is unavailable, the agent may still verify the insertion when other evidence is sufficient, but it must not claim preservation of unobserved content. The result must be qualified or classified as indeterminate if a required invariant cannot be established.

### 21. Failure and uncertainty handling

| Condition | Required behavior |
|---|---|
| Application or document cannot be identified | Do not execute; request clarification or further observation. |
| Caret position is unknown | Do not execute. |
| Non-empty selection exists | Do not execute; do not replace it. |
| Selection state is unknown | Treat as a blocking condition. |
| Document is not editable | Do not execute. |
| Target or document changes before execution | Invalidate affected observations and resolve readiness again. |
| Focus or target continuity is lost | Do not continue sending input; observe the state and classify the result. |
| Execution is rejected before any effect | Record non-execution/failure; reassess only if conditions materially change. |
| Insertion is partial | Stop; record the partial state; do not blindly resend the full text. |
| Result is uncertain | Classify as indeterminate; observe before considering any further action. |
| Verification evidence is insufficient | Do not claim success. |
| Unrelated content changed | Classify as failure or partial application according to the observed effect; preserve evidence. |

### 22. No blind retries

An uncertain insertion must never be retried automatically by sending the entire text again. The first attempt may have succeeded even if its acknowledgment or verification was lost; repeating it could duplicate content.

Before any retry or corrective action, the agent must:
1. observe the current document state;
2. determine whether none, some, or all of the requested text is present;
3. determine whether the original insertion point and surrounding content can still be established;
4. reassess authorization and readiness for the proposed next action.

A retry is not automatically authorized by the original request if it could produce a different or additional effect. If the current state cannot be established, stop and report uncertainty rather than risk duplication.

### 23. Recovery boundary

The first experiment does not define automatic rollback, deletion of partially inserted text, reconstruction of the prior document, or compensating edits.

Such actions may have greater consequences than the original insertion and require separately defined capabilities, evidence, and authorization. The safe default after an unexpected effect is to stop, observe, preserve the state, and report what is known.

## Batch 5 — Coordination, traceability, and experiment acceptance

### 24. Relationship to goals, tasks, and plans

The user request establishes a goal whose completion condition is the verified insertion of the specified text into the intended document at the established caret position.

The task is the bounded work required to pursue that goal. The plan may contain the semantic operation `text.insert` and the necessary observation, readiness evaluation, execution, and verification activities.

The semantic operation must not absorb unrelated work such as saving a file or navigating among documents. If the interpreted request includes additional outcomes, they must be represented as additional goals or operations with their own requirements and authorization.

### 25. Completion criteria

The goal is complete only when:
- the intended target document is established;
- the requested content is sufficiently determined;
- the insertion occurred at the intended caret position;
- the original surrounding content is preserved;
- no prohibited replacement or unrelated modification occurred;
- sufficient evidence supports these conclusions.

An execution request without adequate verification is not goal completion. An indeterminate or partial result must remain distinguishable from success.

### 26. Traceability record

The operation's record should preserve, at the semantic level:

- the original user request and the interpreted content;
- the goal and its completion conditions;
- the target application/document determination and its evidence;
- relevant pre-action observations, including caret and selection state;
- the capability and concrete implementation selected, including its knowledge/validation status and applicable scope;
- compatibility and readiness determinations;
- authorization basis and bounded scope;
- the execution request and reported execution result;
- post-action observations and their provenance;
- verification criteria, comparison, evidence strength, and outcome;
- failures, uncertainties, interruptions, and any subsequent user direction.

This is a conceptual record of relevant facts and relationships. It does not define an event format, database schema, logging framework, retention period, or persistence technology.

Records must distinguish observed facts from inferred conclusions and hypotheses. They must not state that an action succeeded merely because it was attempted.

### 27. Learning boundary

The first experiment may produce evidence useful for evaluating a concrete implementation and its compatibility conditions.

It does not authorize the agent to learn and reuse an unverified procedure automatically. Any generalized capability knowledge must retain its provenance, validation scope, limitations, and status. A successful invocation in one context is not proof of universal compatibility.

### 28. Initial experiment boundaries

Included:
- Windows as the experimental operating system;
- Notepad as the initial target application;
- one active, identifiable, editable document;
- one text insertion at the current caret position;
- no replacement of non-empty selections;
- post-action observation and verification;
- traceable outcome classification.

Excluded:
- creating, opening, saving, or closing files;
- selecting or replacing text;
- editing multiple documents;
- navigating to another insertion position;
- rich-text formatting or non-text content;
- multi-step editing procedures;
- automatic rollback or correction;
- automatic procedure learning;
- arbitrary exploration unrelated to the active goal.

These boundaries constrain the experiment, not the general architecture.

### 29. Acceptance criteria for the first experiment

The design is ready to inform technical design when the following behaviors can be tested without inventing missing functional rules:

1. Correct insertion into an identified document with a known caret and no selection.
2. Exact preservation of requested text, including meaningful whitespace and line breaks.
3. Preservation of pre-existing prefix and suffix content.
4. Refusal to act when a non-empty selection exists.
5. Refusal to act when selection or caret state is unknown.
6. Refusal to act when the target document is ambiguous or not editable.
7. Reassessment when the target, caret, selection, focus, or document changes before execution.
8. Detection and honest classification of partial insertion.
9. No blind retry when execution or verification is uncertain.
10. No claim of success from execution acknowledgment alone.
11. No implicit save, file operation, replacement, or unrelated modification.
12. A traceable record that distinguishes request, interpretation, observation, capability, authorization, execution, and verification.

Passing these criteria in a concrete implementation would establish verified behavior only for the tested implementation and conditions. It would not establish universal support for Notepad versions, other applications, or other execution mechanisms.

## Open questions intentionally deferred

The following are implementation or later-design questions, not gaps in the functional contract:

- Which application-observation mechanism establishes document identity, content, caret, selection, and editability?
- Which execution mechanism performs insertion while satisfying the contract?
- How are observations and execution results represented and exchanged?
- How is the relevant pre-action content baseline obtained and how much content must be observed?
- What technical strategy establishes target continuity and detects concurrent changes?
- How are capability validation scope and evidence persisted?
- What technical mechanism provides traceability and record retention?

These questions must be answered in the technical design without weakening the behavioral requirements above. If no available implementation can satisfy a requirement, that limitation must be reported explicitly and the design revisited rather than silently relaxing the contract.

## Relationship to existing documentation

This design specializes the existing concepts for one experimental semantic operation. It does not redefine:
- the modality-independent core;
- the distinction between primitive actions, semantic operations, and procedures;
- capability knowledge versus current applicability versus authorization;
- goal, task, and plan distinctions;
- policy and obligation handling;
- perception, execution, verification, and traceability responsibilities.

The validation scenario catalog remains the source of general behavior-oriented cases. This document adds operation-specific acceptance criteria; it does not claim that those criteria are implemented or that the catalog has been expanded.

## Review summary

The design's central invariant is:

**Insert the requested text once, into the intended active document, at the established caret position, without replacing selected content or altering unrelated content; claim success only when sufficient post-action evidence establishes that result.**

Any technical realization must preserve this invariant or explicitly report which requirement it cannot satisfy.
