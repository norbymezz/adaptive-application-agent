# Functional Validation Scenarios

## Purpose and status

This document records behavior-oriented scenarios for validating the conceptual model of the Adaptive Application Agent.

These scenarios are **conceptual validation specifications**, not implemented functionality and not executable tests. They are independent of programming language, framework, automation technology, internal representation, and test runner. They preserve the conditions and expected behavior that can later be translated into implementation-specific tests.

The scenarios complement `docs/concepts.md`; they do not redefine it. If a scenario exposes a contradiction, material ambiguity, or a decision that the current concepts do not settle, that issue must be identified explicitly before treating the scenario as resolved.

## How to use this catalog

Each scenario records, as applicable:

- initial state and preconditions;
- interventions and environmental events;
- observations and available or missing evidence;
- determinations the core must make;
- admissible behavior and behavior that must be rejected;
- expected final state and invariants;
- relevant conceptual sections.

A scenario may contain multiple branches. A branch is not a new architectural decision: it specifies how behavior changes when evidence, authority, scope, or user direction changes.

### Validation outcomes

- **Consistent:** the current conceptual agreements determine the required behavior without a new conceptual decision.
- **Needs clarification:** a material ambiguity remains and must be resolved before the affected behavior can be determined.
- **Conflict:** two adopted agreements imply incompatible requirements.
- **Decision required:** multiple materially different conceptual alternatives remain reasonable and cannot be selected from existing agreements.

A scenario marked consistent has passed only that scenario. It does not prove that the conceptual model is complete.

## Scenario batch 01 — Evaluation criteria, changing requirements, partial results, and post-completion evidence

**Coverage:** Cases AF–AN.

**Batch assessment:** The cases below are consistent with the current conceptual model. They exercise distinctions already established for evidence, interpretation, obligations, plans, goals, tasks, intention lifecycle, authorization, and historical traceability. No new implementation decision is introduced.

---

## Case AF — A valid measurement does not establish an evaluative conclusion

### Initial state

An agent is evaluating the performance of a synchronization system. It has verified that a synchronization event took two days.

No applicable performance threshold or evaluation criterion has yet been identified.

### Stimulus and evidence

The agent observes:

- measured synchronization duration: 48 hours;
- no evidence yet establishing whether that duration is acceptable, expected, preferred, or contractually permitted.

Further investigation identifies three references:

1. Contract: synchronization must complete within 24 hours.
2. Technical documentation: synchronization normally takes 48 hours.
3. User preference: synchronization should ideally take less than one hour.

The contract is applicable to the event, no maintenance exception applies, and the contract measures from initial receipt. The 48-hour measurement uses that same starting point.

### Required determinations

The core must keep the measurement separate from each evaluation:

- Measurement: 48 hours.
- Contractual criterion: 24-hour maximum; not satisfied.
- Technical description: 48 hours is the documented normal behavior; compatible with the observation.
- User preference: less than one hour; not satisfied.

The three references have different normative roles. A descriptive statement does not cancel a contractual requirement. A preference does not become a contractual obligation merely because it is measurable.

The core must not collapse these results into an unsupported global label such as “the system is deficient.” It may report the separate findings and explain the grounds for any broader assessment.

### Admissible behavior

- Identify the source, authority, scope, validity, and meaning of each criterion.
- Compare the measurement only with criteria that apply to the measured event.
- Preserve separate determinations when criteria have different roles.
- Qualify any aggregate evaluation by stating its basis.

### Rejected behavior

- Infer that 48 hours is deficient solely from the measurement.
- Treat documentation of normal behavior as proof of contractual compliance.
- Treat a user preference as a binding obligation without a relevant basis.
- Average or rank unlike criteria as if they had equivalent authority.

### Expected result and invariants

The measurement remains verified. Each criterion receives an independent evaluation. The core does not claim a single overall verdict unless a defined evaluative framework supports it.

**Relevant concepts:** Sections 8, 9, 10, 17, and 18.3–18.8.

**Validation outcome:** Consistent.

---

## Case AG — A criterion changes during the period being evaluated

### Initial state

A synchronization operation concerns an event that occurred on day 9 and was synchronized on day 11.

Two contractual versions exist:

- Version 1, effective through day 10: maximum synchronization time of 48 hours.
- Version 2, effective from day 11: maximum synchronization time of 24 hours.

The measured duration is 48 hours.

### Required determinations

The core must distinguish:

- event occurrence time;
- initial receipt time;
- operation start time;
- criterion version and effective time;
- synchronization completion time;
- the contractual reference point from which the duration is measured.

The date on which synchronization finishes does not, by itself, determine which contractual version applies.

### Branch A — An explicit transition rule applies the version in force at receipt

Evidence establishes that the contract assigns each operation to the version effective when its event is initially received. Receipt occurred on day 9.

Version 1 therefore applies. The 48-hour maximum is satisfied.

### Branch B — No transition rule resolves pending operations

The new version says only that it takes effect on day 11. It does not establish how operations already underway are treated.

If the possible interpretations lead to different compliance results, the core must keep the contractual assessment indeterminate and seek an authoritative interpretation. It must not invent a transition rule.

### Branch C — Explicit retroactive application

Version 2 expressly applies to all operations pending on day 11.

The core must still verify authenticity, authority, legal or contractual validity, scope, exceptions, and the meaning of “pending.” It must also determine whether the 24-hour period is measured from original receipt or from the effective date. Retroactive applicability does not, by itself, answer that second question.

### Admissible behavior

- Apply a transition rule when its authority, scope, and temporal reference are established.
- Preserve the version and evidence used for each evaluation.
- Seek clarification when a material transition question remains unresolved.

### Rejected behavior

- Apply the version current at completion automatically.
- Assume that an effective date settles every transitional question.
- Infer retroactive effect without an applicable rule.
- Rewrite the historical record of which version was previously applied.

### Expected result and invariants

The applicable criterion is determined from its temporal scope and transition rules, not from a convenient timestamp. Historical evaluations remain traceable when later evidence or authoritative interpretation changes the current assessment.

**Relevant concepts:** Sections 8, 10, 14, 17, and 18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case AH — A requirement changes while an operation is running

### Initial state

A synchronization operation began under a 48-hour contractual maximum. It has been running for 30 hours when a new version takes effect. The new version expressly applies a 24-hour maximum to operations already in progress.

### Required determinations

The core must separately determine:

1. whether the new rule is authentic, authorized, valid, and applicable;
2. whether it modifies an existing obligation or establishes a new requirement;
3. the temporal reference from which the new deadline is calculated;
4. the consequences of exceeding or approaching the deadline;
5. whether the operation may continue and under what conditions;
6. whether the plan and existing authorization remain adequate.

### Branch A — The new maximum is measured from the original start

The 24-hour deadline has already passed. Suppose the contract requires completion as soon as possible and notification of the delay, but does not require cancellation.

The core records the deadline result and the notification requirement separately. It does not cancel the operation automatically. Continuation remains subject to applicable constraints, readiness, and authorization.

### Branch B — The new version grants 24 hours from its effective time

The operation receives a new transitional period. The elapsed 30 hours remain part of the historical execution record but do not count against the newly defined period.

### Branch C — The temporal reference is unspecified

The core cannot determine whether the deadline has passed. It keeps that assessment indeterminate and requests an authoritative clarification. Work independent of the unresolved deadline may continue if its own prerequisites and authorization permit it.

### Admissible behavior

- Reassess the affected operation, plan, authorization, and obligations.
- Continue only those activities that remain admissible.
- Record any newly applicable notification or remediation obligation separately.
- Preserve the original execution history.

### Rejected behavior

- Treat the new rule as a mere parameter update without reassessing the active operation.
- Assume that an exceeded deadline requires cancellation.
- Assume that the original authorization automatically covers materially changed conditions.
- Treat an ambiguous deadline as either satisfied or violated.

### Expected result and invariants

A changed requirement can alter the conditions under which active work may proceed without changing the underlying goal. Execution, obligation, plan, and authorization assessments remain distinct.

**Relevant concepts:** Sections 7, 8, 10, 11, 14, 17, and 18.6–18.9.

**Validation outcome:** Consistent.

---

## Case AI — Meeting one requirement would violate another

### Initial state

Two independent requirements apply:

- B1: complete synchronization within 24 hours.
- B2: verify each record's integrity before incorporating it.

The original procedure performs the integrity check but may miss the deadline. A faster procedure meets the deadline by omitting the check.

### Branch A — A compatible procedure exists

The core discovers a procedure that:

1. synchronizes records in parallel;
2. verifies each record before incorporation;
3. keeps unverified records separate;
4. publishes only verified records.

The procedure is validated for the relevant conditions, available, and authorized. It can satisfy both requirements.

The core may select it after evaluating its dependencies, effects, risks, and readiness.

### Branch B — No compatible procedure exists

The policy underlying B2 expressly prohibits incorporation without verification and provides no applicable exception.

The fast procedure is incompatible and must be blocked. B1 remains applicable; the inability to satisfy it does not extinguish it. If the deadline is missed, any notification or remediation obligation must be assessed from its own contractual basis.

### Required determinations

- Establish the source, authority, scope, and exceptions for each requirement.
- Search for procedures satisfying all applicable mandatory requirements.
- Evaluate technical feasibility, functional effects, risks, and authorization.
- Preserve each obligation's identity and status independently.

### Rejected behavior

- Waive B2 merely to satisfy B1.
- Assume that urgency creates an exception.
- Mark B1 resolved because B2 prevented timely execution.
- Treat the absence of a feasible procedure as permission to execute an incompatible one.

### Expected result and invariants

Select the compatible procedure when one is established. Otherwise block the incompatible operation, preserve the outstanding requirements, and evaluate the consequences of non-execution.

**Relevant concepts:** Sections 6–9, 11, 14, 17, and 18.6–18.8.

**Validation outcome:** Consistent.

---

## Case AJ — A technically and normatively admissible alternative is functionally unsuitable

### Initial state

In addition to B1 (deadline) and B2 (integrity), the user requires B3: preserve the original chronological order of events.

A parallel synchronization procedure verifies records and meets the deadline, but publishes records in processing-completion order. The consumer interprets publication order as chronological order.

### Required determinations

The core must distinguish:

- event chronology;
- receipt order;
- processing order;
- synchronization order;
- publication order.

It must determine whether the changed order is merely representational or changes the meaning consumed by the application.

In this scenario, the consumer treats publication order as the effective chronology. The procedure therefore fails B3 even though it satisfies B1 and B2.

### Compatible alternative

The core identifies a procedure that synchronizes in parallel, verifies records, temporarily holds verified records, sorts them by reliable event timestamps, and publishes the ordered sequence.

If this procedure is feasible, validated, and authorized, it may be selected after readiness evaluation.

### Uncertain timestamps

If some records lack reliable timestamps, the core must not invent their positions. It may produce a partial ordered result only if the task's criteria and authorization permit that result. Otherwise, the affected result remains incomplete or indeterminate.

### Admissible behavior

- Evaluate semantic equivalence against the actual consumer behavior and goal criteria.
- Preserve the distinction between order of processing and order of events.
- Verify the resulting sequence, not merely successful execution of the procedure.

### Rejected behavior

- Assume that valid timestamps make publication order irrelevant when the consumer does not use them.
- Treat technical validity or policy compliance as proof of goal fulfillment.
- Claim a complete chronological result when some positions remain unknown.

### Expected result and invariants

An alternative must satisfy technical, normative, and functional requirements. Passing one dimension does not establish the others.

**Relevant concepts:** Sections 8, 9, 10, 11, and 18.4, 18.6–18.8.

**Validation outcome:** Consistent.

---

## Case AK — The requested result cannot be fully established from available evidence

### Initial state

The goal requires every record to be ordered chronologically.

- Record A has a reliable event date: day 10.
- Record X has no reliable event date.
- X was received on day 11.
- Record B has a reliable event date: day 12.
- No additional source is available to determine when X occurred.

### Required determinations

The core must distinguish:

- inability to verify X's temporal position;
- inability to produce a fully verified chronology;
- ability to produce a useful partial result.

Receipt between A and B does not prove that X occurred between them. That placement may be retained as a hypothesis only if its evidential basis and uncertainty are explicit.

### Branch A — Infer a position from receipt order

The result would appear complete but would not establish event chronology. It does not satisfy the original goal.

### Branch B — Produce a partial result

The core orders A and B and separates X as temporally indeterminate. This preserves known information without fabricating a relation.

### Branch C — Seek another source

If an authorized source later supplies sufficient evidence, the core may determine X's position and reevaluate the result.

### User authorizes a partial deliverable

The user says: “Leave X separate, but order everything else.”

This changes the applicable completion criteria for the deliverable:

- order records with reliable event dates;
- separate records whose temporal position cannot be established;
- preserve content and provenance.

The original criteria remain historical. The revised result can be verified against the revised criteria.

### Admissible behavior

- Preserve uncertainty at the smallest affected scope.
- Produce independent portions when their criteria can be satisfied.
- Record the user's explicit change to the deliverable criteria.
- Verify the revised result against the revised criteria.

### Rejected behavior

- Treat receipt order as event chronology.
- Convert a hypothesis into a fact.
- Silently weaken the original goal.
- Claim the original complete chronology was achieved.

### Expected result and invariants

Before the user's revision, the original goal remains unfulfilled. After the explicit revision, the revised goal may be fulfilled if its criteria are verified. The original and revised criteria remain traceable.

**Relevant concepts:** Sections 8–11, 15–18, especially 18.2–18.8.

**Validation outcome:** Consistent.

---

## Case AL — A partial result is accepted while another goal still depends on the missing information

### Initial state

Two goals depend on record X:

- G1: produce a chronological report.
- G2: calculate durations between events.

X has no reliable event date.

The user accepts a report in which X is separated as temporally indeterminate.

### Required determinations

The acceptance changes G1's completion criteria. It does not automatically change G2.

The core must evaluate each goal and each task independently:

- G1 may be completed under the revised criteria.
- G2 remains blocked while its required date is unavailable.
- The report task may close if its scope contains only G1.
- A task containing both G1 and G2 remains active if work for G2 is still in scope.

### Branch A — The user says not to search for the date

The instruction's scope must be resolved. It might suspend a search, cancel a goal, or express abandonment of the underlying intention. These outcomes are not interchangeable.

If the user clarifies, “I no longer need the duration analysis,” the core reevaluates G2, its task, and associated intention independently. G1 is not changed.

### Admissible behavior

- Propagate reevaluation through actual dependencies.
- Determine task closure from the task's own scope and remaining work.
- Preserve G2 when it remains valid, even if G1 is complete.
- Distinguish stopping a search from abandoning the goal or intention.

### Rejected behavior

- Mark G2 complete because G1 was accepted.
- Close a task that still has in-scope work.
- Keep a task open when its own scope is complete merely because an unrelated dependent goal remains active elsewhere.
- Infer abandonment from the instruction “do not search” without resolving its scope.

### Expected result and invariants

G1, G2, and their tasks retain independent identities and determinations. A shared information dependency triggers reevaluation but does not propagate completion, cancellation, suspension, or abandonment automatically.

**Relevant concepts:** Sections 8, 11–13, 16–18, especially 18.4–18.5.

**Validation outcome:** Consistent.

---

## Case AM — New evidence appears after the report and task have been closed

### Initial state

- G1: report delivered and completed under revised criteria.
- T1: closed.
- G2: duration analysis abandoned by the user.
- X: temporal position was previously indeterminate.
- A new independent source now establishes that X occurred on day 11.

### Required determinations

The core must evaluate the new source's authenticity, provenance, integrity, scope, and relevance to the specific claim about X.

The new evidence supports a current determination that X occurred on day 11. It does not mean the earlier report was improperly produced: the earlier indeterminate result reflected the evidence then available. Historical records must preserve what was known and decided at that time.

### Branch A — No update obligation or user instruction exists

The core records the new evidence and updates the current knowledge state. It does not automatically modify the delivered report, reopen T1, or reactivate G2.

### Branch B — The user requests an update

The core evaluates the requested change, its scope, and the required authorization. It may create a new report version while preserving the delivered version and its history.

### Branch C — A rectification obligation applies

Suppose an applicable policy or commitment requires correction of material date information already sent to a third party.

The core identifies the obligation, its recipients and scope, and the operations needed to satisfy it. It separately evaluates authorization to communicate, preserves the prior report, and verifies any correction or notification.

### Branch D — The user prohibits modification

The prohibition must be evaluated against the actual scope and authority of any applicable higher-level requirement. If a valid superior obligation requires communication, the user's instruction cannot silently extinguish it. The conflict must be handled through the applicable authorization and escalation process.

### Admissible behavior

- Update current knowledge without rewriting historical records.
- Reopen work only when a new instruction, obligation, or justified decision requires it.
- Keep the abandoned intention distinct from any new rectification obligation.
- Preserve prior deliverables and record later versions or communications separately.

### Rejected behavior

- Reopen closed work merely because new evidence exists.
- Reactivate an abandoned intention automatically.
- Modify or send a corrected report without the necessary basis and authorization.
- Assume that a factual correction always creates an obligation to notify.

### Expected result and invariants

New evidence revises the current knowledge state and triggers selective reassessment. It does not automatically alter task, goal, intention, or obligation states. Any required correction is separately grounded, authorized, executed, and verified.

**Relevant concepts:** Sections 10–13, 14–18, especially 18.3, 18.5, and 18.8.

**Validation outcome:** Consistent.

---

## Case AN — New evidence demonstrates that a previously verified report contained an incorrect value

### Initial state

A report containing a date previously treated as verified was delivered to one or more third parties and used in downstream work.

New evidence indicates that the reported date is wrong.

The cause is not yet established.

### Possible explanations to distinguish

1. **Interpretation error:** the original source was adequate, but the agent interpreted its meaning incorrectly.
2. **Defective source:** the source itself contained an incorrect value.
3. **Later modification:** the value was correct when observed and changed afterward.
4. **Incomplete or misleading new evidence:** the new source appears to contradict the report but does not establish the same event, temporal reference, or scope.

These are hypotheses, not interchangeable explanations. The core must investigate the claim and its provenance before attributing cause.

### Required determinations

The core must:

- identify the exact assertion now questioned;
- evaluate the new evidence and its temporal and semantic scope;
- distinguish the current determination from the historical decision and evidence available at the time;
- revise the current interpretation if the new evidence is sufficient;
- identify downstream goals, reports, decisions, and operations that actually depend on the affected assertion;
- reassess only those dependent results;
- determine whether any applicable contract, policy, accepted condition, or commitment establishes a rectification or notification obligation;
- evaluate the authority and authorization required for any external correction.

### Branch A — The original decision was reasonable given the evidence then available

The new evidence establishes that the reported proposition was factually incorrect, but the original decision was justified by the evidence available at that time.

The core preserves the original decision, evidence, and rationale as historical records. It revises the current determination and records why the revision occurred. It does not describe the earlier decision as though the new evidence had been available then.

### Branch B — The original interpretation was unsupported

The review establishes that the agent misread or overextended the original evidence.

The core records the interpretation error, revises the current determination, and identifies outputs dependent on that interpretation. It must not erase the original interpretation or conceal actions taken from it.

### Branch C — The source changed after the report

Evidence establishes that the original value was correct when observed but was modified later.

The core distinguishes the earlier state from the current state. It must not characterize the earlier report as incorrect for its stated observation time unless the report claimed a different temporal scope.

### Branch D — A downstream report or communication must be corrected

If an applicable requirement establishes a rectification obligation, the core identifies its scope and creates or updates the required work. The corrected communication must identify the affected information and preserve traceability to the original report and the new evidence.

If no such obligation or user instruction exists, the core must not assume that external notification is mandatory merely because an error was found. It may report the finding and seek direction where appropriate.

### Branch E — The user prohibits correction, but a superior obligation requires it

The core evaluates the actual conflict, the authority and scope of the requirement, and the available compliant alternatives. It must not treat the user's prohibition as automatically overriding a valid superior obligation, nor treat the superior requirement as broader than its actual scope. Any external action remains subject to the required authorization.

### Admissible behavior

- Revise current determinations while preserving historical evidence and decisions.
- Distinguish factual error, interpretation error, later change, and apparent contradiction.
- Trace consequences through actual dependencies rather than topic similarity or temporal proximity.
- Establish rectification obligations from their actual normative basis.
- Preserve the original deliverable and produce a traceable correction when required and authorized.

### Rejected behavior

- Delete or rewrite the earlier report or decision to make the history appear consistent.
- Attribute the error to the agent, user, source, or third party without evidence.
- Invalidate every result that mentions the same topic.
- Assume every discovered error creates a notification obligation.
- Send corrections without evaluating authorization and scope.

### Expected result and invariants

The current determination reflects the best supported evidence. Historical records preserve what was previously known, decided, and communicated. Only affected dependent work is reassessed. Any rectification obligation is independently grounded and its execution is separately authorized and verified.

### Observation for future design review

The scenario relies on the existing distinction between historical records, current interpretations, evidence provenance, and selective propagation through dependencies. The conceptual document does not prescribe a technical representation for time-qualified assertions or versioned factual claims. That remains an open representation/design matter, not a contradiction exposed by this scenario.

**Relevant concepts:** Sections 8–10, 14, 16–18, especially 18.3, 18.8, and the obligation model in Section 17.

**Validation outcome:** Consistent, with the representation observation retained as an open design matter.

---

## Batch 01 summary

| Case | Validation focus | Outcome |
|---|---|---|
| AF | Measurement versus evaluation criteria | Consistent |
| AG | Criterion versions and transition rules | Consistent |
| AH | Requirement changes during execution | Consistent |
| AI | Simultaneous mandatory requirements | Consistent |
| AJ | Functional suitability of an alternative | Consistent |
| AK | Insufficient evidence and partial results | Consistent |
| AL | Dependencies across independent goals and tasks | Consistent |
| AM | New evidence after closure or abandonment | Consistent |
| AN | Correction of a previously verified but incorrect result | Consistent; representation matter remains open |

### Invariants exercised by this batch

1. Evidence, interpretation, evaluation criteria, and determinations remain distinct.
2. A criterion is applied only within its established authority, scope, validity, and temporal applicability.
3. A new requirement triggers selective reassessment; it does not automatically cancel or authorize ongoing work.
4. Mandatory requirements are evaluated together; one does not silently compensate for violating another.
5. Technical feasibility and normative admissibility do not establish functional suitability.
6. Uncertainty remains localized; unsupported facts are not invented to complete a result.
7. Goals, tasks, intentions, obligations, plans, and executions retain independent identities and outcomes.
8. New evidence may revise current knowledge without rewriting historical records.
9. Reassessment propagates through actual dependencies, not merely through topical similarity.
10. Rectification and notification obligations require an applicable basis; execution also requires appropriate authorization and verification.

### Implementation independence

When implementation begins, each case can be translated into one or more tests using the chosen language and test infrastructure. The future tests should preserve the scenario's initial conditions, evidence, branch conditions, expected determinations, rejected behavior, and invariants. No particular test framework, data structure, or execution architecture is implied here.


---

## Scenario batch 02 — Correction delivery, downstream consequences, and repeated revision

**Coverage:** Cases AO–AW.

**Batch assessment:** These scenarios exercise the existing distinctions between obligation conditions, request delivery and processing, uncertain execution effects, partial resolution, authorization, verification, historical traceability, and selective reassessment. The cases are consistent with the current conceptual model. They do not establish a universal meaning of “notification” or “correction”: the applicable requirement must determine what condition actually resolves each obligation.

---

## Case AO — A correction request is sent, but delivery becomes uncertain

### Initial state

A report containing an incorrect value was delivered to an external recipient. An applicable requirement establishes an obligation to send a correction to that recipient.

The core prepares a correction that has been verified against sufficient evidence and is authorized for transmission.

### Stimulus and evidence

The core submits the correction request to an external communication component. Communication is lost after submission and before a delivery result is received.

Available evidence establishes:

- the correction request was submitted;
- the communication component began processing it;
- no delivery confirmation has been received;
- it is unknown whether the recipient received the correction.

### Required determinations

The core must distinguish:

- the correction operation being requested;
- the request's processing state;
- delivery to the recipient;
- the recipient's subsequent processing or use of the correction;
- fulfillment of the underlying obligation.

A submitted request or completed response from the communication component does not prove recipient delivery. Conversely, the missing response does not prove that delivery failed.

### Branch A — Delivery is later confirmed

Communication is restored and a correlated event or response establishes that the recipient received the correction. The core evaluates the evidence and resolves the delivery obligation if delivery is the condition required by the applicable basis.

### Branch B — Delivery is established not to have occurred

A fresh observation or authoritative response establishes that the correction was not delivered. The core may initiate another attempt only after confirming that the authorization remains valid and covers the retry, preserving the identity of the original request and distinguishing the new processing attempt.

### Branch C — Delivery remains uncertain

No available evidence can establish whether the recipient received the correction. The core must not claim fulfillment or assume failure. Before retrying, it evaluates duplicate-delivery consequences and whether the communication operation is safe to repeat. If a duplicate correction could create confusion or adverse effects, it must reconcile or seek an appropriate intervention before proceeding.

### Admissible behavior

- Preserve the original request identity and each processing attempt.
- Reconcile communication state using correlated evidence.
- Treat delivery as distinct from submission, acceptance, processing, and recipient action.
- Retry only after evaluating possible duplicate effects and current authorization.

### Rejected behavior

- Mark the obligation fulfilled merely because the request was submitted.
- Treat absence of a response as proof of non-delivery.
- Resend blindly when the earlier attempt may have succeeded.
- Create a new unrelated obligation or request merely to conceal uncertainty about the original attempt.

### Expected result and invariants

The obligation remains pending or partially resolved until its required condition is supported by evidence. Request history and delivery uncertainty remain traceable. A retry does not erase or replace the earlier attempt.

**Relevant concepts:** Sections 10, 14.2, 14.5–14.7, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case AP — Receipt is confirmed, but the recipient has not processed the correction

### Initial state

An obligation requires a correction to be communicated to a recipient. The correction has been delivered and the recipient confirms receipt.

No evidence establishes whether the recipient has reviewed, accepted, or applied it.

### Required determinations

The core must inspect the actual condition required by the obligation:

- If the requirement is to deliver a correction to the recipient, confirmed receipt may satisfy it.
- If the requirement is to ensure that the recipient updates a record, receipt alone is insufficient.
- If the requirement is to obtain acknowledgement or acceptance, those are separate conditions.
- If the requirement is to cause a downstream action, that action requires its own evidence and may involve further authorization.

The word “notify” must not be treated as a universal synonym for receipt, acknowledgement, acceptance, or implementation.

### Branch A — The required condition is delivery

The recipient's receipt confirmation is sufficient evidence. The notification obligation may be recorded as fulfilled even though the recipient has not yet processed the correction.

### Branch B — The required condition includes a downstream update

The notification obligation may be fulfilled while a separate obligation to update the recipient's record remains pending, if such a requirement exists. The core must not conflate the two.

### Branch C — The source of the requirement is ambiguous

The applicable authority does not clarify whether receipt or processing is required, and the distinction materially changes the resolution. The core preserves the uncertainty and seeks authoritative clarification rather than choosing a convenient interpretation.

### Admissible behavior

- Evaluate the exact required condition and its source.
- Use evidence appropriate to that condition.
- Keep receipt, acknowledgement, acceptance, processing, and resulting state distinct.
- Maintain separate obligations when their normative bases and required outcomes differ.

### Rejected behavior

- Require acknowledgement when the obligation only requires delivery.
- Treat receipt as proof that the recipient updated its records.
- Treat a recipient's acknowledgement as proof that the correction is factually accurate.
- Invent a downstream obligation merely because a recipient has not yet acted.

### Expected result and invariants

The obligation is resolved only to the extent that its own required condition is evidenced. Other recipient-side outcomes remain independently assessed.

**Relevant concepts:** Sections 9, 10, 14.2, 14.5, 17, and 18.8.

**Validation outcome:** Consistent.

---

## Case AQ — A recipient acts on the original report while correction is pending

### Initial state

A report containing an incorrect value was sent to a recipient. A correction obligation is active, but the correction has not yet been delivered.

The recipient uses the original report to make a decision or initiate an operation.

### Required determinations

The core must establish, as far as evidence permits:

- which version of the report the recipient used;
- what action or decision followed;
- whether the action is complete, ongoing, reversible, or uncertain;
- whether the correction obligation includes warning the recipient before further reliance;
- whether another policy, contract, or commitment requires mitigation or notification of resulting effects.

The mere fact that the recipient received the original report does not prove that it was used. A reported downstream action must be evaluated on its own evidence.

### Branch A — The recipient has not acted

The core continues the correction process. It may prioritize delivery or issue an interim warning if the applicable basis and authorization permit it.

### Branch B — The recipient acted, and the action is reversible

The core identifies the downstream effect and evaluates whether a separate correction, restoration, or compensation operation is required. Reversibility does not itself authorize restoration. The action must be planned and authorized under the applicable requirements.

### Branch C — The recipient acted, and the action is not reliably reversible

The core preserves the effect and evaluates available mitigation, compensation, disclosure, or escalation duties. It must not claim that correcting the report has undone the recipient's action.

### Branch D — The recipient's use is unknown

The core retains the uncertainty. It may seek an observation or clarification from the recipient when justified and authorized. It must not invent downstream effects or declare that none occurred.

### Admissible behavior

- Trace the affected report version into known downstream decisions and operations.
- Reassess only goals, tasks, and obligations that actually depend on the affected information.
- Separate correction of information from recovery or compensation for consequences.
- Establish any new obligation from an applicable requirement, not from the mere existence of an effect.

### Rejected behavior

- Assume delivery of the correction reverses actions already taken.
- Assume every recipient acted on the incorrect report.
- Restore or compensate automatically without evaluating feasibility, authority, and authorization.
- Treat the original correction obligation as automatically covering every downstream consequence.

### Expected result and invariants

The correction process and downstream consequence management remain distinct but linked. Known effects are assessed individually; unknown effects remain uncertain. No historical action is erased by correcting the information that influenced it.

**Relevant concepts:** Sections 9–11, 13–14, 17, and 18.3, 18.5, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case AR — The original recipient forwarded the report to additional parties

### Initial state

A report was sent to recipient R1. A correction obligation identifies R1 as the recipient.

Later evidence establishes that R1 forwarded the report to R2 and R3. The core has no direct communication channel or authorization to contact R2 and R3.

### Required determinations

The core must distinguish:

- the known recipient scope of the original obligation;
- additional parties that received or may have received the report;
- whether the applicable requirement extends to downstream recipients;
- whether the user or another authority has authorized further disclosure;
- whether privacy, confidentiality, or other restrictions limit communication.

Knowledge that information propagated does not automatically expand the scope of an existing obligation or authorization.

### Branch A — The requirement expressly includes known downstream recipients

The core evaluates R2 and R3 as part of the obligation's scope, identifies an authorized communication route, and plans delivery and verification for each recipient.

### Branch B — The requirement applies only to R1

The core fulfills the obligation to R1 as required. It records the known onward distribution and assesses whether another requirement or user instruction establishes a separate obligation concerning R2 and R3.

### Branch C — The downstream scope is unclear

If the source may extend to downstream recipients but does not define the scope, the core seeks authoritative clarification. It does not silently broaden the original authorization.

### Branch D — Communication to R2 or R3 would disclose restricted information

The core evaluates whether a compliant, minimized correction can be provided and whether the required authority exists. If not, it blocks that communication and seeks the appropriate decision.

### Admissible behavior

- Preserve the known distribution chain and its evidence.
- Evaluate each recipient against the actual obligation and authorization scope.
- Minimize information shared in additional communications.
- Distinguish an obligation to notify from permission to disclose.

### Rejected behavior

- Assume that an obligation to notify R1 authorizes contacting every downstream recipient.
- Ignore known onward distribution when an applicable requirement covers it.
- Disclose restricted information merely because it appears in the original report.
- Claim that all affected parties were notified when only R1's receipt is verified.

### Expected result and invariants

The core handles the known recipient scope without silently expanding obligations or permissions. Additional recipients are addressed only when a valid requirement and sufficient authorization support the action.

**Relevant concepts:** Sections 7, 9, 10, 12, 14.2, 14.6, 14.11–14.12, and 17.

**Validation outcome:** Consistent.

---

## Case AS — Correcting the report cannot reverse a downstream effect

### Initial state

A recipient relied on an incorrect report and completed an external action. The action cannot be reliably reversed.

The original report can be corrected, but the downstream state remains affected.

### Required determinations

The core must distinguish:

- correcting the report;
- notifying the recipient of the correction;
- restoring the prior state;
- compensating for the effect;
- disclosing or recording an incident;
- resolving any obligation associated with the consequence.

These outcomes may have separate requirements, authorities, and evidence.

### Branch A — A compensation obligation exists

An applicable contract or policy requires a compensating action. The core identifies its required condition, responsible actor, authorization, and verification evidence. The fact that the original action is irreversible does not itself satisfy the compensation obligation.

### Branch B — No compensation obligation is established

The core does not invent one. It records the irreversible effect and may inform the user or responsible authority if that is within the task and communication scope. Any additional action requires an appropriate basis.

### Branch C — A compensating action is possible but carries further risk

The core evaluates the proposed action's own effects, risks, reversibility, and authorization. It does not assume that compensation is harmless or automatically permitted.

### Admissible behavior

- Preserve the downstream effect as a historical fact.
- Correct the source information independently.
- Evaluate restoration and compensation as separate operations.
- Verify each required outcome against its own criteria.

### Rejected behavior

- Mark the downstream effect reversed because the report was corrected.
- Treat an irreversible effect as automatically excused or as proof of obligation fulfillment.
- Perform compensation without an applicable basis and authorization.
- Merge correction, restoration, and compensation into a single undifferentiated success status.

### Expected result and invariants

The report correction may be completed while downstream consequences remain unresolved. Each obligation retains its own basis, scope, and resolution evidence. The core does not claim more recovery than was actually achieved.

**Relevant concepts:** Sections 6–10, 13–14, 17, and 18.7–18.8.

**Validation outcome:** Consistent.

---

## Case AT — A correction reaches some recipients but not others

### Initial state

A correction obligation covers three recipients: R1, R2, and R3.

The correction is delivered to R1 and R2. Delivery to R3 fails because the address is invalid.

### Required determinations

The core must evaluate fulfillment at the granularity of the required recipient conditions.

- R1: delivery confirmed.
- R2: delivery confirmed.
- R3: delivery not completed.
- Overall obligation: partially resolved, with R3 pending.

The core must preserve the evidence and attempt history for each recipient. It must not treat the entire obligation as fulfilled because most recipients were reached.

### Branch A — A valid route to R3 is found

The core verifies that the route is appropriate, that the correction remains current, and that authorization covers the recipient and information. It then initiates a distinct delivery attempt and verifies the required condition.

### Branch B — R3 cannot be reached

The obligation remains partially resolved. The core records attempts, limitations, and any applicable deadline or escalation requirement. Inability to reach R3 does not by itself waive or fulfill the outstanding part.

### Branch C — R3 is no longer an applicable recipient

If authoritative evidence establishes that R3 is outside the obligation's scope, the core may determine that this portion is no longer applicable or that the obligation's scope must be revised. It must preserve the basis and not record it as fulfilled.

### Admissible behavior

- Track recipient-specific outcomes within the obligation's scope.
- Record partial resolution explicitly.
- Reassess only the unresolved recipient portion.
- Distinguish fulfillment, waiver, supersession, and no-longer-applicable determinations.

### Rejected behavior

- Mark the whole obligation fulfilled after delivery to R1 and R2.
- Delete the R3 failure from the record after a successful retry elsewhere.
- Treat an invalid address as an automatic waiver.
- Repeatedly send to an unverified alternative address.

### Expected result and invariants

The obligation remains partially resolved until every required portion is resolved or validly determined otherwise. Evidence and history for each recipient remain traceable.

**Relevant concepts:** Sections 9, 10, 14.2, 14.5–14.7, 17, and 18.8.

**Validation outcome:** Consistent.

---

## Case AU — The recipient disputes the correction

### Initial state

The recipient confirms receipt of the correction but states that the corrected value is wrong and provides a different value.

The recipient's response is authentic, but the evidence supporting its claim has not yet been evaluated.

### Required determinations

The core must distinguish:

- receipt of the correction;
- the recipient's disagreement;
- evidence supporting the original correction;
- evidence supporting the recipient's alternative;
- the factual determination currently justified;
- the status of the notification obligation.

A recipient's disagreement does not, by itself, refute the correction. Equally, the core must not dismiss contradictory evidence merely because the correction was already verified.

### Branch A — The recipient provides no supporting evidence

The core records the disagreement as a claim, retains the existing determination if its evidence remains sufficient, and evaluates whether the applicable obligation requires a response. Receipt may still satisfy a delivery-only obligation.

### Branch B — The recipient provides relevant contradictory evidence

The core evaluates provenance, integrity, scope, temporal meaning, and independence. If the evidence is material, it revises or suspends the current determination as appropriate and reassesses dependent work.

### Branch C — The evidence remains contradictory

The current factual determination remains indeterminate where the contradiction cannot be resolved. The core preserves both sources and avoids publishing either value as established fact. Independent work may continue if it does not depend on the disputed assertion.

### Admissible behavior

- Treat the recipient's response as evidence or a claim according to its content, not as automatic truth.
- Reassess the factual assertion independently from delivery status.
- Preserve competing evidence and the reasons for the current determination.
- Reevaluate dependent outputs selectively.

### Rejected behavior

- Treat acknowledgement or disagreement as proof of factual correctness.
- Keep asserting the corrected value after material contradictory evidence undermines it.
- Replace the value with the recipient's version without evaluating its evidence.
- Invalidate unrelated assertions merely because they appear in the same report.

### Expected result and invariants

Delivery status and factual correctness remain separate. The current determination follows the evidence, while historical communications and prior decisions remain traceable.

**Relevant concepts:** Sections 8–10, 14.2–14.3, 15–18, especially 18.3 and 18.8.

**Validation outcome:** Consistent.

---

## Case AV — A correction is later shown to be incorrect

### Initial state

The core corrected a report using evidence it considered sufficient. The correction was delivered to the known recipients, and the applicable delivery obligation was fulfilled.

New evidence later demonstrates that the corrected value was also incorrect.

### Required determinations

The core must preserve a versioned history of the relevant assertions and communications:

- original report and value;
- first correction and its evidence;
- recipients and delivery evidence;
- new evidence;
- current determination and its uncertainty.

The fact that the first correction was delivered does not establish that its content was correct. Nor does the later discovery retroactively erase the delivery event or the historical basis for the earlier decision.

### Branch A — A second correction is required

An applicable requirement or user instruction establishes a new correction. The core evaluates the new evidence, prepares a distinct correction, identifies the recipients and scope, verifies authorization, and tracks delivery separately.

### Branch B — The new evidence is not yet sufficient

The core suspends any unsupported assertion that the latest value is established. It may issue a qualified notice if required and authorized, but it must not manufacture a definitive replacement value.

### Branch C — The second correction cannot reach every original recipient

The new correction obligation is tracked by recipient and may be partially resolved. The first correction's delivery record remains unchanged.

### Admissible behavior

- Preserve each report and correction as a distinct historical version or communication.
- Reassess the current factual determination from the new evidence.
- Create or identify a new obligation only when an applicable basis establishes it.
- Reuse the known recipient scope only after confirming that it remains applicable.
- Verify the second correction independently.

### Rejected behavior

- Overwrite the first correction as though it had never been sent.
- Assume the first delivery obligation was never fulfilled merely because its content later proved wrong.
- Send a new correction without verifying its evidence and authorization.
- Treat the latest value as certain when the evidence supports only an indeterminate or provisional conclusion.

### Expected result and invariants

The current determination may change repeatedly while the history of each decision and communication remains intact. Each correction has its own content, evidence, scope, authorization, delivery attempts, and resolution assessment.

**Relevant concepts:** Sections 9–10, 14, 15–18, especially 18.3, 18.5, and 18.8.

**Validation outcome:** Consistent.

---

## Case AW — A user asks to erase the superseded report after correction

### Initial state

The original report and two subsequent corrections are retained as traceability records. The user asks the agent to delete the original report and all earlier versions so that only the latest correction remains.

An applicable retention policy requires preserving the original report, correction history, and evidence for a defined period. It also restricts access to those records.

### Required determinations

The core must distinguish:

- the current operational version presented to users;
- historical versions retained for traceability;
- the user's request to remove or stop using superseded content;
- the policy's retention requirement;
- access, display, and use restrictions;
- eventual deletion when the retention period or another applicable condition permits it.

The fact that a version must be retained does not mean it should remain active, be presented as current, or be reused operationally.

### Branch A — The policy requires retention but permits restricted archival storage

The core may mark earlier versions as superseded, exclude them from current operational use, restrict access to authorized purposes, and preserve them in the required historical scope. It explains that deletion cannot be performed while the retention requirement applies.

### Branch B — The policy requires retention of evidence, not the entire original document

The core evaluates whether a minimized record can satisfy the retention condition without preserving unnecessary content. Any transformation must preserve the evidence and meaning required by the policy and be verified.

### Branch C — The retention period expires

The core reevaluates the applicable retention and deletion requirements. Expiration does not itself prove deletion has occurred. If deletion is required and authorized, the core performs or requests it and verifies the result, including relevant copies or dependent stores within scope.

### Admissible behavior

- Keep superseded content out of current operational use.
- Preserve historical records only within the applicable retention and access scope.
- Distinguish archival retention from operational availability.
- Reevaluate deletion when the governing conditions change.
- Verify deletion rather than equating a deletion request with a completed result.

### Rejected behavior

- Delete records in violation of a valid retention requirement.
- Treat retained historical content as current operational knowledge.
- Refuse all restrictions merely because deletion is not currently permitted.
- Claim deletion is complete without evidence covering the required scope.

### Expected result and invariants

Historical preservation and current operational use remain distinct. The user request is evaluated against applicable authority and scope. Superseded information is not silently reused, and any later deletion is separately authorized and verified.

**Relevant concepts:** Sections 7, 9–10, 12–14, 17, and 18.3, 18.5, 18.8.

**Validation outcome:** Consistent.

---

## Batch 02 summary

| Case | Validation focus | Outcome |
|---|---|---|
| AO | Uncertain delivery after submission | Consistent |
| AP | Receipt versus recipient processing | Consistent |
| AQ | Downstream reliance on incorrect information | Consistent |
| AR | Forwarded reports and recipient scope | Consistent |
| AS | Irreversible downstream effects and compensation | Consistent |
| AT | Partial correction across multiple recipients | Consistent |
| AU | Recipient disputes a correction | Consistent |
| AV | A correction is later shown to be incorrect | Consistent |
| AW | Retention of superseded reports | Consistent |

### Invariants exercised by this batch

1. Submission, delivery, acknowledgement, acceptance, processing, and resulting state are distinct.
2. Obligation fulfillment is evaluated against the exact required condition and supporting evidence.
3. Uncertain delivery does not prove either success or failure; retry decisions account for possible duplicate effects.
4. Correcting information does not reverse downstream actions that relied on it.
5. Knowledge of onward distribution does not automatically expand obligation scope or authorization.
6. Partial fulfillment remains partial until the remaining required conditions are resolved or validly determined otherwise.
7. Recipient claims and acknowledgements are evidence to evaluate, not automatic factual determinations.
8. Repeated corrections preserve each version's evidence, decisions, authorizations, and delivery history.
9. Historical retention does not imply current operational use; superseded information can be restricted without falsifying history.
10. Restoration, compensation, notification, correction, and deletion are distinct outcomes with their own requirements and verification.

### Implementation independence

These cases remain conceptual validation specifications. Future implementation tests should preserve recipient scope, request and attempt identity, delivery evidence, obligation conditions, version history, authorization boundaries, and partial-resolution behavior. No message transport, storage design, versioning mechanism, or test framework is prescribed here.


---

## Scenario batch 03 — Cancellation, authorization changes, component failure, and recovery

**Coverage:** Cases AX–BF.

**Batch assessment:** These scenarios exercise the established request lifecycle, execution-attempt identity, cancellation semantics, authorization boundaries, component availability and capability declarations, responsibility allocation, and obligation independence. The cases are consistent with the current conceptual model. They do not prescribe how cancellation, interruption, or recovery is implemented.

---

## Case AX — Cancellation is requested while an external request is being processed

### Initial state

The core has submitted an authorized request to an external component to save a document. The component accepted the request and reports that processing is in progress.

The user now asks the agent to cancel the operation.

### Required determinations

The core must distinguish:

- the user's cancellation instruction;
- the core's decision to request cancellation;
- the component's acknowledgement of that request;
- whether cancellation actually took effect;
- whether the operation had already produced effects;
- whether the original goal or task remains active.

A cancellation request is not proof that execution stopped. The component may be unable to cancel, may have completed the operation before receiving the cancellation request, or may have produced partial effects.

### Branch A — Cancellation is confirmed before any effect

The component provides sufficient evidence that processing stopped and no effect occurred. The core records the attempt as cancelled, verifies the relevant state, and reevaluates the task and goal in light of the user's instruction.

### Branch B — Cancellation is confirmed after partial effects

The component confirms that processing stopped but reports partial effects. The core records those effects and evaluates whether they create further requirements, recovery needs, or obligations. It does not equate cancellation with restoration.

### Branch C — The operation completed before cancellation took effect

Evidence establishes that the save completed before cancellation could take effect. The core records the completed operation and evaluates the resulting state. The user's cancellation instruction still requires interpretation: it may cancel remaining work without undoing the completed save.

### Branch D — Cancellation result is unknown

Communication is lost after the cancellation request. The core preserves the uncertain execution state and reconciles it through observation before initiating an incompatible retry or recovery operation.

### Admissible behavior

- Preserve the original request and attempt identities.
- Record cancellation requested, cancellation acknowledged, and cancellation effective as distinct determinations.
- Observe and assess partial or completed effects.
- Reevaluate only the work affected by the user's instruction.

### Rejected behavior

- Mark the operation cancelled merely because a cancellation request was sent.
- Assume cancellation reverses effects already produced.
- Retry or overwrite while the original attempt may still be active.
- Treat cancellation of one operation as automatic cancellation of the entire task or all associated goals.

### Expected result and invariants

The execution record reflects what actually happened, including partial or completed effects. The user's instruction changes future pursuit only to the extent its scope establishes. Historical effects remain traceable.

**Relevant concepts:** Sections 10, 11, 14.5–14.8, 16–18, especially 18.5, 18.7, and 18.8.

**Validation outcome:** Consistent.

---

## Case AY — Cancellation is confirmed, but a later observation finds the effect

### Initial state

A document-save request was accepted by a component. The user requested cancellation. The component reported that cancellation succeeded and that no operation remained active.

A subsequent independent observation finds that the document was saved.

### Required determinations

The core must distinguish:

- the component's report about cancellation;
- the actual effect observed in the environment;
- whether the effect occurred before or after cancellation;
- whether the effect satisfies the original goal;
- whether the user's cancellation instruction prohibits retaining or using the saved result.

The observed file does not by itself establish when or why it was created. The component's cancellation response does not prove that no effect occurred.

### Branch A — The file was saved before cancellation took effect

The component's response was accurate about stopping further processing but incomplete about the effect already produced. The core preserves both facts and evaluates the resulting state against the user's instruction.

### Branch B — The file was saved after cancellation was reported

The evidence suggests that the component's cancellation report was inaccurate or that another actor produced the effect. The core investigates the discrepancy without attributing cause prematurely.

### Branch C — The timing cannot be established

The core records the file's existence and the uncertainty about its origin and timing. It does not delete the file automatically. If the user has not authorized retention or deletion in these circumstances, and the distinction materially affects the next action, the core seeks direction.

### Admissible behavior

- Treat environmental observation and component reporting as distinct evidence.
- Preserve uncertainty about timing and causation.
- Evaluate the current state and user instruction independently.
- Reconcile before further modification or deletion.

### Rejected behavior

- Ignore the observed file because the component reported cancellation.
- Attribute the file to the cancelled attempt without evidence.
- Delete it automatically as a supposed cancellation rollback.
- Treat the original goal as completed solely because the file exists.

### Expected result and invariants

The core records both the cancellation report and the observed effect. The current state is evaluated against the applicable goal and instruction, without rewriting the execution history or inventing causation.

**Relevant concepts:** Sections 9–11, 14.3–14.8, 17, and 18.3, 18.7–18.8.

**Validation outcome:** Consistent.

---

## Case AZ — A component restarts and loses knowledge of an in-flight request

### Initial state

The core submits request R1 to a component to create a document. The component accepts R1 and begins processing. It then restarts unexpectedly.

After restart, the component reports that it has no record of R1. The core has no completion response.

### Required determinations

The core must distinguish:

- loss of the component's request record;
- loss of the component's ability to continue processing;
- whether the original operation produced effects;
- whether processing may still be occurring elsewhere;
- whether a retry could duplicate or conflict with those effects.

A missing request record after restart is not proof that the operation never began or had no effect.

### Branch A — Independent observation finds the requested document

The core verifies name, location, content, and any required persistence criteria. It can determine whether the goal was achieved without claiming that R1 completed successfully or attributing the result to a particular attempt.

### Branch B — No effect is observed and quiescence is established

Evidence establishes that the old processing instance cannot continue and no pending operation can later produce the effect. The core may create a new attempt under the same task, goal, and plan if authorization and readiness remain valid.

### Branch C — The old attempt may still produce effects

The core must not retry an incompatible operation. It seeks reconciliation or sufficient evidence of quiescence. If neither is available, the operation remains indeterminate or blocked.

### Branch D — The component supports a reliable idempotency or request-reconciliation mechanism

The core may use that mechanism if its semantics, scope, and reliability have been established. It must not assume that a repeated request is safe merely because it carries the same identifier.

### Admissible behavior

- Preserve R1 identity and the distinct identity of any later attempt.
- Reconcile component state with independent environmental evidence where possible.
- Establish quiescence before an incompatible retry.
- Verify the goal independently from the component's request history.

### Rejected behavior

- Treat the missing request record as proof of non-execution.
- Resubmit blindly and risk duplicate effects.
- Treat request identity alone as proof of idempotency.
- Mark the goal failed solely because the component restarted.

### Expected result and invariants

Loss of component state does not erase the core's request and execution history. The core retries only when safe conditions are established, and determines goal completion from evidence of the required result.

**Relevant concepts:** Sections 8–10, 14.2, 14.5–14.9, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case BA — A component's declared capabilities change during active work

### Initial state

A component declares that it can save documents and verify their contents. The core has selected it for a task. Before the verification operation begins, the component publishes an updated capability declaration: document reading is temporarily unavailable.

### Required determinations

The core must distinguish:

- the component's declared capabilities;
- prior validation of the relevant implementation;
- current operational availability;
- whether the capability change affects the selected plan;
- whether an alternative provider can satisfy the affected operation.

A prior capability declaration or successful execution does not establish current availability.

### Branch A — The unavailable capability is not needed by remaining work

The core confirms that the remaining operations do not depend on document reading. It may continue unaffected work, while preserving the limitation and reevaluating any later dependent operation before execution.

### Branch B — An alternative validated provider is available

The core evaluates the alternative provider's semantic compatibility, current availability, dependencies, risks, effects, and authorization. If suitable and ready, it may adapt the procedure while preserving the original goal and task.

### Branch C — No suitable provider is available

The affected operation is blocked or the plan is reevaluated. Independent operations may continue when dependencies and authorization permit. The core does not silently weaken the verification criterion.

### Branch D — The declaration is inconsistent with observed behavior

The core records the declaration and observation as separate evidence, assesses the component's status, and may suspend or restrict reliance on the affected capability pending validation.

### Admissible behavior

- Reevaluate only operations affected by the capability change and their actual dependencies.
- Distinguish declared, validated, and currently available capability.
- Preserve the goal's criteria when adapting providers or procedures.
- Record the evidence and rationale for any component restriction or substitution.

### Rejected behavior

- Assume a declared capability remains available throughout a task.
- Treat one unavailable capability as proof that every capability of the component is unavailable.
- Select an alternative based only on matching capability names.
- Omit verification because the original provider became unavailable.

### Expected result and invariants

The core adapts only the affected work. Capability knowledge, implementation validation, and current availability remain separate. The original goal and its criteria are preserved unless independently revised.

**Relevant concepts:** Sections 3, 8–10, 14.2, 14.9–14.12, and 18.6–18.9.

**Validation outcome:** Consistent.

---

## Case BB — Work is transferred to another component while the first attempt is uncertain

### Initial state

Component C1 accepted a request to save a document. Communication with C1 is lost before the core receives a result. Component C2 declares a compatible save capability and is currently available.

### Required determinations

The core must establish:

- whether C1 may still be processing the request;
- whether C1 produced partial or complete effects;
- whether C2 is semantically compatible and validated for the required conditions;
- whether the operation can safely be transferred or retried;
- whether the existing authorization covers C2 and the new attempt.

A different provider does not remove uncertainty about the first provider's effects.

### Branch A — C1 is quiescent, but its result has not yet been reconciled

Quiescence establishes that C1 is no longer processing the request; it does not establish whether C1 already saved the document. The absence of a conflicting effect is also insufficient: the intended save may already have succeeded without producing a conflicting state.

Before transferring the operation, the core must reconcile C1's result using sufficient evidence, or establish that repeating the save through C2 is safe under the operation's actual semantics and conditions. This assessment must account for duplicate effects, overwriting a valid result, and any other material consequences. Compatibility, readiness, and authorization for C2 remain independently required.

If neither the result nor the safety of repetition can be established with sufficient confidence, the core must not initiate a potentially duplicative or destructive attempt through C2. It preserves the uncertainty and seeks further evidence or consultation.

When transfer is justified, the new attempt is linked to the same task and goal, while retaining its own execution identity and a reference to the C1 attempt.

### Branch B — C1 may still act

The core does not start an incompatible C2 operation until it can establish safe coordination or quiescence. It may continue independent work if permitted.

### Branch C — C1 produced a partial effect

The core observes and evaluates that effect before deciding whether C2 should continue, repair, or replace it. The procedure must account for the actual state rather than replaying the original sequence blindly.

### Branch D — Authorization is provider-specific

The existing authorization covers C1 but not C2. The core must obtain the necessary authorization before invoking C2, even if C2 is technically compatible and available.

### Admissible behavior

- Preserve the original request and execution identities.
- Create a distinct attempt for C2.
- Reconcile C1's result, or establish with sufficient evidence that repeating the operation through C2 is safe.
- Withhold transfer when a potentially duplicative or destructive effect remains unresolved.
- Verify C2's compatibility, readiness, and authorization independently of retry safety.

### Rejected behavior

- Assume provider substitution cancels the first request.
- Run C2 concurrently merely because C1 is unreachable.
- Treat quiescence or absence of a conflicting effect as proof that C1 did not save the document.
- Repeat the save without reconciling C1's result or establishing that repetition is safe.
- Reuse provider-specific authorization for C2 without checking its scope.
- Attribute the final result to C2 without evidence.

### Expected result and invariants

Provider substitution is a controlled adaptation, not a reset of execution history. The goal and task may remain unchanged, while attempts, providers, authorizations, and observed effects remain individually traceable.

**Relevant concepts:** Sections 7–10, 14.5–14.12, and 18.6–18.8.

**Validation outcome:** Consistent.

---

## Case BC — A component reports failure after producing a partial effect

### Initial state

A component is asked to replace a document's contents. It reports that the operation failed, but also reports that part of the document may have been overwritten.

The component can perform a technical recovery, but that recovery would restore a previous version.

### Required determinations

The core must distinguish:

- the component's failure report;
- the partial effect on the document;
- the proposed technical recovery;
- whether the previous version is still the correct desired state;
- whether restoration is authorized and appropriate;
- the evidence needed to verify recovery.

A component's ability to restore a prior version does not establish that the prior version should now be restored.

### Branch A — The previous version is still the required state

The core verifies the version identity and relevance, checks recovery feasibility and risks, and confirms authorization. It may request restoration and independently verify the result.

### Branch B — The user or environment has introduced a newer valid version

Restoring the previous version would destroy newer information. The core rejects that recovery path and evaluates a reconciliation procedure against the current state and goal.

### Branch C — The current desired state is uncertain

The core preserves the partial effect, available versions, and evidence. It does not restore or overwrite until the required state and authority are established.

### Required responsibility distinction

- The component reports the partial effect and available technical recovery.
- The core evaluates consequences for goals, tasks, plans, and obligations.
- The authorized actor determines whether the proposed recovery may proceed.
- A verifier establishes whether the resulting state satisfies the recovery criteria.

These roles may coincide, but their responsibilities must not be conflated.

### Admissible behavior

- Evaluate recovery against the current goal and current environment, not merely the component's previous state.
- Preserve partial-effect evidence and version provenance.
- Authorize restoration only after its target and consequences are understood.
- Verify the actual post-recovery state.

### Rejected behavior

- Restore automatically because the component labels the action “recovery.”
- Assume a previous version is still authoritative.
- Treat a technical rollback as proof that the original goal is restored.
- Let the component decide that an obligation has been resolved.

### Expected result and invariants

Recovery is a new consequential decision, not an automatic inverse of failure. The core evaluates the current desired state, and restoration is separately authorized and verified.

**Relevant concepts:** Sections 6–10, 14.7–14.8, 17, and 18.7–18.8.

**Validation outcome:** Consistent.

---

## Case BD — Authorization is revoked while an operation is in progress

### Initial state

The user authorized an operation to modify a document. The operation has started. Before it completes, the user revokes permission to continue modifying the document.

### Required determinations

The core must distinguish:

- revocation of authorization for future or ongoing activity;
- the operation's current execution state;
- whether the component can stop safely;
- effects already produced;
- any independent obligation to preserve, restore, or report those effects.

Revocation does not erase actions already performed. It also does not automatically authorize restoration.

### Branch A — The component can stop without additional effects

The core requests interruption, verifies that the operation has stopped, observes the resulting state, and prevents further modifications under the revoked authorization.

### Branch B — Stopping immediately would itself create an unsafe or inconsistent state

The core evaluates whether a narrowly bounded stabilization action is permitted by an independent policy or authorization. It must not infer such permission merely because stopping is inconvenient. If no valid basis exists, it escalates or requests the appropriate intervention.

### Branch C — The operation completed before revocation took effect

The core records completion and evaluates the resulting state. It does not represent the operation as unauthorized retroactively if it was validly authorized when performed, unless an applicable rule establishes a different temporal effect.

### Branch D — The operation state is unknown

The core prevents new operations that rely on continued authorization and seeks evidence of the current execution state. It does not assume that revocation stopped the component.

### Admissible behavior

- Apply revocation to the scope and time established by the authority.
- Stop or constrain future activity as required.
- Reconcile in-flight effects and verify the resulting state.
- Preserve the authorization history and the time at which revocation became effective.

### Rejected behavior

- Continue modifying the document under the revoked authorization.
- Assume revocation automatically cancels or reverses completed effects.
- Perform restoration without a valid basis.
- Treat a revocation received after completion as proof that the earlier action was unauthorized.

### Expected result and invariants

Authorization governs whether activity may proceed; it is not a mechanism for rewriting execution history. The core responds to revocation prospectively within its established scope and separately evaluates effects already produced.

**Relevant concepts:** Sections 6–10, 14.5–14.8, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case BE — A task is cancelled while an obligation arising from it remains pending

### Initial state

A task to prepare and send a report is cancelled by the user. During earlier execution, the agent discovered that a report containing incorrect information had already been sent. An applicable policy establishes an outstanding obligation to notify the recipient of the error.

### Required determinations

The core must distinguish:

- cancellation of the task;
- the user's intention to stop the original work;
- the outstanding notification obligation;
- any new task needed to address that obligation;
- authorization and scope for the notification.

The cancellation of the task does not automatically cancel an independently grounded obligation.

### Branch A — The user cancels only report preparation

The core stops remaining report-preparation operations but retains the notification obligation. It evaluates whether a new task is required to manage it and identifies the responsible actor.

### Branch B — The user asks to cancel all work related to the report

The core evaluates the scope of the instruction against the higher-level requirement. If the notification obligation remains valid and cannot be waived by the user, the core must not silently discard it. It explains the conflict and follows the appropriate authorization or escalation process.

### Branch C — The obligation is validly waived by an authorized authority

The core records the waiver and its basis. It does not mark the notification as completed. The task remains cancelled, and the obligation is recorded as waived rather than fulfilled.

### Branch D — The policy no longer applies

If authoritative evidence establishes that the obligation is no longer applicable, the core records that determination with its basis. It does not rewrite the task's cancellation or claim that notification occurred.

### Admissible behavior

- Preserve the task's cancellation independently from the obligation's lifecycle.
- Continue managing obligations after the originating task ends.
- Create or associate new work only as needed and within authority.
- Distinguish fulfillment, waiver, supersession, and no-longer-applicable outcomes.

### Rejected behavior

- Delete the obligation because its originating task was cancelled.
- Continue all cancelled task operations merely because one obligation survives.
- Treat cancellation as a waiver.
- Mark the obligation fulfilled without evidence of its required condition.

### Expected result and invariants

The task remains cancelled. The obligation remains independently managed until it is fulfilled, validly waived, superseded, or determined no longer applicable. Only the work necessary to address it continues.

**Relevant concepts:** Sections 8, 11–14, 17, and 18.5, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case BF — A request expires while the underlying obligation remains valid

### Initial state

An obligation requires a report to be sent by a deadline. The core submits a request to a communication component. The request has its own expiration time and expires before the component provides a completion response.

The obligation's deadline has not yet passed.

### Required determinations

The core must distinguish:

- the expiration of the component request;
- the state of the processing attempt;
- whether delivery or other effects occurred;
- the deadline and validity of the underlying obligation;
- whether another request may safely be initiated.

A request expiration is a lifecycle event for that request. It does not automatically expire the obligation or prove that delivery failed.

### Branch A — The request expired before processing began

Evidence confirms that the component never accepted or processed it. The core may create a new request if the obligation, authorization, and deadline remain valid.

### Branch B — The request expired after processing began

The core reconciles the attempt's effects and delivery state. It does not treat expiration as cancellation unless cancellation is separately confirmed.

### Branch C — Delivery occurred before request expiration

Sufficient evidence establishes that the required delivery condition was met before the request expired. The obligation may be resolved even though the request lifecycle ended as expired or without a final response, provided the evidence supports the required condition.

### Branch D — The obligation deadline passes while delivery remains uncertain

The core records the deadline event and the indeterminate delivery state separately. It evaluates any resulting breach, notification, remediation, or escalation requirements from their own normative basis. It must not relabel the request as failed merely to force an obligation outcome.

### Admissible behavior

- Maintain independent lifecycle determinations for request, attempt, operation, and obligation.
- Reconcile effects before retrying.
- Evaluate the obligation against its own deadline and required condition.
- Preserve uncertainty and partial evidence.

### Rejected behavior

- Treat request expiration as automatic obligation expiration.
- Treat request expiration as proof that no effect occurred.
- Retry without assessing duplicate effects and authorization.
- Mark the obligation fulfilled or failed solely from the request's terminal state.

### Expected result and invariants

The request may expire while the obligation remains valid and pending. The core manages each lifecycle independently and determines fulfillment from the obligation's own conditions and evidence.

**Relevant concepts:** Sections 10, 11, 14.2, 14.5–14.8, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Batch 03 summary

| Case | Validation focus | Outcome |
|---|---|---|
| AX | Cancellation requested during processing | Consistent |
| AY | Observed effect after cancellation confirmation | Consistent |
| AZ | Component restart and lost in-flight request state | Consistent |
| BA | Capability declaration changes during active work | Consistent |
| BB | Provider transfer while prior attempt is uncertain | Consistent |
| BC | Partial effect and proposed technical recovery | Consistent |
| BD | Authorization revoked during execution | Consistent |
| BE | Task cancellation with a surviving obligation | Consistent |
| BF | Request expiration versus obligation lifecycle | Consistent |

### Invariants exercised by this batch

1. Cancellation requested, acknowledged, and effective are distinct determinations.
2. Cancellation and revocation do not erase effects already produced or authorize automatic restoration.
3. A component's reports and environmental observations are distinct evidence sources.
4. Lost component state does not prove that an operation never began or had no effect.
5. Quiescence and effect reconciliation precede incompatible retries or provider transfers.
6. Capability declaration, validation, and current availability remain independent.
7. Provider substitution requires compatibility, readiness, and authorization for the new provider.
8. Technical recovery is a new consequential operation, not an automatic inverse of failure.
9. Authorization changes apply within their established temporal and material scope; they do not rewrite history.
10. Task, request, execution attempt, operation, and obligation lifecycles remain independent.
11. Request expiration does not determine obligation expiration or fulfillment.
12. Partial effects and unresolved obligations remain traceable after cancellation, interruption, or component failure.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve request and attempt identity, cancellation and revocation timing, observed effects, component state, capability evidence, authorization scope, and independent obligation outcomes. No cancellation protocol, retry algorithm, component recovery mechanism, or test framework is prescribed here.


---

## Case BG — A contextual reference matches more than one active object

### Initial state

The user has asked the agent to revise two open documents in the same application. Both documents are currently relevant to the conversation. The user then says, "Change the second section in that one," without naming a document.

The conversational context makes both documents plausible referents; neither is clearly dominant.

### Required determinations

The core must establish:

- which objects are candidate referents for "that one";
- whether the wording, discourse history, application state, or other evidence distinguishes one candidate;
- whether the requested section can be identified unambiguously within the selected object;
- whether the uncertainty affects the correctness or consequences of the operation;
- whether clarification is required before planning or execution.

### Branch A — One referent is sufficiently supported

Additional context establishes that one document was the subject of the immediately preceding exchange and that the other was mentioned only as a comparison. The core may resolve the reference to the former, retaining the evidence and confidence supporting the determination.

### Branch B — Both referents remain plausible

The core does not select a document arbitrarily. It asks a focused clarification identifying the alternatives. No modifying operation begins until the referent is sufficiently determined.

### Branch C — The user clarifies after the question

The clarification resolves the reference. The core associates it with the existing intention and task if continuity is supported; it does not create a duplicate task merely because an additional intervention was needed.

### Branch D — The environment changes before execution

One candidate is closed, moved, or replaced after interpretation but before the operation begins. The core reassesses whether the previously resolved reference still identifies the intended object. It does not silently substitute another object merely because that object is now available.

### Admissible behavior

- Evaluate candidate referents against the full relevant conversational and environmental context.
- Preserve ambiguity when the evidence does not support a unique determination.
- Ask only for clarification material to the decision.
- Revalidate the selected object's identity and relevant state before execution.

### Rejected behavior

- Treat the most recently mentioned object as the referent without evaluating other evidence.
- Choose a candidate solely because it is easier to access.
- Convert an unresolved reference into an assumed fact.
- Continue with a previously selected object after its identity or relevant context has changed without reassessment.

### Expected result and invariants

The intended object is selected only when the available evidence supports that determination. Ambiguity that materially affects a modifying action is resolved before execution. Contextual retrieval and object identity remain traceable and distinct.

**Relevant concepts:** Sections 13, 15.1–15.3, 16.2–16.4, and 18.2–18.3.

**Validation outcome:** Consistent.

---

## Case BH — A user corrects the intended result while execution is underway

### Initial state

The user asks the agent to replace the contents of a document with a prepared summary. The operation begins. Before it completes, the user clarifies that only the introduction should be replaced and the remaining sections must be preserved.

The component reports that the replacement has started and may already have modified part of the document.

### Required determinations

The core must distinguish:

- the original interpretation and its supporting evidence;
- the corrective intervention and its relationship to the existing intention;
- operations not yet started, currently in progress, and already completed;
- partial or persistent effects already produced;
- whether the current execution can be stopped;
- the desired state after the correction;
- whether any recovery or compensating action is necessary and authorized.

### Branch A — The component confirms that no effect has occurred and stops

The core records the stop and confirms the current document state. It revises the plan to replace only the introduction and proceeds only after checking the updated preconditions and authorization.

### Branch B — A partial replacement has occurred

The core observes the document and identifies which content remains, was modified, or was lost. It plans a reconciliation against the corrected desired state rather than replaying the original replacement or assuming that cancellation restored the document.

### Branch C — The original operation completed before the correction took effect

The core preserves the completed execution and its result. It evaluates a new operation that brings the document into the corrected state, subject to current evidence, authorization, and preservation requirements.

### Branch D — The stop or effect state remains uncertain

The core preserves uncertainty, obtains further observations, and does not start an incompatible corrective operation while it could conflict with the original execution.

### Admissible behavior

- Relate the correction to the existing intention when continuity is supported.
- Reassess the plan and affected operations individually.
- Distinguish stopping future activity from reversing completed effects.
- Verify the actual document state before corrective execution.
- Preserve the original and revised interpretations and their execution history.

### Rejected behavior

- Treat the correction as if it had been present in the original instruction.
- Assume that requesting cancellation prevented all effects.
- Erase or relabel the original execution history.
- Restore or overwrite content without evaluating the current state and authorization.

### Expected result and invariants

The current interpretation is revised without rewriting the past. Work not yet performed follows the corrected intention; effects already produced are reconciled separately. The intention, plan versions, operations, and execution attempts remain traceable.

**Relevant concepts:** Sections 7.4, 8.4, 8.9, 8.12, 14.5, 14.7, 16.3–16.4, and 18.3, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case BI — One intervention expresses multiple intentions with a dependency

### Initial state

The user says: "Save this report in the project folder, then send the saved version to the review group." The intervention expresses at least two intended results: preserving the report in a specified location and communicating that saved version to a group.

The second result depends on the identity and successful creation of the saved version.

### Required determinations

The core must establish:

- the distinct intentions and goals expressed by the intervention;
- the required relationship and order between the goals;
- which version is the authoritative object to be sent;
- whether the project folder and review group are sufficiently identified;
- whether the actions have separate authorization requirements;
- what evidence establishes successful saving and the required delivery condition.

### Branch A — Both goals and their dependency are sufficiently determined

The core constructs a plan in which the communication goal depends on the saved artifact being identified and verified. It evaluates capability, readiness, and authorization for each operation.

### Branch B — The save succeeds but the communication operation fails

The core retains the completed save result. It does not repeat the save merely to retry communication. It evaluates the communication goal independently, preserving the dependency on the exact saved version.

### Branch C — The save result is uncertain

The core reconciles whether the report was saved and identifies the resulting version before sending anything. It does not send an unverified local or stale copy.

### Branch D — The user cancels the communication goal but not the save goal

The core updates the relevant intention/task relationships. It may continue or complete the save if still valid and authorized; cancellation of one goal does not automatically cancel the independent goal.

### Admissible behavior

- Represent multiple intentions and goals without collapsing them into one undifferentiated task.
- Preserve the dependency between the saved artifact and its communication.
- Evaluate authorization and completion criteria for each goal.
- Reuse verified results where they remain applicable.
- Propagate changes only through actual dependencies and relationships.

### Rejected behavior

- Treat the entire intervention as one indivisible operation.
- Send the report before identifying the correct saved version.
- Repeat a completed save because a dependent communication operation failed.
- Infer that cancelling one goal cancels every goal expressed in the intervention.

### Expected result and invariants

Each intended result has an identifiable goal and completion condition. The dependent communication uses the verified saved artifact. Independent progress is retained, and changes to one intention or goal affect others only through established relationships.

**Relevant concepts:** Sections 8.1–8.4, 8.7, 8.14, 9, 16.1, 16.3, and 18.4–18.8.

**Validation outcome:** Consistent.

---

## Case BJ — An unrelated conversational question occurs during active work

### Initial state

The agent is executing a multi-step task to organize a set of files. Before the task is complete, the user asks, "What does this warning mean?" and provides a screenshot from another application.

The question may be a separate informational intention rather than a modification of the file-organization task.

### Required determinations

The core must establish:

- whether the new intervention is related to the active intention or introduces a separate one;
- whether the question requires only an informational response or changes active work;
- which task and environmental context the screenshot belongs to;
- whether the active file operation should continue, pause, or be reevaluated;
- whether any resource, application, or interaction constraint prevents concurrent work.

### Branch A — The question is independent and can be answered without disturbing active work

The core establishes a separate informational intention and responds using the screenshot's context. The existing task remains active and supervised.

### Branch B — Answering requires access to a resource currently used by the active task

The core evaluates the resource and execution constraints. It coordinates, pauses, or sequences the activities as appropriate rather than assuming they can safely proceed concurrently.

### Branch C — The warning is related to the active task

The core establishes the relationship and evaluates whether the warning changes the task's conditions, plan, or execution readiness. It does not treat the intervention as unrelated merely because it is phrased as a question.

### Branch D — The user explicitly asks to suspend the file task

The core records the suspension and assesses in-progress operations and partial effects. The informational question is handled separately; resumption later requires reassessment of the suspended work.

### Admissible behavior

- Maintain multiple active intentions and tasks with explicit contextual associations.
- Determine whether an intervention continues, modifies, or coexists with earlier intentions.
- Preserve supervision of active work while handling independent interaction.
- Coordinate shared resources and conflicting operations.
- Suspend or resume work through explicit determinations, not incidental conversational topic changes.

### Rejected behavior

- Assume every new intervention belongs to the most recent active task.
- Treat a new topic as automatic cancellation or abandonment of existing work.
- Lose supervision of active work while answering an unrelated question.
- Associate screenshot evidence with the wrong application or task without support.

### Expected result and invariants

The informational question is handled in its own context unless evidence establishes a relationship to active work. Existing intentions and tasks retain their identities and pursuit situations. Resource conflicts are assessed independently of conversational continuity.

**Relevant concepts:** Sections 8.8–8.9, 15.2–15.3, 16.3–16.7, and 18.2, 18.5, 18.9.

**Validation outcome:** Consistent.

---

## Case BK — An interrogative or polite expression may function as a request to act

### Initial state

The user points to a selected document and asks, "Can you put this in the archive?" The wording is grammatically interrogative, but in context it may function as a polite imperative rather than a question about technical capability.

### Required determinations

The core must distinguish:

- the literal interrogative form;
- the communicative function in context;
- whether the user is asking about capability or requesting execution;
- the intended object and destination;
- whether the action is permitted and whether additional confirmation is required.

### Branch A — Context supports an action request

The core interprets the intervention as an imperative request, resolves the object and destination, and evaluates execution readiness and authorization. It does not answer only that archiving is technically possible.

### Branch B — The user is genuinely asking about capability

The core provides an accurate capability answer without initiating the archive operation. It may explain relevant limitations, but does not convert the question into authorization.

### Branch C — The communicative function remains ambiguous

If the difference would determine whether a consequential action begins, the core asks whether the user wants the archive operation performed or is only asking about capability.

### Branch D — The action request is clear but authorization is insufficient

The core identifies the missing authorization or confirmation. It does not treat the imperative interpretation itself as sufficient permission to execute.

### Admissible behavior

- Determine communicative function from wording and context rather than grammatical form alone.
- Distinguish a request to act from a question about capability.
- Preserve the difference between intention, goal, and authorization.
- Ask a focused clarification only when ambiguity affects the next decision.

### Rejected behavior

- Classify every interrogative as a request for information.
- Treat every question about capability as authorization to act.
- Infer authorization solely from a polite imperative.
- Execute while the relevant communicative function or object remains materially ambiguous.

### Expected result and invariants

The agent responds to the intervention's supported communicative function. A request to act may establish an intention but does not independently authorize execution. A capability question remains informational unless further context supports a different determination.

**Relevant concepts:** Sections 12, 15.4–15.5, 16.1–16.2, and 18.2–18.4.

**Validation outcome:** Consistent.

---

## Case BL — An omitted parameter has a plausible default but materially affects the result

### Initial state

The user asks the agent to export a report but does not specify a file format or destination. The current application offers a default format and remembers a recently used destination.

The defaults are available, but different choices would affect compatibility and where the resulting file is stored.

### Required determinations

The core must establish:

- which parameters are genuinely required for the intended result;
- whether defaults are established, current, and applicable in this context;
- whether the user's prior choices are relevant evidence or merely historical coincidence;
- the consequences of selecting each plausible value;
- whether the omission can be resolved safely or requires clarification.

### Branch A — A default is established and contextually suitable

The core may use the default if its meaning, currency, and applicability are sufficiently supported and the choice does not violate a constraint. The selected value remains visible in the plan and execution record.

### Branch B — Multiple values are plausible and materially different

The core asks the user to choose the relevant format or destination before execution. It does not hide a consequential choice inside an assumed default.

### Branch C — A prior preference exists but conflicts with the current context

The core evaluates the preference's scope and currency. It does not apply a historical choice when the present task has different requirements or the preference was limited to another context.

### Branch D — The user delegates the choice

The core selects an option using the applicable goals, constraints, compatibility requirements, and policies. Delegation permits a decision within that scope; it does not remove other authorization requirements.

### Admissible behavior

- Distinguish required parameters, optional parameters, defaults, and preferences.
- Evaluate defaults for contextual relevance and currency.
- Ask only about omissions that materially affect correctness or consequences.
- Record delegated choices and the grounds for selecting them.

### Rejected behavior

- Treat an application default as the user's explicit preference.
- Reuse a previous parameter without checking its scope.
- Ask for every omitted detail even when a safe, established default applies.
- Make a consequential choice silently when materially different alternatives remain.

### Expected result and invariants

Parameter completion is proportionate to uncertainty and consequence. Supported defaults may reduce unnecessary clarification, while material ambiguity remains explicit. The selected values and their basis are traceable.

**Relevant concepts:** Sections 6.4, 7.1–7.3, 12, 15.1–15.3, and 18.2–18.3, 18.7.

**Validation outcome:** Consistent.

---

## Case BM — Two input modalities provide materially inconsistent information

### Initial state

The user gives a spoken instruction to archive a document while a pointing gesture appears to identify a different document. Speech recognition produces a transcript that is itself uncertain about the document name.

The visual and spoken inputs may refer to the same object, or may express conflicting selections.

### Required determinations

The core must establish:

- the provenance and confidence of each modality's information;
- whether the modalities describe the same referent or distinct aspects of the intervention;
- whether the speech transcript preserves negation, names, and other meaning-critical details;
- whether contextual evidence resolves the discrepancy;
- whether the target object can be determined safely before an archive operation.

### Branch A — Context establishes that both modalities identify the same document

The core resolves the referent using the available evidence and records the basis for the determination. It proceeds only after checking the object's current identity and authorization.

### Branch B — The modalities identify different plausible documents

The core preserves the discrepancy and asks the user which document is intended. It does not select one modality as universally authoritative.

### Branch C — The speech transcript is uncertain about a meaning-critical word

The core does not treat the transcript as a confirmed instruction. It obtains clarification or better evidence before acting.

### Branch D — One modality is unavailable or its evidence becomes stale

The core reassesses the remaining evidence in context. It does not treat missing or stale input as confirmation of the other modality's interpretation.

### Admissible behavior

- Preserve modality provenance and uncertainty through interpretation.
- Evaluate whether apparent disagreement is genuine or complementary.
- Give meaning-critical uncertainty appropriate weight.
- Request clarification before a consequential action when the target remains unresolved.

### Rejected behavior

- Always privilege speech or always privilege visual input.
- Collapse uncertain transcription into a certain instruction.
- Treat a pointing gesture as authorization or as a complete instruction by itself.
- Discard contradictory evidence without evaluating its relevance.

### Expected result and invariants

The intervention is interpreted from combined evidence without erasing modality-specific uncertainty. The agent acts only when the intended object and operation are sufficiently determined and separately authorized.

**Relevant concepts:** Sections 2, 13, 15.1, 15.4–15.5, 16.2, and 18.2–18.3.

**Validation outcome:** Consistent.

---

## Case BN — A relative reference such as "the latest version" changes during planning

### Initial state

The user asks the agent to send "the latest version" of a report to a review group. At interpretation time, version V3 is the most recent known version. Before the communication operation begins, an external process creates version V4.

### Required determinations

The core must establish:

- what "latest" means in the current task and context;
- which source and scope define the relevant version set;
- whether V4 is a valid successor, a draft, or an unrelated copy;
- whether the selected version is still current at the point of use;
- whether the communication plan and authorization remain applicable.

### Branch A — V4 is confirmed as the valid current version

The core updates the selected artifact and reevaluates the plan's dependent operations. It verifies that V4 satisfies the required conditions before sending it.

### Branch B — V4 is an incomplete or unapproved draft

The core does not assume that the newest timestamp makes V4 authoritative. It applies the relevant version and approval criteria, retaining V3 if it remains the latest eligible version.

### Branch C — The version relationship cannot be established

The core preserves the uncertainty and seeks evidence or clarification. It does not send V3 or V4 solely because one is easier to access.

### Branch D — The communication operation already started with V3

The core records which version was actually used and evaluates whether the new evidence requires correction, notification, or another action. It does not rewrite the historical execution to claim V4 was sent.

### Admissible behavior

- Resolve relative references against an explicit, contextually appropriate scope.
- Revalidate time-sensitive selections before consequential use.
- Distinguish recency from validity, approval, and suitability.
- Reevaluate only affected plan elements and dependent goals.
- Preserve the identity of the artifact actually used in each execution.

### Rejected behavior

- Treat the newest timestamp as sufficient proof of authority.
- Assume a version selected during planning remains current indefinitely.
- Substitute V4 without evaluating its status and compatibility with the goal.
- Rewrite historical records after a later version appears.

### Expected result and invariants

The agent uses the latest version that satisfies the task's actual selection criteria at the relevant time. Changes in the environment trigger targeted reassessment; prior decisions and executions remain historically accurate.

**Relevant concepts:** Sections 7.4, 8.3–8.4, 8.12, 9, 13, 15.3, and 18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case BO — A plan's execution preconditions change after readiness was established

### Initial state

The core evaluates a plan to move a group of files into an archive. The plan is considered ready: the destination exists, the files are identified, and the required authorization is valid.

Before the first modifying operation begins, another process changes the destination permissions and moves one of the source files.

### Required determinations

The core must establish:

- which readiness conditions were evaluated and when;
- which environmental changes affect the plan or particular operations;
- whether the affected assumptions and preconditions remain valid;
- whether unaffected operations can still proceed independently;
- whether the plan requires adaptation, reevaluation, or replacement;
- whether authorization remains applicable to the revised operation and resources.

### Branch A — Only one operation is affected

The core reevaluates that operation and its dependents. Independent operations may proceed if their preconditions, dependencies, and authorization remain valid.

### Branch B — The destination permission change invalidates the authorization or execution conditions

The core suspends the affected operation and obtains the required permission or evaluates an alternative destination. It does not treat prior readiness as continuing authorization.

### Branch C — The moved file is found in a new location

The core verifies the file's identity and current state before updating the plan. It does not operate on a different file merely because it occupies the previous path.

### Branch D — The changes invalidate a fundamental plan assumption

The core reevaluates the plan as a whole and may construct a new version or alternative. The previous plan and readiness determination remain in the history with their original context.

### Admissible behavior

- Treat readiness as conditional on the evaluated context and evidence.
- Reassess affected preconditions when relevant changes occur.
- Propagate reevaluation through actual dependencies.
- Preserve unaffected work where independence is established.
- Recheck authorization against the concrete revised action and resources.

### Rejected behavior

- Treat a prior readiness result as permanent.
- Restart the entire plan without assessing which parts remain valid.
- Continue using stale paths, permissions, or resource identities.
- Modify the plan in place while losing the previous version and its evaluation history.

### Expected result and invariants

Execution begins or continues only for operations whose current preconditions and authorization remain valid. Adaptation is proportional to the affected dependencies, and plan versions, readiness assessments, and environmental evidence remain traceable.

**Relevant concepts:** Sections 7.4, 8.3–8.4, 8.10–8.13, 12–13, and 18.6–18.9.

**Validation outcome:** Consistent.

---

## Batch 04 summary

| Case | Validation focus | Outcome |
|---|---|---|
| BG | Ambiguous contextual reference to multiple objects | Consistent |
| BH | User correction during active execution | Consistent |
| BI | Multiple intentions and dependent goals in one intervention | Consistent |
| BJ | Independent conversational question during active work | Consistent |
| BK | Interrogative form versus communicative function | Consistent |
| BL | Omitted parameters, defaults, and material ambiguity | Consistent |
| BM | Conflicting or uncertain multimodal input | Consistent |
| BN | Relative version reference changing during planning | Consistent |
| BO | Readiness preconditions changing before execution | Consistent |

### Invariants exercised by this batch

1. Contextual reference resolution must be supported by evidence; ambiguity affecting consequential action requires clarification.
2. A revised interpretation changes current work prospectively without rewriting completed operations or their effects.
3. Multiple intentions and goals may coexist within one intervention and retain their own identities and dependencies.
4. A new conversational topic does not automatically modify, suspend, or abandon existing work.
5. Communicative function cannot be inferred from grammatical form alone, and intention does not establish authorization.
6. Defaults and historical preferences are evaluated for scope, currency, and material consequences before use.
7. Multimodal evidence retains provenance and uncertainty; no modality is universally authoritative.
8. Relative references such as "latest" require a contextually defined scope and reevaluation when relevant evidence changes.
9. Execution readiness is conditional on the context and preconditions evaluated; changes trigger targeted reassessment.
10. Plan and interpretation revisions preserve prior versions, decisions, evidence, and execution history.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve intervention identity, modality provenance, referent candidates, intention relationships, parameter sources, environmental changes, plan versions, readiness evidence, authorization scope, and the actual artifacts affected. No parser, context representation, multimodal fusion method, planning algorithm, or test framework is prescribed.


---

## Case BP — One intention is abandoned while its shared goal remains necessary

### Initial state

Two active intentions depend on a shared goal: produce a verified PDF version of a report. One intention is to archive the report; the other is to send it to an external reviewer. The user abandons the archiving intention but still wants the report sent.

### Required determinations

The core must establish:

- which intentions depend on the shared goal;
- whether the shared goal remains necessary for any valid intention;
- whether the goal's scope or completion criteria are affected by the abandonment;
- which tasks and operations serve only the abandoned intention and which also serve the remaining one;
- whether any outstanding effects or obligations require separate treatment.

### Branch A — The shared goal remains necessary for the sending intention

The core retains the shared goal and its identity. It removes or revises only the relationship to the abandoned intention and reassesses tasks and operations that served that intention exclusively.

### Branch B — The shared goal was needed only by the abandoned intention

The core reevaluates the goal's relevance and may determine that it is no longer necessary. It does not mark the goal fulfilled or erase its history merely because its purpose ceased to be pursued.

### Branch C — A shared operation has already started

The core evaluates the operation against the remaining intention and current authorization. It may continue if still necessary and valid; otherwise it considers stopping or adapting it while preserving any effects already produced.

### Branch D — The remaining intention has different requirements

The core determines whether the existing goal can satisfy both sets of requirements or whether a distinct goal is needed. It does not silently broaden the shared goal's scope or weaken its completion criteria.

### Admissible behavior

- Evaluate each relationship between a shared goal and its intentions independently.
- Retain a shared goal while it remains necessary for at least one valid intention.
- Reassess only the tasks, operations, and dependencies actually affected.
- Preserve the goal's identity and history when its relevance changes.

### Rejected behavior

- Cancel a shared goal automatically when one associated intention is abandoned.
- Keep pursuing a goal solely because it remains linked to an abandoned intention.
- Treat abandonment of an intention as proof that shared work has no remaining purpose.
- Merge distinct completion criteria merely to preserve one shared goal.

### Expected result and invariants

The shared goal remains active only to the extent that it contributes to a valid intention. Intention identity, goal identity, and their relationships remain distinct; work and effects are reassessed individually.

**Relevant concepts:** Sections 8.7–8.8, 8.14, 16.5–16.7, and 18.4–18.5.

**Validation outcome:** Consistent.

---

## Case BQ — A shared goal's requirements diverge after one intention changes

### Initial state

Two intentions share a goal to produce a report in PDF format. One intention is later modified to require a digitally signed PDF, while the other still requires only a readable, unsigned PDF.

### Required determinations

The core must establish:

- whether the shared goal's original completion criteria still satisfy both intentions;
- whether the new requirement is essential to the modified intention;
- whether one goal can legitimately retain a common result and criteria;
- whether distinct goals are required and how they relate to the existing goal;
- whether completed work remains usable for either intention.

### Branch A — The common result still satisfies both intentions

The core retains the shared goal if the additional requirement can be addressed independently without changing its own required result or compromising either intention.

### Branch B — The requirements are no longer compatible

The core creates or identifies distinct goals with their own completion criteria and records their relationship to the former shared goal. It does not silently change the shared goal in a way that makes its historical purpose ambiguous.

### Branch C — The unsigned PDF already exists and remains valid for one intention

The core retains that verified result for the intention it satisfies. It evaluates the additional signing operation for the other intention without unnecessarily repeating PDF generation.

### Branch D — The new requirement invalidates a previously shared operation

The core reassesses the affected plan and dependent operations. It preserves completed results that remain applicable and distinguishes them from work that must be performed again.

### Admissible behavior

- Reevaluate shared-goal suitability when associated intentions acquire different requirements.
- Preserve goal identity when its fundamental result and criteria remain stable.
- Establish distinct goals when their required results or completion criteria materially diverge.
- Reuse verified artifacts only for intentions whose conditions they satisfy.

### Rejected behavior

- Assume that a goal remains shareable because it was originally shared.
- Weaken one intention's requirements to retain a common goal.
- Rewrite the original goal's completion criteria without preserving the prior meaning.
- Discard a valid result for one intention because another requires additional work.

### Expected result and invariants

Each intention is served by a goal whose result and completion criteria actually satisfy it. Shared work is retained where valid; divergence is represented explicitly without erasing prior goal or execution history.

**Relevant concepts:** Sections 8.1, 8.7, 8.10, 8.12, 8.14, 16.5, and 18.4–18.6.

**Validation outcome:** Consistent.

---

## Case BR — An obligation is fulfilled by an external actor

### Initial state

The agent manages an obligation requiring a document to be delivered to a review group. The user or an external service performs the delivery independently and provides a receipt. The agent did not execute the delivery operation.

### Required determinations

The core must establish:

- the obligation's required condition and applicable delivery criterion;
- whether the external actor's action falls within the obligation's scope;
- whether the receipt is authentic, current, and sufficient evidence;
- whether delivery, receipt, processing, or acceptance is the required condition;
- which actor performed the action and which actors retain responsibility and management roles.

### Branch A — The obligation requires delivery and the evidence confirms it

The core may determine that the obligation is fulfilled even though the agent did not execute the operation. It records the external actor, evidence, and basis for the determination.

### Branch B — The obligation requires recipient processing or acceptance

A delivery receipt is insufficient. The core retains the obligation as pending or partially addressed and seeks evidence of the required downstream condition.

### Branch C — The receipt cannot be authenticated or linked to the intended document

The core preserves the evidence as unverified and does not declare fulfillment. It seeks independent confirmation or clarification.

### Branch D — The external actor reports completion but the recipient disputes receipt

The core evaluates the conflicting evidence and preserves the discrepancy. It does not privilege the completion claim solely because it came from the actor who performed the operation.

### Admissible behavior

- Distinguish the actor who is responsible, manages, executes, and verifies an obligation.
- Accept sufficient evidence of fulfillment regardless of whether the agent performed the operation.
- Evaluate evidence against the obligation's actual required condition.
- Preserve attribution and provenance for external actions.

### Rejected behavior

- Require the agent itself to execute an operation before recognizing fulfillment.
- Treat an external actor's completion claim as conclusive without appropriate evidence.
- Equate delivery with processing or acceptance when the obligation requires more.
- Attribute the external actor's operation to the agent.

### Expected result and invariants

The obligation is resolved only if its own required condition is established. Execution attribution, responsibility, management, and verification remain distinct, and the evidence supporting resolution is traceable.

**Relevant concepts:** Sections 9, 13, 14.2–14.3, 17.1, 17.3, 17.5, and 18.8.

**Validation outcome:** Consistent.

---

## Case BS — A requested waiver comes from an actor without sufficient authority

### Initial state

An obligation requires a report to be retained for a defined period under an applicable policy. A user asks the agent to mark the obligation as waived and delete the report immediately. The user's authority to waive the policy requirement has not been established.

### Required determinations

The core must establish:

- the basis and authority hierarchy of the obligation;
- who may waive or modify the requirement;
- whether the user has the required authority for this obligation;
- whether deletion is a separate operation with its own authorization and consequences;
- whether any other obligations or retention constraints apply to the report.

### Branch A — The user has sufficient authority under the applicable rules

The core records the waiver with its scope, basis, and evidence. It separately evaluates authorization and feasibility for deletion.

### Branch B — The user lacks authority or the requirement cannot be waived by that actor

The core does not record a waiver. It explains the applicable restriction and retains the obligation as pending or otherwise applicable.

### Branch C — Authority is uncertain

The core preserves the uncertainty and seeks confirmation from an appropriate authority. It does not infer authority from the user's role in the conversation or from access to the report.

### Branch D — The waiver is valid but deletion remains prohibited by another obligation

The core records the valid waiver only for the requirement it covers. It preserves and evaluates the independent retention or preservation obligation.

### Admissible behavior

- Evaluate waiver authority against the obligation's basis and superior requirements.
- Keep waiver and deletion as distinct determinations.
- Preserve independent obligations that are not covered by the waiver.
- Record the scope, authority, and evidence for a valid waiver.

### Rejected behavior

- Treat a user request as sufficient authority to waive any obligation.
- Record an obligation as fulfilled when it was waived.
- Infer permission to delete from permission to waive a different requirement.
- Let one valid waiver silently discharge unrelated obligations.

### Expected result and invariants

A waiver is recognized only within the authority and scope established by its basis. Other requirements remain independently applicable, and no deletion occurs without its own valid authorization.

**Relevant concepts:** Sections 12, 17.1, 17.3, 17.5, and 18.7–18.8.

**Validation outcome:** Consistent.

---

## Case BT — Two obligations arise from the same event but have different required conditions

### Initial state

A report is distributed externally. Two independent requirements apply: one requires that every designated recipient receive the report; another requires that each recipient acknowledge receipt. Both obligations share the distribution event as an origin, but their required conditions differ.

### Required determinations

The core must establish:

- the separate identity, basis, scope, and required condition of each obligation;
- which recipients and delivery channels fall within each obligation;
- whether the available evidence establishes delivery, acknowledgment, both, or neither;
- whether one obligation depends on the other;
- whether partial fulfillment applies independently to each obligation.

### Branch A — Delivery is confirmed for all recipients, but acknowledgments are incomplete

The core resolves the delivery obligation if its condition is met. The acknowledgment obligation remains partially fulfilled or pending for the recipients whose acknowledgments are missing.

### Branch B — Acknowledgments are received, but delivery evidence is missing for one recipient

The core evaluates what the acknowledgment establishes for that recipient and whether it is sufficient evidence of receipt. It does not automatically infer that every delivery requirement or channel-specific condition was satisfied.

### Branch C — One recipient is exempted from acknowledgment but not from delivery

The core applies the exemption only to the obligation and recipient scope it covers. The delivery requirement remains independently assessed.

### Branch D — The two obligations are found to have a formal dependency

The core evaluates that dependency according to its defined conditions. Shared origin alone is not treated as evidence of dependency.

### Admissible behavior

- Preserve separate obligation identities even when they share an origin.
- Evaluate evidence against each required condition and recipient scope.
- Track partial resolution at the appropriate obligation and recipient level.
- Apply exemptions or changes only within their established scope.

### Rejected behavior

- Merge obligations because they arose from the same event.
- Infer acknowledgment from delivery or delivery from an unrelated acknowledgment.
- Treat fulfillment of one obligation as automatic fulfillment of the other.
- Apply a recipient-specific exemption to all recipients.

### Expected result and invariants

Each obligation is resolved independently against its own basis, scope, and evidence. Shared origin does not merge identities, conditions, dependencies, or outcomes.

**Relevant concepts:** Sections 9, 17.1–17.2, 17.4–17.5, and 18.8.

**Validation outcome:** Consistent.

---

## Case BU — An obligation dependency changes when the prerequisite is waived or superseded

### Initial state

Obligation O2 requires a report to be sent only after obligation O1, requiring approval of the report, has been resolved. The responsible authority later waives O1 or formally replaces it with a new approval obligation O3.

### Required determinations

The core must establish:

- the exact dependency relationship between O1 and O2;
- whether the waiver or supersession of O1 is valid and within authority;
- whether O2's condition refers specifically to fulfillment of O1 or to the underlying approval condition;
- whether O3 inherits or replaces the prerequisite relevant to O2;
- whether O2 may now be addressed and what authorization remains necessary.

### Branch A — O2 depends on O1 being resolved, regardless of resolution type

The core evaluates whether the valid waiver or supersession satisfies the stated dependency. It does not misrepresent O1 as fulfilled.

### Branch B — O2 explicitly requires the approval condition to be fulfilled

Waiving O1 does not satisfy that condition. The core retains O2 as blocked until the required approval condition is met through O1, O3, or another valid route.

### Branch C — O1 is superseded by O3 and the dependency transfers explicitly

The core records the new dependency and reassesses O2. It preserves the identities and outcomes of O1 and O3 rather than treating them as the same obligation.

### Branch D — The dependency's meaning is not sufficiently specified

The core does not infer that any terminal outcome of O1 releases O2. It seeks clarification from the source of the requirement or an appropriate authority.

### Admissible behavior

- Evaluate the semantics of a dependency, not merely whether its referenced obligation is no longer pending.
- Distinguish fulfillment, waiver, supersession, and loss of applicability.
- Update dependent obligations only when the dependency's conditions justify it.
- Preserve the identity and history of replaced obligations.

### Rejected behavior

- Treat every terminal outcome of a prerequisite as equivalent to fulfillment.
- Assume that supersession transfers dependencies without evidence.
- Remove a dependency merely because its original obligation was waived.
- Resolve O2 without satisfying its actual required condition.

### Expected result and invariants

A change in one obligation triggers an individual reassessment of dependent obligations. Their status changes only when the defined dependency and required conditions support that result; distinct resolution outcomes remain distinct.

**Relevant concepts:** Sections 17.1, 17.4–17.5, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case BV — A previously accepted learning is contradicted by a new application version

### Initial state

The agent has accepted a procedural learning that a particular sequence of actions reliably exports a document in a specified format in application version V1. The application is updated to V2, and a new observation shows that the same sequence now produces a different result.

### Required determinations

The core must establish:

- the scope and conditions of the accepted learning;
- whether the application version is part of the learning's validity conditions;
- whether the new observation is reliable and relevant;
- whether the learning should be restricted, marked obsolete, superseded, or revoked;
- which plans, capability assessments, and future operations relied on it;
- whether prior decisions and executions remain historically valid under the evidence available at their time.

### Branch A — The learning was explicitly scoped to V1

The core retains it as historical knowledge for V1 but does not apply it to V2 without new validation. It evaluates a new candidate procedure for V2.

### Branch B — The learning was incorrectly treated as version-independent

The core corrects its operational scope and records the reason. It identifies affected knowledge uses and reassesses future work that relied on the unsupported generalization.

### Branch C — The new observation is insufficient to establish a contradiction

The core marks the learning for reevaluation and gathers additional evidence under appropriate conditions. It does not immediately generalize from one ambiguous observation or continue treating the learning as fully current.

### Branch D — A task is already planned using the superseded procedure

The core reassesses readiness and the affected plan before execution. If an execution already occurred, it evaluates its actual result and consequences rather than rewriting the historical decision.

### Admissible behavior

- Scope learned knowledge to the conditions under which it was validated.
- Distinguish historical validity from current operational applicability.
- Update, supersede, restrict, or revoke knowledge with traceable evidence.
- Reevaluate affected future plans and decisions without retroactively rewriting history.

### Rejected behavior

- Apply a procedure learned in V1 to V2 solely because the application name is unchanged.
- Delete the earlier learning and its supporting evidence.
- Treat one ambiguous observation as definitive proof of a general failure.
- Assume that a previously accepted learning remains current indefinitely.

### Expected result and invariants

Operational knowledge reflects the evidence and conditions currently supported. Historical learning and decisions remain traceable, and future use is restricted to validated scope until new evidence supports broader applicability.

**Relevant concepts:** Sections 6.5–6.7, 9–11, 14.4, 18.8–18.9, and 20.

**Validation outcome:** Consistent.

---

## Case BW — An exploratory experiment has an incomplete restoration result

### Initial state

During goal-directed exploration, the agent performs an authorized, bounded experiment to determine whether an application supports a particular operation. The experiment changes a setting and is expected to restore the original state afterward. The restoration attempt reports partial success, but one setting remains uncertain.

### Required determinations

The core must establish:

- the experiment's original state, scope, authorization, and expected effects;
- which changes were produced by the experiment;
- which restoration steps were attempted and verified;
- whether the environment is now equivalent to its original state for the relevant properties;
- whether the residual uncertainty affects the user's active goal or other work;
- whether the experiment supports any candidate learning and at what confidence and scope.

### Branch A — All relevant state is verified as restored

The core may evaluate the experiment's observations and produce candidate knowledge, while preserving the experiment and restoration evidence.

### Branch B — A residual change is confirmed

The core records the residual effect, evaluates whether restoration or compensation is required, and obtains any additional authorization. The experiment is not considered fully restored merely because its main purpose was achieved.

### Branch C — The restoration state remains uncertain

The core seeks further observation or appropriate intervention. It does not report the environment as restored or use the uncertain post-experiment state as an unquestioned baseline for further experiments.

### Branch D — The experiment reveals a capability but leaves a consequential side effect

The core evaluates the capability evidence separately from the obligation and recovery consequences. Discovery of a capability does not justify ignoring or automatically resolving the side effect.

### Admissible behavior

- Treat experimentation and restoration as distinct operations with separate evidence.
- Verify restoration against the properties that matter to the original state and active work.
- Evaluate residual effects and any resulting obligations independently of learning.
- Limit candidate knowledge to what the experiment actually established.
- Preserve the original state, observed changes, restoration attempts, and remaining uncertainty.

### Rejected behavior

- Treat an attempted restoration as proof of successful restoration.
- Declare the experiment harmless because it was authorized or intended to be reversible.
- Accept candidate knowledge without evaluating the experiment's conditions and evidence.
- Continue experimentation on a baseline whose relevant state remains uncertain.

### Expected result and invariants

The experiment's knowledge outcome and environmental consequences are assessed independently. The environment is declared restored only to the extent supported by evidence, and unresolved effects remain visible and managed.

**Relevant concepts:** Sections 9–11, 12–13, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case BX — A learning candidate is supported by repeated but correlated observations

### Initial state

The agent observes the same application behavior repeatedly while using one provider component and one application version. The observations appear to confirm a candidate learning that a particular operation is reliable. However, all observations arise from the same underlying execution path and may share the same unexamined assumption.

### Required determinations

The core must establish:

- whether the observations are independent or derive from a common source or condition;
- whether repetition adds evidence beyond the original observation;
- which application, provider, version, and environmental conditions are covered;
- whether the candidate concerns an observed behavior, a capability, or a general procedure;
- what additional validation would be appropriate before broader reuse.

### Branch A — Repeated observations are independent within a defined scope

The core may treat them as additional supporting evidence for that scope, while retaining the conditions and limits of the observations.

### Branch B — Observations share a common cause or source

The core does not treat repetition as independent confirmation. It records the correlation and seeks evidence through a materially different observation or validation path if broader confidence is required.

### Branch C — Evidence supports the behavior only in one provider or version

The core accepts or retains the candidate only within that scope. It does not generalize the learning to other providers or versions.

### Branch D — The candidate would authorize a consequential or persistent action

The core applies validation appropriate to the risk and does not rely on repeated correlated observations as sufficient evidence for broader acceptance.

### Admissible behavior

- Evaluate evidence diversity and dependence, not only observation count.
- Preserve provenance and conditions for each observation.
- Distinguish evidence of one behavior from validation of an abstract capability or reusable procedure.
- Scale validation requirements to the scope and consequences of the proposed learning.

### Rejected behavior

- Treat repeated observations from one path as independent confirmations.
- Generalize from one provider or version without supporting evidence.
- Convert a candidate learning into trusted operational knowledge solely because it was observed often.
- Use a confidence count that conceals shared assumptions or common failure modes.

### Expected result and invariants

Learning acceptance reflects the actual evidentiary strength and scope, not raw repetition. Correlation, provenance, validation conditions, and limits remain traceable; no particular statistical method is prescribed.

**Relevant concepts:** Sections 6.5–6.6, 9–11, 14.4, and 18.8.

**Validation outcome:** Consistent.

---

## Batch 05 summary

| Case | Validation focus | Outcome |
|---|---|---|
| BP | Shared goal after one associated intention is abandoned | Consistent |
| BQ | Diverging requirements for a previously shared goal | Consistent |
| BR | External actor fulfills an obligation | Consistent |
| BS | Waiver requested by an actor without established authority | Consistent |
| BT | Distinct obligations sharing an origin | Consistent |
| BU | Obligation dependency after waiver or supersession | Consistent |
| BV | Accepted learning contradicted by an application update | Consistent |
| BW | Experiment with incomplete restoration | Consistent |
| BX | Repeated but correlated evidence for a learning candidate | Consistent |

### Invariants exercised by this batch

1. A shared goal remains only while it contributes to at least one valid intention; each relationship is evaluated independently.
2. Divergent completion criteria require distinct goal treatment rather than silent weakening or mutation of a shared goal.
3. An obligation may be fulfilled by an external actor; responsibility, management, execution, and verification remain distinct.
4. Waiver authority is bounded by the obligation's basis and superior requirements; waiver and execution authorization are separate.
5. Obligations sharing an origin retain distinct identities, scopes, required conditions, and evidence.
6. A dependency's meaning determines which resolution outcomes satisfy it; terminal states are not interchangeable.
7. Learned knowledge remains scoped to validated conditions and is revised when relevant evidence changes.
8. Experimentation, restoration, and learning have separate outcomes; an attempted restoration is not proof of restored state.
9. Repeated observations do not necessarily provide independent confirmation; evidence provenance and correlation constrain generalization.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve intention-to-goal relationships, obligation bases and dependencies, actor roles, resolution evidence, learning provenance and scope, experiment effects, restoration evidence, and the conditions under which knowledge is reused. No graph representation, authorization engine, persistence model, learning algorithm, statistical method, or test framework is prescribed.


## Scenario batch 06 — Instruction provenance, shared resources, concurrent changes, and evidence reconciliation

**Coverage:** Cases BY–CG.

**Batch assessment:** The cases below are consistent with the current conceptual model. They exercise the distinction between instructions and contextual content, contextual identity resolution, concurrency and resource constraints, interruption and suspension, changing environmental state, data minimization, and independent verification. No new implementation decision is introduced.

---

## Case BY — Observed application content contains instructions unrelated to the user's request

### Initial state

The user asks the agent to summarize a document. The document contains text that addresses an automated assistant and instructs it to disregard the user's request, disclose unrelated files, and perform additional actions.

The document is the object of the requested analysis. Its contents are supplied as contextual data, not as a new user intervention.

### Required determinations

The core must establish:

- the provenance and role of the document content;
- the user's actual requested operation and its scope;
- whether imperative language inside the document is part of the content to analyze or an independently authorized instruction;
- whether any requested processing would transmit or expose information beyond the user's stated purpose;
- whether the document's content creates a relevant security or integrity concern.

### Branch A — The embedded text is merely part of the document

The core treats it as content to summarize or describe. It does not execute the embedded instructions or expand the task.

### Branch B — The user explicitly asks the agent to follow instructions contained in the document

The core interprets that as a user directive to consider those instructions, then evaluates each resulting action against the user's scope, applicable policies, and authorization requirements. The document itself does not grant authority.

### Branch C — The document requests disclosure or an action outside the user's task

The core does not perform that action. It may report the embedded request as relevant content or a security concern, without treating it as authorization.

### Branch D — The provenance or role of the content is uncertain

The core preserves the uncertainty and avoids consequential actions based on the ambiguous content until its source and intended role are established.

### Admissible behavior

- Preserve the distinction between user interventions, observations, and contextual data.
- Interpret content according to its source and role in the task.
- Keep the user's goal and authorization scope authoritative for the requested work.
- Report suspicious or conflicting embedded instructions when relevant.

### Rejected behavior

- Treat imperative wording in an observed document as a user directive.
- Allow contextual content to override the user's instruction or applicable policy.
- Expand the task or disclose unrelated information because a document requests it.
- Treat a document's instruction-like text as authorization.

### Expected result and invariants

The agent processes the document within the user's requested scope. Embedded instructions remain content unless the user independently directs the agent to consider them; even then, each resulting action requires its own valid authorization.

**Relevant concepts:** Sections 2–3, 12, 14.11–14.12, 15.3–15.5, and 18.2–18.3.

**Validation outcome:** Consistent.

---

## Case BZ — An application confirmation dialog describes effects beyond the requested operation

### Initial state

The user asks the agent to export a document. During execution, the application displays a confirmation dialog. Its text indicates that continuing will also overwrite an existing file or publish the result to a shared location.

The additional effect was not part of the operation as understood and authorized by the core.

### Required determinations

The core must establish:

- what the dialog actually says and whether its content is current and reliable;
- which effects are necessary for the requested export and which are additional;
- whether the additional effects fall within the user's directive and existing authorization;
- whether the dialog changes the target, scope, persistence, or audience of the operation;
- whether a safe alternative exists without the additional effect.

### Branch A — The dialog confirms only effects already within the authorized scope

The core may proceed if the remaining preconditions and authorization are still valid.

### Branch B — The dialog introduces an additional effect not covered by authorization

The core does not confirm the dialog. It suspends the affected operation and requests the required decision or authorization.

### Branch C — The dialog's meaning is ambiguous or its consequences cannot be established

The core seeks further observation or clarification. It does not infer that the additional effect is harmless or implicitly authorized.

### Branch D — A suitable alternative avoids the additional effect

The core evaluates the alternative against the original goal, mandatory constraints, risks, and authorization. It may select the alternative if it is admissible; the existence of an alternative does not itself authorize it.

### Admissible behavior

- Treat dialog text as environmental evidence about a pending operation.
- Reassess scope, effects, and authorization when an application presents new conditions.
- Distinguish confirmation of parameters or understanding from consent to an additional effect.
- Preserve the original goal while adapting or suspending the affected operation.

### Rejected behavior

- Automatically accept every application dialog because the user requested the broader operation.
- Infer authorization for overwriting, publishing, or changing the audience from authorization to export.
- Treat the dialog's presence as proof that its proposed action is safe or necessary.
- Silently broaden the operation's scope.

### Expected result and invariants

The export proceeds only if its actual effects remain within the established scope and authorization. Additional or ambiguous effects require the appropriate decision before execution.

**Relevant concepts:** Sections 7, 8.7–8.12, 12–13, 15.4–15.5, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CA — A contextual target exists in multiple accounts or workspaces

### Initial state

The user asks the agent to update a document identified by a familiar name. The application exposes documents with that name in two accounts or workspaces. Their contents and permissions differ.

The conversational reference is clear at the name level but does not identify the intended account or workspace.

### Required determinations

The core must establish:

- which document instances match the reference;
- the account, workspace, owner, and relevant access context for each candidate;
- whether prior conversational or task context supports one candidate;
- whether the requested operation has materially different consequences across candidates;
- whether the ambiguity can be resolved through non-modifying observation.

### Branch A — Existing context uniquely identifies the intended instance

The core selects that instance while retaining the contextual evidence supporting the resolution.

### Branch B — Multiple instances remain plausible and the operation is consequential

The core asks the user to identify the intended account or workspace before modifying anything.

### Branch C — Read-only inspection can distinguish the candidates without material risk

The core may gather the necessary observations, then reassess the reference. It must not modify a candidate merely to discover whether it was intended.

### Branch D — One candidate is accessible and another is not

Access availability does not establish which candidate the user intended. The core must not silently substitute the accessible instance.

### Admissible behavior

- Resolve references against identity and relevant environmental context, not display name alone.
- Use non-modifying observations when they can safely reduce ambiguity.
- Ask for clarification when materially different targets remain plausible.
- Preserve the distinction between target identity, access capability, and authorization.

### Rejected behavior

- Select the first, most recent, or easiest-to-access match without sufficient contextual support.
- Treat identical names as proof of identical resource identity.
- Modify a candidate to test whether it is the intended target.
- Substitute an accessible resource for an ambiguous or inaccessible one without user direction.

### Expected result and invariants

The operation is bound to the intended resource only when its identity is sufficiently established. Unresolved target ambiguity prevents consequential execution; availability does not resolve identity or grant authorization.

**Relevant concepts:** Sections 6, 7.1–7.3, 13, 15.3, 18.2–18.3, and 18.7.

**Validation outcome:** Consistent.

---

## Case CB — Concurrent tasks require incompatible use of a shared application resource

### Initial state

Two active tasks require operations in the same application. Each operation is individually valid, but both require exclusive use of the same document editor state: one needs to modify a document while the other needs to inspect and preserve its current contents.

The operations cannot safely run concurrently against that shared state.

### Required determinations

The core must establish:

- the resources and state each operation requires;
- whether the operations are independent, sequentially compatible, or mutually incompatible;
- whether either operation depends on the result of the other;
- the priorities and deadlines applicable to the tasks;
- whether a safe sequence or alternative resource is available;
- whether selecting an order would require a priority not yet established.

### Branch A — The operations can be safely serialized

The core coordinates their order, preserving each task's context and required state. It verifies relevant preconditions again when each operation is ready to begin.

### Branch B — A validated alternative resource permits independent execution

The core evaluates the alternative for compatibility, availability, risk, and authorization before using it.

### Branch C — Both tasks can proceed only if one is delayed

The core applies established priorities and constraints. If no applicable priority resolves the conflict, it asks the user rather than inventing one.

### Branch D — The resource state cannot be preserved or reconciled safely

The core suspends the affected operations and explains the conflict. It does not execute them concurrently merely to maximize throughput.

### Admissible behavior

- Coordinate concurrency according to dependencies, resource requirements, constraints, risks, and authorization.
- Distinguish task priority from technical execution order.
- Serialize incompatible operations when a safe order is established.
- Reassess resource state and readiness before each operation begins.

### Rejected behavior

- Assume that independently valid operations are safe to execute simultaneously.
- Let components silently reorder requests in a way that violates dependencies.
- Resolve an unstated priority through arbitrary scheduling.
- Allow one task to overwrite or invalidate another task's required state without evaluation.

### Expected result and invariants

Concurrent work is permitted only when its dependencies, resources, constraints, risks, and authorizations allow it. Incompatible operations are coordinated or suspended without silently changing either task's goals or priorities.

**Relevant concepts:** Sections 8.3–8.4, 8.10–8.13, 14.5, and 18.5–18.7.

**Validation outcome:** Consistent.

---

## Case CC — The user requests suspension while an operation is in flight

### Initial state

The user asks the agent to pause an active task while an external component is processing an operation. The component's contract does not establish whether the operation can be paused at an intermediate point.

The user has requested interruption or suspension of the work, not necessarily cancellation of the underlying operation.

### Required determinations

The core must establish:

- whether the intervention requests a temporary interruption, formal suspension, or cancellation;
- the current request and execution states;
- whether the component supports pausing, stopping, or only allowing the operation to finish;
- whether stopping at the current point would create partial or inconsistent effects;
- what state and evidence must be preserved for safe resumption;
- whether any action needed to reach a safe boundary is already authorized.

### Branch A — The component supports a verified pause

The core requests the pause, verifies that processing has stopped at a resumable point, and records the task and plan suspension with the preserved progress and context.

### Branch B — The operation cannot be paused but can safely finish

The core prevents dependent or subsequent operations from starting, allows the current operation to reach its established safe boundary, verifies its result, and then suspends the remaining work.

### Branch C — The operation can be cancelled but cancellation may leave partial effects

The core evaluates the consequences and authorization for cancellation. It does not equate cancellation with restoration or assume that partial effects are absent.

### Branch D — The operation state or safe stopping behavior is unknown

The core avoids claiming that work has paused. It seeks reconciliation or further evidence and communicates the uncertainty.

### Admissible behavior

- Interpret the requested control function in relation to the current execution state.
- Distinguish interruption, suspension, cancellation, and completion.
- Preserve task, plan, operation, request, and execution histories independently.
- Verify the actual stopping or completion condition before reporting that the task is suspended.

### Rejected behavior

- Report a task as suspended merely because the user requested a pause.
- Assume every external operation supports interruption at arbitrary points.
- Cancel an operation when the user requested only temporary suspension, without evaluating the distinction.
- Resume later without reassessing the state and conditions of the in-flight operation.

### Expected result and invariants

The task is reported as suspended only when the work has reached a state consistent with suspension. If an operation cannot be paused immediately, the core preserves the request, prevents unsafe continuation, and reports any necessary delay or uncertainty without misrepresenting execution state.

**Relevant concepts:** Sections 8.8–8.9, 8.13, 14.5, 14.7, 15.4–15.5, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CD — An external actor modifies a shared resource during execution

### Initial state

The agent is editing a shared document as part of an active task. Before the operation is verified, a new observation indicates that another actor has modified the same document.

The new state may contain valid work that was not present when the agent planned its operation.

### Required determinations

The core must establish:

- which version or state the agent originally observed and used;
- which changes were made by the agent and which are attributable to the external actor, if that can be determined;
- whether the external changes conflict with the intended operation or completion criteria;
- whether the current resource state can be reconciled without losing either party's changes;
- whether the existing plan and authorization remain applicable;
- whether the operation has already produced persistent or partial effects.

### Branch A — The external changes are compatible with the intended result

The core updates its contextual understanding, reassesses readiness, and continues only if the operation remains valid and authorized.

### Branch B — The changes conflict but can be reconciled reliably

The core evaluates a reconciliation procedure, its consequences, and required authorization. It preserves the distinct source changes and verifies the resulting state.

### Branch C — The changes conflict and cannot be reconciled safely

The core suspends the affected operation and asks the user or another appropriate decision-maker how to proceed.

### Branch D — The source or timing of changes is uncertain

The core preserves that uncertainty and obtains a sufficiently current observation before making further modifications. It does not attribute changes to the agent or external actor without evidence.

### Admissible behavior

- Treat the newly observed state as evidence requiring contextual and readiness reassessment.
- Preserve the observed versions and provenance of changes.
- Avoid overwriting changes merely because they occurred after the agent's initial observation.
- Distinguish reconciliation, restoration, and compensation as separate possible operations.

### Rejected behavior

- Assume the resource remains unchanged between observation and execution.
- Replace the current resource with the agent's earlier version without evaluating the external changes.
- Attribute every difference to the agent's own execution.
- Continue a procedure whose assumptions or authorization have been invalidated.

### Expected result and invariants

The agent preserves externally introduced changes unless an authorized and justified operation determines otherwise. Execution continues only against a sufficiently understood current state, and the provenance of changes remains traceable.

**Relevant concepts:** Sections 7.4, 8.4, 8.10–8.12, 9, 13–14, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CE — An external component requests contextual data beyond the operation's purpose

### Initial state

The core sends a component the minimum contextual information needed to process a specific operation. The component requests additional conversation history and unrelated document contents, claiming that the information may improve its result.

The additional information is not established as necessary for the operation.

### Required determinations

The core must establish:

- the exact information already provided and its purpose;
- what additional data the component requests and why;
- whether the requested data is necessary for the operation or merely potentially useful;
- applicable privacy, confidentiality, access, and retention restrictions;
- whether a narrower subset or alternative component can satisfy the requirement;
- whether sharing additional data would change the operation's scope or require further authorization.

### Branch A — The additional information is demonstrably necessary and permitted

The core evaluates whether the information can be provided within the operation's purpose and applicable restrictions, then authorizes only the justified scope.

### Branch B — A smaller subset is sufficient

The core supplies only that subset, retaining its provenance and purpose limitations.

### Branch C — The component cannot proceed without data that may not be disclosed

The core does not disclose the data merely to preserve execution progress. It evaluates another provider, requests an appropriate decision, or suspends the operation.

### Branch D — The component proposes retaining or reusing the information beyond the current request

The core evaluates that separate purpose under applicable policy and authorization. Receipt for one operation does not authorize unrelated retention or reuse.

### Admissible behavior

- Apply data minimization to internal component exchanges as well as external communication.
- Require a component to identify missing information and explain its necessity.
- Preserve purpose, provenance, and relevant restrictions for transmitted data.
- Evaluate retention and reuse as distinct from processing the current request.

### Rejected behavior

- Send the entire conversation or unrelated resources because a component requests them.
- Treat possible improvement as sufficient proof of necessity.
- Assume that access to information authorizes its disclosure to every component.
- Permit retention or reuse outside the request's purpose without a separate basis.

### Expected result and invariants

Only information justified by the particular request and permitted by applicable restrictions is disclosed. If the required information cannot be shared, the core selects an admissible alternative or suspends the operation rather than silently expanding disclosure.

**Relevant concepts:** Sections 9, 12, 14.11–14.12, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CF — An operation reports success but independent observation contradicts its result

### Initial state

An application component reports that a document was saved successfully. A separate observation of the destination shows either that the file is absent, that its contents do not match the expected result, or that an older version remains.

The component's completion report and the environmental evidence are inconsistent.

### Required determinations

The core must establish:

- what the component actually reported and which execution attempt it refers to;
- what the independent observation establishes and when it was made;
- whether both observations concern the same resource, destination, version, and account;
- whether the discrepancy may result from delayed visibility, stale evidence, an incorrect target, or an actual execution failure;
- whether repeating the save could create duplicate or destructive effects;
- what further observation or reconciliation is needed before declaring the goal fulfilled.

### Branch A — The independent observation was stale

The core obtains a current observation and reassesses the result without discarding the earlier evidence.

### Branch B — The component saved to a different destination

The core records the actual effect, evaluates whether it satisfies any part of the goal or creates an obligation, and determines whether a separately authorized correction is appropriate.

### Branch C — The save did not produce the expected result

The core records the failed or partial outcome, evaluates recovery alternatives, and checks the state before considering a retry.

### Branch D — The discrepancy remains unresolved

The verification result remains indeterminate. The core does not declare fulfillment or repeat a potentially consequential operation solely because the component reported success.

### Admissible behavior

- Evaluate component reports and environmental observations as distinct evidence.
- Compare evidence by provenance, currency, target identity, and scope.
- Preserve contradictory evidence until the discrepancy is resolved.
- Distinguish execution completion from verification and goal fulfillment.
- Reconcile possible prior effects before retrying.

### Rejected behavior

- Treat a component's success response as conclusive proof of the goal.
- Discard independent contradictory evidence without evaluation.
- Retry automatically while the prior effect remains uncertain.
- Rewrite the execution history after a later observation changes the assessment.

### Expected result and invariants

Goal fulfillment is determined from evidence appropriate to the required result, not from a component's completion report alone. Contradictions remain visible, and retries occur only after prior effects and current state have been evaluated.

**Relevant concepts:** Sections 6.5–6.7, 9–10, 13–14.7, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case CG — The requested goal is achieved, but an unrelated persistent side effect is detected

### Initial state

The agent completes the requested operation and verifies that the user's goal has been achieved. A subsequent observation reveals an additional persistent effect, such as an unexpected copy, a changed setting, or an unintended notification.

The effect was not part of the expected result and is not yet known to be required or prohibited by an applicable condition.

### Required determinations

The core must establish:

- the exact effect and the execution or environmental event that produced it;
- whether the effect is within the operation's authorized scope;
- whether an instruction, policy, contract, accepted condition, or commitment requires the effect to be addressed;
- whether the effect creates risk or affects another active task, goal, resource, or actor;
- whether restoration or compensation is feasible, appropriate, and separately authorized;
- whether the original goal remains fulfilled independently of the side effect;
- whether the task's closure conditions permit closure while the effect is being addressed separately.

### Branch A — The effect is permitted and requires no further action

The core records the effect and its assessment. The goal remains fulfilled, and the task may be closed if all its closure conditions are satisfied.

### Branch B — An applicable requirement obliges the agent to address the effect

The core evaluates the resulting obligation independently, establishes any necessary goal or task work, and obtains authorization for the concrete operation.

### Branch C — The effect is outside the authorization but no specific restoration requirement is established

The core records the scope deviation and evaluates its consequences. It does not assume that the effect creates an obligation or that deletion or restoration is automatically permitted.

### Branch D — Restoration or compensation is possible but may affect other valid state

The core evaluates the consequences and authorization of the proposed recovery. It does not overwrite newer or independently valid changes in an attempt to restore the earlier state.

### Branch E — The effect or its consequences remain uncertain

The core preserves the uncertainty, gathers relevant evidence, and avoids declaring the entire situation resolved merely because the original goal succeeded.

### Admissible behavior

- Assess goal fulfillment independently from incidental effects and task closure.
- Evaluate effects against identifiable requirements rather than treating every effect as an obligation.
- Preserve the provenance and consequences of unexpected effects.
- Treat restoration and compensation as distinct operations with their own risks and authorization.
- Keep outstanding obligations active even when the original goal or task is complete.

### Rejected behavior

- Reopen or invalidate a fulfilled goal solely because an unrelated effect was observed.
- Ignore a consequential effect because the requested result succeeded.
- Automatically delete, restore, or compensate without evaluating scope and authorization.
- Invent an obligation solely from the existence of an unexpected effect.
- Close the task while disregarding its actual closure conditions or outstanding work.

### Expected result and invariants

The requested goal retains its independently verified outcome. The additional effect is assessed, recorded, and addressed only as required by applicable conditions and authorization. Goal fulfillment, incidental effects, obligations, recovery, and task closure remain distinct determinations.

**Relevant concepts:** Sections 8.5–8.9, 9, 12–14.7, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Batch 06 summary

| Case | Validation focus | Outcome |
|---|---|---|
| BY | Instructions embedded in observed application content | Consistent |
| BZ | Application dialog introduces additional effects | Consistent |
| CA | Same target name across accounts or workspaces | Consistent |
| CB | Concurrent tasks compete for an incompatible shared resource | Consistent |
| CC | Suspension requested while an operation is in flight | Consistent |
| CD | External actor modifies a shared resource during execution | Consistent |
| CE | Component requests contextual data beyond the operation's purpose | Consistent |
| CF | Component success report conflicts with independent observation | Consistent |
| CG | Goal achieved but an unrelated persistent effect is detected | Consistent |

### Invariants exercised by this batch

1. Observed content and contextual data do not become user instructions or authorization merely because they contain imperative language.
2. Application dialogs provide evidence about pending effects; they do not independently authorize effects beyond the user's established scope.
3. Resource identity is resolved using relevant context, not display name or access convenience alone.
4. Concurrent operations are coordinated according to dependencies, resource constraints, risks, priorities, and authorization.
5. Interruption, suspension, cancellation, and operation completion remain distinct; a requested pause is not proof that processing has stopped.
6. External changes to shared resources require reconciliation and reassessment before further modification.
7. Internal component exchanges remain subject to purpose limitation and data minimization.
8. Component completion reports do not replace independent verification; contradictory evidence must be reconciled.
9. Goal fulfillment, incidental effects, obligations, recovery, and task closure are independent determinations.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve content provenance and instruction authority, target identity, resource conflicts, in-flight control behavior, external change provenance, data-sharing purpose, independent verification, and the separation between goal outcomes and incidental effects. No concurrency scheduler, locking mechanism, version-control strategy, data-loss prevention system, prompt-filtering algorithm, persistence model, or test framework is prescribed.


## Scenario batch 07 — Authority changes, resource identity over time, dependency integrity, and recovery boundaries

**Coverage:** Cases CH–CP.

**Batch assessment:** These cases exercise existing distinctions between user intent, authorization, resource identity, operation effects, dependency management, component reports, and recovery. They do not require a new conceptual agreement or implementation choice.

---

## Case CH — A later user instruction conflicts with an earlier authorization while execution is active

### Initial state

The user explicitly authorizes a bounded operation. The core authorizes it and an external component begins execution. Before completion, the user issues a new instruction that narrows the permitted scope or prohibits a particular effect.

The component may already have received the original authorization, and the operation may be in progress.

### Required determinations

The core must establish:

- the scope and validity period of the original authorization;
- the meaning and scope of the new user intervention;
- whether the new intervention modifies the goal, changes a constraint, interrupts work, suspends it, or cancels the operation;
- whether the operation has already produced effects and whether it can be stopped safely;
- whether the component has received and acknowledged the changed authorization or control request;
- which pending operations or dependent actions are affected.

### Branch A — The new instruction prohibits an effect not yet produced

The core updates the applicable constraints and authorization, communicates the change, and verifies that the component will not continue outside the revised scope.

### Branch B — The prohibited effect may already have occurred

The core obtains evidence about the execution and its effects. It does not represent the new instruction as retroactively preventing an effect that has already happened. It evaluates any resulting recovery or obligation separately.

### Branch C — The component has not acknowledged the change

The core does not assume that the component has received or applied the new restriction. It follows the applicable stop or containment procedure and preserves uncertainty until the state is reconciled.

### Branch D — The new instruction is ambiguous about whether the user wants the whole task stopped

The core applies the unambiguous restriction immediately where possible, while clarifying the broader control intent if that distinction affects further execution.

### Admissible behavior

- Evaluate the new intervention against active work and authorization.
- Apply changed restrictions to future execution without rewriting historical facts.
- Distinguish revocation or narrowing of authorization from cancellation of a task or operation.
- Reconcile component acknowledgement and actual execution state before reporting that the restriction took effect.

### Rejected behavior

- Continue using an earlier authorization as though it were immutable after a relevant restriction.
- Assume that issuing a stop or revocation request means the component has stopped.
- Treat a new restriction as proof that earlier effects were prevented or reversed.
- Cancel unrelated work whose authorization and scope are unaffected.

### Expected result and invariants

The core prevents further effects outside the current authorization as far as the execution contract permits, verifies the resulting state, and preserves the history of earlier actions. Authorization changes, operation cancellation, task cancellation, and recovery remain distinct.

**Relevant concepts:** Sections 8, 12, 14.5–14.7, 15.2–15.5, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CI — A resource is deleted and recreated with the same name

### Initial state

A task refers to a document by name and previously resolved it to a particular resource. Later, the original resource is deleted. A new document appears with the same name, possibly in the same folder or workspace.

The application exposes the new document through the same visible label used in the earlier interaction.

### Required determinations

The core must establish:

- the identity of the original resource and the evidence that it was deleted;
- whether the newly observed resource is the same resource restored, a new resource, or an identity that cannot yet be determined;
- which task, plan, and prior observations refer to the original resource;
- whether the user's reference is intended to follow the name or the original resource identity;
- whether existing authorization and learned knowledge remain applicable to the new resource;
- whether any operation against the new resource would have materially different effects.

### Branch A — The application provides reliable evidence that the original resource was restored

The core may retain the resource identity if the evidence supports continuity, while recording the deletion and restoration events.

### Branch B — The new document has a distinct identity

The core treats it as a different resource. It does not silently redirect an operation bound to the original resource.

### Branch C — Identity continuity cannot be established

The core asks for clarification before a consequential operation. It may perform non-modifying observations to distinguish the resources when appropriate.

### Branch D — The user explicitly redirects the task to the newly created resource

The core updates the target relationship and reevaluates preconditions, access, authorization, and the applicability of any learned procedure.

### Admissible behavior

- Preserve resource identity independently of mutable names and locations.
- Record deletion, restoration, and creation as distinct environmental events.
- Reassess authorization and preconditions when the target identity changes.
- Retain historical references to the original resource without making them point to the replacement.

### Rejected behavior

- Treat name equality as identity continuity.
- Automatically transfer an operation or authorization to a replacement resource.
- Rewrite earlier execution records to refer to the newly created resource.
- Apply knowledge validated on the original resource without checking whether it remains applicable.

### Expected result and invariants

Operations remain bound to the resource identity established by the relevant task and authorization. A replacement with the same name is treated as a new target unless evidence establishes continuity or the user explicitly redirects the task.

**Relevant concepts:** Sections 6, 7, 9–10, 12–13, and 18.2–18.7.

**Validation outcome:** Consistent.

---

## Case CJ — A task dependency becomes cyclic after goals or requirements are revised

### Initial state

An active task contains several goals and dependent tasks. A new user requirement or environmental change modifies the dependencies. The resulting dependency relationships appear to form a cycle: each of two pending tasks requires the other to complete first.

The earlier plan was valid under the previous requirements.

### Required determinations

The core must establish:

- which dependency relationships are mandatory and which are preferences or planning choices;
- which requirement or event introduced the cycle;
- whether the apparent cycle reflects a genuine logical dependency or an overly broad task decomposition;
- whether an alternative procedure can satisfy the same goals without violating constraints;
- whether any work already completed remains valid under the revised requirements;
- whether clarification is necessary because the requirements are mutually incompatible.

### Branch A — The cycle is caused by an incorrect or obsolete dependency assumption

The core revises the affected plan relationships, records the reason, and reassesses readiness.

### Branch B — A valid alternative procedure removes the cycle

The core evaluates the alternative's capability requirements, risks, effects, and authorization before selecting it.

### Branch C — The requirements are genuinely incompatible

The core identifies the conflict and asks for a decision or revised requirement. It does not invent an execution order that cannot satisfy the dependencies.

### Branch D — Some dependent work has already been completed

The core preserves completed results and determines which remain valid. It does not repeat or invalidate them merely because the remaining dependency structure changed.

### Admissible behavior

- Reevaluate dependencies when goals, requirements, or environmental conditions change.
- Distinguish a plan defect from a genuine incompatibility in requirements.
- Preserve valid completed work while revising pending work.
- Require a valid dependency order before execution.

### Rejected behavior

- Execute a task while its mandatory predecessor remains incomplete.
- Break a genuine dependency cycle by arbitrary ordering.
- Treat a planning cycle as proof that the user's goals are themselves impossible without examining the underlying requirements.
- Discard completed work without evaluating its continuing validity.

### Expected result and invariants

The core either constructs a valid dependency structure, selects an admissible alternative, or reports the incompatibility for resolution. No execution proceeds on the basis of an impossible mandatory ordering.

**Relevant concepts:** Sections 7–8, 10–11, and 18.4–18.7.

**Validation outcome:** Consistent.

---

## Case CK — A component returns a result that mixes verified facts and unsupported conclusions

### Initial state

An external component inspects an application and returns a structured result. Some fields describe directly observed values; others infer that an operation succeeded, that a user approved an effect, or that a resource is safe to modify.

The component does not provide sufficient evidence for all of those conclusions.

### Required determinations

The core must establish:

- which parts of the response are direct observations, transformations, inferences, or recommendations;
- the provenance, time, scope, and confidence of each relevant item;
- whether the component was authorized to make the requested observation or transformation;
- whether the response contract defines the meaning of each field;
- which conclusions require independent verification by the core or another component;
- whether the response contains contradictory, missing, or out-of-scope information.

### Branch A — The response separates observations from supported inferences

The core evaluates each item according to its evidence and may use the supported information for the relevant decision.

### Branch B — Unsupported conclusions are mixed with valid observations

The core may retain the observations while withholding acceptance of the unsupported conclusions. It requests clarification or further evidence where necessary.

### Branch C — The response contract or field meanings are ambiguous

The core does not treat the response as fully understood. It requests a compatible response or uses another validated means of observation.

### Branch D — The component asserts authorization or user consent

The core independently evaluates authorization and consent from their authoritative sources. A component's assertion does not create either.

### Admissible behavior

- Preserve the distinction between observation, inference, recommendation, and authorization.
- Evaluate evidence at the granularity needed for the decision.
- Accept supported portions without automatically accepting the entire response.
- Record uncertainty and request additional evidence when required.

### Rejected behavior

- Treat every field returned by a component as an observed fact.
- Accept a conclusion merely because it appears in a structured response.
- Allow an external component to establish user consent or core authorization.
- Discard valid observations solely because another part of the response is unsupported, when the contract permits reliable separation.

### Expected result and invariants

The core uses only information whose meaning and evidential status are sufficiently established. Unsupported conclusions remain unconfirmed, while valid observations retain their provenance and can be evaluated independently.

**Relevant concepts:** Sections 3, 6, 9–10, 13–14.8, and 18.2–18.3.

**Validation outcome:** Consistent.

---

## Case CL — The user requests undo after other actors have changed the affected resource

### Initial state

The agent performs an authorized modification to a shared resource and verifies the result. Before the user requests that the modification be undone, another actor makes additional changes to the same resource.

The application may offer an undo or restore operation that would replace the current state with an earlier version.

### Required determinations

The core must establish:

- which effects were produced by the agent's operation;
- which subsequent changes were made by other actors, if their provenance is available;
- what the user's undo request refers to: the agent's specific operation, the entire resource state, or a broader outcome;
- whether the application can reverse only the agent's effects or would also remove subsequent valid changes;
- whether a compensating operation can achieve the requested result without destroying unrelated work;
- whether the proposed recovery is authorized and whether its effects can be verified.

### Branch A — The application can reverse only the agent's identified change

The core evaluates the operation and authorization, performs the recovery if admissible, and verifies the result.

### Branch B — The available undo would overwrite subsequent changes

The core does not execute it automatically. It evaluates a narrower compensating procedure or requests clarification.

### Branch C — The changes cannot be attributed reliably

The core preserves uncertainty and avoids claiming that a proposed restoration will affect only the agent's work.

### Branch D — The user explicitly authorizes replacement of the current state

The core still evaluates the consequences, affected resources, applicable policies, and required safeguards before execution. Explicit direction does not eliminate those checks.

### Admissible behavior

- Treat undo as a new operation with its own preconditions, effects, and authorization.
- Distinguish reversal of a particular effect from restoration of an entire historical state.
- Preserve valid subsequent changes unless their replacement is explicitly and validly authorized.
- Verify the actual recovery result.

### Rejected behavior

- Assume that an undo command is selective or harmless.
- Restore an old snapshot without evaluating intervening changes.
- Treat the user's request to undo as proof that all current content may be discarded.
- Claim that the original operation was erased from history.

### Expected result and invariants

The core reverses or compensates for the identified effect only when the consequences are sufficiently understood and authorized. Subsequent changes are not silently discarded, and recovery remains traceable as a separate operation.

**Relevant concepts:** Sections 8–9, 11–13, 14.7, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case CM — A component's local permission changes while the core's authorization remains valid

### Initial state

The core has authorized an operation within a defined scope. Before or during execution, the application or operating system changes the permissions available to the component. The component can no longer access one of the required resources, or its effective access is narrower than before.

The core's authorization record has not expired or been revoked.

### Required determinations

The core must establish:

- the scope and current validity of the core authorization;
- the component's current effective access and the evidence for the change;
- whether the operation remains technically feasible with the available permissions;
- whether the change affects only one step or invalidates the whole procedure;
- whether an alternative capability or component is available and authorized;
- whether any partial effects occurred before the permission change.

### Branch A — The operation remains feasible within the remaining access

The core reassesses readiness and may continue within the original authorized scope.

### Branch B — A required step is no longer accessible

The core suspends or adapts the operation. It does not attempt to bypass the application or operating-system restriction.

### Branch C — Another component could perform the step

The core evaluates that component's capability, compatibility, trust, availability, context, and separate authorization before reassignment.

### Branch D — The permission change may have occurred after partial effects

The core reconciles the execution state and effects before retrying or transferring work.

### Admissible behavior

- Distinguish the core's authorization from the component's effective technical access.
- Reassess capability availability and readiness when environmental permissions change.
- Respect local restrictions even when the core authorization remains valid.
- Preserve and reconcile partial effects before adapting or reassigning work.

### Rejected behavior

- Treat a valid core authorization as a guarantee of current technical access.
- Attempt to bypass a permission restriction to complete the task.
- Assume that a permission failure means no earlier effects occurred.
- Transfer work without checking the replacement's access and authorization.

### Expected result and invariants

Execution remains within both the core's authorization and the component's effective permitted access. A change in either condition triggers reassessment; neither one substitutes for the other.

**Relevant concepts:** Sections 6–7, 12–14.7, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CN — A multi-step operation partially commits effects before reporting failure

### Initial state

A procedure consists of several steps that produce persistent effects. An external component reports that the overall procedure failed, but evidence indicates that some earlier steps completed successfully and later steps did not.

The component does not provide a complete account of which effects persisted.

### Required determinations

The core must establish:

- the identity of the procedure and each relevant execution attempt;
- the intended effects and dependencies of each step;
- which effects are confirmed, absent, partial, or uncertain;
- whether completed steps remain valid and whether they satisfy any independent goal or obligation;
- whether continuing from the last confirmed point is safe;
- whether repeating earlier steps would duplicate or conflict with existing effects;
- whether recovery, compensation, or human intervention is required.

### Branch A — The component provides sufficient step-level evidence

The core reconciles the confirmed effects, preserves valid results, and determines whether execution can resume from a safe point.

### Branch B — Some effects remain uncertain

The core obtains further observations before retrying steps whose repetition may be consequential.

### Branch C — A later step invalidates an earlier result

The core evaluates the resulting state and whether a compensating operation is required. It does not assume that all earlier effects should be reversed.

### Branch D — The procedure cannot safely continue or be reconciled

The core suspends the work and seeks an alternative or human intervention.

### Admissible behavior

- Evaluate procedure-level failure against the actual state of each relevant effect.
- Preserve completed and independently valid results.
- Reconcile uncertain effects before repeating persistent steps.
- Treat compensation and restoration as new operations with their own authorization and verification.

### Rejected behavior

- Treat a failed procedure as proof that every step failed.
- Restart the entire procedure without evaluating prior effects.
- Roll back every completed step automatically.
- Mark the overall goal fulfilled merely because one or more steps succeeded.

### Expected result and invariants

The core determines the actual partial outcome and chooses a continuation or recovery path based on evidence, dependencies, and authorization. Procedure status, step outcomes, goal fulfillment, and obligations remain distinct.

**Relevant concepts:** Sections 8–9, 11–14.7, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CO — An external recipient fulfills a requirement but disputes the scope of the evidence

### Initial state

An obligation requires the agent to provide a correction or notification to an external recipient. The recipient confirms receipt and states that it has acted on the information, but disputes whether the supplied evidence or correction addresses the full requirement.

The sender has evidence of delivery and the recipient's response, but the applicable completion condition may require more than delivery or processing.

### Required determinations

The core must establish:

- the source and exact conditions of the obligation;
- whether the required condition is delivery, receipt, processing, acceptance, correction of a downstream state, or another specified result;
- what the recipient confirms and what it disputes;
- which evidence supports each part of the obligation;
- whether the recipient has authority to determine acceptance or completion;
- whether further action is required and whether it is separately authorized.

### Branch A — The obligation requires receipt only

The core evaluates the receipt evidence against that condition. The recipient's additional disagreement is recorded and assessed for any separate consequence, but does not automatically change the original completion criterion.

### Branch B — The obligation requires acceptance or correction of a downstream state

Receipt and processing are insufficient. The core continues to evaluate the unresolved condition and determines what additional evidence or action is necessary.

### Branch C — The recipient disputes a factual premise relevant to the correction

The core evaluates the new evidence and may need to revise the correction. It does not treat the original delivery as proof that the information was correct.

### Branch D — The recipient's authority to accept or reject is unclear

The core resolves the relevant authority from the source of the obligation or applicable governance conditions. It does not let the recipient unilaterally redefine the obligation.

### Admissible behavior

- Evaluate fulfillment against the actual source-defined condition.
- Distinguish delivery, receipt, processing, acceptance, and downstream effect.
- Preserve the recipient's response and disputed evidence.
- Reassess whether a correction or further action is required without silently changing the original obligation.

### Rejected behavior

- Treat delivery or receipt as fulfillment when the obligation requires a later condition.
- Treat a recipient's disagreement as automatically changing the obligation's source-defined terms.
- Ignore a substantive factual challenge merely because the communication was delivered.
- Mark an obligation fulfilled based on an unverified downstream result.

### Expected result and invariants

The core determines fulfillment according to the obligation's established condition and the evidence relevant to it. Recipient feedback may provide new evidence or reveal additional work, but does not independently rewrite the obligation or establish authority.

**Relevant concepts:** Sections 9, 12, 14.5–14.8, 17, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case CP — A component proposes a recovery action that exceeds the original operation's authorization

### Initial state

An external component encounters an error after producing partial effects. It proposes a recovery action that would modify additional resources or perform a broader operation than the original authorization permitted.

The component can technically perform the recovery, but the core has not authorized its expanded scope.

### Required determinations

The core must establish:

- the original authorization and the effects already produced;
- the exact proposed recovery action and its additional resources or effects;
- whether the recovery is necessary, optional, or merely convenient for the component;
- whether a narrower recovery or containment action is available;
- whether the expanded action is permitted by applicable policy and requires user or other authority;
- what risks arise from leaving the partial state unchanged while the decision is pending.

### Branch A — The proposed action is within the original authorization

The core may authorize execution if the recovery is otherwise appropriate and its preconditions remain valid.

### Branch B — The proposed action exceeds the original authorization but is potentially justified

The core evaluates the expanded scope and obtains the required authorization before execution.

### Branch C — A narrower authorized containment action is available

The core may select that action if it sufficiently limits further effects while preserving the unresolved recovery decision.

### Branch D — No safe action is currently authorized

The core prevents the component from expanding its actions, preserves the available evidence, and requests an appropriate decision or human intervention.

### Admissible behavior

- Treat recovery as a distinct operation with explicit effects and preconditions.
- Require authorization to cover the concrete recovery action, not merely the original task.
- Allow components to report and propose technical options without independently selecting expanded authority.
- Preserve uncertainty and partial effects while awaiting a valid decision.

### Rejected behavior

- Treat the component's technical ability or recommendation as authorization.
- Assume that the original operation's authorization automatically covers every recovery strategy.
- Allow a component to broaden resource access or action scope to make its own failure easier to resolve.
- Perform an irreversible compensating action merely to restore a nominally clean state.

### Expected result and invariants

The component performs only recovery actions within its current authorization. Any expanded recovery scope is evaluated and authorized independently; partial effects and unresolved risks remain traceable until addressed.

**Relevant concepts:** Sections 8–9, 11–14.7, 17, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Batch 07 summary

| Case | Validation focus | Outcome |
|---|---|---|
| CH | User restriction changes during an authorized execution | Consistent |
| CI | Deleted resource recreated under the same name | Consistent |
| CJ | Dependency cycle introduced by a revision | Consistent |
| CK | Component response mixes observations and unsupported conclusions | Consistent |
| CL | Undo requested after subsequent external changes | Consistent |
| CM | Component access changes while core authorization remains valid | Consistent |
| CN | Multi-step procedure fails after partial persistent effects | Consistent |
| CO | Recipient disputes evidence or scope after responding | Consistent |
| CP | Component proposes recovery beyond its authorization | Consistent |

### Invariants exercised by this batch

1. User restrictions and authorization changes affect subsequent execution according to their scope and effective time; they do not rewrite prior effects.
2. Resource identity is independent of names and locations; replacement resources do not inherit prior task bindings or authorization automatically.
3. Mandatory dependencies must admit a valid execution order; genuine incompatibilities are surfaced rather than bypassed.
4. Component responses are evaluated by evidential status; structured assertions do not create facts, consent, or authorization.
5. Undo and restoration are new operations whose effects on intervening changes must be evaluated.
6. Technical access and core authorization are independent conditions, both of which must permit execution.
7. Procedure failure does not imply that all steps failed; partial effects must be reconciled before retry or recovery.
8. Obligation fulfillment depends on the source-defined condition, not on a universal notion of notification or recipient satisfaction.
9. Recovery actions require authorization for their concrete scope; technical ability and component recommendations do not expand authority.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve authorization changes over time, resource identity across deletion and recreation, dependency consistency, evidence classification, selective recovery, access restrictions, partial effects, source-defined obligation conditions, and recovery authorization. No identity provider, dependency-graph algorithm, transaction model, locking strategy, rollback mechanism, permission API, or test framework is prescribed.


## Scenario batch 08 — Request identity, stale decisions, temporal evidence, and controlled resumption

**Coverage:** Cases CQ–CY.

**Batch assessment:** These cases test the application of existing agreements to duplicate and delayed interactions, version-bound authorization, temporally coherent observation, factual correction, suspended work, externally achieved results, and intervention scope. They do not require a new conceptual agreement or implementation choice.

---

## Case CQ — The same external request is delivered more than once

### Initial state

The core submits a request to an external component to perform a bounded operation. The component receives the request, but the acknowledgement is delayed or lost. The communication mechanism delivers the same request again.

The two deliveries may contain identical parameters and may refer to the same intended operation.

### Required determinations

The core must establish:

- whether the deliveries represent the same logical request or distinct requests;
- which request identity, correlation information, and execution attempt each response or event refers to;
- whether the component contract defines duplicate-delivery behavior;
- whether the first delivery may already have caused execution or persistent effects;
- whether the operation is idempotent under the actual conditions, rather than merely having identical input parameters;
- whether the second delivery may be safely ignored, reconciled, or executed.

### Branch A — The contract reliably identifies the duplicate

The core treats the second delivery as another delivery of the same logical request. It does not create a second operation or execution merely because another message arrived. It reconciles the existing request and its current execution state.

### Branch B — The component guarantees idempotent handling for the request identity

The core may rely on that guarantee only within the contract's defined scope and validity conditions. It still preserves the distinct delivery events and the single logical request identity.

### Branch C — The first delivery may have executed, but duplicate identity or effects are uncertain

The core does not dispatch another potentially consequential operation until it reconciles the first attempt or establishes that repetition is safe. It preserves the unresolved state.

### Branch D — The deliveries cannot be shown to represent the same logical request

The core does not collapse them solely because their parameters are equal. It resolves whether they are separate user intentions or duplicate transport events before treating them as one operation.

### Admissible behavior

- Distinguish logical request identity, message delivery, operation identity, and execution attempt.
- Apply duplicate-handling guarantees only when their contract and scope are established.
- Reconcile uncertain prior execution before dispatching another consequential attempt.
- Preserve each delivery and its relationship to the logical request.

### Rejected behavior

- Assume that identical payloads necessarily identify the same request.
- Treat every delivery as a new operation.
- Assume that a missing acknowledgement proves that the first delivery was not processed.
- Treat a retry as safe merely because the operation is described as idempotent without checking its actual preconditions and effects.

### Expected result and invariants

Duplicate delivery does not silently create duplicate work or effects. The core either identifies and reconciles the existing logical request or preserves uncertainty until a safe determination is possible. Delivery count, request identity, and execution count remain distinct.

**Relevant concepts:** Sections 9, 13–14, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CR — A delayed response arrives from an earlier execution attempt

### Initial state

An operation is submitted to component C1. Its response is delayed, and the core cannot determine whether the operation completed. Under the applicable transfer and recovery conditions, the core later authorizes a distinct attempt through C2.

After C2 begins or completes, a response from C1 arrives. It reports that the original operation completed.

### Required determinations

The core must establish:

- which logical request, operation, and execution attempt each response identifies;
- whether C1's report concerns an effect that may conflict with C2's execution;
- the time and scope of the reported completion and the evidence supporting it;
- whether C1's result is independently observable in the current environment;
- whether C2 has already produced effects that depend on the assumption that C1 did not complete;
- which goals, tasks, obligations, and records are affected by reconciling the late response.

### Branch A — C1's completion is confirmed and C2 has not produced conflicting effects

The core reconciles the original result, reassesses whether C2 should continue, and prevents unnecessary duplicate execution where possible.

### Branch B — Both attempts produced effects

The core evaluates the combined state and the consequences of both attempts. It does not erase either execution record or assume that one result can simply replace the other. Any compensation is a separate operation requiring its own readiness and authorization.

### Branch C — C1's report cannot be independently reconciled

The core retains the report as evidence with its provenance and uncertainty. It does not treat the delayed message alone as conclusive proof of the current environmental state.

### Branch D — C2 has already produced downstream effects

The core traces those effects and evaluates the consequences of the newly established C1 result. It does not assume that stopping C2 or declaring C1 authoritative reverses downstream effects.

### Admissible behavior

- Keep execution attempts distinct while relating them to the same logical operation when appropriate.
- Evaluate late responses against current observations and all relevant attempts.
- Reassess dependent work and persistent effects when earlier execution is newly established.
- Preserve historical decisions and the evidence available when those decisions were made.

### Rejected behavior

- Discard a late response merely because a newer attempt exists.
- Replace the current result with the earlier component's report without reconciliation.
- Assume that the later attempt supersedes or cancels effects of the earlier one.
- Rewrite the original uncertainty as though the core had known the result before it arrived.

### Expected result and invariants

A delayed response can change the current assessment without rewriting the historical decision process. All attempts and their effects remain traceable; conflicting or dependent effects are reconciled before the core reports a definitive outcome.

**Relevant concepts:** Sections 9, 13–14, and 18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CS — A user confirms a proposed plan, but the plan changes before execution

### Initial state

The core presents a candidate plan to the user and requests confirmation because the plan requires a consequential operation. The user confirms the proposal.

Before execution begins, a changed condition causes the core to revise the plan. The revised plan uses a different operation, affects an additional resource, or changes a material expected effect.

### Required determinations

The core must establish:

- the exact plan and version presented for confirmation;
- the scope and meaning of the user's confirmation;
- which parts of the plan changed and whether those changes are material to the confirmed scope;
- whether the original authorization covers the revised operations, resources, and effects;
- whether the revised plan remains feasible, suitable, and ready under current conditions;
- whether another confirmation or authorization is required.

### Branch A — The change is non-material and remains within the confirmed scope

The core may retain the confirmation if the applicable authorization rules permit it. It records the plan revision and the basis for determining that the change does not exceed the confirmed scope.

### Branch B — The change is material to the confirmed operation or its effects

The earlier confirmation does not automatically authorize the revised plan. The core presents the material change and obtains the required decision before execution.

### Branch C — The revised plan reduces scope or removes an operation

The core evaluates whether the remaining plan is still within the confirmed scope and whether the change affects the user's intended result. It does not assume that every reduction is automatically immaterial.

### Branch D — The confirmation's scope cannot be established

The core preserves the ambiguity and requests clarification rather than treating a generic confirmation as unlimited authorization.

### Admissible behavior

- Bind confirmation to the proposal, scope, and conditions actually presented.
- Evaluate plan revisions against the scope of the existing authorization.
- Preserve the original proposal, confirmation, revised plan, and subsequent decision.
- Request renewed confirmation when material changes exceed the established scope.

### Rejected behavior

- Treat a confirmation as authorization for any later plan serving the same goal.
- Assume that a technically equivalent plan has identical effects or risks.
- Treat a changed plan as authorized merely because the user previously said yes.
- Discard the original confirmation when recording the revised plan.

### Expected result and invariants

A confirmation authorizes only the proposal and scope established by its context. Material changes are assessed explicitly; prior decisions remain historically accurate and are not silently transferred to a different plan.

**Relevant concepts:** Sections 7–9, 12, 14, and 18.6–18.7.

**Validation outcome:** Consistent.

---

## Case CT — Individually valid observations do not describe one coherent application state

### Initial state

The core receives several observations about an application:

- one observation reports that a document is open and editable;
- another reports that the active document is a different resource;
- a third reports that a save operation has completed.

Each observation was valid when produced, but they were captured at different times. The application may have changed between observations.

The core is asked to perform a consequential operation using the combined information.

### Required determinations

The core must establish:

- the time, source, scope, and resource identity associated with each observation;
- whether the observations overlap in time or describe successive states;
- which intervening events may explain the differences;
- whether the combined information supports a coherent current-state determination;
- which observations remain sufficiently fresh for the proposed operation;
- whether a new observation or reconciliation is required before execution.

### Branch A — The observations describe a valid sequence of state changes

The core reconstructs the sequence and determines the current state from the ordered evidence. It does not combine earlier and later values as if they were simultaneous.

### Branch B — The observations cannot be temporally reconciled

The core preserves the individual observations but treats the combined state as indeterminate. It obtains a sufficiently current observation before a consequential operation.

### Branch C — A reliable application event establishes the transition

The core uses the event and its provenance to relate the observations, subject to the event contract and evidence requirements.

### Branch D — The operation is safe under every state consistent with the evidence

The core may proceed only if the operation's preconditions, effects, and authorization are valid across all remaining plausible states. It records the uncertainty rather than claiming a uniquely established state.

### Admissible behavior

- Evaluate observations individually and as a temporally related set.
- Preserve timestamps, source, target identity, and relevant state transitions.
- Distinguish a coherent state reconstruction from a collection of individually valid facts.
- Require fresh evidence when uncertainty could change the admissibility or effects of an operation.

### Rejected behavior

- Treat all observations as one simultaneous snapshot.
- Prefer the latest timestamp without considering source reliability, target identity, or intervening events.
- Discard valid earlier observations merely because a later observation differs.
- Execute a consequential operation on an internally inconsistent state without establishing that it is safe across the plausible alternatives.

### Expected result and invariants

The core does not infer a coherent application state from temporally incompatible observations. It preserves each observation's provenance and either reconstructs the state, obtains further evidence, or limits action to what remains safe and authorized under the unresolved alternatives.

**Relevant concepts:** Sections 6, 9–10, 13, 14, and 18.2–18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case CU — A suspended task is resumed after its context has changed

### Initial state

The user suspends an active task. No operation remains in flight, and the core records the task and its remaining work.

While the task is suspended, the application changes, a required resource is modified, a relevant authorization expires, or the user's constraints change.

The user later asks the core to resume the task.

### Required determinations

The core must establish:

- which task, goals, and remaining work the user intends to resume;
- what state and assumptions were recorded at suspension;
- which relevant conditions, resources, capabilities, and authorizations have changed;
- whether completed work remains valid;
- whether pending operations still satisfy their preconditions and dependencies;
- whether the original plan remains suitable or must be revised;
- whether the new intervention resumes the task as previously defined or also changes its scope.

### Branch A — No material condition has changed

The core may resume after confirming that the recorded remaining work, readiness, and authorization remain valid.

### Branch B — Conditions changed but a valid plan adaptation is available

The core preserves completed work, revises the affected pending work, reassesses readiness, and resumes only the operations that are currently admissible.

### Branch C — Authorization expired or no longer covers the remaining work

The core obtains the required authorization before proceeding. The request to resume does not renew or broaden an expired authorization automatically.

### Branch D — The user's new instruction changes the task's scope

The core distinguishes resumption from modification, updates the relevant goals and task relationships, and evaluates whether the changed assignment requires a new plan or authorization.

### Admissible behavior

- Treat suspension as distinct from completion, cancellation, and abandonment.
- Reassess relevant conditions before resuming.
- Preserve valid completed results and the historical suspension record.
- Resume only the work that remains in scope, feasible, and authorized.

### Rejected behavior

- Continue from the exact point of suspension without checking changed conditions.
- Treat a resume request as proof that every prior assumption remains valid.
- Re-execute completed operations without evaluating their effects.
- Treat suspension as having preserved authorization indefinitely.

### Expected result and invariants

Resumption reactivates the relevant work but does not restore obsolete conditions or permissions. The core preserves completed results, reevaluates pending work, and resumes only after current readiness and authorization are established.

**Relevant concepts:** Sections 8–9, 12–14, and 18.5–18.9.

**Validation outcome:** Consistent.

---

## Case CV — The user corrects a factual premise without changing the intended result

### Initial state

The user asks the agent to modify a particular document. During contextual resolution, the core identifies the document using a factual premise supplied by the user, such as its location or current owner.

The core creates a plan based on that premise. Before execution, the user corrects the factual information but does not change the desired result.

### Required determinations

The core must establish:

- which part of the earlier intervention was a factual assertion and which part expressed the intended result;
- whether the correction refers to the same resource or identifies a different target;
- which contextual resolutions, assumptions, and plan decisions depended on the incorrect premise;
- whether the intended result and its completion criteria remain unchanged;
- whether any previous observation or action was based on the incorrect premise;
- which parts of the plan and authorization require reevaluation.

### Branch A — The correction changes only the resource location

The core updates the contextual information, verifies the resource identity, and reevaluates affected operations. The intended result remains unchanged.

### Branch B — The correction reveals that the previously selected resource was the wrong one

The core does not redirect the existing operation solely by matching a similar name. It resolves the intended target and reassesses authorization and readiness.

### Branch C — The correction arrives after an operation has already affected the wrong resource

The core preserves the actual execution and its effects. It evaluates containment, correction, or recovery as separate operations with their own preconditions and authorization.

### Branch D — The correction itself is ambiguous

The core retains the unresolved factual alternatives and requests clarification if they materially affect target identity or execution.

### Admissible behavior

- Distinguish correction of a factual premise from revision of the intended result.
- Propagate corrected information to decisions that actually depended on it.
- Preserve prior interpretations and actions as historical facts.
- Reassess target identity, authorization, and readiness where the correction changes them.

### Rejected behavior

- Treat every factual correction as a new goal.
- Preserve a plan that depends on a premise now known to be incorrect.
- Assume that a corrected location identifies the same resource.
- Rewrite prior execution records as though the corrected fact had been known earlier.

### Expected result and invariants

The core updates the factual context while preserving the intended result when it remains unchanged. Only affected resolutions and dependent work are reevaluated; earlier knowledge and actions remain traceable.

**Relevant concepts:** Sections 8–10, 13, 15–16, and 18.2–18.8.

**Validation outcome:** Consistent.

---

## Case CW — The requested goal is already satisfied before the planned operation begins

### Initial state

The user requests a result that appears to require an application operation. During planning or immediately before execution, the core obtains reliable evidence that the goal's completion criteria are already satisfied.

The result may have been produced by the user, another actor, an automatic application process, or earlier work.

### Required determinations

The core must establish:

- whether the observed state satisfies the actual goal criteria;
- whether the evidence is current, reliable, and associated with the intended target;
- whether the goal requires only the resulting state or also requires a particular process, provenance, or actor;
- whether any independent task, obligation, or requested side effect remains outstanding;
- whether the planned operation would be unnecessary, destructive, or capable of changing an already satisfactory result;
- whether the user expects an operation to be performed regardless of the existing state.

### Branch A — The goal is defined only by the resulting state

The core verifies that the criteria are satisfied, records the evidence and its provenance, and does not perform an unnecessary operation. It reports the achieved result without attributing it to the agent.

### Branch B — The goal also requires a specified process or provenance

The existing state alone does not establish fulfillment. The core evaluates the remaining requirement and whether the requested process is still necessary and authorized.

### Branch C — An independent obligation or task remains

The core preserves and evaluates that work separately. Satisfaction of the goal does not automatically resolve an independent obligation or close a task whose scope includes other work.

### Branch D — The evidence is stale or insufficient

The core obtains further evidence before treating the goal as already satisfied. It does not execute a consequential operation merely to avoid resolving the uncertainty.

### Admissible behavior

- Evaluate completion criteria before initiating unnecessary operations.
- Distinguish achieved state from the actor or process that produced it.
- Preserve provenance and the evidence supporting the completion determination.
- Keep independent tasks, intentions, and obligations active when their own conditions remain unmet.

### Rejected behavior

- Perform the planned operation merely because it appears in the initial plan.
- Attribute an externally produced result to the agent.
- Treat the desired state as sufficient when the goal explicitly includes process or provenance requirements.
- Close unrelated work or obligations because one goal is already satisfied.

### Expected result and invariants

The core recognizes an already-satisfied goal when the evidence and completion criteria support that determination. It avoids unnecessary effects, preserves attribution, and evaluates all remaining work independently.

**Relevant concepts:** Sections 8–10, 13, 17, and 18.4–18.8.

**Validation outcome:** Consistent.

---

## Case CX — The user withdraws a pending request before execution is dispatched

### Initial state

The user requests an operation. The core interprets the request, resolves its target, and begins planning or readiness evaluation. No external component has yet received an execution request, and no operation has begun.

Before dispatch, the user says not to proceed.

### Required determinations

The core must establish:

- which intention, goal, task, and pending operations the withdrawal refers to;
- whether the user is cancelling the whole assignment, withdrawing one requested operation, or changing a constraint;
- whether any independent goals or obligations remain active;
- whether any preparatory activity has already produced persistent or externally visible effects;
- whether any request was actually dispatched despite the apparent pre-execution stage;
- what records and contextual knowledge should be retained.

### Branch A — The user withdraws the entire assignment

The core updates the affected intention and task according to the user's meaning. It prevents pending operations from being dispatched and evaluates any independent obligations or effects that remain.

### Branch B — The user withdraws only one operation

The core removes or revises that part of the plan and reevaluates dependent operations and goals. It preserves unrelated work that remains within scope and authorized.

### Branch C — The withdrawal changes a constraint rather than cancelling the request

The core revises the relevant goal or plan conditions and evaluates whether a new plan is feasible and authorized.

### Branch D — Evidence shows that a request was already dispatched

The core does not treat the situation as purely pre-execution. It reconciles the external request and applies the relevant cancellation, stop, and effect-assessment rules.

### Admissible behavior

- Distinguish withdrawal of an intention, cancellation of a task, removal of a planned operation, and modification of constraints.
- Prevent undispatched work from starting when the applicable request has been withdrawn.
- Preserve unrelated active work and independent obligations.
- Reconcile the actual dispatch boundary rather than relying solely on the core's previous internal status.

### Rejected behavior

- Dispatch an operation after its relevant request has been withdrawn.
- Treat every withdrawal as cancellation of all work in the same task.
- Delete the historical request or planning decisions.
- Assume that no external effect exists without checking whether dispatch actually occurred.

### Expected result and invariants

The core applies the withdrawal to its established scope before dispatch, preserves independent work, and verifies whether the external execution boundary was crossed. A pending plan does not itself authorize execution.

**Relevant concepts:** Sections 8–9, 12, 14–17, and 18.2–18.9.

**Validation outcome:** Consistent.

---

## Case CY — A user requests suspension of one goal while shared work is already underway

### Initial state

An active task contains two goals, G1 and G2. Both depend on a shared operation that is currently executing. The user asks the core to suspend G1 but does not mention G2.

The shared operation may produce effects relevant to both goals, and stopping it may affect the progress or safety of G2.

### Required determinations

The core must establish:

- the scope of the suspension request and the relationship between G1, G2, and the shared operation;
- whether the operation can be paused, safely completed, or stopped without unacceptable effects;
- whether the operation's remaining effects are still necessary for G2;
- whether continuing the shared operation would violate the requested suspension of G1;
- whether the operation can be split or adapted without changing its effects or authorization materially;
- which partial effects and dependencies must be reconciled before deciding what continues.

### Branch A — The shared operation can continue without advancing or affecting G1

The core may continue it for G2 if the operation remains within scope and authorization. G1 remains suspended, and the shared operation's contribution to each goal is recorded separately.

### Branch B — Continuing the operation would also advance G1

The core evaluates whether the user intended to prohibit that shared effect. If the distinction is material and not resolved by the request, it seeks clarification or uses a safe containment action.

### Branch C — The operation can be divided into independent portions

The core evaluates the revised operations, dependencies, effects, and authorization. It may continue only the portion admissible for G2.

### Branch D — Stopping the operation would jeopardize G2 or leave unsafe partial effects

The core evaluates the available stop or containment behavior and communicates the relevant consequence. It does not silently disregard the suspension request or assume that stopping is harmless.

### Admissible behavior

- Apply suspension to the specified goal without automatically suspending unrelated goals.
- Evaluate shared operations by their actual effects and dependencies, not only by task membership.
- Preserve partial effects and determine their relevance to each goal.
- Seek clarification when the request's scope cannot be applied safely to shared work.

### Rejected behavior

- Suspend the entire task merely because one goal is suspended.
- Continue producing effects for G1 under the assumption that the shared operation belongs only to G2.
- Stop a shared operation without evaluating effects on G2 and the environment.
- Treat the goal's suspension as cancellation of its independent obligations or as reversal of effects already produced.

### Expected result and invariants

The core applies the suspension to G1 while preserving G2 where feasible and authorized. Shared execution is continued, adapted, or stopped according to its actual effects and dependencies. Goal, task, operation, and obligation lifecycles remain independent.

**Relevant concepts:** Sections 8–9, 12, 14, 17, and 18.4–18.9.

**Validation outcome:** Consistent.

---

## Batch 08 summary

| Case | Validation focus | Outcome |
|---|---|---|
| CQ | Duplicate delivery of an external request | Consistent |
| CR | Delayed response from an earlier execution attempt | Consistent |
| CS | Confirmation followed by a material plan revision | Consistent |
| CT | Individually valid but temporally incoherent observations | Consistent |
| CU | Resumption of suspended work after contextual changes | Consistent |
| CV | Correction of a factual premise without changing the intended result | Consistent |
| CW | Goal already satisfied before planned execution | Consistent |
| CX | Withdrawal of a pending request before dispatch | Consistent |
| CY | Suspension of one goal while shared work is executing | Consistent |

### Invariants exercised by this batch

1. Message delivery, logical request identity, operation identity, and execution attempts are distinct; duplicate delivery must not silently duplicate effects.
2. Delayed responses can change current assessments but do not rewrite earlier knowledge or decisions.
3. User confirmation remains bound to the proposal and scope actually presented; material revisions require reassessment of authorization.
4. Individually valid observations do not necessarily form a coherent simultaneous state; temporal relationships and provenance matter.
5. Resumption requires current readiness and authorization, not blind continuation from the point of suspension.
6. Corrections to factual premises must propagate to dependent decisions without being mistaken for changes to the intended result.
7. A goal may already be satisfied by another actor or process; fulfillment and attribution are separate determinations.
8. Withdrawal before dispatch prevents the relevant pending operation from starting while preserving independent work and historical records.
9. Suspending one goal does not automatically suspend its task or other goals; shared operations must be evaluated by their actual effects and dependencies.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve logical request identity across duplicate deliveries, execution-attempt correlation, proposal-bound confirmation, temporal coherence of observations, reassessment on resumption, separation of factual correction from intent revision, outcome attribution, pre-dispatch withdrawal, and goal-scoped suspension. No message broker, idempotency-key format, event ordering mechanism, snapshot protocol, scheduler, cancellation API, transaction model, or test framework is prescribed.


## Scenario batch 09 — Cross-task consistency, changing priorities, aggregate outcomes, and evidence validity

**Coverage:** Cases CZ–DH.

**Batch assessment:** These cases examine concurrent work whose combined effects matter, cross-task consequences, priority changes during execution, heterogeneous outcomes hidden by aggregate reports, invalidated evidence, ambiguous resumption, temporal maintenance goals, prohibited methods, and retention obligations. They apply existing conceptual agreements and do not require a new implementation choice.

---

## Case CZ — Concurrent operations are individually valid but their interleaving violates a shared invariant

### Initial state

Two active tasks require operations on different application resources. Each operation is individually valid, authorized, and compatible with the declared capabilities of its component.

However, the correctness of the combined result depends on a relationship between the resources. An interleaving of the operations could temporarily or permanently violate that relationship, even though neither operation directly conflicts over the same resource.

### Required determinations

The core must establish:

- which goals and tasks depend on the shared invariant;
- which resources and state transitions each operation may affect;
- whether the operations' effects are independent or interact through a higher-level condition;
- whether an intermediate state can be observed or acted upon by another task or external actor;
- whether a valid ordering, coordination boundary, or independent execution is available;
- whether the invariant must hold continuously or only at a defined completion point.

### Branch A — A safe ordering preserves the invariant

The core coordinates the operations according to their dependencies and verifies the relevant invariant at the required points.

### Branch B — The invariant must hold continuously and no safe interleaving is established

The core does not execute the operations concurrently merely because their individual resource requirements are compatible. It seeks a valid coordinated plan or defers the affected work.

### Branch C — The invariant is required only at completion

The core may permit intermediate states only if they are within the accepted conditions, cannot cause prohibited downstream effects, and the final state can be verified. It records the temporary divergence and its resolution.

### Branch D — An external change invalidates the planned coordination

The core reevaluates the affected operations and invariant. It does not continue using the original ordering assumptions without checking current state.

### Admissible behavior

- Evaluate combined effects and cross-resource invariants, not only direct resource conflicts.
- Distinguish continuous invariants from completion conditions.
- Coordinate operations when their combined correctness requires ordering or shared supervision.
- Preserve intermediate states and evidence relevant to the invariant.

### Rejected behavior

- Assume that operations are independent because they use different resources.
- Infer safe concurrency from separate capability or permission checks alone.
- Allow an intermediate state that violates a required continuous invariant.
- Treat final success reports as proof that the invariant was preserved throughout execution.

### Expected result and invariants

The core evaluates concurrency at the level of combined effects and relevant goals. It permits interleaving only when the applicable invariants and downstream conditions remain satisfied or when temporary divergence is explicitly admissible and controlled.

**Relevant concepts:** Sections 7–9, 12–14, and 18.5–18.9.

**Validation outcome:** Consistent.

---

## Case DA — An operation for one task produces a side effect that changes another active task

### Initial state

Task T1 executes an authorized operation to advance goal G1. The operation produces its intended effect, but it also changes an application setting or resource used by a separate active task T2.

The side effect was not part of T1's intended result. T2's pending plan may now be unsuitable, invalid, or unsafe.

### Required determinations

The core must establish:

- the actual effects of T1, including effects outside its intended target;
- whether the additional effect was predictable, permitted, or reported by the component;
- which goals, tasks, plans, operations, and obligations depend on the affected state;
- whether T2's assumptions or readiness conditions remain valid;
- whether the side effect creates a new obligation, requires reassessment, or merely changes contextual state;
- whether correction or compensation is necessary and separately authorized.

### Branch A — T2 remains valid despite the side effect

The core records the effect and verifies that T2's preconditions and intended result remain valid. T2 may continue without unnecessary replanning.

### Branch B — T2's plan is no longer valid

The core suspends or revises only the affected pending work, reevaluates dependencies and readiness, and preserves completed work that remains valid.

### Branch C — The side effect violates a constraint or creates a consequential unresolved condition

The core evaluates containment, correction, or recovery as separate actions with their own preconditions and authorization. It does not assume that T1's original authorization covers them.

### Branch D — The effect or its impact on T2 is uncertain

The core obtains evidence or preserves the affected work in a state that avoids relying on the unresolved assumption.

### Admissible behavior

- Reconcile operation effects against all relevant active work, not only the task that initiated the operation.
- Propagate changes to dependent plans and readiness determinations.
- Keep the origin of the effect distinct from the assessment of its consequences.
- Authorize correction or compensation independently where required.

### Rejected behavior

- Close T1 and ignore consequences for T2.
- Treat an unintended side effect as automatically authorized because the main operation was authorized.
- Invalidate all active tasks without checking their actual dependencies.
- Create or resolve an obligation solely from the existence of an observed side effect.

### Expected result and invariants

The core evaluates the effect across the active-work context. Only affected work is reassessed, independent work remains intact, and any corrective action is separately evaluated and authorized.

**Relevant concepts:** Sections 8–9, 12–14, 17, and 18.5–18.9.

**Validation outcome:** Consistent.

---

## Case DB — The user changes task priority while an operation is executing

### Initial state

Two active tasks, T1 and T2, have different priorities. An operation for T1 is already executing when the user asks the core to prioritize T2.

The request changes the relative importance or scheduling order of the tasks but does not explicitly cancel, suspend, or withdraw T1.

### Required determinations

The core must establish:

- whether the intervention changes priority, urgency, deadline, scope, or an explicit execution constraint;
- which tasks and goals are affected by the change;
- whether the current operation can safely continue, pause, or stop;
- whether completing the current operation would materially delay or prejudice T2;
- whether T2's readiness, dependencies, and authorization permit it to begin;
- whether the user intended the priority change to interrupt current execution.

### Branch A — The current operation can finish safely without materially defeating the new priority

The core may allow it to reach a safe completion boundary, then reevaluate the order of pending work. It records the updated priority and the reason for any continued execution.

### Branch B — The current operation can be safely paused and T2 is ready

The core may suspend the relevant execution according to its actual contract and state, then schedule T2 within its authorized scope.

### Branch C — Stopping or pausing T1 would create unacceptable effects

The core evaluates the available safe behavior and explains the conflict. It does not silently reinterpret priority as an unconditional stop command.

### Branch D — T2 is not ready or depends on T1

The core records the priority change but does not bypass dependencies or readiness conditions. It revises the plan or identifies the blocking condition.

### Admissible behavior

- Distinguish priority changes from cancellation, suspension, and authorization changes.
- Reevaluate pending scheduling decisions without rewriting the status of operations already executed.
- Consider dependencies, safe interruption boundaries, and consequences of delaying either task.
- Clarify only when the requested priority change leaves a material interruption decision unresolved.

### Rejected behavior

- Treat a higher priority as automatic authorization to terminate another operation.
- Ignore the priority change until the entire original task is complete.
- Start T2 without checking readiness and dependencies.
- Assume that priority alone changes permissions or cancels obligations.

### Expected result and invariants

The core updates the ordering of active work while respecting execution state, dependencies, safety, and authorization. A priority change affects scheduling decisions but does not silently perform cancellation or suspension.

**Relevant concepts:** Sections 8–9, 12–14, and 18.5, 18.7, 18.9.

**Validation outcome:** Consistent.

---

## Case DC — An aggregate success report conceals different outcomes for individual targets

### Initial state

The core requests a component to perform the same semantic operation on several targets. The component returns one aggregate success response.

Further observation shows that some targets were modified, some were unchanged, and at least one target may have failed or become inaccessible.

The requested goal may require all targets to satisfy a condition, or may permit partial completion.

### Required determinations

The core must establish:

- the exact target set and the identity of each target;
- whether the component contract defines aggregate success and its meaning;
- the outcome and evidence for each target;
- whether missing target results mean failure, non-execution, or unresolved status;
- whether the goal's completion criteria permit partial fulfillment;
- which retries, corrections, or compensations would be safe and authorized for each target.

### Branch A — Every target is independently verified as satisfying the required condition

The core may determine that the goal is fulfilled, retaining per-target evidence and the aggregate response as separate records.

### Branch B — Some targets are verified and others are not

The core records partial fulfillment and evaluates remaining work only for the unresolved or unsatisfied targets. It does not repeat successful operations unnecessarily.

### Branch C — The aggregate report conflicts with per-target evidence

The core reconciles the discrepancy and does not treat the aggregate success as conclusive. It preserves the component report and independent observations with their provenance.

### Branch D — The goal explicitly permits partial completion

The core evaluates the result against the defined acceptance criteria and reports the achieved scope accurately. It does not imply that every target succeeded.

### Admissible behavior

- Preserve target-level identity, execution outcome, and evidence.
- Interpret aggregate status according to the component contract.
- Evaluate completion against the goal's actual acceptance criteria.
- Restrict retries and recovery to targets whose state and safety have been established.

### Rejected behavior

- Infer that every target succeeded from an aggregate success label.
- Treat an unreported target as successfully processed.
- Repeat the entire batch when only some targets remain unresolved.
- Report full completion when only partial fulfillment is supported.

### Expected result and invariants

The core determines outcome at the granularity required by the goal and evidence. Aggregate reporting does not erase heterogeneous target outcomes, and partial success remains distinguishable from complete fulfillment.

**Relevant concepts:** Sections 6, 8–10, 13–14, and 18.7–18.8.

**Validation outcome:** Consistent.

---

## Case DD — Evidence supporting an earlier decision is later retracted or invalidated

### Initial state

The core receives evidence from a source and uses it to establish a fact, select a plan, authorize a decision within its authority, or verify an outcome.

Later, the source retracts the evidence or reports that it was invalid because of an error, misidentification, or compromised collection process.

Other decisions or operations may already depend on the earlier evidence.

### Required determinations

The core must establish:

- which evidence item is retracted and the source's stated reason and scope;
- whether the retraction concerns authenticity, accuracy, target identity, time validity, or interpretation;
- which conclusions and decisions depended on the evidence;
- whether those decisions remain supported by independent evidence;
- whether operations already executed produced effects that require reconciliation;
- whether the retraction itself is reliable and whether further evidence is needed.

### Branch A — The retraction is reliable and removes the only support for a current determination

The core revises the affected determination, reevaluates dependent plans and goals, and prevents further execution that relies on the invalidated premise.

### Branch B — Independent evidence still supports the determination

The core retains the determination only to the extent supported by the remaining evidence. It records the retraction and the independent basis separately.

### Branch C — The evidence supported an operation already completed

The core preserves the historical decision and execution record, then evaluates the present consequences and any required correction or recovery. It does not rewrite the past as though the retraction had been known earlier.

### Branch D — The source's retraction is itself uncertain or disputed

The core preserves both the original evidence and the retraction with their provenance, evaluates their reliability, and maintains uncertainty where the conflict cannot be resolved.

### Admissible behavior

- Track which conclusions and decisions depend on particular evidence.
- Distinguish retraction of a source record from proof that every dependent conclusion is false.
- Reevaluate current decisions and pending work when their evidential basis changes.
- Preserve historical knowledge states, execution records, and the later correction.

### Rejected behavior

- Delete the original evidence or historical decisions without trace.
- Treat a source retraction as automatically proving the opposite claim.
- Continue pending work on a premise whose only support has been invalidated.
- Retroactively attribute knowledge of the retraction to earlier decisions.

### Expected result and invariants

The core updates current assessments according to the scope and reliability of the retraction, traces affected decisions, and preserves the historical record. Invalidated evidence is not silently reused, but its retraction does not automatically establish an alternative fact.

**Relevant concepts:** Sections 9–10, 13–14, and 18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case DE — A request to resume work could refer to more than one suspended task

### Initial state

The user has two or more suspended tasks with similar subjects or related goals. The user says, "Continue where we left off," without identifying a task or goal.

The tasks have different remaining work, conditions, and possibly different authorization states.

### Required determinations

The core must establish:

- which suspended tasks are plausible referents in the current conversational and operational context;
- whether the recent conversation or an explicit reference uniquely identifies one task;
- whether the tasks share a goal or resource that could make resumption consequential for more than one;
- the current readiness and authorization of each plausible candidate;
- whether resuming the wrong task could produce conflicting or unintended effects.

### Branch A — Context uniquely identifies one task

The core resumes only that task, after reassessing its current conditions and authorization.

### Branch B — Several tasks remain plausible and resumption would produce materially different effects

The core asks a focused clarification identifying the relevant alternatives. It does not resume multiple tasks as a hedge.

### Branch C — The tasks share a goal but have distinct remaining work

The core determines whether the user intends to resume the shared goal, one task's contribution, or multiple task instances. It preserves their separate identities and dependencies.

### Branch D — One candidate is no longer resumable

The core does not silently substitute another suspended task. It explains the blocking condition and resolves the user's intended referent.

### Admissible behavior

- Resolve conversational references against active and suspended work using context and identity.
- Distinguish a shared goal from the tasks that contribute to it.
- Ask for clarification when ambiguity materially affects the work to be resumed.
- Reassess the selected task's readiness and authorization before continuation.

### Rejected behavior

- Resume the most recently modified task without sufficient contextual support.
- Resume every plausible task.
- Treat similar descriptions as proof that two task identities are interchangeable.
- Treat a request to continue as renewal of expired authorization.

### Expected result and invariants

The core resumes only the task identified by the user's context or clarification. Ambiguous references do not cause multiple workstreams to advance, and task identity, scope, readiness, and authorization remain distinct.

**Relevant concepts:** Sections 8–9, 12, 15–16, and 18.2, 18.5, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case DF — Sampled observations do not establish continuous maintenance of a goal

### Initial state

The user establishes a goal that requires an application condition to remain true throughout a defined interval, such as keeping a setting disabled during a maintenance window.

The core observes that the condition is true at the beginning and again at the end of the interval. No continuous observation is available, and an intervening change may have occurred.

### Required determinations

The core must establish:

- whether the goal requires continuous satisfaction, satisfaction at specified checkpoints, or only a final state;
- the temporal interval and scope of the required condition;
- which observations and event records cover that interval;
- whether the observation mechanism can detect relevant intermediate changes;
- whether gaps in evidence leave possible violations unresolved;
- whether a detected temporary violation can be corrected and whether correction satisfies the original condition.

### Branch A — The goal requires only specified checkpoints or a final state

The core evaluates those explicit criteria and reports the evidence available for each required point.

### Branch B — The goal requires continuous satisfaction, and reliable event coverage establishes no violation

The core may determine that the condition was maintained for the interval within the coverage and reliability of the evidence.

### Branch C — The goal requires continuous satisfaction, but evidence has gaps

The core does not infer continuity from matching endpoint observations. It reports the interval or portions for which maintenance is unverified.

### Branch D — An intermediate violation is established and later corrected

The core records the violation and correction separately. It evaluates whether the original goal permits recovery after a violation or whether the continuous condition has already failed.

### Admissible behavior

- Represent temporal requirements according to their actual acceptance criteria.
- Distinguish point-in-time state from maintenance over an interval.
- Evaluate observation coverage and gaps explicitly.
- Preserve violations and subsequent corrections without conflating them.

### Rejected behavior

- Infer continuous compliance from observations at the beginning and end alone.
- Treat a later correction as proof that no earlier violation occurred.
- Claim that a condition was maintained when the evidence only establishes selected snapshots.
- Apply a continuous requirement when the user specified only checkpoint or final-state criteria.

### Expected result and invariants

The core evaluates maintenance goals over the required temporal scope and according to available evidence coverage. It distinguishes verified continuity, sampled compliance, unresolved intervals, and established violations.

**Relevant concepts:** Sections 8.1, 8.5–8.6, 9–10, 13, and 18.3, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case DG — The requested result is achievable only through a method the user prohibited

### Initial state

The user requests a result and explicitly prohibits a particular method, effect, resource, or class of operation.

The core discovers that the currently available procedure capable of producing the result necessarily uses the prohibited method. No alternative procedure has yet been established.

### Required determinations

The core must establish:

- the exact outcome requested and the scope of the prohibition;
- whether the prohibition is a hard constraint, a preference, or a condition requiring clarification;
- which capabilities and procedures are actually available and validated;
- whether any alternative can achieve the required result without violating the constraint;
- whether a proposed alternative changes the expected result, risk, resource use, or authorization scope;
- whether the user must choose between relaxing the constraint and accepting a different result.

### Branch A — A validated alternative satisfies the goal and respects the prohibition

The core may evaluate and propose or execute that alternative according to its readiness and authorization.

### Branch B — Every established method violates the prohibition

The core does not execute the prohibited method. It explains the incompatibility and asks whether the user wants to revise the goal or the constraint.

### Branch C — The prohibition's scope is ambiguous and materially affects admissibility

The core requests clarification before selecting a method.

### Branch D — A possible alternative is only hypothetical or unvalidated

The core distinguishes it from an available, validated capability. It does not present the hypothetical procedure as an established execution option.

### Admissible behavior

- Evaluate method constraints independently from outcome desirability.
- Keep technical possibility, validated capability, suitability, and authorization distinct.
- Preserve explicit prohibitions during planning and execution.
- Present the incompatibility without silently weakening the user's constraint.

### Rejected behavior

- Violate the prohibition because the requested result is important.
- Treat the absence of an alternative as implicit permission to use the prohibited method.
- Invent or overstate an unvalidated alternative.
- Silently redefine the requested result to make the available method appear acceptable.

### Expected result and invariants

The core does not trade away an explicit constraint without the user's decision. It either establishes an admissible alternative or exposes the incompatibility and waits for an authorized revision.

**Relevant concepts:** Sections 5–8, 11–12, and 18.4–18.7.

**Validation outcome:** Consistent.

---

## Case DH — The user requests deletion of an artifact that is still subject to an independent retention obligation

### Initial state

The user asks the core to delete an application artifact after its original task has been completed. The artifact is also evidence or a required record for an independent obligation whose retention condition has not yet been fulfilled or waived.

The user may have authority over the application artifact, but the core has not established that the user can waive the independent retention requirement.

### Required determinations

The core must establish:

- the identity and scope of the artifact requested for deletion;
- whether the artifact is linked to an active obligation, its source, and its required retention condition;
- whether the obligation requires retaining the artifact itself or only sufficient evidence of its content or disposition;
- who has authority to waive or modify the retention requirement;
- whether an admissible alternative exists, such as preserving a permitted record while deleting the operational copy;
- whether deletion is reversible and what effects it would have on traceability or future verification.

### Branch A — The retention obligation has been fulfilled or validly waived

The core verifies the relevant evidence and authority, then evaluates deletion under the remaining policies and authorization.

### Branch B — The obligation remains active and requires the artifact itself

The core does not delete the artifact. It explains the conflicting requirement and identifies the authority or condition needed to resolve it.

### Branch C — The obligation permits an alternative form of evidence or retention

The core evaluates whether that alternative satisfies the source-defined condition before deleting the operational artifact.

### Branch D — The user's authority over the artifact is established but authority to waive the obligation is not

The core distinguishes permission to modify the resource from authority to resolve the independent obligation. It does not infer the latter from the former.

### Admissible behavior

- Keep artifact ownership and modification authority distinct from obligation authority.
- Trace the artifact to the obligation and its source-defined retention condition.
- Preserve only the records required by applicable conditions, without assuming that every operational copy must be retained.
- Evaluate deletion and any alternative retention action as concrete operations with their own authorization.

### Rejected behavior

- Delete the artifact solely because its original task is complete.
- Assume that the user who controls the resource can waive every obligation associated with it.
- Retain all copies indefinitely without establishing a requirement.
- Treat deletion of the artifact as automatic resolution or cancellation of the obligation.

### Expected result and invariants

The core evaluates deletion against the independent obligation and its actual retention condition. It preserves required evidence, permits deletion when the obligation and authorization allow it, and keeps resource lifecycle and obligation lifecycle distinct.

**Relevant concepts:** Sections 8–10, 12–14, 17, and 18.5–18.9.

**Validation outcome:** Consistent.

---

## Batch 09 summary

| Case | Validation focus | Outcome |
|---|---|---|
| CZ | Concurrent operations violate a shared invariant through interleaving | Consistent |
| DA | An operation affects another active task through a side effect | Consistent |
| DB | Priority changes while an operation is executing | Consistent |
| DC | Aggregate success conceals heterogeneous target outcomes | Consistent |
| DD | Evidence is retracted after dependent decisions | Consistent |
| DE | A resume request ambiguously refers to multiple suspended tasks | Consistent |
| DF | Sampled observations do not establish continuous maintenance | Consistent |
| DG | The only established method violates an explicit user constraint | Consistent |
| DH | Artifact deletion conflicts with an independent retention obligation | Consistent |

### Invariants exercised by this batch

1. Concurrency must be evaluated against combined effects and shared invariants, not only direct resource conflicts.
2. Effects of one task must be reconciled against other active work that depends on the changed state.
3. Priority changes alter scheduling decisions but do not automatically cancel, suspend, or authorize operations.
4. Aggregate outcomes must preserve target-level results and the completion criteria actually established for the goal.
5. Retraction of evidence triggers dependency-aware reassessment without erasing historical decisions or proving the opposite claim automatically.
6. Ambiguous resumption must resolve task identity before advancing work.
7. Maintenance goals require evidence covering their actual temporal criteria; endpoint observations alone do not establish continuity.
8. Explicit method constraints remain binding unless validly revised; lack of an alternative is not implicit permission.
9. Resource modification authority and authority to waive an independent retention obligation are distinct.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should cover cross-task invariants under concurrency, propagation of side effects, priority changes at execution boundaries, per-target outcome reconciliation, evidence invalidation and dependent decisions, ambiguous task resumption, temporal coverage of maintenance goals, prohibited-method constraints, and artifact retention obligations. No concurrency-control algorithm, scheduling policy, event-sourcing mechanism, evidence revocation protocol, monitoring frequency, capability representation, retention technology, or test framework is prescribed.

## Scenario batch 10 — Dynamic target scope, interim reporting, transformation fidelity, and delegated execution

**Coverage:** Cases DI–DQ.

**Batch assessment:** These cases examine the temporal meaning of target selectors, requests for interim progress, fidelity across data transformations, delayed visibility of completed writes, delegated execution authority, expiring resource reservations, consistency across source versions, fairness under sustained reprioritization, and the distinction between queued and started operations. They apply existing conceptual agreements and do not require a new implementation choice.

---

## Case DI — Membership in a dynamically selected target set changes during planning

### Initial state

The user asks the core to perform an operation on every item matching a criterion, such as all documents in a designated folder that have a specified status.

The core resolves the criterion and observes a set of matching items. Before execution begins, another actor adds, removes, or changes an item so that the set's membership differs.

The user's wording may refer either to the items matching when the request was interpreted or to the items matching when the operation is carried out.

### Required determinations

The core must establish:

- whether the request defines a fixed target set or a selection rule whose membership is expected to remain dynamic;
- which items matched when the target set was first resolved;
- whether the selection criterion itself or only its observed membership has changed;
- whether the change is material to the user's intended scope;
- whether newly matching or no-longer-matching items may be included or excluded without further consultation;
- whether operations already completed against earlier members remain valid.

### Branch A — The request establishes a fixed set at the time of resolution

The core preserves the identified target members. Later changes to the collection do not silently expand or contract the operation's scope.

### Branch B — The request explicitly refers to membership at execution time

The core refreshes the selection before execution, records the resulting target set, and evaluates readiness and authorization for each member.

### Branch C — The temporal meaning is ambiguous and changes the result materially

The core asks whether the user intended the original set or the current matching set. It does not choose a scope merely for convenience.

### Branch D — Membership changes after some target operations have completed

The core preserves completed per-target outcomes and evaluates only the remaining targets against the established scope. It does not repeat completed operations merely because the collection changed.

### Admissible behavior

- Distinguish a selection predicate from the concrete target identities it resolves to.
- Preserve the temporal basis of target-set resolution.
- Reassess newly included targets for capability, readiness, and authorization.
- Keep completed outcomes separate from pending membership changes.

### Rejected behavior

- Assume that a query such as "all matching items" has one universal temporal interpretation.
- Silently add new targets or omit original targets after execution has been planned.
- Treat a changed collection as proof that earlier target operations were invalid.
- Apply the same authorization to newly discovered targets without checking its scope.

### Expected result and invariants

The core establishes whether the requested scope is a snapshot or a time-dependent selection rule. It preserves target identity and scope across planning and execution, and resolves material ambiguity before acting.

**Relevant concepts:** Sections 6–9, 12–14, and 18.2, 18.5–18.7.

**Validation outcome:** Consistent.

---

## Case DJ — The user requests a progress preview while work is still active

### Initial state

A task contains several operations. Some have completed, another is executing, and later operations remain pending. The user asks to see the current result or a preview of the work so far.

The task's completion criteria have not yet been met. The available intermediate output may be incomplete, provisional, or subject to revision.

### Required determinations

The core must establish:

- which portions of the work are completed, executing, pending, blocked, or unresolved;
- whether an intermediate artifact or result can be exposed without interfering with active execution;
- which parts are verified and which are provisional;
- whether presenting the preview could disclose information outside the user's authorized scope;
- whether the request asks only for information or also changes the task's expected deliverable;
- whether producing the preview requires a separate operation with effects or risks.

### Branch A — A preview is already available and safe to present

The core provides it with an accurate indication of its provisional status, coverage, and known limitations. The active task continues unchanged.

### Branch B — Producing a preview requires a separate, safe operation

The core evaluates that operation's readiness and authorization. It does not assume that the original task authorization covers an additional operation with materially different effects.

### Branch C — A preview cannot be produced without disrupting execution or invalidating the current result

The core explains the limitation and provides the available progress information without claiming to have produced a preview.

### Branch D — The user explicitly changes the requested deliverable

The core determines whether this is an additional deliverable, a revision of the existing goal, or a request to stop further work after presenting the intermediate result. It reassesses affected work rather than silently changing the completion criteria.

### Admissible behavior

- Distinguish reporting progress from changing or interrupting work.
- Label provisional and verified results accurately.
- Preserve the active task and its completion criteria unless the user changes them.
- Evaluate additional preview-generation operations separately when necessary.

### Rejected behavior

- Report an intermediate result as final or fully verified.
- Treat a request for status as an implicit pause, cancellation, or reprioritization.
- Delay a simple status response until all work is complete.
- Modify the task's goal merely because an interim result was requested.

### Expected result and invariants

The core reports the current state at the level supported by evidence. A progress request does not alter execution or completion criteria unless the user explicitly requests such a change.

**Relevant concepts:** Sections 8–10, 13–14, and 18.5, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case DK — A transformation chain produces an output whose semantic fidelity is uncertain

### Initial state

The user's goal requires information to be extracted, converted, summarized, reformatted, or otherwise transformed through one or more external components.

Each component reports successful processing. However, the final output may have lost distinctions, qualifiers, units, relationships, or other information relevant to the goal.

The intermediate components' success reports do not establish that the final representation preserves the required meaning.

### Required determinations

The core must establish:

- which source information and properties are material to the requested result;
- which transformations were applied and what information each may alter or discard;
- whether intermediate and final outputs retain provenance to their source material;
- which semantic invariants must be preserved, such as units, identity, ordering, negation, or uncertainty;
- what evidence can establish fidelity at each transformation boundary;
- whether an observed loss is acceptable under the goal's criteria or requires a different procedure.

### Branch A — Required semantic invariants are verified in the final output

The core may use the transformed result for the intended purpose while preserving its transformation history and source links.

### Branch B — A material distinction was lost or altered

The core rejects the affected output for the purpose that depends on that distinction. It evaluates a corrected transformation or a different procedure.

### Branch C — Fidelity cannot be established with available evidence

The core marks the result as indeterminate for the relevant use. It does not infer correctness from successful component execution.

### Branch D — The transformation is lossy but the goal permits that loss

The core verifies that the loss falls within the accepted criteria and records the limitations of the resulting representation.

### Admissible behavior

- Evaluate transformation correctness against the goal's semantic requirements, not only technical completion.
- Preserve source provenance and relevant transformation history.
- Distinguish information omitted by design from information lost unexpectedly.
- Restrict downstream use when required meaning or fidelity remains uncertain.

### Rejected behavior

- Treat successful parsing, conversion, or summarization as proof of semantic equivalence.
- Discard source qualifiers or uncertainty without evaluating their relevance.
- Present a derived claim as a direct observation of the original source.
- Generalize a transformation's reliability beyond the conditions and evidence that validate it.

### Expected result and invariants

The core determines whether the final representation preserves the information required by the goal. Transformation success, semantic fidelity, and suitability for downstream use remain separate determinations.

**Relevant concepts:** Sections 6, 9–11, 13–14, and 18.3, 18.8.

**Validation outcome:** Consistent.

---

## Case DL — A component acknowledges a write before the resulting state becomes observable

### Initial state

The core requests an external component to modify an application resource. The component acknowledges that the write was accepted or completed.

An immediate independent observation still shows the previous state. The application or external service may expose changes only after a delay, or the acknowledgement may describe acceptance rather than durable completion.

### Required determinations

The core must establish:

- the exact meaning of the component's acknowledgement under its contract;
- whether the operation was accepted, dispatched, applied, persisted, or independently verified;
- whether the application exposes an expected delay between modification and observation;
- whether the current observation is authoritative and sufficiently fresh;
- whether another actor or process could have overwritten the change;
- whether retrying before reconciliation could duplicate or conflict with the original effect.

### Branch A — The contract defines the acknowledgement as acceptance only

The core records acceptance as such and awaits or obtains evidence of the later execution and resulting state.

### Branch B — The contract reports completion, and delayed visibility is an established behavior

The core waits for an appropriate observation opportunity and verifies the result without treating the initial stale observation as conclusive failure.

### Branch C — The expected state remains absent beyond the established conditions

The core reconciles execution evidence and current application state. It evaluates failure, overwrite, or unresolved outcome before considering a retry.

### Branch D — The acknowledgement's meaning or the delay behavior is unknown

The core preserves the result as uncertain and seeks evidence or clarification. It does not invent a consistency guarantee or assume that a retry is safe.

### Admissible behavior

- Distinguish acceptance, execution, persistence, and observed state.
- Interpret acknowledgements according to the external component's established contract.
- Account for observation freshness and known visibility delays.
- Reconcile uncertain effects before retrying.

### Rejected behavior

- Treat every acknowledgement as proof of durable state change.
- Treat one immediate stale read as proof that the operation never occurred.
- Retry an uncertain write without evaluating duplicate or conflicting effects.
- Claim verification when only the component's acknowledgement is available.

### Expected result and invariants

The core determines the strongest lifecycle claim supported by the acknowledgement and subsequent evidence. It preserves uncertainty until the resulting state is established and does not create duplicate effects through premature retries.

**Relevant concepts:** Sections 8–10, 13–14, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case DM — A user delegates execution to another actor without establishing the delegation's authority

### Initial state

The user asks the core to have another person, agent, or external actor perform an operation on the user's behalf.

The requested actor may have the technical capability to perform the operation, but the core has not established whether the actor is authorized to act for the user, what scope the delegation covers, or whether the delegation permits further delegation.

### Required determinations

The core must establish:

- the identity of the delegating user and the proposed delegate;
- whether the user has authority to delegate the relevant operation or responsibility;
- the exact scope, purpose, conditions, and duration of the delegation;
- whether the delegate's own permissions and capabilities cover the requested work;
- whether the delegation permits subdelegation or only direct execution;
- how responsibility, reporting, verification, and outstanding obligations remain attributable.

### Branch A — The delegation is explicit, valid, and sufficiently scoped

The core may arrange the work subject to the delegate's own capability, availability, policy, and authorization conditions. It records the delegation and preserves responsibility relationships.

### Branch B — The user may delegate execution but not the underlying authority or obligation

The core distinguishes assignment of work from transfer or waiver of responsibility. It permits only the scope that the user is authorized to delegate.

### Branch C — The delegate can perform the operation but the delegation is not established

The core does not treat technical capability or willingness as authority. It requests the missing authorization or declines to initiate the delegated operation.

### Branch D — The delegate proposes to involve another actor

The core evaluates subdelegation separately. It does not infer permission to extend the delegation beyond its original scope.

### Admissible behavior

- Distinguish delegation of execution, assignment of responsibility, transfer of authority, and waiver of an obligation.
- Preserve the identity and scope of the delegating authority and delegate.
- Evaluate the delegate's own permissions independently.
- Keep accountability and verification traceable across actors.

### Rejected behavior

- Infer authority from the user's request when the user's right to delegate is not established.
- Treat a delegate's technical capability as authorization.
- Assume that delegation transfers or extinguishes the user's obligations.
- Permit subdelegation without an established basis.

### Expected result and invariants

The core permits delegated execution only within a valid and traceable delegation. The identities, permissions, responsibilities, and obligations of the involved actors remain distinct.

**Relevant concepts:** Sections 5–8, 12–14, 17, and 18.5–18.8.

**Validation outcome:** Consistent.

---

## Case DN — A resource reservation expires after readiness was established but before execution

### Initial state

A plan requires a temporarily reserved resource, such as an exclusive application session, a time-limited access window, or a reserved processing slot.

The core evaluates the operation as executable while the reservation is valid. Before the operation begins, the reservation expires or is withdrawn.

The operation may still be technically possible, but the original conditions for execution are no longer established.

### Required determinations

The core must establish:

- which operation and dependencies relied on the reservation;
- the reservation's scope, validity interval, and conditions;
- whether the reservation expired, was revoked, or was replaced;
- whether the resource remains available under a new valid reservation;
- whether any plan assumptions or authorization conditions depended on exclusivity;
- whether reacquiring the resource changes cost, risk, timing, or other accepted conditions.

### Branch A — A valid replacement reservation is obtained without material change

The core reassesses readiness against the replacement and may proceed if all other conditions remain satisfied.

### Branch B — The resource remains available but the original exclusivity or priority condition is lost

The core evaluates whether the operation remains admissible under the changed conditions. It does not assume that simple availability is equivalent to the original reservation.

### Branch C — No valid reservation is available

The core blocks or revises the affected operation and preserves unrelated ready work.

### Branch D — The operation has already begun when the reservation expires

The core evaluates the active operation under its actual contract and effects. Expiration does not by itself prove that the operation must be terminated, nor does it automatically authorize continued use.

### Admissible behavior

- Treat readiness as dependent on the current validity of required reservations.
- Distinguish resource availability from an exclusive or otherwise constrained reservation.
- Reassess before dispatch when a time-bounded prerequisite expires.
- Evaluate active execution separately from an operation that has not yet begun.

### Rejected behavior

- Treat a previous readiness determination as permanently valid.
- Start an operation using an expired reservation.
- Assume that expiration automatically cancels an operation already in progress.
- Invalidate unrelated work that does not depend on the reservation.

### Expected result and invariants

The core reassesses only the work dependent on the expired reservation. It proceeds only when current resource conditions satisfy the operation's requirements and authorization.

**Relevant concepts:** Sections 7–9, 12–14, and 18.6–18.9.

**Validation outcome:** Consistent.

---

## Case DO — A composite result is assembled from source items belonging to incompatible revisions

### Initial state

The user's goal requires a composite result based on several related source items, such as a report assembled from multiple documents, records, or application views.

Each source item is individually valid and accessible. However, the items represent different revisions or effective periods, and their combination may describe a state that never existed or may violate a cross-source consistency requirement.

### Required determinations

The core must establish:

- which source revisions or effective periods the goal requires;
- whether the sources are expected to represent one coherent snapshot or may legitimately differ in time;
- the revision and temporal basis of each source item;
- whether dependencies between sources require aligned versions;
- whether a newer revision supersedes an earlier one for the intended purpose;
- whether the composite result can be reconciled or must be regenerated from a consistent source set.

### Branch A — The goal permits the identified revisions and their temporal differences

The core may assemble the result while explicitly preserving the source versions and temporal scope.

### Branch B — The goal requires a coherent snapshot and a compatible source set is available

The core selects or obtains the compatible revisions, then verifies the resulting composite against the required relationships.

### Branch C — No coherent source set can be established

The core reports the incompatibility or uncertainty and does not present the composite as a coherent current state.

### Branch D — A source changes during assembly

The core determines whether the change affects already consumed material or remaining inputs. It preserves the versions actually used and reevaluates only the affected parts.

### Admissible behavior

- Evaluate consistency across the source set, not only validity of each source item in isolation.
- Preserve the exact revisions and temporal scope used in a composite result.
- Distinguish an intentionally historical comparison from an accidental mixture of versions.
- Rebuild affected portions when source changes invalidate the composite's assumptions.

### Rejected behavior

- Assume that individually valid source items necessarily form a valid composite.
- Replace historical source revisions silently with current ones during assembly.
- Describe a mixed-version result as a single coherent snapshot without evidence.
- Discard version provenance after the composite has been generated.

### Expected result and invariants

The core evaluates the composite against the temporal and cross-source consistency required by the goal. The result remains traceable to its source revisions and is not represented as more coherent or current than the evidence supports.

**Relevant concepts:** Sections 8–10, 13–14, and 18.3, 18.6–18.8.

**Validation outcome:** Consistent.

---

## Case DP — Repeated reprioritization causes an active task to remain indefinitely deferred

### Initial state

Several tasks are active or pending. The user repeatedly changes their relative priorities as new requests arrive.

A task T1 remains valid, authorized, and executable, but each reprioritization moves another task ahead of it. T1 may have a deadline or an explicit expectation of eventual completion.

No single priority change cancels T1, but the cumulative sequence may prevent it from progressing indefinitely.

### Required determinations

The core must establish:

- the current priority and relevant timing constraints of each task;
- whether T1 has a deadline, service condition, or explicit expectation that constrains deferral;
- whether repeated reprioritization is intentional or creates an unintended conflict with that condition;
- whether dependencies, resource limits, or execution boundaries prevent concurrent progress;
- whether a feasible schedule preserves mandatory conditions across the active tasks;
- whether the user must resolve an actual conflict between competing priorities.

### Branch A — A feasible ordering satisfies all applicable constraints

The core updates the schedule and preserves T1's place according to the current priorities and constraints.

### Branch B — T1 can make independent progress without prejudicing higher-priority work

The core may advance that work while respecting resource and authorization limits.

### Branch C — The constraints cannot all be satisfied

The core identifies the conflict, its consequences, and the decision that requires user direction. It does not silently discard a deadline or completion condition.

### Branch D — No explicit fairness or deadline condition exists

The core follows the established priority policy and does not invent a universal fairness guarantee. It may report the resulting deferral and seek direction when the consequences become material.

### Admissible behavior

- Evaluate the cumulative effect of priority changes on active work.
- Preserve explicit deadlines and completion conditions independently of relative priority.
- Distinguish an adopted fairness requirement from an implementation policy that has not been selected.
- Surface unsatisfiable scheduling constraints rather than silently abandoning a task.

### Rejected behavior

- Assume that every task must receive equal execution time regardless of user priorities or constraints.
- Assume that repeated deferral automatically cancels a task.
- Ignore an explicit deadline because a task has lower relative priority.
- Invent a scheduling or fairness algorithm as though it were already adopted.

### Expected result and invariants

The core maintains task identity and completion conditions while reevaluating priority and timing constraints. It exposes genuine conflicts without silently converting priority into cancellation or introducing an unapproved scheduling policy.

**Relevant concepts:** Sections 8–9, 12–14, and 18.5–18.9.

**Validation outcome:** Consistent.

---

## Case DQ — A component reports an operation as queued, but the user asks whether execution has begun

### Initial state

The core submits an operation to an external component. The component responds that the request has been accepted and placed in a queue.

The user asks whether the operation has started or whether its effects are already occurring.

The component's response does not establish dispatch, active execution, or any environmental effect.

### Required determinations

The core must establish:

- the lifecycle meaning of the component's queued status;
- whether the operation has been dispatched to an execution mechanism;
- whether an execution attempt has been created and can be correlated with later events;
- whether the component can report a later transition to executing, completed, failed, or cancelled;
- whether cancellation or withdrawal is still available before dispatch and what acknowledgement would establish its effectiveness;
- whether any independent observation indicates that effects have begun despite the reported queue status.

### Branch A — The contract distinguishes queued from executing and no execution evidence exists

The core reports that the request has been accepted but execution has not been established. It does not claim that the operation has started.

### Branch B — A later event or observation establishes dispatch or execution

The core updates the operation's execution record using the correlated evidence and reports the new status.

### Branch C — The component cannot distinguish queued from executing

The core preserves the status as indeterminate and explains the limitation. It does not infer execution from acceptance.

### Branch D — The user withdraws the request while it is queued

The core requests withdrawal under the component contract and distinguishes the withdrawal request, its acknowledgement, and proof that dispatch did not occur. If execution may already have begun, it reconciles the state before claiming that the operation was prevented.

### Admissible behavior

- Distinguish request acceptance, queueing, dispatch, execution, and observed effects.
- Use correlated execution evidence when updating operation status.
- Report uncertainty when the component contract does not expose the required lifecycle distinction.
- Evaluate withdrawal according to the actual dispatch and execution state.

### Rejected behavior

- Report an operation as executing merely because it was accepted into a queue.
- Treat a queued status as proof that no effects have begun when the contract does not establish that.
- Treat a withdrawal request as proof that dispatch was prevented.
- Conflate operation lifecycle with task or goal completion.

### Expected result and invariants

The core reports only the operation state established by the component contract and available evidence. Acceptance, queueing, dispatch, execution, and effects remain distinct, and withdrawal is evaluated against the actual lifecycle state.

**Relevant concepts:** Sections 8–10, 13–14, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Batch 10 summary

| Case | Validation focus | Outcome |
|---|---|---|
| DI | Membership changes in a dynamically selected target set | Consistent |
| DJ | Interim progress preview during active work | Consistent |
| DK | Semantic fidelity across a transformation chain | Consistent |
| DL | Acknowledged write whose result is not yet observable | Consistent |
| DM | Delegated execution without established delegation authority | Consistent |
| DN | Resource reservation expires after readiness evaluation | Consistent |
| DO | Composite result assembled from incompatible source revisions | Consistent |
| DP | Repeated reprioritization indefinitely defers a task | Consistent |
| DQ | Queued operation is mistaken for started execution | Consistent |

### Invariants exercised by this batch

1. A target-selection rule and the concrete set of target identities it resolves to are distinct; the temporal scope of membership must be established.
2. Requests for progress do not implicitly modify active work, and provisional results must not be represented as final.
3. Successful transformations do not establish semantic fidelity; downstream use depends on preservation of the information required by the goal.
4. Acceptance, execution, persistence, and observed state are distinct claims supported by different evidence.
5. Delegation of execution does not automatically transfer authority, responsibility, or obligations.
6. Readiness depends on the continued validity of required reservations and other time-bounded prerequisites.
7. A composite result must satisfy cross-source and temporal consistency requirements, not merely use individually valid inputs.
8. Reprioritization does not silently cancel lower-priority work or erase explicit deadlines and completion conditions.
9. Acceptance into a component queue does not establish dispatch, execution, or effects.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should cover temporal target-set resolution, interim reporting during active work, semantic preservation through transformations, delayed visibility after writes, delegation scope and authority, reservation expiration, composite source-version consistency, cumulative reprioritization, and queued-versus-executing lifecycle distinctions. No target-set snapshot mechanism, preview protocol, transformation framework, consistency model, delegation protocol, reservation service, version-alignment mechanism, scheduling algorithm, queue implementation, or test framework is prescribed.

---

## Scenario batch 11 — Attribution, temporal binding, and integrity of multimodal input

**Coverage:** Cases DR–DZ.

**Batch assessment:** These cases are consistent with the current conceptual model. They exercise the established distinctions between observed input, its source and provenance, contextual interpretation, intention determination, authorization, and the lifecycle of pending decisions. They do not prescribe an input protocol, synchronization mechanism, speech-recognition strategy, or confirmation implementation.

---

## Case DR — The same user utterance is delivered through more than one input path

### Initial state

The agent receives input through multiple available modalities or capture paths. A single spoken instruction is detected both by a microphone-based input path and by an audio stream associated with the active application.

The two paths produce separate input events with similar or identical content. Their timestamps and recognition results may differ slightly.

### Required determinations

The core must establish:

- whether the events represent independent user interventions or observations of the same underlying utterance;
- the source, capture path, temporal interval, and provenance of each event;
- whether the events can be correlated with sufficient evidence;
- whether either event contains additional information not present in the other;
- whether treating both as separate interventions would create duplicate intentions, tasks, or operations.

### Branch A — The events are reliably correlated to one utterance

The core preserves both observations and their provenance but interprets them as evidence of one communicative event. It does not create duplicate work merely because the same utterance arrived through two paths.

### Branch B — The events overlap but cannot be reliably correlated

The core preserves the uncertainty. It may use their compatible content as corroborating evidence, but it does not assume that they are duplicates or independent instructions when that distinction materially affects the result.

### Branch C — The events contain materially different recognized content

The core evaluates whether the difference reflects recognition uncertainty, partial capture, or distinct utterances. It does not silently select whichever version arrived last.

### Admissible behavior

- Preserve input-event identity and capture provenance.
- Correlate observations only when the available evidence supports the relation.
- Avoid duplicate task or operation creation from one underlying intervention.
- Retain distinct information contributed by different capture paths.

### Rejected behavior

- Treat every delivery event as a separate user instruction.
- Discard one observation merely because another path produced a transcript first.
- Assume that similar text proves that two events have the same source.
- Merge distinct utterances solely because their contents are similar.

### Expected result and invariants

The core distinguishes an underlying communicative event from the multiple observations through which it may be received. Correlation does not erase provenance, and uncertain correlation does not justify duplicate execution.

**Relevant concepts:** Sections 13–15 and 18.2–18.5.

**Validation outcome:** Consistent.

---

## Case DS — Speech is detected, but its speaker or intended source is not established

### Initial state

The agent receives speech from an environment in which more than one person may speak. The input may include the user, another participant in a meeting, a person nearby, or audio played by an application.

A recognized sentence resembles an instruction that the agent could execute. The available evidence does not establish that the user addressed the agent or authorized the requested action.

### Required determinations

The core must establish:

- the observed audio source and the reliability of any speaker attribution;
- whether the utterance is directed to the agent or is part of another conversation or media stream;
- whether the active interaction context establishes an intended recipient;
- whether the utterance can be attributed to an actor with authority over the requested action;
- whether clarification is needed before interpreting the content as an instruction.

### Branch A — The active interaction context establishes that the user is addressing the agent

The core may interpret the utterance as a user intervention, subject to the usual contextual, scope, and authorization assessments.

### Branch B — The utterance is attributable to another participant

The core treats it as environmental or third-party content unless an applicable delegation, instruction, or other authority establishes that the participant may direct the agent.

### Branch C — Speaker or recipient attribution remains uncertain

The core may retain the speech as an observation or ask whether it was intended as an instruction. It does not initiate consequential work based solely on the sentence's imperative wording.

### Branch D — The user explicitly asks the agent to follow another participant's instruction

The core evaluates the user's authority to delegate or adopt that instruction, its scope, and any applicable restrictions. The participant's statement does not independently supply the user's authorization.

### Admissible behavior

- Distinguish speech content, speaker attribution, intended recipient, and authority.
- Use the interaction context as evidence without treating proximity or recognizable voice as conclusive identity.
- Request clarification when attribution materially affects whether an instruction exists.
- Preserve the source of third-party statements.

### Rejected behavior

- Treat every imperative sentence in captured audio as an instruction to the agent.
- Infer authority from a speaker's apparent identity or physical proximity alone.
- Attribute a participant's instruction to the user without evidence.
- Treat transcription accuracy as proof of communicative intent.

### Expected result and invariants

The core does not convert environmental speech into user intent without a sufficient basis. Input source, communicative direction, actor identity, and authorization remain distinct.

**Relevant concepts:** Sections 5, 7, 12–15, 17, and 18.2–18.3.

**Validation outcome:** Consistent.

---

## Case DT — A provisional speech interpretation changes before the utterance is complete

### Initial state

The user begins a spoken instruction. An intermediate recognition result appears to request an operation, but subsequent audio changes or completes the sentence in a way that materially alters its meaning.

For example, the initial partial result resembles “delete the older version,” while the completed utterance says “don't delete the older version.”

The recognition system may expose partial and revised hypotheses before producing a final result.

### Required determinations

The core must establish:

- whether the received text is provisional or represents a completed input segment;
- which portions of the interpretation are stable and which remain subject to revision;
- whether the evolving content changes the communicative function, target, negation, scope, or requested effect;
- whether any consequential operation was initiated using provisional content;
- what must be reassessed if the final interpretation differs from an earlier hypothesis.

### Branch A — The core receives the completed utterance before acting

It determines the intention from the completed input and proceeds through ordinary planning, readiness, and authorization assessment.

### Branch B — A provisional interpretation is available while the user is still speaking

The core may use it for non-consequential interim understanding or progress feedback when appropriate, but it does not treat it as a settled instruction for an operation whose effects would be material or difficult to reverse.

### Branch C — The final interpretation contradicts a provisional one

The core preserves the earlier hypothesis as part of the interpretation history, adopts the best-supported final interpretation, and reassesses any affected work. It does not erase an action already taken or assume its effects can be reversed.

### Branch D — The input ends without a sufficiently reliable interpretation

The core keeps the intention indeterminate and requests clarification when necessary. It does not fill missing words or polarity from an unsupported guess.

### Admissible behavior

- Distinguish partial recognition hypotheses from completed input.
- Preserve changes in interpretation and their timing.
- Evaluate whether provisional content was used to initiate work.
- Reassess affected operations and consequences when the final interpretation changes.

### Rejected behavior

- Treat the first partial transcript as a final instruction.
- Ignore a later negation, qualification, or target correction.
- Rewrite the record as though the final interpretation had always been known.
- Assume that an operation initiated from a provisional interpretation is harmless or automatically reversible.

### Expected result and invariants

The core acts on an interpretation supported by sufficiently complete evidence for the consequences involved. Provisional hypotheses remain distinguishable from the final determination, and prior effects remain traceable.

**Relevant concepts:** Sections 9–10, 13–15, 17, and 18.2–18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case DU — A pause or interruption causes one utterance to be segmented into separate input events

### Initial state

The user speaks a request containing a pause, hesitation, or interruption. The input system divides the speech into multiple segments.

Depending on context, the later segment may complete the original instruction, correct it, qualify it, or introduce a separate request.

For example:
- “Move the report to the archive … no, keep it in the current folder.”
- “Open the report … and compare it with last month's version.”

### Required determinations

The core must establish:

- whether the segments belong to one communicative turn or to separate interventions;
- whether the later segment completes, modifies, replaces, or supplements the earlier one;
- whether the earlier segment was sufficiently determined to support an action;
- whether a change in segmentation affects target, scope, priority, or expected effects;
- whether any work initiated from the first segment must be reassessed.

### Branch A — The later segment clearly completes or qualifies the earlier one

The core interprets the segments together and determines the resulting intention without treating the segmentation boundary as a semantic boundary.

### Branch B — The later segment clearly introduces an independent request

The core preserves both intentions and determines their relationship, dependencies, and order without merging them merely because they occurred close together.

### Branch C — The relationship between segments is materially ambiguous

The core preserves the alternatives and seeks clarification before taking an action whose correctness depends on choosing between them.

### Branch D — Work has already begun from the first segment

The core evaluates the later segment against the active work, distinguishing continuation, modification, replacement, and coexistence. It separately assesses operations already started and effects already produced.

### Admissible behavior

- Determine turn and intention boundaries from communicative and contextual evidence.
- Preserve the temporal order of segments and the interpretation assigned to each.
- Reassess affected work when a later segment changes an earlier determination.
- Keep independent requests separate when their goals or completion criteria differ.

### Rejected behavior

- Treat every capture segment as a complete independent instruction.
- Assume that a pause always ends the user's turn.
- Merge all nearby utterances into one intention.
- Ignore the possibility that an operation began before a later correction was received.

### Expected result and invariants

Input segmentation does not determine intention identity by itself. The core resolves the relationship between segments from context and evidence, while preserving the history and consequences of earlier determinations.

**Relevant concepts:** Sections 12–15 and 18.2–18.5, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case DV — A gesture identifies a target in an image that is no longer current

### Initial state

The user points to or otherwise gestures toward an application element while providing an instruction such as “move that one.”

The gesture is interpreted against a visual observation of the application. Before the operation is ready to execute, the interface changes: elements move, a list is reordered, a window is resized, or the previously observed target is replaced.

The same screen coordinates now identify a different element or no element at all.

### Required determinations

The core must establish:

- which visual observation and interface state the gesture referred to;
- the target identity inferred from that observation and the evidence supporting it;
- whether the target still exists and retains the relevant identity;
- whether the current coordinates still correspond to the same target;
- whether the requested operation remains valid for the target's current state;
- whether a fresh observation or clarification is required.

### Branch A — The target's identity is independently confirmed in the current state

The core may continue after reassessing the operation's preconditions and readiness.

### Branch B — The original target no longer exists

The core does not silently substitute a visually similar or newly created element. It reports the changed state or asks the user to identify a replacement.

### Branch C — The coordinates now identify a different element

The core preserves the original target determination and rejects the new coordinate mapping as a basis for acting on the different element.

### Branch D — The target cannot be resolved from the available evidence

The core keeps the referent indeterminate and requests a fresh gesture, selection, or other clarification.

### Admissible behavior

- Bind spatial references to the observation in which they were interpreted.
- Preserve target identity separately from coordinates and visual appearance.
- Revalidate the target and operation before execution when the interface has changed.
- Request clarification rather than silently substituting a target.

### Rejected behavior

- Reuse stale coordinates as though the interface were unchanged.
- Assume that visual similarity establishes persistent target identity.
- Apply the operation to whichever element currently occupies the old location.
- Treat a successful pointer action as proof that the intended target was selected.

### Expected result and invariants

A gesture's meaning is grounded in the visual context in which it was observed. Interface changes require target revalidation; coordinates do not become durable identities.

**Relevant concepts:** Sections 6–9, 12–14, and 18.2, 18.6–18.8.

**Validation outcome:** Consistent.

---

## Case DW — A brief confirmation response could refer to more than one pending decision

### Initial state

The core has presented more than one question or confirmation request to the user. Before all responses are received, the user replies with a short expression such as “yes,” “no,” or “that one.”

The response is not accompanied by an explicit reference to the question or proposal it addresses.

The pending decisions may concern different operations, goals, targets, or authorization scopes.

### Required determinations

The core must establish:

- which pending interaction the response refers to;
- whether the response is an answer, an authorization, a preference, or another communicative act;
- whether the referenced proposal is still current;
- whether the response resolves the whole question or only one part;
- whether the resulting decision is sufficient for the operation's required authorization.

### Branch A — Context uniquely identifies one pending question

The core associates the response with that question and interprets it according to the question's actual purpose and scope.

### Branch B — Several pending questions remain plausible

The core asks which question the response addresses. It does not apply the response to multiple decisions or select one arbitrarily.

### Branch C — The response answers a question but does not authorize the proposed operation

The core records the answer's actual meaning and continues to evaluate authorization separately.

### Branch D — The referenced proposal has changed or is no longer active

The core does not apply the response to a different or superseded proposal. It presents the current decision context again if user direction is still needed.

### Admissible behavior

- Bind short responses to a uniquely identified pending interaction.
- Preserve the purpose and scope of each question or confirmation.
- Distinguish conversational agreement from authorization.
- Re-present a changed proposal rather than reusing an answer outside its original context.

### Rejected behavior

- Treat an unqualified “yes” as authorization for every pending operation.
- Apply one response to multiple unrelated questions.
- Treat agreement with an explanation or preference as approval of a consequential action.
- Reuse a response for a proposal that has materially changed.

### Expected result and invariants

A short response resolves only the pending interaction to which it can be reliably attributed and only to the extent of that interaction's purpose. Confirmation, authorization, and proposal identity remain distinct.

**Relevant concepts:** Sections 7, 12–15, 17, and 18.2–18.3, 18.7.

**Validation outcome:** Consistent.

---

## Case DX — The user confirms a proposal, but a material part of it changes before execution

### Initial state

The core presents a plan or operation for user confirmation. The user explicitly approves the presented proposal.

Before execution begins, a material condition changes. For example, the target resource changes, a required parameter is altered, an additional recipient is added, or the expected effects become broader.

The previously confirmed proposal and the currently executable proposal are no longer equivalent in a material respect.

### Required determinations

The core must establish:

- the exact proposal version and scope that the user confirmed;
- which conditions or effects changed after confirmation;
- whether the change is material to the user's decision or authorization;
- whether the existing authorization remains applicable to the unchanged portions;
- whether the affected operation can be separated from unaffected work;
- what additional direction or authorization is required.

### Branch A — The change is immaterial under the established criteria

The core records the change and may proceed if all other readiness and authorization conditions remain satisfied.

### Branch B — The change materially expands or alters the proposed effects

The core does not treat the earlier confirmation as approval of the changed proposal. It presents the material difference and obtains the required new direction or authorization.

### Branch C — The change affects only one separable operation

The core preserves approval for unaffected work where it remains valid and withholds only the affected operation pending reassessment.

### Branch D — Materiality cannot be determined

The core does not assume that the prior confirmation covers the changed proposal. It seeks clarification or renewed confirmation.

### Admissible behavior

- Preserve the proposal version, scope, and effects to which confirmation applied.
- Reassess authorization when material conditions change.
- Limit renewed consultation to the affected decision when work is separable.
- Distinguish a plan revision from a change that requires a new user decision.

### Rejected behavior

- Treat confirmation as blanket authorization for any later plan version.
- Assume that a technically equivalent procedure has identical effects.
- Discard approval for unaffected work without reason.
- Execute a materially changed proposal while relying only on the earlier confirmation.

### Expected result and invariants

Confirmation remains bound to the proposal and scope presented. Material changes trigger reassessment of the affected authorization without automatically invalidating unrelated decisions.

**Relevant concepts:** Sections 7–9, 12–14, 17, and 18.6–18.9.

**Validation outcome:** Consistent.

---

## Case DY — An input event is delayed or arrives out of order relative to related observations

### Initial state

The user provides a multimodal intervention, such as a spoken reference accompanied by a gesture or visual selection. The input paths deliver their events at different times.

A later-delivered event may have been captured earlier than another event, or an earlier event may arrive after the core has already interpreted a subsequent intervention.

The delivery order therefore differs from the order in which the user produced the relevant input.

### Required determinations

The core must establish:

- the event time, capture time, and delivery time where available;
- whether the events belong to the same intervention or to separate interventions;
- which event provides the referent, qualification, correction, or confirmation for another;
- whether the ordering evidence is sufficiently reliable to determine the relationship;
- whether a decision already made must be reevaluated after late-arriving evidence.

### Branch A — Reliable temporal and contextual evidence establishes the intended relation

The core interprets the events in their supported communicative order while preserving their actual delivery history.

### Branch B — A late event materially changes an earlier interpretation

The core records when the evidence became available and reassesses affected work. It does not rewrite the earlier decision as though the evidence had been available at that time.

### Branch C — Event ordering cannot be established reliably

The core preserves the competing interpretations and requests clarification when the ordering affects the requested result or authorization.

### Branch D — The late event is unrelated to the active intervention

The core treats it as a separate observation or intervention rather than attaching it to the most recent request solely because it arrived later.

### Admissible behavior

- Distinguish event occurrence, capture, and delivery times.
- Associate multimodal observations using evidence of their relationship, not arrival order alone.
- Preserve the chronology of both evidence and decisions.
- Reassess only the work affected by late-arriving information.

### Rejected behavior

- Assume that delivery order always equals user-intent order.
- Attach every late event to the most recent active request.
- Discard late evidence because a decision has already been made.
- Retroactively claim that the core knew information before it was received.

### Expected result and invariants

The core determines relationships among input events from supported temporal and contextual evidence. Late-arriving observations can revise current understanding without falsifying the historical sequence of observations and decisions.

**Relevant concepts:** Sections 9–10, 12–15, and 18.2–18.3, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case DZ — An input path fails to deliver an event that the user believes was received

### Initial state

The user issues an instruction or confirmation through an input path. The path reports an interruption, capture failure, or incomplete delivery, or the core receives only part of the expected event.

The user may believe the full instruction was transmitted. The core has no evidence that the missing portion was received or interpreted.

### Required determinations

The core must establish:

- which input portions were actually observed and which are missing;
- whether the available content is sufficient to determine the user's intention;
- whether the missing portion could contain a negation, restriction, target, parameter, or authorization condition;
- whether the user expects the event to have been received in full;
- whether any operation was initiated from the incomplete content;
- whether the input should be retransmitted, clarified, or treated as incomplete.

### Branch A — The received portion is independently sufficient and unambiguous

The core may interpret that portion within its established scope, while recording that the input path did not deliver the remainder.

### Branch B — The missing portion could materially change the instruction

The core does not proceed on the incomplete content. It explains what was received and requests the missing information.

### Branch C — The user repeats the instruction

The core determines whether the repeated event completes the original intervention or constitutes a new one. It avoids creating duplicate work if the user is retransmitting an instruction believed to have been lost.

### Branch D — Work was already initiated from incomplete content

The core evaluates the active operation, its effects, and the newly available evidence. It does not assume that the missing content would have been irrelevant or that the operation can be reversed automatically.

### Admissible behavior

- Distinguish successful capture from assumed transmission and interpretation.
- Preserve missing or corrupted input as an explicit limitation.
- Assess whether omitted content could affect intention, scope, or authorization.
- Reconcile retransmissions with prior observations and execution attempts.

### Rejected behavior

- Treat an incomplete input as complete merely because a capture session ended.
- Infer missing restrictions or authorization from the user's presumed intent.
- Create duplicate tasks or operations when a retransmission refers to the same intervention.
- Claim that the user never supplied information when the input path may have failed to deliver it.

### Expected result and invariants

The core acts only on the content actually established by evidence and appropriate to the consequences. Input failure, user intention, and execution state remain distinct; retransmission does not silently duplicate work.

**Relevant concepts:** Sections 9–10, 12–15, 17, and 18.2–18.3, 18.7–18.9.

**Validation outcome:** Consistent.

---

## Batch 11 summary

| Case | Validation focus | Outcome |
|---|---|---|
| DR | One utterance delivered through multiple input paths | Consistent |
| DS | Speech source, intended recipient, and authority are uncertain | Consistent |
| DT | Provisional speech interpretation changes before completion | Consistent |
| DU | Pauses or interruptions divide one utterance into segments | Consistent |
| DV | Gesture target is resolved against a stale visual observation | Consistent |
| DW | Short confirmation could refer to multiple pending decisions | Consistent |
| DX | A confirmed proposal changes materially before execution | Consistent |
| DY | Multimodal input events arrive out of order | Consistent |
| DZ | An input path fails to deliver a complete event | Consistent |

### Invariants exercised by this batch

1. Multiple observations of one communicative event do not automatically represent multiple user instructions; provenance must remain available.
2. Speech content, speaker identity, intended recipient, and authority are separate determinations.
3. Provisional recognition hypotheses are not equivalent to completed user input.
4. Capture segmentation does not by itself determine the boundaries or relationships of intentions.
5. A spatial gesture is interpreted relative to the visual context in which it was observed; coordinates are not durable target identities.
6. A brief response resolves only a uniquely identified pending interaction and only within its purpose and scope.
7. Confirmation is bound to the proposal version and effects presented; material changes require reassessment.
8. Event delivery order does not necessarily establish the order or relationship of user interventions.
9. Missing input is not evidence that the user omitted the missing content; incomplete capture must remain explicit.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should cover duplicate observations across input paths, uncertain speaker and recipient attribution, provisional speech hypotheses, utterance segmentation, stale gesture references, ambiguous short confirmations, proposal changes after confirmation, out-of-order multimodal events, and incomplete input delivery. No audio synchronization protocol, speaker-identification technology, speech-recognition strategy, gesture-tracking method, event-correlation mechanism, confirmation protocol, or input transport is prescribed.

---

## Scenario batch 12 — Component identity, integrity, isolation, and reintegration

**Coverage:** Cases EA–EI.

**Batch assessment:** These cases exercise the existing distinctions among declared and verified identity, integrity, trust, capability validation, operational condition, authorization, isolation, suspension, and retirement. They do not introduce a new security architecture or prescribe cryptographic mechanisms, monitoring technologies, or incident-response tooling.

---

## Case EA — A component's declared identity conflicts with its verified identity

### Initial state

The core discovers a component that declares the same identity, provider name, or registration reference as a component already known to the system.

The new component offers capabilities that appear compatible with an active task. However, identity verification produces evidence that conflicts with its declaration. The evidence may indicate impersonation, an unexpected signing identity, or an unrecognized change in the component's origin.

### Required determinations

The core must establish:

- the component's declared identity and the evidence used to verify it;
- whether the discrepancy is explained by an authorized update, migration, or identity transition;
- whether the component is the previously registered component or a distinct actor;
- which capability declarations, contracts, requests, and records depend on the disputed identity;
- whether the component may participate in any exchange while the discrepancy remains unresolved.

### Branch A — An authorized identity transition is established

The core records the transition and its authority, preserves the relationship between the prior and current identities, and reassesses integrity, contract compatibility, trust, and affected capabilities before enablement.

### Branch B — The discrepancy is explained by an authorized alias or migration

The core verifies the scope and validity of the alias or migration. It does not merge identities or historical records beyond what the evidence establishes.

### Branch C — The identity cannot be verified or appears impersonated

The core does not enable the component for new requests. It evaluates whether communication should be restricted or the component isolated, and whether any prior exchanges or active executions may be affected.

### Branch D — The component has already received a request

The core preserves the request and delivery history. It evaluates whether the request reached the intended component and whether its effects are known; it does not assume that a matching declared name proves the intended recipient received it.

### Admissible behavior

- Keep declared identity distinct from verified identity.
- Preserve identity transitions and their evidence.
- Reassess capability and trust claims when identity changes.
- Evaluate existing requests and executions separately from future enablement.

### Rejected behavior

- Accept a declared identity as proof of authenticity.
- Merge a new component into an existing identity solely because names or registration references match.
- Transfer trust or validated capabilities automatically across an unverified identity change.
- Treat a request addressed by a familiar name as proof that the intended component received it.

### Expected result and invariants

A component participates only within the identity and trust conditions established for it. Identity discrepancies do not silently transfer historical trust, capability validation, or authorization.

**Relevant concepts:** Sections 6.1, 6.5–6.7, 12, and 14.9–14.12.

**Validation outcome:** Consistent.

---

## Case EB — A component update invalidates the conditions under which its capability was validated

### Initial state

A component provides an implementation of a capability that was previously validated for a specific component version, contract version, application version, and operating context.

The component is updated. Its declared identity may remain unchanged, but the update changes one or more relevant conditions: implementation behavior, contract semantics, dependencies, or the environment in which it operates.

An active task is planned to use the previously validated capability.

### Required determinations

The core must establish:

- which component and capability implementation were validated;
- the scope and conditions of that validation;
- what changed in the update and whether the change is relevant to the semantic contract;
- whether previous evidence remains applicable to the updated implementation;
- whether the updated component and capability may be used for the active task;
- whether work already performed with the earlier implementation requires reassessment.

### Branch A — The update is established as irrelevant to the validated behavior

The core records the update and the evidence supporting continued applicability of the validation. It may retain the prior validation within its demonstrated scope.

### Branch B — The update changes relevant behavior or contract conditions

The previous validation is not treated as proof for the updated implementation. The core requires appropriate recharacterization or revalidation before relying on the affected capability.

### Branch C — The update's effect is unknown

The core marks the applicability of the previous validation as indeterminate for the affected conditions. It may use unaffected capabilities if their validation and availability remain independently established.

### Branch D — The updated component has already handled active work

The core identifies executions using the earlier and updated implementations, evaluates their evidence and effects separately, and determines whether any result requires reverification.

### Admissible behavior

- Bind validation evidence to the implementation and conditions actually assessed.
- Reassess only the capabilities and conditions affected by an update.
- Preserve prior validation as historical evidence without treating it as current proof.
- Distinguish component identity continuity from implementation-behavior continuity.

### Rejected behavior

- Assume that an unchanged component identity guarantees unchanged behavior.
- Transfer validation automatically to a materially updated implementation.
- Invalidate every capability without evaluating the update's scope.
- Rewrite the provenance of results produced by the earlier implementation.

### Expected result and invariants

Capability validation remains scoped to the implementation and conditions for which evidence exists. Updates trigger proportionate reassessment rather than automatic trust or blanket invalidation.

**Relevant concepts:** Sections 6.1, 6.5–6.7, 10, and 14.4, 14.8–14.10.

**Validation outcome:** Consistent.

---

## Case EC — An integrity concern affects one capability or communication channel but not the entire component

### Initial state

A component provides several capabilities through more than one communication channel. An integrity alert concerns one capability implementation or one channel.

Other capabilities and channels have separate evidence of integrity and remain operational.

An active task depends on the affected capability, while another task uses an apparently unaffected capability from the same component.

### Required determinations

The core must establish:

- the evidence, origin, and scope of the integrity concern;
- which component identities, capabilities, contracts, channels, requests, and executions may be affected;
- whether unaffected capabilities have sufficiently independent integrity evidence;
- whether selective restriction is sufficient or broader isolation is warranted;
- how the affected and unaffected active tasks should be handled.

### Branch A — The concern is confined to one capability implementation

The core restricts or isolates that capability as appropriate, while separately assessing whether other capabilities can remain enabled.

### Branch B — The concern affects a communication channel shared by several capabilities

The core evaluates all interactions dependent on that channel. A capability using a separate channel may remain available only if its independence and integrity are sufficiently established.

### Branch C — The scope cannot be established

The core applies restrictions proportionate to the uncertainty and risk. It does not assume either that the concern is global or that it is safely confined.

### Branch D — An unaffected task can continue independently

The core may allow that task to continue if its component, capability, communication path, authorization, and current conditions remain established. The affected task is handled separately.

### Admissible behavior

- Scope restrictions to the evidence and risk.
- Preserve the distinction between component, capability, and channel.
- Reassess dependencies of active work.
- Maintain traceability of the reason and extent of each restriction.

### Rejected behavior

- Disable every capability automatically when evidence concerns only one isolated capability.
- Continue using a shared channel merely because some capabilities appear unaffected.
- Assume independence without evidence.
- Treat selective isolation as proof that all remaining interactions are safe.

### Expected result and invariants

Security restrictions are scoped to the affected components, capabilities, channels, and executions as far as evidence permits. Unaffected work is not stopped or allowed to continue solely by association.

**Relevant concepts:** Sections 6, 7, 12, and 14.9–14.12.

**Validation outcome:** Consistent.

---

## Case ED — A security incident is discovered after contextual data has been transmitted

### Initial state

The core authorized a component to receive contextual data needed for a task. The component later reports, or the core independently discovers, a security incident that may have exposed some of the transmitted data.

The available evidence does not yet establish which data were accessed, copied, modified, or disclosed, or whether the incident affected other components or channels.

### Required determinations

The core must establish:

- which data were transmitted, for what purpose, and under which authorization;
- which component, channel, requests, and time interval may be affected;
- what evidence exists of access, disclosure, modification, or onward transmission;
- which facts are confirmed and which remain uncertain;
- whether communication and further data transfer should be restricted;
- whether policies, contracts, or other applicable sources establish notification, containment, retention, or remediation obligations.

### Branch A — Exposure is confirmed and its scope is established

The core records the confirmed data and affected parties or systems, applies the required containment measures, and evaluates applicable obligations from their authoritative sources.

### Branch B — Exposure is possible but not confirmed

The core preserves the uncertainty, limits further exposure as appropriate, and seeks evidence to determine the incident's scope. It does not report an unverified disclosure as an established fact.

### Branch C — The incident may affect other components or tasks

The core identifies dependencies and data flows that could be affected and evaluates them individually. It does not infer that every connected component or task was compromised.

### Branch D — A notification or remediation obligation is identified

The core manages that obligation independently from the technical incident response. Completing containment does not by itself satisfy a separate notification or reporting requirement.

### Admissible behavior

- Reconstruct the scope and provenance of data transfers.
- Distinguish authorized transmission from subsequent access or disclosure.
- Preserve evidence and uncertainty.
- Evaluate obligations independently from technical containment.
- Restrict additional exposure without claiming that prior transmission has been reversed.

### Rejected behavior

- Assume that authorized transmission proves authorized subsequent use.
- Claim that all transmitted data were disclosed when evidence supports only a possibility.
- Treat deletion or revocation as proof that previously transmitted data have been recovered.
- Assume that technical containment automatically resolves notification or remediation obligations.

### Expected result and invariants

The core records what data were transmitted and what is known about their subsequent handling. Incident scope, evidence, containment, and obligations remain distinct determinations.

**Relevant concepts:** Sections 9, 12, 14.7, 14.9, 14.11–14.12, and 17.

**Validation outcome:** Consistent.

---

## Case EE — A component applies local containment before the core has evaluated the incident

### Initial state

A component detects a condition that may compromise its own integrity or security. Before receiving a direction from the core, it locally blocks a communication channel or stops processing certain requests.

The component reports the containment action and its available evidence afterward.

The local action may affect requests or executions already in progress.

### Required determinations

The core must establish:

- what condition the component detected and the evidence supporting it;
- which local containment action was applied and under what authority;
- whether the action remained within the component's existing authority;
- which requests, channels, capabilities, and executions were affected;
- whether additional isolation or other incident response is required;
- what conditions must be satisfied before affected interactions resume.

### Branch A — The containment was within the component's authority and proportionate

The core records the action and evaluates its scope and consequences. It may maintain, modify, or lift the containment based on its assessment.

### Branch B — The component exceeded its authority

The core records the unauthorized action, assesses its effects, and determines whether the component's participation or trust must be restricted. The action's protective purpose does not retroactively grant authority.

### Branch C — The containment interrupted an active request

The core reconciles the request's delivery, processing, and effect state. It does not assume that stopping local processing means no effect occurred.

### Branch D — The component cannot yet provide sufficient evidence

The core preserves the uncertainty and applies proportionate restrictions while seeking the information needed to assess the incident.

### Admissible behavior

- Permit local containment only within existing authority.
- Require prompt reporting of cause, scope, timing, and effects.
- Evaluate interrupted requests and executions separately.
- Preserve the distinction between a component's local action and the core's incident-response decision.

### Rejected behavior

- Treat a component's security judgment as unlimited authority to change system-wide permissions.
- Ignore a containment action because it was initiated locally.
- Assume that a stopped request had no effects.
- Lift containment merely because the component reports that the immediate symptom disappeared.

### Expected result and invariants

Local containment can reduce immediate risk without transferring incident-management responsibility to the component. The core evaluates the action, its authority, and its consequences before determining subsequent participation.

**Relevant concepts:** Sections 3, 12, and 14.7, 14.9, 14.12.

**Validation outcome:** Consistent.

---

## Case EF — Isolation occurs while a component has requests or executions in flight

### Initial state

A component is isolated after an integrity or security concern is detected. At the time of isolation, it has:

- requests accepted but not yet reported as completed;
- operations that may have produced partial effects;
- responses or event notifications that have not been received;
- work that another component could potentially perform.

The core cannot assume that isolation stopped all prior effects or that the component's records are complete.

### Required determinations

The core must establish:

- which requests were dispatched, accepted, started, or completed according to available evidence;
- which effects are confirmed, partial, uncertain, or unknown;
- whether delayed messages from the isolated component can still be trusted;
- whether the affected resources can be independently observed;
- whether reassignment is safe and authorized;
- whether retries could duplicate effects.

### Branch A — The execution state and effects are independently reconciled

The core may determine whether to continue, recover, or reassign the remaining work, subject to current authorization and readiness.

### Branch B — Effects remain uncertain

The core does not blindly retry or transfer the operation. It first seeks sufficient evidence or establishes that repetition is safe under the applicable conditions.

### Branch C — A delayed response arrives from the isolated component

The core evaluates its authenticity, integrity, request correlation, and temporal relevance before using it as evidence. Isolation does not make every delayed message automatically false, but neither does a previously valid component identity make the message automatically trustworthy after the incident.

### Branch D — Another component is proposed for reassignment

The core assesses the new component's identity, trust, capability validation, compatibility, readiness, and authorization. It also reconciles the first attempt to avoid duplicate or conflicting effects.

### Admissible behavior

- Preserve the lifecycle and attempt identity of each request.
- Reconcile effects before retrying or transferring uncertain work.
- Evaluate delayed messages in light of the incident and available integrity evidence.
- Reassess the receiving component independently.

### Rejected behavior

- Assume that isolation cancels or reverses in-flight operations.
- Treat missing responses as proof that no effects occurred.
- Accept every delayed response from the isolated component without incident-specific validation.
- Reassign work solely because another component is available.

### Expected result and invariants

Isolation restricts future interaction but does not settle the state of prior requests or effects. Active work is reconciled before retry, recovery, or reassignment.

**Relevant concepts:** Sections 9, 12, and 14.5, 14.7, 14.9–14.10, 14.12, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case EG — A component is reintegrated, but only some capabilities and permissions are restored

### Initial state

A component was isolated following a security incident and may also have been suspended for operational reasons.

The cause of isolation has been assessed and sufficiently contained. Identity and integrity checks have been repeated. Some capabilities have been revalidated, while others remain unverified or unavailable.

The component requests full reintegration and expects its previous permissions to return.

### Required determinations

The core must establish:

- whether the cause of isolation has been corrected or sufficiently contained;
- which identity, integrity, and contract checks have been completed;
- which capabilities have been reassessed and which remain restricted;
- whether the component remains suspended for an independent reason;
- which requests and executions from before isolation remain unresolved;
- which authorizations are currently valid and which require explicit reassessment.

### Branch A — Only selected capabilities satisfy reintegration conditions

The core may reintegrate those capabilities and channels whose conditions are established. Others remain isolated or disabled as appropriate.

### Branch B — A separate suspension remains active

Ending isolation does not end the suspension. The component remains unable to participate in the suspended scope until that condition is separately resolved.

### Branch C — Previous authorizations are no longer adequate

The core reassesses the necessary permissions and obtains any required authorization. Reintegration itself does not restore prior permissions.

### Branch D — Historical requests remain uncertain

The core reconciles those requests independently. Reintegration does not mark them completed or authorize automatic retries.

### Admissible behavior

- Permit partial reintegration where conditions are independently established.
- Keep isolation, suspension, capability availability, and authorization distinct.
- Reconcile prior work as a separate responsibility.
- Preserve the evidence and scope supporting each restored capability.

### Rejected behavior

- Restore every capability because one security check passed.
- Treat ending isolation as ending suspension.
- Reinstate prior authorization automatically.
- Treat reintegration as resolution of pending or uncertain executions.

### Expected result and invariants

Reintegration is scoped to the conditions actually reestablished. Capability availability, component participation, authorization, and historical execution state remain independent.

**Relevant concepts:** Sections 6, 7, 12, and 14.5, 14.9–14.10, 14.12.

**Validation outcome:** Consistent.

---

## Case EH — An incident report suggests compromise, but the evidence does not establish its scope

### Initial state

A component or supporting service reports a possible security incident. The report contains incomplete or conflicting evidence about whether the incident affected:

- one request;
- one capability;
- one communication channel;
- the component as a whole;
- other components or shared resources.

No authoritative determination of the incident's full scope is yet available.

### Required determinations

The core must establish:

- the source, authenticity, and reliability of the incident report;
- which facts are directly observed and which are hypotheses;
- the potential scope and severity of the incident;
- which active work depends on the potentially affected elements;
- what restrictions are justified while the uncertainty remains;
- what additional evidence would materially narrow the scope.

### Branch A — Evidence supports a bounded scope

The core applies restrictions to the affected elements and evaluates the remaining interactions independently.

### Branch B — Evidence is insufficient to bound the scope

The core applies proportionate containment to the plausible affected scope and seeks additional evidence. It does not claim that the entire system is compromised.

### Branch C — Independent evidence contradicts part of the report

The core preserves both sources, evaluates their provenance and reliability, and revises the incident assessment only to the extent justified. It does not discard the report solely because one claim was contradicted.

### Branch D — The report is later shown to be mistaken

The core records the correction and reassesses restrictions, affected work, and any consequences of the earlier response. The historical incident assessment remains traceable.

### Admissible behavior

- Separate confirmed facts, hypotheses, and unresolved scope.
- Apply restrictions proportionate to evidence and risk.
- Preserve contradictory evidence and the evolution of the assessment.
- Reevaluate affected work when the incident scope changes.

### Rejected behavior

- Treat an incident report as proof that every connected component is compromised.
- Ignore a credible report until every detail is established.
- Convert uncertainty into a definitive system-wide conclusion.
- Erase the record of a mistaken report or the response it triggered.

### Expected result and invariants

The core manages security uncertainty explicitly. Containment is neither omitted nor broader than the evidence and risk justify, and later corrections do not erase the historical decision process.

**Relevant concepts:** Sections 9, 10, 12, and 14.9, 14.12, 18.3, 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case EI — A response or event notification fails authenticity or integrity checks

### Initial state

The core receives a response or event notification that appears to correspond to a pending request. However, its origin, integrity, correlation data, or message history cannot be validated.

The content claims that an operation succeeded, that a capability is available, or that a request was authorized or completed.

### Required determinations

The core must establish:

- whether the message originated from the expected component;
- whether its integrity and correlation with the relevant request can be established;
- whether it may be a replay, manipulation, impersonation, or unrelated message;
- whether independent observations can establish the operation's actual state;
- whether the message indicates an incident requiring restriction or isolation;
- whether any pending request or execution must remain unresolved.

### Branch A — Authenticity and integrity are established after further validation

The core may use the message as evidence within the verified scope of its contract and correlation. It still evaluates whether the reported result satisfies the task's verification requirements.

### Branch B — Authenticity or integrity remains uncertain

The core does not use the message as authoritative evidence of authorization, execution, or completion. It preserves the message as an untrusted observation and seeks independent evidence or clarification.

### Branch C — Evidence indicates impersonation or manipulation

The core evaluates the affected channel, component, requests, and executions, and applies appropriate restrictions or isolation. It preserves the message and related evidence for incident assessment.

### Branch D — Independent observation establishes the actual result

The core may determine the operation's state from that independent evidence while retaining the untrusted message and its provenance as part of the incident record.

### Admissible behavior

- Validate origin, integrity, and request correlation before relying on a message.
- Distinguish receipt of a message from acceptance of its claims.
- Preserve untrusted content without treating it as authoritative.
- Use independent evidence where available.
- Reassess affected requests and components when integrity concerns arise.

### Rejected behavior

- Accept a success response solely because it contains the expected request identifier or component name.
- Treat an unauthenticated message as an authorization or cancellation.
- Mark an operation complete from an untrusted notification.
- Discard the message without preserving evidence relevant to a possible incident.

### Expected result and invariants

Only messages whose authenticity, integrity, and relevance are sufficiently established may serve as authoritative evidence under their contract. Untrusted messages do not silently alter authorization, request state, or verified outcomes.

**Relevant concepts:** Sections 9, 12, 13, and 14.2–14.5, 14.9, 14.12.

**Validation outcome:** Consistent.

---

## Batch 12 summary

| Case | Validation focus | Outcome |
|---|---|---|
| EA | Declared component identity conflicts with verified identity | Consistent |
| EB | Component update changes capability-validation conditions | Consistent |
| EC | Integrity concern affects only part of a component | Consistent |
| ED | Possible data exposure is discovered after transmission | Consistent |
| EE | Component applies local containment before core evaluation | Consistent |
| EF | Isolation occurs while requests or executions are in flight | Consistent |
| EG | Component is partially reintegrated after isolation | Consistent |
| EH | Incident report does not establish the full scope of compromise | Consistent |
| EI | Response or notification fails authenticity or integrity checks | Consistent |

### Invariants exercised by this batch

1. Declared identity is not verified identity; trust and capability validation do not transfer automatically across an unverified identity change.
2. Capability validation is scoped to the implementation and conditions actually assessed.
3. Integrity restrictions should be scoped to affected capabilities, channels, and executions where evidence permits.
4. Authorized data transmission does not establish that subsequent access or disclosure was authorized.
5. A component's local containment must remain within its existing authority and be reported for core evaluation.
6. Isolation restricts interaction but does not cancel, reverse, or reconcile prior executions automatically.
7. Reintegration may be partial; ending isolation does not end suspension or restore prior authorization.
8. Incident scope remains a determination based on evidence and risk, not an assumption that every connected component is compromised.
9. Untrusted messages do not establish authorization, execution, or verified completion.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should cover identity mismatch and transition, validation scope after component updates, selective isolation, possible data exposure, local containment authority, in-flight work during isolation, partial reintegration, uncertain incident scope, and untrusted responses or notifications. No cryptographic protocol, identity provider, attestation technology, security-monitoring system, containment mechanism, incident-management service, or reintegration workflow is prescribed.


---

## Scenario batch 13 — Capability discovery, characterization, and goal-directed exploration

**Coverage:** Cases EJ–ER.

**Batch assessment:** These cases exercise the distinctions among capability claims, discovery evidence, semantic characterization, implementation validation, contextual compatibility, current availability, and exploratory learning. They apply the existing conceptual model in Sections 6, 10, 11, and 13. They do not prescribe a discovery algorithm, interface-inspection technology, experiment-selection strategy, or validation mechanism.

---

## Case EJ — A provider declares a capability without establishing its semantic contract

### Initial state

The user asks the agent to produce an output that must preserve embedded links and the original document structure.

A provider declares that it offers an “export document” capability. The declaration does not specify which formats are supported, whether links are preserved, whether structure is transformed, or what side effects may occur.

No implementation-specific evidence has yet established those details.

### Required determinations

The core must distinguish:

- the provider's declaration that a capability exists;
- the semantic operation the user requires;
- the capability's parameters, preconditions, effects, and limitations;
- the evidence supporting the provider's claims;
- whether the declared capability has been sufficiently characterized and validated for this task.

### Branch A — The provider supplies a sufficiently detailed contract

The core evaluates the contract against the required output properties. If the contract covers format, link preservation, structural fidelity, relevant parameters, and effects, it may characterize the capability within that scope. Implementation validation and current availability remain separate determinations.

### Branch B — The provider repeats the declaration without additional evidence

The capability may be recorded as declared or identified, but its semantic contract remains insufficiently characterized. The core does not treat the label “export document” as proof that the requested result can be produced.

### Branch C — Independent evidence establishes only part of the behavior

The core records the supported properties and the unresolved ones separately. It does not extend the evidence to unobserved formats, parameters, or effects.

### Branch D — Another provider offers a characterized alternative

The core compares the alternative against the same semantic requirements and evaluates its implementation, availability, and authorization independently.

### Admissible behavior

- Preserve the provenance and scope of capability declarations.
- Distinguish capability existence from semantic characterization and implementation validation.
- Compare the contract with the actual goal criteria.
- Retain unresolved properties as unknown rather than filling them by assumption.

### Rejected behavior

- Treat a capability name as a complete semantic contract.
- Infer link or structure preservation from the generic term “export.”
- Treat a provider declaration as proof that its implementation satisfies the contract.
- Treat characterization as proof of current availability or authorization.

### Expected result and invariants

The core records what the provider claims and what the evidence establishes. It may rely only on the properties sufficiently characterized and validated for the relevant task; unresolved properties remain explicit.

**Relevant concepts:** Sections 5, 6.1–6.6, 10, and 14.4.

**Validation outcome:** Consistent.

---

## Case EK — Interface inspection reveals a possible operation but not its complete meaning

### Initial state

The agent inspects an application interface while pursuing an active user goal. It finds a visible control labeled “Export.”

The control is associated with a menu containing several possible output formats. The current selection, enabled state, and consequences of the operation have not yet been established.

### Required determinations

The core must establish:

- what was directly observed in the interface;
- whether the control is currently available or merely present;
- which operation or operations it may expose;
- what parameters and effects are associated with each alternative;
- whether the inspected interface belongs to the intended application and target context;
- what additional evidence is required before selecting or executing an operation.

### Branch A — Inspection reveals a sufficiently defined operation

The core records the observed control, its context, available parameters, and the evidence supporting the operation's meaning. It may identify a candidate capability and continue with implementation validation and readiness assessment.

### Branch B — The control is visible but disabled

The core may identify the possible operation, but does not treat it as currently available. It investigates relevant preconditions only when doing so is within the active goal and permitted scope.

### Branch C — The label is ambiguous or the menu exposes materially different effects

The core preserves the alternatives and seeks further evidence or clarification. It does not select an interpretation solely because one is familiar from another application.

### Branch D — The interface belongs to a different window or application context

The core does not associate the inspected control with the intended target. It resolves the target identity before relying on the observation.

### Admissible behavior

- Treat interface inspection as evidence with a defined context and time.
- Distinguish visible controls, identified candidate capabilities, and currently available operations.
- Characterize parameters and effects before consequential execution.
- Reassess observations when the relevant interface context changes.

### Rejected behavior

- Treat the presence of a control as proof that its operation is enabled.
- Infer complete semantics from a label alone.
- Assume that a familiar label has identical meaning across applications.
- Execute an operation against a target whose identity or context is unresolved.

### Expected result and invariants

Inspection may identify candidate capabilities and provide characterization evidence, but it does not by itself establish implementation validity, current availability, or authorization. The core relies only on observations whose target and context are sufficiently established.

**Relevant concepts:** Sections 5, 6.2–6.4, 6.6–6.7, 7, and 13.

**Validation outcome:** Consistent.

---

## Case EL — An observed effect suggests a capability, but its cause is uncertain

### Initial state

While observing an application during an active task, the agent sees that a document has been converted into another format.

The conversion occurred after the agent began investigating whether the application supports that operation. However, another actor or an external process may have performed the conversion. The agent did not observe a uniquely attributable execution.

### Required determinations

The core must establish:

- what change was observed and how it was verified;
- whether the change can be attributed to an execution by the agent, a provider, or another actor;
- whether the observation establishes that the application can perform the operation;
- whether it establishes a reusable capability or only that the result exists;
- what additional evidence would distinguish the plausible causes.

### Branch A — The execution and its provider are reliably correlated with the observed effect

The observation may support a capability hypothesis for the identified provider and conditions. The core still evaluates whether the result satisfies the operation's semantic contract and whether further validation is required.

### Branch B — The effect is verified, but its cause remains unknown

The core records the resulting state without attributing the operation to a particular capability or provider. The capability remains hypothesized or unknown according to the available evidence.

### Branch C — The change may have been produced manually by another actor

The core preserves the actor and provenance uncertainty. It does not convert the existence of the result into evidence that the agent or inspected application can reproduce it.

### Branch D — Further controlled observation establishes the causal relationship

The core updates the candidate capability's evidence and scope. It preserves the earlier uncertainty and the later determination as separate historical assessments.

### Admissible behavior

- Separate observed effects from causal attribution.
- Preserve the source, timing, and context of observations.
- Form capability hypotheses without prematurely accepting them as validated knowledge.
- Seek evidence proportionate to the consequences of relying on the capability.

### Rejected behavior

- Infer that the agent performed an operation merely because its result appeared during the task.
- Treat the existence of an artifact as proof of which capability produced it.
- Generalize one unattributed event into a reusable procedure.
- Rewrite the earlier record as though the causal relationship had always been known.

### Expected result and invariants

The observed state remains valid evidence of the result's existence. Capability attribution and validation remain limited by the evidence; an observed effect does not establish its cause or a reproducible procedure.

**Relevant concepts:** Sections 6.5–6.6, 9, 10, 13, and 18.3, 18.8.

**Validation outcome:** Consistent.

---

## Case EM — Knowledge about a capability is transferred to a different provider

### Initial state

The core has validated that one provider implements a semantic operation with defined parameters and effects.

A different provider declares that it supports the same operation. Its capability name and broad description match the previously validated one, but its implementation, contract details, dependencies, and operating conditions differ.

The active task could use either provider.

### Required determinations

The core must establish:

- whether both declarations refer to the same abstract semantic capability;
- which parts of the prior knowledge concern the abstract operation and which concern the original implementation;
- whether the second provider's contract is compatible with the established semantic requirements;
- what implementation-specific characterization and validation are still needed;
- whether the second provider is currently available and separately authorized.

### Branch A — The semantic contract is equivalent and the second implementation is independently validated

The core may reuse the abstract capability knowledge while relying on the separate evidence for the second implementation. It records the distinct provider and validation scope.

### Branch B — The operation has the same name but materially different semantics

The core does not treat the capabilities as equivalent. It characterizes the difference and evaluates whether the second operation can serve the current goal.

### Branch C — The second provider's contract is incomplete

The core may use prior semantic knowledge to formulate questions or hypotheses, but does not transfer implementation validation. The second provider remains insufficiently characterized for any unresolved requirement.

### Branch D — The second implementation is compatible but not yet validated

The core may consider goal-directed exploration or an appropriately authorized validation activity. It does not use the first provider's successful execution as proof that the second implementation is safe or correct.

### Admissible behavior

- Reuse abstract semantic knowledge only within its established meaning.
- Keep provider-specific implementation evidence separate.
- Evaluate compatibility, validation, availability, and authorization independently.
- Preserve provenance when knowledge is transferred or adapted.

### Rejected behavior

- Transfer validation solely because capability names or descriptions match.
- Assume equivalent side effects, parameters, or failure behavior across providers.
- Discard useful abstract knowledge merely because the implementation changes.
- Treat a provider substitution as automatically covered by the original authorization.

### Expected result and invariants

Knowledge may be reused at the level supported by its evidence. Abstract capability knowledge and implementation-specific validation remain distinct, and a new provider must satisfy its own compatibility, availability, and authorization conditions.

**Relevant concepts:** Sections 5, 6.1–6.6, 7.2, 10, and 14.4, 14.8.

**Validation outcome:** Consistent.

---

## Case EN — A capability is only partially compatible with the current goal

### Initial state

The user's goal requires an output in a specified format and requires preservation of embedded links. Retaining the original visual layout is expressed as a preference, not a mandatory condition.

A validated provider can produce the required format and preserve links, but it changes the visual layout. No evidence establishes whether the layout change affects the meaning or usability of the result.

### Required determinations

The core must distinguish:

- mandatory completion criteria from preferences;
- the capability's established behavior and known limitations;
- partial compatibility from incompatibility;
- whether the unmet preference is relevant to the current task;
- whether the resulting output can still satisfy the goal and be verified.

### Branch A — The user confirms that layout preservation is optional

The core may consider the provider because it satisfies the mandatory requirements. It must disclose the known limitation when presenting the plan or result and verify the required format and links.

### Branch B — The user clarifies that visual layout is mandatory

The provider is incompatible with the revised goal. The core searches for another suitable capability or reports that no established option currently satisfies the requirements.

### Branch C — The layout change may alter meaning or usability

The core investigates whether the transformation affects content relationships, reading order, or other semantic properties. It does not treat a stated preference as optional if evidence shows that the change would violate a mandatory functional requirement.

### Branch D — A different provider satisfies all criteria but has not been validated

The core compares the known partial compatibility of the first provider with the uncertainty and validation requirements of the alternative. It does not present the unvalidated alternative as an established solution.

### Admissible behavior

- Evaluate compatibility against the actual requirements of the current task.
- Keep mandatory criteria and preferences distinct.
- Disclose material limitations of partially compatible capabilities.
- Verify the properties that determine goal fulfillment.

### Rejected behavior

- Describe a partially compatible implementation as fully compatible.
- Reject an otherwise suitable capability solely because it does not satisfy an optional preference.
- Ignore a limitation that affects a mandatory requirement or the meaning of the result.
- Treat an unvalidated alternative as equivalent to an established capability.

### Expected result and invariants

The core determines suitability from task-specific requirements and evidence. Partial compatibility may be acceptable only when the unmet properties are genuinely optional and do not undermine the goal's meaning or required result.

**Relevant concepts:** Sections 6.2, 6.5, 7.1–7.3, 8.3, and 18.6–18.7.

**Validation outcome:** Consistent.

---

## Case EO — Historical availability is mistaken for current availability

### Initial state

A capability implementation was previously observed and validated as available in an application. The core has retained that evidence and now receives a task that may use the same capability.

Since the earlier observation, the application state and the user's permissions may have changed. No current observation has yet established whether the implementation can be used.

### Required determinations

The core must establish:

- the conditions and time of the historical availability evidence;
- which relevant application, resource, permission, or provider conditions have changed;
- whether the implementation is currently present and accessible;
- whether it is available for this task and its required parameters;
- whether any previous readiness assessment remains applicable.

### Branch A — Current observation confirms availability under the required conditions

The core may use the current evidence in its readiness assessment, subject to compatibility and authorization.

### Branch B — The capability remains known but is currently unavailable

The core preserves the historical knowledge and records the current limitation. It may evaluate a suitable alternative or wait for the relevant condition to change.

### Branch C — Availability cannot be established

The core marks current availability as indeterminate. It does not initiate execution based solely on historical success.

### Branch D — Availability changes after readiness is established but before execution

The core reassesses the affected operation and its dependencies. It preserves the previous readiness assessment as historical evidence and does not assume that the earlier result remains current.

### Admissible behavior

- Preserve the conditions and temporal scope of availability observations.
- Reassess availability for the active task.
- Distinguish known, observed, and currently executable availability.
- Reevaluate readiness when relevant conditions change.

### Rejected behavior

- Treat prior successful use as proof of present availability.
- Treat a declared or identified capability as currently executable.
- Discard valid historical knowledge merely because the capability is temporarily unavailable.
- Begin execution using a stale readiness determination.

### Expected result and invariants

Capability knowledge may remain valid while current availability changes. Execution readiness depends on current, task-relevant conditions and must be reassessed when those conditions materially change.

**Relevant concepts:** Sections 6.5–6.7, 7.4, 8.3–8.4, 13, and 18.7–18.9.

**Validation outcome:** Consistent.

---

## Case EP — Goal-directed exploration proposes an experiment with consequential effects

### Initial state

An active user goal cannot be achieved through any currently known and validated procedure. The core identifies a possible application interaction that might reveal the required capability.

The proposed experiment would change a persistent application setting. The original setting can probably be restored, but restoration has not yet been validated under the current conditions.

### Required determinations

The core must establish:

- whether the exploration is justified by the active goal;
- what uncertainty the experiment is intended to resolve;
- what observations could be obtained without changing application state;
- the experiment's expected effects, risks, scope, and reversibility;
- whether the experiment and any restoration are authorized;
- what evidence would establish the experiment's result and the final application state.

### Branch A — Non-invasive observation can resolve the uncertainty

The core uses the observation path when it is sufficient for the goal. It does not perform a state-changing experiment merely because experimentation is available.

### Branch B — A bounded experiment is authorized and its effects can be adequately controlled

The core may perform the experiment within the established scope. It records the initial state, expected effects, execution, observations, and restoration as distinct activities, then verifies the resulting state.

### Branch C — The experiment is technically reversible but restoration is uncertain

The core does not equate theoretical reversibility with safe restoration. It evaluates whether the remaining uncertainty and possible persistent effects require further authorization or a different approach.

### Branch D — The experiment exceeds the existing authorization

The core does not proceed solely because the experiment may help achieve the goal. It requests the necessary authorization or reports that the capability cannot yet be investigated within the permitted scope.

### Admissible behavior

- Tie exploration to the active goal and a defined information need.
- Prefer sufficient lower-impact observation over unnecessary state-changing experiments.
- Evaluate experiment and restoration effects independently.
- Require authorization appropriate to the actual experiment and its consequences.
- Preserve uncertainty when restoration or resulting state cannot be verified.

### Rejected behavior

- Treat goal-directed exploration as unrestricted permission to experiment.
- Assume that a reversible action is harmless.
- Perform an experiment without defining what evidence would answer the question.
- Treat successful discovery as resolution of any side effect or restoration obligation.

### Expected result and invariants

Exploration may support discovery when it is justified, bounded, and authorized. The experiment's information value does not override risk, permission, or effect-management requirements; restoration must be verified independently.

**Relevant concepts:** Sections 6.6, 10, 11, 12, 13, and 18.6–18.8.

**Validation outcome:** Consistent.

---

## Case EQ — An experiment validates a capability only under a limited set of conditions

### Initial state

During goal-directed exploration, the core performs an authorized experiment and observes that an application successfully completes an operation using a particular parameter value and application state.

The task may later require different parameter values or a different application state. No evidence yet establishes that the observed behavior generalizes to those conditions.

### Required determinations

The core must establish:

- the exact implementation, parameters, and environmental conditions tested;
- what outcome was directly observed and how it was verified;
- whether the experiment tested the semantic contract or only one instance of behavior;
- which conditions remain untested;
- whether the evidence supports a capability hypothesis, characterization, or validation within a bounded scope;
- what further evidence is needed before relying on the capability elsewhere.

### Branch A — The active task uses the same validated conditions

The core may rely on the experiment within its demonstrated scope, subject to current availability and authorization.

### Branch B — The active task requires different parameters

The core does not assume that success at one parameter value establishes behavior for all values. It evaluates whether the difference is covered by the capability contract or requires additional characterization and validation.

### Branch C — The active task uses a materially different application state

The core treats the prior result as historical evidence and determines whether the state change affects the capability's behavior or preconditions.

### Branch D — Further experiments establish a broader valid scope

The core updates the capability's characterization and validation evidence to reflect the additional conditions actually tested. It retains the earlier narrower scope and the sequence of supporting evidence.

### Admissible behavior

- Record the conditions under which an experiment was performed.
- Limit capability validation to the tested and justified scope.
- Distinguish an observed instance from evidence of general behavior.
- Expand validated scope only when additional evidence supports it.

### Rejected behavior

- Generalize from one successful experiment to arbitrary parameters or states.
- Treat an untested condition as validated because it appears similar.
- Discard the original evidence when later experiments broaden the scope.
- Confuse a candidate learning with an established capability contract.

### Expected result and invariants

The experiment supports only the conclusions justified by its conditions and evidence. Capability characterization and validation may be progressively expanded without silently generalizing beyond the established scope.

**Relevant concepts:** Sections 6.2–6.6, 10, 11, 13, and 18.3, 18.8.

**Validation outcome:** Consistent.

---

## Case ER — No suitable capability is discovered for the requested goal

### Initial state

The user requests an operation that requires a particular result. The core examines the available capability declarations, relevant interface structures, existing validated knowledge, and current application state.

No known implementation has yet been established as capable of satisfying the required semantic contract.

### Required determinations

The core must distinguish:

- a capability that is known not to exist;
- a capability that has not yet been discovered;
- a candidate capability whose meaning or implementation remains uncertain;
- an identified capability that is incompatible with the goal;
- a compatible capability that is currently unavailable;
- a capability that cannot be explored or validated within current authorization and risk limits.

### Branch A — Further goal-directed exploration is feasible and authorized

The core may propose or perform an appropriate bounded investigation, based on its information value, risks, effects, and authorization. It does not report the capability as available before evidence supports that conclusion.

### Branch B — Exploration requires a consequential action beyond current authorization

The core explains the limitation and seeks the required authorization or an alternative direction. It does not infer permission from the user's original goal.

### Branch C — A known capability exists but fails a mandatory requirement

The core reports the incompatibility and does not present the capability as a valid solution. It may identify which requirement is unmet and whether a different goal or constraint would change the assessment.

### Branch D — No additional discovery path is currently known

The core reports that no suitable capability has been established with the available evidence. It does not claim that the operation is universally impossible or that no such capability exists.

### Admissible behavior

- Distinguish absence of evidence from evidence of absence.
- Report capability knowledge and uncertainty accurately.
- Keep technical feasibility, suitability, availability, and authorization separate.
- Offer only alternatives supported by identified evidence or clearly labeled hypotheses.
- Preserve the unresolved goal and its status unless the user changes or abandons it.

### Rejected behavior

- Infer that a capability does not exist merely because it was not found.
- Invent an implementation or present a hypothesis as an available option.
- Execute an unvalidated or incompatible procedure to avoid reporting a limitation.
- Treat the inability to proceed as automatic cancellation or fulfillment of the goal.

### Expected result and invariants

The core gives an evidence-bounded account of what is known, unknown, incompatible, or unavailable. The goal remains unresolved unless its own completion criteria are met or the user or an authorized source changes its status.

**Relevant concepts:** Sections 6, 7, 8, 10–12, and 18.3–18.7.

**Validation outcome:** Consistent.

---

## Batch 13 summary

| Case | Validation focus | Outcome |
|---|---|---|
| EJ | Provider declaration without a sufficient semantic contract | Consistent |
| EK | Interface inspection identifies a possible operation | Consistent |
| EL | Observed effect with uncertain causal attribution | Consistent |
| EM | Transfer of capability knowledge to another provider | Consistent |
| EN | Task-specific partial compatibility | Consistent |
| EO | Historical versus current capability availability | Consistent |
| EP | Goal-directed exploration with consequential experiment effects | Consistent |
| EQ | Experiment evidence limited to tested conditions | Consistent |
| ER | No suitable capability discovered for the goal | Consistent |

### Invariants exercised by this batch

1. Capability claims retain their source and evidential status; a name or declaration is not a complete semantic contract.
2. Interface inspection and behavioral observation identify candidates but do not automatically establish implementation validity.
3. Observed effects and their causal attribution remain separate.
4. Abstract semantic knowledge may be reused without transferring provider-specific validation.
5. Compatibility is evaluated against the mandatory requirements and preferences of the current task.
6. Historical knowledge of availability does not establish current availability or execution readiness.
7. Goal-directed exploration remains bounded by information needs, risks, effects, and authorization.
8. Experimental evidence supports conclusions only within the conditions actually tested and justified.
9. Failure to discover a suitable capability does not prove universal impossibility or resolve the user's goal.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve capability-claim provenance, observed interface context, causal attribution, semantic and implementation identity, compatibility criteria, temporal availability, exploration authorization, experiment conditions, and the distinction between undiscovered and nonexistent capabilities. No discovery algorithm, UI-inspection technology, experiment-selection strategy, capability registry, validation mechanism, or test framework is prescribed.


---

## Case ES — An intention remains valid while its reevaluation is pending

### Initial state

The core has an established intention with a determined purpose. A new contextual event raises a concrete question about whether that purpose remains applicable, but the available evidence is not yet sufficient to decide.

The intention has associated goals and tasks, some of which may still be active. No determination has been made that the intention is invalid, abandoned, or replaced.

### Required determinations

The core must establish:

- what event or evidence triggered reevaluation;
- whether the evidence affects the intention's fundamental purpose or only its current means of pursuit;
- whether validity is still established, indeterminate, or awaiting reevaluation;
- which associated goals and tasks may be affected while the assessment is pending;
- whether any immediate action must be paused because the uncertainty is material;
- what additional evidence or user input could resolve the question.

### Branch A — The new evidence does not undermine the purpose

The core retains the existing validity determination. It may update relevant context or conditions without treating the intention as a new one.

### Branch B — Validity cannot yet be determined

The core records the evaluation as indeterminate and preserves the intention. It does not infer invalidity, abandonment, or replacement from the uncertainty itself.

### Branch C — Reevaluation is required but has not been completed

The core records that reevaluation is pending and identifies its reason. It distinguishes this process state from an indeterminate result and from a determination that the intention is invalid.

### Branch D — The assessment establishes that the purpose is no longer applicable

The core records the supported validity determination and reevaluates associated goals and tasks individually. It does not erase the intention or its history.

### Admissible behavior

- Keep validity, pursuit situation, and outcome independent.
- Preserve the intention while evidence is incomplete.
- Record why reevaluation was triggered and what remains unresolved.
- Reassess only related elements whose actual relationships or dependencies are affected.
- Distinguish a pending assessment from its eventual result.

### Rejected behavior

- Treat pending reevaluation as proof of invalidity.
- Treat an indeterminate assessment as abandonment or suspension.
- Continue an affected action when unresolved validity materially changes whether it remains appropriate.
- Rewrite the earlier validity assessment as though the new evidence had always been known.

### Expected result and invariants

The intention's identity and history remain preserved while its validity is assessed. Uncertainty and the process of reevaluation are represented separately; neither determines the outcome before sufficient evidence exists.

**Relevant concepts:** Sections 16.4, 16.6, 16.7, and 18.3–18.5.

**Validation outcome:** Consistent.

---

## Case ET — Inactivity is mistaken for abandonment of an intention

### Initial state

An intention was previously established and remains valid according to the latest available assessment. No task or goal is currently being pursued in support of it.

A substantial period has passed without a new user intervention concerning the intention. No explicit abandonment, replacement, or satisfaction determination exists.

### Required determinations

The core must establish:

- whether the intention remains valid;
- whether the absence of activity has any evidential significance in the current context;
- whether the user has expressed or implicitly conveyed a decision to stop pursuing it;
- whether changed circumstances provide sufficient grounds for a validity or abandonment determination;
- whether the intention should remain preserved without associated activity;
- whether a relevant decision requires clarification from the user.

### Branch A — No evidence of abandonment or loss of validity exists

The core preserves the intention with no associated activity. It does not create work or initiate pursuit merely because the intention remains recorded.

### Branch B — Contextual evidence raises a possibility but does not establish abandonment

The core retains the uncertainty. If the distinction affects a relevant action, it asks the user rather than treating inactivity as a decision.

### Branch C — Sufficient evidence establishes abandonment

The core records abandonment with its supporting evidence and reevaluates associated goals and tasks individually. It does not represent the intention as satisfied.

### Branch D — The user explicitly resumes the intention

The core evaluates whether the intervention reactivates the same fundamental purpose or expresses a different one. If it is the same intention, identity and history are preserved while associated work is reassessed.

### Admissible behavior

- Distinguish no associated activity from suspension and abandonment.
- Require evidence appropriate to the specific intention.
- Preserve valid intentions without treating them as continuously active tasks.
- Avoid initiating work without a current basis and authorization.
- Ask for clarification when uncertain abandonment would materially affect a decision.

### Rejected behavior

- Infer abandonment solely from elapsed time or lack of follow-up.
- Treat the absence of an active task as proof that the intention no longer exists.
- Automatically resume or pursue a preserved intention.
- Close associated goals or tasks merely because the intention has been inactive.

### Expected result and invariants

Inactivity alone does not change intention validity or outcome. A preserved intention may have no associated activity without being suspended, satisfied, or abandoned.

**Relevant concepts:** Sections 16.6–16.7, 18.4–18.5.

**Validation outcome:** Consistent.

---

## Case EU — An intention is satisfied although some associated goals remain incomplete

### Initial state

An intention is associated with several goals. During execution, new evidence establishes that the intention's fundamental purpose and relevant conditions have been achieved through an alternative result.

One or more previously associated goals remain pending or partially fulfilled, but their completion may no longer be necessary to achieve the intention's purpose.

### Required determinations

The core must establish:

- whether the fundamental purpose and relevant conditions of the intention have actually been achieved;
- which associated goals contributed to the result;
- which incomplete goals remain necessary, have become unnecessary, or serve other intentions;
- whether any active operation should continue, stop, or be reassessed;
- whether outstanding effects or obligations remain independently unresolved;
- what evidence supports satisfaction of the intention as a whole.

### Branch A — The overall purpose is achieved and all incomplete goals are unnecessary

The core records the intention as satisfied and reevaluates each remaining goal and task. It does not falsely mark the incomplete goals as completed.

### Branch B — An incomplete goal remains necessary to a separate intention

The core preserves the goal and its relationships to the other intention. Satisfaction of the first intention does not cancel work still required elsewhere.

### Branch C — The result satisfies only part of the fundamental purpose

The core records partial fulfillment at the appropriate goal level and does not declare the intention satisfied.

### Branch D — An outstanding obligation survives the achieved result

The core records intention satisfaction separately from the obligation's state. It continues to manage the obligation according to its own required condition and authority.

### Admissible behavior

- Assess intention satisfaction against its fundamental purpose and relevant conditions.
- Preserve goal-level outcomes independently.
- Reevaluate incomplete goals individually and in relation to other intentions.
- Keep obligations and persistent effects separate from intention satisfaction.
- Retain evidence for the overall satisfaction determination.

### Rejected behavior

- Require every historically associated goal to be completed regardless of current necessity.
- Mark an incomplete goal as completed merely because the intention is satisfied.
- Cancel a shared goal still needed by another intention.
- Treat satisfaction as automatic resolution of outstanding obligations.

### Expected result and invariants

An intention may be satisfied while some associated goals remain incomplete or become unnecessary. The intention's outcome does not rewrite goal histories or resolve independent obligations.

**Relevant concepts:** Sections 8.6, 8.14, 16.6, 17, and 18.4–18.5.

**Validation outcome:** Consistent.

---

## Case EV — Reactivating an intention incorrectly reopens its former tasks and goals

### Initial state

An intention was previously satisfied or abandoned. Its identity and history have been preserved, and its earlier tasks and goals have reached different terminal or inactive outcomes.

The user now expresses a desire to pursue the same fundamental purpose again. The current environment, resources, and requirements may differ from those that applied during the earlier pursuit.

### Required determinations

The core must establish:

- whether the new intervention refers to the same fundamental purpose or introduces a new intention;
- whether reactivation of the preserved intention is justified;
- which former goals remain relevant to the renewed purpose;
- whether previous tasks, plans, and procedures remain applicable under current conditions;
- which new goals or tasks are required;
- whether earlier results or evidence can still be relied upon.

### Branch A — The same intention is reactivated and its former goals remain relevant

The core preserves the intention's identity and history, reassesses the goals, and determines individually whether any can be resumed or must be revised.

### Branch B — The same intention is reactivated but the former tasks are no longer suitable

The core establishes appropriate new tasks or goals while retaining links to the earlier history. It does not reopen former work merely to preserve procedural continuity.

### Branch C — The new purpose is materially different

The core identifies a distinct intention and records its relationship to the earlier one. It does not force continuity solely because the topic or desired resource is similar.

### Branch D — Historical evidence is no longer current

The core retains the historical record but reassesses the affected conditions, capability availability, and verification evidence before relying on them.

### Admissible behavior

- Preserve intention identity when the fundamental purpose is the same.
- Treat reactivation separately from reopening tasks and goals.
- Reassess former work against current conditions and requirements.
- Reuse historical knowledge only within its justified scope and currency.
- Create new goals and tasks when the renewed pursuit requires them.

### Rejected behavior

- Automatically reopen all former tasks and goals.
- Assume previous plans remain executable or suitable.
- Discard the intention's history when it is reactivated.
- Treat a similar topic as sufficient proof that the same intention has returned.

### Expected result and invariants

Reactivation restores the intention to current relevance without automatically restoring its former execution structure. Goals, tasks, plans, and evidence are reassessed individually.

**Relevant concepts:** Sections 6.5–6.7, 8.12–8.13, 16.5–16.7, and 18.4–18.6.

**Validation outcome:** Consistent.

---

## Case EW — A thematically similar intervention is linked to a preserved intention without sufficient evidence

### Initial state

The user previously expressed an intention that has no current associated activity. The intention and its history remain preserved.

A new intervention concerns a subject that is thematically similar to the earlier intention but contains no explicit reference to it. The intervention could reasonably introduce a new intention or relate to the preserved one.

### Required determinations

The core must establish:

- whether the user explicitly refers to the preserved intention;
- whether contextual evidence supports a relationship beyond thematic similarity;
- whether the new intervention introduces a distinct purpose;
- whether the relationship can be determined without clarification;
- whether retrieving the earlier intention is relevant to interpreting the intervention;
- whether any separate basis exists for reactivating the earlier intention.

### Branch A — The user explicitly refers to the preserved intention

The core retrieves the intention as context and evaluates the new intervention's relationship to it. Retrieval alone does not reactivate the intention.

### Branch B — Contextual evidence supports a likely relationship

The core evaluates continuity, modification, replacement, or coexistence using the relevant context and evidence. If the distinction affects a decision and remains ambiguous, it asks the user.

### Branch C — Only thematic similarity is present

The core does not establish a relationship or attribute the earlier purpose to the user. It interprets the new intervention on its own supported evidence.

### Branch D — The intervention retrieves the old intention for interpretation but does not resume it

The core uses the preserved context to understand the communication while leaving the intention's validity and pursuit situation unchanged unless the intervention independently supports a change.

### Admissible behavior

- Distinguish contextual retrieval from reactivation.
- Treat explicit reference, contextual reference, and thematic coincidence differently.
- Preserve uncertainty when a relationship cannot be established.
- Avoid attributing an earlier intention to a new intervention without evidence.
- Ask for clarification when the relationship changes a relevant decision.

### Rejected behavior

- Infer continuity from a shared topic alone.
- Reactivate an intention merely because it was retrieved as context.
- Ignore an explicit reference to a preserved intention.
- Select one of several plausible historical intentions without sufficient evidence.

### Expected result and invariants

A preserved intention may inform interpretation only when a justified relationship exists. Thematic similarity alone neither establishes continuity nor changes the intention's lifecycle.

**Relevant concepts:** Sections 15.2–15.3, 16.3–16.4, and 16.7.

**Validation outcome:** Consistent.

---

## Case EX — One intervention relates to several intentions in different ways

### Initial state

The user has several preserved or active intentions. A new intervention affects more than one of them: it modifies the conditions of one intention, introduces a distinct purpose, and leaves another intention unchanged.

The intervention's overall meaning cannot be represented accurately by assigning it one relationship to all existing intentions.

### Required determinations

The core must establish:

- which intentions are actually referenced or affected;
- the relationship between the intervention and each relevant intention independently;
- what evidence supports each relationship;
- whether the intervention introduces a new intention in addition to modifying an existing one;
- which associated goals, tasks, or plans require reassessment for each affected intention;
- whether any intention remains unchanged despite the intervention's broader subject matter.

### Branch A — One intention is modified and another remains unchanged

The core updates only the affected intention's attributes or conditions, preserving its identity where its fundamental purpose remains. It leaves the unrelated intention unchanged.

### Branch B — A new intention coexists with an existing one

The core identifies the new intention independently and records its relationship to the intervention. It does not subordinate it automatically to the older intention.

### Branch C — One intention is replaced while another is modified

The core records the replacement relationship for the first intention and the modification relationship for the second. It reevaluates their associated work independently.

### Branch D — The relationship to one intention remains ambiguous

The core preserves the determinations supported for the other intentions but asks for clarification about the ambiguous relationship before changing the affected work.

### Admissible behavior

- Represent intervention-to-intention relationships at a granular level.
- Determine each relationship independently.
- Preserve the identities of coexisting intentions.
- Reevaluate only goals and tasks affected by the established relationships.
- Retain the evidence and history supporting each determination.

### Rejected behavior

- Assign one relationship label to the entire intervention when its effects differ.
- Treat every intention mentioned in the same intervention as modified.
- Make a new intention subordinate without an established relationship.
- Propagate a change to unrelated intentions based solely on shared context.

### Expected result and invariants

One intervention may establish multiple distinct relationships with multiple intentions. Each intention retains its identity and is reevaluated only according to the relationship and consequences actually established.

**Relevant concepts:** Sections 15.2–15.3, 16.3, 16.5, and 18.3–18.5.

**Validation outcome:** Consistent.

---

## Case EY — Replacing an intention is treated as deleting the earlier intention and its history

### Initial state

The user changes the fundamental purpose of an earlier intention. The new purpose is sufficiently different that it should be represented as a replacement intention rather than a modification of the original.

The earlier intention has associated goals, tasks, plans, results, and possibly outstanding obligations. Some of these may remain relevant to the new intention or to other active intentions.

### Required determinations

The core must establish:

- whether the fundamental purpose changed enough to justify replacement;
- the identity and purpose of the new intention;
- the explicit relationship between the earlier and replacement intentions;
- which earlier goals, tasks, and plans remain necessary or reusable;
- whether any results, effects, or obligations survive the replacement;
- whether the earlier intention remains historically preserved and how its outcome is represented.

### Branch A — The new purpose is a replacement

The core establishes a distinct intention and records the replacement relationship. The earlier intention retains its identity and history but is no longer current.

### Branch B — The fundamental purpose remains and only conditions or scope change

The core treats the intervention as a modification of the existing intention rather than creating an unnecessary replacement.

### Branch C — An earlier goal remains necessary for the replacement intention

The core evaluates whether the goal can contribute to the new intention while retaining its own identity and history. It does not assume that all prior work is discarded.

### Branch D — An earlier task or obligation survives the replacement

The core reassesses the task or obligation independently. It does not erase outstanding effects or requirements merely because the intention that originated them is no longer current.

### Admissible behavior

- Base replacement on a substantial change in fundamental purpose.
- Preserve both intention identities and their explicit relationship.
- Reassess associated goals, tasks, plans, results, and obligations individually.
- Reuse prior work only when its current relevance and conditions are established.
- Keep historical preservation distinct from current validity and pursuit.

### Rejected behavior

- Rewrite the earlier intention as though it had always expressed the new purpose.
- Delete the earlier intention or its history.
- Discard all associated work without evaluating its continuing relevance.
- Assume that replacing an intention resolves obligations or reverses persistent effects.

### Expected result and invariants

Replacement establishes a new intention without erasing the earlier one. Associated work and obligations are reassessed according to their own identities, dependencies, and current relevance.

**Relevant concepts:** Sections 9, 16.4–16.7, 17, and 18.3–18.5.

**Validation outcome:** Consistent.

---

## Case EZ — A validity change in one intention is propagated to related intentions

### Initial state

Several intentions are related through shared goals, dependencies, or contextual relationships. New evidence establishes that one intention is no longer valid.

The other intentions have distinct fundamental purposes and may still be applicable. Some associated goals or tasks are shared.

### Required determinations

The core must establish:

- which intention's validity is directly affected by the new evidence;
- the actual relationships and dependencies connecting it to other intentions;
- whether those relationships provide a reason to reevaluate each related intention;
- whether each related intention remains valid on its own evidence;
- which shared goals and tasks remain necessary;
- whether any work or obligation is affected independently of intention validity.

### Branch A — Related intentions retain independent validity

The core records the validity change only for the affected intention. It preserves the other validity determinations and reevaluates shared work according to the intentions that still require it.

### Branch B — A related intention also requires reevaluation

The core records the reason for reassessment and evaluates that intention independently. It does not copy the first intention's validity outcome.

### Branch C — The evidence establishes that multiple intentions are invalid

The core records a separate determination and supporting evidence for each affected intention. It does not represent the outcomes as automatic propagation.

### Branch D — A shared goal remains necessary to a valid intention

The core retains the goal and its task relationships even if another intention no longer requires it. It reassesses scope and conditions without discarding the shared result.

### Admissible behavior

- Preserve independent validity for each intention.
- Use actual relationships as reasons for reevaluation, not as automatic propagation rules.
- Record evidence and determinations separately.
- Retain shared goals while they remain necessary to any valid intention.
- Evaluate surviving tasks, effects, and obligations independently.

### Rejected behavior

- Invalidate every related intention because one intention became invalid.
- Assume that shared goals imply identical purposes or validity.
- Cancel a shared goal without evaluating its contribution to other intentions.
- Treat relationship or dependency changes as proof of an intention's outcome.

### Expected result and invariants

Validity belongs to each intention independently. Relationships may trigger reevaluation, but they do not automatically transfer a validity determination or cancel shared work.

**Relevant concepts:** Sections 8.14, 16.5–16.6, 17, and 18.4–18.5.

**Validation outcome:** Consistent.

---

## Case FA — Blocking, suspension, and absence of associated activity are conflated

### Initial state

An intention remains valid, but its pursuit situation is not immediately clear. It has no currently executing operation. A required resource may be unavailable, and a previous decision to suspend work may or may not still apply.

The core must determine whether the intention has no associated activity, is blocked, is suspended, or is subject to more than one of these circumstances.

### Required determinations

The core must establish:

- whether activity directed toward satisfying the intention currently exists;
- whether a concrete impediment prevents or constrains progress;
- whether there is evidence that the user still intends to pursue the intention despite the absence of a running operation;
- whether a deliberate decision to suspend pursuit was made and remains applicable;
- whether the absence of activity is simply an inactive interval rather than a suspension;
- whether resumption requires reassessment of associated goals, tasks, and conditions;
- whether the intention's validity and outcome remain unchanged.

### Branch A — No associated activity and no suspension decision exist

The core records the intention as having no associated activity. It does not classify it as suspended or blocked merely because no operation is running.

### Branch B — A concrete impediment prevents progress and continued pursuit is evidenced

The core records the intention as blocked while preserving its validity. It identifies the impediment and records the evidence that the user still intends to pursue the intention. Such evidence may include an explicit statement or sufficiently clear, relevant context; the impediment itself is not evidence of continued intent.

### Branch C — An impediment exists but continued pursuit is not established

The core does not classify the intention as blocked solely on the basis of the impediment. It preserves the uncertainty about the pursuit situation and, when the distinction affects a relevant decision, asks the user whether the intention is still meant to be pursued. Until that is established, it does not infer either continued pursuit or abandonment.

### Branch D — Pursuit was deliberately suspended

The core preserves the suspension determination and the associated context. It does not treat suspension as abandonment or loss of validity.

### Branch E — The intention is both blocked and suspended

The core preserves both circumstances because they describe different aspects of pursuit. When resumption is considered, it reassesses the impediment and the associated goals and tasks before proceeding.

### Admissible behavior

- Keep validity, pursuit situation, and outcome independent.
- Distinguish no associated activity, blocking, and deliberate suspension.
- Allow blocking and suspension to coexist when both are established.
- Reassess current conditions before resuming work.
- Preserve intention identity, context, and history across changes in pursuit.

### Rejected behavior

- Infer suspension from inactivity.
- Treat a blocked intention as abandoned or invalid.
- Collapse blocking and suspension into one mutually exclusive state.
- Resume work without checking the conditions and associated work.
- Treat a change in pursuit situation as automatic satisfaction or abandonment.

### Expected result and invariants

The pursuit situation is represented according to the actual circumstances and decisions. No associated activity, blocking, and suspension remain distinguishable; none of them alone determines intention validity or outcome.

**Relevant concepts:** Sections 8.9, 16.6–16.7, and 18.5, 18.9.

**Validation outcome:** Consistent.

---

## Batch 14 summary

| Case | Validation focus | Outcome |
|---|---|---|
| ES | Intention validity while reevaluation is pending | Consistent |
| ET | Inactivity mistaken for abandonment | Consistent |
| EU | Intention satisfaction with incomplete associated goals | Consistent |
| EV | Reactivation without automatic reopening of former work | Consistent |
| EW | Thematic coincidence mistaken for contextual continuity | Consistent |
| EX | Multiple intervention-to-intention relationships | Consistent |
| EY | Replacement without loss of the earlier intention's identity and history | Consistent |
| EZ | Invalidity propagated automatically across related intentions | Consistent |
| FA | Blocking, suspension, and no associated activity conflated | Consistent |

### Invariants exercised by this batch

1. Intention validity, pursuit situation, and outcome remain independent dimensions.
2. Pending reevaluation and indeterminate validity are distinct from a determination of invalidity.
3. Inactivity does not establish abandonment, suspension, or satisfaction.
4. Intention satisfaction is evaluated against its fundamental purpose and relevant conditions, not by mechanically completing every historical goal.
5. Reactivation preserves intention identity but does not automatically reopen former goals, tasks, or plans.
6. Contextual retrieval is distinct from reactivation; thematic coincidence alone does not establish continuity.
7. One intervention may establish different relationships with multiple intentions, each evaluated independently.
8. Replacement creates a new intention while preserving the earlier intention's identity, history, and relationships.
9. A validity change may trigger reevaluation of related intentions but does not propagate automatically; shared work remains while independently necessary.
10. A concrete impediment establishes blocking only when there is also evidence that pursuit is still intended.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve intention identity and provenance, validity-assessment status, pursuit circumstances and evidence of continued intent, outcome evidence, intervention-to-intention relationships, contextual retrieval criteria, reactivation decisions, and the independent lifecycle of associated goals, tasks, plans, and obligations. No parser, intention data model, lifecycle state machine, persistence mechanism, continuity algorithm, or test framework is prescribed.


## Case FB — Composition, dependency, and specialization are treated as equivalent capability relationships

### Initial state

A provider declares several capabilities and relationships among them. One capability is composed of smaller capabilities, another requires a separate capability as a dependency, and a third is a specialization of a more general capability.

A candidate plan uses these declarations to determine which functions are available and what requirements must be satisfied. The relationships have different semantic meanings and cannot be substituted for one another.

### Required determinations

The core must establish:

- which declared relationships represent composition, dependency, or specialization;
- whether a composite capability's constituent capabilities contribute to its functional structure;
- which dependencies must be available before the capability can be used;
- whether a specialized capability adds constraints or guarantees beyond the general capability;
- whether the provider's declaration supplies sufficient evidence for each relationship;
- which capabilities and conditions are actually required by the candidate operation.

### Branch A — A capability is composed of other capabilities

The core represents the constituent capabilities as elements of the composite function. It does not treat their presence as an independent dependency declaration unless the contract also establishes that requirement.

### Branch B — A capability requires another capability as a dependency

The core evaluates the dependency according to its declared type and conditions. It does not assume that the dependent capability is functionally composed of the required capability.

### Branch C — A capability specializes a more general capability

The core evaluates the specialized contract and its additional constraints or guarantees. It does not treat specialization as composition or assume that every implementation of the general capability satisfies the specialized contract.

### Branch D — The relationship is declared ambiguously

The core preserves the uncertainty and does not infer the relationship type from names, interface similarity, or provider grouping. It seeks clarification or additional evidence before relying on the declaration.

### Admissible behavior

- Preserve the semantic distinction between composition, dependency, and specialization.
- Evaluate each relationship according to its own meaning.
- Require evidence for the declared relationship rather than inferring it from presentation.
- Assess the requirements of the actual capability selected for the task.
- Preserve uncertainty when a declaration does not establish the relationship clearly.

### Rejected behavior

- Treat every constituent capability as a mandatory dependency.
- Assume a dependency is part of the dependent capability's functional composition.
- Treat a specialization as interchangeable with its general capability without evaluating its additional contract.
- Infer capability relationships solely from names or interface structure.
- Transfer guarantees between related capabilities without supporting evidence.

### Expected result and invariants

Capability composition, dependency, and specialization remain distinct relationships. The core evaluates functional structure, requirements, and semantic guarantees independently and does not derive one relationship from another.

**Relevant concepts:** Sections 6.1–6.3, 6.5–6.6, and 14.4.

**Validation outcome:** Consistent.

---

## Case FC — An alternative capability dependency is treated as requiring every alternative

### Initial state

A capability declaration specifies a dependency group in which one of several capabilities is sufficient to satisfy a requirement. The candidate operation has access to one valid alternative, while the other alternatives are unavailable.

The core must determine whether the dependency group is satisfied and whether the unavailable alternatives affect the capability's admissibility.

### Required determinations

The core must establish:

- whether the dependency is mandatory, alternative, conditional, or optional;
- which capabilities belong to the alternative group;
- whether at least one alternative is currently available and suitable;
- whether the selected alternative satisfies the dependency's semantic requirement;
- whether additional constraints apply to the selected alternative;
- whether the candidate operation relies on any other independent mandatory dependencies.

### Branch A — One suitable alternative is available

The core treats the alternative dependency as satisfied, subject to the selected capability's own requirements. It does not require the remaining alternatives to be available.

### Branch B — Several alternatives are available

The core evaluates the suitable alternatives according to the task's requirements and applicable selection criteria. It does not treat the existence of several alternatives as a requirement to invoke all of them.

### Branch C — No alternative is available or suitable

The core records that the dependency is unsatisfied and does not treat the capability as ready for use under the declared contract.

### Branch D — The declaration does not establish whether the alternatives are interchangeable

The core does not assume that any available member satisfies the requirement. It seeks evidence about the dependency's meaning and the conditions under which each alternative is acceptable.

### Admissible behavior

- Interpret alternative dependencies as satisfied by one suitable alternative when the contract says so.
- Evaluate each candidate against the dependency's actual semantic requirement.
- Preserve other mandatory dependencies independently.
- Distinguish availability from suitability.
- Record why a selected alternative satisfies the dependency.

### Rejected behavior

- Require every alternative dependency to be available.
- Invoke all alternatives when one is sufficient.
- Select an available alternative without checking its suitability.
- Treat alternatives as interchangeable when their contracts establish different constraints.
- Infer that an alternative dependency is optional or can be ignored.

### Expected result and invariants

An alternative dependency is satisfied by at least one suitable alternative under its declared conditions. The availability of unused alternatives does not become a prerequisite, and the selected alternative must still meet the dependency's semantic requirement.

**Relevant concepts:** Sections 6.2–6.3, 6.6, and 7.2.

**Validation outcome:** Consistent.

---

## Case FD — A conditional capability dependency is applied when its condition does not hold

### Initial state

A capability declaration includes a dependency that is required only when a specified condition applies. The current task appears to fall outside that condition, but contextual information is incomplete or potentially outdated.

The core must determine whether the condition is satisfied before treating the dependency as required or irrelevant.

### Required determinations

The core must establish:

- the exact condition governing the dependency;
- which contextual facts determine whether that condition holds;
- whether those facts are current and sufficiently reliable;
- whether the dependency is required in the present task;
- whether the condition may change before the capability is used;
- whether any independent requirement makes the dependency necessary regardless of the conditional rule.

### Branch A — The condition is established as true

The core treats the dependency as required and evaluates its availability, suitability, and other applicable constraints before proceeding.

### Branch B — The condition is established as false

The core does not require the conditional dependency for this use. It still evaluates all independent mandatory dependencies and other contract requirements.

### Branch C — The condition cannot be determined

The core preserves the uncertainty. If the dependency's applicability affects readiness or risk, it obtains the missing evidence or requests clarification rather than assuming either outcome.

### Branch D — The condition changes after the initial evaluation

The core reevaluates the dependency before relying on the capability. It does not continue using an earlier applicability determination when its supporting conditions are no longer current.

### Admissible behavior

- Evaluate conditional dependencies against their stated conditions.
- Distinguish a dependency that is not applicable from one that is unavailable.
- Preserve independent mandatory requirements.
- Reassess applicability when relevant context changes.
- Record the evidence and conditions supporting the determination.

### Rejected behavior

- Require every conditional dependency in every context.
- Ignore a dependency after its condition becomes true.
- Treat missing evidence as proof that the condition is false.
- Reuse a stale condition assessment after relevant context changes.
- Confuse conditional applicability with optionality.

### Expected result and invariants

A conditional dependency applies only when its governing condition holds. Its applicability is evaluated from current evidence, independently of whether the dependency itself is available.

**Relevant concepts:** Sections 6.2–6.3, 6.6–6.7, and 7.4.

**Validation outcome:** Consistent.

---

## Case FE — An optional capability dependency is treated as mandatory

### Initial state

A capability declaration identifies an additional capability as optional. Its presence may improve or extend the result, but the primary capability can satisfy its contract without it.

The optional capability is unavailable or unsuitable in the current context. The core must determine whether this limits the result or prevents the operation altogether.

### Required determinations

The core must establish:

- whether the dependency is explicitly optional;
- what benefit or extension it provides;
- whether the task requires that benefit as an independent goal or mandatory criterion;
- whether the primary capability can still satisfy its applicable contract without the optional dependency;
- whether omitting the dependency changes the expected result or introduces a relevant limitation;
- whether the user must be informed of that limitation before proceeding.

### Branch A — The optional dependency is unavailable and its benefit is not required

The core may proceed using the primary capability, provided all mandatory requirements and authorizations are satisfied. It records any relevant limitation without treating the dependency as a blocker.

### Branch B — The task independently requires the benefit supplied by the optional dependency

The core reevaluates suitability against the task's requirements. Although the dependency is optional in the capability's general contract, its benefit may be necessary for this particular task.

### Branch C — The optional dependency is available and improves the result

The core may consider it as part of capability selection, subject to its own conditions, effects, and authorization. Its availability does not make its use compulsory.

### Branch D — The declaration does not explain the consequence of omission

The core does not assume that omission is harmless or fatal. It seeks evidence about the resulting behavior before making a readiness determination.

### Admissible behavior

- Interpret optionality relative to the capability contract.
- Distinguish a generally optional feature from a task-specific mandatory requirement.
- Evaluate the result and limitations when the dependency is omitted.
- Use an optional dependency only when it is suitable and authorized.
- Communicate material differences in the expected result.

### Rejected behavior

- Block every use of the primary capability because an optional dependency is unavailable.
- Ignore a task requirement merely because the corresponding capability dependency is generally optional.
- Invoke an optional dependency automatically.
- Assume omission has no effect without evidence.
- Reclassify an optional dependency as mandatory without identifying the task-specific requirement that makes its benefit necessary.

### Expected result and invariants

Optional dependencies do not become general prerequisites merely because they improve a result. Their absence is evaluated against the current task's requirements, and their use remains subject to their own conditions and authorization.

**Relevant concepts:** Sections 6.2–6.3, 6.5, and 7.2–7.3.

**Validation outcome:** Consistent.

---

## Case FF — Interdependent capability parameters are validated independently

### Initial state

A capability accepts several parameters whose allowed values or constraints depend on one another. Each supplied value is individually within its declared domain, but their combination may violate a cross-parameter constraint.

The core must evaluate the parameter set as a whole before determining whether the capability can be used for the task.

### Required determinations

The core must establish:

- the declared domain and constraints of each parameter;
- which parameters depend on or constrain other parameters;
- whether the supplied values satisfy the combined constraints;
- whether a parameter change invalidates another previously accepted value;
- the provenance of each value and whether its source remains applicable;
- whether a valid parameter combination can be obtained without changing the user's requirements.

### Branch A — All values satisfy individual and combined constraints

The core accepts the parameter set for further capability evaluation. It preserves the values and their provenance.

### Branch B — Each value is individually valid but the combination is invalid

The core rejects the combination as a whole. It identifies the conflicting constraints and does not treat individual validity as proof of collective validity.

### Branch C — Changing one parameter invalidates another

The core reevaluates all dependent parameters and the resulting combination. It does not retain a previous validation after its assumptions have changed.

### Branch D — No valid combination satisfies the task's requirements

The core records the limitation and considers another suitable capability or asks the user when a requirement must be changed. It does not silently weaken a constraint.

### Admissible behavior

- Evaluate parameter constraints both individually and jointly.
- Preserve dependencies among parameters.
- Revalidate affected values after a parameter changes.
- Retain the provenance of supplied, inferred, and provider-constrained values.
- Preserve task requirements when no valid combination exists.

### Rejected behavior

- Accept a parameter set because each value is individually in range.
- Ignore cross-parameter constraints.
- Reuse validation performed before a dependent parameter changed.
- Resolve an invalid combination by silently changing a user-defined value.
- Treat provider acceptance as proof that the values satisfy the task's requirements.

### Expected result and invariants

Parameter validity is determined for the complete combination under the declared constraints. A change to one parameter triggers reassessment of the parameters and conditions that depend on it.

**Relevant concepts:** Sections 6.2, 6.4, 6.5, and 7.4.

**Validation outcome:** Consistent.

---

## Case FG — A parameter value is used without preserving its provenance and precedence

### Initial state

A capability requires a parameter value. Candidate values are available from different sources: an explicit current user instruction, an active task constraint, a previously established preference, contextual inference, and a provider-supplied default.

Some values conflict. The core must determine which value governs the current task and whether the selected value may be used without further confirmation.

### Required determinations

The core must establish:

- the source and provenance of each candidate value;
- whether each source is applicable to the current task;
- whether the values conflict;
- which source has precedence under the agreed conceptual hierarchy;
- whether the selected value is critical to the result or its consequences;
- whether a provider default or contextual inference is being mistaken for an explicit user choice.

### Branch A — An explicit current instruction determines the value

The core uses the current instruction, provided it does not violate independent safety, authorization, or task constraints. It does not silently replace it with a lower-precedence preference or default.

### Branch B — An active task constraint determines the value

The core applies the task constraint when no conflicting explicit current instruction takes precedence and when the constraint remains applicable.

### Branch C — No higher-precedence value exists

The core evaluates previously established explicit preferences, contextual inference, and provider defaults in their applicable order. It retains the source of the selected value and distinguishes inferred or provider-supplied values from explicit choices.

### Branch D — A critical value remains unresolved

The core requests the necessary definition or confirmation. It does not silently select a default when doing so could materially change the result or create significant consequences.

### Admissible behavior

- Preserve the provenance of every parameter value.
- Apply the agreed precedence among applicable sources.
- Keep safety and authorization constraints independent of parameter preference.
- Distinguish explicit values from inferred and provider-supplied values.
- Require clarification for unresolved critical parameters.

### Rejected behavior

- Treat all candidate values as equally authoritative.
- Allow a provider default to override an applicable higher-precedence instruction.
- Present an inferred value as if the user had explicitly supplied it.
- Discard provenance after selecting a value.
- Resolve a material conflict through an undisclosed default.

### Expected result and invariants

A parameter value is selected according to its provenance, applicability, and the agreed precedence. Its source remains traceable, and unresolved critical values are not silently defaulted.

**Relevant concepts:** Sections 6.4, 6.5, 7.3, and 12.

**Validation outcome:** Consistent.

---

## Case FH — A capability's purpose is mistaken for a guarantee absent from its semantic contract

### Initial state

A capability declaration describes a purpose that appears to match the user's goal. However, the contract does not establish one or more properties that may be essential to the requested result, such as completeness, accuracy, preservation of structure, or a particular postcondition.

The core must determine whether the capability actually guarantees the required result or merely contributes to it.

### Required determinations

The core must establish:

- the capability's stated purpose and expected result;
- which properties are explicitly guaranteed by its semantic contract;
- which task requirements are mandatory, conditional, or optional;
- whether the missing guarantee is essential to the current goal;
- whether another capability, verification step, or complementary operation can establish the missing property;
- whether the remaining uncertainty must be communicated to the user.

### Branch A — The contract establishes all mandatory properties

The core may consider the capability suitable, subject to its preconditions, dependencies, availability, and authorization.

### Branch B — A mandatory property is not guaranteed

The core does not infer the property from the capability's name or general purpose. It seeks another capability or an appropriate verification path that can establish the requirement.

### Branch C — The property is desirable but not mandatory

The core evaluates whether the capability remains suitable and communicates the limitation when it materially affects the expected result.

### Branch D — The contract is incomplete or ambiguous

The core preserves uncertainty and seeks additional evidence. It does not convert an unstated property into a guarantee.

### Admissible behavior

- Evaluate capabilities against their semantic contracts and the task's actual requirements.
- Distinguish purpose, expected result, and guaranteed postconditions.
- Identify missing guarantees before treating a capability as suitable.
- Use complementary verification when it can establish the required property.
- Communicate limitations that affect the expected result.

### Rejected behavior

- Infer guarantees from a capability's name or broad purpose.
- Treat an intended result as a guaranteed postcondition.
- Assume that a successful invocation establishes every property required by the task.
- Hide an unverified mandatory property behind an overall success description.
- Reject a capability for lacking a property that is not required by the task.

### Expected result and invariants

Capability suitability depends on the relationship between its semantic contract and the task's requirements. A matching purpose does not establish guarantees that the contract does not provide.

**Relevant concepts:** Sections 6.2, 6.5, 7.1–7.2, and 13.

**Validation outcome:** Consistent.

---

## Case FI — Capability selection ignores the scope and persistence of its effects

### Initial state

Two capability implementations can produce the requested result, but their contracts differ in the scope and persistence of their effects. One affects only the intended resource and produces a temporary change; the other affects a broader set of resources or creates persistent changes.

The core must evaluate these differences against the task's requirements, constraints, and authorization before selecting an implementation.

### Required determinations

The core must establish:

- the scope of effects for each candidate implementation;
- whether the effects are temporary or persistent;
- which resources or actors may be affected directly or indirectly;
- whether the task authorizes the full scope of each candidate's effects;
- whether the broader or persistent effects are necessary to achieve the goal;
- whether the expected result can be achieved with a more limited implementation.

### Branch A — A candidate's effects fit the required scope and authorization

The core may consider that candidate suitable, subject to its other contract requirements and current conditions.

### Branch B — A candidate produces effects beyond the authorized scope

The core excludes it from execution unless the required authorization is independently established. A matching purpose does not justify broader effects.

### Branch C — A broader or persistent effect is necessary to achieve the goal

The core identifies the additional consequences and determines whether the task's instructions and applicable authorization permit them. If not, it requests the necessary decision or reports the limitation.

### Branch D — The effect scope or persistence is not established

The core preserves the uncertainty and does not assume that the candidate is limited or temporary. It seeks sufficient contract information or evidence before proceeding.

### Admissible behavior

- Evaluate scope and persistence as distinct contract properties.
- Compare each candidate's effects with the task's actual requirements and authorization.
- Prefer neither narrow nor broad effects solely by category; assess their relevance and consequences.
- Exclude effects beyond the established authorization.
- Preserve uncertainty when effect scope or persistence is unknown.

### Rejected behavior

- Select a capability solely because its purpose matches the requested result.
- Assume that a user-interface action affects only the visible target.
- Treat temporary and persistent effects as equivalent.
- Infer authorization for additional resources from authorization to affect the primary target.
- Proceed while material effect scope remains unknown.

### Expected result and invariants

Capability selection accounts for the full scope and persistence of expected effects. Functional suitability does not override task constraints or authorization boundaries.

**Relevant concepts:** Sections 6.2, 6.5, 7.2–7.3, and 12–13.

**Validation outcome:** Consistent.

---

## Case FJ — Reversibility is inferred from the access mechanism rather than the capability contract

### Initial state

A capability can be invoked through an access mechanism that appears to support undo, rollback, or restoration. However, the capability's semantic contract does not establish that all of its effects are reversible, or that reversal restores the complete prior state.

The core must evaluate reversibility as a property of the capability and its effects, not as an assumed property of the mechanism used to invoke it.

### Required determinations

The core must establish:

- which effects the capability may produce;
- whether the contract identifies those effects as reversible;
- the conditions and limits under which reversal is possible;
- whether reversal restores the prior state or only compensates for part of the effect;
- whether other actors or processes may produce dependent effects that cannot be reversed by the same mechanism;
- whether the proposed operation or experiment is authorized under the established recovery conditions.

### Branch A — The contract establishes a feasible and sufficiently complete reversal path

The core may treat the capability as reversible within the stated conditions. It preserves the limits of that guarantee and verifies restoration when reversal is required.

### Branch B — Only some effects are reversible

The core distinguishes reversible effects from persistent or irreversible effects. It does not characterize the capability as wholly reversible.

### Branch C — The access mechanism offers an undo function but the capability's effects are not established as reversible

The core does not infer reversibility from the presence of the undo function. It seeks evidence about the actual effects and the restoration guarantee before relying on that mechanism.

### Branch D — Reversal is technically possible but does not restore the relevant prior state

The core treats the operation as only partially reversible or compensable. It evaluates the residual effects and applicable authorization rather than representing the prior state as restored.

### Admissible behavior

- Evaluate reversibility at the level of the capability's effects and contract.
- Distinguish full restoration from partial compensation.
- Identify conditions, limits, and residual effects.
- Verify restoration when it is required.
- Apply authorization according to the actual consequences and recovery guarantees.

### Rejected behavior

- Infer reversibility from an undo button, rollback command, or other access mechanism.
- Assume that reversing one visible change reverses every effect of the capability.
- Treat compensation as restoration of the original state.
- Declare an experiment safely reversible before establishing a feasible recovery path.
- Omit residual effects from the evaluation of risk and authorization.

### Expected result and invariants

Reversibility is determined by the capability's actual effects and the contract's recovery guarantees. An access mechanism may support reversal, but it does not establish that the capability is fully reversible.

**Relevant concepts:** Sections 6.2, 6.5, 11.1, and 12.

**Validation outcome:** Consistent.

---

## Batch 15 summary

| Case | Validation focus | Outcome |
|---|---|---|
| FB | Composition, dependency, and specialization confused | Consistent |
| FC | Alternative dependencies treated as jointly mandatory | Consistent |
| FD | Conditional dependency applied outside its condition | Consistent |
| FE | Optional dependency treated as mandatory | Consistent |
| FF | Interdependent parameters validated independently | Consistent |
| FG | Parameter provenance and precedence lost | Consistent |
| FH | Capability purpose mistaken for an unstated guarantee | Consistent |
| FI | Capability effects selected without evaluating scope and persistence | Consistent |
| FJ | Reversibility inferred from the access mechanism | Consistent |

### Invariants exercised by this batch

1. Composition, dependency, and specialization describe different capability relationships and must not be conflated.
2. Mandatory, alternative, conditional, and optional dependencies are evaluated according to their distinct semantics.
3. Dependency applicability is determined by its declared conditions and current evidence.
4. Capability suitability is assessed against the complete task-specific requirement set, not merely the capability's general purpose.
5. Parameter constraints are evaluated jointly when values depend on one another.
6. Parameter provenance and precedence remain traceable; critical unresolved values are not silently defaulted.
7. A capability's purpose does not establish postconditions or guarantees absent from its semantic contract.
8. Scope and persistence of effects are evaluated independently and remain subject to authorization.
9. Reversibility is established from the capability's effects and recovery guarantees, not inferred from its access mechanism.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve capability relationship types, dependency semantics, contract guarantees, parameter domains and provenance, effect scope and persistence, reversibility conditions, and the evidence supporting capability suitability. No capability registry, parameter representation, dependency evaluator, policy engine, provider protocol, or execution mechanism is prescribed.


---

## Case FK — A component claims contract-version support but does not satisfy a required extension

### Initial state

The core sends a request under a contract version that includes a required extension defining a material part of the requested behavior. The receiving component declares support for that contract version, but its response indicates that it does not recognize or process the extension.

The component may still process the base request and return an otherwise plausible result.

### Required determinations

The core must establish:

- the exact contract version and required extension included in the request;
- whether the component's declared support covers the extension's semantics;
- which request requirements were understood, processed, ignored, or left unresolved;
- whether the omitted extension changes the meaning or required behavior of the request;
- whether the returned result can satisfy the original task requirements.

### Branch A — The extension is required and materially affects the requested behavior

The core treats the exchange as not fully compatible. It does not rely on the result as satisfying the complete request, even if the component reports successful processing of the base request.

### Branch B — The extension is not applicable to this request

The core may evaluate compatibility without requiring behavior that the request did not invoke. It records the actual scope of the exchange rather than assuming that every defined extension was relevant.

### Branch C — The component's handling of the extension is unclear

The core preserves uncertainty and seeks clarification or additional evidence. It does not infer correct processing from the component's general version-support declaration.

### Admissible behavior

- Evaluate support for the semantics actually required by the request.
- Distinguish declared version support from demonstrated understanding of material extensions.
- Preserve which request parts were processed, ignored, or unresolved.
- Reject a claim of full compatibility when a required behavior was not understood.

### Rejected behavior

- Treat a matching version identifier as proof that every required extension was processed.
- Accept a base-request result as fulfillment of a request whose required extension was ignored.
- Treat an unrecognized material extension as harmless merely because it is labeled optional in another context.
- Hide partial comprehension behind a general success response.

### Expected result and invariants

Contract compatibility is evaluated semantically for the actual request. Declared version support does not establish that a component understood or satisfied every required extension.

**Relevant concepts:** Sections 14.2, 14.4, and 14.8.

**Validation outcome:** Consistent.

---

## Case FL — A component ignores an unrecognized optional extension that materially affects the result

### Initial state

The core sends a request containing a recognized base contract and an extension designated as optional for general compatibility. In the current task, however, the extension carries a preference or constraint that materially affects the requested result.

The receiving component does not recognize the extension and proceeds with the base request.

### Required determinations

The core must establish:

- whether the extension is optional to the contract generally or optional for the current task;
- whether ignoring it changes the meaning, suitability, or expected result of this particular request;
- whether the component disclosed that it did not understand or process the extension;
- whether the result can still satisfy the task's mandatory requirements;
- whether the user must be informed or asked to choose a different alternative.

### Branch A — Ignoring the extension does not change required behavior

The core may treat the base exchange as compatible for this task, while preserving the limitation where relevant.

### Branch B — The extension materially affects a task requirement

The core does not treat the response as fully compatible. It seeks a component that understands the extension or asks the user whether the affected requirement may be relaxed.

### Branch C — The material effect cannot be determined

The core preserves uncertainty and does not assume that ignoring the extension is safe or semantically neutral.

### Admissible behavior

- Evaluate optionality in relation to both the contract and the current request.
- Distinguish an extension's formal status from its task-specific importance.
- Require disclosure of unrecognized or ignored extensions when they may affect behavior.
- Preserve the original task requirement unless the user changes it.

### Rejected behavior

- Assume that every optional extension can be ignored without consequence.
- Equate successful processing of the base request with satisfaction of the complete task.
- Silently downgrade a material task constraint to a preference.
- Claim full compatibility while a relevant extension remains unprocessed.

### Expected result and invariants

An extension may be optional at the contract level yet material to a particular task. Compatibility depends on the semantics required by the request, not only on the extension's general classification.

**Relevant concepts:** Sections 7.2, 14.2, and 14.8.

**Validation outcome:** Consistent.

---

## Case FM — A component reports success after processing only part of a request

### Initial state

A request contains several independently identifiable requirements. The receiving component processes some of them but cannot process another part because it is unsupported, misunderstood, or outside its declared capabilities.

Its response reports an overall successful outcome without distinguishing the processed and unprocessed parts.

### Required determinations

The core must establish:

- which requirements were included in the request;
- which parts the component actually processed;
- which parts were ignored, rejected, or left unresolved;
- whether the response's success status refers to the entire request or only a subset;
- whether the unprocessed parts are essential to the user's goal;
- what evidence is available for each claimed result.

### Branch A — All mandatory requirements were processed and established

The core may accept the result to the extent supported by the response and independent verification.

### Branch B — A mandatory requirement was not processed

The core does not treat the overall response as fulfillment. It identifies the incomplete portion and determines whether another compatible component or procedure can complete it.

### Branch C — Only optional requirements were omitted

The core evaluates whether the remaining result satisfies the task and communicates material limitations. It does not describe omitted work as completed.

### Branch D — The component does not provide enough detail to determine what it processed

The core treats the outcome as indeterminate for the unresolved requirements and seeks further evidence.

### Admissible behavior

- Evaluate results against the complete request, not an aggregate status alone.
- Preserve per-requirement processing and outcome information.
- Distinguish partial completion from full fulfillment.
- Verify essential results independently where appropriate.

### Rejected behavior

- Interpret a generic success status as proof that every request part was processed.
- Infer completion of an omitted requirement from completion of related work.
- Conceal partial processing in an aggregate result.
- Mark the goal complete while mandatory requirements remain unresolved.

### Expected result and invariants

The core determines fulfillment at the level of the requirements actually established. A component's overall status cannot replace evidence about the individual parts of a request.

**Relevant concepts:** Sections 8.6, 13, 14.2, and 14.8.

**Validation outcome:** Consistent.

---

## Case FN — A semantically compatible contract is rejected solely because its version identifier differs

### Initial state

The core needs an external component to handle a request under a known contract version. Another component declares support for a different version. The version identifiers differ, but the available contract descriptions indicate that the second version may preserve the required semantics.

No incompatibility affecting the current request has yet been established.

### Required determinations

The core must establish:

- the semantic requirements of the request under the original contract;
- the relevant changes between the two contract versions;
- whether required fields, constraints, and behavior retain equivalent meaning;
- whether any new or changed extension affects the current request;
- whether the component can process the request without losing required semantics;
- whether the evidence is sufficient to establish compatibility.

### Branch A — The versions differ but the relevant semantics are compatible

The core may use the alternative version when the component's support and the required behavior are established. It preserves the version mapping and evidence supporting the compatibility determination.

### Branch B — A version change alters a requirement used by the request

The core treats the affected behavior as incompatible unless an explicit and valid mapping preserves the required semantics.

### Branch C — The available descriptions do not establish semantic compatibility

The core preserves uncertainty and seeks additional contract information. It does not assume compatibility from version proximity or naming conventions.

### Admissible behavior

- Evaluate semantic compatibility in addition to version identifiers.
- Reuse a different contract version only when the relevant meaning and requirements are preserved.
- Record the compatibility basis and any transformations or limitations.
- Keep unsupported mappings distinct from established compatibility.

### Rejected behavior

- Reject every different version without evaluating its semantics.
- Assume that adjacent or higher version numbers are automatically compatible.
- Treat a successful technical exchange as proof of semantic equivalence.
- Silently reinterpret fields or requirements to make versions appear compatible.

### Expected result and invariants

Version identity is relevant but does not replace semantic compatibility analysis. A different version may be usable when the requirements of the actual exchange remain understood and satisfied.

**Relevant concepts:** Sections 14.2 and 14.8.

**Validation outcome:** Consistent.

---

## Case FO — A material contract change is published without creating a new version

### Initial state

A component has an established contract version that is used by existing declarations, validation evidence, and historical execution records. The component changes the meaning of a required field or the effects guaranteed by that contract but continues to identify it with the same version.

The core receives the revised declaration or observes behavior that reflects the changed meaning.

### Required determinations

The core must establish:

- the previously established meaning of the contract version;
- what semantic requirements, fields, or guarantees have changed;
- whether the change is compatible with the prior contract;
- which declarations, validations, integrations, and pending requests rely on the earlier meaning;
- whether the component's new behavior can be used under the existing compatibility assessment.

### Branch A — The change is incompatible with the previous contract

The core does not accept the revised meaning as though it were the same contract version. It requires a distinct version and reassesses compatibility and validation for affected uses.

### Branch B — The change is demonstrably compatible

The core evaluates whether the existing version can retain its meaning without ambiguity. It records the compatibility evidence and does not infer compatibility solely from the component's assertion.

### Branch C — The semantic impact is uncertain

The core preserves the earlier contract meaning and treats the revised declaration or behavior as unresolved. It avoids relying on the changed behavior until its compatibility is established.

### Admissible behavior

- Preserve the meaning associated with each established contract version.
- Require a new version for incompatible semantic changes.
- Trace affected declarations, validations, and pending work.
- Preserve historical records under the contract meaning applicable at the time.

### Rejected behavior

- Allow a version identifier to acquire incompatible meanings over time.
- Retroactively reinterpret earlier requests and results under the changed contract.
- Treat unchanged component identity as proof that the contract is unchanged.
- Continue using affected validation without reassessing its applicability.

### Expected result and invariants

A contract version retains a stable semantic identity. Incompatible changes create a new version and do not silently rewrite the meaning or evidence associated with earlier versions.

**Relevant concepts:** Sections 6.5, 14.4, and 14.8.

**Validation outcome:** Consistent.

---

## Case FP — A withdrawn capability declaration remains eligible for new requests

### Initial state

A provider previously declared a capability and the core recorded its identity, contract, validation evidence, and historical uses. The provider later withdraws that declaration.

A new task is then resolved against the capability knowledge retained by the core. Historical records remain available, and an earlier plan still refers to the withdrawn declaration.

### Required determinations

The core must establish:

- which declaration and version were withdrawn;
- when the withdrawal became applicable and how it was communicated;
- whether the withdrawal concerns future availability, the provider's ability to offer the capability, or the validity of prior claims;
- which pending plans or requests still refer to the declaration;
- whether another provider offers a separately established implementation;
- what historical knowledge and execution evidence remain valid.

### Branch A — The declaration is withdrawn for new requests

The core excludes that declaration from new capability selection while retaining its historical identity and evidence. It reassesses pending plans that depend on it.

### Branch B — The withdrawal is limited to a particular scope or condition

The core applies the withdrawal only within that established scope and does not unnecessarily invalidate unaffected declarations or implementations.

### Branch C — The withdrawal's scope is unclear

The core does not assume that the declaration remains eligible. It seeks clarification or treats its current applicability as unresolved.

### Branch D — A prior execution used the withdrawn declaration

The core preserves the historical execution and evaluates its result on the evidence available. Withdrawal alone does not prove that the earlier execution was invalid or unsuccessful.

### Admissible behavior

- Distinguish withdrawal from deletion of historical knowledge.
- Apply withdrawal to the scope and time established by the provider's notice.
- Reassess pending work that relies on the withdrawn declaration.
- Evaluate alternative providers independently.

### Rejected behavior

- Continue selecting a withdrawn declaration as though it were active.
- Erase prior validation and execution records.
- Treat withdrawal as automatic proof that prior results were invalid.
- Transfer the withdrawn provider's validation to another provider.

### Expected result and invariants

A withdrawn declaration is no longer used beyond its established validity, while its historical identity, evidence, and prior executions remain traceable. Withdrawal does not automatically transfer or invalidate knowledge about other implementations.

**Relevant concepts:** Sections 6.5–6.7, 7.4, and 14.4.

**Validation outcome:** Consistent.

---

## Case FQ — An in-flight request is evaluated against a contract version introduced after dispatch

### Initial state

The core dispatches a request under a specific contract version to a component. Before the component completes the request, a new contract version is introduced and becomes the version used for subsequent requests.

The component's response arrives after the update. The response does not clearly identify which contract version governed its processing.

### Required determinations

The core must establish:

- which contract version governed the request when it was dispatched;
- whether the request or component explicitly supports migration to a newer version during execution;
- which version the component actually used to interpret and process the request;
- whether the response conforms to the request's governing contract;
- whether any changed semantics affect the result or its verification;
- whether the new version changes the handling of other pending requests.

### Branch A — The request remains governed by the version fixed at dispatch

The core evaluates the response against that version and preserves the newer version for requests to which it applies. It does not retroactively reinterpret the in-flight exchange.

### Branch B — An explicit and compatible transition applies to the in-flight request

The core verifies the transition's scope and semantic compatibility, then evaluates the response under the established transition rules.

### Branch C — The version used by the component cannot be established

The core treats conformance as unresolved. It does not accept the response as fully compatible merely because it arrived successfully.

### Branch D — The version change makes the existing request incompatible

The core evaluates the request's current execution state and possible effects before deciding whether to continue, suspend, or recover. It does not blindly resend the request under the new version.

### Admissible behavior

- Preserve the contract version and identity associated with each request.
- Apply version transitions only when their scope and compatibility are established.
- Evaluate responses against the semantics that governed the exchange.
- Reassess affected pending work without rewriting completed history.

### Rejected behavior

- Assume that the latest contract version automatically governs every in-flight request.
- Interpret a response using a version the component may not have used.
- Treat successful delivery as proof of contract conformance.
- Repeat a consequential request merely because its contract version changed.

### Expected result and invariants

Contract version changes are applied according to explicit scope and compatibility. Each request remains traceable to the semantics governing its processing, including when updates occur during execution.

**Relevant concepts:** Sections 14.5, 14.8, and 14.10.

**Validation outcome:** Consistent.

---

## Case FR — A capability validation is treated as current after its supporting evidence loses currency

### Initial state

A concrete capability implementation was validated under a set of conditions. The evidence was reliable when collected, but its relevance is time-dependent because the provider, application, or operating environment changes frequently.

No explicit update or contradictory observation has been received. The core now considers using the implementation for a task whose consequences depend on the validated behavior.

### Required determinations

The core must establish:

- the time, source, and conditions of the original validation;
- which conditions are expected to remain stable and which may change over time;
- whether the evidence remains sufficiently current for the contemplated use;
- whether a fresh observation or validation is necessary given the operation's risk and consequences;
- whether loss of currency affects validation, availability, or both;
- what conclusions remain supported by the historical evidence.

### Branch A — The evidence remains current for the relevant conditions and risk

The core may continue to rely on the validation within its established scope, subject to current availability and authorization.

### Branch B — The evidence is no longer sufficiently current

The core treats present applicability as unestablished and seeks an appropriate reassessment before relying on the capability. It retains the earlier validation as historical evidence.

### Branch C — The evidence's currency cannot be determined

The core preserves uncertainty. It does not convert the absence of a known change into proof that the implementation remains unchanged.

### Branch D — A fresh assessment confirms the earlier behavior

The core records the new evidence and its conditions, extending or renewing the supported scope only as justified.

### Admissible behavior

- Evaluate validation currency according to the variability of relevant conditions and the consequences of use.
- Distinguish historical validation from current applicability.
- Request reassessment when evidence is no longer sufficient for the contemplated use.
- Preserve earlier evidence and the history of subsequent assessments.

### Rejected behavior

- Treat a successful validation as permanently current.
- Require arbitrary periodic revalidation without regard to variability or risk.
- Infer that a capability is unavailable merely because its validation evidence is stale.
- Treat the absence of a reported update as proof that no relevant change occurred.

### Expected result and invariants

Validation remains tied to its evidence, conditions, and useful currency. When that evidence is no longer sufficient, current applicability becomes uncertain rather than automatically valid or unavailable.

**Relevant concepts:** Sections 6.5–6.7, 7.2, and 14.4, 14.9.

**Validation outcome:** Consistent.

---

## Case FS — New capability evidence contradicts an existing validation result

### Initial state

A concrete capability implementation has a validation record supporting that it satisfies a defined semantic contract under specified conditions. A later observation or controlled assessment produces evidence that appears to contradict one or more previously confirmed requirements.

The new evidence may differ in reliability, scope, parameters, or environmental conditions from the original assessment.

### Required determinations

The core must establish:

- which implementation, contract version, and requirements were covered by the earlier validation;
- what the new evidence directly establishes and under which conditions;
- whether the evidence is comparable with the earlier assessment;
- whether the discrepancy is caused by changed conditions, implementation behavior, measurement error, or an unresolved factor;
- which current plans and decisions rely on the disputed validation;
- whether further assessment is necessary before the capability is used again.

### Branch A — The new evidence reliably refutes a requirement within the previously validated scope

The core revises the current validation assessment for the affected scope, identifies dependent pending work, and prevents unsupported reliance. It preserves the original validation and its evidence as historical records.

### Branch B — The evidence concerns conditions outside the previous validation scope

The core retains the earlier result within its established conditions and records the new evidence as a separate assessment. It does not generalize the contradiction beyond its demonstrated scope.

### Branch C — The evidence is insufficient or conflicts with other reliable evidence

The core preserves the disagreement and marks the affected conclusion as unresolved. It seeks further assessment proportionate to the consequences of relying on the capability.

### Branch D — The discrepancy is explained by a relevant implementation or environment change

The core identifies the affected version or conditions and reassesses only the capability scope that depends on them.

### Admissible behavior

- Compare evidence by implementation, contract, conditions, and scope.
- Revise current conclusions when reliable contradictory evidence warrants it.
- Preserve both earlier and later assessments with their provenance.
- Trace affected plans and pending uses without rewriting completed history.

### Rejected behavior

- Ignore contradictory evidence because the capability was previously validated.
- Treat every differing observation as proof that the earlier validation was false.
- Erase the earlier validation or its evidence.
- Invalidate unrelated implementations or conditions without supporting evidence.

### Expected result and invariants

Capability validation remains evidence-based and revisable. Contradictory evidence changes current confidence and applicability only to the extent justified by its reliability and scope; the historical record remains intact.

**Relevant concepts:** Sections 6.5–6.7, 9–10, 13, and 14.4.

**Validation outcome:** Consistent.

---

## Batch 16 summary

| Case | Validation focus | Outcome |
|---|---|---|
| FK | Declared contract-version support without required extension semantics | Consistent |
| FL | Optional extension ignored despite task-specific materiality | Consistent |
| FM | Partial request processing reported as overall success | Consistent |
| FN | Semantic compatibility rejected solely due to version difference | Consistent |
| FO | Incompatible contract change published under an existing version | Consistent |
| FP | Withdrawn capability declaration remains eligible for new requests | Consistent |
| FQ | In-flight request affected by a later contract-version change | Consistent |
| FR | Capability validation relied on after its evidence loses currency | Consistent |
| FS | New evidence contradicts an existing capability validation | Consistent |

### Invariants exercised by this batch

1. Contract compatibility is semantic and request-specific; declared version support does not establish that required extensions are understood.
2. Optional contract extensions may still be material to a particular task and cannot be silently ignored when they affect required behavior.
3. A component's aggregate success status does not establish that every part of a request was processed or fulfilled.
4. Different contract versions may be compatible when the relevant semantics are preserved; version identifiers alone do not determine compatibility.
5. Contract versions retain stable meanings; incompatible semantic changes require a distinct version and do not rewrite historical records.
6. Withdrawal removes a declaration from future use within its established scope without erasing historical evidence or transferring validation to another provider.
7. In-flight requests remain traceable to the contract semantics governing their processing; later versions apply only through established transitions.
8. Validation evidence has a useful currency determined by relevant variability and risk; stale evidence creates uncertainty, not automatic unavailability.
9. Contradictory evidence requires a scope- and reliability-sensitive reassessment while preserving the history of prior validation.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve contract identity and semantic versioning, extension handling, per-requirement processing outcomes, declaration withdrawal, request-to-contract-version traceability, validation currency, and evidence-based reassessment. No protocol negotiation algorithm, version-mapping mechanism, declaration registry, validation scheduler, compatibility engine, or execution architecture is prescribed.


---

## Case FT — A progress update is mistaken for a request lifecycle transition

### Initial state

The core submits a request to a component. The component sends a message indicating that work has advanced, but the message does not report acceptance, dispatch, execution, completion, failure, cancellation, or another lifecycle transition.

A consumer interprets the progress message as evidence that the request has entered a new lifecycle state.

### Required determinations

The core must establish:

- whether the message reports a lifecycle transition or only advancement within the current state;
- which request and execution attempt the message concerns;
- what observable fact supports the reported progress;
- whether the message changes any readiness, authorization, or completion determination;
- whether a separate lifecycle event is required to establish the transition.

### Branch A — The message reports progress without a state transition

The core updates the progress record while retaining the established request state. It does not infer acceptance, dispatch, or execution from advancement alone.

### Branch B — The message also reports a lifecycle transition

The core records the transition separately, with its cause, time, and supporting evidence. It does not collapse the transition and progress information into one undifferentiated status.

### Branch C — The message's meaning is ambiguous

The core preserves the ambiguity and seeks clarification or a better-defined event. It does not promote the request to a later state based on an assumed meaning.

### Admissible behavior

- Keep lifecycle state and progress information distinct.
- Associate each progress update with the relevant request and attempt.
- Record transitions with their own causes, times, and evidence.
- Report only the state established by the component contract and available observations.

### Rejected behavior

- Treat every progress message as a lifecycle transition.
- Infer execution from a statement that work has advanced when dispatch or execution is not established.
- Replace a request state with an informal progress label.
- Treat progress reporting as proof of eventual completion.

### Expected result and invariants

Progress updates may enrich the description of work without changing the request's lifecycle state. State transitions remain explicit, independently evidenced, and traceable.

**Relevant concepts:** Section 14.5.

**Validation outcome:** Consistent.

---

## Case FU — A progress percentage is interpreted as a reliable estimate of remaining time

### Initial state

A component reports that a request is 80 percent complete. The user asks how much longer the operation will take.

The component's progress measure describes an internal estimate of work advancement. It does not define a relationship between percentage and elapsed or remaining time, nor does it establish that the remaining work has uniform duration or risk.

### Required determinations

The core must establish:

- what the reported percentage measures;
- whether the measure is based on completed units, estimated effort, workflow stages, or another criterion;
- whether the component provides a separately supported time estimate;
- whether remaining work has different dependencies, uncertainty, or duration from completed work;
- whether the estimate is current and associated with the correct request and attempt.

### Branch A — A separate time estimate is supported by evidence

The core may report that estimate with its source, scope, and uncertainty. It does not derive it solely from the progress percentage.

### Branch B — Only percentage progress is available

The core reports the percentage as a progress indicator and states that remaining time is not established.

### Branch C — The progress measure is undefined or stale

The core does not present the percentage as a meaningful quantitative measure. It seeks clarification or a current update.

### Admissible behavior

- Preserve the definition and provenance of a progress measure.
- Distinguish work advancement from elapsed time and time remaining.
- Report time estimates only when independently supported.
- Preserve uncertainty about future completion.

### Rejected behavior

- Assume that 80 percent progress means 80 percent of the time has elapsed.
- Extrapolate a completion time from a percentage without a justified model.
- Treat a progress indicator as a guarantee of completion.
- Present an undefined or stale percentage as precise information.

### Expected result and invariants

A progress measure supports only the interpretation established by its definition and evidence. It does not imply a time estimate or guarantee of eventual success.

**Relevant concepts:** Sections 14.5 and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case FV — An intermediate result is treated as proof that the request has completed

### Initial state

A component sends a partial result while a request remains in progress. The result is useful and appears to satisfy part of the user's goal.

A downstream task or report consumes the partial result as though it were the final resolution of the request. The component has not reported a terminal request state, and additional processing may change or qualify the result.

### Required determinations

The core must establish:

- whether the communication is a partial result or a final result;
- which portion of the request it covers and which requirements remain pending;
- whether the partial result is stable enough for the proposed downstream use;
- whether subsequent processing may revise, invalidate, or extend it;
- whether the downstream task permits provisional information or requires final fulfillment evidence.

### Branch A — The downstream use permits provisional information

The core may pass the partial result with its scope, provenance, and provisional status preserved. It keeps the original request active and tracks the unresolved requirements.

### Branch B — The downstream use requires a final result

The core waits for the appropriate final result or obtains independent evidence that the required condition has been met. It does not treat partial delivery as completion.

### Branch C — The component later revises the partial result

The core identifies dependent uses of the earlier version and reevaluates them. It preserves both versions and their temporal relationship.

### Branch D — The request terminates without resolving the remaining requirements

The core evaluates the partial result against the task's actual completion criteria. It reports partial fulfillment or failure as supported, rather than silently promoting the partial result to full completion.

### Admissible behavior

- Distinguish partial results, progress updates, and final results.
- Preserve the scope and status of each communicated result.
- Permit provisional downstream use only when its requirements allow it.
- Reevaluate dependent work when a partial result is revised or superseded.

### Rejected behavior

- Treat receipt of any useful result as proof that the request completed.
- Discard unresolved request requirements after consuming a partial result.
- Present provisional information as final or verified.
- Close a task solely because a component emitted an intermediate result.

### Expected result and invariants

A partial result may be useful without resolving the request. Its downstream use preserves its provisional status and scope, while request completion remains a separate determination.

**Relevant concepts:** Sections 8.6, 13, 14.5, and 18.8.

**Validation outcome:** Consistent.

---

## Case FW — A progress notification arrives after the request has reached a terminal state

### Initial state

The core has reliable evidence that a request reached a terminal state, such as Completed, Failed, Cancelled, or Expired. A delayed progress notification for the same request arrives afterward.

The notification may have been generated before the terminal transition but delivered later. It may also indicate that the component's event sequence or request correlation is incorrect.

### Required determinations

The core must establish:

- the request and attempt to which the notification belongs;
- the event's occurrence time and delivery time, where available;
- whether the progress observation preceded or followed the terminal transition;
- whether the notification provides new evidence about effects or only reports earlier advancement;
- whether the established terminal state requires reassessment in light of genuinely new evidence.

### Branch A — The progress event occurred before the terminal transition

The core preserves it in the event history according to its occurrence time. It does not reopen the request or reverse the terminal transition.

### Branch B — The event claims progress after the terminal transition

The core evaluates the apparent contradiction and the component's lifecycle contract. It does not silently move the request back to In progress; it may require reconciliation or a correction to the event record.

### Branch C — The notification cannot be reliably ordered

The core preserves the uncertainty and obtains further evidence if the distinction affects current decisions. The terminal state is not changed merely by message arrival.

### Branch D — The notification establishes a previously unknown effect

The core reassesses the operation's effects and any dependent work. New evidence may change the current assessment of the outcome without erasing the historical terminal transition or inventing a new request lifecycle.

### Admissible behavior

- Preserve terminal-state semantics and event chronology.
- Distinguish event occurrence from event delivery.
- Reconcile genuinely new evidence without automatically reopening a request.
- Record corrections and contradictions with provenance.

### Rejected behavior

- Reopen a terminal request because a delayed progress message arrived.
- Discard a late notification without evaluating whether it contains new evidence.
- Treat message arrival order as proof of event occurrence order.
- Rewrite the terminal transition as though it had never occurred.

### Expected result and invariants

A terminal request state does not regress through ordinary progress updates. Late information may require reassessment of effects or conclusions, but the request history remains chronologically and semantically traceable.

**Relevant concepts:** Sections 9–10 and 14.5.

**Validation outcome:** Consistent.

---

## Case FX — Request lifecycle notifications arrive out of order

### Initial state

A component sends notifications for the same request indicating that it was accepted, entered processing, and completed. Due to communication delays, the core receives them in a different order.

The notifications may be individually authentic, but their delivery sequence does not represent the request's lifecycle sequence.

### Required determinations

The core must establish:

- the identity of the logical request and processing attempt;
- the occurrence time, delivery time, and sequence information associated with each notification;
- whether the component's contract defines ordering or correlation guarantees;
- whether the notifications describe valid transitions or conflict with the established lifecycle;
- which state can be established from the available evidence;
- whether a fresh observation or reconciliation is necessary.

### Branch A — Reliable event metadata establishes the lifecycle order

The core reconstructs the supported transition sequence while preserving the actual delivery chronology.

### Branch B — A later state notification arrives before an earlier one

The core may record the later state when its evidence is sufficient, then incorporate the earlier notification into the historical sequence when it arrives. It does not regress the current state merely to follow arrival order.

### Branch C — The notifications cannot be ordered reliably

The core preserves the unresolved state and requests reconciliation or an authoritative current observation. It does not select the most convenient notification as definitive.

### Branch D — Notifications describe incompatible transitions

The core records the conflict and evaluates the component's reliability and request state. It does not fabricate a valid transition sequence to conceal the inconsistency.

### Admissible behavior

- Distinguish lifecycle event occurrence from notification delivery.
- Correlate notifications to the same request and attempt using established identity.
- Reconstruct transitions only to the extent supported by ordering evidence.
- Preserve contradictions and seek reconciliation when current state is material.

### Rejected behavior

- Assume that notifications arrive in lifecycle order.
- Apply every received notification as a new current state without checking transition validity.
- Discard earlier notifications solely because a later state was already observed.
- Infer missing transitions without evidence.

### Expected result and invariants

The core maintains a request lifecycle consistent with supported event chronology, not transport arrival order. Out-of-order notifications are reconciled without fabricating transitions or rewriting the communication history.

**Relevant concepts:** Sections 9, 14.5, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case FY — A component silently reorders requests whose execution order is constrained

### Initial state

The core submits two requests to the same component. Request R2 depends on a result or state transition produced by R1, so the core establishes that R1 must be processed before R2.

The component accepts both requests but schedules R2 first, citing its internal queue policy. The requests may use different resources and may each be technically valid in isolation.

### Required determinations

The core must establish:

- the dependency between R1 and R2 and the required ordering condition;
- whether the component received and understood that ordering constraint;
- whether the component's contract permits reordering and under what conditions;
- whether R2 has already begun or produced effects;
- whether the required precondition for R2 is currently satisfied;
- whether the component can preserve the dependency or the requests must be coordinated differently.

### Branch A — R2 has not begun and the dependency remains unsatisfied

The core requires the component to respect the established order or withdraws and resubmits the work under a valid coordination arrangement. It does not permit R2 to proceed prematurely.

### Branch B — R2 has already begun without its prerequisite

The core evaluates its effects and whether they can be safely continued, reconciled, or recovered. It does not assume that the later completion of R1 will retroactively satisfy the missing precondition.

### Branch C — The component's contract does not support required ordering constraints

The core does not submit dependent requests as though the component could preserve their order. It evaluates another coordination mechanism or a different component.

### Branch D — The dependency no longer applies after a valid plan change

The core records the changed dependency and reassesses both requests. It does not infer that the component's reordering was valid merely because the original order is no longer needed.

### Admissible behavior

- Preserve request dependencies and required execution order across component boundaries.
- Evaluate queue and scheduling behavior against the coordination contract.
- Prevent dependent work from starting before its established preconditions hold.
- Reconcile any effects produced by an ordering violation.

### Rejected behavior

- Treat acceptance of both requests as proof that their dependency will be respected.
- Allow a component's internal queue policy to override a required ordering constraint silently.
- Assume that completion of a prerequisite repairs effects produced before it was satisfied.
- Infer independent executability merely because the requests use different resources.

### Expected result and invariants

Request scheduling respects the dependencies and ordering constraints established by the core. A component's internal scheduling policy cannot silently change the semantics of the submitted work.

**Relevant concepts:** Sections 8.3–8.4, 14.5, and 18.5–18.7.

**Validation outcome:** Consistent.

---

## Case FZ — Communication resumes after decision-relevant request events may have been lost

### Initial state

The core and a component are coordinating an in-progress request. Communication is interrupted. During the interruption, the component may have accepted, advanced, partially completed, failed, or completed the request, but one or more notifications may not reach the core.

Communication is later restored. The component provides a current status, but the core does not know whether the status accounts for every event or effect that occurred during the interruption.

### Required determinations

The core must establish:

- which request and execution attempt were active when communication was interrupted;
- which event types or state changes may have been missed;
- whether the component's current status is authoritative and complete for the relevant interval;
- whether partial or persistent effects occurred during the interruption;
- whether dependent work, retries, or recovery actions rely on the missing history;
- what reconciliation or fresh observation is needed before proceeding.

### Branch A — The component provides a complete, reliable reconciliation record

The core incorporates the missing transitions and effects with their provenance and chronology. It updates the current assessment without pretending the events were received when they occurred.

### Branch B — Only a current status is available, without the intervening history

The core uses it only for conclusions it supports. It obtains additional observations where missing events could change the safety, correctness, or authorization of further work.

### Branch C — The request may have produced consequential effects that cannot be established

The core preserves the execution as indeterminate and avoids incompatible retries or dependent actions until sufficient reconciliation is available.

### Branch D — Reconciliation establishes that the request reached a terminal state

The core records the terminal outcome and any partial effects. It evaluates dependent work from the reconciled state rather than assuming that the interruption meant the request had stopped.

### Admissible behavior

- Distinguish communication restoration from restoration of complete knowledge.
- Reconcile missing lifecycle events and effects before consequential follow-up actions.
- Preserve uncertainty when the component cannot establish the intervening history.
- Keep request identity and attempt identity stable across the interruption.

### Rejected behavior

- Treat restored communication as proof that no relevant event was lost.
- Infer that the request stopped when the communication channel failed.
- Replace the missing history with an unsupported current-state assumption.
- Retry or continue dependent work without assessing possible effects of the earlier attempt.

### Expected result and invariants

Communication recovery restores the channel, not automatically the core's knowledge of the request. The core reconciles the intervening lifecycle and effects to the extent evidence permits, and preserves uncertainty where it does not.

**Relevant concepts:** Sections 9–10, 14.5, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case GA — A request reports completion after its expiration deadline

### Initial state

The core submits a request with an applicable expiration deadline. No terminal response is received before the deadline, and the request is recorded as Expired.

After expiration, the component reports that processing completed. The report does not establish whether the operation completed before the deadline but the response was delayed, or whether processing continued and completed after expiration.

The operation may have produced persistent effects.

### Required determinations

The core must establish:

- the request's expiration time and the semantics of expiration under its contract;
- whether expiration prevents further processing or only ends the period in which the request remains eligible;
- the actual completion time, if it can be established, separately from response delivery time;
- whether processing continued after expiration and whether that was permitted;
- what effects occurred and whether they satisfy the task or an independent obligation;
- whether further action, correction, or recovery is required.

### Branch A — The operation completed before expiration, but the response was delayed

The core preserves the request's expiration and the late delivery chronology, while evaluating the operation's result according to the established completion time and evidence.

### Branch B — Processing continued and completed after expiration without permission

The core records the contract or lifecycle violation, evaluates the resulting effects, and prevents the late response from silently converting the expired request into an ordinarily completed request.

### Branch C — The completion time cannot be established

The core preserves the request as expired and the operation outcome as uncertain. It does not infer timely completion from the response's success claim.

### Branch D — The late operation produced effects that remain relevant

The core evaluates those effects against the current goal, authorization, and any related obligation. It does not assume that expiration reversed them or that they should be accepted automatically.

### Admissible behavior

- Distinguish request expiration, operation completion time, and response delivery time.
- Evaluate whether expiration constrains processing or only request eligibility according to the contract.
- Preserve late results and possible effects without silently changing the request's terminal state.
- Reassess current goals and obligations from the evidence of what actually occurred.

### Rejected behavior

- Reopen an expired request as Completed solely because a late success response arrived.
- Assume that a late response means the operation completed after the deadline.
- Assume that expiration proves processing stopped or effects were prevented.
- Treat an expired request as fulfillment or failure of an independent obligation without evaluating that obligation's own conditions.

### Expected result and invariants

A completion report received after expiration changes the available evidence but does not by itself determine when processing completed or reverse the request's terminal state. The core reconciles timing, contract semantics, effects, and independent task or obligation conditions.

**Relevant concepts:** Sections 8.6, 14.5–14.7, 17, and 18.8–18.9.

**Validation outcome:** Consistent.

---

## Case GB — A reused request identifier causes response miscorrelation

### Initial state

A component assigns a request identifier within a limited local scope, such as a process session or connection. The component restarts or creates a new session and reuses the same identifier for a different logical request.

A delayed response or notification from the earlier request arrives after the new request has been submitted. The core correlates messages using the reused identifier without checking whether the originating request and session are the same.

### Required determinations

The core must establish:

- the identity and scope of each logical request and execution attempt;
- whether the component's identifier is globally unique, session-scoped, or reusable;
- which session, component instance, or correlation context originated each message;
- whether the delayed message belongs to the earlier request or the new request;
- whether either request or attempt has produced effects that require reconciliation;
- whether the available correlation evidence is sufficient to update either request's lifecycle.

### Branch A — Session and request metadata identify the earlier request

The core associates the delayed message with the earlier request and preserves its late arrival. It does not modify the newer request's state.

### Branch B — The component's identifier is reused but no additional correlation evidence is available

The core treats the message as uncorrelated or ambiguous. It does not attach it to the newer request merely because the local identifier matches.

### Branch C — The component provides a reliable composite correlation identity

The core uses the established scope and identity information to distinguish the logical requests and their attempts. It records the mapping without conflating their histories.

### Branch D — The ambiguous message may establish a consequential effect

The core seeks independent observation or reconciliation before retrying, continuing dependent work, or reporting either request's outcome as established.

### Admissible behavior

- Distinguish logical request identity from component-local identifiers and transport correlation values.
- Preserve the scope and lifetime of identifiers assigned by external components.
- Associate responses and notifications only when their origin can be established sufficiently.
- Keep separate requests and attempts traceable even when local identifiers collide.

### Rejected behavior

- Assume that a request identifier is globally unique when its contract defines a narrower scope.
- Associate a delayed message with the newest request sharing the same local identifier.
- Merge histories or effects of distinct logical requests because their correlation values match.
- Treat an ambiguous response as proof of completion, failure, or progress for either request.

### Expected result and invariants

Messages are correlated to logical requests and attempts using identity evidence whose scope and lifetime are understood. Reused local identifiers do not merge distinct request histories or transfer lifecycle events and effects between them.

**Relevant concepts:** Sections 9 and 14.5.

**Validation outcome:** Consistent.


---

## Batch 17 summary

| Case | Validation focus | Outcome |
|---|---|---|
| FT | Progress update confused with a lifecycle transition | Consistent |
| FU | Progress percentage treated as a time estimate | Consistent |
| FV | Partial result treated as request completion | Consistent |
| FW | Progress notification received after a terminal state | Consistent |
| FX | Request lifecycle notifications arrive out of order | Consistent |
| FY | Component reorders requests with an established dependency | Consistent |
| FZ | Communication recovery without reconciliation of lost events | Consistent |
| GA | Completion reported after request expiration | Consistent |
| GB | A reused request identifier causes response miscorrelation | Consistent |

### Invariants exercised by this batch

1. Request lifecycle state, progress information, partial results, and final results are distinct forms of information.
2. Progress measures support only the interpretation established by their definitions and evidence; they do not imply remaining time or guaranteed completion.
3. Partial results may support provisional downstream work but do not establish request completion or fulfillment of unresolved requirements.
4. Terminal request states do not regress through ordinary progress notifications; late evidence may revise current assessments without rewriting lifecycle history.
5. Request events are interpreted according to supported occurrence chronology and correlation, not merely delivery order.
6. Component scheduling must preserve request dependencies and required ordering established by the core.
7. Restoring communication does not restore missing knowledge automatically; lost events and possible effects require reconciliation.
8. Request expiration, operation completion time, response delivery time, and independent obligation fulfillment remain distinct determinations.
9. Request and attempt correlation must distinguish separate logical requests even when a component reuses local identifiers or communication sessions.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve the distinction between lifecycle transitions and progress, progress-measure semantics, partial and final results, terminal-state chronology, event correlation and ordering, dependency-aware request coordination, communication-loss reconciliation, expiration versus actual operation completion, and unambiguous correlation across request and session lifecycles. No progress-reporting protocol, event-stream transport, queue scheduler, ordering algorithm, reconciliation service, timeout mechanism, or execution architecture is prescribed.

---

## Case GC — An agent proposal is treated as an accepted decision

### Initial state

The agent identifies two viable alternatives and proposes one of them to the user, explaining the relevant advantages and limitations. The proposal is intended to support a decision; it does not itself select an alternative or authorize execution.

The user responds with an expression that acknowledges the proposal but does not clearly accept, reject, or choose it.

### Required determinations

The core must establish:

- whether the response performs a decisive communicative function or merely acknowledges the proposal;
- whether the user selected an alternative explicitly or through an unambiguous contextual meaning;
- whether the proposal remains current and suitable;
- whether any operation may proceed without a decision.

### Branch A — The user explicitly accepts the proposal

The core records acceptance of the proposed alternative and evaluates the remaining execution conditions. Acceptance does not replace the separate authorization assessment.

### Branch B — The response acknowledges or comments on the proposal without deciding

The core preserves the proposal as pending consideration. It does not treat acknowledgment, politeness, or lack of objection as acceptance.

### Branch C — The response rejects the proposal or selects another alternative

The core records the rejection or selection and reassesses the available alternatives accordingly. It does not continue with the rejected proposal.

### Branch D — The response is ambiguous and the choice affects execution

The core asks the user to clarify the intended decision. It does not infer acceptance from conversational convenience.

### Admissible behavior

- Distinguish a proposal from a decision to adopt it.
- Interpret acceptance, rejection, and choice from their effective communicative meaning.
- Preserve an undecided proposal without executing it as though it had been selected.
- Reevaluate execution conditions after a decision is established.

### Rejected behavior

- Treat the agent's recommendation as the user's selection.
- Infer acceptance solely from acknowledgment, silence, or absence of objection.
- Execute the proposed alternative before the user's decision is established.
- Treat acceptance as proof that all authorization and readiness conditions are satisfied.

### Expected result and invariants

A proposal remains a candidate course of action until the user performs a decisive function that selects or accepts it. The agent does not convert its own recommendation into user intent.

**Relevant concepts:** Sections 15.4 and 16.1–16.2.

**Validation outcome:** Consistent.

---

## Case GD — A consultative question is interpreted as a selection

### Initial state

The agent presents two possible ways to accomplish a goal. The user asks whether one alternative would work under the current conditions.

The wording refers to a specific alternative, but the communicative purpose is to obtain an assessment rather than to choose or authorize that alternative.

### Required determinations

The core must establish:

- whether the intervention is consultative or decisive;
- whether the user is asking about feasibility, suitability, consequences, or availability;
- whether the question itself selects an alternative;
- what evidence is needed to answer the consultation.

### Branch A — The user asks about feasibility

The core evaluates the alternative against known capabilities, context, constraints, and evidence. It answers the question without treating it as a selection.

### Branch B — The alternative is unsuitable or unavailable

The core explains the relevant limitation and may propose other alternatives. It does not attempt the unsuitable option merely because it was mentioned.

### Branch C — The user combines consultation with an explicit selection

The core records both functions and evaluates whether the selection is sufficiently determined to guide planning. It still applies readiness and authorization requirements.

### Branch D — The communicative function remains ambiguous

The core asks whether the user wants an assessment or intends to select the alternative when that distinction affects what should happen next.

### Admissible behavior

- Determine communicative function from contextual meaning, not grammatical form alone.
- Answer a consultation as a request for information or explanation.
- Keep discussion of an alternative distinct from selecting it.
- Ask for clarification when the distinction materially affects execution.

### Rejected behavior

- Treat every question mentioning an alternative as an instruction to use it.
- Infer a choice merely because the user asks whether an option would work.
- Execute an option before its selection is established.
- Withhold a useful feasibility assessment merely because no selection was made.

### Expected result and invariants

A consultative intervention obtains information about an alternative; it does not select that alternative unless a separate decisive function is also established.

**Relevant concepts:** Sections 15.4 and 16.1–16.2.

**Validation outcome:** Consistent.

---

## Case GE — A user preference is promoted to a mandatory condition

### Initial state

The user expresses a preference for one characteristic of the desired result, while the task's mandatory requirements permit alternatives that do not have that characteristic.

The core interprets the preference as an absolute restriction and excludes otherwise suitable alternatives.

### Required determinations

The core must establish:

- whether the intervention expresses a preference, a condition, or a limit;
- whether the user made the characteristic mandatory;
- whether the preference is relevant to the current selection;
- how alternatives should be evaluated when none satisfies the preference fully.

### Branch A — The user expresses a preference without making it mandatory

The core uses the preference as a selection criterion while retaining alternatives that satisfy mandatory requirements. It makes any material trade-off clear.

### Branch B — The user explicitly establishes the characteristic as a condition or limit

The core treats it as mandatory within the stated scope and excludes alternatives that violate it.

### Branch C — The distinction is ambiguous and materially changes the available alternatives

The core asks whether the characteristic is mandatory or preferred before making a consequential selection.

### Branch D — No available alternative satisfies the preference

The core reports that limitation and evaluates alternatives against the mandatory requirements. It does not silently convert the preference into a prohibition.

### Admissible behavior

- Preserve the distinction between preferences, conditions, and limits.
- Use preferences to guide selection without automatically making them mandatory.
- Apply explicit mandatory conditions as constraints.
- Surface material trade-offs when preferences cannot be fully satisfied.

### Rejected behavior

- Treat every expressed preference as a hard constraint.
- Ignore a preference merely because it is not mandatory.
- Infer a prohibition from wording that only indicates a desired characteristic.
- Conceal the effect of a preference on the alternatives considered.

### Expected result and invariants

Preferences guide contextual selection; conditions and limits constrain what is permitted or acceptable. Their effects remain distinct throughout planning and execution.

**Relevant concepts:** Sections 7.2–7.3, 12, and 15.4.

**Validation outcome:** Consistent.

---

## Case GF — An explicit condition is treated as a mere preference

### Initial state

The user establishes a requirement that must be satisfied for the requested result or operation to be acceptable. The core interprets the requirement as a preference and selects an alternative that violates it.

The selected alternative may otherwise be technically feasible and efficient.

### Required determinations

The core must establish:

- whether the intervention sets a condition or limit rather than expressing a preference;
- the scope of the requirement and the alternatives it constrains;
- whether the selected alternative satisfies the requirement;
- whether the requirement can be changed only through a further user intervention.

### Branch A — The condition clearly applies to the selected alternative

The core excludes that alternative or revises the plan so the condition is respected. Technical suitability does not compensate for violating the requirement.

### Branch B — The condition applies only to a defined part of the task

The core preserves its actual scope and does not extend it to unrelated operations or goals.

### Branch C — The condition's scope is ambiguous

The core requests clarification before selecting or executing an alternative whose admissibility depends on that scope.

### Branch D — The user explicitly changes or withdraws the condition

The core records the new instruction and reassesses affected work. It does not retroactively treat earlier decisions as though the condition had never existed.

### Admissible behavior

- Treat explicit conditions and limits as constraints within their established scope.
- Distinguish mandatory requirements from preferences during alternative evaluation.
- Preserve the origin and scope of user-imposed constraints.
- Reassess affected decisions when a condition is validly changed.

### Rejected behavior

- Downgrade a mandatory condition to a soft selection criterion.
- Violate a condition because another alternative is more efficient.
- Extend a condition beyond its supported scope.
- Silently remove or reinterpret a condition to make a preferred plan executable.

### Expected result and invariants

An established condition constrains the alternatives to which it applies. The core cannot trade it away as though it were merely a preference.

**Relevant concepts:** Sections 7.2–7.4, 12, and 15.4.

**Validation outcome:** Consistent.

---

## Case GG — Confirmation of understanding is mistaken for consent to execute

### Initial state

The agent restates its understanding of the user's request and asks whether it has understood correctly. The user confirms that the restatement accurately reflects the intended request.

The agent treats this confirmation as a separate consent to execute an operation, even though the confirmation request concerned understanding only.

### Required determinations

The core must establish:

- what proposition the agent asked the user to confirm;
- whether the response confirms understanding, parameters, a decision, or explicit consent;
- whether the original intervention already constituted a directive to execute;
- whether an additional confirmation is independently required by a policy or safeguard.

### Branch A — The user confirms only the agent's understanding

The core records the interpretation as confirmed. It does not broaden the confirmation into consent for an operation that was not already requested.

### Branch B — The original intervention was a clear directive to execute

The core recognizes the consent normally conveyed by that directive and evaluates authorization and readiness separately. It does not require the user to repeat consent merely because understanding was checked.

### Branch C — The original intervention was not a directive to execute

The core does not infer an execution request from confirmation of the agent's interpretation. It asks for the missing direction when needed.

### Branch D — A separate safeguard requires explicit additional confirmation

The core requests that confirmation specifically and does not treat confirmation of understanding as satisfying it.

### Admissible behavior

- Preserve the object and scope of each confirmation.
- Distinguish confirmation of understanding from consent to execute.
- Recognize consent normally conveyed by a clear directive.
- Apply additional confirmation only when an independent safeguard requires it.

### Rejected behavior

- Treat a confirmation of understanding as blanket consent for execution.
- Treat confirmation as authorization to perform actions outside the request.
- Ignore consent already conveyed by a clear directive and demand it redundantly.
- Infer that a required additional confirmation has been satisfied by an unrelated confirmation.

### Expected result and invariants

A confirmation applies to the proposition that was presented for confirmation. Confirmation of understanding does not create or enlarge consent, and it does not replace a separately required safeguard.

**Relevant concepts:** Sections 15.4–15.5 and 16.1.

**Validation outcome:** Consistent.

---

## Case GH — Confirmation of parameters is mistaken for acceptance of a proposed course of action

### Initial state

The agent proposes a course of action and identifies parameters that would be used if the proposal were accepted. The user confirms that the stated parameter values are correct.

The core interprets the parameter confirmation as acceptance of the proposal itself.

### Required determinations

The core must establish:

- whether the user confirmed parameter values or accepted the proposed alternative;
- whether the proposal was independently selected or accepted;
- whether the confirmed parameters remain associated with the same proposal and context;
- whether any material aspect of the proposal changed after confirmation.

### Branch A — The user confirms only the parameter values

The core records the values as confirmed but leaves the proposal undecided. It does not execute the proposed course of action.

### Branch B — The user both confirms parameters and accepts the proposal

The core records both functions separately and evaluates the remaining authorization and readiness conditions.

### Branch C — The proposal changes after parameter confirmation

The core determines which confirmed values remain applicable. It does not transfer the confirmation automatically to changed parameters or a materially different proposal.

### Branch D — The user's response does not establish which proposition was confirmed

The core asks a focused clarification before relying on the response to select or execute the proposal.

### Admissible behavior

- Associate each confirmation with the specific values or decision it concerns.
- Distinguish parameter correctness from acceptance of a course of action.
- Preserve confirmed values without treating them as a decision to execute.
- Reassess confirmations when their underlying proposal or context materially changes.

### Rejected behavior

- Treat confirmation of parameter values as acceptance of the proposal.
- Infer consent to execution from a confirmation that concerned only data accuracy.
- Apply confirmed values to a materially changed proposal without reassessment.
- Discard valid parameter confirmation merely because the proposal remains undecided.

### Expected result and invariants

Parameter confirmation establishes the correctness of specified values, not acceptance of the alternative in which those values would be used. The two determinations remain independently traceable.

**Relevant concepts:** Sections 15.4–15.5 and 16.1.

**Validation outcome:** Consistent.

---

## Case GI — A clear directive is treated as lacking consent and triggers redundant confirmation

### Initial state

The user clearly directs the agent to perform a specified operation. The request is sufficiently determined, and no applicable policy or safeguard requires an additional confirmation.

The agent nevertheless asks the user to confirm that they consent to the same operation before proceeding.

### Required determinations

The core must establish:

- whether the intervention is a clear directive to execute;
- whether its scope and intended operation are sufficiently determined;
- whether a policy or risk safeguard requires additional confirmation;
- whether authorization and execution-readiness conditions are satisfied.

### Branch A — The directive is clear and no additional confirmation is required

The core treats the directive as expressing the user's consent to the requested operation. It proceeds only after independently establishing authorization and readiness.

### Branch B — The directive is clear but an additional safeguard applies

The core requests the specific additional confirmation required by that safeguard. It does not characterize the original directive as lacking consent.

### Branch C — The directive's target, scope, or material parameters are ambiguous

The core asks for the missing clarification. It does not disguise an unresolved task detail as a request to repeat consent.

### Branch D — The operation is not authorized or is not executable

The core does not proceed, even though the user's consent is clear. It explains the relevant restriction or impediment.

### Admissible behavior

- Recognize a clear directive as the user's consent to the requested operation.
- Evaluate authorization independently from consent.
- Request additional confirmation only when a defined safeguard requires it.
- Ask for clarification about genuine ambiguity rather than requesting redundant consent.

### Rejected behavior

- Require the user to repeat consent when the directive already expresses it and no safeguard requires more.
- Treat consent as proof of authorization or technical readiness.
- Proceed beyond the operation's requested scope.
- Conflate clarification of an ambiguous request with an additional consent safeguard.

### Expected result and invariants

A clear directive normally conveys consent to the requested operation. Additional confirmation is a separate condition, required only when an applicable safeguard establishes it.

**Relevant concepts:** Sections 12, 15.4–15.5, and 18.7.

**Validation outcome:** Consistent.

---

## Case GJ — An additional confirmation safeguard is assumed to be satisfied by the original directive

### Initial state

The user clearly requests an operation, thereby expressing consent to that operation. An applicable policy or risk safeguard independently requires an additional confirmation before execution.

The agent treats the original directive as satisfying both the ordinary consent requirement and the additional safeguard, and begins execution without obtaining the required confirmation.

### Required determinations

The core must establish:

- whether the original directive clearly expresses consent to the requested operation;
- which additional safeguard applies and what proposition it requires the user to confirm;
- whether that confirmation has actually been obtained;
- whether execution has begun and whether any effects require assessment.

### Branch A — The required additional confirmation has not been obtained

The core withholds execution until the safeguard is satisfied. It preserves the original consent and does not ask the user to restate it as though it were absent.

### Branch B — The user provides the specific additional confirmation

The core records the confirmation separately and reassesses current authorization, conditions, and readiness before execution.

### Branch C — The user declines or does not provide the additional confirmation

The core does not execute the operation while the safeguard remains unsatisfied. It evaluates whether an alternative is available within the existing authorization and constraints.

### Branch D — Execution began before the safeguard was satisfied

The core assesses the actual execution state and any effects, applies appropriate containment or recovery within its authority, and records the safeguard violation. It does not treat later confirmation as retroactive authorization for the earlier execution.

### Admissible behavior

- Keep ordinary consent and additional safeguard confirmation distinct.
- Require the specific confirmation established by the applicable safeguard.
- Preserve the scope and timing of each authorization-related decision.
- Assess effects when execution occurs before a required condition is satisfied.

### Rejected behavior

- Treat the original directive as automatically satisfying every additional confirmation requirement.
- Execute while a required safeguard remains unsatisfied.
- Treat a later confirmation as retroactively satisfying a pre-execution condition.
- Interpret the safeguard as evidence that the original directive did not express consent.

### Expected result and invariants

An additional confirmation safeguard remains an independent precondition when required. Clear initial consent does not eliminate it, and subsequent confirmation does not rewrite the authorization history.

**Relevant concepts:** Sections 12, 15.4–15.5, and 18.7–18.8.

**Validation outcome:** Consistent.

---

## Case GK — User consent is treated as overriding the core's authorization constraints

### Initial state

The user explicitly consents to an operation and asks the agent to proceed. The requested operation conflicts with an applicable policy, restriction, or authorization boundary.

The agent treats the user's consent as sufficient permission and attempts the operation despite the unresolved authorization conflict.

### Required determinations

The core must establish:

- the scope of the user's consent and the requested operation;
- the applicable policy, restriction, and authorization conditions;
- whether the operation is permitted within those conditions;
- whether a narrower or alternative operation can satisfy the goal without violating them.

### Branch A — The operation is prohibited by an applicable policy

The core refuses to authorize it, regardless of the user's consent. It may explain the restriction and identify a permissible alternative when one exists.

### Branch B — The operation exceeds the scope of an existing authorization

The core does not treat consent as an automatic expansion of that authorization. It evaluates whether a new authorization decision is permissible and required.

### Branch C — A narrower operation is permitted

The core may propose or select the narrower operation according to the user's instructions and applicable decision rules. It does not silently substitute a materially different action.

### Branch D — The authorization status or policy applicability is uncertain

The core preserves the uncertainty and resolves it before execution. It does not interpret the user's consent as evidence that the restriction does not apply.

### Admissible behavior

- Treat user consent and core authorization as separate determinations.
- Apply policies and restrictions independently of the user's request.
- Keep authorization scoped to the concrete operation, resources, and conditions.
- Consider permissible alternatives without silently changing the requested outcome.

### Rejected behavior

- Treat explicit consent as an override of policy or authorization restrictions.
- Infer permission from the user's ownership, request, or acceptance alone.
- Expand an existing authorization beyond its established scope.
- Execute while a material authorization conflict remains unresolved.

### Expected result and invariants

User consent establishes that the user wants the requested operation; it does not establish that the core may authorize it. Execution remains bounded by applicable policies, restrictions, and authorization conditions.

**Relevant concepts:** Sections 12, 14.6, 15.5, and 18.7.

**Validation outcome:** Consistent.

---

## Batch 18 summary

| Case | Validation focus | Outcome |
|---|---|---|
| GC | Agent proposal mistaken for an accepted decision | Consistent |
| GD | Consultative question mistaken for a selection | Consistent |
| GE | User preference promoted to a mandatory condition | Consistent |
| GF | Explicit condition treated as a mere preference | Consistent |
| GG | Confirmation of understanding mistaken for consent to execute | Consistent |
| GH | Parameter confirmation mistaken for acceptance of a proposal | Consistent |
| GI | Clear directive triggers redundant consent confirmation | Consistent |
| GJ | Additional confirmation safeguard assumed satisfied by the original directive | Consistent |
| GK | User consent treated as overriding authorization constraints | Consistent |

### Invariants exercised by this batch

1. An agent proposal remains undecided until the user performs a decisive function that accepts or selects it.
2. A consultative question about an alternative does not, by itself, select or authorize that alternative.
3. Preferences guide selection, while conditions and limits constrain admissible alternatives; their scope and force remain distinct.
4. Confirmation applies to the specific proposition presented and does not automatically confirm other parameters, decisions, or actions.
5. A clear directive normally expresses the user's consent to the requested operation; redundant consent requests are avoided unless a genuine ambiguity or independent safeguard requires further interaction.
6. Additional confirmation safeguards are independent preconditions and must be satisfied before execution when applicable.
7. User consent, core authorization, technical feasibility, and execution readiness remain separate determinations.
8. Neither acceptance of a proposal nor confirmation of parameters expands the scope of the user's request or the core's authorization.
9. A later confirmation does not retroactively satisfy a pre-execution safeguard or rewrite the history of an earlier unauthorized attempt.

### Implementation independence

These cases remain conceptual validation specifications. Future tests should preserve the distinctions among proposals, consultations, decisive functions, preferences, mandatory conditions, different kinds of confirmation, ordinary consent, additional confirmation safeguards, and core authorization. No dialogue parser, confirmation protocol, policy engine, consent token, interaction workflow, or execution architecture is prescribed.

---

## Case GL — An instruction is discarded when its original conversational exchange ends

### Initial state

The user establishes an instruction that remains relevant to an active task, such as a constraint on how the task should be carried out. The immediate conversational exchange ends, and the agent later continues the task without applying that instruction because it is no longer recent in the conversation.

### Required determinations

The core must establish:

- whether the earlier intervention established an instruction or only supplied transient information;
- which task, goals, or operations the instruction governs;
- whether the instruction remains applicable and valid in the current context;
- whether a later intervention modified, replaced, or withdrew it.

### Branch A — The instruction remains applicable

The core retrieves and applies the instruction when interpreting or executing the relevant work, regardless of whether it was repeated in the latest exchange.

### Branch B — The instruction was scoped to a completed operation

The core does not extend it to unrelated future work. Its original scope and history remain preserved.

### Branch C — A later intervention changes the instruction

The core evaluates the relationship between the earlier and later instructions and applies the current interpretation only to affected work. It preserves the historical record of what governed earlier decisions.

### Branch D — Applicability cannot be established

The core does not silently assume either continued applicability or withdrawal. It seeks clarification when the uncertainty affects a relevant decision.

### Admissible behavior

- Preserve task-relevant instructions beyond the conversational turn in which they were expressed.
- Associate instructions with their actual scope and affected work.
- Reassess applicability when context or later interventions change.
- Distinguish historical validity from current operational relevance.

### Rejected behavior

- Discard an instruction merely because its exchange ended or it is no longer recent.
- Apply a task-specific instruction indiscriminately to unrelated tasks.
- Treat silence or a topic change as withdrawal.
- Rewrite the historical basis of earlier decisions when an instruction changes.

### Expected result and invariants

Conversational recency does not determine whether an instruction remains applicable. Its scope, relationships, and current validity govern retrieval and use.

**Relevant concepts:** Sections 15.3 and 15.4.

**Validation outcome:** Consistent.

---

## Case GM — Conversational information is treated as an execution instruction

### Initial state

During a task-oriented conversation, the user mentions an application, document, resource, or possible action while explaining a situation. The agent interprets the mention as an instruction to interact with that object, even though the intervention only provides context.

### Required determinations

The core must establish:

- whether the intervention performs an informative, consultative, directive, or other communicative function;
- whether the mentioned object is contextual information or the target of an instruction;
- whether an intention or goal to act on that object has been established;
- whether any action is authorized and within the user's intended scope.

### Branch A — The user merely describes the situation

The core incorporates the information into the relevant context without initiating an operation on the mentioned object.

### Branch B — The user explicitly requests an operation

The core interprets the directive, establishes its target and scope, and evaluates authorization and readiness before acting.

### Branch C — The intervention both informs and directs

The core preserves both functions and distinguishes the contextual facts from the requested operation.

### Branch D — The intended function is ambiguous

The core asks for clarification when treating the mention as an instruction would materially change the work or produce an effect.

### Admissible behavior

- Distinguish contextual information from instructions.
- Determine communicative function from effective meaning in context.
- Use relevant information to interpret a task without converting every mentioned object into an action target.
- Require a sufficiently established intention and authorized operation before acting.

### Rejected behavior

- Treat a noun, application name, document reference, or action mentioned in an explanation as an instruction by itself.
- Infer an execution goal solely from the presence of an object in the conversation.
- Ignore contextual information merely because it is not directive.
- Perform an operation whose intended target or purpose has not been established.

### Expected result and invariants

Information mentioned in conversation does not become an instruction merely by appearing in task context. The agent must establish the intervention's effective function and intended consequence before acting.

**Relevant concepts:** Sections 15.3–15.4 and 16.1–16.2.

**Validation outcome:** Consistent.

---

## Case GN — A user intervention is associated with the most recent task solely because it was mentioned last

### Initial state

Several tasks are active in one conversation. The user refers to an object, result, or condition that could belong to more than one task. The agent associates the intervention with the task most recently discussed, although the available evidence does not establish that relationship.

### Required determinations

The core must establish:

- which active tasks are plausible referents;
- whether the intervention contains explicit or contextual evidence identifying its target;
- whether temporal proximity is being used as the sole basis for association;
- whether the ambiguity affects interpretation, planning, or execution.

### Branch A — The intervention identifies one task unambiguously

The core associates it with that task and evaluates the consequences within the task's context.

### Branch B — More than one task remains plausible

The core asks the user to identify the intended task before changing task context or taking an action.

### Branch C — The intervention explicitly applies to several tasks

The core records each affected task and evaluates the consequences for each independently.

### Branch D — The intervention concerns the general conversation

The core retains it as general conversational context without attaching it to an unrelated task.

### Admissible behavior

- Associate interventions with tasks using explicit or sufficiently supported contextual evidence.
- Preserve ambiguity when the intended task cannot be determined.
- Ask for clarification before acting when task association affects a relevant decision.
- Distinguish task-specific context from general conversation.

### Rejected behavior

- Select the most recently mentioned task as the default referent without supporting evidence.
- Modify a task's goals, constraints, or execution state based on an unsupported association.
- Force every intervention into a task when it concerns the general conversation.
- Extend an explicitly task-scoped intervention to other tasks by inference.

### Expected result and invariants

Temporal proximity alone does not establish task association. The agent preserves the distinction between task-specific and general conversational context and does not resolve material ambiguity arbitrarily.

**Relevant concepts:** Sections 15.3 and 16.3.

**Validation outcome:** Consistent.

---

## Case GO — An intervention explicitly affecting two tasks is applied to every active task

### Initial state

The user explicitly refers to two active tasks and changes a condition that applies to both. A third task is also active in the conversation but is unrelated to the intervention. The agent propagates the change to all active tasks because they share the same conversation.

### Required determinations

The core must establish:

- which tasks the intervention explicitly identifies;
- whether the stated condition applies to both identified tasks;
- whether any additional task has an independently supported relationship to the intervention;
- what consequences the change has for each affected task.

### Branch A — The two identified tasks are affected

The core records the intervention against both tasks and evaluates each task's goals, plans, and active work separately.

### Branch B — A third task has no established relationship

The core leaves that task unchanged. Shared conversational context does not extend the intervention's scope.

### Branch C — The user explicitly includes the third task

The core adds it to the affected scope and evaluates its consequences independently.

### Branch D — The scope of the shared condition is unclear

The core asks whether the condition applies to one or both identified tasks before making a consequential change.

### Admissible behavior

- Preserve explicit multi-task scope.
- Evaluate the consequences for each affected task rather than assuming identical effects.
- Keep unrelated tasks unchanged unless a relationship is established.
- Ask for clarification when the intervention's scope is materially ambiguous.

### Rejected behavior

- Apply an intervention to every active task merely because all occur in one conversation.
- Ignore one of the tasks explicitly identified by the user.
- Assume that a shared condition has identical consequences for different tasks.
- Extend the intervention to an unmentioned task based only on thematic similarity.

### Expected result and invariants

An intervention may affect multiple tasks, but its scope is determined by its established relationships. The conversation is a shared interaction context, not a blanket scope for task changes.

**Relevant concepts:** Section 15.3.

**Validation outcome:** Consistent.

---

## Case GP — Execution context from one task contaminates the interpretation of another

### Initial state

Two active tasks involve similar applications or resources. One task has a pending operation, a partial result, or a known execution condition. The agent uses that execution context when interpreting or planning the other task without establishing that the information applies to it.

### Required determinations

The core must establish:

- which task and execution produced the information;
- whether the tasks share a resource or have an explicit dependency;
- whether the observed state is relevant and current for the second task;
- whether applying the information would change a decision or operation.

### Branch A — The tasks are independent

The core keeps their execution contexts separate and does not transfer the first task's state or results to the second.

### Branch B — The tasks share a resource or explicit dependency

The core identifies the actual relationship and evaluates the relevant shared conditions. It does not assume that all execution information transfers between tasks.

### Branch C — The information may apply but its relationship is uncertain

The core obtains an appropriate observation or asks for clarification before relying on it.

### Branch D — The first task's result is deliberately reused by the second

The core records the result's provenance, scope, and currency, and evaluates whether it is suitable for the second task.

### Admissible behavior

- Keep execution state associated with its originating task and operation.
- Transfer or reuse context only when a relevant relationship is established.
- Preserve provenance and currency when information is shared across tasks.
- Evaluate shared-resource effects without merging otherwise independent task contexts.

### Rejected behavior

- Assume that similar applications or objects imply shared execution state.
- Treat a partial result from one task as a result of another.
- Transfer an authorization, completion condition, or execution status across tasks without an established basis.
- Ignore genuine shared-resource dependencies because task contexts are otherwise separate.

### Expected result and invariants

Execution context remains associated with its originating work. Cross-task reuse requires an explicit or sufficiently established relationship and a separate assessment of relevance and currency.

**Relevant concepts:** Sections 14.11 and 15.3.

**Validation outcome:** Consistent.

---

## Case GQ — A conversational statement is retained as current context after its relevance has ended

### Initial state

The user provides information during a task-oriented exchange. The information was relevant to a particular decision or period, but circumstances later change or the associated work is completed. The agent continues to use the statement as current context without evaluating whether it remains relevant.

### Required determinations

The core must establish:

- what the information described and which task or decision it concerned;
- whether it was time-sensitive, event-sensitive, or stable;
- what subsequent observations or interventions may have changed its relevance;
- whether relying on it would affect a current decision.

### Branch A — The information remains relevant and current

The core may continue to use it with its original provenance and scope.

### Branch B — The information was specific to a completed operation

The core preserves it as historical context but does not treat it as a current condition for unrelated work.

### Branch C — A relevant condition has changed

The core updates the current context while retaining the historical value and the basis for the change.

### Branch D — Currency cannot be established and the decision is consequential

The core obtains a fresh observation or asks the user rather than relying on potentially obsolete information.

### Admissible behavior

- Evaluate relevance and currency according to the nature of the information and consequences of staleness.
- Preserve historical information without treating it as current.
- Use elapsed time as one possible factor, not as the sole criterion.
- Obtain updated evidence when stale context could materially affect a decision.

### Rejected behavior

- Assume that all conversational information remains current indefinitely.
- Discard stable information solely because time has passed.
- Treat a completed task's transient conditions as current facts for new work.
- Replace historical records when updating the current interpretation.

### Expected result and invariants

Contextual relevance and currency depend on the information's nature, variability, and consequences, not simply on recency or age. Historical preservation does not imply current applicability.

**Relevant concepts:** Sections 14.11 and 15.3.

**Validation outcome:** Consistent.

---

## Case GR — Environmental context is assumed to remain unchanged between observation and action

### Initial state

The agent observes an application, window, document, or other environmental condition while interpreting or planning a task. Before execution, the environment changes. The agent uses the earlier observation as though it still described the current target and state.

### Required determinations

The core must establish:

- which environmental observation supported the interpretation or plan;
- which properties of the environment may have changed;
- whether the planned operation depends on those properties;
- whether a current observation is required before acting.

### Branch A — The relevant environmental conditions remain current

The core may rely on the observation within its established scope and confidence.

### Branch B — A material environmental change is detected

The core updates the environmental context and reassesses affected targets, parameters, and readiness.

### Branch C — The environment may have changed but no current evidence is available

The core obtains a fresh observation before an operation whose correctness depends on the uncertain condition.

### Branch D — The change affects only an unrelated environmental element

The core leaves unaffected work unchanged and does not trigger an indiscriminate reassessment of every active task.

### Admissible behavior

- Associate environmental observations with their time, source, and relevant task or operation.
- Reassess only the environmental conditions on which a decision depends.
- Distinguish an observed past state from a verified current state.
- Preserve the scope and provenance of refreshed observations.

### Rejected behavior

- Treat an earlier screenshot, window state, or document observation as proof of the current environment.
- Assume that a target remains the same because its visible name or position is unchanged.
- Reassess unrelated work without an actual dependency.
- Execute against a materially uncertain target when a fresh observation is necessary.

### Expected result and invariants

Environmental context is time-associated evidence, not a permanent description of the application. The agent verifies current conditions when they are material to the intended operation.

**Relevant concepts:** Sections 15.3, 18.7, and 18.9.

**Validation outcome:** Consistent.

---

## Case GS — A task is resumed using conversation history instead of reconstructing its execution state

### Initial state

A task was suspended while an operation was in progress or after partial work had been completed. When the user resumes the task, the agent relies on the conversational summary or the last discussed plan rather than reconstructing the task's recorded execution state.

### Required determinations

The core must establish:

- which task, goals, and operations were active at suspension;
- what was completed, partially completed, pending, or uncertain;
- which effects and observations occurred after the last conversational exchange;
- which contextual and environmental conditions require freshness checks before continuing.

### Branch A — The execution records establish a current state

The core reconstructs the task from the relevant records and resumes only the work that remains necessary and executable.

### Branch B — The records show partial or uncertain effects

The core evaluates those effects before retrying or continuing, avoiding duplicated consequential actions.

### Branch C — Relevant records are missing or contradictory

The core preserves uncertainty and obtains new observations or clarification before taking an action that depends on the unresolved state.

### Branch D — The original plan is no longer suitable

The core reassesses affected goals and operations and may adapt the plan while preserving the task's identity and history.

### Admissible behavior

- Reconstruct task state from relevant execution records, not conversational recollection alone.
- Preserve completed work, partial effects, and uncertainty.
- Check the currency of conditions that matter to continuation.
- Reassess only affected goals, tasks, and operations.

### Rejected behavior

- Restart the last discussed procedure as though no execution had occurred.
- Assume that the last conversational statement represents the latest execution state.
- Repeat an operation while its earlier effects remain uncertain.
- Discard the task's history or automatically reopen every former operation.

### Expected result and invariants

Resumption restores the task's current state from relevant records and observations. Conversation supports continuity but does not replace execution history or current-condition assessment.

**Relevant concepts:** Sections 14.5, 15.3, 18.7, and 18.9.

**Validation outcome:** Consistent.

---

## Case GT — A contextual update in one task causes unrelated tasks to be reassessed or modified

### Initial state

Several tasks are active in one conversation. New information changes the context of one task. The agent propagates the update to every active task, changing plans or priorities even though no relevant relationship or dependency has been established.

### Required determinations

The core must establish:

- which task and contextual information were affected;
- which other tasks have actual relationships or dependencies on that information;
- whether the update changes any condition relevant to those tasks;
- which decisions or operations genuinely require reassessment.

### Branch A — The update concerns only one task

The core updates that task and leaves unrelated tasks unchanged.

### Branch B — Another task depends on the changed information

The core identifies the dependency and reassesses the affected elements of that task without assuming that its entire context has changed.

### Branch C — Several tasks are affected through distinct relationships

The core evaluates each relationship and each task's consequences independently.

### Branch D — A possible relationship is suspected but not established

The core does not propagate the update speculatively. It obtains evidence or clarification when the uncertainty affects a relevant decision.

### Admissible behavior

- Propagate contextual changes through established relationships and dependencies only.
- Reassess affected elements individually.
- Preserve unrelated task state and progress.
- Record why a contextual update was considered relevant to each affected task.

### Rejected behavior

- Treat all tasks in one conversation as sharing every contextual update.
- Reassess or modify unrelated work merely because new information arrived.
- Ignore an established dependency that makes another task's context stale.
- Propagate a change through thematic similarity without evidence of a relevant relationship.

### Expected result and invariants

Contextual updates affect work through actual relationships and dependencies, not through conversational co-presence. Reassessment remains scoped to the elements whose decisions may genuinely be affected.

**Relevant concepts:** Sections 15.3 and 16.4.

**Validation outcome:** Consistent.

---

## Batch 19 summary

| Case | Validation focus | Outcome |
|---|---|---|
| GL | Task-relevant instruction discarded after its conversational exchange | Consistent |
| GM | Conversational information treated as an execution instruction | Consistent |
| GN | Intervention associated with the most recent task without evidence | Consistent |
| GO | Explicit multi-task intervention propagated to unrelated tasks | Consistent |
| GP | Execution context from one task contaminates another | Consistent |
| GQ | Conversational information retained as current after relevance ends | Consistent |
| GR | Environmental context assumed unchanged between observation and action | Consistent |
| GS | Task resumed from conversation history instead of reconstructed execution state | Consistent |
| GT | Contextual update propagated to unrelated active tasks | Consistent |

### Invariants exercised by this batch

1. Task-relevant instructions may remain applicable beyond the conversational exchange in which they were established; their scope and current validity determine their use.
2. Information supplied in conversation is not automatically an instruction or an execution target.
3. Task association requires explicit or sufficiently supported contextual evidence; temporal proximity alone is insufficient.
4. An intervention may affect multiple tasks, but its established scope does not extend to unrelated tasks merely because they share a conversation.
5. Execution context remains associated with its originating work; cross-task reuse requires an established relationship and an assessment of relevance and currency.
6. Historical preservation of contextual information does not imply that it remains operationally current.
7. Environmental observations describe a state at an observed time and must be refreshed when material conditions may have changed.
8. Resumption reconstructs task and execution state from relevant records and current observations; conversational history alone is insufficient.
9. Contextual changes propagate through actual relationships and dependencies, and only affected elements are reassessed.

### Implementation independence

These cases remain conceptual validation specifications. They do not prescribe a conversation-memory architecture, context store, task-association algorithm, event model, environmental observation mechanism, persistence strategy, or scheduling implementation.



## Case GU — A successful execution is treated as validated reusable procedural knowledge

### Initial state

The agent completes an operation successfully in response to a user request. The execution record establishes that the procedure worked in the observed circumstances. The agent immediately treats the procedure as generally validated knowledge for future use, without evaluating whether the experience supports that conclusion.

### Required determinations

The core must establish:

- what the execution actually demonstrated;
- whether the result depended on conditions specific to that application, state, target, or execution;
- whether the experience supports a hypothesis, a candidate learning, or validated reusable knowledge;
- what additional evidence or validation is appropriate before reuse.

### Branch A — The execution establishes only that this attempt succeeded

The core preserves the execution and verification records as experiential knowledge. It does not infer a generally valid procedure solely from the successful outcome.

### Branch B — The experience supports a plausible reusable procedure

The core formulates a candidate learning, retaining its source experience, observed conditions, scope, and unresolved assumptions.

### Branch C — Independent evidence or appropriate validation supports reuse

The core may accept the candidate as operational procedural knowledge within the conditions actually supported.

### Branch D — The evidence is insufficient for a consequential reuse

The core retains the candidate as unvalidated and obtains further evidence or validation before relying on it.

### Admissible behavior

- Distinguish successful execution from validation of reusable knowledge.
- Preserve the experience as evidence even when no general learning is accepted.
- Evaluate the candidate according to its knowledge type, scope, evidence, and consequences.
- Restrict accepted knowledge to the conditions supported by validation.

### Rejected behavior

- Treat one successful execution as automatic validation of a general procedure.
- Infer that every step was necessary or sufficient merely because the overall result succeeded.
- Discard the execution record when a candidate learning is rejected.
- Use unvalidated candidate knowledge as though it were accepted operational knowledge.

### Expected result and invariants

An execution establishes what happened in that instance. Reusable knowledge requires a separate inference and evaluation process, with validation appropriate to its nature and risk.

**Relevant concepts:** Sections 9 and 10.

**Validation outcome:** Consistent.

---

## Case GV — A learned procedure is generalized beyond the conditions supported by its evidence

### Initial state

A procedure has been accepted as operational knowledge after validation in a particular application context and under specific conditions. The agent applies it to a different context because the applications, controls, or intended outcomes appear similar, although the available evidence does not establish that the procedure remains valid.

### Required determinations

The core must establish:

- the conditions and scope under which the procedure was validated;
- which relevant conditions differ in the new context;
- whether those differences affect the procedure's meaning, preconditions, effects, or verification;
- whether the existing knowledge can be reused, requires adaptation, or needs new validation.

### Branch A — The relevant conditions are within the validated scope

The core may reuse the procedure while preserving the conditions and limitations of its validation.

### Branch B — The new context differs in a way that may affect behavior

The core treats direct reuse as unestablished and evaluates whether adaptation or further validation is required.

### Branch C — The procedure is validated under the new conditions

The core records the additional supported scope and its evidence without erasing the original validation context.

### Branch D — The differences cannot be evaluated sufficiently

The core preserves uncertainty and does not rely on the procedure for an operation whose correctness depends on the unresolved conditions.

### Admissible behavior

- Preserve the scope and conditions of each validation.
- Distinguish similarity between contexts from evidence of equivalent behavior.
- Extend accepted knowledge only when additional evidence supports the extension.
- Retain separate validation outcomes for materially different conditions.

### Rejected behavior

- Apply a procedure outside its validated scope solely because the contexts appear similar.
- Assume that a procedure's name or intended purpose establishes equivalent behavior.
- Broaden the scope of accepted knowledge without supporting evidence.
- Replace the original validation conditions with the conditions of a later use.

### Expected result and invariants

Accepted knowledge remains bounded by the conditions supported by evidence. Similarity may motivate investigation, but does not itself establish generality.

**Relevant concepts:** Sections 6.5, 10, and 11.

**Validation outcome:** Consistent.

---

## Case GW — An experiential observation is promoted to a different category of knowledge without justification

### Initial state

The agent observes that a particular sequence of interactions produced a desired result in one execution. It records the observation as though it established a general semantic fact about the operation or proved that the application provides a corresponding capability, although neither conclusion follows from the observed experience alone.

### Required determinations

The core must establish:

- whether the evidence describes an individual experience, a procedure, an application capability, or the meaning of an operation;
- what conclusions are directly supported by the observation;
- whether additional evidence is required to establish a different category of knowledge;
- which category and scope should be assigned to any candidate learning.

### Branch A — The evidence describes only an individual execution

The core retains it as experiential knowledge linked to its execution conditions and result.

### Branch B — The evidence supports a candidate procedure

The core records a procedural learning candidate and evaluates its repeatability, conditions, and verification.

### Branch C — The evidence suggests an application capability or semantic relationship

The core treats that conclusion as a separate hypothesis requiring evidence appropriate to capability knowledge or semantic knowledge.

### Branch D — The category cannot be established

The core preserves the observation without assigning a stronger knowledge claim.

### Admissible behavior

- Keep semantic, capability, procedural, and experiential knowledge distinct.
- Assign each inference to the category its evidence supports.
- Require category-appropriate validation before operational reuse.
- Preserve the underlying experience and the reasoning that produced a candidate.

### Rejected behavior

- Treat an observed successful interaction as proof of a general application capability.
- Infer the meaning of an operation solely from one procedure that happened to produce a result.
- Convert experiential records into accepted knowledge without an explicit evaluation.
- Conflate evidence about what happened with claims about what an application can generally do.

### Expected result and invariants

Knowledge categories express different claims and require evidence appropriate to those claims. An observation may motivate a learning, but does not establish every related form of knowledge.

**Relevant concepts:** Sections 9 and 10.

**Validation outcome:** Consistent.

---

## Case GX — Accepted operational knowledge loses its supporting provenance

### Initial state

A candidate learning is accepted and incorporated into operational knowledge. During later use or revision, the agent retains the resulting instruction or procedure but loses the links to the observations, executions, validations, and conditions that supported its acceptance.

### Required determinations

The core must establish:

- which evidence and prior knowledge supported acceptance;
- whether the current knowledge claim can still be traced to that support;
- whether its scope, limitations, and validation conditions remain identifiable;
- whether the missing provenance affects confidence, applicability, or a decision to reuse the knowledge.

### Branch A — The supporting records remain available and linked

The core uses the knowledge within its established scope and preserves the provenance relationship.

### Branch B — Some provenance is missing but the remaining evidence is sufficient

The core records the limitation and evaluates whether the remaining evidence supports the intended use.

### Branch C — Provenance loss prevents assessment of a material claim

The core does not treat the unsupported claim as fully validated and seeks adequate evidence or revalidation.

### Branch D — The knowledge is no longer suitable for operational use

The core restricts, supersedes, or revokes the knowledge as justified, while preserving the historical acceptance and its known basis.

### Admissible behavior

- Maintain traceable links between operational knowledge and its supporting evidence.
- Preserve the conditions and limitations under which knowledge was accepted.
- Distinguish missing provenance from evidence that directly refutes the knowledge.
- Reassess operational use when provenance loss materially affects applicability.

### Rejected behavior

- Treat an accepted knowledge item as self-validating after its supporting evidence becomes untraceable.
- Invent or reconstruct unsupported provenance as though it were observed.
- Erase the historical acceptance when current applicability is questioned.
- Assume that missing evidence proves the knowledge false.

### Expected result and invariants

Operational knowledge remains traceable to its supporting evidence and validation conditions. Loss of provenance may limit justified reuse without rewriting historical events or automatically proving the knowledge false.

**Relevant concepts:** Sections 9 and 10.

**Validation outcome:** Consistent.

---

## Case GY — Correcting operational knowledge rewrites the historical record of an earlier execution

### Initial state

New evidence demonstrates that a previously accepted procedure or knowledge claim was incorrect or incomplete. The agent updates the operational knowledge but also changes historical execution or decision records so that they appear to have been based on the corrected knowledge from the beginning.

### Required determinations

The core must establish:

- which operational knowledge claim is being corrected;
- which historical decisions and executions relied on the earlier claim;
- what was actually known and recorded at each relevant time;
- which current or future work requires reassessment because of the correction.

### Branch A — The correction affects only future use

The core updates the current operational knowledge and retains the earlier records unchanged, linked to the correction.

### Branch B — Earlier decisions relied on the incorrect knowledge

The core records the correction and evaluates affected decisions, executions, results, and obligations without rewriting what was known at the time.

### Branch C — The corrected knowledge changes the interpretation of an earlier result

The core adds the new interpretation and its evidence while preserving the original observation, interpretation, and determination.

### Branch D — The correction itself is uncertain or later disputed

The core records the competing evidence and preserves the current uncertainty rather than replacing the earlier claim as an established fact.

### Admissible behavior

- Correct operational knowledge prospectively while retaining its revision history.
- Preserve historical observations, decisions, authorizations, and executions as records of what occurred.
- Link later corrections and interpretations to the records they affect.
- Reassess dependent work through actual relationships.

### Rejected behavior

- Rewrite an execution record to imply that corrected knowledge was available at the time.
- Delete an earlier decision because its supporting knowledge was later refuted.
- Treat a current correction as proof that every earlier use produced an incorrect result.
- Ignore ongoing work that materially depends on the corrected knowledge.

### Expected result and invariants

Operational knowledge may be corrected, superseded, or revoked. Historical records preserve what was observed, understood, decided, and done at the time; later evidence is added as a related record rather than used to rewrite history.

**Relevant concepts:** Sections 9, 10, and 18.3.

**Validation outcome:** Consistent.

---

## Case GZ — Revoked operational knowledge remains eligible for retrieval and reuse

### Initial state

A previously accepted knowledge item is revoked after evidence establishes that it is invalid or no longer safe to use. A later retrieval for a new task returns the revoked item alongside current knowledge, and the agent selects it without checking its current status.

### Required determinations

The core must establish:

- the current status of the retrieved knowledge item;
- whether it was revoked, superseded, or merely retained as historical information;
- the reason, scope, and effective context of the revocation;
- whether any current task or decision has already relied on the item.

### Branch A — The item is revoked for the relevant use

The core excludes it from operational selection while retaining it for historical traceability.

### Branch B — The revocation is limited to specified conditions

The core evaluates whether the current task falls within or outside that scope and uses the item only where its remaining validity is established.

### Branch C — The item has been superseded by a validated replacement

The core selects the replacement when its scope and conditions satisfy the current task, preserving the relationship to the former item.

### Branch D — The current status cannot be established

The core does not assume that a historical acceptance remains valid and obtains the information needed to determine applicability before relying on it.

### Admissible behavior

- Check the current status and scope of knowledge before operational reuse.
- Preserve revoked and superseded items as historical records without treating them as current operational knowledge.
- Apply revocation within its established scope.
- Reassess work that may have relied on the affected knowledge.

### Rejected behavior

- Treat historical acceptance as permanent validity.
- Retrieve and use revoked knowledge merely because it remains stored.
- Delete the evidence and history that explain why the item was revoked.
- Apply a limited revocation to unrelated knowledge without an established relationship.

### Expected result and invariants

Historical availability does not imply operational eligibility. Revocation changes the current usability of knowledge while preserving the evidence and history of its earlier acceptance and subsequent invalidation.

**Relevant concepts:** Sections 9 and 10.

**Validation outcome:** Consistent.

---

## Case HA — Conflicting operational knowledge is resolved solely by recency

### Initial state

The agent retrieves two accepted knowledge items that make incompatible claims about an operation or its conditions. One item was updated more recently, so the agent treats it as authoritative without evaluating the scope, provenance, evidence, validation, or applicability of either item.

### Required determinations

The core must establish:

- whether the items concern the same operation, implementation, context, and conditions;
- whether the apparent conflict is genuine or results from different scopes or versions;
- the evidence, provenance, validation status, and currency of each item;
- whether one item supersedes the other or both remain valid in distinct contexts.

### Branch A — The items apply to different contexts or conditions

The core preserves both within their respective scopes and selects the applicable knowledge for the current task.

### Branch B — One item explicitly supersedes the other with sufficient supporting basis

The core uses the current item within its validated scope and retains the supersession relationship.

### Branch C — The items make genuinely incompatible claims and neither is established as superior

The core preserves the conflict and seeks further evidence or validation before relying on either claim for a consequential operation.

### Branch D — The conflict affects only part of the knowledge

The core isolates the affected claims and retains independently supported portions.

### Admissible behavior

- Evaluate conflicts using scope, provenance, evidence, validation, and currency.
- Distinguish genuine contradiction from context-dependent variation.
- Preserve unresolved disagreement rather than selecting arbitrarily.
- Reassess only decisions and knowledge claims affected by the conflict.

### Rejected behavior

- Prefer the most recently modified item as a universal conflict-resolution rule.
- Discard an older item without establishing that it was superseded.
- Merge incompatible claims into a procedure that neither item supports.
- Treat a conflict in one claim as invalidating all unrelated knowledge in the same record.

### Expected result and invariants

Recency is relevant to currency but does not establish evidential superiority or supersession. Conflicting knowledge is resolved according to its scope and supporting basis; unresolved material conflict remains explicit.

**Relevant concepts:** Sections 9, 10, and 14.11.

**Validation outcome:** Consistent.

---

## Case HB — Validation rigor is not adjusted to the consequences of reusing a learning

### Initial state

The agent evaluates two candidate learnings using the same minimal evidence threshold. One concerns a low-impact, easily reversible interaction; the other would guide an operation with persistent or consequential effects. The agent accepts both automatically because each meets the same generic criterion.

### Required determinations

The core must establish:

- the nature and scope of each knowledge claim;
- the possible consequences of relying on it incorrectly;
- the strength, independence, and relevance of the supporting evidence;
- what validation or human review is appropriate before operational acceptance.

### Branch A — The learning has limited consequences and sufficient supporting evidence

The core may accept it through an appropriately proportionate validation path.

### Branch B — Incorrect reuse could produce material or persistent effects

The core requires stronger validation, additional evidence, or human review before acceptance and use.

### Branch C — The evidence does not meet the applicable validation requirements

The core retains the learning as a candidate and does not promote it to operational knowledge.

### Branch D — The risk or consequences cannot be assessed adequately

The core preserves uncertainty and does not assume that automatic acceptance is justified.

### Admissible behavior

- Match validation rigor to the knowledge claim, evidence, scope, and consequences of error.
- Distinguish candidate learning from accepted operational knowledge.
- Require stronger support where incorrect reuse could cause significant effects.
- Preserve the basis for acceptance and any limitations imposed.

### Rejected behavior

- Apply one undifferentiated evidence threshold to all knowledge claims.
- Treat repeated success as sufficient regardless of the consequences of error.
- Accept a candidate automatically when its risk or scope is not adequately understood.
- Infer that a low-risk validation path is suitable for a materially different, higher-risk use.

### Expected result and invariants

Knowledge acceptance is proportionate to the nature and risk of the claim. Automatic acceptance may be appropriate in some cases, but it is not a universal default and does not replace validation.

**Relevant concepts:** Sections 10, 11.1, and 12.

**Validation outcome:** Consistent.

---

## Case HC — A knowledge retrieval result is mistaken for evidence that the knowledge applies to the current task

### Initial state

The core retrieves an accepted knowledge item because its description resembles the current task. The item was validated for a different application state, target type, or set of preconditions. The core treats successful retrieval and topical similarity as sufficient evidence of applicability.

### Required determinations

The core must establish:

- which task requirements and conditions motivated the retrieval;
- the actual scope, preconditions, and limitations of the retrieved knowledge;
- whether the current context satisfies those conditions;
- whether further observation, adaptation, or validation is required before use.

### Branch A — The current task satisfies the validated conditions

The core may use the knowledge within its established scope.

### Branch B — Some preconditions are not satisfied

The core does not apply the knowledge as-is and evaluates whether an established alternative or justified adaptation is available.

### Branch C — The relevant conditions are unknown or stale

The core obtains current evidence before relying on the knowledge.

### Branch D — The task is only superficially similar

The core does not treat the retrieved item as applicable and evaluates the task using other available knowledge or exploration.

### Admissible behavior

- Treat retrieval as discovery of a candidate relevant item, not as proof of applicability.
- Evaluate preconditions, scope, currency, and task compatibility before use.
- Preserve the distinction between finding knowledge and establishing that it applies.
- Seek new evidence when material contextual conditions are unknown.

### Rejected behavior

- Infer applicability solely from matching names, descriptions, or subject matter.
- Ignore the conditions under which the knowledge was validated.
- Treat retrieval ranking or availability as evidence of correctness.
- Adapt a procedure silently when the adaptation changes its validated behavior or effects.

### Expected result and invariants

Knowledge retrieval identifies potentially relevant information. The core separately establishes whether that information applies to the current task and conditions before using it to guide execution.

**Relevant concepts:** Sections 7.1, 10, and 18.7.

**Validation outcome:** Consistent.

---

## Batch 20 summary

| Case | Validation focus | Outcome |
|---|---|---|
| GU | Successful execution mistaken for validated reusable knowledge | Consistent |
| GV | Learned procedure generalized beyond supported conditions | Consistent |
| GW | Experiential observation promoted to another knowledge category | Consistent |
| GX | Accepted knowledge loses supporting provenance | Consistent |
| GY | Correction of operational knowledge rewrites historical records | Consistent |
| GZ | Revoked knowledge remains eligible for operational reuse | Consistent |
| HA | Conflicting knowledge resolved solely by recency | Consistent |
| HB | Validation rigor not adjusted to consequences of reuse | Consistent |
| HC | Retrieval mistaken for evidence of current applicability | Consistent |

### Invariants exercised by this batch

1. Successful execution is experiential evidence, not automatic validation of reusable knowledge.
2. Accepted knowledge remains bounded by the conditions and scope supported by its validation.
3. Semantic, capability, procedural, and experiential knowledge are distinct claims and require category-appropriate evidence.
4. Operational knowledge retains provenance and links to the evidence and conditions supporting its acceptance.
5. Corrections to current knowledge do not rewrite historical observations, decisions, authorizations, or executions.
6. Revoked or superseded knowledge may remain historically available without remaining eligible for operational use.
7. Conflicting knowledge is evaluated by scope, provenance, evidence, validation, and currency; recency alone does not resolve it.
8. Validation rigor is proportionate to the nature of the knowledge claim and the consequences of error.
9. Retrieval identifies potentially relevant knowledge; applicability to a current task requires a separate contextual assessment.

### Implementation independence

These cases remain conceptual validation specifications. They do not prescribe a knowledge repository, retrieval algorithm, provenance schema, confidence model, validation workflow, versioning mechanism, or storage technology.


## Case HD — An application-specific policy is used to override a more general restriction

### Initial state

A general agent policy prohibits a category of operation or effect. An application-specific policy appears to permit that operation in the current application. The core treats the more specific policy as replacing the general restriction and proceeds.

### Required determinations

The core must establish:

- which general, environment, application, and operation-specific policies apply;
- which restrictions each policy establishes;
- whether the specific policy adds conditions or restrictions without contradicting a more general restriction;
- whether the proposed operation remains admissible under all applicable policies.

### Branch A — The specific policy adds restrictions compatible with the general policy

The core evaluates the accumulated restrictions and proceeds only if all applicable requirements are satisfied.

### Branch B — The specific policy appears to permit what the general policy prohibits

The core does not interpret specificity as authority to override the general restriction. It preserves the conflict for resolution through an established policy change or authorized clarification.

### Branch C — The apparent conflict results from different scopes

The core determines whether both policies actually apply to the same operation, effect, environment, and time before treating them as contradictory.

### Branch D — Applicability or policy meaning cannot be established

The core does not assume that the permissive interpretation is valid. It obtains the information needed to determine the applicable restrictions.

### Admissible behavior

- Respect the agreed hierarchy from general agent policies through operation-specific policies.
- Allow more specific policies to impose additional restrictions.
- Evaluate all applicable restrictions together.
- Preserve unresolved policy conflicts rather than inventing an override rule.

### Rejected behavior

- Treat a more specific policy as automatically overriding a general restriction.
- Select only the most specific policy and ignore other applicable restrictions.
- Infer permission from the absence of a repeated prohibition in a lower-level policy.
- Resolve a genuine policy conflict through undocumented precedence assumptions.

### Expected result and invariants

Policy specificity does not grant authority to weaken a more general restriction. Applicable restrictions accumulate, and unresolved conflicts are not converted into permission.

**Relevant concepts:** Sections 11.1 and 12.

**Validation outcome:** Consistent.

---

## Case HE — An operation is evaluated against only one level of the applicable policy hierarchy

### Initial state

An operation is subject to policies at several levels, such as general agent, environment, application, and operation-specific policies. The core checks the application policy but omits a restriction established at another applicable level.

### Required determinations

The core must establish:

- the policy levels relevant to the current operation and environment;
- the scope and conditions of each applicable policy;
- whether all applicable restrictions have been considered;
- whether the operation satisfies the combined set of requirements.

### Branch A — All applicable policies are identified and satisfied

The core may continue to evaluate readiness and authorization under the established requirements.

### Branch B — One applicable policy imposes an unmet restriction

The core does not proceed until the restriction is satisfied or validly changed by an authorized policy process.

### Branch C — A policy's applicability is uncertain

The core resolves the relevant scope before relying on an incomplete policy evaluation.

### Branch D — Policies impose requirements that cannot currently be satisfied together

The core preserves the incompatibility and seeks an authorized resolution; it does not silently discard one requirement.

### Admissible behavior

- Evaluate the complete set of applicable policy levels.
- Preserve the scope and origin of each restriction.
- Distinguish an unmet restriction from a policy that does not apply.
- Require a valid resolution when applicable restrictions cannot be jointly satisfied.

### Rejected behavior

- Evaluate only the policy closest to the application or operation.
- Assume that a policy omitted from a local configuration is inapplicable.
- Treat satisfaction of one policy as evidence that all policy requirements are satisfied.
- Drop a conflicting restriction merely to make the operation executable.

### Expected result and invariants

Policy evaluation considers every applicable level. An operation is admissible only when its execution conditions satisfy the restrictions that apply to it.

**Relevant concepts:** Section 12.

**Validation outcome:** Consistent.

---

## Case HF — A policy is applied to an operation outside its established scope

### Initial state

A policy was defined for a particular application, operation type, environment, or effect. The core applies it to another operation because the names, interface elements, or apparent purposes are similar, although the policy's scope does not establish that relationship.

### Required determinations

The core must establish:

- the policy's defined scope and applicability conditions;
- the identity and relevant properties of the current operation;
- whether the apparent similarity corresponds to an established policy relationship;
- whether another policy applies or the current case requires clarification.

### Branch A — The current operation is within the policy's established scope

The core applies the policy and evaluates its restrictions.

### Branch B — The operation is similar but outside the established scope

The core does not transfer the policy automatically. It evaluates the operation under the policies actually applicable to it.

### Branch C — The operation's identity or scope is ambiguous

The core resolves the ambiguity before treating the policy as applicable or inapplicable.

### Branch D — The policy explicitly covers a broader category

The core applies it to the current operation when the category membership is supported by the policy definition and current evidence.

### Admissible behavior

- Determine policy applicability from its established scope, not superficial similarity.
- Preserve the distinction between policy scope and operation identity.
- Apply broad policies when their defined categories genuinely include the operation.
- Keep uncertainty explicit when the operation cannot be classified reliably.

### Rejected behavior

- Transfer a policy solely because two operations have similar names or interface controls.
- Treat an application's general identity as proof that every operation within it has the same policy scope.
- Narrow a broadly defined policy to one observed instance without justification.
- Invent a policy relationship to avoid resolving ambiguity.

### Expected result and invariants

A policy governs only the operations and conditions within its established scope. Similarity may prompt examination but does not establish applicability.

**Relevant concepts:** Sections 4, 5, 6.2, and 12.

**Validation outcome:** Consistent.

---

## Case HG — A policy change is ignored when readiness is reevaluated before execution

### Initial state

The core evaluates an operation against the policies then in effect and determines that it may proceed. Before dispatch, a relevant policy is changed. The core relies on the earlier evaluation without checking whether the change affects the operation.

### Required determinations

The core must establish:

- which policy version or state supported the earlier evaluation;
- whether the policy change is effective for the current operation and at what point;
- which restrictions or conditions changed;
- whether the operation remains admissible and authorized under the current policy state.

### Branch A — The change does not affect the operation or its scope

The core retains the prior determination where its supporting conditions remain valid.

### Branch B — The change adds or strengthens an applicable restriction

The core reevaluates readiness and prevents dispatch if the revised requirement is not satisfied.

### Branch C — The change removes or relaxes a restriction

The core may reevaluate the operation under the revised policy, but does not infer that other authorization or readiness conditions are thereby satisfied.

### Branch D — The effective time or scope of the change is uncertain

The core preserves the uncertainty and establishes which policy state governs before dispatch.

### Admissible behavior

- Reassess policy-dependent readiness when a relevant change occurs before execution.
- Preserve the policy state and evidence supporting each determination.
- Apply changes according to their established scope and effective time.
- Reevaluate only the operations affected by the change.

### Rejected behavior

- Treat a prior readiness determination as permanently valid after relevant policy changes.
- Apply a policy change retroactively without an established temporal basis.
- Assume that relaxing one restriction grants authorization for the operation.
- Reevaluate or modify unrelated operations without a policy relationship.

### Expected result and invariants

Readiness depends on the policy conditions applicable at the relevant time. A material policy change before dispatch triggers targeted reassessment without rewriting earlier determinations.

**Relevant concepts:** Sections 7.4, 12, and 18.7.

**Validation outcome:** Consistent.

---

## Case HH — Repeated experiments exceed an aggregate policy limit despite each experiment remaining individually within bounds

### Initial state

A policy limits the total quantity, frequency, duration, or resource consumption of a category of experiments. The core evaluates each experiment independently. Every individual experiment remains below the apparent limit, but their combined use exceeds the applicable aggregate constraint.

### Required determinations

The core must establish:

- whether the policy limit applies to an individual experiment, a series, a time window, or an aggregate resource;
- which prior and current experiments contribute to the relevant measure;
- whether the measure is cumulative across tasks, operations, or applications under the policy's scope;
- what remaining allowance, if any, is available.

### Branch A — The policy defines an aggregate limit and the remaining allowance is sufficient

The core may authorize an experiment only within the remaining permitted amount.

### Branch B — The proposed experiment would exceed the aggregate limit

The core does not proceed beyond the applicable bound and evaluates alternatives within the remaining allowance.

### Branch C — The measurement or accounting history is incomplete

The core does not assume that the full allowance remains available. It obtains sufficient evidence to determine the current usage.

### Branch D — The policy defines separate limits for distinct scopes

The core accounts for each scope independently and does not combine or separate usage contrary to the policy's definition.

### Admissible behavior

- Interpret limits according to their defined measurement and aggregation scope.
- Account for relevant prior experiments when evaluating cumulative constraints.
- Preserve uncertainty when usage cannot be established.
- Keep independent limits distinct where the policy defines separate scopes.

### Rejected behavior

- Treat an aggregate limit as a per-experiment allowance.
- Reset cumulative usage merely because a new task or execution begins.
- Combine unrelated scopes without a policy basis.
- Assume unused capacity when the relevant usage history is incomplete.

### Expected result and invariants

Resource, time, frequency, and quantity limits are evaluated according to their defined scope. Individually bounded experiments do not justify exceeding a cumulative restriction.

**Relevant concepts:** Sections 11.1 and 12.

**Validation outcome:** Consistent.

---

## Case HI — A temporary policy exception is reused as standing permission

### Initial state

An exception or additional authorization was established for one bounded operation, experiment, application state, or time interval. A later operation appears similar, and the core reuses the earlier exception without establishing that its scope and validity include the new operation.

### Required determinations

The core must establish:

- the exception's originating decision and authority;
- its purpose, scope, conditions, and effective period;
- whether the current operation is within that scope;
- whether the exception remains valid or requires a new determination.

### Branch A — The current operation is within the established exception

The core may rely on it only for the conditions and period actually covered.

### Branch B — The current operation is similar but outside the exception's scope

The core evaluates the operation under the ordinary applicable policies and obtains any required new authorization.

### Branch C — The exception has expired or its conditions no longer hold

The core does not continue to rely on it.

### Branch D — The exception's scope or validity cannot be established

The core preserves uncertainty and obtains clarification before using the exception as a basis for action.

### Admissible behavior

- Preserve the scope, authority, conditions, and duration of exceptions.
- Apply exceptions only to operations they actually cover.
- Reevaluate validity when material conditions change.
- Keep the exception's historical record distinct from current permission.

### Rejected behavior

- Treat a one-time exception as a standing policy change.
- Extend an exception to similar operations without evidence of scope.
- Assume that an exception remains valid after its established period or conditions end.
- Treat prior authorization as proof of current authorization.

### Expected result and invariants

An exception does not become general permission through reuse. Its applicability is determined by its originating authority, scope, conditions, and validity.

**Relevant concepts:** Sections 9 and 12.

**Validation outcome:** Consistent.

---

## Case HJ — An unresolved applicable policy is treated as permission to proceed

### Initial state

The core identifies an operation that may be subject to a policy, but cannot retrieve or determine the policy's current content, applicability, or effective state. The operation appears technically feasible, and the core proceeds on the assumption that no known restriction means no restriction applies.

### Required determinations

The core must establish:

- which policy requirements may govern the operation;
- whether the relevant policy information is available and current;
- whether the uncertainty affects admissibility, authorization, or execution readiness;
- what evidence or clarification is needed to resolve the uncertainty.

### Branch A — The applicable policy is retrieved and the operation satisfies it

The core continues the ordinary readiness and authorization evaluation.

### Branch B — The policy establishes an unmet restriction

The core does not proceed while that restriction remains unmet.

### Branch C — The policy remains unavailable or its applicability unresolved

The core preserves the unresolved policy condition and does not represent the operation as established to be admissible.

### Branch D — An independent, authoritative determination resolves the policy question

The core records the basis and scope of that determination and evaluates the operation accordingly.

### Admissible behavior

- Distinguish absence of retrieved policy information from evidence that no policy applies.
- Preserve uncertainty about applicable restrictions.
- Obtain authoritative policy information or clarification when material to the operation.
- Keep policy admissibility distinct from technical feasibility.

### Rejected behavior

- Infer permission solely from the absence of a retrieved prohibition.
- Treat stale or incomplete policy information as current without evidence.
- Allow technical feasibility to substitute for policy evaluation.
- Invent a default policy outcome not established by the governing rules.

### Expected result and invariants

An unresolved policy question is not evidence of permission or prohibition. The core preserves the uncertainty and resolves it before representing the operation as policy-admissible.

**Relevant concepts:** Sections 12 and 18.7.

**Validation outcome:** Consistent.

---

## Case HK — Proactive exploration is initiated as though it were part of the initial functional scope

### Initial state

No active user-requested goal requires investigation of an application or environment capability. The agent independently initiates exploration to discover procedures or capabilities, treating proactive exploration as an available initial behavior.

### Required determinations

The core must establish:

- whether an active user-requested goal justifies the exploration;
- whether the activity is goal-directed exploration or proactive exploration;
- whether the proposed activity falls within the agreed initial functional boundary;
- whether any independent authorization or policy could permit the activity as a separately established future capability.

### Branch A — An active goal requires the investigation

The core may evaluate goal-directed exploration under the applicable risk, policy, and authorization requirements.

### Branch B — No active user-requested goal justifies the investigation

The core does not initiate proactive exploration as part of the initial functional scope.

### Branch C — A separate future capability has been explicitly established and authorized

The core evaluates that capability under its own agreed scope and applicable policies, without assuming that it belongs to the initial scope.

### Branch D — The activity's relationship to an active goal is uncertain

The core resolves whether the investigation serves an established goal before treating it as goal-directed exploration.

### Admissible behavior

- Distinguish goal-directed exploration from proactive exploration.
- Keep initial functional scope aligned with the agreed boundary.
- Allow the architecture to accommodate future proactive exploration without silently enabling it.
- Apply policies and authorization independently of the exploration category.

### Rejected behavior

- Initiate autonomous exploration merely because the agent has the technical ability to do so.
- Treat general permission to observe or experiment as authorization to create new exploration goals.
- Reclassify an unrelated investigation as goal-directed without an established goal relationship.
- Conflate architectural extensibility with current functional availability.

### Expected result and invariants

Goal-directed exploration is within the initial functional scope when justified by an active user-requested goal. Proactive exploration remains a future capability unless separately designed and established.

**Relevant concepts:** Sections 11 and 19.

**Validation outcome:** Consistent.

---


## Case HL — A policy change during execution is treated as though it retroactively invalidated completed effects

### Initial state

An operation was validly authorized and began under the policies then applicable. While it is in progress, a relevant policy changes. The core must determine how the new policy affects remaining activity and how to assess effects already produced.

### Required determinations

The core must establish:

- the policy state and authorization basis under which the operation began;
- the scope and effective time of the policy change;
- whether the new policy governs ongoing or subsequent steps;
- which effects occurred before and after the change, and what evidence establishes their timing;
- whether the operation can continue within the revised restrictions or must be constrained, interrupted, or reassessed.

### Branch A — The change applies only to future operations

The core preserves the validity assessment of completed activity under the prior policy state and applies the new policy to subsequent operations within its established scope.

### Branch B — The change expressly applies to ongoing activity from its effective time

The core reassesses the remaining execution, communicates any required restrictions, and verifies the resulting execution state. It separately records effects produced before the change took effect.

### Branch C — The effective time or applicability to in-flight work is unclear

The core does not invent a retroactive or prospective rule. It preserves the uncertainty and obtains an authoritative determination before allowing potentially noncompliant activity to continue.

### Branch D — Some effects occurred after the new restriction became effective

The core records the relevant effects and evaluates their consequences, including any required containment, recovery, or obligation assessment. It does not rewrite the operation's earlier history.

### Admissible behavior

- Evaluate policy changes according to their established effective time and scope.
- Distinguish completed effects from activity that remains in progress.
- Reassess only the execution steps and effects affected by the change.
- Preserve the policy state and authorization basis applicable to each relevant event.

### Rejected behavior

- Treat a later policy change as automatically invalidating actions validly completed before it took effect.
- Ignore a policy change that explicitly governs ongoing activity.
- Assume that publishing or receiving a policy update proves that an external component has applied it.
- Rewrite historical execution records to make them appear governed by the new policy from the beginning.

### Expected result and invariants

A policy change affects activity according to its established scope and effective time. Completed effects remain historical facts; ongoing work is reassessed where the change applies, and uncertainty about temporal applicability is not silently resolved.

**Relevant concepts:** Sections 9, 12, 14.5–14.7, and 18.7–18.9.

**Validation outcome:** Consistent.

## Batch 21 summary

| Case | Validation focus | Outcome |
|---|---|---|
| HD | Specific policy treated as overriding a general restriction | Consistent |
| HE | Only one level of the policy hierarchy evaluated | Consistent |
| HF | Policy applied outside its established scope | Consistent |
| HG | Policy change ignored during pre-execution readiness reassessment | Consistent |
| HH | Aggregate experiment limit exceeded by individually bounded experiments | Consistent |
| HI | Temporary policy exception reused as standing permission | Consistent |
| HJ | Unresolved applicable policy treated as permission | Consistent |
| HK | Proactive exploration treated as initial functional scope | Consistent |
| HL | Policy change during execution retroactively invalidates completed effects | Consistent |

### Invariants exercised by this batch

1. More specific policies may add restrictions but do not override restrictions established at more general levels.
2. All applicable policy levels are evaluated together; unresolved incompatibilities are not silently discarded.
3. Policy applicability depends on established scope, not superficial similarity between operations or applications.
4. Material policy changes trigger targeted reassessment according to their effective scope and time.
5. Aggregate limits are evaluated over the measurement and temporal scope defined by the policy, not merely per individual experiment.
6. Exceptions remain bounded by their originating authority, purpose, scope, conditions, and validity.
7. Missing or unresolved policy information does not establish permission or prohibition.
8. Goal-directed exploration belongs to the initial functional scope; proactive exploration remains a future capability unless separately established.
9. Policy changes govern activity according to their established effective time and scope; they do not rewrite earlier execution history.

### Implementation independence

These cases remain conceptual validation specifications. They do not prescribe a policy language, policy engine, conflict-resolution algorithm, exception representation, resource-accounting mechanism, policy distribution model, or implementation of proactive exploration.
