# Concepts and Terminology

This document records the project's current conceptual model. It describes intended behavior and architectural distinctions; it does not prescribe a programming language, framework, data schema, or implementation strategy.

Terms marked as proposals remain open to refinement. A conceptual agreement must not be mistaken for an implementation decision.

## 1. General model

The agent receives information through one or more interaction modalities, interprets a goal, observes the relevant application context, resolves the goal into operations it knows how to perform, executes authorized actions, verifies their effects, and records the experience.

A useful high-level cycle is:

`observe → interpret → act → verify → record`

The cycle may repeat. Verification can reveal that the initial interpretation was incomplete, that an application is in an unexpected state, or that an alternative procedure is required.

## 2. Modality-independent core

The agent's core must be independent of both:

- **Input and communication modalities:** voice, text, images, camera input, gestures, or other ways of expressing intent and providing context.
- **Application interaction mechanisms:** UI Automation, keyboard, mouse, APIs, or other ways of observing and controlling an application.

The core receives a representation of the user's intent and relevant context, rather than processing modality-specific raw signals as a requirement of its general logic. The origin of an input may be retained as metadata when relevant, but it must not determine the core's general behavior.

Likewise, the core decides what outcome to pursue and how to resolve it at the semantic level; it does not directly depend on a particular application's controls or a particular execution mechanism.

This independence does not mean the core has no dependencies. It requires general contracts through which external components can provide observations, expose capabilities, receive execution requests, and return results and evidence. The nature and technical form of those contracts remain open.

This separation allows input modalities and application-control mechanisms to evolve independently and permits the same core to be reused with different interfaces and environments.

## 3. Core responsibilities and external components

The following is an agreed conceptual allocation of responsibilities, not a decision about packages, processes, or deployment boundaries.

### 3.1 Core responsibilities

The core is responsible for the general logic that turns goals into resolved and verifiable work. Its responsibilities include:

- **Intent interpretation:** understand the intended outcome from the normalized input representation.
- **Goal management:** maintain the goal and its completion conditions.
- **Context management:** maintain the relevant understanding of the environment and application state.
- **Capability model:** reason about operations available in the current application and their conditions.
- **Planning:** select operations and procedures to pursue the goal.
- **Adaptation:** revise a procedure when observations, failures, or changed conditions require it, without losing sight of the original goal.
- **Coordination:** organize execution, intermediate steps, and results.
- **Authorization decisions:** apply the relevant permission and policy constraints before an action is performed.
- **Verification:** evaluate evidence to determine whether an operation and the overall goal succeeded.
- **Learning:** derive, evaluate, and manage candidate knowledge from observations and experience.

The core may request external components to perform perception or execution. It need not implement the low-level mechanisms itself.

### 3.2 External components

External components connect the core to users, applications, and the environment. Conceptual examples include:

- communication interfaces for voice, text, images, and gestures;
- perception components for visual, audio, and system-state observations;
- application adapters that expose application-specific capabilities and context;
- execution mechanisms such as UI Automation, keyboard, mouse, and APIs;
- external information sources.

These components provide observations, capabilities, and execution results through general contracts. Application-specific details should remain outside the core's general logic.

### 3.3 Supporting services

Persistence, event distribution, and background scheduling may be provided by supporting services or other components. Their exact boundaries and implementations have not been decided.

The conceptual responsibility for learning belongs to the agent's core, while storage and retrieval of knowledge may be delegated. This separates what the agent must know how to do from where and how its knowledge is stored.

## 4. Three levels of action and operation

The system distinguishes three conceptual levels:

### 4.1 Elementary actions

Elementary actions are the smallest interactions that the execution system can perform and reason about as individual units.

Examples include:
- pressing a key or key combination;
- typing a string;
- clicking, double-clicking, or right-clicking;
- moving or dragging the pointer;
- focusing a window;
- selecting or activating an interface control;
- opening a menu.

An elementary action is not necessarily tied to screen coordinates. For example, clicking at a coordinate, activating a control identified by its accessible name, and sending a keyboard shortcut are different ways of interacting with an application.

A useful conceptual description of an action includes:
- identity;
- target application and relevant context;
- interaction modality or mechanism;
- target and parameters;
- preconditions;
- expected effect;
- means of verification.

This is a conceptual checklist, not an adopted data structure.

### 4.2 Semantic operations

A semantic operation expresses what the user or system wants to accomplish, independently of the low-level interaction used to achieve it.

Examples:
- `document.save`;
- `text.insert`;
- `window.activate`;
- `menu.open`.

A semantic operation may map to different elementary actions depending on the application and its current state.

For example, `document.save` might use `Ctrl+S` in one application, a menu command in another, or an application API where available. The operation is the same at the conceptual level; its implementation is context-dependent.

### 4.3 Procedures

A procedure is an ordered or conditional composition of elementary actions and, where appropriate, other operations.

A procedure may include:
- steps and their ordering;
- preconditions;
- intermediate observations;
- branching or alternative paths;
- expected effects;
- verification points;
- recovery or failure handling.

For example, a conceptual “Save As” procedure could:
1. invoke the application's Save As interaction;
2. verify that the expected dialog appeared;
3. enter a file name;
4. choose or confirm a location;
5. confirm the operation;
6. verify that the file was saved as intended.

This example describes behavior, not a final implementation or a universal sequence of inputs.

A procedure is not the same as the goal it serves. If a procedure fails or becomes unavailable, the agent should be able to consider an alternative while preserving the original goal and its completion conditions.

## 5. General action catalog and application-specific implementations

The system should maintain a distinction between a general catalog of action and operation concepts and the implementations available in particular applications.

The general catalog describes recognizable operations without assuming that every application supports them or performs them in the same way.

Application-specific knowledge associates an operation with one or more ways to perform it in a given application and context. The same elementary input can have different meanings depending on the active application, focused control, and interface state. Therefore, a key combination alone is not enough to determine the semantic operation.

At runtime, the system should resolve an intended operation against:
- the target application;
- the observed interface and current state;
- the application's known capabilities;
- the available implementation alternatives;
- the relevant preconditions and authorization.

An application may have a known general operation for which no implementation has yet been discovered or validated. The absence of an implementation should be represented as a limitation, not hidden by assuming that the operation is available.

Adding support for another application should primarily involve discovering, validating, and registering its capabilities and operation mappings, rather than changing the general meaning of the core catalog.

The exact representation, storage, discovery protocol, and resolution algorithm remain implementation decisions.

## 6. Capability model

A **capability** is a functional possibility belonging to an application, operating environment, service, device, or other system. It describes what that system can do, not how the function is invoked.

A capability is distinct from:
- an **access mechanism**, which provides a way to invoke it, such as a user-interface control, keyboard shortcut, API, or system service;
- an **operation**, which expresses a semantic task to be accomplished using one or more capabilities;
- a **procedure**, which describes a concrete strategy or sequence for carrying out an operation.

Different access mechanisms may expose the same capability. A capability may also be available through different providers.

### 6.1 Abstract capabilities, implementations, and providers

The model distinguishes:
- **Abstract capability:** the semantic function, independent of a particular provider or implementation.
- **Implementation:** a concrete way of providing that capability.
- **Provider:** the application, service, operating environment, device, or component that exposes the implementation.

A capability may be offered by multiple providers. The same abstract capability may therefore have several implementations, with different behavior, constraints, and guarantees.

Capabilities are not limited to applications. They may belong to the operating environment, an external service, a device, or another resource. The model should not attribute a general capability exclusively to whichever application happens to expose one way of using it.

### 6.2 Semantic contract

An abstract capability is described by a semantic contract. At a minimum, the contract identifies:
- **Purpose:** the function or outcome the capability provides.
- **Inputs:** information, parameters, and resources it requires.
- **Expected result:** what it is intended to produce.
- **Preconditions:** conditions that must hold before use.
- **Postconditions:** conditions expected to hold after successful use.
- **Effects:** changes it may cause in the environment.
- **Scope:** the resources or parts of the environment affected.
- **Persistence:** whether effects are temporary or persistent.
- **Reversibility:** whether effects can be undone and under what conditions.
- **Risks:** foreseeable adverse consequences and relevant limitations.

Requirements in a contract may be **essential**, **conditional**, or **optional**. Whether an optional or conditional requirement matters depends on the current task. A capability implementation may therefore be suitable for one task and unsuitable for another, even when both tasks refer to the same abstract capability.

The contract describes what is provided and guaranteed, not the mechanism or procedure used to provide it.

### 6.3 Capability behavior and structure

Capabilities may be:
- **Observational:** obtain information without intentionally modifying the observed environment.
- **Actuating:** produce effects or modifications.
- **Hybrid:** combine observation and actuation.

This classification describes behavior, not complexity. Capabilities of any behavioral kind may be elementary or composite.

The model distinguishes three structural relationships:
- **Composition:** a complex capability is formed from other capabilities.
- **Dependency:** a capability requires other capabilities, resources, or conditions to be available.
- **Specialization:** a capability is a more specific variant of a general capability and may add constraints, parameters, or guarantees.

These relationships are not interchangeable. Composition describes functional structure; dependency describes requirements for use; specialization describes a semantic relationship between general and more specific capabilities.

Dependencies may be:
- **Mandatory:** all stated requirements must be satisfied.
- **Alternative:** one of several possible dependencies is sufficient.
- **Conditional:** required only when a specified condition applies.
- **Optional:** improves or extends the result but is not required for the operation to proceed.

Dependencies may concern other capabilities, contextual conditions, resources, or authorization.

### 6.4 Parameters

A capability may accept parameters without each parameter combination becoming a different capability.

A parameter may define:
- its type or value domain;
- whether it is required or optional;
- allowed ranges or other constraints;
- a default value, if applicable;
- dependencies on other parameters.

Parameter constraints are considered when evaluating whether an implementation can satisfy a particular task. For example, providers of a document-export capability may support different output formats.

Each parameter value should retain its provenance. Possible sources include:
- an explicit current user instruction;
- the active task's instructions or constraints;
- the observed context;
- a previously established user preference;
- agent knowledge or a proposed default;
- a value or constraint imposed by the provider.

The system should distinguish explicit values from inferred or provider-supplied values. It should not silently fill a parameter when doing so could materially change the result or create significant consequences.

When values conflict, the conceptual precedence is:
1. explicit current user instruction;
2. instructions and constraints of the active task;
3. previously established explicit preferences;
4. values inferred from context;
5. agent or provider defaults.

Safety and authorization constraints are independent of this precedence and cannot be overridden by a parameter preference.

Missing or ambiguous parameters should be handled according to their criticality:
- **Non-critical:** may be inferred or defaulted when evidence is sufficient.
- **Relevant:** may be proposed, with its inferred nature made clear.
- **Critical:** requires explicit definition or user confirmation.

Criticality depends on the impact on the result, risk, and reversibility.

### 6.5 Capability knowledge and validation

The model distinguishes the existence of a capability from what the agent knows about it and from whether it can be used now.

The agent's epistemic status for a capability may include:
- **Unknown:** the agent has no relevant information.
- **Hypothesized:** the agent infers that the capability may exist.
- **Identified:** evidence supports that the capability exists.
- **Characterized:** the agent has information about its semantic contract and conditions.
- **Validated:** evidence supports that a particular implementation satisfies the relevant contract.

These statuses need not form a strictly linear progression. A capability may be identified without being fully characterized.

Validation applies to a concrete implementation, not automatically to every implementation of the abstract capability. Its scope must retain relevant conditions, such as provider, application or service version, environment, parameters, and other circumstances that affect the result.

Compatibility is evaluated against the requirements of the current task:
- **Full compatibility:** the implementation satisfies all applicable requirements.
- **Partial compatibility:** it satisfies some requirements but not all.
- **Incompatibility:** it fails one or more essential requirements.

An implementation that is only partially compatible may still be suitable when the unmet requirements are optional or irrelevant to the current task. The agent must not present it as fully compatible or conceal material limitations.

### 6.6 Discovery and evidence

Capabilities may be discovered through different sources:
- **Declaration:** a provider describes the capabilities it offers.
- **Inspection:** the agent examines interfaces, controls, APIs, or other structures.
- **Observation:** the agent infers capabilities from observed behavior.
- **Experimentation:** the agent performs controlled tests.
- **Knowledge transfer:** the agent applies relevant knowledge acquired from other providers or contexts.

No discovery source has absolute authority. Claims about capabilities should retain their provenance and supporting evidence, and confidence should reflect the quality and scope of that evidence.

A declaration or observation may identify a candidate capability without proving that a particular implementation satisfies its contract. That requires appropriate characterization and validation.

### 6.7 Dynamic availability

Availability is a contextual and time-dependent condition, not a permanent property of an abstract capability.

The model distinguishes:
- **Known availability:** historical or learned information that an implementation was available under stated conditions.
- **Observed availability:** evidence that it was available at a particular time.
- **Availability for execution:** a current determination that it can be used in the context of the active task.

Historical evidence may guide a new assessment but does not replace it. Changes in application state, permissions, resources, provider behavior, or environment may invalidate a previous availability determination.

## 7. Contextual resolution and selection of execution alternatives

An operation expresses the semantic result to be achieved. It may use one or more abstract capabilities and may have multiple possible ways of being realized. A procedure describes one concrete way to carry it out.

The same operation may be realized through different providers, implementations, mechanisms, or combinations of capabilities. The core should preserve this semantic independence and select among alternatives according to the active task and context.

### 7.1 Contextual relevance

The agent should not enumerate every technically possible way to achieve an outcome. It should first consider alternatives that are relevant to the immediate context.

Relevant context may include:
- the active application, window, document, and application state;
- the current task, goal, and operations in progress;
- the environment, available resources, services, and capabilities;
- the user's current instructions and established preferences;
- relevant prior experience and knowledge.

The immediate context determines the initial set of alternatives. The agent may broaden the search when contextually relevant alternatives are unavailable or insufficient, when the task requires it, or when the user explicitly requests a broader scope.

Context guides interpretation and constrains alternatives by default, but it does not override an explicit user instruction that legitimately broadens the task.

### 7.2 Evaluating alternatives

Alternatives should be evaluated for:
- relevance to the task and immediate context;
- satisfaction of essential and applicable optional requirements;
- implementation compatibility and supporting evidence;
- current availability and dependencies;
- expected result and limitations;
- effects, scope, persistence, reversibility, and risks;
- required authorization;
- resource use and estimated cost or duration, when known;
- user preferences.

The agent should distinguish alternatives that are technically possible from those that are contextually relevant, suitable for recommendation, and authorized for execution.

A user's selection does not by itself make an unsafe or unauthorized alternative executable.

### 7.3 User participation and selection modes

The agent may select an execution alternative in different modes:
- **Autonomous selection:** the agent chooses within established policies and user preferences.
- **Assisted selection:** the agent presents relevant alternatives and may recommend one, while the user makes the choice.
- **Delegated selection:** the user explicitly specifies the alternative to use.

These modes may be configured according to task, operation, and risk.

When presenting alternatives, the agent should provide enough information for a meaningful comparison. Depending on relevance, this may include the expected result, compatibility, provider, mechanism, limitations, effects, risks, resource or time estimates, and authorization requirements. It should explain material reasons for its recommendation or for excluding alternatives.

The presentation should remain limited to contextually relevant choices rather than overwhelming the user with unrelated technical possibilities.

### 7.4 Context changes during execution

The context may change while an operation is underway. Examples include an application or document changing, an unexpected dialog appearing, a resource becoming unavailable, or the user modifying the task.

The agent should reassess the affected conditions and determine whether to continue, adapt the procedure, suspend execution, or ask the user. Adapting a procedure does not authorize changing the user's goal. The original goal and its completion conditions remain in force unless the user changes them.


## 8. Tasks, goals, and planning

A **task** is a concrete assignment received from the user. A task may contain one or more **goals**. A **goal** describes a desired state or result to be achieved. An **operation** is a semantic unit of work that contributes to achieving a goal, while a **procedure** is a concrete strategy for carrying out an operation.

These concepts must remain distinct. A task is not identical to any one of its goals, and a goal is not identical to the operations or procedures selected to achieve it. The goal and its completion conditions remain the reference for planning and execution, regardless of changes to the plan or procedure.

### 8.1 Goal definition and structure

A goal is described by:
- **Desired state:** the result or state to be achieved.
- **Completion criteria:** conditions and evidence by which achievement is determined.
- **Constraints:** conditions that must be respected.
- **Priorities:** the relative importance of relevant aspects when trade-offs arise.

A goal may be decomposed into subgoals when its complexity requires it. The relationship between a goal and its subgoals must be retained.

Two distinct relationships are relevant:
- **Decomposition:** subgoals contribute jointly or alternatively to the achievement of a higher-level goal.
- **Dependency:** achievement or execution of one subgoal requires another subgoal, condition, resource, or result to be available first.

The relationships among subgoals may be:
- **Conjunctive:** all required subgoals must be satisfied.
- **Alternative:** satisfying one of the available alternatives is sufficient.
- **Optional:** a subgoal may improve the result but is not required for the higher-level goal to be considered achieved.

These relationships describe goal satisfaction and must not be confused with execution ordering or resource constraints.

### 8.2 Planning levels

Planning is conceptually divided into three related levels:
- **Strategic planning:** determines which goals and subgoals must be achieved and how they relate.
- **Operational planning:** determines which semantic operations contribute to those goals.
- **Procedural planning:** determines how each operation may be carried out through concrete procedures, capabilities, and execution mechanisms.

These levels are related but need not be fully resolved in advance. Planning may be progressive: the agent can establish the strategic structure first and develop operational and procedural details as relevant information becomes available.

A plan may be:
- **Complete:** it specifies all operations, dependencies, and procedures that can reasonably be determined from the available information.
- **Partial:** it specifies only the stages needed to make progress and defers decisions that depend on unknown or changing information.

A plan may combine both approaches. The agent should avoid both acting without sufficient planning and committing prematurely to details based on uncertain assumptions.

### 8.3 Planning under uncertainty and plan evaluation

Information used in planning should retain its epistemic status:
- **Known:** supported by sufficient evidence.
- **Assumed:** provisionally treated as true for planning purposes.
- **Unknown:** not yet determined.
- **Pending verification:** supported by a hypothesis or incomplete evidence but not yet confirmed.

An assumption must not silently become a fact. The plan may include verification points to resolve uncertainties before dependent work proceeds.

The agent should manage uncertainty in proportion to its potential impact and risk:
- Low-impact, low-risk uncertainty may be handled through an explicit provisional assumption.
- Relevant uncertainty should prompt information gathering or a verification step.
- Critical uncertainty should suspend the affected decision until sufficient evidence is obtained or human intervention is requested.

When comparing alternative plans, the agent should consider:
- likelihood of achieving the goal;
- time and resources required;
- risks and consequences;
- reversibility of actions;
- applicable constraints and authorizations;
- user preferences and goal priorities.

The agent should not assume that the fastest or least costly plan is necessarily preferable. If no alternative is clearly preferable under the applicable criteria, it may present relevant alternatives to the user.

### 8.4 Adaptive planning and execution

A plan is a reference structure for execution, not an immutable sequence of instructions. Execution should retain a reference to the plan that originated it. Results should be recorded and compared with expected outcomes; deviations should inform reassessment.

The agent should reevaluate the plan when relevant information changes, a capability becomes unavailable, an operation produces an unexpected result, constraints change, or a materially better alternative is discovered.
Replanning should modify the minimum level necessary:
1. change a procedure while preserving the operation;
2. change the operations while preserving the goal;
3. reorganize subgoals while preserving the higher-level goal;
4. request user input when a change affects the goal's conditions, priorities, or authorization.

Adapting a procedure or plan does not by itself modify the goal. Goals persist during execution but may be revised through a justified decision or an explicit user instruction. Changes to the environment or failure of a procedure do not automatically authorize redefining the desired result.

If a goal or subgoal becomes infeasible, the agent should reevaluate the plan and communicate the limitation. It must not silently discard a goal or change its completion conditions.

Operations may be executed concurrently when their logical dependencies, resource requirements, execution constraints, risks, and authorizations permit it. **Logical dependency** describes a necessary relationship between work items; an **execution constraint** may prevent simultaneous execution even when no logical dependency exists.

### 8.5 Goal states and transitions

Each goal and subgoal has an explicit lifecycle state:
- **Pending:** work has not yet entered planning or execution.
- **In planning:** the goal is being analyzed or planned.
- **In progress:** execution is underway.
- **Blocked:** progress cannot continue because a required condition, resource, or dependency is unavailable.
- **Suspended:** execution has been deliberately paused, although resumption may be possible.
- **Completed:** the goal has reached a terminal evaluation state.
- **Cancelled:** the goal has been abandoned by an applicable decision.
- **Failed:** an attempt did not achieve the expected result and is not currently progressing.

Blocked, suspended, and pending are distinct: a blocked goal cannot proceed under current conditions; a suspended goal has been deliberately paused; a pending goal has not yet started.

States have valid transitions rather than being independent labels. A transition should record its cause and relevant evidence. Completed, cancelled, and failed are terminal states for the current lifecycle and must not be reopened automatically.

A later challenge to a completed goal may result in:
- **Reopening:** continuing the same goal because new evidence questions its previously recorded result.
- **Revision:** changing its desired state, constraints, priorities, or completion criteria.
- **A new goal:** creating a separate but related goal without altering the history of the earlier one.

Reopening preserves the earlier completion record and adds the new state transitions and evidence.

### 8.6 Goal completion and evidence

Goal state and completion outcome are related but distinct. Completion outcomes include:
- **Fulfilled:** all mandatory completion criteria have been verified.
- **Partially fulfilled:** some criteria have been met, but one or more mandatory criteria remain unmet.
- **Not fulfilled:** the desired result was not achieved.

A goal may be closed with partial or no fulfillment. Finishing the planned operations does not itself establish that the goal was fulfilled. Fulfillment requires sufficient evidence that the desired state and mandatory criteria were achieved.

Each completion criterion should have an appropriate verification method. Evidence should make it possible to determine:
- which criterion was evaluated;
- what result was observed;
- what evidence supports the result;
- under which conditions it was obtained;
- the confidence associated with the conclusion.

Insufficient or contradictory evidence must not be represented as confirmed fulfillment.

Completion criteria may be:
- **Mandatory:** must be satisfied for the goal to be considered fulfilled.
- **Desirable:** improve the result but do not necessarily determine whether the goal was achieved.

Criteria must retain their provenance:
- **Explicit:** stated directly by the user.
- **Derived:** necessary to satisfy the goal or its constraints.
- **Inferred:** deduced from context or known preferences.
- **Proposed:** suggested by the agent to clarify or improve the goal.

The agent must not present inferred or proposed criteria as if the user had explicitly established them. Desirable criteria must not override mandatory criteria unless the applicable conditions are changed.

Criteria may be modified during execution, but each modification must preserve the previous version, its origin and justification, the affected goals and subgoals, and its consequences for planning. The system must retain enough information to distinguish evaluation under the original criteria from evaluation under modified criteria. Criteria must not be changed retrospectively to make an earlier result appear fulfilled.

### 8.7 Conflicts and propagation between goals

When goals conflict, the agent should identify and record the affected goals, constraints, or priorities; determine whether a joint solution exists; and evaluate alternatives according to established priorities. If the conflict cannot be resolved legitimately, it should request user intervention. It must not silently discard a goal or modify its conditions to hide the conflict.

Changes to one goal should propagate to related goals only when their actual relationships or dependencies require reassessment. For example:
- cancellation of a higher-level goal may require reevaluation of its subgoals;
- modification of a subgoal may affect the completion criteria of its parent goal;
- failure of a subgoal may require reevaluation of goals that depend on it;
- independent goals should retain their state and plan.

Propagation is based on effective relationships and dependencies, not hierarchy alone.

### 8.8 Task lifecycle and outcome

A task has a lifecycle independent of the states of its goals. Its states are:
- **Received:** the assignment has been registered but its treatment has not yet begun.
- **In progress:** the task is being interpreted, planned, or executed.
- **Suspended:** treatment of the task has been deliberately paused.
- **Closed:** its completion conditions and overall outcome have been evaluated and recorded.

A task may remain in progress while some goals are blocked, failed, or cancelled, provided that work remains to be done.

Task evaluation considers:
- **General conditions:** requirements applying to the assignment as a whole.
- **Goal-specific criteria:** results required for individual goals.
- **Closure conditions:** requirements for considering the task finished, including when some goals remain unfulfilled.

A task may close with full fulfillment, partial fulfillment, or no fulfillment. Its outcome must be determined by evaluating its conditions and the outcomes of its goals, not by simply aggregating goal states.

A closed task may be reopened when new evidence questions its recorded outcome. Reopening preserves the earlier closure and records the reason and subsequent work. A new assignment, even if related to an earlier task, creates a new task rather than modifying the identity of the earlier one.

### 8.9 Interruptions and changes to active tasks

While a task is active, the agent may receive new instructions. It should distinguish:
- **Interruption:** temporarily pause an activity.
- **Cancellation:** abandon an activity or goal.
- **Reprioritization:** change the order in which goals receive attention.
- **Incorporation:** add a new goal without discarding existing ones.

A new instruction must not automatically erase context or cancel earlier work. The agent should assess dependencies, consequences, and authorizations before reorganizing execution. A suspended activity should retain its context, progress, partial results, and planning information so that it can be resumed when appropriate.


### 8.10 Plan construction and structure

A plan is a structured representation of work intended to achieve one or more goals. It is not necessarily a linear or immutable sequence. Depending on the task, it may contain:

- **Operations:** semantic units of work that contribute to the goal.
- **Dependencies:** relationships that determine which operations require prior results, conditions, resources, or other operations.
- **Conditions:** circumstances that enable, constrain, or prevent an operation or branch.
- **Alternatives:** different ways to achieve the same result or continue when a route is unavailable.
- **Verification points:** places where observations or other evidence are used to check expected results before dependent work proceeds.
- **Contingencies:** responses associated with sufficiently characterized and foreseeable variations or failures.

The structure should express the relationships among these elements without requiring every plan to use every element. Operations may be sequential or concurrent when their dependencies, resource requirements, execution constraints, risks, and authorizations permit it.

Plan construction and plan evaluation are distinct activities:

1. **Generation:** identify alternative plan structures that could achieve the goals, using relevant capabilities, procedures, context, and available knowledge.
2. **Evaluation and selection:** assess those alternatives against the applicable requirements and criteria, then select a plan or retain alternatives when a decision cannot yet be made responsibly.

Generating a technically possible plan does not establish that it is suitable, preferable, or authorized.

Planning should remain progressive. A plan is sufficiently defined to begin execution when the first stage is specified well enough to proceed safely and coherently with the goal, including the preconditions, expected result, applicable constraints, and necessary verification. Later stages may remain partial when their details depend on information that is not yet available. The agent should not proceed with an inadequately defined first stage, nor require premature certainty about all later stages.

### 8.11 Plan alternatives and evaluation

The agent should retain the selected plan, viable alternatives that may serve as backups, and plans that were discarded together with the reasons for their exclusion. A backup is not executed automatically; it may be reconsidered when context, evidence, or availability changes.

Plan evaluation must distinguish:

- **Mandatory constraints:** conditions a plan must satisfy to be admissible. A plan that violates an applicable mandatory constraint cannot be selected for execution.
- **Preferences:** desirable characteristics used to compare admissible plans but whose absence does not by itself make a plan invalid.

If no plan satisfies all applicable mandatory constraints, the agent must not select or execute a violating plan. It should identify the conflict, determine whether a jointly compliant alternative exists, and otherwise suspend selection and explain the issue. Any revision of the relevant conditions requires an appropriate authorized decision; the agent must not relax constraints on its own initiative.

When no alternative is clearly superior, the agent should make material trade-offs, advantages, disadvantages, and risks explicit rather than requiring a single aggregate score. It must not resolve an unstated priority through arbitrary internal weighting. If the choice depends on a priority that has not been established and cannot be resolved within the applicable policies and preferences, the agent should ask the user.

Robustness is a criterion in both plan construction and evaluation. The agent should consider plausible variations in the environment and include conditional branches or contingencies when the relevant conditions and responses are sufficiently characterized. Robustness does not mean attempting to anticipate every possible event or treating an unverified contingency as reliable.

When an unforeseen deviation occurs, the agent must not apply an unsupported contingency. It should suspend the affected part of execution, observe the new state, assess the evidence, and generate and evaluate recovery alternatives. If the deviation affects mandatory constraints, authorization, or the goal itself, the agent must obtain the required decision before proceeding.

### 8.12 Plan adaptation, identity, and versioning

A plan may be reevaluated when an operation fails or produces an unexpected result, a capability becomes unavailable, relevant new information changes the suitability of alternatives, or environmental conditions or constraints change.

Reevaluation may lead to continuing the current plan, adapting it, selecting a retained backup, generating a new alternative, suspending execution, or requesting user input. Any adaptation must preserve the original goals and their completion conditions. If a proposed change would alter a goal, its constraints, priorities, or authorization, it must be treated as a goal revision rather than as an ordinary plan change.

Each plan has its own identity. A significant modification creates a new version linked to the preceding version. The plan history should preserve which version was selected and used, what changed, why it changed, and the evidence or decisions that justified the change. Execution records should identify the plan version to which they refer. This makes it possible to reconstruct the evolution of planning without confusing the original plan with a later revision.

The lifecycle state of a plan is independent of the lifecycle states and completion outcomes of its task and goals. A plan may be discarded, superseded, or completed while its goal remains active. Conversely, completing a plan does not establish that the goal has been fulfilled; goal fulfillment still requires the evidence and criteria defined for that goal.

### 8.13 Plan lifecycle and transitions

Plans have a lifecycle of their own. The following states describe the plan, not the progress or fulfillment of the goal:

- **In preparation:** the plan is being constructed and is not yet ready for evaluation.
- **Candidate:** the plan is sufficiently defined to be evaluated against alternatives.
- **Selected:** the plan has been chosen for the task or goal.
- **Ready for execution:** the conditions required to begin its first stage have been checked.
- **In execution:** the plan is actively guiding execution.
- **Suspended:** execution under the plan has been deliberately paused.
- **Completed:** execution of the plan has ended. This state does not imply goal fulfillment.
- **Superseded:** another plan has taken its place as the active plan.
- **Discarded:** the plan has been rejected or is no longer considered viable or appropriate.

The ordinary transitions are:

1. **In preparation → Candidate:** the plan has enough structure and information to be evaluated.
2. **Candidate → Selected:** the plan is chosen from the alternatives.
3. **Selected → Ready for execution:** the requirements for beginning the first stage have been verified.
4. **Ready for execution → In execution:** execution actually begins.
5. **In execution → Suspended:** execution is deliberately paused.
6. **Suspended → In execution:** execution resumes after the relevant conditions are reassessed.
7. **In execution → Completed:** execution under the plan has ended.
8. **Selected, Ready for execution, In execution, or Suspended → Superseded:** a replacement plan is selected to take its place as the active plan.
9. **Any non-terminal state → Discarded:** a decision is made not to continue with the plan because it has been rejected or is no longer viable or appropriate.

A candidate that is not selected may remain available as a backup or may be discarded; it is not considered superseded unless it had become the active plan and another plan took its place. A plan that has been completed, superseded, or discarded does not automatically return to an earlier state. If a previous plan is reconsidered, that requires a new explicit selection decision; any renewed execution must preserve the prior history and create a new version when the plan is significantly modified.

Every state transition should record the previous and new states, the cause, the supporting evidence, the decision or condition that authorized the transition, and the affected plan version. This information should be linked to the broader traceability records described in Section 9.

### 8.14 Shared goals and relationships to intentions

A goal may contribute to more than one intention. The relationship between a goal and each intention is recorded independently; sharing a goal does not merge the identities of the intentions or make the goal subordinate to one of them.

When the same result is required by multiple intentions, they may refer to one shared goal rather than creating duplicate goals with equivalent completion conditions. Conversely, goals with similar or equivalent descriptions may remain independent when they serve distinct purposes or have different constraints, provenance, or lifecycle.

A shared goal retains its own identity, scope, and completion criteria. Its relationship to each intention describes the contribution it makes to that intention. Satisfaction, abandonment, replacement, or loss of validity of one intention does not automatically change the goal's state or invalidate its completion criteria. The agent reevaluates the goal's relevance separately for each associated intention and retains it while it remains necessary for at least one.

For example, one intention may be to save a report in a particular folder, while another is to send that report by email. Both may depend on a shared goal: obtaining a valid PDF version of the report. The PDF goal has its own criteria; each intention may also have other goals that are not shared.

### 8.15 Goals requiring maintenance over time

A goal may require either a result at a particular point or the maintenance of a required condition over a period.

A maintenance goal specifies the required condition and the temporal criteria for satisfying it. Two broad forms are distinguished:

- **Continuous maintenance:** the required condition must hold throughout the specified period. An interruption or violation during that period prevents the goal from being declared fulfilled merely because the condition is later restored.
- **Cumulative maintenance:** the condition must hold for a required total duration, which may be accumulated across separate intervals. The criteria may also specify a maximum interruption and a deadline for reaching the required total duration.

When the required maintenance period is completed and the applicable conditions are verified, the goal is fulfilled. Later changes do not retroactively invalidate that historical fulfillment, although they may create a new need or goal.

The model distinguishes actual fulfillment from verified fulfillment. Records should identify what was established, which evidence supports it, the intervals covered by that evidence, and any intervals for which observation was insufficient. The evidence required depends on the goal's completion criteria and on the consequences of declaring it fulfilled.

Evidence may conflict. Conflicting evidence must be preserved and evaluated according to provenance, reliability, context, and temporal scope. While a material contradiction remains unresolved, the fulfillment assessment is indeterminate; this does not by itself establish that the goal was not fulfilled.

Evidence has a temporal scope. Its age may limit whether it supports a claim about the current state, but it does not erase its historical value. Evidence does not have a universal expiration period: its currency depends on the nature of the information, its volatility, and the conditions that may change it.

A new evaluation based on additional or contradictory evidence creates a new traceable assessment while preserving the earlier assessment and its basis. Reevaluation may affect dependent decisions and plans, but it does not automatically invalidate executions already performed. Earlier decisions are assessed against the information, conditions, and authorizations available when they were made; later consequences are evaluated separately.

## 9. Traceability and related records

The agent should maintain traceability through related records rather than relying on one undifferentiated log. The conceptual record categories include:
- **Observation records:** what was observed and under which conditions.
- **Decision records:** which alternatives were considered, selected, or excluded, and the reasons and evidence.
- **Execution records:** which actions or procedures were attempted and what occurred.
- **Verification records:** which evidence supported or contradicted the expected result.
- **Learning records:** which candidate knowledge was proposed, accepted, rejected, superseded, or revoked.
- **Authorization records:** which permissions were requested, granted, denied, or otherwise established.
- **Obligation records:** the basis and origin of each obligation, its scope, responsible and managing actors, relationships, status, and evidence of resolution.

Related records should be linkable through relevant identifiers for context, task, goal, obligation, operation, plan, execution, and other related events. In particular, an obligation record should be traceable to its basis, originating observation, event, decision, or execution; its associated goals and tasks; applicable authorization decisions; and the evidence used to verify or resolve it. These links do not imply that one record automatically determines another's status. This should make it possible to reconstruct what happened and why without requiring every detail to reside in one record.

**Traceability** and **operational memory** are distinct:
- Traceability preserves evidence of observations, decisions, authorizations, executions, and outcomes.
- Operational memory contains knowledge the agent may reuse in future tasks.

Historical records serve as evidence and should not be rewritten to change what happened. Corrections or later interpretations should be represented as additional related records. Operational knowledge, by contrast, may be updated, corrected, superseded, or revoked while retaining references to the evidence that supported its prior and current state.

This conceptual distinction does not decide a storage technology or require a particular technical form of immutability. Privacy, data minimization, retention, and deletion requirements remain applicable and must be addressed in later design.



## 10. Knowledge and learning

The agent's knowledge is conceptually divided into categories that serve different purposes:

- **Semantic knowledge:** what an operation means, independently of a particular application.
- **Capability knowledge:** which operations an application can perform and under what conditions.
- **Procedural knowledge:** how to perform an operation through one or more procedures.
- **Experiential knowledge:** what happened during previous executions or experiments, under which conditions, and with what results.

These categories are related but not interchangeable. An observation from one execution is not automatically a general capability or a validated procedure.

Learning is a process that may include:
1. recording an observation or experience;
2. formulating an inference or hypothesis;
3. producing a candidate learning;
4. evaluating its evidence, confidence, scope, and possible consequences;
5. validating it according to its nature and risk;
6. incorporating it into operational knowledge when accepted;
7. reviewing, superseding, or revoking it when later evidence contradicts it or it becomes obsolete.

A candidate learning must not silently become trusted operational knowledge. The validation path may differ according to the type of knowledge and its risk. Some low-impact, well-supported learnings may be eligible for automatic acceptance; others may require stronger checks or human review. The exact validation criteria and workflow remain to be designed.

Knowledge should retain useful provenance and supporting evidence so that decisions can be traced to the experiences or validations that support them.

The agent's learning responsibility belongs conceptually to the core. Persistence and retrieval may be delegated to interchangeable supporting services.

## 11. Exploration and experimentation

The agent should be able to discover procedures through exploration and controlled experimentation, not only learn as a side effect of completing user-requested tasks.

Two forms of exploration are distinguished:

- **Goal-directed exploration:** investigate how to perform an operation because an active goal requires it. This is within the initial functional scope.
- **Proactive exploration:** investigate application or environment capabilities without an active user-requested goal requiring that investigation. The architecture should allow this future capability, but it is not part of the initial functional scope.

Exploration may include observation, hypothesis generation, experiment selection, risk assessment, execution of an authorized experiment, analysis of evidence, and creation of candidate knowledge.

### 11.1 Experimentation boundaries

For conceptual purposes, exploration is divided into three broad categories:

1. **Observation without modification:** inspect the environment without changing it. This may be performed automatically within established policies.
2. **Controlled, reversible modification:** perform a bounded test that changes the environment but has a feasible and verified restoration path. This may be performed automatically within established policies.
3. **Persistent or potentially consequential modification:** actions whose effects are not reliably reversible or whose consequences require additional permission. These require authorization under the applicable policy.

Technical reversibility alone does not establish that an experiment is harmless. Its effects, scope, and recovery conditions must also be considered.

Before an automatically permitted modifying experiment, the agent must:
- identify the expected changes and their scope;
- identify a restoration procedure;
- establish that the restoration is feasible before beginning;
- execute the experiment within its authorized limits;
- verify the experimental result;
- restore the prior state when required;
- verify that restoration succeeded.

If the agent cannot establish a sufficiently reliable restoration path, it must not treat the experiment as automatically authorized. Evidence of the experiment and its restoration outcome should be retained.

## 12. Policies and authorization

Exploration and execution are subject to configurable policies. Policies should support different levels of granularity rather than relying on one global rule for every application and operation.

Potential policy dimensions include:
- environment or operating system;
- application;
- operation or action type;
- scope and persistence of changes;
- resource limits;
- reversibility and recovery conditions;
- time, frequency, or quantity of experiments.

The agreed conceptual hierarchy is:

1. general agent policies;
2. environment policies;
3. application policies;
4. operation-specific policies.

More specific policies may impose additional restrictions, but they may not override restrictions established at a more general level. The applicable restrictions accumulate.

Authorization is a general decision responsibility and should not be scattered among individual exploration procedures. The same authorization principles must apply regardless of which component requests an action.

The concrete policy language, precedence mechanics, authorization workflow, and risk classification remain implementation and design questions.

## 13. Perception, execution, and verification

Perception and execution are separate responsibilities.

Perception observes relevant context, such as:
- active applications and windows;
- interface controls and their properties;
- visible text and visual structure;
- application state and changes;
- relevant events.

Execution performs actions through mechanisms appropriate to the target application and environment.

Verification evaluates whether the expected effect occurred. Sending a key, clicking a control, or receiving no execution error is not by itself proof that the intended operation succeeded.

The system should use observable evidence appropriate to the operation, including intermediate checks when a procedure has multiple steps.

Observed effects, including partial or uncertain effects, should be assessed against applicable instructions, policies, contracts, accepted conditions, and commitments to determine whether an obligation exists or requires reevaluation. An effect alone does not create an obligation; that determination requires an identifiable requirement. The core is responsible for making and recording this assessment.

During an active task, the agent must be able to receive observations of environmental changes and use them to adapt its procedure while preserving the original goal. Examples include an unexpected dialog, an unavailable website, a failed operation, or a newly discovered alternative.

This task-related observation and adaptation is part of the initial functional scope.

The ability to observe the environment continuously and initiate new tasks autonomously without an active user-requested goal is a future capability. The architecture should not preclude it, but it is not required for the initial system.

## 14. Contracts and interaction with external components

The core and external components interact through general contracts. These contracts define the meaning and responsibilities of exchanges without prescribing a protocol, serialization format, transport, process boundary, or implementation technology.

The conceptual model covers requests and responses, event notifications, and capability declarations. These interaction forms are complementary: a component may respond to a request, notify the core of a relevant change, and declare the capabilities it offers.

### 14.1 Forms of interaction

Three forms of interaction are distinguished:

- **Request and response:** the core requests an observation, capability information, or execution. The component returns a result and the available supporting evidence.
- **Event notification:** a component communicates a relevant environmental or operational change without a specific request being made at that moment.
- **Capability declaration:** a component describes the functions it can provide, their scope, conditions, and limitations.

These forms do not determine the transport or timing model. In particular, event notification may be spontaneous or based on a subscription established by the core.

### 14.2 Requests and responses

Requests are classified by their purpose:

1. **Observation:** obtain information about an application, resource, or environment.
2. **Capability inquiry:** obtain information about functions that may be provided and the conditions for using them.
3. **Execution:** request an authorized action or operation.
4. **Verification:** obtain evidence about the effects of an execution.

A request has common information and class-specific content. Its common information may include:

- identity of the request;
- origin;
- destination, when applicable;
- relevant context;
- links to the task, goal, obligation, operation, plan, or execution;
- applicable conditions;
- correlation information for matching responses and subsequent communications to the request.

The required information depends on the request class and context. The class-specific content describes what is requested, its parameters, and any particular conditions.

A response distinguishes:

- the identity or reference of the request;
- the result;
- the resolution status;
- supporting evidence, when applicable;
- limitations, missing information, or uncertainty that affected the result;
- relevant execution context.

The response resolution status may be **completed**, **partial**, **rejected**, **failed**, or **pending**. This status describes the response to the request; it must not be confused with the lifecycle state of the requested operation. A component may successfully respond that an execution failed. A completed response therefore does not, by itself, establish that the requested operation succeeded.

### 14.3 Event notifications

An event notification should identify:

- the event;
- its origin;
- its type;
- the affected object, such as an application, window, document, or resource;
- relevant context;
- the time at which the event was observed;
- the change and its relevant details;
- supporting evidence, when available.

The notification should distinguish the observed fact from any interpretation of its meaning or consequences. Communicating a change does not automatically determine its relevance to a task, goal, or plan; that assessment remains the core's responsibility.

Events may be:

- **Spontaneous:** communicated by a component without a preceding request or subscription for that specific event.
- **Subscription-based:** communicated when they match interests or criteria established by the core.

The observation time must be distinguished from the time the notification is received. Event identity should allow repeated notifications to be recognized. Reception order does not necessarily represent the order in which events occurred. Delayed or potentially obsolete events must be evaluated before they are used to alter a decision or plan.

### 14.4 Capability declarations and validation

A capability declaration identifies:

- the component making the declaration;
- the capabilities it offers;
- their scope, including relevant applications, environments, and resources;
- their conditions, including preconditions, dependencies, and parameters;
- their behavior as observational, actuating, or hybrid;
- their effects and risks;
- their limitations;
- their stated availability.

A declaration records what a component claims it can provide. It does not, by itself, prove that the capability has been validated, is currently available, or is authorized for a particular use.

Declarations may be registered, expanded, modified, or withdrawn. Temporary changes in availability should be communicated separately when they do not change the underlying declaration. Each declaration has its own identity. A significant modification creates a new version linked to the previous one; withdrawal preserves the historical declaration and its evidence. The core determines which declaration version applies at a given time.

Validation may use inspection, observation, controlled experimentation, or historical evidence whose relevance and currency have been assessed. Validation applies to a concrete implementation under the conditions examined. It does not automatically transfer to another provider of the same abstract capability.

Validation outcomes are:

- **Confirmed:** the examined implementation satisfies the requirements evaluated.
- **Partially confirmed:** some requirements are supported, while others remain unconfirmed or are not satisfied.
- **Not confirmed:** available evidence is insufficient to establish that the requirements are met.
- **Refuted:** evidence contradicts one or more requirements.
- **Obsolete:** a previous validation is no longer current or applicable.

These outcomes are distinct from current availability and authorization. Validation should be reconsidered when the implementation or its version changes significantly, relevant environmental conditions change, the contract requirements change, contradictory evidence appears, or the validation loses currency because of its time-dependent nature. Earlier validation results and their evidence remain part of the history.

### 14.5 Request lifecycle, delivery, and coordination

A request has a lifecycle independent of the operation it may ask a component to perform. Its states are:

1. **Received.**
2. **Accepted.**
3. **In progress.**
4. **Completed.**
5. **Rejected.**
6. **Failed.**
7. **Cancelled.**
8. **Expired.**

The ordinary transitions are:

- Received → Accepted or Rejected.
- Accepted → In progress or Cancelled.
- In progress → Completed, Failed, or Cancelled.
- Any non-terminal state → Expired when an applicable deadline is reached.

Terminal states do not automatically return to earlier states. Each transition should record its cause, time, and relevant evidence. Partial results may be communicated before a terminal state is reached.

Cancellation must distinguish:

- **Cancellation requested:** the core has asked the component to stop processing.
- **Cancellation confirmed:** the component has reported that processing has stopped.
- **Cancellation ineffective:** the component could not stop processing, or processing had already finished.

Until cancellation is confirmed, the core must not assume that execution has stopped. It should continue to assess observations and possible effects. Cancellation does not imply that effects already produced have been reversed.

Repeated delivery of the same request must not automatically cause repeated execution. The request retains its identity throughout its lifecycle, while each processing attempt has a separate identity. Before retrying an operation that may have persistent effects, the core should establish whether an earlier attempt produced effects. An uncertain response does not prove that execution did not occur.

Progress updates are distinct from lifecycle transitions and partial results:

- **State change:** a transition in the request lifecycle.
- **Progress update:** information about advancement without a lifecycle transition.
- **Partial result:** an intermediate result that can be evaluated or used.
- **Final result:** the resolution of the request.

These communications retain the request identity so that their sequence can be reconstructed. A reported percentage does not guarantee remaining time or eventual success.

Delivery and processing must also be distinguished:

- **Not delivered:** there is no evidence that the recipient received the request.
- **Delivery confirmed:** the recipient confirms receipt.
- **Processing confirmed:** the recipient reports that processing has begun.
- **Delivery uncertain:** it cannot be determined whether the request arrived.

Delivery confirmation does not imply acceptance or processing. For critical requests, the core should require evidence of receipt before treating the component as having knowledge of the request. Re-sending must account for request identity and the possibility of duplicate effects.

When communication is interrupted, lost events that could affect a decision may justify requesting a fresh observation. Uncertain communication does not imply that an operation did not execute. Once communication is restored, the core should reconcile its known state with current information from the component. The appropriate strategy depends on the interaction and the consequences; it is not a universal retry rule.

Independent requests may be processed concurrently when their dependencies, resource requirements, execution constraints, risks, and authorizations permit it. Requests whose effects are incompatible must not be executed simultaneously. Components should declare relevant concurrency and resource constraints. The core coordinates requests in light of dependencies and priorities; components must not silently reorder work in a way that violates a required dependency. This agreement does not prescribe a technical parallel-execution mechanism.

### 14.6 Technical acceptance and authorization

Technical acceptance and authorization are separate decisions.

A receiving component may determine whether it understands the request and its parameters, has the required capability, can satisfy the technical preconditions, and is subject to local constraints that prevent processing. It may reject a technically invalid or infeasible request.

These checks do not give the component authority to decide that an action is permitted. Authorization remains the responsibility of the core under the applicable policies. A component may enforce additional restrictions, but it must not expand the permissions granted by the core.

An execution request must refer to an identifiable authorization whose scope can be checked by the receiving component. The authorization describes, as applicable:

- the actions or operations permitted;
- the resources within scope;
- the applicable conditions and limits;
- its period of validity;
- the restrictions that remain in force.

The component must check that the authorization covers the concrete action before executing it. A reference to an obligation may explain why the action is requested, but it cannot substitute for authorization or broaden its scope. If relevant conditions change, the authorization must be reevaluated before the component continues. Technical capability, successful request acceptance, component trust, and prior authorization do not independently establish permission for an action outside the authorization's scope.

### 14.7 Errors, effects, and recovery responsibilities

Error and exceptional-condition reports distinguish at least:

1. **Request error:** the request is invalid, incomplete, or incompatible.
2. **Capability error:** the required capability does not exist or is unavailable.
3. **Execution error:** the action could not be performed as intended.
4. **Verification error:** the expected result could not be established.
5. **Condition conflict:** restrictions, dependencies, or authorization conditions are incompatible.
6. **Communication error:** communication between components could not be established or maintained.

An error report should identify the affected stage, describe the detected condition, and indicate whether recovery appears technically possible or intervention by the core or a human is required.

An error does not establish that no effects occurred. Where possible, the report must state whether execution began, whether it produced confirmed or partial effects, which effects were verified, which remain uncertain, and whether recovery or restoration was attempted and with what result. The core must not assume that a failed operation left the environment unchanged.

Responsibility is divided as follows:

- The component reports and characterizes the problem, the execution state, and technically available recovery possibilities.
- The core evaluates the consequences for tasks, goals, plans, and any obligations that may be affected or require reevaluation.
- The core decides whether to retry, adapt the procedure, restore a state, suspend work, or request human intervention.
- The component performs only recovery actions covered by its current authorization. When an error or interrupted execution may have produced partial or uncertain effects, the core assesses whether those effects trigger or affect an obligation under an identifiable requirement. Components report observed facts and evidence; they do not independently create, waive, or resolve obligations.

A component's technical ability to recover does not grant it independent authority to choose a recovery action or exceed the authorization it received.

### 14.8 Contract identity, versioning, and compatibility

Contracts have identity and version. Components declare which contract versions they support. A change that is incompatible with a previous contract creates a new version and does not retroactively alter the meaning of earlier versions. The core checks compatibility before relying on an exchange.

Compatibility is semantic as well as version-based:

- Required fields and requirements must be understood and satisfied.
- Unknown optional fields may be ignored only when doing so does not change the meaning or required behavior of the request.
- An unrecognized optional extension that materially affects the requested behavior prevents the request from being treated as fully compatible.
- Extensions should be identifiable so that they cannot be interpreted ambiguously.
- The component reports which parts it processed, ignored, or could not understand.

A component must not silently treat a partially understood request as though it fully understood it. The response should expose limitations that affect the result.

### 14.9 Component identity, trust, and lifecycle

The model distinguishes:

- **Declared identity:** the identity a component claims.
- **Verified identity:** an identity whose authenticity has been checked.
- **Integrity:** evidence that the component and its contracts have not been improperly altered.
- **Trust level:** the core's assessment of the component based on its origin, validation, history, and context.

Trust is not capability or authorization. A trusted component does not thereby gain permission to perform an action, and a declared identity does not prove authenticity.

The component lifecycle includes:

1. **Discovery:** the core becomes aware of the component.
2. **Registration:** the core records its identity, capability declarations, contracts, and supported versions.
3. **Evaluation:** identity, integrity, compatibility, and trust are assessed as appropriate.
4. **Enablement:** the component is admitted to the exchanges for which it is suitable.
5. **Update:** changes to capabilities, contracts, or conditions are recorded.
6. **Suspension:** participation is temporarily interrupted.
7. **Retirement:** the component is no longer considered for new requests.

Registration does not automatically enable a component. Suspension and retirement do not erase historical records or evidence of earlier executions.

The administrative lifecycle is distinct from operational condition. Operational condition is described as:

- **Operational:** the component responds and can handle admitted requests.
- **Degraded:** it functions with partial capability or limitations.
- **Unavailable:** there is evidence that it cannot handle requests.
- **Unknown:** there is insufficient current evidence to determine its condition.

These component-level states do not replace the availability assessment of each individual capability. A degraded component may still provide some capabilities but not others.

Every observation of operational condition retains its observation time and provenance. Its useful currency depends on the component, the variability of its environment, and the risk of the contemplated operation. When evidence is no longer sufficiently current, the condition becomes unknown; it does not automatically become unavailable. The core may request a fresh check before an operation whose safety or outcome depends on current condition. Notifications of change may update the known condition, subject to evaluation of their currency and reliability.

Suspension, isolation, and retirement are distinct:

- **Suspension:** temporary interruption for operational, administrative, or coordination reasons.
- **Isolation:** restriction of communication or interaction because of a security or integrity concern.
- **Retirement:** end of the component's participation in the system.

Suspension and isolation may coexist. Lifting one does not automatically lift the other.

### 14.10 Changes during execution and reassignment

When a component's condition changes while requests or executions are in progress, the change should be communicated to the core when known. The core identifies potentially affected requests and executions and evaluates each individually. A change of condition does not automatically make them fail.

If execution remains viable, it may continue. If it is compromised, the core may suspend or cancel it, or evaluate another component. Before transferring work, the core must investigate whether the original component already produced effects. The original goal is not abandoned merely because one component becomes unavailable.

Reassignment is not an automatic repetition of the request. The core must:

- determine whether the replacement offers a compatible and validated implementation of the required capability;
- transmit the context needed to continue, including partial results, evidence, and the known state of the earlier execution;
- verify authorization for the replacement component and the concrete action;
- preserve the identity of the original request while recording the replacement component and each distinct attempt;
- avoid starting an action that could duplicate material effects when the previous execution state cannot be established with sufficient confidence.

If uncertainty about the earlier execution cannot be resolved, the core must not treat reassignment as permission to repeat potentially consequential effects.

### 14.11 Context exchanged between components

The core transmits only the information needed by a component to process the particular request. Each datum should retain its provenance and, where relevant, whether it is known, inferred, or assumed.

The receiving component must distinguish contextual information from instructions. Information supplied to explain a situation does not become an instruction merely because it appears in a request. Privacy and access restrictions apply to internal exchanges as well as external communication.

A component that needs additional information should identify what is missing and why it is necessary. Receiving information does not grant permission to retain or reuse it outside the purpose and scope of the request.

Contextual data should be associated with the time at which it was observed or established. Changes should make it possible to identify which value or version is current. If components provide contradictory information, the core evaluates provenance, currency, and reliability before resolving the discrepancy. A receiving component should report information that is insufficient, contradictory, or potentially obsolete. Context updates do not retroactively alter the information used in earlier decisions; traceability preserves what was available at the time.

### 14.12 Communication security and incident response

Security and integrity requirements apply to requests, responses, event notifications, and capability declarations. They include:

- authenticity of the origin and destination;
- protection against unauthorized modification or impersonation;
- confidentiality of transmitted information;
- detection of repeated or manipulated messages;
- recording of incidents and their consequences for requests and executions in progress.

A component that detects an incident should notify the core and provide available evidence. The core evaluates the scope and identifies communications, components, capabilities, and executions that may be affected. It may restrict or suspend the affected interaction in proportion to the evidence and risk.

Requests and authorizations whose authenticity or integrity is doubtful must not be treated as valid until checked. Resumption requires verification that the relevant security conditions have been restored. Incidents and response measures should be recorded while preserving available evidence. Detection of an incident does not, by itself, prove that the entire system is compromised.

Isolation should be selective where possible. The core should be able to restrict a component, particular capabilities, resources, or communication channels without necessarily stopping the rest of the system. Requests and executions in progress are evaluated individually to determine whether they may continue, must be suspended, or should be cancelled. Restoring communication does not automatically restore previous permissions.

The core may order isolation based on evidence or risk assessment. A component may request its own isolation when it detects a condition that could compromise its integrity or security. In the face of an immediate threat, it may apply local containment within its existing authority, without expanding its own permissions. Every isolation measure must be reported to the core with its cause, scope, time, and effects on ongoing work. The core retains responsibility for evaluating the situation and deciding the conditions for reintegration.

Reintegration requires:

1. identifying and assessing the cause of isolation;
2. establishing that the originating condition has been corrected or sufficiently contained;
3. rechecking identity, integrity, and contract compatibility where relevant;
4. reassessing affected capabilities and their availability;
5. reconciling requests and executions left pending or uncertain;
6. explicitly reassessing and restoring the necessary authorizations.

Reintegration may be partial. A component may regain selected capabilities or communication channels without immediately regaining its full participation. Ending isolation does not end a separate suspension, and neither action automatically restores authorization.

## 15. User input, conversational context, and communicative functions

This section describes how user interventions are normalized, interpreted in conversational context, and classified by their communicative function. It is a conceptual model; it does not prescribe a message schema, parser, state machine, or implementation.

### 15.1 Input normalization and completion

Input modalities are processed by the relevant external components. Examples include speech recognition for audio, text extraction for images, and gesture recognition for camera input. These components normalize the communicated content before it is interpreted by the core.

Normalization must not prematurely impose an interpretation of what the user intends. It should preserve relevant ambiguity, uncertainty, and alternative readings when the available evidence does not justify a single interpretation.

External components may process input incrementally. However, the core must not treat an instruction as definitive while the user is still expressing it. The normalized content is passed to the core when the input has reached a completion state. This does not prevent incremental processing by the modality-specific components.

The normalized representation conveys what was communicated and relevant uncertainty in that representation. Interpretation of the user's intention remains a responsibility of the core.

### 15.2 Conversational interventions and continuity

After an input has been received, subsequent user interventions may relate to it in different ways. The model distinguishes:
- **New input:** introduces a new contribution that is not a continuation or modification of an earlier one.
- **Continuation:** adds to or continues an earlier contribution.
- **Correction:** replaces information previously supplied because it was inaccurate.
- **Rectification:** modifies or withdraws an earlier statement or instruction.
- **Clarification:** makes the intended meaning of an earlier contribution more precise or resolves an ambiguity.

These relationships must be considered in the context of the preceding interaction. A later intervention is not necessarily an independent instruction. The agent should preserve links between related interventions so that it can reconstruct how the user's expressed intention evolved.

The relationship of an intervention to earlier contributions is distinct from its communicative function. For example, a continuation may be a directive, an informative contribution, or a consultation; a correction may also perform a corrective communicative function. The two dimensions must not be collapsed merely because some of their terms overlap.

### 15.3 Conversational context for task-oriented interaction

The conversation is oriented toward understanding, agreeing on, and carrying out tasks. Conversational context supports instruction interpretation, goal management, and execution; maintaining conversation for its own sake is not a separate system objective.

The relevant context has four related dimensions:

- **Task context:** the current assignment, its goals, completion conditions, constraints, and priorities.
- **Execution context:** operations performed, current execution state, results, procedures used, and pending work.
- **Interaction context:** instructions, clarifications, corrections, decisions, and consent or authorization-related exchanges with the user.
- **Environmental context:** the active application, windows, documents, resources, and other relevant conditions of the environment.

Conversational context and execution context are related but not equivalent. An instruction may remain relevant after the exchange in which it was given has ended. Conversely, information mentioned during a conversation may no longer be relevant to execution.

The core maintains the context needed for continuity and selects the information relevant to each interpretation, planning decision, or operation. It need not process or transmit the entire conversation history at every step. Contextual information should retain its provenance, currency, and relationship to the relevant task or execution.

A conversation may contain several active tasks. The agent must be able to move between them while preserving each task's state, context, and progress. A conversation does not imply that there is only one active task.

Each user intervention should be associated, as applicable, with:
- one task;
- multiple tasks;
- a goal or operation within a task; or
- the general conversation when it does not concern a particular task.

This association must be retained explicitly and must not be inferred solely from temporal proximity. If an intervention could refer to more than one active task and the available context does not resolve the ambiguity, the agent must ask the user to identify the intended task before acting. It must not arbitrarily select a task or modify task context based on an unsupported inference.

An intervention may explicitly affect more than one active task. In that case, the agent identifies the affected tasks and evaluates the consequences for each. It must not extend the intervention to additional tasks by inference.

The relevance and currency of contextual information depend on its nature, variability, and the consequences of using stale information, not only on elapsed time. When resuming a suspended task, the agent reconstructs its state from the relevant records and checks the currency of conditions that matter before continuing.

### 15.4 Communicative functions

A communicative function describes what an intervention does in the interaction. It is determined by its effective meaning in context, not solely by its grammatical form. A single intervention may perform more than one function at the same time.

The initial function catalog is:

- **Directive functions**
  - **Imperative:** indicate that the agent should perform an action.
  - **Instruct:** establish directions, conditions, or criteria that should guide the agent's work.
  
  An instruction may accompany an imperative. An imperative expresses the action to be carried out; it does not necessarily prescribe the technical procedure. The agent resolves the procedure using the relevant capabilities, mechanisms, and task conditions. If necessary information is missing and cannot be responsibly determined from context, the agent asks the user.

- **Consultative function**
  - **Consult:** request information or an explanation from the agent.
  
  The object of a consultation is a separate dimension. It may concern the application or environment, task state, execution, the agent's capabilities or knowledge, or external information. Requests for information and requests for explanation are covered by this one function; a separate function for merely asking a question is not required. The grammatical form alone does not determine whether an intervention is consultative. An indirect question may function as a directive when its contextual meaning is to request execution.

- **Informative function**
  - **Inform:** provide data, describe a situation, or communicate a result.
  
  Information may flow from the user to the agent or from the agent to the user. Direction and provenance are attributes of the communication, not separate communicative functions. Observations supplied by external perception components are distinct from conversational interventions made by the user.

- **Propositive function**
  - **Propose:** present alternatives, recommendations, or possible courses of action for consideration.
  
  This function is needed for the agent, which may propose alternatives when several capabilities or procedures are available, when an ambiguity cannot be resolved confidently, or when a provider, application, or procedure is unavailable or has failed. A proposal does not itself select or execute the proposed option.
  
  A separate propositive function is not required for user interventions in this catalog. User contributions that may appear to be proposals are interpreted according to their effective function, generally as directives or consultations. For example, “Use the other application” is directive, while “Can we use the other application?” is consultative.

- **Decisive functions**
  - **Choose:** select an alternative.
  - **Accept:** agree to a proposal.
  - **Reject:** decline a proposal.
  
  A decisive function may coexist with another function. For example, rejecting an option while instructing the agent to retain the current one performs both a rejection and a directive.

- **Restrictive functions**
  - **Set conditions:** establish requirements that must be satisfied.
  - **Set limits:** delimit permitted actions, resources, or scope.
  - **Express preferences:** identify criteria that should guide selection but are not necessarily mandatory.
  
  Conditions, limits, and preferences must remain distinguishable. Preferences do not automatically become mandatory constraints.

- **Confirmatory functions**
  - **Confirm understanding:** confirm that the agent has understood an intervention.
  - **Confirm parameters:** confirm values or details relevant to a task or operation.
  - **Confirm decisions:** confirm a selection or previously reached decision.
  - **Express explicit consent when an additional confirmation is required:** provide the user's consent in response to a specific confirmation request.
  
  Confirmation of understanding, confirmation of parameters, and consent to execution are not interchangeable. An ordinary directive to execute an operation normally expresses the user's consent to that requested operation; the agent should not ask for redundant confirmation. A policy or risk safeguard may nevertheless require an additional confirmation before execution.

- **Corrective functions**
  - **Correct:** replace information that was inaccurate.
  - **Rectify:** modify or withdraw an earlier statement or instruction.
  - **Clarify:** make an ambiguous meaning more precise.
  - **Complete:** supply missing information.
  
  Corrective interventions should retain an explicit relationship to the earlier contribution they affect.

- **Evaluative functions**
  - **Evaluate:** assess a result, identify an error, or express satisfaction or dissatisfaction.
  
  Evaluations may be subjective or based on verifiable criteria. Both may be useful. Subjective evaluations can inform the agent about user preferences and satisfaction, but they do not by themselves establish whether mandatory completion criteria were objectively met.

- **Control functions**
  - **Interrupt:** temporarily stop an activity without necessarily changing the formal lifecycle state of the task, goal, or operation.
  - **Suspend:** formally change the state of a task, goal, or operation to suspended, preserving its context and progress.
  - **Resume:** continue previously interrupted or suspended work, subject to checking relevant conditions.
  - **Cancel:** abandon an activity or goal within the applicable scope; cancellation of one activity does not automatically cancel its entire task.
  - **Reprioritize:** change the order in which work is attended to without thereby changing the goals themselves.
  
  Interruption and suspension are distinct because their effects on lifecycle state differ. Their treatment must remain consistent with the task, goal, and plan lifecycles defined in Section 8.

The catalog groups functions according to their possible effect on the agent's work. The functions are not mutually exclusive, and their presence does not by itself determine what the agent may do. Their consequences depend on task context, current state, policies, constraints, and authorization.

### 15.5 Consent and authorization

A directive to execute an operation normally expresses the user's consent to that requested operation. The agent should not ask the user to repeat consent when it is already clear from the request.

Consent and the core's authorization decision remain distinct:
- **User consent** expresses that the user wants the requested operation performed. It is normally conveyed by the directive itself.
- **Core authorization** determines whether the operation is permitted under applicable policies, restrictions, scope, and conditions.

User consent does not override policies or restrictions. The core must evaluate authorization independently and must not infer permission merely from technical capability.

An additional confirmation may be required as a safeguard for an operation with particular impact or risk. Such a confirmation is not evidence that the original directive lacked consent; it is an additional condition that must be satisfied before execution. If the applicable policy does not require it, the agent should not introduce a redundant confirmation.

A later intervention such as “Do not delete it” is treated as a control intervention, such as interruption or cancellation depending on the execution state, rather than as a separate communicative function for withdrawing consent. The agent must evaluate whether the activity has stopped and what effects may already have occurred; a cancellation request does not itself prove that execution was stopped or that prior effects were reversed.

## 16. Intent interpretation

This section defines the conceptual relationship between communicative functions, user intentions, and goals. It records agreed behavior without prescribing a parser, data model, state machine, or implementation.

### 16.1 Communicative function, intention, and goal

The interpretation of a user intervention distinguishes three levels:

- **Communicative function:** what the intervention does within the interaction.
- **Intention:** what the user wants to achieve through the intervention.
- **Goal:** the concrete state or result that must be reached to satisfy an intention.

These levels are related but are not in one-to-one correspondence. A single intervention may express multiple intentions; an intention may require multiple goals; and a goal may require multiple operations. A communicative function does not, by itself, determine the intention or goal.

The directive function is named **Imperative** to avoid ambiguity in the term “order.” It indicates that the agent should perform an action and remains distinct from the instructive function.

### 16.2 Origin and determination of an intention

Two independent dimensions characterize an interpreted intention:

- **Origin:** explicit or inferred.
- **Determination:** determined, ambiguous, or indeterminate.

An inferred intention may be sufficiently determined to guide further work. Conversely, an explicitly expressed intention may remain ambiguous. The agent must not act when uncertainty affects a relevant decision and cannot be resolved responsibly from the available context.

Identification of an intention does not by itself establish that it is currently valid or that the agent is authorized to act on it.

### 16.3 Multiple intentions and their relationships to interventions

A single intervention may express more than one intention. An intention may also develop across several user interventions.

A later intervention may continue, complete parameters for, clarify, correct, modify, replace, or abandon an earlier intention. It must not be assumed to refer only to the most recently mentioned intention. An intervention may relate to several earlier intentions, and each relationship must be evaluated separately.

The relationship between an intervention and an intention is explicit and granular. One intervention may have multiple links to intentions, each with its own relationship and supporting evidence. For example, the same intervention may modify one intention, introduce another, and leave a third unchanged.

An intention may be associated with multiple tasks, and a task may contribute to multiple intentions. Intention identity is therefore independent of task identity. An intention may exist before a concrete task is established, may remain valid when no task is active, and may continue through a different task after an earlier task is closed.

### 16.4 Evaluating continuity

Continuity is a general judgment that may apply to interventions, intentions, goals, tasks, and plans. Its criteria must respect the identity and continuity conditions of the particular element being evaluated. Continuity evaluation is distinct from deciding what action to take next.

Contextual factors such as time, environment, application, execution state, antecedents, and dependencies may modify the evaluation. They do not determine identity by themselves.

Continuity is multidimensional rather than a single binary value. Initial dimensions include:

- **Semantic continuity:** continuity of meaning or purpose.
- **Contextual continuity:** continuity or relationship between relevant circumstances and antecedents.
- **Functional continuity:** continuity of the role an element performs within a task or process.

These dimensions are extensible and need not all apply to every element or situation. Each applicable dimension is evaluated independently. Its degree of continuity and the confidence in that evaluation are also kept separate: confidence describes the strength of the evidence, not the degree of continuity itself. No automatic overall score is required.

The evaluation of continuity must be distinguished from the determination of the relationship between elements. Evaluation records dimensions, degrees, confidence, and evidence; determination uses that information to decide whether the relationship is continuation, clarification, correction, modification, replacement, or another relevant relation. A determination may remain provisional or indeterminate, and may require a user clarification when uncertainty affects a relevant decision.

New evidence may lead to a revised interpretation. A revision updates the current interpretation without erasing earlier evaluations or determinations; the history and reasons for revision remain traceable. Reassessment propagates only through actual relationships and dependencies, not automatically through a hierarchy. Each affected element is evaluated individually.

If an interpretation is revised while work is in progress, the agent evaluates work not yet started, work in progress, completed operations, and persistent effects separately. A revised interpretation does not discard results or reverse completed actions automatically. Any restoration remains subject to the applicable policies and authorization.

The model distinguishes four concerns:

- **Criteria:** what is being evaluated.
- **Methods:** how the evaluation is performed.
- **Experience:** what evidence is accumulated.
- **Calibration:** how evaluation quality is improved.

Experience may improve evaluation through observations, user corrections and confirmations, patterns of successes and errors, and validated learning candidates. Such learning does not automatically change fundamental criteria, eliminate uncertainty, or replace reasoning. Evaluation methods may evolve without making the conceptual model depend on a particular algorithm.

### 16.5 Relationships between intentions

The initial model distinguishes four relationships between intentions:

- **Continuity:** the intention retains its identity and fundamental purpose across interventions.
- **Modification:** the intention retains its identity and fundamental purpose, while attributes, conditions, or scope change.
- **Replacement:** a new intention with its own identity takes the place of an earlier intention because its fundamental purpose has changed substantially.
- **Coexistence or incorporation:** a new intention is introduced without modifying or replacing the existing intentions.

These are types of relationships, not degrees of continuity. They may coexist within one intervention and must be classified for each relevant pair of intentions rather than as one label for the entire intervention.

An intervention may, for example, modify one intention, incorporate another, and leave other intentions unchanged. It may also establish a relationship between existing intentions, such as incorporating a result from one into another. A new intention must not automatically be treated as subordinate to an existing one.

When an intention is replaced, the earlier intention retains its identity and history but is no longer current. Its relationship to the replacement is recorded explicitly. Associated goals, tasks, and results are reassessed; they are not discarded automatically.

An intention may be modified while retaining its identity when its fundamental purpose remains. If that purpose changes substantially, the relationship is replacement rather than modification. This judgment is made in context; not every change in scope or conditions constitutes a new intention.

### 16.6 Intention validity and lifecycle

An intention's situation is described through three independent dimensions. They must not be collapsed into one lifecycle status or treated as mutually determining:

- **Validity:** whether the intention's fundamental purpose remains applicable.
- **Pursuit situation:** what is happening with activity directed toward satisfying the intention.
- **Outcome:** whether the intention's purpose has been satisfied or the intention has been determined to be abandoned.

These dimensions answer different questions. Satisfaction and abandonment do not automatically determine validity. A purpose may remain applicable even when the user no longer wishes to pursue it; conversely, circumstances may make a purpose no longer applicable without the user explicitly abandoning it.

Three determinations must also remain independent:

- **Identification:** which intention an intervention expresses or supports.
- **Validity:** whether that intention's purpose remains applicable in the current context.
- **Authorization:** whether the agent is permitted to perform the corresponding actions.

Identifying an intention does not establish its validity. Validity does not establish authorization.

#### Validity assessment

The evaluation of validity may be inconclusive or awaiting further work:

- **Indeterminate:** available evidence is insufficient to determine whether the intention remains valid. This describes the result of an evaluation.
- **Pending reevaluation:** a concrete reason to reassess validity has arisen, but that assessment has not yet been completed. This describes the evaluation process.

An intention may remain valid while reevaluation is pending. An indeterminate evaluation or lack of evidence does not, by itself, invalidate, abandon, suspend, or replace the intention. Validity changes only when there is a sufficient basis for that determination.

Each intention has its own validity. Relationships between intentions do not automatically propagate validity changes. A change in one intention may provide a reason to reevaluate related intentions, but each is assessed independently in light of its actual relationships and available evidence.

#### Pursuit situation

The pursuit situation distinguishes at least the following circumstances:

- **No associated activity:** no task or goal is currently being pursued in support of the intention, and no decision to suspend pursuit has been made.
- **Being pursued:** activity directed toward satisfying the intention is underway.
- **Blocked:** the intention remains valid and is intended to be pursued, but an impediment prevents or constrains progress. Examples include missing authorization, an unavailable resource, an unmet dependency, or an external condition.
- **Suspended:** pursuit has been deliberately interrupted while the intention's identity and history are retained.

No associated activity is not the same as suspension. A blocked intention is not thereby abandoned or suspended. Blocking and suspension describe different circumstances and may coexist: an intention may be blocked and subsequently have its pursuit suspended by a separate decision. These descriptions therefore must not be forced into one mutually exclusive status.

Resuming a suspended intention requires reassessing its associated goals and tasks before continuing. Their validity, relevance, conditions, and executability must be checked against the current context. Resumption does not automatically reopen them or erase their previous history.

#### Outcome: satisfaction and abandonment

**Satisfaction** means that the intention's fundamental purpose and its relevant conditions have been achieved. It is evaluated against the purpose as a whole, not by mechanically requiring every goal ever associated with the intention to be completed. Some goals may have become unnecessary, been replaced, or been discarded without preventing satisfaction. Their history remains preserved.

Partial fulfillment is recorded at the goal level. An intention may have associated goals that are completed, partially fulfilled, pending, blocked, failed, or no longer necessary while the intention itself remains unsatisfied. The intention is satisfied when its overall purpose has been achieved, even if some formerly associated goals were not completed because they were no longer needed.

**Abandonment** is a determination that the intention is no longer to be pursued. It is distinct from satisfaction and must not be inferred solely from inactivity, the passage of time, or lack of follow-up. When evidence is uncertain and the determination would affect a relevant decision, the agent should preserve that uncertainty and ask the user rather than treating the intention as abandoned.

Evidence supporting an abandonment determination may come from three sources:

- **Explicit evidence:** the user directly states that they no longer wish to pursue the intention.
- **Implicit evidence in an intervention:** the meaning of a user intervention entails that the intention is no longer wanted or applicable, even without an explicit statement of abandonment.
- **Contextual evidence:** changed circumstances provide sufficient and coherent grounds to conclude that the intention is no longer valid or desired. A contextual change that merely makes the intention less convenient, or only raises the possibility that it is no longer relevant, is not sufficient by itself.

These are sources of evidence, not separate lifecycle states. They must be evaluated in relation to the specific intention; a decision concerning a related task or another intention does not automatically establish abandonment.

Cancellation of a task, goal, operation, or procedure does not by itself mean that the associated intention has been abandoned. The user may be discontinuing only the current means of pursuing it. Likewise, satisfaction is distinct from abandonment: satisfaction means that the intended purpose and its relevant conditions have been achieved, not that the user has ceased to want that purpose.

#### Reevaluation and reactivation

Satisfaction, abandonment, and loss of validity each trigger reevaluation of the associated goals and tasks. This reevaluation is individual and does not impose an automatic destination:

- determine which goals and tasks remain necessary;
- consider whether they contribute to other active intentions;
- assess pending executions, partial effects, and obligations that may have arisen;
- determine whether work should continue, be modified, replaced, suspended, cancelled, closed, or otherwise addressed.

No associated task or goal is cancelled merely because an intention is satisfied, abandoned, or no longer valid. Shared goals must be evaluated in relation to each intention they serve and retained while they remain necessary for another.

An intention may be satisfied or abandoned and later be reactivated if the user resumes the same fundamental purpose. Reactivation preserves its identity and history, but it does not automatically reopen previous tasks or goals. Those must be reassessed individually; some may be resumed, modified, replaced, or discarded, and new goals and plans may be created. Continuity of the intention does not require continuity of its earlier goals, tasks, or plans.

The complete set of intention lifecycle states and transitions has not been finalized. The three dimensions above describe independent aspects of its situation and are not a final enumeration of every possible state or transition.

### 16.7 Preservation and contextual retrieval

Preservation of an intention is distinct from both its validity and its contextual availability:

- **Identity and history:** the fact that the intention existed and its history are retained.
- **Validity:** whether its purpose remains applicable.
- **Contextual availability:** whether it is relevant to a particular interpretation or planning decision.

An intention may therefore be preserved historically without remaining valid or being considered in every new interaction. Preservation does not imply permanent operational activity.

The initial criteria for retrieving a preserved intention as context are:

- **Explicit reference:** the user directly refers to the earlier intention; the link may be retrieved directly.
- **Contextual reference:** a new intervention appears related to an earlier intention; the relationship must be evaluated.
- **Thematic coincidence:** a similar topic alone is insufficient to establish a relationship or continuity.

If ambiguity about a contextual reference could affect a relevant decision, the agent asks the user rather than selecting an earlier intention arbitrarily.

Retrieving an intention for contextual interpretation is independent of reactivating it. The agent may retrieve a preserved intention to understand a new intervention without changing its validity. Reactivation is a separate determination and requires a basis in the current intervention and context.

## 17. Obligations

An **obligation** is an independently identifiable requirement that must be addressed. It is not a type of goal and must not be conflated with the goal or operation that may be used to satisfy it.

An obligation must have an identifiable basis. Its basis may be an instruction, policy, contract, accepted condition, or established commitment. An effect produced by an execution, or an observation of that effect, does not by itself create an obligation. An effect may give rise to an obligation when an applicable requirement establishes that the effect must be addressed.

For example, an execution may leave a document open. That is an effect or observed condition, not automatically an obligation. It becomes an obligation to close the document or leave it in a required safe state only when an applicable instruction, policy, contract, condition, or commitment requires that outcome.

### 17.1 Identity, origin, and required condition

An obligation retains its own identity and at least the following conceptual information:

- **Basis:** the instruction, policy, contract, accepted condition, or commitment that establishes the requirement.
- **Origin:** the event, execution, decision, or other circumstance from which the obligation arose. An obligation may have more than one origin.
- **Required condition:** what must be achieved or maintained for the obligation to be resolved.
- **Scope:** the applications, resources, effects, or circumstances to which the obligation applies.
- **State and extent:** whether it remains pending, has been addressed fully or partially, or has otherwise ceased to be applicable.
- **Evidence:** the information supporting its creation, current assessment, and resolution.

An obligation may survive the task or execution that originated it. Closing a task or completing an execution does not, by itself, resolve obligations that remain outstanding.

### 17.2 Obligations and goals

An obligation is a requirement to be addressed; a goal is a desired state or result to be achieved. One obligation may give rise to one or more goals intended to satisfy its required condition. Those goals retain their own identities and completion criteria.

An obligation may remain pending even when no executable goal has yet been established. The agent may need to clarify the required condition, discover a capability, obtain authorization, or determine an appropriate goal before execution can begin.

Satisfying a goal does not automatically resolve an obligation unless the evidence establishes that the obligation's required condition has been met. Conversely, an obligation may be resolved without completing every goal that was considered or associated with it, if those goals are no longer necessary and the required condition has nevertheless been satisfied or otherwise legitimately discharged.

Addressing an obligation may require new operations, procedures, resources, or authorizations. The existence of an obligation does not itself grant the agent the capability or permission to act.

### 17.3 Responsibility, management, execution, and verification

The model distinguishes four roles:

- **Responsible actor:** the actor accountable for ensuring that the obligation is addressed.
- **Manager:** the actor that tracks the obligation, maintains its status, and coordinates its treatment.
- **Executor:** the actor that performs operations intended to satisfy the required condition.
- **Verifier:** the actor or component that evaluates and supplies evidence about whether the required condition has been met.

These roles may be held by the same actor or distributed among different actors and components. Delegating execution does not automatically transfer responsibility. The agent may manage and track an obligation whose responsible actor is the user, an external component, or another party; doing so does not make the agent its responsible actor or authorize it to act on another actor's behalf.

Responsibility for an obligation does not require the responsible actor to perform every operation personally. For example, the agent may remain responsible for ensuring that a document is saved, while an application adapter performs the save operation and a separate component verifies the resulting file.

The obligation model must preserve the distinction between responsibility, technical capability, and authorization. Knowing that an obligation exists, or being responsible for its resolution, does not grant permission to perform a particular action.

### 17.4 Dependencies between obligations

Obligations may depend on other obligations. Their relationships may be:

- **Mandatory:** one obligation must be resolved before another can be addressed or considered resolved.
- **Alternative:** resolving one of several specified obligations is sufficient to satisfy the dependency.
- **Conditional:** a dependency applies only when a stated condition holds.

Each obligation retains its own identity even when it shares an origin, required condition, or dependency with another. Resolving one obligation does not automatically resolve another. If a dependency is resolved, removed, or becomes inapplicable, the affected obligations are reevaluated individually.

These relationships describe conceptual dependencies and do not prescribe a particular graph, data structure, or execution order.

### 17.5 Resolution and evidence

An obligation may cease to be pending in different ways. These outcomes must remain distinct:

- **Fulfilled:** the required condition was actually satisfied, supported by appropriate evidence.
- **Waived:** an actor with sufficient authority explicitly dispensed with the requirement. A waiver cannot override a superior policy or a requirement beyond the authority of the actor granting it.
- **Superseded:** another obligation has formally taken its place. The relationship to the replacement obligation is retained.
- **No longer applicable:** it was determined that the obligation no longer applies under the relevant circumstances.

A waived, superseded, or no-longer-applicable obligation must not be recorded as fulfilled. Its history and the basis for the determination remain traceable.

Resolution may be partial. The record must identify which part of the required condition has been addressed and what remains pending; partial resolution must not be represented as full fulfillment.

Every resolution determination requires evidence appropriate to the obligation and the consequences of declaring it resolved. For fulfillment, evidence must support that the required condition was met. For waiver, supersession, or loss of applicability, evidence must support the authority or circumstances that justify that outcome.

## 18. Functional processing and active-work supervision

This section describes the functional flow by which the core transforms normalized user interventions into interpreted work, plans, and verified outcomes. It consolidates the agreed responsibilities and relationships across the preceding sections. It does not prescribe software modules, internal data structures, algorithms, protocols, or implementation technologies.

The flow is iterative rather than a rigid pipeline. A consultation may end with an answer without creating a task or goal; an intervention may update existing work; and execution may begin progressively when its first required stage is sufficiently defined and authorized. New evidence may require revisiting only the affected parts of the flow.

### 18.1 Functional flow

The core's functional processing comprises:

1. **Communicative interpretation:** identify what each part of a normalized intervention does and what content, conditions, restrictions, and references it conveys.
2. **Contextual resolution:** determine which conversational, task, execution, and environmental elements the intervention refers to.
3. **Intention determination:** establish the intentions expressed or affected and determine their relationships to earlier intentions.
4. **Goal construction and revision:** identify the results required to satisfy those intentions, reusing or updating existing goals where appropriate.
5. **Task management:** determine whether work belongs to a new or existing task and maintain the task's scope and lifecycle.
6. **Planning:** generate, evaluate, and select plans that can achieve the relevant goals.
7. **Execution-readiness evaluation:** determine whether the selected plan and its individual operations can begin under current conditions.
8. **Execution, observation, verification, and learning:** carry out authorized operations, assess their effects, verify results, preserve evidence, and evaluate reusable knowledge.
9. **Active-work supervision:** monitor relevant conditions throughout active interpretation, planning, and execution, and initiate reassessment when those conditions change.

These responsibilities are functionally related but are not required to occur once each or in a fixed order. A new intervention or observation may enter the process at the point relevant to the work it affects.

### 18.2 Interpretive units and contextual resolution

A normalized user intervention retains its identity even when it contains multiple communicative contributions. The core may distinguish smaller interpretive units within it so that each contribution can be evaluated at the appropriate level of detail. These units remain linked to the original intervention; they are not treated as independent interventions.

An intervention may perform several communicative functions and express or affect several intentions. A restrictive contribution, such as a prohibition or condition, does not automatically constitute a separate intention. Each unit retains its interpreted content, function or functions, scope, explicit parameters and restrictions, relevant references, and uncertainty.

Contextual resolution considers explicit references, conversational continuity, active task and execution context, environmental context, and recorded relationships between interventions and intentions. Temporal proximity is evidence but does not establish a relationship by itself. A historical intention may be retrieved without being reactivated.

One intervention may affect several earlier intentions. Each intervention-to-intention relationship is evaluated independently, with explicit scope taking precedence over unsupported contextual association. Determining one relationship does not determine the others. Uncertainty affecting one unit or relationship should not prevent processing other sufficiently determined contributions when they can be handled independently.

The core distinguishes:
- whether an intention exists;
- whether it has been identified;
- whether its meaning and relationship are sufficiently determined;
- whether acting on it is authorized.

These are separate questions. Failure to identify an intention does not establish that none exists, and identifying an intention does not authorize action.

### 18.3 Interpretation evidence, uncertainty, and revision

The core distinguishes the evidence received, the interpretation made from that evidence, and the interpretation currently relied upon. Interpretations retain their provenance, supporting evidence, uncertainty, and relationships to the relevant intervention and intentions.

Ambiguity is handled in proportion to evidence and the consequences of error:
- **Contextually resolvable:** available evidence supports a sufficiently clear interpretation, which may be used while retaining its contextual basis.
- **Provisional hypothesis:** one interpretation is better supported, but uncertainty remains. The hypothesis may guide further information gathering, but must not authorize consequential action when the unresolved uncertainty matters to that action.
- **Requires consultation:** materially different interpretations remain plausible and the available evidence does not responsibly distinguish them; the core asks the user or other appropriate decision-maker.

The assessment must not depend solely on a numerical confidence score. It considers linguistic and contextual evidence, consistency with established relationships, consequences of error, reversibility of a contemplated action, and whether more evidence can be gathered without changing the environment. Uncertainty is localized to the affected interpretive unit or relationship.

New evidence may confirm, refine, contradict, or refute an earlier interpretation. The core updates the current interpretation and records the reason and evidence for the revision; earlier interpretations and determinations remain in the history. Reassessment propagates through actual relationships and dependencies, not merely through thematic similarity or temporal proximity.

The provenance of a revision must distinguish:
- **User correction or clarification:** the user explicitly corrects information or clarifies what was intended.
- **Agent inference revision:** the core determines that its earlier interpretation was unsupported or incorrect.
- **New contextual evidence:** an environmental or other observation changes what can reasonably be inferred without the user explicitly correcting the intervention.

A user correction may establish what the user intended at the time of the original intervention, even though the correction is received and recorded later. The record must therefore preserve both the clarified intended meaning and when the core learned or determined it. It must not rewrite what the core previously understood, decided, or did.

If a revised interpretation affects work already underway or completed, the core evaluates unstarted work, work in progress, completed operations, persistent effects, and outstanding obligations separately. A correction does not erase an execution or reverse its effects automatically. Restoration or compensation is a separate decision subject to feasibility, risk, policy, and authorization.

### 18.4 From intentions to goals

For each sufficiently determined intention, the core identifies the desired state or result and the conditions by which its achievement can be assessed. An intention does not necessarily require a new goal: it may be satisfied by an answer or may be served by existing goals.

Before creating a goal, the core evaluates whether an existing goal already represents the required result with compatible completion criteria, scope, and constraints. Similar subject matter alone is insufficient grounds for reuse. Goals that serve distinct purposes or have materially different conditions may remain independent.

The core may infer intermediate goals or subgoals when they are necessary to achieve a requested result. Their inferred origin must remain explicit, and each must be justified by its contribution to the goal that requires it. An inferred intermediate goal is not a new intention attributed to the user and does not grant additional authorization.

A goal may be associated with multiple intentions, as described in Section 8.14, and may also be associated with multiple tasks when the same result legitimately contributes to each task. These relationships do not merge the identities of the intentions or tasks, nor do they alter the goal's own scope and completion criteria.

A new intervention may add conditions, restrictions, parameters, priorities, or dependencies to an existing goal. The core preserves the goal's identity when its fundamental desired result remains the same. A substantial change to that result may require a distinct goal. Earlier assessments and completion decisions are retained rather than retroactively rewritten.

### 18.5 Task management and scope

The core determines whether an intervention creates a task, continues or modifies an existing task, resumes suspended work, or requires no task. A consultation or other interaction may be resolved without creating a task.

Tasks, intentions, and goals retain independent identities and relationships. A task may address several intentions and contain several goals; an intention may be associated with several tasks; and a goal may contribute to more than one task. Closing a task does not by itself satisfy its associated intentions or goals, and completing a goal does not by itself close every task associated with it.

A task may incorporate goals that become necessary after the task has begun, provided they fall within the original assignment's scope or arise legitimately from its requirements, conditions, or consequences. Their incorporation and justification must be recorded. The task must not be expanded silently; a change that materially exceeds the assignment's scope requires an appropriate user decision or authorization.

Changes to an intention or goal require the core to reassess the affected task and its remaining work. Cancelling one goal or operation does not automatically cancel the task or other goals. Effects and obligations that survive the original work remain independently managed under Sections 9 and 17.

### 18.6 Planning and candidate plans

Planning follows the strategic, operational, and procedural levels defined in Section 8.2. The core may progressively specify only the work needed to make safe and coherent progress; it need not resolve every later procedure before beginning the first sufficiently defined stage.

The core may maintain multiple candidate plans for the same goal or set of goals at the same time. Generation, evaluation, and selection remain distinct. Candidates are compared against mandatory requirements, preferences, capabilities, dependencies, availability, risks, effects, reversibility, resources, and authorization. The selected plan and material reasons for selection are traceable. A candidate's existence or selection does not itself authorize execution.

Plan alternatives and versions are preserved according to Sections 8.10–8.13. A change in procedure may preserve the operation and goal; a change in operations may preserve the goal; and a change to the goal itself requires a goal revision rather than being disguised as plan adaptation.

### 18.7 Execution-readiness evaluation

Selection of a plan does not establish that it can begin. The core evaluates execution readiness both for the plan as a whole and for each operation. The assessment considers at least:

- technical feasibility and compatibility of the required capability implementations;
- current availability of applications, components, resources, and dependencies;
- sufficiency and determination of required information and parameters;
- applicable policies, user restrictions, and authorization;
- expected effects, risks, scope, persistence, and reversibility;
- the expected result and evidence needed for verification;
- the treatment of partial, uncertain, failed, or potentially duplicated effects;
- feasible recovery or compensation and the authorization required for it.

The assessment outcome is distinct from the lifecycle state of a plan, goal, task, or operation. Relevant outcomes include:
- **Executable:** the assessed plan or operation may begin under current conditions.
- **Conditionally executable:** identified conditions remain to be satisfied before it may begin.
- **Blocked:** a concrete impediment currently prevents progress.
- **Requires consultation:** a decision, clarification, or authorization from the user or another responsible authority is needed.
- **Not viable:** no currently known alternative satisfies the applicable mandatory requirements.
- **Indeterminate:** available evidence is insufficient to establish executability.

These outcomes describe the assessment, not additional lifecycle states. In particular, conditionally executable does not mean executable now. An operation may be ready even when a later operation is not, provided that dependencies, constraints, and authorizations permit the ready operation to proceed. The core must not bypass an unresolved prerequisite by relying on the readiness of another operation.

Readiness is contextual and time-dependent. A change in availability, information, environment, authorization, or risk may require reassessment before an operation begins or continues.

### 18.8 Execution, observation, verification, and learning

When an operation is authorized and ready, the core initiates it through an appropriate external component and retains the links to the originating task, intention, goal, plan version, operation, authorization, and execution attempt. Distinct attempts must remain distinguishable. A retry must not inadvertently duplicate effects when the earlier execution state is uncertain.

Execution completion and goal fulfillment are different determinations. A component's report that an operation completed is evidence about the execution, not conclusive proof that the expected result was achieved. Verification evaluates the resulting state against the goal's completion criteria using evidence appropriate to the result and its consequences.

The assessment may establish a verified result, partial result, failure, or indeterminate outcome. Observed facts must remain distinct from interpretations of those facts. Partial or uncertain effects are assessed against applicable instructions, policies, contracts, accepted conditions, and commitments to determine whether an obligation exists or requires reevaluation; an effect alone does not create an obligation.

Observations and verification results may require continuation, procedural adaptation, plan reevaluation, selection of another plan, suspension, consultation, or recovery. Adaptation must preserve the goal and its completion criteria unless a justified goal revision is made. Only affected operations, goals, tasks, obligations, and plans are reevaluated; unrelated work is not changed automatically.

Historical records preserve what was observed, interpreted, decided, authorized, attempted, and verified. Learning evaluates whether evidence supports reusable semantic, capability, procedural, or experiential knowledge. An individual observation or successful execution does not automatically establish a generally valid capability or procedure. Candidate knowledge is assessed and validated according to its evidence, conditions, scope, and consequences, as described in Sections 10 and 11.

### 18.9 Continuous supervision of active work

The core supervises active work continuously across interpretation, contextual resolution, goal and task management, planning, execution, and verification. Supervision is not limited to waiting for notifications from external components or to periods in which an operation is actively executing.

It may identify, for example, that an expected response has not arrived, relevant context has changed, a required resource is no longer available, a plan has become unsuitable, or an operation has lost its conditions for safe execution. Such observations may trigger reassessment of the affected interpretation, relationships, goals, tasks, plans, readiness evaluations, or executions.

Supervision must be scoped to active work and relevant conditions. It does not establish autonomous environmental observation or autonomous initiation of work when no task or other active work exists. That proactive behavior remains outside the initial functional scope, although the broader architecture should not preclude it.

The supervision responsibility does not prescribe a polling interval, timer, background process, event mechanism, or other technical implementation. Those decisions remain open.

## 19. Initial experimental boundary

The initial experimental universe is Windows desktop applications. It includes complementary targets with different experimental purposes:

- **Notepad** provides a deliberately constrained environment for validating elementary perception, input, focus handling, and text insertion.
- **Microsoft Office desktop applications**—Word, Excel, and PowerPoint—provide richer environments for investigating application structure, document content, interface state, semantic operations, and verification. PowerPoint is the first application with a separately documented observation design. Outlook may be considered later.

The Notepad experiments and Office experiments are complementary; the expansion to Office does not invalidate or replace the elementary work performed with Notepad.

A subsequent experimental universe is web applications and Google Workspace. Its inclusion does not decide whether browser-based interaction or direct service APIs should be preferred. That choice must be evaluated against the capabilities and requirements of each task.

These experimental targets do not define the system's permanent scope. The conceptual model remains open to other applications, operating systems, services, and interaction modalities.

## 20. Open design questions

The following are intentionally not settled by this document:
- the programming language and runtime;
- the UI automation and input mechanisms;
- the perception and application-discovery technologies;
- the technical form, protocol, and transport of contracts between the core and external components;
- the representation and persistence of actions, capabilities, knowledge, and procedures;
- the discovery, characterization, compatibility assessment, and contextual resolution of capabilities;
- the concrete representation of capability contracts, dependencies, parameters, and provider implementations;
- the technical organization of traceability records, their correlation, retention, privacy, and deletion;
- the learning, experimentation, and validation algorithms;
- the model providers and multimodal processing pipeline;
- the representation and lifecycle of normalized user input, conversational context, and communicative functions;
- the concrete policy language, risk assessment, and authorization workflow;
- the boundaries and implementation of persistence, event distribution, and background activity;
- the mechanism for future proactive exploration and autonomous initiation of tasks.

These questions require explicit design decisions before implementation. This document should be updated when those decisions are made.
