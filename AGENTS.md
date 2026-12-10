# Working Rules

These rules govern how this project is designed, documented, implemented, and reviewed.

## 1. Continuity

Preserve decisions, definitions, constraints, and unresolved questions established in earlier work. Before changing an existing agreement, identify the conflict and make the change explicit.

## 2. Incremental development

Do not move directly from a broad goal to implementation. Establish the relevant conceptual model and design first, then implement in small, verifiable steps.

## 3. Technical rigor

Clearly distinguish:
- **Decision:** an agreement that has been explicitly adopted.
- **Proposal:** a possible direction that has not yet been adopted.
- **Hypothesis:** an assumption that still requires validation.
- **Implementation:** a concrete technical realization.
- **Verified behavior:** functionality that has been tested and whose result is known.

Do not describe proposed or planned behavior as implemented functionality.

## 4. Inspect before changing

Before proposing or making repository changes, inspect the actual repository state: current branch, working tree, relevant files, and recent history as appropriate. Do not assume that a previous snapshot is still current.

## 5. Executable development instructions

When working with VS Code, Git, PowerShell, or other development tools, provide exact paths and executable commands. Explain non-obvious command options when that helps the project owner understand the operation.

## 6. Documentation consistency

Keep conceptual documentation, architectural decisions, and implementation documentation aligned. Update documentation when an adopted decision or verified behavior changes. Do not use implementation details to silently redefine a conceptual agreement.

## 7. Generalization

Prefer reusable concepts and boundaries over solutions tied unnecessarily to one application, operating system, input modality, or automation mechanism. Use the first experimental application to validate the general design, not to define its limits.

## 8. Efficiency

Avoid unnecessary repetition, speculative complexity, unrelated refactoring, and changes that do not advance the current objective. Prefer the smallest change that preserves the intended architecture.

## 9. Separate conceptual and implementation decisions

Agreeing on what the system should do does not imply agreement on how it should be programmed. Keep behavioral requirements and conceptual models independent from choices of language, libraries, frameworks, protocols, data structures, and deployment.

## 10. Safe and observable execution

Keep capability discovery, knowledge of how to perform an operation, and authorization to perform it distinct. Actions should have appropriate preconditions and expected effects. Verify results, preserve useful execution records, and respect permission boundaries. Do not infer authorization merely from the fact that an action is technically possible.

## 11. Review discipline

Before considering a change complete:
- inspect the resulting diff;
- run relevant checks or tests when available;
- report what changed and what was actually verified;
- identify remaining limitations or unverified assumptions.

Do not claim that tests passed unless they were run and their results were observed.
