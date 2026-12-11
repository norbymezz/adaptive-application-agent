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
