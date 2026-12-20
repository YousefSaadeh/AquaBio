# AquaBio — SRS Working Draft
## 5. Functional Requirements

**Document status:** Initial functional-requirements baseline derived from the current implementation. Requirements marked as partially verified or pending confirmation must be reviewed with the project stakeholders before the SRS is approved.

### 5.1 Requirement conventions

Each requirement has a unique identifier, a priority, related use case(s), and an implementation status.

- **Must:** required for the core workflows represented in the current project scope.
- **Should:** important, but subject to workflow confirmation or release prioritization.
- **Could:** useful capability that may be scheduled after core requirements.
- **Implemented:** behavior is evidenced in the reviewed source code.
- **Partially verified:** supporting code exists, but the complete user-facing workflow or authorization model has not been confirmed.
- **Pending validation:** implementation evidence exists, but the business policy or stakeholder need still requires confirmation.

The phrase **“The system shall”** expresses the required observable behavior. A requirement's implementation status describes the current repository; it does not replace stakeholder approval.

### 5.2 Authentication and user access

| ID | Functional requirement | Priority | Use case | Status |
|---|---|---|---|---|
| FR-01 | The system shall allow an existing user to sign in by submitting a registered phone number and password. | Must | UC-01 | Implemented |
| FR-02 | The system shall verify the submitted password against the stored password hash and reject invalid credentials without issuing an authentication token. | Must | UC-01 | Implemented |
| FR-03 | After successful authentication, the system shall issue a signed JWT that the mobile application can use when calling protected API operations. | Must | UC-01 | Implemented |
| FR-04 | The system shall allow a user to retrieve the aquarium records associated with the authenticated account. | Must | UC-04 | Implemented |

**Scope note:** The backend has a registration endpoint, but a registration journey in the reviewed Flutter user interface has not been verified. Registration is therefore excluded from the approved functional baseline until the project stakeholders confirm its intended availability.

### 5.3 Aquarium and fish management

| ID | Functional requirement | Priority | Use case | Status |
|---|---|---|---|---|
| FR-05 | The system shall provide a fish catalog containing each species' name, required liters per fish, aggression level, temperature range, store availability, and unit price when available. | Must | UC-02 | Implemented |
| FR-06 | The system shall allow an authenticated user to create an aquarium by submitting its name, dimensions, and water type. | Must | UC-03 | Implemented |
| FR-07 | The system shall calculate the aquarium volume in liters from its submitted dimensions and return the calculated capacity to the application. | Must | UC-03 | Implemented |
| FR-08 | The system shall display the user's aquariums with their dimensions, volume, water type, stocked-fish entries, calculated biological load, active maintenance tasks, and any stored weather alert. | Must | UC-04 | Implemented |
| FR-09 | The system shall allow a user to delete an aquarium belonging to that user's account. | Must | UC-05 | Implemented |
| FR-10 | The system shall allow an authenticated user to simulate adding a selected species and quantity to an aquarium belonging to that user's account, without saving the stocking change. | Must | UC-06 | Partially verified — aquarium ownership is not checked by the current Evaluate endpoint |
| FR-11 | During compatibility evaluation, the system shall determine whether the requested quantity would exceed the aquarium's remaining biological capacity. | Must | UC-06, UC-07 | Implemented |
| FR-12 | During compatibility evaluation, the system shall check the configured aggression-level and temperature-range conflict rules between the selected fish and the fish already recorded in the aquarium. | Must | UC-06, UC-07 | Implemented |
| FR-13 | The system shall report whether the requested fish quantity is available in store and provide the available quantity and unit price when those values are returned by the inventory query. | Should | UC-06, UC-07 | Implemented |
| FR-14 | When the evaluation succeeds and the requested fish are available, the system shall allow the user to confirm the addition to an aquarium belonging to that user's account, record the fish, and reduce the corresponding store stock quantity. | Must | UC-07 | Partially verified — the current Evaluate endpoint does not verify tank ownership |
| FR-15 | The system shall allow a user to remove a stocked-fish entry only from an aquarium belonging to that user's account and recalculate its active maintenance schedule. | Must | UC-08 | Partially verified — the current RemoveStock endpoint does not verify tank ownership |
| FR-16 | The system shall allow a user to confirm completion of an active maintenance task. | Must | UC-09 | Implemented |
| FR-17 | After a maintenance task is completed, the system shall mark that task as completed and create the next maintenance task using the current aquarium-load scheduling rules. | Must | UC-09 | Implemented |

### 5.4 AI assistance and automated monitoring

| ID | Functional requirement | Priority | Use case | Status |
|---|---|---|---|---|
| FR-18 | The system shall allow an authenticated user to submit a fish-care question as text and optionally attach an image for analysis. | Should | UC-10 | Implemented |
| FR-19 | The system shall provide the submitted question and optional image, together with relevant aquarium and store context retrieved by the backend, to the configured Gemini AI service. | Should | UC-10 | Implemented |
| FR-20 | The system shall display the response returned by the AI service to the user and report a service error when a usable response cannot be obtained. | Should | UC-10 | Implemented |
| FR-21 | The backend shall periodically retrieve forecast minimum and maximum temperatures from the configured Open-Meteo endpoint and compare them with the temperature ranges of fish recorded in aquariums. | Should | UC-17 | Implemented |
| FR-22 | When the monitoring process identifies a relevant temperature warning, the backend shall update the aquarium's weather-alert information and send a push notification through Firebase Cloud Messaging when a device token is available. | Should | UC-17 | Implemented |
| FR-23 | The backend shall check for due maintenance tasks and send a push reminder through Firebase Cloud Messaging when the associated user has a registered device token. | Should | UC-18 | Implemented |

### 5.5 Customer loyalty and cashier workflow

| ID | Functional requirement | Priority | Use case | Status |
|---|---|---|---|---|
| FR-24 | The system shall display the authenticated user's current loyalty points, stamp count, lifetime points, loyalty tier, points-earning rate, and eligible active vouchers. | Must | UC-11 | Implemented |
| FR-25 | The system shall generate a signed customer QR token containing the customer identity and a loyalty-purpose claim, with a limited validity period. | Must | UC-12 | Implemented |
| FR-26 | The system shall allow an authorized cashier to submit a scanned customer QR token and invoice amount for validation and loyalty processing. | Must | UC-13 | Partially verified — no separate cashier role is enforced in the reviewed implementation |
| FR-27 | The system shall reject a QR token that is missing, invalid, expired, or not designated for the loyalty workflow. | Must | UC-13 | Implemented |
| FR-28 | For a valid transaction, the system shall calculate the points to award according to the configured loyalty policy, update the customer's points balance, and record the transaction in the points history. | Must | UC-13 | Implemented |
| FR-29 | The system shall update the customer's stamp count when the invoice satisfies the configured stamp-earning condition and issue the configured stamp reward when the required stamp threshold is reached. | Should | UC-13 | Implemented; policy pending validation |
| FR-30 | The system shall allow a user to redeem points by selecting an available reward tier, provided that the user has sufficient points. | Must | UC-14 | Implemented |
| FR-31 | When a points redemption succeeds, the system shall deduct the required points, record the redemption transaction, and create the corresponding voucher with its configured expiry date. | Must | UC-14 | Implemented |
| FR-32 | The system shall allow a user to view the points transaction history, including the transaction date, points change, transaction type, invoice amount, and resulting balance. | Should | UC-16 | Implemented |
| FR-33 | The system shall allow a user to confirm the use of an unused voucher belonging to that user's account and mark it as used. | Must | UC-15 | Partially verified — the current UseVoucher endpoint does not check voucher ownership |

### 5.6 Store inventory operations — partial integration

| ID | Functional requirement | Priority | Use case | Status |
|---|---|---|---|---|
| FR-34 | The system shall retrieve and display store inventory items with their names, categories, available quantities, and unit prices. | Should | Inventory management | Partially verified |
| FR-35 | The system shall allow an authorized store operator to add a new inventory item with its applicable category, optional fish-species association, quantity, and unit price. | Should | Inventory management | Backend endpoint and screen exist; end-to-end access and authorization require confirmation |
| FR-36 | The system shall allow an authorized store operator to update an inventory item's available quantity and unit price. | Should | Inventory management | Backend endpoint and screen exist; end-to-end access and authorization require confirmation |

**Inventory scope note:** The API exposes inventory retrieval, creation, and update operations, and a Flutter inventory screen exists. However, the reviewed dashboard navigation does not expose that screen, and separate store-operator authorization has not been established. FR-34 to FR-36 remain partially verified and must not be presented as a fully integrated, role-secured workflow until these points are resolved.

### 5.7 Traceability and verification

Each functional requirement shall be verified using one or more of the following methods:
- **API test:** send a valid or invalid request to the relevant endpoint and verify the response and resulting state.
- **UI test:** perform the workflow in the Flutter application and verify the visible result.
- **Database verification:** inspect the relevant records and relationships after the operation.
- **Integration test:** verify interactions with Oracle, Gemini, Open-Meteo, or Firebase Cloud Messaging.
- **Authorization test:** verify that protected operations reject requests without a valid token and that user-owned resources cannot be accessed by another account.

The detailed test cases will be recorded in the Software Test Plan (STP) after the functional requirements have been reviewed and approved. No requirement should be marked fully verified by a test until the corresponding test has actually been executed and its result recorded.

### 5.8 Authorization and ownership gaps identified
Source review identified several cases where authentication is required but resource ownership or business-role authorization is not consistently checked. These findings affect the target requirements and must be addressed before the system is described as securely enforcing the corresponding workflows.

| Area | Observation from the current implementation | Required behavior / validation |
|---|---|---|
| Fish evaluation and stocking (`POST /api/Evaluate`) | The controller requires an authenticated request, but the tank lookup filters by `Tank_ID` without also checking that the tank belongs to the authenticated user. | Verify ownership before both simulation and actual stocking. Reject attempts to evaluate or modify another user's tank. |
| Stock removal (`DELETE /api/Stock/{stockId}`) | The endpoint requires authentication through the controller, but the stock lookup and delete do not verify the owning user's identity. | Verify that the stock entry belongs to a tank owned by the authenticated user before deletion. |
| Voucher use (`POST /api/Voucher/use-voucher/{voucherId}`) | The update filters by voucher ID and unused status, but does not associate the voucher with the authenticated user's account. | Verify voucher ownership using the authenticated identity before marking it used. |
| Cashier QR processing (`POST /api/Voucher/scan-qr`) | The endpoint requires a valid authenticated user, but the reviewed code does not enforce a distinct cashier role. | Confirm the intended business policy. If only cashiers may record purchases, enforce cashier authorization at the API, not only by hiding or showing a Flutter screen. |

The resulting requirement is that authenticated identity alone is not sufficient for modifying account-owned resources: the API must validate ownership on every such operation. The separate cashier role remains subject to stakeholder confirmation, but the current system must not be documented as already enforcing it.


1. Confirm whether points, stamps, voucher tiers, and expiry rules are approved business policies or provisional implementation values.
2. Confirm whether fish-compatibility rules are approved domain rules and whether additional species-specific conditions are required.
3. Confirm whether store inventory management is within the current release scope and how store-operator authorization should work.
4. Confirm whether mobile account registration is expected in the current release.
5. Confirm whether weather-alert location settings are fixed for the project or should be configurable per user or aquarium.

These decisions affect prioritization, access requirements, acceptance criteria, and the final test cases.
