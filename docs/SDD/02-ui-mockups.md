# UI Mockups — AquaBio

**Document:** System Design Description (SDD)  
**Status:** Working draft — repository-based low-fidelity interface mockups  
**Reference implementation:** Flutter / Dart, Material 3, Arabic right-to-left layout

## 1. Purpose and Design Basis

These mockups document the main screens and user-facing workflows identified in the current Flutter source code. They are structural representations of the implemented interface, not screenshots and not a proposal to introduce a new design system. The existing application configures an Arabic right-to-left direction and a blue Material 3 color scheme.

Sample balances, dates, tank volumes, stock quantities, and conversation messages shown in the wireframes are illustrative placeholders used to communicate layout. They are not live database values.

## 2. Primary Customer Screens

### 2.1 Login Screen

![AquaBio login screen mockup](assets/login-screen.svg)

The login page accepts a phone number and password and provides the **دخول** action. The current Flutter login flow sends the credentials to the API and stores the returned JWT after a successful response.

### 2.2 Dashboard — Loyalty and Rewards

![AquaBio loyalty dashboard mockup](assets/dashboard-loyalty.svg)

The dashboard is the main landing area. Its app bar provides shortcuts to the customer's digital QR card and the cashier QR-scanning workflow. The bottom navigation contains three sections: **نقاطي والعروض**, **طبيب AI**, and **أحواضي**. The loyalty section displays the points balance and VIP tier, progress toward a reward milestone, visit stamps, reward tiers, and active vouchers.

### 2.3 My Aquariums

![AquaBio aquariums screen mockup](assets/aquariums-screen.svg)

The aquarium list presents the tank name and biological load, fish currently stocked, maintenance schedule, and any weather alert. The user can open the tank details, complete a maintenance task, remove stocked fish, run a compatibility check, add fish, delete a tank, or open the add-tank form.

### 2.4 Add Aquarium Form

![AquaBio add aquarium form mockup](assets/add-tank-form.svg)

The add-tank bottom sheet contains a tank name, water type, and length, width, and height fields. The user submits the dimensions to calculate volume and save the aquarium.

### 2.5 Fish Compatibility and Stocking Form

![AquaBio fish compatibility form mockup](assets/fish-evaluation-form.svg)

The fish-selection bottom sheet lets the user select a species and quantity. It offers two distinct actions: **محاكاة التوافق** to evaluate without changing stocking, and **تأكيد وإضافة** to perform the stocking operation after the checks.

### 2.6 AI Doctor

![AquaBio AI Doctor screen mockup](assets/ai-doctor-screen.svg)

The AI Doctor screen provides a conversation area, an image-attachment action, a text field, and a send action. The current client sends a question and an optional image to the authenticated API endpoint.

## 3. Loyalty and Store Workflow Screens

### 3.1 Customer Digital QR Card

![AquaBio customer QR card mockup](assets/customer-qr-screen.svg)

The QR card displays a token for the cashier to scan, the remaining validity time, and a **توليد رمز جديد** action. The API issues a short-lived QR token; the client displays the countdown and treats the code as expired when its validity period ends.

### 3.2 Cashier QR Scanner

![AquaBio cashier scanner mockup](assets/cashier-scanner-screen.svg)

The cashier workflow uses the device camera to scan the customer's QR token, accepts the invoice amount in Jordanian dinars, and submits the transaction to record loyalty points. A success or error message is displayed after the operation.

## 4. Supplementary Screen Present in Source Code

### 4.1 Store Inventory Management

![AquaBio inventory screen mockup](assets/inventory-screen.svg)

The repository contains a separate inventory screen with item rows, category, price, quantity, edit actions, and an **صنف جديد** action. However, its entry point from the main dashboard navigation was not verified in the reviewed code. It is therefore documented as a supplementary implemented screen, not as a confirmed primary navigation destination.

## 5. Screen Navigation Summary

| Origin | User action | Destination / result |
|---|---|---|
| Login | Successful sign-in | Dashboard |
| Dashboard | Select **نقاطي والعروض** | Loyalty and rewards |
| Dashboard | Select **طبيب AI** | AI Doctor |
| Dashboard | Select **أحواضي** | My Aquariums |
| Dashboard app bar | Select customer QR icon | Customer Digital QR Card |
| Dashboard app bar | Select point-of-sale icon | Cashier QR Scanner |
| My Aquariums | Tap add button | Add Aquarium Form |
| My Aquariums | Tap compatibility / add fish | Fish Compatibility and Stocking Form |

## 6. Accuracy and Implementation Notes

- These mockups document screens and controls found in the repository; they do not certify that every backend operation has been tested end-to-end.
- The cashier scanner screen exists, but separate cashier authorization roles were not established by the reviewed API code.
- Inventory management exists as a Flutter screen and API capability, but its route from the dashboard was not confirmed.
- The numeric and textual data displayed in the drawings are placeholders. Actual values are loaded from the application and database.
- The mockups do not introduce additional registration, administrator, or settings screens that were not verified in the current Flutter interface.

## 7. Source Files Reviewed

- `aquabio_app/lib/main.dart`
- `aquabio_app/lib/screens/login_screen.dart`
- `aquabio_app/lib/screens/dashboard_screen.dart`
- `aquabio_app/lib/screens/tanks_screen.dart`
- `aquabio_app/lib/screens/ai_doctor_screen.dart`
- `aquabio_app/lib/screens/customer_qr_screen.dart`
- `aquabio_app/lib/screens/seller_scanner_screen.dart`
- `aquabio_app/lib/screens/seller_inventory_screen.dart`

---

**Academic integrity note:** This is a source-based working draft. Review each screen against the running app, correct any differences, and make sure the team can explain the interface elements and navigation during the project discussion.
