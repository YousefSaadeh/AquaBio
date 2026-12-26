# AquaBio — Use Case Catalog

**Status:** Source-based baseline. The catalog distinguishes implemented workflows from functions that still require end-to-end or business-policy confirmation.

## 1. System boundary

The **AquaBio System** consists of the Flutter mobile application, ASP.NET Core Web API, and Oracle database. Gemini, Open-Meteo, and Firebase Cloud Messaging (FCM) are external services.

## 2. System Use Case Diagram

The diagram represents the 18 use cases listed below. The editable PlantUML source is available at [03-use-case-diagram.puml](03-use-case-diagram.puml).

![AquaBio System Use Case Diagram](03-use-case-diagram.svg)

## 3. Actors

| ID | Actor | Role |
|---|---|---|
| A-01 | Authenticated App User | Customer-facing aquarium and loyalty workflows |
| A-02 | Cashier Workflow User | In-store QR scan and invoice workflow; not a separately enforced role in the reviewed code |
| A-03 | Gemini AI Service | AI response to a submitted question/image |
| A-04 | Open-Meteo Weather Service | Forecast data for background monitoring |
| A-05 | Firebase Cloud Messaging | Push-notification delivery |

## 4. Use cases

| ID | Use case | Primary actor / trigger | Main outcome |
|---|---|---|---|
| UC-01 | Sign in | App User | Credentials are checked and a JWT is issued. |
| UC-02 | View fish catalog | App User | Fish species and available care/stock information are displayed. |
| UC-03 | Create aquarium | App User | Tank details are saved and capacity is calculated. |
| UC-04 | View own aquariums | App User | The user's aquarium records and related information are displayed. |
| UC-05 | Delete aquarium | App User | The user's selected aquarium is deleted. |
| UC-06 | Check fish compatibility | App User | Capacity, aggression, temperature, and stock availability are evaluated without saving when simulation is selected. |
| UC-07 | Add fish to aquarium | App User | Compatible fish are recorded and store stock is reduced. |
| UC-08 | Remove fish from aquarium | App User | A stocked-fish entry is removed and maintenance scheduling is recalculated. |
| UC-09 | Complete maintenance task | App User | The task is completed and the next task is scheduled. |
| UC-10 | Ask AI Doctor | App User; Gemini supports | The question and optional image are sent for an AI response. |
| UC-11 | View loyalty information | App User | Points, stamps, tier, earning rate, and vouchers are displayed. |
| UC-12 | Generate customer QR token | App User | A signed, short-lived loyalty token is generated. |
| UC-13 | Record purchase using customer QR | Cashier Workflow User | A valid token/invoice is processed and the customer's loyalty record is updated. |
| UC-14 | Redeem loyalty points | App User | Points are deducted and a reward voucher is issued. |
| UC-15 | Use a voucher | App User | An unused voucher is marked as used. |
| UC-16 | View points history | App User | Loyalty transactions and resulting balances are displayed. |
| UC-17 | Receive weather alerts | Scheduled backend process; Open-Meteo/FCM | Forecasts are checked against fish temperature limits and alerts are sent when appropriate. |
| UC-18 | Receive maintenance reminders | Scheduled backend process; FCM | Due maintenance tasks trigger reminders for users with registered device tokens. |

## 5. Partially verified capabilities and exclusions

| Capability | Source evidence | Current treatment |
|---|---|---|
| New-user registration | API endpoint exists; a complete Flutter registration journey was not verified. | API capability only; mobile flow unconfirmed. |
| Inventory management | API endpoints and a Flutter screen exist; dashboard navigation was not verified. | Partially integrated; entry point and store-operator access need confirmation. |
| Cashier authorization | Scanner workflow exists; separate cashier role was not identified. | Business persona only; do not claim role enforcement. |
| Administrator workflow | No dedicated flow was verified. | Excluded from this baseline. |

The reviewed baseline does not establish online payments, delivery tracking, physical aquarium sensors, a complete administrator portal, or enforced customer/cashier role separation.

## 6. Source references

Reviewed evidence includes Flutter screens for login, dashboard, aquariums, AI Doctor, customer QR, cashier scanner, and inventory; API controllers for authentication, aquarium operations, vouchers, and AI Doctor; the weather/notification services; and the Oracle tables USERS, TANKS, TANK_STOCKING, FISH_SPECIES, MAINTENANCE_LOGS, INVENTORY, LOYALTYVOUCHERS, and LOYALTY_POINTS_HISTORY.

Use-case IDs are referenced by FRs in the Functional Requirements file and by related test cases in the STP. Keep these IDs consistent when changes are made.