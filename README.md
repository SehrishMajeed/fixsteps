<p align="center">
  <img src="FixSteps/Resources/fixsteps.ico" alt="FixSteps Logo" width="64" height="64" />
</p>

<h1 align="center">FixSteps</h1>

<p align="center">
  <strong>From broken to fixed.</strong><br/>
  A native Windows Forms desktop application for mobile repair shops — built with C# 7.3, .NET Framework 4.8, SQL Server, and ADO.NET.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-2563EB?style=flat-square" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/C%23-7.3-18181B?style=flat-square" alt="C# 7.3" />
  <img src="https://img.shields.io/badge/SQL%20Server-LocalDB-16A34A?style=flat-square" alt="SQL Server LocalDB" />
  <img src="https://img.shields.io/badge/Tests-76%2F76%20Passed-16A34A?style=flat-square" alt="76/76 Tests Passed" />
</p>

---

![FixSteps Shop Overview](Docs/screenshots/12_overview_showcase.png)

## Why FixSteps

Mobile repair shops often track customer devices, 15-digit IMEIs, repair stages, and handoffs on paper or disconnected spreadsheets. **FixSteps** replaces that friction with a fast, role-aware Windows desktop workspace where counter staff, technicians, and administrators track every device from intake to collection.

## Implemented Workflows

- **Role-Based Authentication:** Salted PBKDF2-SHA256 login (`Admin`, `Counter`, `Technician`) with role-gated actions (`Access.Require`).
- **Live Shop Overview:** Real-time SQL Server KPI cards (`Received today`, `In repair`, `Ready for pickup`, `Delivered this month`, `Low-stock items`) and recent repairs grid.
- **Customer Management:** Full CRUD, debounced search, Pakistani mobile normalization (`+923XXXXXXXXX`), `MaskedTextBox` input, and foreign-key delete protection.
- **Device Registry:** 15-digit IMEI validation (Regex + Luhn checksum), duplicate IMEI prevention, and customer ownership binding.
- **Repair Intake & Tracking:** Sequential job numbers (`FS-R-YYYY-XXXX`), technician assignment, estimate/advance/expected-date validation, `MonthCalendar` + `DateTimePicker` filtering, and optimistic concurrency (`RowVersion`).
- **Workflow & Audit Trail:** Enforced status state machine (`Received` → `Diagnosing` → `Waiting for Parts` → `In Repair` → `Ready for Pickup` → `Delivered` / `Cancelled` / `Unrepairable`), permanent `RepairStatusLog`, and automated in-app `Notifications` with 30-second polling.
- **Automated Intake Printing:** Native `PrintDocument` + `PrintPreviewDialog` repair intake slip (`RepairSlip`).
- **Inventory:** Product records, category filtering, stock adjustment log, repair part consumption, and low-stock signals.
- **Billing:** Accessory checkout and repair bills with discounts, advances, balance settlement, receipt preview and reprinting. Delivery requires a fully paid repair bill.
- **Reports:** Date-filtered billed sales, receipt counts, average bill and low-stock summary. The sales total includes unpaid balances; it is not a cash-collected figure.

## Workflow Previews

| Sign In | Customers |
| :---: | :---: |
| ![Login](Docs/screenshots/01_login.png) | ![Customers](Docs/screenshots/13_customers_showcase.png) |

| Devices | Repair Workspace |
| :---: | :---: |
| ![Devices](Docs/screenshots/14_devices_showcase.png) | ![Repairs](Docs/screenshots/15_repairs_showcase.png) |

| Notifications |
| :---: |
| ![Notifications](Docs/screenshots/07_notifications.png) |

| Inventory | Checkout |
| :---: | :---: |
| ![Inventory](Docs/screenshots/17_inventory_showcase.png) | ![Checkout](Docs/screenshots/18_checkout_showcase.png) |

| Reports | Receipt History |
| :---: | :---: |
| ![Reports](Docs/screenshots/20_reports_showcase.png) | ![Receipt History](Docs/screenshots/19_receipt_history_showcase.png) |

![Genuine paid accessory receipt print preview](Docs/screenshots/10_receipt_preview.png)

## Architecture & Design System

FixSteps follows a strict 3-layer architecture (**Forms → BLL → DAL → SQL Server**) with no SQL in presentation forms and parameterized ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlDataReader`, `DataTable`) throughout.

```mermaid
flowchart LR
    UI["WinForms UI<br/>(MDI shell and feature screens)"] --> BLL["Business Logic Layer<br/>(Auth, Customer, Device, Repair, Inventory, Billing)"]
    BLL --> DAL["Data Access Layer<br/>(Parameterized ADO.NET Repositories)"]
    DAL --> DB[("SQL Server / LocalDB<br/>FixStepsDB")]
    BLL -. "IPartBModule" .-> Commerce["Inventory, Billing & Reports"]
```

- **Shared Design System (`FixSteps/Helpers/Theme.cs`):** Cohesive Linear/Stripe/Fluent-inspired tokens (`#F8FAFC` background, `#FFFFFF` surface, `#2563EB` primary, `#18181B` text, `#64748B` secondary, `#E4E4E7` border, `Segoe UI` typography, 4–32px spacing scale).
- **Reusable Custom Controls (`FixSteps/Controls/`):** `StatCard`, `EmptyStatePanel`, `StatusBadge`, `RepairTimeline`, `SearchTextBox`, and `MainMDIForm.NavItem`.

## CS-303 Course & Lab Alignment

| Concept | Implementation |
| :--- | :--- |
| MDI, `MenuStrip`, `ToolStrip`, `StatusStrip` | `MainMDIForm` (`IsMdiContainer`, `MenuStrip`, `StatusStrip`), `RepairDetailsForm` (`ToolStrip`) |
| `DateTimePicker` & `MonthCalendar` | `RepairJobForm` (`DateTimePicker`), `RepairTrackingForm` (`DateTimePicker` + toggleable `MonthCalendar`) |
| `MaskedTextBox` | `CustomerEditForm` (`EditDialog.MaskedField` with `0000-0000000` mask) |
| `ListView` & `ImageList` | `NotificationsForm` (`ListView` Details view + `ImageList` status indicators) |
| `ProgressBar` & `Timer` | `RepairDetailsForm` (`ProgressBar`), `MainMDIForm` (30s `Timer`), `SearchTextBox` (260ms debounce `Timer`) |
| `TabControl` & Custom Controls | `RepairDetailsForm` (`TabControl`), `StatusBadge`, `RepairTimeline`, `StatCard`, `EmptyStatePanel` |
| OOP, LINQ, Regex, Exception Handling, ADO.NET | `BLL/*`, `DAL/*`, `Validator.cs`, `Errors.cs`, `Passwords.cs` |

## Setup & Verification

1. **Start SQL Server LocalDB:**
   ```powershell
   SqlLocalDB start MSSQLLocalDB
   ```
2. **Initialize the database** (refuses to overwrite an existing `FixStepsDB`):
   ```powershell
   powershell -ExecutionPolicy Bypass -File Database/Initialize.ps1
   ```
3. **Build in Release mode:**
   ```powershell
   dotnet build FixSteps.sln -c Release
   ```
4. **Run all unit & SQL integration tests** (uses an isolated `FixStepsTests_*` database):
   ```powershell
   powershell -ExecutionPolicy Bypass -File Tests/Run-Integration.ps1
   ```
5. **Launch the application:**
   Run `FixSteps/bin/Release/net48/FixSteps.exe`. Demo accounts (`admin`, `technician`, `counter`) use password `FixSteps!Demo26`.

> **Verified Evidence (`Docs/TEST_RESULTS.md`):** Release build succeeded with **0 warnings, 0 errors**; **76 / 76** unit and isolated SQL integration checks passed. A live isolated accessory sale, repair balance settlement, receipt reprint preview and paid delivery were observed. PDF/physical printing and fresh setup on another Windows machine remain unverified.

## Project Structure

```text
├── Database/           # 01_schema.sql, 02_seed_data.sql, Initialize.ps1
├── Docs/               # Test evidence, requirements matrix, screenshots/
├── FixSteps/
│   ├── BLL/            # Services, Access control, RepairWorkflow, IPartBModule
│   ├── Controls/       # StatCard, EmptyStatePanel, StatusBadge, RepairTimeline, SearchTextBox
│   ├── DAL/            # DbHelper + parameterized ADO.NET repositories
│   ├── Forms/          # Shared shell and feature screens
│   ├── Helpers/        # Theme, Validator, Passwords, Errors, print helpers
│   ├── Models/         # Entities & UserSession
│   └── Resources/      # fixsteps.ico
└── Tests/              # Unit & SQL integration suite (Run-Integration.ps1)
```

## Evidence, attribution and limitations

The screenshots above are genuine captures from the running Windows application. Populated overview, customer, device, repair, inventory, checkout and report captures use fictional records in a separate showcase SQL database. A paid accessory checkout, receipt reprint preview, repair balance settlement and subsequent delivery were verified; physical/PDF print output, a new customer-to-delivery journey entirely through the UI, exhaustive high-DPI layout, and fresh setup on another Windows machine remain unverified. Balance collection updates the original receipt's cumulative amount using its recorded payment method; separate payment event history is not implemented. See `Docs/REQUIREMENTS_MATRIX.md` for requirement evidence, `THIRD_PARTY_NOTICES.md` for dependency and design attribution, and `TASKS.md` for open release gates. Git commits record repository activity; they do not establish individual contribution percentages or prove that no external assistance was used.

The group reports this contribution split: **Sehrish Majeed (24014119-141)** handled system design, application development, database implementation, testing and documentation; **Minahil Siddiqui (24014119-110)** handled the project roadmap and initial planning. This is the students' supplied account, not an independently audited percentage. The seven-page academic report and exact named source submission ZIP are prepared as separate local artifacts; `TASKS.md` records the live checks still needed before v1.0.0.
