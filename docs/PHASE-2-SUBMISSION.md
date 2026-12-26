# AquaBio — Part 2 Submission

**Course:** Software Development and Documentation  
**Milestone:** Part 2 — Project Plan (Week 7)  
**Required documents:** SDP, SRS, SDD, and STP

This page is the navigation index for the four required documents.

## Student team

| Student | University ID |
|---|---:|
| Yousef Roshdy Yousef Yousef | 202310741 |
| Fayiz Mohammad Fayiz Al Shawaheen | 202310742 |

## 1. Required documents

### Software Development Plan (SDP)
[Open SDP](SDP/01-software-development-plan.md)

Methodology, team responsibilities, scope, WBS, schedule/Gantt, monitoring, risks, and milestones.

### Software Requirements Specification (SRS)
- [Stakeholders and Actors](SRS/01-stakeholders-and-actors.md)
- [Use Case Catalog](SRS/02-use-case-catalog.md)
- [System Use Case Diagram](SRS/03-use-case-diagram.svg) · [PlantUML source](SRS/03-use-case-diagram.puml)
- [Requirements Gathering](SRS/04-requirements-gathering.md)
- [Functional Requirements (FR-01–FR-36)](SRS/05-functional-requirements.md)
- [Non-Functional Requirements (NFR-01–NFR-23)](SRS/06-non-functional-requirements.md)

### Software Design Description (SDD)
- [System Architecture](SDD/01-system-architecture.md)
- [UI Mockups](SDD/02-ui-mockups.md) · [Mockup assets](SDD/assets/)
- [Class Diagram](SDD/03-class-diagram.md)
- [Entity–Relationship Diagram](SDD/04-er-diagram.md)

### Software Test Plan (STP)
[Open STP](STP/01-software-test-plan.md)

Testing scope, environment, entry/exit criteria, 59 planned test cases, known blockers, defect handling, and traceability.

## 2. How the documents fit together

| Document | Main question answered |
|---|---|
| SDP | How will the team plan and manage the work? |
| SRS | What should the system do, and what quality conditions apply? |
| SDD | How is the system structured and designed? |
| STP | How will the requirements be verified? |

AquaBio uses a Flutter client, ASP.NET Core Web API, Oracle Database, and integrations with Gemini AI, Open-Meteo, and Firebase Cloud Messaging.

## 3. Submission checks

- Open the four documents and confirm the diagrams and relative links render correctly.
- Both students must review and understand the material and make genuine contributions using their own GitHub accounts; do not share credentials.
- Confirm the final business rules and role permissions with the team or an appropriate store/aquarium representative.
- Check the instructor's latest timetable and any additional format/submission instructions.
- Do not report planned tests as passed or proposed targets as measured results.

## 4. Known limitations to disclose

- No customer, cashier, or store-owner interviews/surveys have been conducted; business validation is pending.
- UI mockups are illustrative wireframes, not screenshots of the running application.
- The 3-second p95 performance objective at 10 concurrent users is proposed and has not been measured.
- The 59 STP cases are planned; no execution results are claimed.
- Ownership checks are needed for fish evaluation/stocking, stocked-fish removal, and voucher use. A separate cashier role, inventory navigation/access, and production security configuration also require confirmation or improvement.

The documents are source-based project deliverables. The team must verify them against the current implementation and follow the course's academic-integrity rules.