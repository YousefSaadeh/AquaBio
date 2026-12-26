# AquaBio — Functional Requirements

**Status:** Initial requirements baseline derived from the current repository. “Implemented” means source-code evidence was found; it does not mean the requirement has passed testing or received stakeholder approval.

**Priority:** Must = core; Should = important but lower priority.  
**Status:** Implemented = code evidence; Partial = workflow or authorization gap; Pending validation = business decision required.

## 1. Authentication and user access

| ID | The system shall… | Priority | Use case | Status |
|---|---|---|---|---|
| FR-01 | Allow an existing user to sign in with a registered phone number and password. | Must | UC-01 | Implemented |
| FR-02 | Verify the password against its stored hash and reject invalid credentials without issuing a token. | Must | UC-01 | Implemented |
| FR-03 | Issue a signed JWT after successful sign-in for protected API requests. | Must | UC-01 | Implemented |
| FR-04 | Retrieve aquarium records associated with the authenticated account. | Must | UC-04 | Implemented |

*Scope note:* The API has a registration endpoint, but a complete registration journey in the reviewed Flutter UI was not verified.

## 2. Aquarium and fish management

| ID | The system shall… | Priority | Use case | Status |
|---|---|---|---|---|
| FR-05 | Provide a fish catalog with species name, space requirement, aggression, temperature range, availability, and price where available. | Must | UC-02 | Implemented |
| FR-06 | Allow an authenticated user to create an aquarium with a name, dimensions, and water type. | Must | UC-03 | Implemented |
| FR-07 | Calculate aquarium volume in liters from the submitted dimensions. | Must | UC-03 | Implemented |
| FR-08 | Display the user's aquariums, dimensions, volume, water type, stocked fish, maintenance tasks, and stored weather alerts. | Must | UC-04 | Implemented |
| FR-09 | Allow a user to delete an aquarium belonging to that account. | Must | UC-05 | Implemented |
| FR-10 | Simulate adding a species and quantity to the user's aquarium without saving the change. | Must | UC-06 | Partial — tank ownership not checked by Evaluate endpoint |
| FR-11 | Check whether the requested quantity exceeds the aquarium's remaining biological capacity. | Must | UC-06/07 | Implemented |
| FR-12 | Check configured aggression and temperature conflicts with fish already in the aquarium. | Must | UC-06/07 | Implemented |
| FR-13 | Report store availability, available quantity, and unit price when returned by inventory data. | Should | UC-06/07 | Implemented |
| FR-14 | Confirm a compatible addition, record the fish, and reduce the corresponding store stock. | Must | UC-07 | Partial — tank ownership not checked by Evaluate endpoint |
| FR-15 | Remove a stocked-fish entry from the user's aquarium and recalculate its maintenance schedule. | Must | UC-08 | Partial — ownership not checked by RemoveStock endpoint |
| FR-16 | Allow a user to confirm completion of an active maintenance task. | Must | UC-09 | Implemented |
| FR-17 | Mark the task complete and create the next task using the current aquarium-load scheduling rules. | Must | UC-09 | Implemented |

## 3. AI assistance and monitoring

| ID | The system shall… | Priority | Use case | Status |
|---|---|---|---|---|
| FR-18 | Accept an authenticated fish-care question as text, with an optional image. | Should | UC-10 | Implemented |
| FR-19 | Send the question/image and relevant aquarium/store context to the configured Gemini service. | Should | UC-10 | Implemented |
| FR-20 | Display the AI response or a controlled error when no usable response is returned. | Should | UC-10 | Implemented |
| FR-21 | Periodically retrieve Open-Meteo forecast temperatures and compare them with stocked species' temperature ranges. | Should | UC-17 | Implemented |
| FR-22 | Update aquarium weather-alert information and send an FCM notification when a device token is available. | Should | UC-17 | Implemented |
| FR-23 | Check for due maintenance tasks and send FCM reminders when a registered device token is available. | Should | UC-18 | Implemented |

## 4. Loyalty and cashier workflow

| ID | The system shall… | Priority | Use case | Status |
|---|---|---|---|---|
| FR-24 | Display the user's points, stamps, lifetime points, tier, earning rate, and active vouchers. | Must | UC-11 | Implemented |
| FR-25 | Generate a signed, short-lived QR token for the user's loyalty account. | Must | UC-12 | Implemented |
| FR-26 | Allow an authorized cashier to submit a scanned customer token and invoice amount. | Must | UC-13 | Partial — separate cashier role not enforced |
| FR-27 | Reject missing, invalid, expired, or non-loyalty QR tokens. | Must | UC-13 | Implemented |
| FR-28 | Calculate and award points under the configured policy and record the transaction. | Must | UC-13 | Implemented |
| FR-29 | Update stamps for eligible invoices and issue a stamp reward at the configured threshold. | Should | UC-13 | Implemented; policy needs validation |
| FR-30 | Allow a user with sufficient points to select and redeem an available reward tier. | Must | UC-14 | Implemented |
| FR-31 | Deduct redeemed points, record the transaction, and create a voucher with its configured expiry. | Must | UC-14 | Implemented |
| FR-32 | Display points history, including date, transaction type, points change, invoice amount, and resulting balance. | Should | UC-16 | Implemented |
| FR-33 | Allow a user to use an unused voucher belonging to that account. | Must | UC-15 | Partial — voucher ownership not checked |

## 5. Store inventory

| ID | The system shall… | Priority | Use case | Status |
|---|---|---|---|---|
| FR-34 | Retrieve and display inventory item names, categories, quantities, and unit prices. | Should | Inventory | Partial — end-to-end navigation not verified |
| FR-35 | Allow an authorized store operator to add an item with category, optional species, quantity, and price. | Should | Inventory | Partial — screen/API exist; access and authorization unconfirmed |
| FR-36 | Allow an authorized store operator to update an item's quantity and unit price. | Should | Inventory | Partial — screen/API exist; access and authorization unconfirmed |

## 6. Verification and known gaps

Requirements are verified through API, UI, database, integration, and authorization tests defined in the STP. A source-code status is not a test result.

| Area | Current gap / required clarification |
|---|---|
| Aquarium ownership | Evaluate and stock-removal operations need ownership checks before they can be considered secure. |
| Voucher ownership | Voucher use must verify that the voucher belongs to the authenticated user. |
| Cashier access | Confirm whether purchase scanning is cashier-only; a separate role was not identified in the reviewed authentication code. |
| Inventory | Confirm dashboard navigation and store-operator access control. |
| Business rules | Validate fish-compatibility rules, points/stamps thresholds, reward tiers, and voucher expiry with a business representative. |
| Registration | Confirm whether the API-only registration endpoint is intended to have a mobile UI in this release. |

The current system must not be described as enforcing authorization or business policies that remain unresolved.