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

## 6. Capability, knowledge, and authorization

These are distinct concepts:

- **Capability identified:** there is evidence that an application can perform an operation.
- **Executable knowledge:** the system has a procedure or implementation that describes how to perform it under specified conditions.
- **Authorization:** the system is permitted to perform the operation in the current context.

Knowing how to close a window does not mean the agent is authorized to close it. Discovering that an application supports an operation does not prove that a safe or validated procedure is available.

Authorization must not be inferred solely from technical capability or learned behavior.

## 7. Knowledge and learning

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

## 8. Exploration and experimentation

The agent should be able to discover procedures through exploration and controlled experimentation, not only learn as a side effect of completing user-requested tasks.

Two forms of exploration are distinguished:

- **Goal-directed exploration:** investigate how to perform an operation because an active goal requires it. This is within the initial functional scope.
- **Proactive exploration:** investigate application or environment capabilities without an active user-requested goal requiring that investigation. The architecture should allow this future capability, but it is not part of the initial functional scope.

Exploration may include observation, hypothesis generation, experiment selection, risk assessment, execution of an authorized experiment, analysis of evidence, and creation of candidate knowledge.

### 8.1 Experimentation boundaries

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

## 9. Policies and authorization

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

## 10. Perception, execution, and verification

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

During an active task, the agent must be able to receive observations of environmental changes and use them to adapt its procedure while preserving the original goal. Examples include an unexpected dialog, an unavailable website, a failed operation, or a newly discovered alternative.

This task-related observation and adaptation is part of the initial functional scope.

The ability to observe the environment continuously and initiate new tasks autonomously without an active user-requested goal is a future capability. The architecture should not preclude it, but it is not required for the initial system.

## 11. Initial experimental boundary

Windows and Notepad are the initial experimental environment. They provide a constrained setting in which to validate perception, elementary actions, semantic operation mapping, and verification.

They do not define the system's permanent scope. The conceptual model should remain open to other applications, operating systems, and interaction modalities.

## 12. Open design questions

The following are intentionally not settled by this document:
- the programming language and runtime;
- the UI automation and input mechanisms;
- the perception and application-discovery technologies;
- the general contracts between the core and external components;
- the representation and persistence of actions, capabilities, knowledge, and procedures;
- the learning, experimentation, and validation algorithms;
- the model providers and multimodal processing pipeline;
- the concrete policy language, risk assessment, and authorization workflow;
- the boundaries and implementation of persistence, event distribution, and background activity;
- the mechanism for future proactive exploration and autonomous initiation of tasks.

These questions require explicit design decisions before implementation. This document should be updated when those decisions are made.
