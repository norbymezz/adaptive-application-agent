# Adaptive Application Agent

A multimodal agent that perceives, learns, and controls software applications through natural language, voice, visual input, and gestures.

## Purpose

The project explores a general-purpose agent capable of understanding a user's requested outcome, discovering the capabilities and current state of software applications, carrying out authorized operations, and checking whether those operations succeeded.

The intended interaction loop is:

`observe → interpret → act → verify → record`

The agent should not depend on a single input modality or a single application. Voice, text, images, camera input, and gestures are possible ways to express intent or provide context. Application control is a separate concern: once an intent has been interpreted, the control system should resolve it using the capabilities available in the current application and state.

## Scope

The initial experimental universe is **Windows desktop applications**. It includes two complementary directions:

- **Notepad**, as a deliberately constrained environment for elementary perception, input, focus handling, and text insertion experiments.
- **Microsoft Office desktop applications**—Word, Excel, and PowerPoint—as richer environments for studying application structure, document content, interface state, semantic operations, and verification. PowerPoint is the first application for which a detailed observation design has been established. Outlook may be considered later.

These are experimental targets, not architectural boundaries. The design should allow additional applications, operating systems, and interaction modalities to be introduced without redesigning the core concepts.

A subsequent experimental universe is **web applications and Google Workspace**. Its inclusion in the broader direction does not imply a decision to prefer browser automation over direct APIs, or vice versa.

The project includes these concerns:

- **Perception:** observe applications, windows, interface elements, content, and relevant state.
- **Intent interpretation:** transform natural-language or multimodal input into an explicit goal.
- **Capability discovery and modeling:** identify operations an application can support and the conditions under which they are available.
- **Action execution:** perform authorized interactions through suitable mechanisms.
- **Verification:** determine whether an action or operation produced its expected effect.
- **Learning and records:** retain validated knowledge about capabilities and procedures, with provenance and safeguards.

## Architectural principles

- Keep input modalities independent from application-control mechanisms.
- Separate general action concepts from application-specific implementations.
- Distinguish primitive actions, semantic operations, and multi-step procedures.
- Treat discovered capability, executable knowledge, and authorization as separate facts.
- Verify outcomes instead of assuming that issuing an input means the task succeeded.
- Preserve traceability, reversibility where possible, and explicit permission boundaries.
- Avoid coupling the core to one application or one automation technology.

## Experimental direction

The work proceeds incrementally. Notepad experiments investigate elementary mechanisms in a constrained environment. Office experiments extend observation and control to richer document models and interfaces. The PowerPoint observation design is documented separately; it is an approved design, not an implemented or verified capability.

Higher-level operations and procedures can then be composed from validated capabilities and tested incrementally. The web/Google Workspace universe follows as a separate expansion of the experimental scope.

No particular programming language, automation framework, model provider, or internal data representation is mandated by this overview. Those are implementation decisions to be made when the relevant design is established.

## Documentation

- [Working rules](AGENTS.md)
- [Concepts and terminology](docs/concepts.md)
- [Functional validation scenarios](docs/validation-scenarios.md)
- [PowerPoint observation design](docs/design/powerpoint-observation.md)
- [First operation design: text.insert](docs/design/text-insert.md)
- [Technical design proposal: Windows/Notepad text.insert](docs/design/text-insert-technical.md)
- [Windows Notepad insertion experiment runner](experiments/windows-notepad-insertion/README.md)
- [Windows PowerPoint COM discovery experiment](experiments/windows-powerpoint-discovery/README.md)
- [Windows PowerPoint UI Automation discovery experiment](experiments/windows-powerpoint-uia-discovery/README.md)

## Project status

The repository combines foundational design with isolated Windows/Notepad experiments. The document-discovery experiment has been run and its observed results are documented. An insertion-test runner, seven fixtures, and C1-C3 input-event diagnostics have been executed on the project owner's Windows environment: Unicode-only input and isolated Enter passed, while their mixed sequence reproduced a text-substitution failure. D1 was also executed: separating Enter and Unicode into consecutive calls did not resolve the substitution. D2/D3 remain pending. A separate clipboard/paste diagnostic E1 passed on the owner's Windows/Notepad environment for plain ASCII insertion. E2, using Latin diacritics, symbols, and supplementary Unicode characters without line breaks, also passed on the owner's Windows/Notepad environment with exact document comparison and clipboard-format-list restoration. E3, which tests one CRLF line break in an ASCII clipboard payload, passed on the owner's Windows/Notepad environment with exact clipboard readback, exact full-document UIA comparison, and clipboard format-list restoration (run `20261212-220519-471`). A review finding led to an additional UIA revalidation after clipboard staging and immediately before Ctrl+V. The updated build succeeded and E3 passed again on the owner's Windows/Notepad environment (run `20261213-122447-954`), confirming the guard on that execution. E4-E6 have now been executed on the owner's Windows/Notepad environment. E4 inserted its tab payload exactly on run `20261213-181705-290`, but clipboard restoration failed with `CLIPBRD_E_CANT_OPEN`; an earlier E4 run on the same day had confirmed restoration, so the failure is intermittent. E5 did not execute the paste on run `20261213-182800-764`: its synthetic five-format baseline failed exact validation before clipboard staging, while restoration of the real clipboard format list was confirmed and the document remained unchanged. E6 detected focus loss and correctly blocked Ctrl+V on run `20261213-183148-518`, leaving the document unchanged, but clipboard restoration again failed with `CLIPBRD_E_CANT_OPEN`. Thus tab insertion and focus blocking were observed to work in their respective runs, while clipboard restoration is not yet reliable and E5's synthetic baseline validation remains unresolved. These diagnostics do not establish a verified `text.insert` capability or production implementation; clipboard-related defects are deferred rather than treated as blockers for the broader application-control project. The general validation-scenario catalog remains a conceptual specification, not an executable test suite.

The PowerPoint observation design is approved and documented. The initial read-only COM discovery runner in `experiments/windows-powerpoint-discovery/` has been built and executed on the project owner's Windows environment. Its initial P1–P4 coverage is partially verified: connection, slide/shape inventory, table content, chart series (including formulas and values), and recursive group inspection worked in the tested presentation. Some individual COM properties remain inaccessible, and text formatting, complete chart/table details, picture metadata, and other cases are still incomplete. The passive UI Automation discovery runner, including read-only selection-state queries and compact per-run selection summaries/comparisons, has been built and executed on the project owner's Windows environment. Manual selection tests detected changes associated with selecting a chart and a picture. In the inspected slide-4 state, UIA exposed the slide editing-area container but no individual slide-object descendants; its SelectionPattern returned an empty selection. An independent COM inspection identified the slide's five shapes, including TextBox 7 and its text. A direct COM/UIA correspondence for that text box was not established. These findings are documented in the UIA experiment README and are limited to the tested PowerPoint build, presentation, and states. Structural path comparisons are diagnostic and do not establish persistent element identity.
