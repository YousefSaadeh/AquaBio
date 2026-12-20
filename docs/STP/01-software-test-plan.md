# Software Test Plan — AquaBio

**Document:** Software Test Plan (STP)  
**Document status:** Initial test-planning baseline — execution results not yet recorded  
**System under test:** AquaBio Flutter client, ASP.NET Core Web API, Oracle Database, and configured external integrations  
**Related documents:** SDP, SRS, SDD

## 1. Purpose

This Software Test Plan defines the test scope, approach, environment, data, responsibilities, entry/exit criteria, test cases, defect handling, and requirement traceability for AquaBio.

The objective is to verify that the system behaves according to the approved functional and non-functional requirements, that its main workflows operate across the client/API/database boundary, and that authentication and resource ownership are enforced correctly.

This document is a **plan**, not a test execution report. Test cases below are proposed for execution. No test is marked Passed unless a tester executes it and records evidence.

## 2. System Under Test

AquaBio consists of the following testable components:

| Component | Technology | Test focus |
|---|---|---|
| Mobile client | Flutter / Dart | Screen navigation, input validation, UI states, API requests, token storage, and displayed results. |
| Web API | ASP.NET Core Web API / .NET 8 | HTTP endpoints, business rules, validation, JWT authentication, authorization, and error handling. |
| Database | Oracle Database 21c XE | Data integrity, primary/foreign-key relationships, transactions, balances, stocking, maintenance, and inventory changes. |
| AI integration | Google Gemini API | Text/image request handling, context assembly, valid response parsing, and provider failure handling. |
| Weather integration | Open-Meteo API | Forecast retrieval and temperature warning evaluation. |
| Push notification integration | Firebase Cloud Messaging | Token registration and delivery of maintenance/weather notifications. |

## 3. Test Objectives

1. Verify the main user workflows represented by the SRS use cases.
2. Verify correct input validation and business rules for aquariums, fish compatibility, maintenance, loyalty, and inventory.
3. Verify the API rejects missing, invalid, expired, or incorrectly signed JWTs on protected operations.
4. Verify users cannot access or modify resources belonging to other users.
5. Verify Oracle data remains consistent after successful and failed operations.
6. Verify external service integrations handle successful responses, unavailable services, and malformed responses without corrupting application data.
7. Verify the system meets measurable non-functional acceptance targets after those targets are agreed and tested.
8. Record defects, their severity, retest results, and regression impact.

## 4. Test Scope

### 4.1 In Scope

- Authentication and JWT-protected requests.
- Fish catalog retrieval.
- Aquarium creation, listing, deletion, and user ownership.
- Fish compatibility simulation and confirmed stocking.
- Biological capacity, aggression, temperature, and stock-availability rules.
- Fish-stock removal and maintenance completion/rescheduling.
- AI Doctor text and optional-image submission.
- Customer QR generation, token validation, invoice processing, points, stamps, vouchers, and transaction history.
- Inventory retrieval, item creation, and item update.
- Background weather checks and maintenance reminders.
- Firebase notification delivery.
- Security, validation, reliability, compatibility, and performance checks.
- Regression testing of workflows affected by implementation changes.

### 4.2 Out of Scope for This Test Baseline

Unless the project stakeholders approve a scope change, the following are excluded:
- Online payment gateway processing.
- Delivery and shipment tracking.
- Physical aquarium-device or water-quality sensor control.
- An administrator portal not evidenced in the current implementation.
- Separate customer/cashier authorization roles as an implemented feature. The need for cashier-only authorization must be confirmed; until implemented, it remains a security gap rather than a passed test.

## 5. Test Strategy and Levels

| Test level / type | Purpose | Primary method | Main components |
|---|---|---|---|
| Unit testing | Verify isolated business logic and validation rules. | Automated tests with controlled inputs and mocked dependencies. | API helpers/services and Flutter logic where separable. |
| API / component testing | Verify each endpoint's status, response body, validation, and authorization behavior. | HTTP requests using Swagger UI, Postman, or an automated API test client. | ASP.NET Core API. |
| Integration testing | Verify communication and state changes across components. | Run the API against a test Oracle schema and verify records before/after actions. | Flutter/API/Oracle and external integrations. |
| UI testing | Verify visible screens, navigation, user input, loading, success, and error states. | Manual test on emulator/device; automate stable flows where practical. | Flutter application. |
| Security testing | Verify identity, ownership, input handling, and configuration boundaries. | Positive and negative API tests using separate test accounts. | API, JWT middleware, Oracle access, logging, deployment config. |
| Performance testing | Measure response times and behavior under representative load. | Repeatable load test with recorded concurrency and response metrics. | API and Oracle database. |
| Regression testing | Ensure previously working workflows still work after a change. | Re-run the relevant core test set for every affected release. | Full system. |

### 5.1 Automation Approach

- **Backend:** Add a .NET test project using a framework compatible with the .NET 8 API (for example, xUnit) and use mocks/fakes for external services where practical. No separate backend test project was found in the reviewed repository at the time this plan was prepared.
- **Flutter:** The `flutter_test` development dependency is present in `pubspec.yaml`, but no Dart `test/` directory or application test files were found in the reviewed repository. Add widget/unit tests for high-value client behavior.
- **API integration:** Use a repeatable API collection or automated HTTP test suite against a dedicated test environment.
- **Database verification:** Use read-only queries against the test schema to confirm expected state changes. Do not run destructive test cases against production or the only copy of local project data.
- **External providers:** Use mock responses or test credentials where supported. Do not rely on live third-party availability for deterministic unit tests.

The final testing framework and CI integration should be confirmed against the course instructor's requirements and the team's implementation plan.

## 6. Test Environment

### 6.1 Proposed Environment

| Element | Planned configuration |
|---|---|
| Developer operating system | Windows 10/11 development workstation. |
| Flutter client | Flutter SDK and Android emulator or a dedicated Android test device. |
| API runtime | ASP.NET Core .NET 8 in Development or a dedicated Test configuration. |
| Database | Separate Oracle Database 21c XE test schema populated with synthetic test data. |
| API inspection | Swagger UI and/or Postman. |
| Source control | AquaBio GitHub repository. |
| External services | Test/staging credentials for Gemini and Firebase; controlled or stubbed Open-Meteo responses for repeatable tests. |
| Network | Local development network for integration tests; HTTPS configuration for staging/production verification. |

### 6.2 Environment Safety Rules

1. Use test accounts and synthetic customer data only.
2. Use a dedicated test database/schema. Never use real customer data for routine tests.
3. Back up the test schema before testing destructive operations.
4. Do not commit JWT signing keys, database passwords, Gemini keys, or Firebase service-account credentials.
5. Keep test and production Firebase projects/tokens separate.
6. Record API base URL, app build, API commit, database version/schema revision, and test date for each test run.
7. Ensure test notifications are sent only to devices controlled by the test team.

## 7. Test Data

The following logical test dataset is proposed. Exact IDs must be created in the test schema and recorded in the execution log rather than assumed in advance.

| Data ID | Description | Purpose |
|---|---|---|
| TD-01 | User A with a valid password and a registered test device token. | Positive authentication and notification tests. |
| TD-02 | User B with a valid password and a separate account. | Cross-account ownership tests. |
| TD-03 | Invalid phone/password combination. | Authentication rejection. |
| TD-04 | One empty aquarium with valid dimensions and known volume. | Aquarium creation and positive stocking tests. |
| TD-05 | One aquarium owned by User B. | Verify cross-user access is rejected. |
| TD-06 | Fish species with different capacity, aggression, and temperature requirements. | Compatibility rule tests. |
| TD-07 | Inventory item with positive stock and unit price. | Stock availability and inventory operations. |
| TD-08 | Inventory item with zero stock. | Out-of-stock tests. |
| TD-09 | Due and overdue maintenance records. | Maintenance completion and reminder tests. |
| TD-10 | Active voucher, used voucher, expired voucher, and a voucher belonging to User B. | Voucher status and ownership tests. |
| TD-11 | QR token that is valid, expired, invalidly signed, and already used. | QR validation and replay-protection tests. |
| TD-12 | User with sufficient points and user with insufficient points. | Reward redemption tests. |

## 8. Entry and Exit Criteria

### 8.1 Entry Criteria

Testing may begin when:
- The corresponding build can be installed and the API starts successfully.
- The test database/schema is available and contains the required synthetic data.
- Required configuration values are supplied securely.
- The test case has a unique ID, preconditions, steps, and expected result.
- External dependencies are available or have a documented stub/mock.
- The tester knows the build/commit and environment under test.

### 8.2 Exit Criteria

A test cycle may be considered complete when:
- All Must-priority test cases in the agreed release scope have been executed.
- All critical and high-severity defects are fixed and retested, or formally accepted as release blockers with approval.
- No unresolved cross-user access or authentication bypass issue remains for the released workflow.
- Core regression tests pass.
- Test results and defect references are recorded.
- The team has reviewed failed, blocked, and not-run cases and documented reasons.
- Performance targets are reported with measured results rather than assumptions.

A test cycle must not be declared successful solely because the app launches or the API returns HTTP 200.

## 9. Test Cases

**Execution status for all cases below:** Not executed as part of preparing this plan. Record the actual result, evidence, tester, and date during execution.

### 9.1 Authentication and Access

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-AUTH-01 | FR-01, FR-03 | Submit a registered phone number and correct password to `POST /api/Auth/login`. | Login succeeds and a signed JWT is returned. |
| STP-AUTH-02 | FR-02 | Submit a registered phone number with an incorrect password. | API rejects the login and does not issue a JWT. |
| STP-AUTH-03 | FR-01, NFR-01 | Submit a login request with an unknown phone number. | API rejects the login with a generic authentication error; no token is issued. |
| STP-AUTH-04 | NFR-01 | Call a protected endpoint without an Authorization header. | API rejects the request as unauthenticated. |
| STP-AUTH-05 | NFR-01 | Call a protected endpoint with a malformed, expired, or invalid-signature JWT. | API rejects the request; protected data is not returned or modified. |
| STP-AUTH-06 | NFR-02 | Register a new test user, then inspect the database and login response. | Password is stored as a hash; plaintext password is not stored or returned. |
| STP-AUTH-07 | Registration API / scope note | Attempt to register a phone number that already exists. | API rejects the duplicate registration without creating a second user. |

### 9.2 Aquarium and Fish Management

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-AQUA-01 | FR-05 | Call `GET /api/Fish` with a valid token. | Fish catalog is returned with species and supported availability/price fields. |
| STP-AQUA-02 | FR-06, FR-07 | Create a tank with dimensions 60 × 40 × 45 cm and a valid water type. | Tank is created and calculated volume is 108 liters. |
| STP-AQUA-03 | FR-06 | Attempt to create a tank with any dimension below 10 cm. | API rejects the request and no tank record is created. |
| STP-AQUA-04 | FR-08 | Call `GET /api/Tanks/MyTanks` as User A when both User A and User B own tanks. | Only User A's aquarium records are returned. |
| STP-AQUA-05 | FR-09, NFR-03 | Delete a tank owned by User A using User A's token. | The tank is deleted and its configured dependent records follow the database's intended referential behavior. |
| STP-AQUA-06 | FR-09, NFR-03 | Attempt to delete User B's tank using User A's token. | API rejects the operation; User B's tank and records remain unchanged. |
| STP-FISH-01 | FR-10 | Run compatibility evaluation with `SimulateOnly = true` and a valid fish/quantity. Compare database state before and after. | Evaluation result is returned; tank stocking and inventory quantities remain unchanged. |
| STP-FISH-02 | FR-11 | Request a quantity that would exceed the aquarium's remaining biological capacity. | Evaluation reports incompatibility/capacity failure and no stocking change is saved. |
| STP-FISH-03 | FR-12 | Select a species whose aggression rule conflicts with a species already in the tank. | Evaluation reports the aggression conflict and does not save the requested stocking. |
| STP-FISH-04 | FR-12 | Select a species with a non-overlapping safe temperature interval compared with fish already in the tank. | Evaluation reports the temperature conflict and does not save the requested stocking. |
| STP-FISH-05 | FR-13 | Evaluate a species whose store inventory is lower than the requested quantity. | API reports the available stock and prevents an unsupported stock deduction. |
| STP-FISH-06 | FR-14 | Confirm a compatible addition when the tank has sufficient capacity and store stock is available. | Stocking record/quantity is updated and store quantity is reduced consistently. |
| STP-FISH-07 | FR-10, FR-14, NFR-03 | As User A, simulate and then attempt to add fish to a tank owned by User B. | API must reject both operations and must not reveal or change User B's aquarium data. **Known current gap:** the reviewed Evaluate endpoint does not verify tank ownership; this case is a release-blocking security test until fixed. |
| STP-FISH-08 | FR-15, NFR-03 | As User A, attempt to remove a stocked-fish entry belonging to User B's tank. | API must reject the operation and leave the stock record unchanged. **Known current gap:** the reviewed RemoveStock endpoint does not verify ownership; this case is a release-blocking security test until fixed. |

### 9.3 Maintenance

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-MAINT-01 | FR-16, FR-17 | Complete an active maintenance task when it is eligible for completion. | Current task is marked completed and the next task is scheduled according to the defined aquarium-load rules. |
| STP-MAINT-02 | FR-16 | Attempt to complete a task more than two days before its due date. | API rejects the early completion and leaves the task active. |
| STP-MAINT-03 | FR-16, NFR-03 | Attempt to complete a maintenance task belonging to another user's aquarium. | API rejects the request and does not update the task. |
| STP-MAINT-04 | FR-23 | Create a due incomplete maintenance task for a user with a test FCM token and run the monitoring cycle. | A reminder is sent to the associated test device; the task is not incorrectly marked complete. |

### 9.4 AI Doctor and External AI Service

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-AI-01 | FR-18, FR-19, FR-20 | Submit an authenticated aquarium-related text question to `POST /api/AiDoctor/ask`. | API returns a usable answer and the client displays it. |
| STP-AI-02 | FR-18, FR-19 | Submit a question with a valid JPEG image payload. | API accepts the request and forwards the supported image and text to Gemini. |
| STP-AI-03 | NFR-01 | Call `POST /api/AiDoctor/ask` without a valid JWT. | API rejects the request before exposing protected user context. |
| STP-AI-04 | FR-20 | Simulate Gemini being unavailable or returning an unusable response. | API reports a controlled error; Flutter shows an error state and remains usable. |

### 9.5 Loyalty, QR, Points, and Vouchers

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-LOY-01 | FR-24 | Call the loyalty data endpoint with a valid token. | Points, stamps, lifetime points, tier, earning rate, and active vouchers are returned for the authenticated account. |
| STP-LOY-02 | FR-25 | Call `GET /api/Voucher/generate-qr` with a valid token. | A signed loyalty QR token is returned with a limited validity period (currently configured for two minutes). |
| STP-LOY-03 | FR-26, FR-27, FR-28 | Scan a valid, unused QR token and submit an invoice amount of at least 1 JOD. | API validates the token, calculates points, updates the balance, and records the transaction. |
| STP-LOY-04 | FR-27 | Submit a malformed, invalidly signed, or non-loyalty QR token. | API rejects the token; no points, stamps, or history records are added. |
| STP-LOY-05 | FR-27 | Submit an expired QR token. | API rejects the token and asks the user to generate a new QR code. |
| STP-LOY-06 | FR-27 | Submit the same QR token for a second purchase after it has been used. | API rejects replay; balances and history are not duplicated. |
| STP-LOY-07 | FR-26, FR-27 | Submit an invoice amount below 1 JOD. | API rejects the invoice and does not change the customer's loyalty data. |
| STP-LOY-08 | FR-29 | Submit an eligible invoice that meets the configured stamp condition. | Stamp count changes according to the configured policy; reward issuance occurs only at the configured threshold. |
| STP-LOY-09 | FR-30, FR-31 | Redeem a reward tier when the user has sufficient points. | Points are deducted once, a redemption history record is created, and a voucher is issued with the configured expiry. |
| STP-LOY-10 | FR-30 | Attempt to redeem a tier when the user has insufficient points or an invalid tier ID. | API rejects the request; point balance and voucher records remain unchanged. |
| STP-LOY-11 | FR-32 | Retrieve points history after a successful purchase and redemption. | History contains the corresponding transaction types, points change, invoice amount where applicable, dates, and resulting balances. |
| STP-LOY-12 | FR-33, NFR-03 | Use an unused voucher belonging to the authenticated user. | Voucher is marked used once and cannot be reused. |
| STP-LOY-13 | FR-33, NFR-03 | As User A, attempt to use a voucher belonging to User B. | API must reject the request and leave User B's voucher unchanged. **Known current gap:** the reviewed UseVoucher endpoint checks voucher ID/unused status but does not verify ownership; this is a release-blocking security test until fixed. |
| STP-LOY-14 | FR-26, NFR-04 | Attempt QR purchase processing using a normal customer account, then using an approved cashier account if the policy requires cashier-only access. | If cashier-only operation is approved, customer-only access is rejected and cashier access is accepted. **Current gap:** a separate cashier role was not identified in the reviewed authentication code. |

### 9.6 Inventory

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-INV-01 | FR-34 | Call `GET /api/Inventory` with a valid token. | Inventory items are returned with names, categories, quantities, and prices. |
| STP-INV-02 | FR-35 | Create a valid inventory item with a name, category, quantity, price, and optional species ID. | New item is saved and returned by a subsequent inventory retrieval. |
| STP-INV-03 | FR-36 | Update an existing item's quantity and unit price with positive values. | Item values are updated and persisted. |
| STP-INV-04 | FR-35, FR-36 | Submit zero or negative quantity/price values. | API rejects values that violate the endpoint's positive-value validation; no invalid update is persisted. |
| STP-INV-05 | FR-34 to FR-36, NFR-04 | Open the inventory workflow in the Flutter app using the intended store-operator account. | The screen can retrieve, add, and edit inventory only through an approved navigation and authorization flow. **Partially verified:** the screen and endpoints exist, but dashboard navigation and store-operator authorization need confirmation. |

### 9.7 Weather and Push Notifications

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-NOTIF-01 | FR-21, FR-22 | Provide a controlled forecast whose minimum temperature is below a stocked species' minimum safe temperature. Run the weather check. | The aquarium weather alert is updated and a push alert is requested for a user with an FCM token. |
| STP-NOTIF-02 | FR-21, FR-22 | Provide a forecast within all stocked species' configured temperature ranges. | No temperature warning is created for that aquarium. |
| STP-NOTIF-03 | FR-23 | Run the maintenance check when no incomplete task is due. | No maintenance reminder is sent. |
| STP-NOTIF-04 | FR-22, FR-23 | Repeat the notification check for a test user without an FCM token. | The service does not attempt delivery to a missing token and the monitoring cycle remains operational. |
| STP-NOTIF-05 | NFR reliability | Simulate Open-Meteo or FCM being unavailable. | Failure is logged without crashing the API host or corrupting stored aquarium/loyalty data. |

### 9.8 Non-Functional and Cross-Cutting Tests

| Test ID | Related requirement | Scenario / steps | Expected result |
|---|---|---|---|
| STP-SEC-01 | NFR-03 | Use two accounts to test access to tanks, stock entries, points history, and vouchers. | Every user-specific operation is restricted to the authenticated owner's resources. |
| STP-SEC-02 | NFR-05 | Submit SQL-injection-like strings in user-controlled fields and inspect API/database behavior. | Inputs are treated as data, not executable SQL; errors do not expose database internals. |
| STP-SEC-03 | NFR-06, NFR-07 | In staging, attempt HTTP access and send requests from allowed and unapproved origins. | Production/staging uses HTTPS and only approved CORS origins are allowed. |
| STP-SEC-04 | NFR-08, NFR-09 | Inspect repository/configuration and application logs during login and notification flows. | Secrets and complete tokens are not exposed in source control or logs. |
| STP-PERF-01 | NFR performance target | Run a representative test with 10 concurrent users and measure API response time over a defined sample window. | Compare measured p95 response time to the proposed 3-second target; record actual result and environment. This is a proposed target, not a measured achievement. |
| STP-REG-01 | Core FRs | After a code or configuration change, repeat login, tank retrieval, fish evaluation, loyalty retrieval, QR processing, and maintenance completion. | Previously passing core workflows continue to meet their expected results. |

## 10. Special Security Tests and Known Release Blockers

Source review identified the following authorization gaps. The tests are included as required acceptance tests, but the current code must not be assumed to pass them:

| Area | Current source observation | Required action before release |
|---|---|---|
| Fish evaluation / addition | `POST /api/Evaluate` requires authentication, but the reviewed tank lookup does not verify that the tank belongs to the authenticated user. | Enforce tank ownership before simulation and before saving fish. |
| Fish-stock removal | `DELETE /api/Stock/{stockId}` does not verify that the stock entry belongs to a tank owned by the current user. | Verify ownership through the stock entry's tank before deletion. |
| Voucher usage | `POST /api/Voucher/use-voucher/{voucherId}` checks the voucher ID and unused state but does not verify the voucher belongs to the authenticated user. | Verify voucher ownership before marking it used. |
| Cashier purchase scan | The scanner workflow exists, but separate cashier authorization was not identified. | Confirm the business policy and enforce a cashier role if required. |
| Inventory management | Inventory endpoints and a screen exist, but the main dashboard route and store-operator authorization were not verified. | Confirm the workflow, access route, and authorization model. |

The ownership cases above should be treated as **release blockers** for the affected operations. A request that carries a valid JWT is not automatically authorized to modify another user's resource.

## 11. Defect Management

Every defect should be recorded in Trello or the agreed defect tracker and include:
- Defect ID and short title.
- Build/commit, environment, device, and database schema version.
- Related test case and requirement ID.
- Preconditions and synthetic test data used.
- Exact reproduction steps.
- Expected result and actual result.
- Screenshot, sanitized request/response, or relevant log evidence.
- Severity, priority, owner, status, and retest result.

### 11.1 Severity Levels

| Severity | Definition | Example |
|---|---|---|
| Critical | Security breach, data corruption, or core service unavailable with no practical workaround. | One user can delete another user's aquarium or use another user's voucher. |
| High | Major required workflow fails or produces materially incorrect business data. | Valid purchase does not update points correctly. |
| Medium | A non-core feature fails or a significant usability issue exists with a workaround. | AI screen displays a recoverable provider error poorly. |
| Low | Minor visual, wording, or non-blocking issue. | Text alignment or icon spacing is inconsistent. |

### 11.2 Defect Lifecycle

**New → Triaged → Assigned → Fixed → Ready for Retest → Verified / Reopened → Closed**

A defect may be closed only after the fix is retested and relevant regression tests have been completed.

## 12. Test Deliverables and Reporting

The testing work will produce:
1. This Software Test Plan.
2. Test case execution log with Passed / Failed / Blocked / Not Run status.
3. Defect log with reproduction evidence and retest results.
4. API request/response evidence with sensitive values removed.
5. Database verification evidence using synthetic data.
6. Regression summary for each test build.
7. Final test summary stating test coverage, pass/fail counts, unresolved defects, known limitations, and release recommendation.

Suggested execution log columns:

| Test ID | Build / Commit | Tester | Date | Result | Evidence / Defect ID | Notes |
|---|---|---|---|---|---|---|
| STP-AUTH-01 | TBD | TBD | TBD | Not Run | TBD | Record actual execution. |
| STP-AUTH-02 | TBD | TBD | TBD | Not Run | TBD | Record actual execution. |
| STP-AQUA-02 | TBD | TBD | TBD | Not Run | TBD | Record actual execution. |
| STP-FISH-07 | TBD | TBD | TBD | Blocked pending fix | TBD | Known ownership gap. |
| STP-LOY-13 | TBD | TBD | TBD | Blocked pending fix | TBD | Known voucher ownership gap. |

The execution log should be extended with one row per executed test case. The sample rows above are not test results.

## 13. Requirement Traceability Summary

| Requirement group | Test cases |
|---|---|
| FR-01 to FR-04 — Authentication and user access | STP-AUTH-01 to STP-AUTH-07; STP-AQUA-04 |
| FR-05 to FR-09 — Fish catalog and aquariums | STP-AQUA-01 to STP-AQUA-06 |
| FR-10 to FR-15 — Compatibility, stocking, removal | STP-FISH-01 to STP-FISH-08 |
| FR-16 to FR-17 — Maintenance | STP-MAINT-01 to STP-MAINT-03 |
| FR-18 to FR-20 — AI Doctor | STP-AI-01 to STP-AI-04 |
| FR-21 to FR-23 — Weather and notifications | STP-MAINT-04; STP-NOTIF-01 to STP-NOTIF-05 |
| FR-24 to FR-33 — Loyalty, QR, points, vouchers | STP-LOY-01 to STP-LOY-14 |
| FR-34 to FR-36 — Inventory | STP-INV-01 to STP-INV-05 |
| NFR-01 to NFR-09 — Security and operational configuration | STP-AUTH-04, STP-AUTH-05; STP-SEC-01 to STP-SEC-04 |
| Performance target | STP-PERF-01 |
| Regression | STP-REG-01 |

## 14. Risks and Assumptions

- External providers may be unavailable or rate-limited; tests should use mocks/stubs for deterministic checks and separate staging tests for real integration.
- Weather checks depend on a configured fixed forecast location and a background interval; repeatable tests need a controlled forecast and a callable test seam.
- The current background service creates its own `HttpClient` and contains a fixed 24-hour schedule, which makes automated timing tests harder. Consider injecting an HTTP client and abstracting the schedule in a testable design before building extensive background-service automation.
- Loyalty policy values such as points-per-currency, stamp threshold, reward tiers, and voucher expiry must be confirmed with the business representative before final acceptance.
- Fish compatibility policy must be approved by a knowledgeable stakeholder before it is treated as a definitive business oracle.
- The proposed 3-second p95 performance objective must be agreed and measured under a documented workload.
- All test data, test identities, credentials, and notification destinations must be synthetic or explicitly controlled by the project team.

## 15. Source and Baseline References

The plan was prepared using the current repository and the following project baselines:
- `docs/SRS/02-use-case-catalog.md`
- `docs/SRS/05-functional-requirements.md`
- `docs/SRS/06-non-functional-requirements.md`
- `docs/SDP/01-software-development-plan.md`
- `AquaBio.Api/AquaBio.Api/Controllers/AuthController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/AquaBioController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/VoucherController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/AiDoctorController.cs`
- `AquaBio.Api/AquaBio.Api/Services/WeatherMonitoringService.cs`
- `AquaBio.Api/AquaBio.Api/Services/NotificationService.cs`
- `aquabio_app/pubspec.yaml`
- Flutter screens and providers referenced in the SDD UI and Class Diagram documents.

---

**Academic integrity note:** This is a project-specific working test plan. The student team must review the cases, execute them against a safe test environment, record actual outcomes, and be able to explain the testing approach. Do not submit planned cases as if they were completed test results.
