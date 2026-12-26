# System Architecture — AquaBio

**Document:** Software Design Description (SDD) · **Baseline:** Current repository implementation

## 1. Overview

AquaBio uses a client–server architecture: the Flutter/Dart mobile app communicates with an ASP.NET Core Web API (.NET 8), which accesses Oracle Database 21c XE and selected external services. A hosted background service handles scheduled weather and maintenance checks.

## 2. Architecture diagram

```mermaid
flowchart LR
    subgraph CLIENT["Presentation Layer — Flutter Client"]
        APP["AquaBio Flutter App<br/>Login • Aquariums • Fish • AI Doctor<br/>Loyalty • QR Workflows"]
        STORE["Flutter Secure Storage<br/>JWT Token"]
        FSDK["Firebase Core / Messaging SDK<br/>Device FCM Token"]
        APP <--> STORE
        APP <--> FSDK
    end

    subgraph SERVER["Application Layer — ASP.NET Core Web API (.NET 8)"]
        PIPE["ASP.NET Core Request Pipeline<br/>JWT Bearer Authentication<br/>Authorization Middleware"]
        AUTH["AuthController<br/>Register / Login<br/>JWT Issuance"]
        CTRL["API Controllers<br/>Aquariums • Fish • Inventory<br/>Maintenance • Loyalty / Vouchers"]
        AI["AiDoctorController<br/>AI Question / Image Request"]
        BG["WeatherMonitoringService<br/>Hosted BackgroundService<br/>Weather Alerts + Maintenance Reminders"]
        NOTIFY["NotificationService<br/>Firebase Admin SDK"]
    end

    subgraph DATA["Data Layer"]
        DB[("Oracle Database 21c XE<br/>Users • Tanks • Fish Species<br/>Tank Stocking • Inventory<br/>Maintenance Logs • Loyalty Data")]
    end

    subgraph EXTERNAL["External Services"]
        GEMINI["Google Gemini API"]
        WEATHER["Open-Meteo Forecast API"]
        FIREBASE["Firebase Cloud Messaging"]
    end

    APP -->|"REST / JSON requests<br/>Bearer JWT for protected endpoints"| PIPE
    PIPE --> AUTH
    PIPE --> CTRL
    PIPE --> AI
    AUTH -->|"Signed JWT returned after login"| APP
    AUTH -->|"User data / FCM token"| DB
    CTRL <-->|"Oracle SQL operations"| DB
    AI <-->|"Reads user aquarium, voucher<br/>and inventory context"| DB
    AI -->|"Prompt + optional image"| GEMINI
    GEMINI -->|"Generated answer"| AI
    BG -->|"Daily forecast request"| WEATHER
    WEATHER -->|"Minimum / maximum temperature"| BG
    BG <-->|"Reads tanks and due tasks;<br/>updates weather alerts"| DB
    BG -->|"Send alert or reminder"| NOTIFY
    NOTIFY -->|"Push message"| FIREBASE
    FIREBASE -->|"Device notification"| FSDK
    APP -->|"Submits FCM device token during login"| AUTH
```

## 3. Component responsibilities

| Component | Responsibility |
|---|---|
| Flutter client | Screens, user input, navigation, secure JWT storage, and FCM client registration. |
| ASP.NET Core API | Authentication, protected endpoints, application operations, and Oracle access. |
| Oracle Database | User, aquarium, fish, stocking, inventory, maintenance, voucher, and loyalty data. |
| Gemini API | Generates fish-care responses from the submitted question/image and context assembled by the API. |
| Open-Meteo | Supplies forecast temperatures for background monitoring. |
| Firebase Cloud Messaging | Delivers weather and maintenance push notifications. |
| WeatherMonitoringService | Runs monitoring inside the API host and repeats checks every 24 hours. |

## 4. Main request flows

1. **Sign-in:** Flutter submits phone/password and an optional FCM token. The API verifies the BCrypt hash and returns a signed JWT; Flutter stores it securely for protected requests.
2. **Aquarium and loyalty:** Flutter sends REST/JSON requests. API controllers apply application rules and access Oracle records.
3. **AI Doctor:** Flutter submits a question and optional Base64 image. The API retrieves relevant aquarium/store context, calls Gemini, and returns its answer.
4. **Monitoring:** the hosted service checks Open-Meteo forecast values and due maintenance tasks, updates aquarium alerts, and requests FCM notifications when a device token exists.

## 5. Interfaces and deployment notes

| Boundary | Interface |
|---|---|
| Flutter ↔ API | REST/JSON; Bearer JWT for protected operations; HTTP(S) depending on environment. |
| API ↔ Oracle | Oracle Managed Data Access for .NET and SQL commands. |
| API ↔ Gemini | HTTPS request containing the question, optional image, and selected context. |
| Background service ↔ Open-Meteo | HTTPS forecast request. |
| API ↔ FCM | Firebase Admin SDK; device tokens are stored for users. |
| Flutter ↔ FCM | Firebase client SDK and device notification permission. |

The repository contains local-development API addresses (web: localhost:5172; Android emulator: 10.0.2.2:5172; other native platforms: localhost:7216). These are not production hosting details. Firebase credentials and JWT/Gemini secrets must be supplied through protected environment configuration, not included in this document or source control.

## 6. Architecture constraints and open security work

- The API is one ASP.NET Core application; no microservices deployment is shown.
- Several controllers access Oracle directly; a separate repository/ORM layer was not identified.
- The background monitor runs inside the API host, not as a separately deployed worker.
- The cashier scanner workflow exists, but a distinct cashier authorization role was not identified.
- The current CORS policy is AllowAll; production CORS, HTTPS, secrets, and token logging require review.
- Resource-ownership checks remain necessary for fish evaluation/stocking, stocked-fish removal, and voucher use.

## 7. Source baseline

Reviewed files include Flutter main.dart, api_config.dart, auth_service.dart, tanks_screen.dart, and ai_doctor_screen.dart; API Program.cs, AuthController, AiDoctorController, WeatherMonitoringService, NotificationService, and the .NET project file.

**Accuracy note:** This diagram describes repository evidence, not proof that every workflow has passed end-to-end testing. Update it when the implementation changes.