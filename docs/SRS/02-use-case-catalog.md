# AquaBio — Use Case Catalog
## 2. Use Case Identification

**Status:** Working analysis based on the current `main` branch. The catalog distinguishes verified application flows from capabilities whose end-to-end navigation still needs confirmation.

## 2.1 System boundary

For this SRS, **AquaBio System** refers to the Flutter mobile application together with its ASP.NET Core Web API and Oracle database. The database and API are internal components, not actors.

External services that interact with the backend are:
- **Gemini AI Service** — processes aquarium-care questions and optional images.
- **Open-Meteo Weather Service** — supplies the daily forecast used by the automated weather-monitoring process.
- **Firebase Cloud Messaging (FCM)** — delivers push notifications to registered devices.


## 2.1.1 System Use Case Diagram

The diagram below visualizes the 18 use cases in this catalog. The editable PlantUML source is available in [03-use-case-diagram.puml](03-use-case-diagram.puml).

![AquaBio System Use Case Diagram](03-use-case-diagram.svg)

## 2.2 Actors

| Actor ID | Actor | Description |
|---|---|---|
| A-01 | Authenticated App User | A person who has successfully signed in and uses the aquarium and loyalty features. This actor covers the customer-facing workflow. |
| A-02 | Cashier Workflow User | An authenticated app user performing the in-store QR-scanning and invoice-entry workflow. This is a business persona, not a separately enforced security role in the reviewed implementation. |
| A-03 | Gemini AI Service | External AI service that returns a response to the submitted question and optional image. |
| A-04 | Open-Meteo Weather Service | External provider from which the backend retrieves forecast temperatures. |
| A-05 | Firebase Cloud Messaging | External push-notification delivery service. |

**Actor modeling note:** The cashier is shown as a distinct workflow persona to make the business interaction understandable. However, the reviewed JWT generation and authorization setup do not establish separate Customer and Cashier roles. The current implementation must not be described as enforcing role-based access control.

## 2.3 Verified and partially verified use cases

| Use Case ID | Use case | Primary actor / trigger | Expected outcome | Implementation evidence |
|---|---|---|---|---|
| UC-01 | Sign in | App User | The user submits a phone number and password; the API verifies the credentials and returns a JWT used by the app. | Mobile login screen, AuthProvider/AuthService, `POST /api/Auth/login`. |
| UC-02 | View fish catalog | App User | The app displays fish species and relevant care/stock information for selection. | Tanks screen calls `GET /api/Fish`. |
| UC-03 | Create aquarium | App User | The user enters a tank name, dimensions, and water type; the system calculates capacity, stores the tank, and creates an initial maintenance task. | Tanks screen, `POST /api/Tanks`, `SP_CREATE_TANK`. |
| UC-04 | View own aquariums | App User | The user views only the tanks associated with their authenticated account, including dimensions, capacity, stocked fish, active maintenance tasks, and any stored weather alert. | `GET /api/Tanks/MyTanks`, Tanks screen. |
| UC-05 | Delete aquarium | App User | The user deletes one of their own tanks. Related stocking and maintenance records are removed through database cascade relationships. | `DELETE /api/Tanks/{tankId}`. |
| UC-06 | Check fish compatibility | App User | The user selects a tank, fish species, and quantity; the system evaluates capacity, aggression/temperature conflicts, and store availability without committing the stocking change when simulation mode is selected. | Tanks screen calls `POST /api/Evaluate` with `simulateOnly=true`. |
| UC-07 | Add fish to aquarium | App User | After a successful compatibility check, the system confirms availability, adjusts store stock, and records the fish quantity in the selected tank. | Tanks screen calls `POST /api/Evaluate` with `simulateOnly=false`. |
| UC-08 | Remove fish from aquarium | App User | The user removes a stocked-fish entry; the system recalculates the tank's active maintenance schedule. | Tanks screen, `DELETE /api/Stock/{stockId}`. |
| UC-09 | Complete maintenance task | App User | The user confirms completion of a listed maintenance task; the system marks it complete and creates the next scheduled task according to the current tank load. | Tanks screen, `POST /api/Maintenance/{logId}/complete`. |
| UC-10 | Ask AI Doctor | App User; Gemini is supporting actor | The user submits a text question and may attach an image; the backend obtains relevant aquarium/store context and requests an AI response. | AI Doctor screen, `POST /api/AiDoctor/ask`, Gemini integration. |
| UC-11 | View loyalty information | App User | The user views current points, stamps, lifetime points, loyalty tier, earning rate, and active vouchers. | Dashboard, `GET /api/Voucher/{phoneNumber}`. |
| UC-12 | Generate customer QR token | App User | The system creates a signed, short-lived QR token for the user's loyalty account. | Customer QR screen, `GET /api/Voucher/generate-qr`. |
| UC-13 | Record purchase using customer QR | Cashier Workflow User | The cashier scans the customer's QR token and enters the invoice amount; the system validates the token, records the points transaction, updates the customer's balance/stamps, and issues a stamp reward when the configured threshold is reached. | Seller scanner screen, LoyaltyProvider, `POST /api/Voucher/scan-qr`. |
| UC-14 | Redeem loyalty points | App User | The user selects a reward tier; the system deducts the required points, records the transaction, and issues a voucher. | Dashboard/LoyaltyProvider, `POST /api/Voucher/redeem-points`. |
| UC-15 | Use a voucher | App User | The user confirms use of a voucher; the system marks an unused voucher as used. | Dashboard/LoyaltyProvider, `POST /api/Voucher/use-voucher/{voucherId}`. |
| UC-16 | View points history | App User | The user views recorded loyalty-point transactions and resulting balances. | Dashboard, `GET /api/Voucher/history`. |
| UC-17 | Receive weather alerts | Scheduled backend process; Open-Meteo and FCM are external services | The backend obtains a forecast, compares the forecast temperature range with the temperature limits of fish in tanks, updates tank alert information, and sends push notifications where a device token is available. | `WeatherMonitoringService`, Open-Meteo request, FCM notification service. |
| UC-18 | Receive maintenance reminders | Scheduled backend process; FCM is an external service | The backend checks due maintenance tasks and sends push reminders to users with a registered device token. | `WeatherMonitoringService`, maintenance-log query, FCM notification service. |

## 2.4 Capabilities requiring confirmation before inclusion as fully available user flows

| Capability | Evidence found | Documentation treatment |
|---|---|---|
| Register a new account | The backend exposes `POST /api/Auth/register`, but no registration screen or user-facing registration route was verified in the reviewed Flutter flow. | Record as an API capability; do not claim the mobile registration journey is complete. |
| Manage store inventory | Inventory GET/POST/PUT endpoints exist, and a seller-inventory screen exists in source. The reviewed dashboard navigation does not expose that screen. | Mark as partially integrated / navigation to be confirmed. Do not treat it as a verified end-to-end actor journey yet. |
| Separate customer and cashier permissions | Customer QR and cashier scanner workflows exist, but the reviewed authentication implementation does not establish separate roles. | Model separate business workflows only; do not claim enforced role-based authorization. |
| Administrator functions | No dedicated administrator workflow was established from the reviewed files. | Exclude from the current use-case baseline unless additional source evidence is found. |

## 2.5 Scope notes and exclusions

The current verified baseline does not establish implementation of:
- Online payment processing.
- Order delivery or shipment tracking.
- Physical aquarium-device or water-quality sensor control.
- A fully integrated administrator portal.
- Role-based access separation between customer and cashier accounts.

These items must not be presented as implemented functionality in the SRS. They may be discussed as future enhancements only if the project team explicitly chooses to include them as out of scope.

## 2.6 Traceability to source files

- Flutter: `login_screen.dart`, `dashboard_screen.dart`, `tanks_screen.dart`, `customer_qr_screen.dart`, `seller_scanner_screen.dart`, `seller_inventory_screen.dart`, `ai_doctor_screen.dart`.
- Backend: `AuthController.cs`, `AquaBioController.cs`, `VoucherController.cs`, `AiDoctorController.cs`.
- Background services: `WeatherMonitoringService.cs`, `NotificationService.cs`.
- Database: Oracle tables `USERS`, `TANKS`, `TANK_STOCKING`, `FISH_SPECIES`, `MAINTENANCE_LOGS`, `INVENTORY`, `LOYALTYVOUCHERS`, and `LOYALTY_POINTS_HISTORY`.

## 2.7 SRS Review Notes

The system use case diagram is provided above and its PlantUML source is stored alongside this catalog. The team should verify that the final reviewed actors, use-case IDs, and requirements traceability remain consistent before submission. Each requirement should be traceable to one or more use cases and should describe observable system behavior.
