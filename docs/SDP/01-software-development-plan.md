# AquaBio — Software Development Plan (SDP)

**Purpose:** Define how the two-student team organizes, schedules, monitors, and controls the AquaBio project.  
**Planning baseline:** Course weeks 1–15. Exact calendar dates and external business approval remain to be confirmed.

## 1. Project overview

AquaBio is an existing solution with a Flutter mobile application, an ASP.NET Core Web API, an Oracle Database, and integrations with Gemini AI, Open-Meteo, and Firebase Cloud Messaging (FCM). The remaining project work focuses on documenting, verifying, improving, and demonstrating the current solution. A feature found in code is not automatically treated as an approved business rule or a fully working user journey.

### Team and responsibilities

| Student | ID | Main responsibility |
|---|---:|---|
| Yousef Roshdy Yousef Yousef | 202310741 | Scrum Master / Project Coordinator; manages the backlog, sprint planning, schedule, and progress tracking; leads requirements and backend/API/database/security documentation. |
| Fayiz Mohammad Fayiz Al Shawaheen | 202310742 | Developer and QA / Documentation Coordinator; leads Flutter UI and workflow review, mockups, test-case preparation, test records, and user-facing documentation. |

Both members share implementation, integration, code and document reviews, defect fixes, test execution, and the final demonstration. These are practical work allocations, not exclusive roles; both members must understand all deliverables.

**Business representative:** A store owner/manager or knowledgeable aquarium representative has not yet been named. This person should validate fish-compatibility rules, loyalty policy, voucher conditions, inventory workflow, and cashier permissions. Until validation, these business rules remain provisional.

## 2. Objectives and scope

**Objectives**
- Document the current system and its main aquarium, fish-care, maintenance, inventory, and loyalty workflows.
- Verify the Flutter–API–Oracle interactions and external integrations.
- Identify and address security, authorization, reliability, and usability gaps.
- Complete the required planning/design/test documents and prepare the later code demonstration, user guide, and installation guide.

**In scope:** requirements and use cases; UI mockups and architecture/class/ER diagrams; authentication and ownership review; aquarium, fish, maintenance, AI, weather, notification, inventory, and loyalty workflows; functional, integration, security, and regression testing; build/deployment preparation and course deliverables.

**Out of scope for this release:** online payment processing, delivery tracking, physical aquarium sensors/device control, and an administrator portal not evidenced in the current implementation. Separate cashier authorization is not claimed until its policy is confirmed and implemented.

## 3. Development methodology

The team selects **Scrum** because AquaBio contains independent modules, needs repeated integration, and has business rules that still require validation. Short iterations allow the team to review working flows, record feedback, and reprioritize work.

### Roles and activities

| Role | Assignment |
|---|---|
| Product Owner / business representative | External store or aquarium representative; to be identified. The instructor evaluates academic work but does not approve store policies. |
| Scrum Master / Project Coordinator | Yousef (202310741): planning, coordination, backlog, schedule, and blocker follow-up. |
| Developers | Yousef and Fayiz: joint analysis, design, implementation, integration, and maintenance. |
| QA / Documentation Coordinator | Fayiz (202310742): coordinates test preparation, traceability, test records, and document review; both students execute and review tests. |

### Scrum cycle

The team uses a prioritized Trello Product Backlog and planned two-week iterations. Activities are:
- **Planning:** choose ready backlog items and define a sprint goal and acceptance criteria.
- **Coordination:** review progress, next steps, and blockers regularly.
- **Refinement:** clarify upcoming items, dependencies, and priorities.
- **Review:** demonstrate completed work and record feedback.
- **Retrospective:** agree on practical improvements for the next iteration.

Backlog board: [AquaBio — Project Plan](https://trello.com/b/tcOkmoTi/aquabio-project-plan)

Cards should include an ID, description/user story, priority, acceptance criteria, dependencies, evidence, and related requirement/test IDs. Priorities use MoSCoW: Must, Should, Could, and Won't this release.

**Definition of Ready:** clear goal, source or stakeholder need, testable acceptance criteria, known dependencies, and sprint-sized scope.

**Definition of Done:** implementation/documentation reviewed; related requirements updated; relevant tests run and results recorded; no known critical defect in the completed workflow; change committed to GitHub; and acceptance criteria met. A planned test is not considered passed until executed with evidence.

## 4. Work Breakdown Structure (WBS)

| WBS | Work package | Main outputs |
|---|---|---|
| 1 | Project management | Scope, team roles, repository, backlog, risks, and milestone tracking |
| 2 | Requirements (SRS) | Stakeholders, use cases, requirements gathering, FRs, NFRs, and traceability |
| 3 | Design (SDD) | UI mockups, system architecture, class diagram, and ER diagram |
| 4 | Implementation and integration | Authentication, aquarium/fish, maintenance, inventory/loyalty, AI, weather, and notifications |
| 5 | Verification (STP) | Test plan, test cases, execution records, defects, and regression |
| 6 | DevOps and handover | Repeatable build/test workflow, deployment configuration, user guide, and installation guide |
| 7 | Submission and presentation | Part 2 documents, Part 3 source/demo/guides, and final presentation/video |

## 5. Schedule

The schedule uses course weeks because exact calendar dates have not been confirmed.

| Work package | Planned weeks |
|---|---|
| Project initiation and repository setup | 1–3 |
| Current-system and stakeholder review | 4–5 |
| Requirements analysis and validation | 4–7 |
| UI mockups and design diagrams | 5–7 |
| SDP and STP preparation/review | 4–7 |
| **Part 2: SDP, SRS, SDD, STP** | **7** |
| Sprint 1: authentication, ownership, aquarium/fish core | 8–9 |
| Sprint 2: inventory, QR, loyalty, and vouchers | 10–11 |
| Sprint 3: AI, notifications, integration, regression | 12–13 |
| Build/deployment preparation and user/installation guides | 11–13 |
| **Part 3: implementation, demo, guides** | **13** |
| Presentation and video preparation | 14–15 |
| **Part 4: discussion and presentation** | **Week to be confirmed** |

The course description mentions Week 14 for Part 4 in one place and Week 15 in its timetable. The instructor's latest timetable takes precedence.

### Gantt overview

| Activity | 1–3 | 4–5 | 6–7 | 8–9 | 10–11 | 12–13 | 14–15 |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Initiation and setup | ■ | | | | | | |
| Requirements and design | | ■ | ■ | | | | |
| Part 2 documents | | ■ | ■ | | | | |
| Core aquarium/security work | | | | ■ | | | |
| Store and loyalty work | | | | | ■ | | |
| AI, notifications, integration and regression | | | | | | ■ | |
| Guides, demo and submission | | | | | | ■ | ■ |
| Final presentation | | | | | | | ■ |

**Dependencies:** requirements inform design; design informs implementation; implemented flows are needed for integration and regression tests; test results and defect fixes inform the final demo and guides.

## 6. Execution, monitoring, and control

Work is selected from Trello, implemented in the relevant app/API/database component, reviewed, tested, and committed to the GitHub repository. The team monitors:

| Control item | What is checked | Action when off track |
|---|---|---|
| Sprint progress | Planned vs. completed tasks, carry-over, blockers | Reprioritize and agree an owner |
| Requirements/design | Open decisions, changed scope, diagram/document consistency | Update affected SRS/SDD/STP items |
| Quality | Test results, defects, security gaps, regression impact | Fix, retest, and record evidence |
| Schedule | Progress against Weeks 7 and 13 and final presentation | Protect required deliverables; move lower-priority work |
| Repository | Individual contributions, commits, build/configuration changes | Resolve access or integration issues; never share account credentials |

Changes to scope or requirements are recorded in Trello and reflected in linked documents and test cases. Each student must use their own GitHub account for genuine commits and contributions.

## 7. Main risks and responses

| Risk | Response |
|---|---|
| No business representative available | Keep business policies provisional and record decisions awaiting approval. |
| Missing ownership checks or unclear cashier permissions | Treat affected tests as blockers; verify authorization in the API, not only in the UI. |
| External provider outage or rate limits | Handle errors safely and use mocks/stubs for repeatable tests. |
| Schedule pressure in a two-person team | Prioritize Must items and course deliverables; share work when needed. |
| Secrets or personal tokens exposed | Keep secrets outside source control and redact sensitive logs. |
| Unverified performance or build claims | Measure and record actual results; do not report targets as achieved. |

## 8. Course deliverables and success criteria

- **Part 2 (Week 7):** SDP, SRS, SDD, and STP.
- **Part 3 (Week 13):** source-code implementation and demonstration, required technical elements, user guide, and installation guide.
- **Part 4:** English presentation and video, following the instructor's confirmed timetable.

Success means that required documents are consistent with the repository, the demonstrated workflows match the stated scope, tests have honest recorded outcomes, critical security gaps are disclosed or fixed, and both students can explain their work.

## 9. Baseline limitations

No customer/store interviews have yet been conducted; stakeholder validation is pending. Exact calendar dates and Part 4 week require instructor confirmation. Scrum iterations in this document are a plan, not evidence that every sprint has been completed.

**Academic integrity:** Both students must review, adapt, and understand the submitted material, verify it against the actual application, and be able to explain it individually. The team must follow the course rule against submitting copied or unreviewed AI-generated material.
