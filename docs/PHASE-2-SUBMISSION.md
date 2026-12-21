# AquaBio — Part 2 Submission Guide

**Course:** Software Development and Documentation  
**Project milestone:** Part 2 — Project Plan  
**Due:** Week 7 (according to the course project description)  
**Required deliverables:** SDP, SRS, SDD, and STP

This page is the entry point for the four Part 2 documents in the AquaBio repository. It is a navigation page, not an additional fifth deliverable.

## 1. The Four Documents to Submit

### 1. Software Development Plan (SDP)

[Open the Software Development Plan](SDP/01-software-development-plan.md)

Explains how the team plans and controls the project: the selected Scrum approach, roles, backlog, WBS, Gantt schedule, monitoring, risks, and milestones.

### 2. Software Requirements Specification (SRS)

The SRS is organized into these sections:

1. [Stakeholders and Actors](SRS/01-stakeholders-and-actors.md) — who is involved and what each actor needs.
2. [Use Case Catalog](SRS/02-use-case-catalog.md) — the system's main user goals and workflows.
3. [System Use Case Diagram](SRS/03-use-case-diagram.svg) — rendered one-page diagram; [editable PlantUML source](SRS/03-use-case-diagram.puml).
4. [Requirements Gathering](SRS/04-requirements-gathering.md) — how requirements were identified, organized, and tracked.
5. [Functional Requirements](SRS/05-functional-requirements.md) — what the system shall do.
6. [Non-Functional Requirements](SRS/06-non-functional-requirements.md) — quality, security, performance, and operational expectations.

### 3. Software Design Description (SDD)

1. [System Architecture](SDD/01-system-architecture.md) — how Flutter, the API, Oracle, and external services fit together.
2. [UI Mockups](SDD/02-ui-mockups.md) — the main application screens and workflows. The SVG mockup files are in [SDD/assets](SDD/assets/).
3. [Class Diagram](SDD/03-class-diagram.md) — important Flutter and ASP.NET Core classes and their dependencies.
4. [ER Diagram](SDD/04-er-diagram.md) — the Oracle entities, keys, and relationships.

### 4. Software Test Plan (STP)

[Open the Software Test Plan](STP/01-software-test-plan.md)

Explains the testing approach, test environment, test data, entry/exit criteria, test cases, defect handling, and requirement traceability.

**Important:** The STP is a plan. Its test cases must not be described as Passed until they have actually been executed and the results recorded.

## 2. Simple Explanation for the Discussion

Use these four questions to explain the documents:

- **SDP:** How will we organize and manage the project?
- **SRS:** What should AquaBio do, and what are its requirements?
- **SDD:** How is AquaBio structured and designed?
- **STP:** How will we check that AquaBio works correctly?

A simple summary of the project is: AquaBio has a Flutter client, an ASP.NET Core Web API, an Oracle database, and integrations for AI assistance, weather information, and push notifications.

## 3. Final Submission Checklist

- [ ] Confirm the registered group has 2–3 students and the correct student names.
- [ ] Make sure each group member can access the repository using their own GitHub account and has genuine contributions to the deliverables.
- [ ] The repository is currently private. Give the instructor access, or make it public only if that is permitted by the instructor/course rules. Do not submit a private link that the instructor cannot open.
- [ ] Open all four documents and check that their diagrams and relative links display correctly.
- [ ] Confirm the project's actual status, team roles, and stakeholder decisions. Do not present pending decisions as approved facts.
- [ ] Read and understand the documents. Rewrite or adapt the working drafts in the team's own words and verify them against the actual project.
- [ ] If the instructor or submission platform requests a specific format (for example PDF or Word), export the four documents in that format as well as keeping them in GitHub.
- [ ] Submit the repository link and this Part 2 index through the submission channel specified by the instructor.

## 4. Academic Integrity and Status

The course project description explicitly warns that copying and pasting from any source, including generative AI tools, can result in a zero mark. These repository documents are working drafts and study aids. The student team must review, understand, correct, and rewrite/adapt the content to reflect its own work before submission and must be able to explain it individually during the discussion.

The course description specifies the four Part 2 document names and Week 7 milestone. It does not specify a single mandatory file format or provide a submission-platform URL in the project description. Follow any newer instructions announced by the instructor.
