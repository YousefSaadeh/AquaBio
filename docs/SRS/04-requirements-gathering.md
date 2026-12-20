# AquaBio — SRS Working Draft
## 3. Requirements Gathering

**Document status:** Working draft. The findings below are based on the existing repository and the local Oracle database structure reviewed during analysis. Direct interviews or questionnaires with customers, cashiers, or the store owner have not yet been conducted. Items needing stakeholder confirmation are explicitly marked.

## 3.1 Purpose and approach

The purpose of requirements gathering is to identify what AquaBio must do, who will use it, and the conditions under which it must operate. The process establishes a consistent basis for the Software Requirements Specification (SRS), system design, and test planning.

AquaBio is an existing solution rather than a new system being designed from an empty starting point. Therefore, the initial elicitation approach is **use-case-driven requirements analysis supported by document and implementation review**. This approach was selected because the current application contains several related user workflows—aquarium management, fish-care assistance, store operations, and customer loyalty—and each workflow can be described through an actor pursuing a measurable goal.

Traditional requirement statements using the “The system shall…” format will be used when the functional and non-functional requirements are written. User stories will be used as a supporting format in the project backlog to make work items understandable and manageable. These formats complement each other; they are not competing descriptions of the system.

## 3.2 Stakeholders and sources of information

The initial stakeholder groups are:
- **Aquarium owners / customers:** need to manage aquariums, check fish compatibility, monitor maintenance, receive relevant alerts, and use loyalty services.
- **Store owner / manager:** needs visibility and control over store products, stock, and customer-loyalty operations.
- **Cashier:** needs to identify a customer through a QR token and record an eligible invoice so that loyalty points can be awarded.
- **Development and maintenance team:** needs clear, testable requirements and traceable technical decisions.

The initial requirements baseline was derived from the following sources:

| Source | Information obtained | Use in requirements analysis |
|---|---|---|
| Flutter mobile source code and screens | User-visible journeys for login, dashboard, aquariums, AI Doctor, customer QR, cashier scanner, and inventory screen | Identify user goals, input fields, displayed information, and navigation paths |
| ASP.NET Core API controllers | HTTP operations, validation, authentication attributes, and backend responses | Verify which operations are implemented and identify system rules and limitations |
| Oracle schema, constraints, relationships, and sample records | Entities, data ownership, relationships, defaults, and stored data | Identify information the system maintains and data-integrity conditions |
| Database procedure and trigger definitions | Tank creation and fish-compatibility rules | Understand business rules implemented in the database |
| External-service integration code | Gemini, Open-Meteo, and Firebase Cloud Messaging interactions | Identify system interfaces and automated external dependencies |
| Course project description | Required Part 2 deliverables and assessment criteria | Ensure the SRS and related documents satisfy the assignment |

The repository and database are evidence of the current implementation. They do not, by themselves, prove that every implemented behavior is the desired business policy. For that reason, business rules such as loyalty thresholds, voucher validity, fish compatibility limits, and maintenance scheduling must be confirmed with the relevant stakeholder before being treated as final business requirements.

## 3.3 Elicitation activities

The following activities form the initial elicitation process:

1. **Application workflow review:** inspect the Flutter screens and trace the available user actions. This identifies the user-facing functions and their inputs and outputs.
2. **API contract review:** inspect controller routes, HTTP methods, request models, response behavior, and authorization attributes. This distinguishes an implemented backend endpoint from a complete mobile user journey.
3. **Data and business-rule review:** inspect Oracle tables, keys, constraints, stored procedures, triggers, and representative records to understand what information is stored and which rules are enforced.
4. **External-interface review:** inspect how Gemini, Open-Meteo, and Firebase Cloud Messaging are called and what information passes between AquaBio and those services.
5. **Use-case modeling:** group the findings by actor goal and record the main success outcome. The initial Use Case Catalog is maintained separately in `docs/SRS/02-use-case-catalog.md`.
6. **Stakeholder validation:** review the drafted use cases and business rules with representative customers and store personnel. This activity is pending and must be completed before the requirements baseline is approved.

No interview, survey, or formal observation session is claimed as completed at this stage. If access to representative users is available, their feedback will be recorded as dated decisions or changes to the relevant requirements.

## 3.4 Requirements representation and prioritization

AquaBio will use a **hybrid representation**:

- **Use cases** describe an actor's goal, preconditions, main flow, alternate flows, and postconditions. They are the primary method for organizing the SRS because the system is workflow-oriented.
- **Traditional “shall” statements** express individual functional and non-functional requirements in a clear, testable form. Each requirement will have a unique identifier, priority, source, and verification method.
- **User stories** provide concise backlog items, for example: “As an aquarium owner, I want to check whether a fish can be added to my tank so that I can avoid exceeding tank capacity or introducing a compatibility conflict.” A user story does not replace the detailed acceptance criteria or the SRS requirement.

Initial priorities will use the MoSCoW method:
- **Must have:** essential to the core documented workflow.
- **Should have:** important, but a temporary omission does not prevent the core workflow.
- **Could have:** useful enhancement with lower urgency.
- **Won't have in this release:** explicitly excluded from the current project scope.

Priorities are provisional until stakeholder review and agreement.

## 3.5 Trello-based requirements and work tracking

Trello is selected as the requirements and work-tracking tool for the project. The intended board workflow is:

| Trello list | Meaning |
|---|---|
| Product Backlog | Identified requirements and improvement ideas not yet selected |
| Ready | Items with sufficient detail and acceptance criteria to be worked on |
| In Progress | Items currently being analyzed, designed, implemented, or documented |
| Review / Testing | Items awaiting review, stakeholder confirmation, or verification |
| Done | Items completed and checked against their acceptance criteria |

Each requirements card should include:
- Requirement or use-case ID and a short title.
- User story or requirement statement.
- Actor and business goal.
- Priority and current status.
- Acceptance criteria written as observable outcomes.
- Source or evidence reference (screen, API route, database object, or stakeholder decision).
- Links to related use cases, design elements, and test cases.

A private Trello board named **AquaBio — Project Plan** has now been created at https://trello.com/b/tcOkmoTi/aquabio-project-plan. It contains the five lists defined above: Product Backlog, Ready, In Progress, Review / Testing, and Done. Initial cards have been entered for reviewing the current SRS drafts and preparing the remaining FR, NFR, SDP, SDD, and STP deliverables. The board is now the active work-tracking location; its cards will be updated as requirements are reviewed and completed.

## 3.6 Validation and change control

Before a requirement is accepted into the baseline, it must be:
- **Clear:** written so that the intended behavior has one reasonable interpretation.
- **Necessary:** connected to a stakeholder need or an agreed project objective.
- **Consistent:** does not conflict with another requirement or an established system rule.
- **Feasible:** achievable within the current architecture, schedule, and project scope.
- **Testable:** includes an observable result that can be verified.

Each approved requirement will be linked to its source, related use case, design element, and test case where applicable. If a requirement changes, the reason, affected items, and approval decision will be recorded in the backlog and reflected in the relevant SRS sections.

## 3.7 Current limitations and open confirmations

The following points require confirmation before the SRS is baselined:
1. Whether customer and cashier workflows are intended for separate account types. The reviewed authentication code does not establish distinct enforced roles.
2. Whether inventory management is intended to be accessible from the main mobile navigation. Its screen and API operations exist in the repository, but the reviewed dashboard does not expose that screen.
3. Whether mobile account registration is part of the current user journey. The API endpoint exists, but a registration screen was not verified in the reviewed Flutter flow.
4. Whether the current fish-compatibility rules and loyalty policy values reflect approved business policy.
5. Whether any additional store-manager or administrator workflows are in scope.

The initial findings and open items are recorded to avoid presenting assumptions as confirmed requirements. They will be resolved through project-team and stakeholder review before final submission.
