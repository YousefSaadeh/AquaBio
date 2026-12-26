# AquaBio — Software Development Plan (SDP)

**Document status:** Project plan baseline for the Software Development and Documentation course. The plan is aligned with the course's 15-week structure. The two-student roster and proposed responsibility split are recorded below; the business representative and exact calendar dates remain subject to confirmation.

## 1. Purpose

This Software Development Plan (SDP) defines the development approach, work structure, schedule, responsibilities, monitoring activities, and control procedures for AquaBio.

AquaBio is an existing application composed of a Flutter mobile client, an ASP.NET Core Web API, an Oracle database, and integrations with Firebase Cloud Messaging, Gemini, and Open-Meteo. The planned work is therefore focused on **understanding, documenting, verifying, hardening, and demonstrating the existing solution**, together with completing or correcting agreed gaps. The plan does not assume that every capability found in the source code is already complete or approved as a business requirement.

### 1.1 Registered Student Team and Responsibility Allocation

The AquaBio student team consists of the following two members:

| Student | University ID | Planned project responsibilities |
|---|---:|---|
| **Yousef Roshdy Yousef Yousef** | **202310741** | Scrum Master / Project Coordinator; coordinate the backlog, sprint planning, schedule, and GitHub/Trello tracking; lead requirements analysis and backend/API/database/security documentation and verification. |
| **Fayiz Mohammad Fayiz Al Shawaheen** | **202310742** | Developer and QA / Documentation Coordinator; lead Flutter UI and workflow review, UI mockups, test-case preparation and execution records, integration verification, and user-facing documentation. |

Both students share responsibility for application integration, code and document reviews, defect resolution, test execution, and the final demonstration. Because the team has two members, the roles are working allocations rather than separate full-time positions; either member may support the other's work.

**External business representation:** The Product Owner / business-representative role is not assigned to either student. The team must identify and consult an appropriate aquarium-owner or store representative to validate business rules such as fish compatibility, loyalty thresholds, cashier access, and voucher policies. Until then, those rules remain provisional.

## 2. Project objectives

The project aims to:

1. Provide a coherent mobile workflow for aquarium creation and management, fish catalog browsing, biological compatibility evaluation, stocking, and maintenance tracking.
2. Support fish-care assistance and relevant automated weather and maintenance notifications through external services.
3. Support store and customer-loyalty workflows, including QR-based purchase recording, points, stamps, and vouchers.
4. Maintain secure and consistent communication between the Flutter application, the ASP.NET Core API, and Oracle Database.
5. Produce the four Part 2 planning documents required by the course: SDP, SRS, SDD, and STP.
6. Complete implementation verification, deployment preparation, source-code documentation, user and installation guides, and a working demonstration for the later course milestone.

Project success will be assessed against agreed requirements, demonstrated workflows, test results, technical documentation, and the course assessment criteria.

## 3. Scope

### 3.1 In scope

- Review and document the existing Flutter, ASP.NET Core, and Oracle architecture.
- Confirm stakeholders, actors, use cases, functional requirements, and non-functional requirements.
- Prepare UI mockups, system architecture, class diagram, and ER diagram.
- Verify authentication and JWT-protected operations.
- Verify and, where approved, improve ownership checks and business-role authorization.
- Verify aquarium, fish compatibility, stocking, maintenance, store inventory, and loyalty workflows.
- Verify Gemini, Open-Meteo, and Firebase Cloud Messaging integrations.
- Prepare and execute functional, integration, security, and regression tests.
- Establish a repeatable build and test workflow using GitHub Actions or another course-approved DevOps tool.
- Prepare source-code comments, user guide, installation guide, and demonstration materials.

### 3.2 Out of scope for the current release

Unless the project stakeholders explicitly approve a scope change, the current release excludes:
- Online payment gateway processing.
- Delivery and shipment tracking.
- Physical aquarium-device or water-quality sensor control.
- A separate administrator portal not evidenced in the current implementation.
- Claims of enforced customer/cashier role separation until that authorization model is designed and implemented.

### 3.3 Planning assumptions and constraints

- The course brief describes a group project with 2–3 students. The registered student group and actual member names must be recorded according to the university's requirements. An AI assistant is a support tool and is not an official student team member.
- The course brief identifies major milestones at Weeks 3, 7, and 13, and a discussion/presentation milestone around Weeks 14–15.
- The course brief refers to the final discussion/presentation in Week 14 in one place and Week 15 in the timetable area. The instructor's latest timetable must be used to confirm the exact submission and presentation week.
- The schedule below uses course weeks rather than calendar dates because the exact official week-to-date mapping has not been confirmed.
- Access to representative store personnel or aquarium owners is needed to validate business policies such as reward thresholds, voucher rules, and fish-compatibility rules.
- External integrations depend on third-party service availability and valid credentials supplied securely outside source control.

## 4. Selected SDLC methodology: Scrum

### 4.1 Decision

The project will use **Scrum**, with a prioritized Product Backlog and short, time-boxed development iterations.

### 4.2 Rationale

Scrum is appropriate for AquaBio because:

- The solution contains distinct modules—aquarium management, fish compatibility, loyalty, AI assistance, and notifications—that can be reviewed and improved incrementally.
- The existing implementation has areas that require stakeholder confirmation and technical hardening. Requirements may therefore be refined as the team verifies the current behavior.
- The mobile application, API, database, and external services must be integrated and tested repeatedly rather than treated as one final integration at the end.
- Frequent demonstrations make it easier to discover workflow misunderstandings early and adjust the backlog before the next iteration.
- The course itself has staged deliverables, allowing progress to be organized around the Week 7, Week 13, and final presentation milestones.

A sequential Waterfall approach would make changes discovered during implementation or stakeholder review more expensive to accommodate. Scrum provides a more suitable feedback loop for this project.

### 4.3 Scrum roles

| Role | Responsibility in AquaBio |
|---|---|
| Product Owner / Business Representative | External aquarium-owner or store representative who validates business rules and priorities. No external representative has been named yet; neither student is presented as that stakeholder. |
| Scrum Master / Project Coordinator | **Yousef Roshdy Yousef Yousef (202310741)** — coordinates planning, backlog priorities, reviews, schedule, and project tracking. |
| Developers | **Yousef Roshdy Yousef Yousef (202310741)** and **Fayiz Mohammad Fayiz Al Shawaheen (202310742)** — jointly analyze, design, implement, integrate, and maintain the mobile application, API, database, and integrations. |
| QA / Documentation responsibility | **Fayiz Mohammad Fayiz Al Shawaheen (202310742)** coordinates test-case preparation, test records, traceability, and document-quality review, with both students sharing review and execution. |
| Course Instructor | Provides academic guidance and evaluates the submitted deliverables; does not act as the Product Owner for store business decisions. |

The two registered student members and their planned responsibilities are listed in Section 1.1. Both students remain jointly accountable for understanding and defending every submitted deliverable.

### 4.4 Sprint structure and ceremonies

The planned development iterations after the Week 7 planning milestone are two-week sprints:

1. **Sprint Planning:** select prioritized backlog items that fit the sprint goal and team capacity; define acceptance criteria.
2. **Daily coordination:** hold a brief progress check on completed work, next work, and blockers. For a small student team, this may be a short daily or regular check-in.
3. **Backlog refinement:** clarify upcoming requirements, split large items, review dependencies, and adjust priorities.
4. **Sprint Review:** demonstrate completed work to the project team and, where available, a representative stakeholder. Record feedback and new backlog items.
5. **Sprint Retrospective:** identify one or more process improvements for the next sprint.

**Proposed sprint goals:**

| Iteration | Planned weeks | Sprint goal |
|---|---|---|
| Planning and baseline | Weeks 4–7 | Validate project scope, produce SDP/SRS/SDD/STP, establish backlog, and approve the design baseline for the course's Part 2 milestone. |
| Sprint 1 | Weeks 8–9 | Verify and improve authentication, ownership checks, and core aquarium/fish-management workflows. |
| Sprint 2 | Weeks 10–11 | Verify and improve store inventory, cashier QR, loyalty points, stamps, and voucher workflows. |
| Sprint 3 | Weeks 12–13 | Verify AI and notification integrations, complete regression/integration testing, stabilize the build, and prepare the Part 3 demonstration and guides. |
| Presentation preparation | Weeks 14–15 | Finalize the demonstration, presentation, video, and academic submission according to the instructor's confirmed timetable. |

The iteration goals are planned work, not a claim that these sprints have already been completed.

### 4.5 Backlog management

The Product Backlog is maintained in the private Trello board:

https://trello.com/b/tcOkmoTi/aquabio-project-plan

The board uses the following lists:
- **Product Backlog:** identified work not yet ready or selected.
- **Ready:** sufficiently clarified items with acceptance criteria.
- **In Progress:** items currently being worked on.
- **Review / Testing:** items awaiting peer review, stakeholder validation, or verification.
- **Done:** items that meet the Definition of Done.

Each card should include an ID, short title, description or user story, actor, priority, acceptance criteria, dependencies, source evidence, and links to relevant requirements and tests.

The team will prioritize with MoSCoW:
- **Must:** essential for the agreed release and course demonstration.
- **Should:** important, but can be scheduled after Must items if capacity is constrained.
- **Could:** useful improvement with lower urgency.
- **Won't this release:** explicitly excluded from the current release.

### 4.6 Definition of Ready

A backlog item is Ready when:
- Its user goal and expected outcome are clear.
- It is linked to a stakeholder need or approved requirement.
- Acceptance criteria are observable and testable.
- Dependencies and external services are identified.
- The work can reasonably be completed within a sprint.

### 4.7 Definition of Done

A backlog item is Done when:
- The implementation or document change is complete and reviewed.
- Related requirements and source evidence are updated.
- Relevant tests have been run and results recorded.
- No known critical defect remains for the completed workflow.
- The change is committed and pushed to the project GitHub repository.
- User-facing or technical documentation is updated where necessary.
- Acceptance criteria are satisfied.

For documentation-only work, “Done” additionally requires consistency with the course brief, accurate references to the current implementation, academic review, and confirmation that the student team can explain the content.

## 5. Work Breakdown Structure (WBS)

The WBS decomposes the project into manageable work packages and deliverables.

| WBS ID | Work package | Main activities / outputs |
|---|---|---|
| 1.0 | Project management and initiation | Project scope, objectives, registered team roles, repository, Trello board, risks, and milestone control |
| 1.1 | Project governance | Confirm team responsibilities, stakeholder contacts, communication approach, and decision process |
| 1.2 | Configuration management | Maintain GitHub repository, branch/commit discipline, issue and document traceability |
| 2.0 | Requirements engineering (SRS) | Stakeholders, actors, elicitation, use cases, functional and non-functional requirements |
| 2.1 | Current-system analysis | Review Flutter screens, API routes, models, database schema, and integrations |
| 2.2 | Stakeholder and use-case analysis | Validate actors, goals, system boundary, and use-case catalog/diagram |
| 2.3 | Functional requirements | Write and prioritize atomic, testable FR statements |
| 2.4 | Non-functional requirements | Define measurable security, performance, reliability, usability, and maintainability requirements |
| 2.5 | Requirements validation | Review consistency, feasibility, testability, and stakeholder confirmation |
| 3.0 | System design (SDD) | UI mockups, architecture, class diagram, ER diagram |
| 3.1 | UI mockups | Prepare and review mockups for core customer, aquarium, AI, and cashier workflows |
| 3.2 | Architecture design | Document Flutter/API/Oracle boundaries and external integrations |
| 3.3 | Class diagram | Derive relevant classes and relationships from the implementation |
| 3.4 | ER diagram | Derive entities, keys, and relationships from the Oracle schema |
| 4.0 | Implementation and integration | Verify, improve, and integrate core application workflows |
| 4.1 | Authentication and security | JWT validation, ownership verification, cashier authorization decision, secrets, CORS, and HTTPS configuration |
| 4.2 | Aquarium management | Tank CRUD, capacity calculations, fish catalog, compatibility, and stocking |
| 4.3 | Maintenance management | Task completion, scheduling, reminders, and aquarium alerts |
| 4.4 | Store and loyalty | Inventory operations, QR scanning, points, stamps, vouchers, and history |
| 4.5 | AI and external services | Gemini integration, Open-Meteo retrieval, and Firebase notifications |
| 5.0 | Verification and testing (STP) | Test plan, test cases, test data, execution, defect handling, and regression |
| 5.1 | Functional testing | Verify core use cases and acceptance criteria |
| 5.2 | Integration testing | Verify Flutter/API/Oracle and external-service interactions |
| 5.3 | Security testing | Verify authentication, resource ownership, authorization, input handling, CORS, and secret/log handling |
| 5.4 | Performance and reliability testing | Measure response times; test timeout, provider failure, and transaction rollback behavior |
| 5.5 | Regression testing | Re-run affected core workflows after changes |
| 6.0 | DevOps, deployment, and technical documentation | Repeatable build/test workflow, environment setup, installation guide, and user guide |
| 6.1 | CI workflow | Configure GitHub Actions or another approved CI tool to build and test the project |
| 6.2 | Deployment preparation | Document API, database, Firebase, and mobile environment configuration without committing secrets |
| 6.3 | User and installation guides | Prepare user instructions and reproducible installation/setup steps |
| 7.0 | Submission and presentation | Source-code demonstration, final report, video, and presentation materials |
| 7.1 | Part 2 submission | Submit SDP, SRS, SDD, and STP by Week 7 |
| 7.2 | Part 3 submission | Push all required deliverables, demonstrate the running system, and submit guides by Week 13 |
| 7.3 | Final discussion and presentation | Prepare English presentation and video; present according to the confirmed Week 14/15 timetable |

## 6. Schedule and Gantt chart

### 6.1 Course milestone schedule

The schedule follows the course brief's week-based milestones. It is a baseline plan and should be mapped to exact calendar dates only after the instructor's timetable is confirmed.

| Work package / milestone | W1 | W2 | W3 | W4 | W5 | W6 | W7 | W8 | W9 | W10 | W11 | W12 | W13 | W14 | W15 |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Project initiation, charter, repository, team | ■ | ■ | ■ |  |  |  |  |  |  |  |  |  |  |  |  |
| Current-system review and stakeholder analysis |  |  |  | ■ | ■ |  |  |  |  |  |  |  |  |  |  |
| SRS: use cases, FRs, NFRs, validation |  |  |  | ■ | ■ | ■ | ■ |  |  |  |  |  |  |  |  |
| SDD: mockups, architecture, class, ER |  |  |  |  | ■ | ■ | ■ |  |  |  |  |  |  |  |  |
| SDP and STP preparation / review |  |  |  | ■ | ■ | ■ | ■ |  |  |  |  |  |  |  |  |
| **Part 2: four planning documents** |  |  |  |  |  |  | **◆** |  |  |  |  |  |  |  |  |
| Sprint 1: authentication, ownership, aquarium core |  |  |  |  |  |  |  | ■ | ■ |  |  |  |  |  |  |
| Sprint 2: inventory, cashier QR, loyalty |  |  |  |  |  |  |  |  |  | ■ | ■ |  |  |  |  |
| Sprint 3: AI, notifications, integration, regression |  |  |  |  |  |  |  |  |  |  |  | ■ | ■ |  |  |
| CI/build, deployment preparation, guides |  |  |  |  |  |  |  |  |  |  | ■ | ■ | ■ |  |  |
| **Part 3: implementation/demo/guides** |  |  |  |  |  |  |  |  |  |  |  |  | **◆** |  |  |
| Final review, presentation, video |  |  |  |  |  |  |  |  |  |  |  |  |  | ■ | ■ |
| **Part 4: final discussion/presentation** |  |  |  |  |  |  |  |  |  |  |  |  |  | **◆** | **◆** |

**Legend:** ■ = planned activity; ◆ = course milestone. The course description identifies the Part 4 deadline as Week 14 in one section while also referencing Week 15 in the timetable area. The final date must be confirmed with the instructor.

### 6.2 Dependencies and critical sequence

The principal dependency chain is:

1. Scope and stakeholder analysis precede approval of the requirements baseline.
2. Use cases and requirements inform the UI mockups and design diagrams.
3. The design baseline informs implementation and integration work.
4. Implemented workflows must be available before their integration and regression tests can be completed.
5. Test results and defect resolution inform the final demonstration and user/installation guides.
6. All four Part 2 documents must be ready for the Week 7 milestone; the implementation and guide deliverables must be ready for the Week 13 milestone.

Some activities may run in parallel, such as preparing the STP while the FRs/NFRs are being refined, provided test cases are updated when requirements change.

## 7. Project execution, monitoring, and control

### 7.1 Execution

The team will execute work from the prioritized Trello Product Backlog. Before each sprint, the team selects Ready items that support the sprint goal. Work is implemented in the appropriate project component, reviewed, tested, and committed to GitHub. At the end of the sprint, completed items are demonstrated and accepted or returned to the backlog with feedback.

### 7.2 Monitoring

The Scrum Master / Project Coordinator will review the following indicators:

| Indicator | What is monitored | Review frequency |
|---|---|---|
| Sprint progress | Completed versus planned sprint backlog items; blockers and carry-over work | During the sprint |
| Milestone progress | Completion of WBS deliverables against the Week 7, Week 13, and final presentation dates | Weekly |
| Requirements coverage | Approved FR/NFR items linked to use cases, design artifacts, and test cases | At each requirements/design review |
| Test status | Passed, failed, blocked, and not-yet-run tests; severity of open defects | During testing and before demonstrations |
| Build/CI status | Whether the current GitHub commit builds and the configured tests pass | On each relevant push or pull request after CI is configured |
| Risk status | Probability, impact, mitigation progress, and new risks | Weekly and at sprint reviews |

### 7.3 Control and corrective action

- **Schedule variance:** If a work package is at risk, the coordinator identifies the cause, estimates the remaining work, and proposes re-sequencing or reducing lower-priority scope. Must requirements and course milestones are protected first.
- **Scope changes:** A new request is recorded in the Product Backlog. Its impact on scope, schedule, dependencies, security, and testing is assessed before the Product Owner or agreed stakeholder approves its priority.
- **Defects:** Defects are recorded with steps to reproduce, expected result, actual result, severity, affected build, and verification result after correction. Critical defects affecting authentication, user-data ownership, data integrity, or the main demonstration block release until resolved or explicitly accepted by the instructor/project stakeholder.
- **Quality control:** No requirement is marked as verified merely because code exists. It is marked verified only after its corresponding test has been executed and the result recorded.
- **Document control:** Any approved requirement or design change is reflected in the SRS, SDD, STP, and related Trello cards as applicable. Git commit history is used to track document and source changes.

### 7.4 Milestone exit criteria

| Milestone | Exit criteria |
|---|---|
| Week 3 — Project initiation | Project topic and scope are clear; repository and registered student group are established; initiation documents are prepared as required by Part 1. |
| Week 7 — Project Plan | SDP, SRS, SDD, and STP are available; SDLC, WBS, Gantt, requirements, use-case diagram, and design artifacts have been reviewed for consistency. |
| Week 13 — Implementation, deployment, testing | Required source code is available on GitHub; the system demonstration runs correctly; required implementation topics are addressed; user and installation guides are available; test results and known limitations are recorded. |
| Weeks 14–15 — Discussion and presentation | English presentation and video are prepared and submitted; the team can explain the problem, design, implementation, testing, and individual contributions. Exact week to be confirmed with the instructor. |

## 8. Risk management

| Risk ID | Risk | Probability | Impact | Mitigation / response |
|---|---|---|---|---|
| R-01 | Unclear customer/cashier authorization policy | Medium | High | Obtain stakeholder decision; implement explicit API authorization if cashier-only access is required; add negative authorization tests. |
| R-02 | Missing resource-ownership checks allow cross-account operations | Medium | High | Add ownership verification to all resource-specific endpoints and test with two separate accounts. |
| R-03 | External AI, weather, or notification services become unavailable or change behavior | Medium | Medium | Handle timeouts and failures, avoid coupling unrelated workflows to providers, and test degraded operation. |
| R-04 | Business policies such as loyalty thresholds, voucher rules, or fish compatibility are not confirmed | Medium | High | Record them as provisional until approved by the relevant stakeholder; trace approved decisions to requirements and tests. |
| R-05 | Secrets or environment-specific configuration are missing from a clean setup | Medium | High | Document secure configuration, exclude private secrets from Git, and verify a clean build/deployment procedure. |
| R-06 | Database or environment differences cause integration failures | Medium | High | Use a documented Oracle test environment, known test data, and repeatable setup instructions; back up before database changes. |
| R-07 | Schedule is compressed near the Week 7 or Week 13 milestone | Medium | High | Prioritize Must requirements, monitor weekly progress, and defer Could items rather than sacrificing testing or documentation quality. |
| R-08 | Course Week 14/15 presentation timing is ambiguous | Medium | Medium | Confirm the final date with the instructor and update the Gantt baseline and Trello milestone. |

## 9. Tools and project configuration

| Tool / technology | Planned use |
|---|---|
| GitHub | Source control, collaboration, document versioning, and code review |
| Trello | Product Backlog, sprint planning, work status, and milestone monitoring |
| Flutter / Dart | Mobile application development and UI verification |
| ASP.NET Core / C# | REST API and backend services |
| Oracle Database / SQL Developer | Relational data storage, schema inspection, and database verification |
| Firebase Cloud Messaging | Push-notification integration |
| Gemini API | AI fish-care assistance |
| Open-Meteo | Weather forecast integration |
| GitHub Actions (planned) | Automated build/test workflow for DevOps evidence, subject to successful setup |

The use of a tool in this table describes the project plan. A planned GitHub Actions workflow, for example, is not considered implemented until a workflow file exists and a successful run is recorded.

**GitHub contribution rule:** Each student must use their own GitHub account for their commits and contributions to the project deliverables, as required by the course brief. The repository owner must grant the second student the appropriate collaborator access for direct contributions. Account credentials must never be shared.

## 10. Reporting and communication

- The team will use Trello as the single source of truth for task status and blockers.
- GitHub commits and pull requests will record source and documentation changes.
- Sprint reviews will demonstrate completed functionality and capture stakeholder feedback.
- Decisions affecting business rules or project scope will be recorded in Trello or the relevant project document.
- Before each course milestone, the coordinator will review the relevant exit criteria and ensure that submitted artifacts are present in the repository.

## 11. Academic integrity and review

The course project description explicitly warns against submitting copied material, including unreviewed generative-AI output. Any AI-assisted analysis, examples, or drafting used during project preparation must be checked against the actual code and course instructions, rewritten or adapted by the student team, and understood well enough to be explained during discussion. The AI assistant is not included as a registered team member or credited as a student contributor.

## 12. References and related project artifacts

- Course source: *Software Development and Documentation Project Description*, 2026–2027 / First Semester.
- SRS working files:
  - `docs/SRS/01-stakeholders-and-actors.md`
  - `docs/SRS/02-use-case-catalog.md`
  - `docs/SRS/03-use-case-diagram.puml`
  - `docs/SRS/04-requirements-gathering.md`
  - `docs/SRS/05-functional-requirements.md`
  - `docs/SRS/06-non-functional-requirements.md`
- Project board: https://trello.com/b/tcOkmoTi/aquabio-project-plan
- Source repository: https://github.com/YousefSaadeh/AquaBio

---

**Approval note:** The two-student roster and proposed task allocation are now recorded. The team should verify the formal names and university IDs against the current university records before submission. The external business representative, exact calendar dates, and the Week 14/15 presentation deadline still require confirmation.
