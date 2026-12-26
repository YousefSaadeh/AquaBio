# AquaBio — Stakeholders and Actors

## 1. System context

AquaBio is a mobile application supported by an ASP.NET Core Web API and an Oracle database. It combines aquarium and fish-care workflows with store inventory and customer-loyalty functions.

## 2. Stakeholders

| Stakeholder | Interest |
|---|---|
| Aquarium owner/customer | Manage personal aquariums, fish, maintenance, alerts, fish-care assistance, and loyalty rewards |
| Store owner/manager | Manage store items, stock, and loyalty operations |
| Cashier | Scan customer QR tokens and record eligible purchases |
| Development/maintenance team | Maintain the mobile app, API, database, integrations, and documentation |
| Course instructor | Evaluate the project deliverables and demonstration |

A store or aquarium representative has not yet been identified for business-rule approval. The instructor is an academic evaluator, not the Product Owner for store policies.

## 3. Actors in the use-case model

| Actor ID | Actor | Interaction |
|---|---|---|
| A-01 | Authenticated App User | Signs in and uses aquarium, fish-care, QR, and loyalty workflows |
| A-02 | Cashier Workflow User | Scans a customer QR token and submits an invoice |
| A-03 | Gemini AI Service | Processes a fish-care question and optional image |
| A-04 | Open-Meteo Weather Service | Supplies forecast temperatures to background monitoring |
| A-05 | Firebase Cloud Messaging | Delivers push notifications to registered devices |

The cashier is modeled as a business workflow persona. The reviewed authentication code does not establish a separate cashier security role; role-based access must not be claimed as implemented.

## 4. System boundary and evidence

The Flutter client, ASP.NET Core API, and Oracle database are internal AquaBio components. Gemini, Open-Meteo, and FCM are external services. No administrator actor or workflow is included because one was not verified in the reviewed source.

The analysis reviewed the login, dashboard, aquarium, customer QR, cashier scanner, inventory, and AI Doctor screens; the authentication, aquarium, voucher, and AI API controllers; and the weather/notification services.

## 5. Items requiring confirmation

- Whether cashier and customer accounts require distinct roles.
- Whether inventory management should be exposed from the main dashboard and restricted to store operators.
- Whether registration should have a Flutter screen in this release.
- Whether the fish-compatibility and loyalty rules reflect approved business policy.
- Whether additional manager/administrator functions are required.

These items are reflected as limitations in the requirements and test plan until validated.