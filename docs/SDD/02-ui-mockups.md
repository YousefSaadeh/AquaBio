# UI Mockups — AquaBio

**Document:** Software Design Description (SDD)  
**Reference:** Flutter/Dart, Material 3, Arabic right-to-left layout

## 1. Purpose

These low-fidelity mockups summarize screens found in the current Flutter source. They are illustrative wireframes, not screenshots. Sample names, balances, dates, tank values, and messages are placeholders.

## 2. Customer and aquarium screens

### Login
![AquaBio login screen](assets/login-screen.svg)

Phone number and password entry; successful sign-in stores the JWT.

### Dashboard and loyalty
![AquaBio loyalty dashboard](assets/dashboard-loyalty.svg)

Main navigation for loyalty/rewards, AI Doctor, and aquariums, with shortcuts to customer QR and cashier scanning.

### My aquariums
![AquaBio aquariums](assets/aquariums-screen.svg)

Lists tanks, stocking, biological load, maintenance, and weather alerts.

### Add aquarium
![AquaBio add aquarium form](assets/add-tank-form.svg)

Collects tank name, water type, and dimensions used to calculate volume.

### Fish compatibility and stocking
![AquaBio fish evaluation form](assets/fish-evaluation-form.svg)

Selects species and quantity; separates simulation from confirmed stocking.

### AI Doctor
![AquaBio AI Doctor](assets/ai-doctor-screen.svg)

Conversation view with text input, optional image attachment, and send action.

## 3. Loyalty and store screens

### Customer QR card
![AquaBio customer QR](assets/customer-qr-screen.svg)

Displays a short-lived signed QR token and its remaining validity.

### Cashier QR scanner
![AquaBio cashier scanner](assets/cashier-scanner-screen.svg)

Scans the customer token, accepts an invoice amount, and submits the loyalty transaction.

### Store inventory
![AquaBio inventory](assets/inventory-screen.svg)

Shows item category, quantity, price, and add/edit actions. The screen and API exist, but its entry point from the main dashboard and store-operator authorization were not verified; treat it as supplementary until confirmed.

## 4. Navigation and accuracy notes

| From | Action | Result |
|---|---|---|
| Login | Successful sign-in | Dashboard |
| Dashboard | Loyalty / AI Doctor / Aquariums tab | Selected section |
| Dashboard app bar | Customer QR / cashier scanner shortcut | Corresponding QR screen |
| Aquariums | Add tank / evaluate fish | Corresponding form |

The cashier screen does not prove a separate cashier role is enforced. The inventory screen's dashboard route is unconfirmed. No registration or administrator screen is included because a complete user journey was not verified in the reviewed source.

**Source baseline:** main.dart and the login, dashboard, tanks, AI Doctor, customer QR, cashier scanner, and inventory screens in aquabio_app/lib/screens.

**Accuracy note:** Compare the mockups with the running app before submission; they document interface structure, not test results.