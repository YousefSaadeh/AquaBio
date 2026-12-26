# AquaBio — Software Test Plan (STP)

**Status:** Test-planning baseline. The cases below are planned; no execution result is claimed.  
**System under test:** Flutter app, ASP.NET Core Web API (.NET 8), Oracle Database 21c XE, Gemini, Open-Meteo, and Firebase Cloud Messaging.  
**Related documents:** SDP, SRS, and SDD.

## 1. Purpose and objectives

This plan defines the test scope, approach, environment, data, acceptance criteria, test cases, defect handling, and traceability. Testing will check that the documented workflows behave correctly across the app/API/database boundary, that data remains consistent, and that authentication and authorization are enforced.

The objectives are to:
- Verify core use cases and business-rule validation.
- Test positive and negative authentication/authorization behavior.
- Check Oracle updates, transaction behavior, and referential integrity.
- Verify external-service success and failure handling.
- Record defects and actual test evidence; never mark an unexecuted case as Passed.

## 2. Scope

**In scope:** sign-in/JWT, fish catalog, aquarium CRUD, fish compatibility and stocking, maintenance, AI Doctor, QR/loyalty/points/stamps/vouchers, inventory, weather alerts, push notifications, security, Android/UI behavior, performance, and regression.

**Out of scope:** online payments, delivery tracking, physical aquarium sensors, and administrator workflows not evidenced in the current release. A separate cashier role is not treated as implemented; its requirement must be confirmed.

## 3. Test strategy

| Test type | Purpose and method |
|---|---|
| Unit | Test isolated validation/business logic with controlled inputs and mocked dependencies. |
| API/component | Exercise endpoints using Swagger, Postman, or an automated HTTP client; check status, payload, validation, and authorization. |
| Integration | Run the API against a dedicated Oracle test schema and verify state changes. Test external service adapters separately. |
| UI | Check navigation, input, loading, success, and error states on Android emulator/device. |
| Security | Use multiple accounts and invalid tokens to test ownership, role policy, SQL input handling, CORS, HTTPS, secrets, and logs. |
| Performance | Measure response time and errors under a recorded workload. |
| Regression | Re-run affected core cases after code/configuration changes. |

**Automation baseline:** the Flutter project includes flutter_test but no application test suite was found in the reviewed repository. No separate .NET test project was found. Add high-value Flutter and .NET tests; use repeatable API collections and controlled provider mocks where practical.

## 4. Test environment and data

| Area | Planned environment |
|---|---|
| Client | Flutter app on Android emulator or physical Android test device |
| API | ASP.NET Core .NET 8 in Development/Test configuration |
| Database | Separate Oracle Database 21c XE test schema |
| API inspection | Swagger UI and/or Postman |
| External services | Test credentials for Gemini/FCM; controlled or stubbed Open-Meteo responses |
| Source and tracking | AquaBio GitHub repository and project Trello board |

Use synthetic accounts, fish, tanks, invoices, vouchers, and device tokens. Back up the test schema before destructive tests. Never run destructive cases against production or the only copy of project data. Keep credentials outside source control and redact tokens from evidence.

## 5. Entry and exit criteria

**Entry criteria**
- Test build and test database are available.
- Test accounts and synthetic data are prepared.
- Relevant requirements and acceptance conditions are reviewed.
- Required provider mocks/test credentials are configured.
- Known gaps are identified before execution.

**Exit criteria**
- All planned cases have an honest result: Passed, Failed, Blocked, or Not Run.
- Failed cases have defect records and retest results.
- Critical/high defects are fixed or explicitly reported as release blockers.
- Regression tests cover affected workflows.
- A test summary reports coverage, results, environment, unresolved issues, and release recommendation.

## 6. Planned test cases

There are **59 planned test cases**. The expected results below are acceptance criteria, not recorded outcomes.

### 6.1 Authentication and access

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-AUTH-01 | FR-01/03 | Sign in with a registered phone number and correct password. | Login succeeds and a signed JWT is returned. |
| STP-AUTH-02 | FR-02 | Sign in with an incorrect password. | Request is rejected; no token is issued. |
| STP-AUTH-03 | FR-01/NFR-01 | Sign in with an unknown phone number. | Generic authentication error; no token. |
| STP-AUTH-04 | NFR-01 | Call a protected endpoint without a token. | API rejects the request. |
| STP-AUTH-05 | NFR-01 | Use malformed, expired, or invalid-signature JWT. | API rejects the request; no protected data changes. |
| STP-AUTH-06 | NFR-02 | Register a synthetic user, then inspect storage and responses. | Password is hashed; plaintext/hash is not returned. |
| STP-AUTH-07 | Registration API | Register a phone number that already exists. | Duplicate registration is rejected; no duplicate user is created. |

### 6.2 Aquarium and fish management

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-AQUA-01 | FR-05 | Retrieve the fish catalog with a valid token. | Species and available care/stock fields are returned. |
| STP-AQUA-02 | FR-06/07 | Create a 60 × 40 × 45 cm tank. | Tank is saved with calculated volume of 108 liters. |
| STP-AQUA-03 | FR-06 | Create a tank with a dimension below 10 cm. | Validation rejects it; no tank is saved. |
| STP-AQUA-04 | FR-08 | Retrieve MyTanks while User A and User B each own tanks. | User A receives only their own tanks. |
| STP-AQUA-05 | FR-09/NFR-15 | Delete a tank owned by the authenticated user. | Tank is deleted; dependent records follow configured referential behavior. |
| STP-AQUA-06 | FR-09/NFR-03 | User A attempts to delete User B's tank. | API rejects the request; User B's data remains unchanged. |

### 6.3 Fish compatibility and stocking

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-FISH-01 | FR-10 | Run simulation with simulateOnly=true and compare database state. | Result is returned; stocking and inventory remain unchanged. |
| STP-FISH-02 | FR-11 | Request more fish than remaining biological capacity allows. | Capacity conflict is reported; no change is saved. |
| STP-FISH-03 | FR-12 | Select a species that conflicts with an existing species' aggression rule. | Conflict is reported; no stocking change is saved. |
| STP-FISH-04 | FR-12 | Select a species with an incompatible temperature range. | Conflict is reported; no stocking change is saved. |
| STP-FISH-05 | FR-13 | Request more fish than current store stock. | Available quantity is reported; unsupported deduction is prevented. |
| STP-FISH-06 | FR-14 | Confirm a compatible addition with sufficient stock. | Tank stocking is updated and inventory is reduced consistently. |
| STP-FISH-07 | FR-10/14, NFR-03 | User A simulates and attempts to add fish to User B's tank. | Both operations are rejected; User B's data is not exposed or changed. **Known ownership gap; blocker until fixed.** |
| STP-FISH-08 | FR-15, NFR-03 | User A attempts to remove a fish entry from User B's tank. | API rejects the request; the entry remains unchanged. **Known ownership gap; blocker until fixed.** |

### 6.4 Maintenance

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-MAINT-01 | FR-16/17 | Complete an eligible active maintenance task. | Task is completed and the next task is scheduled under current rules. |
| STP-MAINT-02 | FR-16 | Attempt completion more than two days before the due date. | Request is rejected; task remains active. |
| STP-MAINT-03 | FR-16/NFR-03 | Complete a task belonging to another user's tank. | API rejects the request; no task data changes. |
| STP-MAINT-04 | FR-23 | Run monitoring with a due task and a test FCM token. | Reminder is requested for the associated device. |

### 6.5 AI Doctor

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-AI-01 | FR-18/19/20 | Submit an authenticated text question. | API returns a usable response and the client displays it. |
| STP-AI-02 | FR-18/19 | Submit a question with a valid JPEG image. | API accepts and forwards supported text/image content to Gemini. |
| STP-AI-03 | NFR-01 | Call the AI endpoint without a valid JWT. | API rejects the request before returning protected context. |
| STP-AI-04 | FR-20/NFR-13 | Simulate Gemini timeout or unusable response. | Controlled error is returned; app remains usable. |

### 6.6 Loyalty, QR, points, and vouchers

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-LOY-01 | FR-24 | Retrieve loyalty information with a valid token. | Points, stamps, tier, earning rate, and active vouchers are returned for the account. |
| STP-LOY-02 | FR-25 | Generate a customer QR token. | Signed loyalty token is returned with its configured short validity (currently two minutes). |
| STP-LOY-03 | FR-26/27/28 | Scan a valid unused token and submit an eligible invoice (at least 1 JOD). | Token is validated; points and transaction history are updated. |
| STP-LOY-04 | FR-27 | Submit malformed, invalidly signed, or non-loyalty token. | Request is rejected; balances/history remain unchanged. |
| STP-LOY-05 | FR-27 | Submit an expired QR token. | Request is rejected and a new token is required. |
| STP-LOY-06 | FR-27 | Reuse a token after a successful purchase. | Replay is rejected; no duplicate points/history. |
| STP-LOY-07 | FR-26/27 | Submit an invoice below 1 JOD. | Request is rejected; loyalty data is unchanged. |
| STP-LOY-08 | FR-29 | Submit an invoice meeting the configured stamp condition. | Stamp count and reward follow the configured policy. |
| STP-LOY-09 | FR-30/31 | Redeem a reward tier with sufficient points. | Points are deducted once; history and voucher are created. |
| STP-LOY-10 | FR-30 | Redeem with insufficient points or an invalid tier. | Request is rejected; points and vouchers are unchanged. |
| STP-LOY-11 | FR-32 | Retrieve history after purchase and redemption. | Correct transaction types, amounts, dates, changes, and balances appear. |
| STP-LOY-12 | FR-33/NFR-03 | Use an unused voucher owned by the authenticated user. | Voucher is marked used once and cannot be reused. |
| STP-LOY-13 | FR-33/NFR-03 | User A attempts to use User B's voucher. | API rejects the request; voucher remains unchanged. **Known ownership gap; blocker until fixed.** |
| STP-LOY-14 | FR-26/NFR-04 | Attempt purchase scanning with customer and approved cashier accounts. | If cashier-only policy is approved, customer access is rejected and cashier access succeeds. **Role model not currently established.** |

### 6.7 Inventory

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-INV-01 | FR-34 | Retrieve inventory with a valid token. | Item names, categories, quantities, and prices are returned. |
| STP-INV-02 | FR-35 | Create a valid item with category, quantity, price, and optional species. | Item is saved and appears in subsequent retrieval. |
| STP-INV-03 | FR-36 | Update an item's quantity and unit price. | Updated values persist. |
| STP-INV-04 | FR-35/36 | Submit zero or negative quantity/price. | Validation rejects invalid values; no invalid data is saved. |
| STP-INV-05 | FR-34–36 | Open and use inventory from the intended store-operator workflow. | Approved user can retrieve/add/edit; unauthorized access is rejected. **Navigation and role need confirmation.** |

### 6.8 Weather and notifications

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-NOTIF-01 | FR-21/22 | Supply a forecast below a stocked species' minimum safe temperature. | Aquarium alert is updated and FCM delivery is requested when a token exists. |
| STP-NOTIF-02 | FR-21/22 | Supply a forecast within all stocked species' safe ranges. | No temperature warning is created. |
| STP-NOTIF-03 | FR-23 | Run maintenance monitoring when no task is due. | No reminder is sent. |
| STP-NOTIF-04 | FR-22/23 | Run monitoring for a user without an FCM token. | No delivery is attempted; monitoring continues safely. |
| STP-NOTIF-05 | NFR-13/16 | Simulate Open-Meteo or FCM unavailability. | Failure is handled/logged; API remains running and data is not corrupted. |

### 6.9 Security and cross-cutting quality

| Test ID | Requirement | Scenario | Expected result |
|---|---|---|---|
| STP-SEC-01 | NFR-03 | Use two accounts to test tanks, stocking, points history, and vouchers. | Every user-specific operation is restricted to its owner. |
| STP-SEC-02 | NFR-05 | Submit SQL-injection-like input in user-controlled fields. | Input is treated as data; no SQL execution or database details are exposed. |
| STP-SEC-03 | NFR-06/07 | Test HTTP/HTTPS and requests from allowed/unapproved origins. | Staging/production uses HTTPS and restrictive CORS. |
| STP-SEC-04 | NFR-08/09 | Inspect repository/configuration and logs during authentication/notification flows. | Secrets and complete tokens are not exposed. |
| STP-PERF-01 | NFR-11 | Load test with 10 concurrent users and measure ordinary API response times. | Record p50/p95/error rate and compare p95 with the proposed 3-second target. |
| STP-REG-01 | Core FRs | After a change, repeat sign-in, tank retrieval, fish evaluation, loyalty retrieval, QR, and maintenance flows. | Previously passing flows remain correct. |

## 7. Known security and integration blockers

The following findings come from source review and must be rechecked after changes:

| Area | Finding | Required action |
|---|---|---|
| Fish evaluation/addition | Evaluate does not verify that the selected tank belongs to the authenticated user. | Enforce ownership for simulation and saved addition. |
| Fish-stock removal | RemoveStock does not verify the tank owner. | Verify ownership before deletion. |
| Voucher use | UseVoucher checks voucher ID/unused status but not account ownership. | Verify voucher ownership before use. |
| Cashier scanning | Separate cashier authorization was not identified. | Confirm policy and enforce a role if required. |
| Inventory | Screen and endpoints exist; dashboard entry point and operator authorization are unconfirmed. | Confirm route and access model. |
| Production setup | Current CORS is AllowAll; HTTPS and runtime secret/log settings need verification. | Restrict CORS, configure HTTPS, protect secrets, and redact logs. |

A valid JWT proves authentication, not permission to modify another user's resource. The fish and voucher ownership cases are release blockers for the affected operations until fixed and retested.

## 8. Defect management and reporting

Record each defect in Trello with:
- ID/title, build/commit, environment, device, and database version.
- Related requirement and test ID.
- Preconditions, synthetic test data, and reproduction steps.
- Expected vs. actual result and sanitized evidence.
- Severity, priority, owner, status, and retest result.

| Severity | Definition |
|---|---|
| Critical | Security breach, data corruption, or core service unavailable without workaround |
| High | Major required workflow fails or business data is materially wrong |
| Medium | Non-core failure or serious usability issue with a workaround |
| Low | Minor visual, wording, or non-blocking issue |

Defect flow: **New → Triaged → Assigned → Fixed → Retest → Verified or Reopened → Closed**. A defect closes only after successful retest and relevant regression.

The execution log should contain one row for every case:

| Test ID | Build/commit | Tester | Date | Result | Evidence/defect |
|---|---|---|---|---|---|
| Example: STP-AUTH-01 | TBD | TBD | TBD | Not Run | TBD |
| Example: STP-FISH-07 | TBD | TBD | TBD | Blocked pending fix | Ownership gap |
| Example: STP-LOY-13 | TBD | TBD | TBD | Blocked pending fix | Voucher ownership gap |

The examples are placeholders, not test results. Use only Passed, Failed, Blocked, or Not Run based on actual execution.

## 9. Requirement traceability

| Requirement group | Related planned tests |
|---|---|
| FR-01–04: authentication/access | STP-AUTH-01–07 |
| FR-05–09: catalog/aquariums | STP-AQUA-01–06 |
| FR-10–15: compatibility/stocking | STP-FISH-01–08 |
| FR-16–17: maintenance | STP-MAINT-01–03 |
| FR-18–20: AI Doctor | STP-AI-01–04 |
| FR-21–23: weather/notifications | STP-MAINT-04; STP-NOTIF-01–05 |
| FR-24–33: loyalty/QR/vouchers | STP-LOY-01–14 |
| FR-34–36: inventory | STP-INV-01–05 |
| NFR-01–10: security/privacy | STP-AUTH-04–06; STP-SEC-01–04; STP-FISH-07/08; STP-LOY-13/14 |
| NFR-11: performance | STP-PERF-01 |
| NFR-12–23: usability/reliability/compatibility/maintainability | STP-AI-04; STP-NOTIF-05; STP-REG-01; relevant UI, deployment, and clean-build checks |

## 10. Assumptions and references

External services may be unavailable or rate-limited; deterministic tests should use mocks/stubs where possible. Loyalty values, voucher expiry, cashier policy, and fish-compatibility rules require business validation. The 3-second p95 target is proposed and must be measured. Test data and credentials must be synthetic or controlled.

Baseline references: SRS use cases and FR/NFR files; SDD architecture, class, and ER diagrams; Flutter screens; API controllers; Oracle schema; WeatherMonitoringService and NotificationService.
