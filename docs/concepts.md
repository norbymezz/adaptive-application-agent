# Concepts and Terminology

This document records the project's current conceptual model. It describes intended behavior and architectural distinctions; it does not prescribe a programming language, framework, data schema, or implementation strategy.

Terms marked as proposals remain open to refinement. A conceptual agreement must not be mistaken for an implementation decision.

## 1. General model

The agent receives information through one or more interaction modalities, interprets a goal, observes the relevant application context, resolves the goal into operations it knows how to perform, executes authorized actions, verifies their effects, and records the experience.

A useful high-level cycle is:

`observe → interpret → act → verify → record`

The cycle may repeat. Verification can reveal that the initial interpretation was incomplete, that an application is in an unexpected state, or that an alternative procedure is required.

## 2. Modality-independent control

The user may provide intent or context through voice, text, images, camera input, gestures, or other modalities.

Perception and input interpretation should be independent from application control. The control system should receive a structured intent and relevant context rather than needing to know whether the intent originated as speech, text, or a gesture.

This separation allows modalities to evolve independently and permits several modalities to contribute to one task.

## 3. Three levels of action and operation

The system distinguishes three conceptual levels:

### 3.1 Elementary actions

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

### 3.2 Semantic operations

A semantic operation expresses what the user or system wants to accomplish, independently of the low-level interaction used to achieve it.

Examples:
- `document.save`;
- `text.insert`;
- `window.activate`;
- `menu.open`.

A semantic operation may map to different elementary actions depending on the application and its current state.

For example, `document.save` might use `Ctrl+S` in one application, a menu command in another, or an application API where available. The operation is the same at the conceptual level; its implementation is context-dependent.

### 3.3 Procedures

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

## 4. General action catalog and application-specific implementations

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

## 5. Capability, knowledge, and authorization

These are distinct concepts:

- **Capability identified:** there is evidence that an application can perform an operation.
- **Executable knowledge:** the system has a procedure or implementation that describes how to perform it under specified conditions.
- **Authorization:** the system is permitted to perform the operation in the current context.

Knowing how to close a window does not mean the agent is authorized to close it. Discovering that an application supports an operation does not prove that a safe or validated procedure is available.

Authorization must not be inferred solely from technical capability or learned behavior.

## 6. Learning and reuse

Elementary actions provide the foundation from which more complex procedures can be built. Learning a new procedure should reuse validated elementary capabilities rather than relearn them as part of every new task.

For example, learning a procedure to create and save a document should reuse already validated abilities such as focusing a window, entering text, interacting with controls, and verifying a file operation.

Knowledge should be distinguished by its validation status and provenance. An observed event, an inferred capability, a candidate procedure, and a validated procedure are not equivalent.

Learning should be incremental and should not silently convert an unverified observation into a trusted capability.

## 7. Perception, execution, and verification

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

## 8. Initial experimental boundary

Windows and Notepad are the initial experimental environment. They provide a constrained setting in which to validate perception, elementary actions, semantic operation mapping, and verification.

They do not define the system's permanent scope. The conceptual model should remain open to other applications, operating systems, and interaction modalities.

## 9. Open design questions

The following are intentionally not settled by this document:
- the programming language and runtime;
- the UI automation and input mechanisms;
- the perception and application-discovery technologies;
- the representation and persistence of actions, capabilities, and procedures;
- the learning and validation algorithms;
- the model providers and multimodal processing pipeline;
- the permission and confirmation policy in concrete execution scenarios.

These questions require explicit design decisions before implementation. This document should be updated when those decisions are made.
