# AquaBio — SRS Working Notes
## 1. Stakeholders and Actors

**Status:** Initial analysis based on the current repository. This is a working baseline for review, not a final submission-ready SRS.

### 1.1 System context

AquaBio is a mobile application supported by an ASP.NET Core Web API and an Oracle database. Its current functionality combines aquarium management and fish-care support with store inventory and customer-loyalty workflows.

### 1.2 Stakeholders

| Stakeholder | Interest / concern |
|---|---|
| Aquarium owner / customer | Manage personal aquariums, monitor stocking and maintenance, receive relevant alerts, and use fish-care assistance. |
| Store owner / manager | Maintain product information and stock, and operate customer-loyalty services. |
| Store cashier | Record eligible purchases by scanning a customer's QR token and entering the invoice amount. |
| Development and maintenance team | Maintain the mobile application, API, database integration, and external-service integrations. |

### 1.3 Actors for the use-case model

| Actor | Type | Main interactions |
|---|---|---|
| Aquarium Customer | Human | Sign in, view and manage aquariums, inspect fish catalog and stocking information, complete maintenance tasks, consult the AI assistant, view loyalty information, and generate a customer QR token. |
| Store Cashier | Human | Sign in, scan a customer's QR token, enter the invoice amount, and submit the transaction to award loyalty points and stamps when eligible. |
| Gemini AI Service | External system | Receive a user's question and optional image through the API and return an AI-generated response. |
| Open-Meteo Weather Service | External system | Provide forecast data used by the backend weather-monitoring service. |
| Firebase Cloud Messaging (FCM) | External system | Deliver push notifications to registered devices. |

### 1.4 System-boundary notes

- The Flutter application, ASP.NET Core API, and Oracle database are internal parts of the AquaBio solution. Oracle Database is therefore not modeled as an external actor.
- Gemini, Open-Meteo, and FCM are external services that interact with backend components.
- The customer and cashier are separate **functional roles** in the business workflows. However, the reviewed authentication code uses the same USERS account model and JWT identity claims; no explicit role claim or role-based authorization policy was identified. The SRS must not claim that role separation is currently enforced.
- The backend contains inventory endpoints and a seller-inventory screen exists in the Flutter source. The reviewed dashboard navigation did not show that screen being connected to the main user flow. Treat inventory-management UI integration as requiring verification before describing it as a fully accessible end-to-end workflow.
- The backend contains a registration endpoint, while the reviewed Flutter entry flow starts at the login screen. A user-facing registration flow in the mobile app has not yet been verified.
- No dedicated administrator actor or administrator workflow has been established from the reviewed source. Do not add one to the use-case diagram without further evidence.

### 1.5 Repository evidence reviewed

- Flutter screens: `login_screen.dart`, `dashboard_screen.dart`, `tanks_screen.dart`, `customer_qr_screen.dart`, `seller_scanner_screen.dart`, `seller_inventory_screen.dart`, and `ai_doctor_screen.dart`.
- Backend controllers: `AuthController.cs`, `AquaBioController.cs`, `VoucherController.cs`, `AiDoctorController.cs`, and `NotificationController.cs`.
- Background integration: `WeatherMonitoringService.cs`.
- Authentication setup: `Program.cs`.

### 1.6 Open verification items

1. Confirm whether customer and cashier accounts are intended to be different account types, or whether one account may perform both workflows.
2. Confirm whether seller inventory management should be accessible from the main Flutter navigation.
3. Confirm whether registration is intentionally API-only or whether a Flutter registration screen is planned.
4. Confirm whether administrators or store managers have any additional workflows not represented in the reviewed source.

These items must be resolved before finalizing actor permissions and the system use-case diagram.
