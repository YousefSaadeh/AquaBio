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
| Authenticated App User | Human | Sign in and use the aquarium-management, fish-care, customer QR, and loyalty features. |
| Cashier Workflow User | Human business persona | Scan a customer's QR token and submit invoice information to award loyalty points. This is a workflow persona, not a separately enforced security role in the reviewed implementation. |
| Gemini AI Service | External system | Receive a question and optional image through the API and return an AI-generated response. |
| Open-Meteo Weather Service | External system | Provide forecast data used by the backend weather-monitoring process. |
| Firebase Cloud Messaging (FCM) | External system | Deliver push notifications to registered devices. |

### 1.4 System-boundary and evidence notes

- The Flutter application, ASP.NET Core API, and Oracle database are internal parts of the AquaBio solution. Oracle Database is therefore not modeled as an external actor.
- Gemini, Open-Meteo, and FCM are external services used by backend components.
- The customer and cashier are separate business workflows. However, the reviewed authentication and authorization code does not establish separate Customer and Cashier roles. The SRS must not claim that role-based access control is currently enforced.
- The seller-inventory screen and inventory API endpoints exist in source, but the reviewed dashboard navigation does not expose that screen. Treat its end-to-end availability as requiring verification.
- The backend exposes a registration endpoint, but a user-facing registration flow in the reviewed Flutter journey has not been verified.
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
4. Confirm whether administrators or store managers have additional workflows not represented in the reviewed source.

These items must be resolved before finalizing actor permissions and the system use-case diagram.
