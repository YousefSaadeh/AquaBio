# AquaBio — Non-Functional Requirements

**Status:** Initial quality baseline. Evidence describes the reviewed source; it is not proof of successful testing. Proposed targets must be measured before being reported as achieved.

**Priority:** Must = required quality condition; Should = important target.  
**Status:** Evidence = mechanism found; Partial/Gap = work remains; Proposed = not yet measured; Pending = deployment or stakeholder decision.

## 1. Security and privacy

| ID | Requirement | Priority | Verification | Current status |
|---|---|---|---|---|
| NFR-01 | Protected API operations shall reject missing, invalid, expired, or incorrectly signed JWTs. | Must | Positive/negative token tests | Partial — JWT validation exists; check all endpoints |
| NFR-02 | Passwords shall be stored as password hashes and never returned in API responses. | Must | Code and response review | Evidence — BCrypt is used |
| NFR-03 | The API shall verify resource ownership before a user-specific record is viewed, changed, or deleted. | Must | Cross-account tests | Gap — Evaluate, stock removal, and voucher use need checks |
| NFR-04 | Purchase scanning shall enforce cashier-only authorization if required by the approved business policy. | Must, pending policy | Customer vs. cashier account tests | Gap — separate cashier role not identified |
| NFR-05 | User-supplied SQL values shall be passed through parameterized database commands. | Must | Code review and injection tests | Partial — parameterized commands found; full review/test pending |
| NFR-06 | Production API communication shall use HTTPS; HTTP may be limited to isolated local development where required. | Must | Deployment/configuration check | Pending — production deployment not verified |
| NFR-07 | Production CORS shall allow only explicitly approved client origins. | Must | Configuration and origin tests | Gap — current policy is AllowAll |
| NFR-08 | Database passwords, JWT keys, Gemini keys, and Firebase credentials shall be supplied securely and kept out of source control. | Must | Repository/configuration review | Partial — ignore rules exist; runtime and history review pending |
| NFR-09 | Logs shall not expose passwords, JWTs, API keys, service credentials, or complete FCM tokens. | Must | Log inspection | Gap — notification code logs a token prefix |
| NFR-10 | Only necessary user information shall be sent to Gemini, and users shall be informed that submitted content may be processed by the external service. | Should | Payload and privacy-notice review | Partial — data disclosure/minimization needs review |

## 2. Performance and responsiveness

| ID | Requirement | Priority | Verification | Current status |
|---|---|---|---|---|
| NFR-11 | With 10 concurrent simulated users, at least 95% of ordinary API requests (excluding external AI/weather calls) should complete within 3 seconds in the agreed test environment. | Should | Load test; report p50/p95/error rate and environment | Proposed target; not measured |
| NFR-12 | The app shall show a loading state during user-initiated network requests and prevent duplicate submission while the request is pending. | Should | UI tests of core forms/actions | Partial — loading exists; duplicate prevention needs review |

## 3. Reliability and data integrity

| ID | Requirement | Priority | Verification | Current status |
|---|---|---|---|---|
| NFR-13 | Gemini, Open-Meteo, or FCM failures shall be handled without crashing the app or terminating the API background process. | Must | Provider timeout/error tests | Partial — exception handling exists; consistency needs testing |
| NFR-14 | Related updates (such as stocking plus inventory deduction, or redemption plus voucher/history) shall be atomic. | Must | Inject failures and verify rollback | Transaction mechanisms found; behavior untested |
| NFR-15 | Oracle constraints shall preserve relationships among users, tanks, species, stocking, maintenance, vouchers, and loyalty history. | Must | Schema and invalid-FK tests | Evidence — keys/constraints identified |
| NFR-16 | Temporary weather/notification provider failure shall not prevent unrelated API operations. | Should | Disable provider and test core endpoints | Partial — background isolation needs testing |

## 4. Usability and localization

| ID | Requirement | Priority | Verification | Current status |
|---|---|---|---|---|
| NFR-17 | Main mobile workflows shall support Arabic text and right-to-left layout. | Must | Review core screens on Android | Evidence — global RTL configuration exists |
| NFR-18 | The app shall provide clear success, validation, and failure feedback without exposing stack traces or sensitive details. | Must | UI and error-response review | Partial — messages exist; disclosure needs review |
| NFR-19 | Core workflows shall use consistent labels, destructive-action confirmation, and clear loading/empty states. | Should | Usability walkthrough | Partial — consistency needs review |

## 5. Compatibility and maintainability

| ID | Requirement | Priority | Verification | Current status |
|---|---|---|---|---|
| NFR-20 | The Android app shall run on the selected project release baseline and have core workflows checked on a physical device or approved emulator. | Must | Record device/OS/build and test results | Pending — baseline and test record not finalized |
| NFR-21 | The solution shall maintain separation between Flutter presentation, ASP.NET Core API/business logic, Oracle persistence, and external integrations. | Should | Architecture/source review | Evidence — boundaries exist |
| NFR-22 | Requirements, use cases, design elements, and tests shall use stable IDs and remain traceable across documents. | Must | Trace sample changes end-to-end | Partial — initial IDs/links exist |
| NFR-23 | The repository shall support a clean build using documented dependencies and setup, without committed developer-specific secrets. | Must | Clean build from a fresh environment | Pending — clean-build verification required |

## 6. Acceptance priorities

The highest-risk quality areas are resource ownership, cashier authorization, restrictive CORS, HTTPS, secret/log handling, and transaction integrity. These require explicit verification before release. External-provider failures, Arabic RTL behavior, Android compatibility, and repeatable builds also require test evidence.

The 3-second p95 target is proposed, not measured. If the team changes it, the revised target and reason must be recorded before reporting results. Related test cases are listed in the STP; no NFR is considered passed merely because supporting code exists.