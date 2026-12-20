# Entity–Relationship Diagram — AquaBio

**Document:** System Design Description (SDD)  
**Status:** Working draft — based on the Oracle Database schema inspected for AquaBio  
**Database:** Oracle Database 21c XE  
**Scope:** The nine application tables and their primary/foreign-key relationships

## 1. Purpose

This document describes the persistent data structure of AquaBio. It identifies the database entities, their key attributes, unique constraints, and the relationships enforced by foreign keys.

This is a database-level ER diagram. It complements the code-level Class Diagram in `03-class-diagram.md`; it does not replace it.

## 2. ER Diagram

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

**Type notation:** `number`, `text`, `decimal`, `date`, and `flag` are logical display categories used to keep the diagram readable. They are not a substitute for the exact Oracle column definitions, lengths, or numeric precision.

## 3. Entity Descriptions

| Entity | Purpose | Primary key |
|---|---|---|
| `USERS` | Stores user identity, contact details, password hash, loyalty balances, stamps, and notification device token. | `USER_ID` |
| `FISH_SPECIES` | Stores fish catalog information and biological requirements such as space, aggression, and temperature limits. | `SPECIES_ID` |
| `TANKS` | Stores aquariums owned by users, their dimensions, calculated volume, water type, and current weather alert. | `TANK_ID` |
| `TANK_STOCKING` | Associates fish species with aquariums and records the quantity and date added. | `STOCK_ID` |
| `INVENTORY` | Stores products or store items, their categories, available quantities, prices, and optional fish-species association. | `ITEM_ID` |
| `MAINTENANCE_LOGS` | Stores maintenance tasks and due/completion status for an aquarium. | `LOG_ID` |
| `LOYALTYVOUCHERS` | Stores loyalty discount vouchers associated with a user through the user's phone number. | `VOUCHER_ID` |
| `LOYALTY_POINTS_HISTORY` | Stores loyalty point transactions, the customer, optional seller reference, invoice amount, points change, and resulting balance. | `HISTORY_ID` |
| `PROMOTIONS` | Stores promotional codes, discount percentage, validity dates, status, and an optional target inventory item. | `PROMO_ID` |

## 4. Relationship Details

| Parent entity | Child entity | Foreign-key relationship | Meaning |
|---|---|---|---|
| `USERS` | `TANKS` | `TANKS.USER_ID → USERS.USER_ID` | A user can own multiple aquariums; each aquarium references one user. |
| `TANKS` | `TANK_STOCKING` | `TANK_STOCKING.TANK_ID → TANKS.TANK_ID` | An aquarium can have multiple stocking entries. |
| `FISH_SPECIES` | `TANK_STOCKING` | `TANK_STOCKING.SPECIES_ID → FISH_SPECIES.SPECIES_ID` | Each stocking entry identifies one fish species; a species can appear in many stocking entries. |
| `FISH_SPECIES` | `INVENTORY` | `INVENTORY.SPECIES_ID → FISH_SPECIES.SPECIES_ID` | An inventory item may optionally reference a fish species. |
| `TANKS` | `MAINTENANCE_LOGS` | `MAINTENANCE_LOGS.TANK_ID → TANKS.TANK_ID` | An aquarium can have multiple maintenance records. |
| `USERS` | `LOYALTYVOUCHERS` | `LOYALTYVOUCHERS.PHONE_NUMBER → USERS.PHONE_NUMBER` | Vouchers are associated with a user by the user's unique phone number. |
| `USERS` | `LOYALTY_POINTS_HISTORY` | `LOYALTY_POINTS_HISTORY.USER_ID → USERS.USER_ID` | Each loyalty history record belongs to a customer. |
| `USERS` | `LOYALTY_POINTS_HISTORY` | `LOYALTY_POINTS_HISTORY.SELLER_USER_ID → USERS.USER_ID` | A history record may also reference a seller user; this foreign key is nullable. |
| `INVENTORY` | `PROMOTIONS` | `PROMOTIONS.TARGET_ITEM_ID → INVENTORY.ITEM_ID` | A promotion may optionally target an inventory item. |

## 5. Key and Referential Constraints

### 5.1 Primary and Unique Keys

- Each of the nine tables has its own primary key.
- `USERS.PHONE_NUMBER` has a unique constraint. It is also referenced by `LOYALTYVOUCHERS.PHONE_NUMBER`.
- `LOYALTY_POINTS_HISTORY.TOKEN_JTI` has a unique constraint.
- `PROMOTIONS.PROMO_CODE` has a unique constraint.
- The inspected tables use identity-generated primary key values (`GENERATED BY DEFAULT AS IDENTITY`).

### 5.2 Optional Foreign Keys

The following foreign-key columns are nullable:
- `INVENTORY.SPECIES_ID`: an inventory item does not have to represent a fish species.
- `LOYALTY_POINTS_HISTORY.SELLER_USER_ID`: a points transaction may have no seller user reference.
- `PROMOTIONS.TARGET_ITEM_ID`: a promotion may exist without targeting one specific inventory item.

### 5.3 Observed Delete Behavior

The inspected foreign-key definitions include the following delete actions:

| Foreign key | Delete behavior |
|---|---|
| `TANKS.USER_ID` | `ON DELETE CASCADE` |
| `TANK_STOCKING.TANK_ID` | `ON DELETE CASCADE` |
| `MAINTENANCE_LOGS.TANK_ID` | `ON DELETE CASCADE` |
| `LOYALTY_POINTS_HISTORY.USER_ID` | `ON DELETE CASCADE` |
| `LOYALTY_POINTS_HISTORY.SELLER_USER_ID` | `ON DELETE SET NULL` |

No cascade behavior is asserted here for the remaining foreign keys.

## 6. Important Modeling Observations

1. **Stocking is an associative entity.** `TANK_STOCKING` connects `TANKS` with `FISH_SPECIES` and stores relationship-specific attributes such as quantity and added date. This supports a many-to-many business relationship between tanks and species through individual stocking records.
2. **Voucher ownership uses a unique alternate key.** `LOYALTYVOUCHERS` references `USERS.PHONE_NUMBER`, rather than `USERS.USER_ID`. This is a real schema decision and should be represented accurately in the ER diagram.
3. **Customer and seller are two references to the same entity.** `LOYALTY_POINTS_HISTORY` refers to `USERS` through two different foreign keys: the required customer `USER_ID` and optional `SELLER_USER_ID`. The latter is a relationship role, not proof that role-based authorization exists in the API.
4. **Inventory can include non-fish items.** The optional `SPECIES_ID` allows inventory records for equipment, food, medicine, plants, or other store items that do not correspond to a fish species.
5. **Promotions are present in the schema.** The existence of `PROMOTIONS` and its keys documents the database structure; it does not, by itself, prove that a complete promotion workflow is exposed by the current application.

## 7. Class Diagram vs. ER Diagram

The Class Diagram describes classes instantiated and used by the Flutter and ASP.NET Core code, such as `AuthProvider`, `AquaBioController`, and `TankDetailDto`.

This ER Diagram describes data stored persistently in Oracle, such as `USERS`, `TANKS`, `TANK_STOCKING`, and `LOYALTY_POINTS_HISTORY`.

The two diagrams are complementary: DTO composition in the API is not the same as a foreign-key relationship in the database.

## 8. Validation Checklist Before Submission

- [ ] Compare the entity and column names with the current Oracle data dictionary.
- [ ] Confirm the exact Oracle SQL data type, length, and precision for every column if the lecturer requires a physical schema diagram.
- [ ] Confirm nullable constraints and unique constraints in SQL Developer.
- [ ] Confirm all nine foreign keys and their delete rules.
- [ ] Ensure the submitted ER diagram uses the same relationship names and cardinalities as this document.
- [ ] Be ready to explain why `TANK_STOCKING` is an associative entity and why vouchers reference the phone number.

---

**Academic integrity note:** This is a schema-based working draft. The student team should validate the final diagram in Oracle SQL Developer and be able to explain each key and relationship before submission.
