# AquaBio — Part 2 Submission Guide

**Course:** Software Development and Documentation  
**Project milestone:** Part 2 — Project Plan  
**Due:** Week 7 (according to the course project description)  
**Required deliverables:** SDP, SRS, SDD, and STP

This page is the entry point for the four Part 2 documents in the AquaBio repository. It is a navigation page, not an additional fifth deliverable.

## Student Team

| Student Name | University ID |
|---|---:|
| Yousef Roshdy Yousef Yousef | 202310741 |
| Fayiz Mohammad Fayiz Al Shawaheen | 202310742 |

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

- Confirm that the registered group has **2–3 students** and add the actual student names and assigned responsibilities to the project plan.
- Make sure each group member uses their own GitHub account and has genuine contributions to the project deliverables, as required by the course description.
- The repository is currently **public**, so the instructor can open the repository link without a collaborator invitation.
- Open all four documents on GitHub and check that the diagrams and relative links display correctly.
- Review the project scope, roles, and business rules with the team. Do not describe pending stakeholder decisions as approved facts.
- Read and verify every document, then adapt the wording to reflect the team's own work and understanding. Every member should be able to explain the submitted material individually.
- The course description does not specify a required Word/PDF format or a submission-platform URL. Follow any additional format or submission instructions announced by the instructor.

## 4. Document Status and Known Limitations

The documents are prepared from the current repository, API behavior, and Oracle database structure. The following limitations are deliberately recorded and must remain clear during the discussion:

- **Requirements gathering:** no customer, cashier, or store-owner interviews or surveys have been conducted yet. Stakeholder validation is pending.
- **UI mockups:** the SVGs are illustrative wireframes, not screenshots of the running application.
- **Performance:** the 3-second p95 target at 10 concurrent users is proposed; it has not been measured.
- **Testing:** the STP contains planned test cases. They have not been executed, so they must not be reported as Passed.
- **Security and authorization:** tank-ownership checks for fish evaluation/addition, stock-removal ownership, voucher ownership, and the intended cashier role need implementation or confirmation before those workflows can be described as fully secured.

These limitations do not replace the required documents; they identify what is known, what is proposed, and what still needs verification.
