# Class Diagram — AquaBio

**Document:** System Design Description (SDD)  
**Status:** Working draft — derived from classes found in the current repository  
**Scope:** Flutter client classes and ASP.NET Core API classes

## 1. Purpose and Modeling Scope

This class diagram describes the principal object-oriented classes currently present in the AquaBio source code. It is divided into two views so that the Flutter client and the ASP.NET Core API can be read independently.

The diagrams show:
- UI screens, state providers, and the authentication service in Flutter.
- API controllers, request/response DTOs, and background/notification services in ASP.NET Core.
- Inheritance, composition, and the main dependencies visible in the source.

**Important distinction:** This is a code-level class diagram, not a database ER diagram. The current API controllers use Oracle SQL commands directly; the reviewed source does not define a separate C# entity/repository class for each Oracle table. The Oracle tables and their primary/foreign-key relationships will be documented separately in the ER diagram.

## 2. Flutter Client Class Diagram

The client uses Flutter widgets for the screens, Provider/ChangeNotifier classes for selected shared state, and an authentication service for login and token handling.

```mermaid
classDiagram
direction LR

class StatelessWidget
class StatefulWidget
class ChangeNotifier

class AquaBioApp {
  +build(context) Widget
}

class LoginScreen {
  +createState() State
}

class DashboardScreen {
  +phoneNumber: String
  +createState() State
}

class TanksScreen {
  +phoneNumber: String
  +createState() State
}

class AiDoctorScreen {
  +createState() State
}

class CustomerQrScreen {
  +createState() State
}

class SellerScannerScreen {
  +createState() State
}

class SellerInventoryScreen {
  +createState() State
}

class AuthProvider {
  -_authService: AuthService
  -_isLoading: bool
  +isLoading: bool
  +login(phone, password) Future~bool~
}

class LoyaltyProvider {
  -_storage: FlutterSecureStorage
  -_isLoading: bool
  -_qrToken: String
  -_expiresInSeconds: int
  -_errorMessage: String
  -_successMessage: String
  +fetchCustomerQrToken() Future~bool~
  +submitScannedQr(scannedToken, amount) Future~bool~
  +redeemPoints(tierId) Future~bool~
  +useVoucher(voucherId) Future~bool~
  +clearMessages() void
}

class AuthService {
  -_storage: FlutterSecureStorage
  +baseUrl: String
  +login(phoneNumber, password) Future~bool~
  +getToken() Future~String~
  +logout() Future~void~
}

class ApiConfig {
  +baseUrl: String$
}

AquaBioApp --|> StatelessWidget
LoginScreen --|> StatefulWidget
DashboardScreen --|> StatefulWidget
TanksScreen --|> StatefulWidget
AiDoctorScreen --|> StatefulWidget
CustomerQrScreen --|> StatefulWidget
SellerScannerScreen --|> StatefulWidget
SellerInventoryScreen --|> StatefulWidget
AuthProvider --|> ChangeNotifier
LoyaltyProvider --|> ChangeNotifier

AquaBioApp ..> AuthProvider : provides
AquaBioApp ..> LoyaltyProvider : provides
LoginScreen ..> AuthProvider : submits credentials
AuthProvider --> AuthService : delegates login
LoginScreen ..> DashboardScreen : opens after login
DashboardScreen ..> LoyaltyProvider : loyalty state
DashboardScreen ..> AiDoctorScreen : dashboard tab
DashboardScreen ..> TanksScreen : dashboard tab
DashboardScreen ..> CustomerQrScreen : opens customer QR
DashboardScreen ..> SellerScannerScreen : opens scanner
CustomerQrScreen ..> LoyaltyProvider : generates QR
SellerScannerScreen ..> LoyaltyProvider : submits scanned QR
TanksScreen ..> ApiConfig : API base URL
LoyaltyProvider ..> ApiConfig : API base URL
SellerInventoryScreen ..> ApiConfig : API base URL
```

### 2.1 Client Class Responsibilities

| Class | Responsibility |
|---|---|
| `AquaBioApp` | Configures the Flutter application, Arabic right-to-left layout, theme, Firebase initialization, and providers. |
| `LoginScreen` | Collects the phone number and password and navigates to the dashboard after successful authentication. |
| `DashboardScreen` | Hosts loyalty, AI Doctor, and aquarium tabs; provides shortcuts to customer QR and cashier scanning. |
| `TanksScreen` | Displays aquariums and supports tank creation, fish compatibility/stocking, and maintenance actions. |
| `AiDoctorScreen` | Sends the user's text question and optional image to the AI API endpoint. |
| `CustomerQrScreen` | Requests and displays the customer's temporary QR token. |
| `SellerScannerScreen` | Scans a customer QR token and submits the invoice amount through the loyalty provider. |
| `SellerInventoryScreen` | Displays and edits store inventory through API calls. Its entry point from the dashboard was not verified. |
| `AuthProvider` | Exposes login loading state and delegates authentication to `AuthService`. |
| `LoyaltyProvider` | Holds QR and operation status values and performs QR, redemption, and voucher API calls. |
| `AuthService` | Requests the FCM device token when permitted, sends login credentials, stores the returned JWT, and provides token/logout methods. |
| `ApiConfig` | Provides a platform-specific API base URL for client modules that use this shared configuration. |

### 2.2 Client Design Notes

- `AuthProvider` and `LoyaltyProvider` use Flutter's `ChangeNotifier` and are registered through `MultiProvider` in `main.dart`.
- `LoginScreen` uses `AuthProvider`, which delegates login to `AuthService`.
- QR generation, QR scanning submission, points redemption, and voucher usage are grouped in `LoyaltyProvider`.
- Some screens, including the AI Doctor, aquarium, and inventory screens, make HTTP requests directly rather than using a single shared API service abstraction.
- The AI Doctor screen has its own API base URL getter in its current source rather than using `ApiConfig`.
- The cashier scanner and inventory screen are UI workflows; their presence does not establish separate role-based authorization.

## 3. ASP.NET Core API Class Diagram

The backend is organized around controllers and supporting services. Request DTOs represent the input accepted by selected endpoints, while tank-related DTOs represent structured data returned by the aquarium endpoints.

```mermaid
classDiagram
direction LR

class ControllerBase
class BackgroundService

class AuthController {
  -_config: IConfiguration
  -_connString: string
  +Register(request) IActionResult
  +Login(request) Task~IActionResult~
  -GenerateJwtToken(userId, phoneNumber, loyaltyPoints) string
}

class AquaBioController {
  -_connString: string
  +GetFishCatalog() Task~IActionResult~
  +CreateTank(req) Task~IActionResult~
  +GetMyTanks() Task~IActionResult~
  +DeleteTank(tankId) Task~IActionResult~
  +RemoveStock(stockId) Task~IActionResult~
  +EvaluateAndAddFish(req) Task~IActionResult~
  +CompleteMaintenanceTask(logId) Task~IActionResult~
  +GetAllInventory() Task~IActionResult~
  +UpdateInventoryItem(itemId, req) Task~IActionResult~
  +AddInventoryItem(req) Task~IActionResult~
}

class VoucherController {
  -_config: IConfiguration
  -_connectionString: string
  -_notificationService: NotificationService
  +GetLoyaltyData(phoneNumber) Task~IActionResult~
  +GenerateCustomerQrToken() IActionResult
  +ScanQrAndAddPoints(request) Task~IActionResult~
  +RedeemPoints(request) Task~IActionResult~
  +UseVoucher(voucherId) Task~IActionResult~
  +GetPointsHistory() Task~IActionResult~
}

class AiDoctorController {
  -_connectionString: string
  -_geminiApiKey: string
  -_httpClient: HttpClient
  +AskDoctor(request) Task~IActionResult~
  -GetUserAndStoreContextSafely(phone) Task
  -BuildGeminiRequest(prompt, message, image) string
}

class NotificationController {
  -_notificationService: NotificationService
  +TestSend(request) Task~IActionResult~
}

class NotificationService {
  +SendNotificationAsync(token, title, body) Task~bool~
}

class WeatherMonitoringService {
  -_logger: ILogger
  -_connString: string
  -_httpClient: HttpClient
  -_notificationService: NotificationService
  +ExecuteAsync(token) Task
  -ProcessWeatherAlertsAsync() Task
  -ProcessMaintenanceRemindersAsync() Task
  -UpdateTankAlertAsync(conn, tankId, message) Task
}

AuthController --|> ControllerBase
AquaBioController --|> ControllerBase
VoucherController --|> ControllerBase
AiDoctorController --|> ControllerBase
NotificationController --|> ControllerBase
WeatherMonitoringService --|> BackgroundService

class LoginRequest {
  +PhoneNumber: string
  +Password: string
  +FcmToken: string
}

class RegisterRequest {
  +FullName: string
  +PhoneNumber: string
  +Password: string
}

class CreateTankRequest {
  +TankName: string
  +LengthCm: decimal
  +WidthCm: decimal
  +HeightCm: decimal
  +WaterType: string
}

class EvaluateStockRequest {
  +TankId: int
  +SpeciesId: int
  +Quantity: int
  +SimulateOnly: bool
}

class TankDetailDto {
  +TankId: int
  +TankName: string
  +LengthCm: decimal
  +WidthCm: decimal
  +HeightCm: decimal
  +VolumeLiters: decimal
  +WaterType: string
  +WeatherAlert: string
  +CurrentLoadLiters: decimal
}

class StockedFishDto {
  +StockId: int
  +SpeciesId: int
  +CommonName: string
  +Quantity: int
  +LitersPerFish: decimal
  +AggressionLevel: int
}

class MaintenanceLogDto {
  +LogId: int
  +TankId: int
  +TaskType: string
  +AlertMessage: string
  +DueDate: string
  +IsOverdue: bool
}

class UpdateInventoryRequest {
  +StockQuantity: int
  +UnitPrice: decimal
}

class CreateInventoryRequest {
  +SpeciesId: int
  +ItemName: string
  +Category: string
  +StockQuantity: int
  +UnitPrice: decimal
}

class ScanQrRequest {
  +QrToken: string
  +Amount: decimal
}

class RedeemTierRequest {
  +TierId: int
}

class AiRequest {
  +Message: string
  +Base64Image: string
}

class NotificationRequest {
  +Token: string
  +Title: string
  +Body: string
}

AuthController ..> LoginRequest : accepts
AuthController ..> RegisterRequest : accepts
AquaBioController ..> CreateTankRequest : accepts
AquaBioController ..> EvaluateStockRequest : accepts
AquaBioController ..> UpdateInventoryRequest : accepts
AquaBioController ..> CreateInventoryRequest : accepts
AquaBioController ..> TankDetailDto : returns
TankDetailDto *-- StockedFishDto : contains
TankDetailDto *-- MaintenanceLogDto : contains
VoucherController ..> ScanQrRequest : accepts
VoucherController ..> RedeemTierRequest : accepts
VoucherController --> NotificationService : uses
AiDoctorController ..> AiRequest : accepts
NotificationController ..> NotificationRequest : accepts
NotificationController --> NotificationService : uses
WeatherMonitoringService --> NotificationService : sends alerts
```

### 3.1 Backend Class Responsibilities

| Class | Responsibility |
|---|---|
| `AuthController` | Handles registration and login, verifies passwords, stores an optional FCM token, and generates JWT tokens. |
| `AquaBioController` | Provides aquarium, fish catalog, fish stocking, maintenance, and inventory endpoints. |
| `VoucherController` | Manages loyalty data, QR token generation/scanning, points redemption, voucher usage, and points history. |
| `AiDoctorController` | Retrieves relevant user/store context and forwards text or image requests to Gemini. |
| `NotificationController` | Exposes a test-send endpoint that delegates message delivery to `NotificationService`. |
| `NotificationService` | Sends push messages through Firebase Admin / FCM. |
| `WeatherMonitoringService` | A hosted background service that runs scheduled weather checks and maintenance reminders. |
| Request DTOs | Carry client input into API operations. |
| `TankDetailDto`, `StockedFishDto`, `MaintenanceLogDto` | Structure aquarium data returned by the API. |

## 4. DTO Composition

The most meaningful object composition in the reviewed API models is the aquarium response:

- One `TankDetailDto` contains a collection of `StockedFishDto` objects.
- One `TankDetailDto` contains a collection of `MaintenanceLogDto` objects.

The request classes are input contracts. For example, `CreateTankRequest` carries tank dimensions and water type, while `EvaluateStockRequest` carries the selected tank, fish species, quantity, and the simulation-only flag.

## 5. Declared but Currently Unconnected Model

The source file `AquaModels.cs` also declares `FishSpeciesDto` with the fish species identifier, name, liters per fish, aggression level, and minimum/maximum temperature. A reference to this DTO was not found in the reviewed `AquaBioController` implementation, which currently builds the fish catalog response from query results. It is therefore not connected to the main class relationships above.

## 6. Design Observations and Boundaries

1. **Controller-to-database coupling:** The API controllers open Oracle connections and issue SQL commands directly. The reviewed implementation does not contain a separate repository or ORM entity layer.
2. **Partial client abstraction:** Authentication and loyalty have dedicated client classes, while several screens still issue HTTP requests directly.
3. **Screen vs. authorization roles:** The cashier screen is a UI class. It must not be interpreted as proof of a cashier role enforced by the API.
4. **Class diagram vs. ER diagram:** DTO composition describes how the API structures data in memory. The ER diagram will separately describe persisted Oracle tables, primary keys, and foreign keys.
5. **External frameworks:** Framework base classes such as `ControllerBase`, `StatefulWidget`, `ChangeNotifier`, and `BackgroundService` are shown only to clarify inheritance; their internal implementation is outside this system diagram.

## 7. Source Files Reviewed

### Flutter
- `aquabio_app/lib/main.dart`
- `aquabio_app/lib/api_config.dart`
- `aquabio_app/lib/providers/auth_provider.dart`
- `aquabio_app/lib/providers/loyalty_provider.dart`
- `aquabio_app/lib/services/auth_service.dart`
- `aquabio_app/lib/screens/login_screen.dart`
- `aquabio_app/lib/screens/dashboard_screen.dart`
- `aquabio_app/lib/screens/tanks_screen.dart`
- `aquabio_app/lib/screens/ai_doctor_screen.dart`
- `aquabio_app/lib/screens/customer_qr_screen.dart`
- `aquabio_app/lib/screens/seller_scanner_screen.dart`
- `aquabio_app/lib/screens/seller_inventory_screen.dart`

### ASP.NET Core API
- `AquaBio.Api/AquaBio.Api/Controllers/AuthController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/AquaBioController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/VoucherController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/AiDoctorController.cs`
- `AquaBio.Api/AquaBio.Api/Controllers/NotificationController.cs`
- `AquaBio.Api/AquaBio.Api/Models/AquaModels.cs`
- `AquaBio.Api/AquaBio.Api/Services/NotificationService.cs`
- `AquaBio.Api/AquaBio.Api/Services/WeatherMonitoringService.cs`

---

**Academic integrity note:** This is a repository-based working draft. Review the class names and relationships against the current code before submission, and make sure the student team can explain the role of each class and the direction of its dependencies.
