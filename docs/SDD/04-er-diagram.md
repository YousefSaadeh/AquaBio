# Entity–Relationship Diagram — AquaBio

**Document:** Software Design Description (SDD) · **Database:** Oracle Database 21c XE

## 1. Purpose

This ER diagram describes the nine application tables and their primary/foreign-key relationships. It is complementary to the code-level Class Diagram.

## 2. ER diagram

```mermaid
erDiagram
    USERS ||--o{ TANKS : owns
    TANKS ||--o{ TANK_STOCKING : contains
    FISH_SPECIES ||--o{ TANK_STOCKING : identifies
    FISH_SPECIES o|--o{ INVENTORY : associated_with
    TANKS ||--o{ MAINTENANCE_LOGS : has
    USERS ||--o{ LOYALTYVOUCHERS : receives
    USERS ||--o{ LOYALTY_POINTS_HISTORY : customer
    USERS o|--o{ LOYALTY_POINTS_HISTORY : seller
    INVENTORY o|--o{ PROMOTIONS : targeted_by

    USERS {
        number USER_ID PK
        text FULL_NAME
        text EMAIL
        text CITY
        text PHONE_NUMBER UK
        text PASSWORD_HASH
        number LOYALTY_POINTS
        text FCM_TOKEN
        number STAMPS_COUNT
        number LIFETIME_POINTS
    }

    FISH_SPECIES {
        number SPECIES_ID PK
        text COMMON_NAME
        number LITERS_PER_FISH
        number AGGRESSION_LEVEL
        number MIN_TEMP
        number MAX_TEMP
    }

    TANKS {
        number TANK_ID PK
        number USER_ID FK
        text TANK_NAME
        number LENGTH_CM
        number WIDTH_CM
        number HEIGHT_CM
        number VOLUME_LITERS
        text WATER_TYPE
        text WEATHER_ALERT
        date CREATED_AT
    }

    TANK_STOCKING {
        number STOCK_ID PK
        number TANK_ID FK
        number SPECIES_ID FK
        number QUANTITY
        date ADDED_DATE
    }

    INVENTORY {
        number ITEM_ID PK
        number SPECIES_ID FK "nullable"
        text ITEM_NAME
        text CATEGORY
        number STOCK_QUANTITY
        decimal UNIT_PRICE
        date LAST_RESTOCKED
    }

    MAINTENANCE_LOGS {
        number LOG_ID PK
        number TANK_ID FK
        text TASK_TYPE
        text ALERT_MESSAGE
        date DUE_DATE
        flag IS_COMPLETED
    }

    LOYALTYVOUCHERS {
        number VOUCHER_ID PK
        text PHONE_NUMBER FK
        text TITLE
        date ISSUE_DATE
        date EXPIRY_DATE
        flag IS_USED
    }

    LOYALTY_POINTS_HISTORY {
        number HISTORY_ID PK
        number USER_ID FK
        number SELLER_USER_ID FK "nullable"
        decimal INVOICE_AMOUNT
        number POINTS_CHANGE
        number BALANCE_AFTER
        text TRANSACTION_TYPE
        text TOKEN_JTI UK
        date CREATED_AT
    }

    PROMOTIONS {
        number PROMO_ID PK
        number TARGET_ITEM_ID FK "nullable"
        text PROMO_CODE UK
        number DISCOUNT_PERCENTAGE
        date START_DATE
        date END_DATE
        flag IS_ACTIVE
    }
```

Logical type labels in the diagram (number, text, decimal, date, and flag) are for readability; use the Oracle data dictionary for exact column types, lengths, and precision.

## 3. Entity summary

| Entity | Purpose | Primary key |
|---|---|---|
| USERS | Accounts, contact details, password hash, loyalty balances, FCM token | USER_ID |
| FISH_SPECIES | Species names and biological requirements | SPECIES_ID |
| TANKS | User-owned aquariums, dimensions, volume, water type, alert | TANK_ID |
| TANK_STOCKING | Species quantity and date recorded for a tank | STOCK_ID |
| INVENTORY | Store items, category, stock, price, optional species | ITEM_ID |
| MAINTENANCE_LOGS | Tank maintenance tasks, due date, completion status | LOG_ID |
| LOYALTYVOUCHERS | Issued vouchers and use/expiry status | VOUCHER_ID |
| LOYALTY_POINTS_HISTORY | Customer/seller references and loyalty transactions | HISTORY_ID |
| PROMOTIONS | Promotional codes, discount, dates, optional target item | PROMO_ID |

## 4. Main relationships

- USERS 1-to-many TANKS; TANKS 1-to-many TANK_STOCKING and MAINTENANCE_LOGS.
- FISH_SPECIES 1-to-many TANK_STOCKING; INVENTORY may optionally reference FISH_SPECIES.
- USERS 1-to-many LOYALTYVOUCHERS and LOYALTY_POINTS_HISTORY.
- LOYALTY_POINTS_HISTORY has a required customer USER_ID and an optional seller SELLER_USER_ID, both referencing USERS.
- INVENTORY may optionally be referenced by PROMOTIONS.

## 5. Keys and constraints

- Each of the nine tables has a primary key; the inspected primary keys are identity-generated.
- USERS.PHONE_NUMBER is unique and is referenced by LOYALTYVOUCHERS.PHONE_NUMBER.
- LOYALTY_POINTS_HISTORY.TOKEN_JTI and PROMOTIONS.PROMO_CODE are unique.
- Nullable foreign keys: INVENTORY.SPECIES_ID, LOYALTY_POINTS_HISTORY.SELLER_USER_ID, and PROMOTIONS.TARGET_ITEM_ID.
- Observed delete actions: TANKS.USER_ID, TANK_STOCKING.TANK_ID, MAINTENANCE_LOGS.TANK_ID, and LOYALTY_POINTS_HISTORY.USER_ID use ON DELETE CASCADE; LOYALTY_POINTS_HISTORY.SELLER_USER_ID uses ON DELETE SET NULL. No other cascade behavior is asserted.

## 6. Modeling notes

1. TANK_STOCKING is an associative entity between TANKS and FISH_SPECIES; it stores quantity and date as attributes of that relationship.
2. Vouchers reference the user's unique phone number, not USER_ID. This reflects the inspected schema and must not be silently changed in the diagram.
3. The customer and seller references in loyalty history point to the same USERS table; this does not prove cashier role-based authorization.
4. INVENTORY.SPECIES_ID is optional, so inventory may include non-fish products. PROMOTIONS being present in the schema does not prove a complete promotion UI/API workflow.

**Validation before submission:** Compare table/column names, nullability, unique constraints, foreign keys, and delete actions with the current Oracle data dictionary. Exact physical types should be added only when confirmed in SQL Developer.