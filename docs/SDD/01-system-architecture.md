# System Architecture — AquaBio

**Document:** System Design Description (SDD)  
**Status:** Working draft — based on the current repository implementation  
**Repository:** `YousefSaadeh/AquaBio`

## 1. Purpose

This document describes the current high-level architecture of AquaBio: its Flutter client, ASP.NET Core Web API, Oracle database, and external services. The diagram reflects the implementation visible in the repository. It does not imply that planned or unverified features are already complete.

## 2. Architecture Overview

AquaBio follows a **client–server, layered architecture**. The Flutter application presents the user interface and sends REST requests to one ASP.NET Core Web API. The API handles authentication and business operations, accesses Oracle Database, and communicates with external services. A hosted background service performs scheduled monitoring without requiring the user to open the application.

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

## 3. Main Components

| Component | Technology | Responsibility |
|---|---|---|
| Client application | Flutter / Dart | Displays the user interface and handles aquarium, fish, AI, loyalty, and QR-related workflows. |
| Authentication service | ASP.NET Core `AuthController` | Registers users, verifies passwords, stores the FCM token received at login, and issues JWTs. |
| REST API | ASP.NET Core Web API (.NET 8) | Exposes the application endpoints and enforces JWT authentication/authorization middleware for protected endpoints. |
| Relational database | Oracle Database 21c XE | Stores users, aquariums, fish species, stocking, inventory, maintenance, vouchers, and loyalty history. |
| AI integration | Google Gemini API | Receives the user's question and optional image, together with selected aquarium, voucher, and inventory context retrieved by the API. |
| Weather integration | Open-Meteo API | Supplies daily minimum and maximum temperature forecast values used by the monitoring service. |
| Push notifications | Firebase Cloud Messaging (FCM) | Delivers weather alerts and maintenance reminders to registered devices. |
| Background processing | .NET hosted `WeatherMonitoringService` | Runs an initial check when the server starts, then repeats weather and maintenance checks every 24 hours. |

## 4. Important Interaction Flows

### 4.1 Authentication

1. The user enters a phone number and password in the Flutter application.
2. The application requests notification permission and attempts to obtain an FCM device token.
3. Flutter sends the credentials and the optional FCM token to `POST /api/Auth/login`.
4. The API verifies the password against the stored BCrypt hash. If login succeeds, it stores the provided FCM token (when present) and returns a signed JWT.
5. Flutter saves the JWT using Flutter Secure Storage and sends it as a Bearer token when calling protected API endpoints.

The repository also contains a registration endpoint, `POST /api/Auth/register`. The presence of that endpoint does not by itself confirm that a registration screen is available in the Flutter user interface.

### 4.2 Aquarium and Loyalty Operations

The Flutter client sends REST requests to the API. The relevant controllers execute application logic and read or update Oracle data. Examples include retrieving the user's aquariums, evaluating whether fish can be added, recording stocking changes, completing maintenance tasks, and handling points or vouchers.

The current code uses customer and cashier-related screens/workflows, but the architecture does not establish separate authenticated customer and cashier roles. Those workflows should not be represented as role-enforced security boundaries unless role-based authorization is implemented and verified.

### 4.3 AI Doctor

1. The authenticated Flutter client sends a question and, optionally, a Base64-encoded image to `POST /api/AiDoctor/ask`.
2. The API retrieves relevant aquarium, active voucher, and available inventory information from Oracle.
3. The API sends the prompt, retrieved context, and optional image to the Gemini API.
4. The API returns the generated text answer to Flutter.

### 4.4 Scheduled Monitoring and Notifications

1. When the API host starts, `WeatherMonitoringService` performs an initial weather-alert check and maintenance-reminder check.
2. It obtains daily forecast minimum and maximum temperatures from Open-Meteo and compares them with the temperature limits of fish stocked in aquariums.
3. It reads due, incomplete maintenance tasks from Oracle.
4. It updates the relevant aquarium weather-alert field and asks `NotificationService` to send alerts or reminders when a device FCM token is available.
5. The service repeats these checks every 24 hours while the API host is running.

## 5. Data and Integration Boundaries

- **Flutter ↔ Web API:** REST over HTTP(S), JSON request/response bodies, and JWT Bearer authentication for protected endpoints.
- **Web API ↔ Oracle:** Oracle Managed Data Access for .NET, using Oracle SQL commands.
- **Web API ↔ Gemini:** HTTPS request containing the question, optional image, and context assembled by the API.
- **Background service ↔ Open-Meteo:** HTTPS forecast request for configured coordinates.
- **Web API ↔ FCM:** Firebase Admin SDK sends push notifications using device tokens stored for users.
- **Flutter ↔ FCM:** Firebase client SDK initializes messaging and obtains the device token after notification permission is requested.

## 6. Deployment and Environment Notes

The repository currently contains development API base URLs in `aquabio_app/lib/api_config.dart`: web uses `http://localhost:5172/api`, Android emulator uses `http://10.0.2.2:5172/api`, and other native platforms use `https://localhost:7216/api`. These are local-development settings, not production hosting details.

The API initializes Firebase Admin using a local service-account file and reads JWT/Gemini configuration from application configuration. Actual credentials and production hosting details are environment-specific and are intentionally not included in this architecture document.

## 7. Architecture Constraints and Verification Notes

1. The API is currently a single ASP.NET Core application; the repository does not show a microservices deployment.
2. Several controllers access Oracle directly. A separate repository or ORM-based persistence layer is not established by the reviewed code.
3. The background monitoring service runs inside the API host. It is not a separate deployed worker in the current implementation.
4. JWT middleware is configured, but the presence of authenticated endpoints does not establish cashier-specific or administrator-specific roles.
5. The local API URLs and current CORS configuration are development settings and must be reviewed before production deployment.
6. The diagram describes the code currently visible in the repository. Any changes made after this review should be reflected in the final SDD.

## 8. Source Files Reviewed

- `aquabio_app/lib/main.dart`
- `aquabio_app/lib/api_config.dart`
- `aquabio_app/lib/services/auth_service.dart`
- `aquabio_app/lib/screens/tanks_screen.dart`
- `aquabio_app/lib/screens/ai_doctor_screen.dart`
- `AquaBio.Api/AquaBio.Api/Program.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/AuthController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/AiDoctorController.cs`
- `AquaBio.Api/AquaBio.Api/Services/WeatherMonitoringService.cs`
- `AquaBio.Api/AquaBio.Api/Services/NotificationService.cs`
- `AquaBio.Api/AquaBio.Api/AquaBio.Api.csproj`

---

**Academic integrity note:** This is a repository-based working draft. Before submission, the student team should review the diagram against the running system, adjust wording to match the work they personally completed, and be prepared to explain every component and arrow.
