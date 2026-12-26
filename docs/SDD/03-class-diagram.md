# Class Diagram — AquaBio

**Document:** Software Design Description (SDD) · **Scope:** Flutter client and ASP.NET Core API classes

## 1. Purpose

The diagrams summarize important classes and dependencies found in the repository. They are code-level views; Oracle tables and foreign keys are documented separately in the ER diagram.

## 2. Flutter client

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

The client uses Flutter widgets for screens, Provider/ChangeNotifier for selected shared state, AuthService for login/token handling, and Flutter Secure Storage for the JWT. Several feature screens make HTTP requests directly rather than through one shared API abstraction.

## 3. ASP.NET Core API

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

The API uses controllers for authentication, aquarium/fish, voucher/loyalty, and AI operations, with DTOs for selected requests/responses and hosted services for monitoring/notifications. The reviewed controllers access Oracle SQL directly; a distinct repository/entity layer was not identified.

## 4. Design boundaries

- `AuthProvider` delegates login to `AuthService`; `LoyaltyProvider` groups QR, redemption, and voucher operations.
- The dashboard opens loyalty, AI Doctor, and aquarium sections and provides QR workflow shortcuts.
- Inventory and AI screens contain some API configuration/request logic outside a single shared service abstraction.
- DTO composition describes API request/response structure; it does not represent database foreign keys.
- The presence of cashier or inventory screens does not prove that separate business roles are enforced.

**Source baseline:** Flutter app, screens, providers, services, and API controllers/DTOs/services under aquabio_app and AquaBio.Api. The diagram should be updated when classes or dependencies change.