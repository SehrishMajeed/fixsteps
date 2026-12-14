<p align="center">
  <img src="FixSteps/Resources/fixsteps.ico" alt="FixSteps logo" width="64" height="64" />
</p>

<h1 align="center">FixSteps</h1>

<p align="center"><strong>From broken to fixed.</strong></p>

FixSteps is a Windows desktop application for mobile repair shops. It brings customer and device records, repair jobs, inventory, billing and receipts into one workspace.

<p align="center">
  <img src="Docs/screenshots/12_overview_showcase.png" alt="FixSteps dashboard showing fictional repair and inventory records" width="100%" />
</p>

## What it does

- Keep customer records and register devices with unique, validated IMEIs.
- Create repair jobs, assign technicians and follow repairs through recorded status changes.
- Track inventory, adjust stock and record parts used on repairs.
- Create accessory and repair bills, collect balances and review saved receipts.
- Review repair activity, sales totals and low-stock items.
- Separate staff permissions for administration, counter work and technical work.

All records in the screenshots are fictional showcase data.

## Selected workflows

| Customer and device records | Repair tracking |
| --- | --- |
| <img src="Docs/screenshots/13_customers_showcase.png" alt="Customer records" width="100%" /> | <img src="Docs/screenshots/15_repairs_showcase.png" alt="Repair tracking" width="100%" /> |

| Inventory | Checkout |
| --- | --- |
| <img src="Docs/screenshots/17_inventory_showcase.png" alt="Inventory and stock" width="100%" /> | <img src="Docs/screenshots/18_checkout_showcase.png" alt="Accessory checkout" width="100%" /> |

| Receipt preview | Reports |
| --- | --- |
| <img src="Docs/screenshots/10_receipt_preview.png" alt="Saved receipt print preview" width="100%" /> | <img src="Docs/screenshots/20_reports_showcase.png" alt="Sales and stock reports" width="100%" /> |

## Architecture

Forms call business services; services validate requests and apply workflow rules; repositories issue parameterized ADO.NET commands to SQL Server.

```mermaid
%%{init: {'theme': 'neutral'}}%%
flowchart LR
    UI["Windows Forms"] --> Services["Business services"]
    Services --> Repos["ADO.NET repositories"]
    Repos --> DB[("SQL Server LocalDB")]
```

## Database design

The schema contains 14 tables: customers, devices, repairs, users, status history, notifications, inventory categories and suppliers, products, repair parts, sales, sale items, stock history and a job-number counter. Foreign keys preserve ownership and related records; checks and unique indexes protect identifiers, totals, stock quantities and repair billing.

```mermaid
%%{init: {'theme': 'neutral'}}%%
erDiagram
    CUSTOMERS ||--o{ DEVICES : owns
    CUSTOMERS ||--o{ REPAIR_JOBS : requests
    DEVICES ||--o{ REPAIR_JOBS : serviced_by
    USERS o|--o{ REPAIR_JOBS : assigned_to
    REPAIR_JOBS ||--o{ REPAIR_STATUS_LOG : records
    REPAIR_JOBS ||--o{ NOTIFICATIONS : generates
    USERS o|--o{ REPAIR_STATUS_LOG : changes
    CATEGORIES ||--o{ PRODUCTS : groups
    SUPPLIERS o|--o{ PRODUCTS : supplies
    REPAIR_JOBS ||--o{ REPAIR_PARTS : uses
    PRODUCTS ||--o{ REPAIR_PARTS : consumed_as
    CUSTOMERS o|--o{ SALES : billed_to
    REPAIR_JOBS o|--o| SALES : may_have_repair_bill
    USERS o|--o{ SALES : records
    SALES ||--o{ SALE_ITEMS : contains
    PRODUCTS ||--o{ SALE_ITEMS : sold_as
    PRODUCTS ||--o{ STOCK_LOG : movement_history
    USERS o|--o{ STOCK_LOG : records
```

Each repair can have at most one repair bill; accessory sales are separate. Device/customer ownership is constrained by a composite foreign key. `JobNumberCounters` is an independent support table.

## Engineering highlights

- C# 7.3, Windows Forms and .NET Framework 4.8, organized into presentation, business and data-access layers.
- SQL transactions keep related repair, stock and billing changes consistent.
- Parameterized SQL, role checks, salted PBKDF2-SHA256 password hashes, input validation and database constraints.
- IMEI format and Luhn validation; optimistic concurrency for repair status changes.
- Native Windows print preview for intake slips and receipts.

## Windows setup

**Prerequisites:** Windows 10 or 11, .NET Framework 4.8, SQL Server Express LocalDB, and PowerShell 5.1 or later. To build from source, also install Visual Studio with .NET desktop development and the .NET Framework 4.8 targeting pack.

Download the [source archive](https://github.com/SehrishMajeed/fixsteps/archive/refs/heads/main.zip) or clone the repository:

```powershell
git clone https://github.com/SehrishMajeed/fixsteps.git
cd fixsteps
```

1. Start LocalDB:

   ```powershell
   SqlLocalDB start MSSQLLocalDB
   ```

2. Initialize the local database with the fictional seed records:

   ```powershell
   powershell -ExecutionPolicy Bypass -File Database\Initialize.ps1
   ```

   The script stops if `FixStepsDB` already exists; it does not overwrite existing data.

3. Open `FixSteps.sln` in Visual Studio, build the `Release` configuration, then run `FixSteps\bin\Release\net48\FixSteps.exe`.

The seed file defines demonstration accounts for local evaluation. Change or remove these accounts before using real shop data.

## Automated verification

The latest recorded Release build completed with **0 warnings and 0 errors**. The isolated LocalDB unit and integration suite passed **76/76 checks** on `FixStepsTests_20261214171544`. Coverage includes customer/device operations, repair workflow and persistence, inventory and stock changes, billing, balance settlement and paid-delivery rules.

These are build and automated-test results, not a claim that every end-to-end UI path or physical/PDF print output was manually verified. See the [test record](Docs/TEST_RESULTS.md) for what was and was not checked.

## Project context and documentation

Developed as a semester project for Advanced Programming Techniques.

- [Requirements and evidence matrix](Docs/REQUIREMENTS_MATRIX.md)
- [Test results and acceptance limits](Docs/TEST_RESULTS.md)
- [Third-party notices and attribution](THIRD_PARTY_NOTICES.md)
- [Windows installation](Docs/WINDOWS_INSTALLATION.md)
- [Database schema](Database/01_schema.sql)
- [Local database initialization](Database/Initialize.ps1)
