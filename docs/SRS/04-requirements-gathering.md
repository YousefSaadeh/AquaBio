# AquaBio — Requirements Gathering

**Status:** Initial analysis based on the current Flutter/API source, Oracle schema, and course brief. No customer, cashier, or store-owner interview or survey has been conducted. Stakeholder validation is still required.

## 1. Purpose and method

AquaBio is an existing application, so requirements were first identified through **use-case-driven analysis** of the current system. This approach groups functions by the goal of the person or external service interacting with the application.

The analysis uses three complementary representations:
- **Use cases** describe actor goals and the main system outcome.
- **“The system shall” statements** express individual, testable functional and non-functional requirements.
- **User stories** provide concise backlog items and acceptance criteria for team planning.

## 2. Stakeholders and information sources

| Stakeholder | Main concern |
|---|---|
| Aquarium owner/customer | Manage aquariums, fish, maintenance, alerts, fish-care assistance, and loyalty rewards |
| Store owner/manager | Maintain inventory and store/customer-loyalty operations |
| Cashier | Scan customer QR tokens and record eligible purchases |
| Development team | Maintain the app, API, database, integrations, and documentation |

The initial requirements were derived from:

| Source | Evidence used |
|---|---|
| Flutter screens and navigation | User-visible journeys, fields, actions, and available routes |
| ASP.NET Core controllers and DTOs | API operations, validation, response behavior, and authorization attributes |
| Oracle tables, keys, procedures, and triggers | Stored data, relationships, constraints, and implemented database rules |
| Gemini, Open-Meteo, and FCM integration code | External interfaces and background operations |
| Course project description | Required Part 2 documents and assessment deliverables |

Code and database structures show what is currently implemented; they do not prove that each behavior is approved business policy.

## 3. Elicitation and analysis activities

1. Review the Flutter screens and trace the actions available to a user.
2. Review API routes, request/response models, validation, and authorization.
3. Inspect Oracle tables, keys, constraints, procedures, and triggers.
4. Review external-service requests and background monitoring.
5. Group findings into the 18 use cases in the Use Case Catalog.
6. Convert observable behavior into FRs and quality expectations into NFRs.
7. Validate the draft with representative customers/store personnel before approving business rules.

**Validation status:** Steps 1–6 form the source-based initial analysis. Step 7 has not yet been completed. No interviews, surveys, or formal observations are claimed.

## 4. Prioritization and tracking

Requirements use MoSCoW:
- **Must:** essential to the documented core workflows.
- **Should:** important but can be prioritized after Must items.
- **Could:** useful enhancement.
- **Won't this release:** explicitly excluded.

Priorities remain provisional until stakeholder review. The Trello board [AquaBio — Project Plan](https://trello.com/b/tcOkmoTi/aquabio-project-plan) tracks each item by ID, description, actor, priority, acceptance criteria, evidence, dependencies, and related requirements/tests.

A requirement is accepted into the baseline only when it is clear, necessary, consistent, feasible, and testable. Changes are recorded in the backlog and applied to linked SRS, SDD, and STP sections.

## 5. Open decisions

| Topic | Current evidence / decision needed |
|---|---|
| Cashier access | A cashier scanning workflow exists, but a separate cashier role is not enforced in the reviewed authentication code. Confirm the business policy and authorization model. |
| Inventory workflow | Screen and API endpoints exist; the reviewed dashboard does not expose the screen. Confirm navigation and store-operator permissions. |
| Registration | API endpoint exists; a Flutter registration journey was not verified. Confirm whether it is part of this release. |
| Fish compatibility and loyalty | Confirm that the implemented rules, thresholds, reward tiers, and voucher policies match business expectations. |
| Administration and weather settings | Confirm whether additional manager/admin functions or configurable weather locations are required. |

Until these decisions are validated, the related requirements remain provisional or partially verified.