# Validation evidence

## Fresh sign-off checkpoint — 14 December 2026
- Local `main` and remote `origin/main` both resolve to merge commit `9bd6aee8bd1af316a4d2c30268e8c87261e5579b`.
- `dotnet restore FixSteps.sln` restored the solution dependencies.
- `dotnet build FixSteps.sln -c Release --no-restore` passed with **0 warnings and 0 errors**.
- `Tests/Run-Integration.ps1` passed **76/76** checks against newly created isolated database `FixStepsTests_20261214171544`; `FixStepsDB` was not reinitialized.
- The isolated suite verifies customer create/update/search/persistence, device CRUD and IMEI rules, repair creation/status transitions, inventory create/read/adjustment, low-stock alerts, accessory sales, repair consumption, receipt persistence, settlement, duplicate rejection, and paid delivery.
- The exact academic report `SecA_A16_141_110_Report_Final.pdf` was found outside the repository and is 2,422,241 bytes; it was not modified or redesigned.
- Actual PDF/physical printing, a fully fresh UI customer-to-delivery journey, and fresh setup on another Windows computer remain unverified.
- The separate `FixSteps-Windows-Demo` package launched successfully and exposed the FixSteps sign-in window. Automated credential-entry and navigation could not proceed safely because the current desktop UI session blocked background field dispatch; this does not support an unverified sign-in claim.

## Final product-polish regression — 14 December 2026
- The Release solution build completed with **0 warnings and 0 errors** after the shared navigation, 150% DPI dialog/date sizing, inventory column, and checkout cart changes.
- `Tests/Run-Integration.ps1` completed **76/76** checks against newly created isolated LocalDB database `FixStepsTests_20261214121623`. `FixStepsDB` was not reinitialized.
- The updated executable was launched against separate `FixStepsShowcase`. At 150% desktop scaling, the populated overview, customers, devices, repairs, repair details, inventory, checkout cart, receipt history, and reports were visually reviewed. Genuine captures are in `Docs/screenshots/12_overview_showcase.png` through `20_reports_showcase.png`.
- The showcase database contains 5 fictional customers, 4 devices, 4 repairs, 3 existing sales and stock activity. Its reported Rs. 13,850 billed total comes from the three persisted sales and includes an unpaid balance. The separate showcase setup script does not modify `FixStepsDB`.
- Actual PDF/physical printing and a fresh installation on another Windows machine remain unverified. The fully fresh customer-to-delivery journey has automated coverage, while the earlier live UI check began from an existing fictional repair.

## Final payment and delivery checkpoint — 14 December 2026
- Release build passed with 0 warnings and 0 errors. `Tests/Run-Integration.ps1` passed **76/76** unit and isolated SQL integration checks on `FixStepsTests_20261213232328`; production `FixStepsDB` was untouched.
- The added checks cover a partially paid repair's delivery rejection, technician settlement denial, counter balance collection, persisted settlement, duplicate settlement rejection, and successful delivery after payment.
- In the running app against isolated database `FixStepsTests_20261213230557`, receipt `RCP-2026-0002` showed Rs. 3,500.00 due. The admin confirmed collection using its recorded Cash method; the refreshed history and receipt preview showed zero balance. A read-only SQL check confirmed total Rs. 4,500.00, advance Rs. 500.00, paid Rs. 4,000.00, zero balance. The same repair was then changed from Ready for Pickup to Delivered in the UI, with a required handoff remark and completed progress timeline.
- This was an existing fictional test customer/repair, so it does not establish a new end-to-end intake through every UI form. PDF/physical print output, high-DPI review and fresh setup on another Windows machine remain unverified.

## Product and originality checkpoint — 13 December 2026
- Current Release build passed with 0 warnings and 0 errors after billing and UI corrections.
- `Tests/Run-Integration.ps1` passed 70/70 checks on a newly initialized isolated LocalDB database. The added check rejects billing for a cancelled repair.
- Final regression after the checkout totals layout correction: Release build passed with 0 warnings/errors and `Tests/Run-Integration.ps1` passed 70/70 on isolated database `FixStepsTests_20261213231155`; production `FixStepsDB` was untouched.
- Launched the rebuilt Release application against isolated database `FixStepsTests_20261213230557`. Viewed Dashboard, Inventory, Sales & Billing, Receipt History, Reports, and the report print preview at the current desktop size. Confirmed the corrected headings and controls; captured genuine 1950 × 1110 application screenshots under `Docs/screenshots/`.
- The final checkout totals layout was visually confirmed and recaptured. No Part B printing to PDF, high-DPI inspection, or full manual customer-to-delivery journey has been verified in this checkpoint.
- Live accessory sale on isolated database `FixStepsTests_20261213230557`: added one `DEMO-001` item, entered Rs. 150.00 paid by cash, saved receipt `RCP-2026-0003`, and viewed the genuine receipt print preview. A read-only SQL check confirmed total Rs. 150.00, paid Rs. 150.00, balance Rs. 0.00, sold quantity 1, and stock now 0. The preview is captured in `Docs/screenshots/10_receipt_preview.png`; actual PDF or physical output was not confirmed.
- Opened Receipt History, selected `RCP-2026-0003`, and verified that **Reprint selected receipt** reopened the same saved receipt in print preview. No second sale was created by this action.
- The copied Release EXE in the demo folder launched on this Windows machine, accepted the fictional seeded admin login against the existing LocalDB, and opened Dashboard. Fresh database setup and launch on another machine remain unverified.

## Part B checkpoint — 13 December 2026
- `dotnet build FixSteps.sln -c Release --no-restore`: passed, 0 warnings and 0 errors.
- `Tests\\Run-Integration.ps1`: 69/69 passed against a newly initialized isolated LocalDB test database. Production database was not reinitialized.
- Added coverage for accessory and repair receipt line items and rejected stock consumption on a cancelled repair.
- Part B visual, printing and final submission checks remain pending; this is a code and database integration checkpoint, not release sign-off.

## Environment
- Git 2.53.0.windows.2; authenticated account `SehrishMajeed`.
- .NET SDK 10.0.401 with `Microsoft.NETFramework.ReferenceAssemblies.net48` 1.0.3 targeting `net48` (C# 7.3).
- SQL Server LocalDB `(localdb)\MSSQLLocalDB` running with `FixStepsDB` initialized.

## Build verification
- `dotnet build FixSteps.sln -c Release --no-restore`: **Passed** (`0 Warning(s)`, `0 Error(s)`).

## Automated unit and SQL integration tests
- Executed `Tests\Run-Integration.ps1` against isolated test database `FixStepsTests_20261213210647` (production `FixStepsDB` untouched).
- **Result: 57 / 57 PASSED** (`FixSteps.Tests.exe --integration`):
  - IMEI Luhn & regex validation (valid and invalid vectors)
  - Pakistani mobile phone normalization & validation
  - PBKDF2-SHA256 salted password hashing & verification
  - SQL login, role-based access control (`Admin`, `Counter`, `Technician`)
  - Customer & Device CRUD, duplicate phone/IMEI rejection, FK delete protection
  - Sequential repair job numbering, allowed/disallowed status transitions, optimistic concurrency (`RowVersion`), atomic history & notification logging
  - Unbilled/unpaid delivery rollback & paid delivery contract verification
  - Dashboard KPI SQL aggregation & persistence across new connections

## Visual verification
- Launched `FixSteps/bin/Release/net48/FixSteps.exe` and verified via UI Automation + screen capture at normal (`1950x1110` physical at 150% DPI) and maximized (`1944x1032`) window sizes:
  - `01_login.png` (`690x720`): Symbol-only FixSteps logo, card layout, inline validation.
  - `02_dashboard_normal.png` & `03_dashboard_max.png`: 5 live SQL `StatCard`s, recent repairs grid / `EmptyStatePanel`, compact sidebar with active state.
  - `04_customers.png`: Customer table, `SearchTextBox`, contextual Edit/Delete actions, `MaskedTextBox` in `CustomerEditForm`.
  - `05_devices.png`: Device list, empty state CTA, IMEI Luhn feedback in `DeviceEditForm`.
  - `06_repairs.png`: Single-row filter bar (`SearchTextBox`, status, technician, `DateTimePicker`, `MonthCalendar`), `RepairDetailsForm` (`StatusBadge`, `ProgressBar`, `RepairTimeline`, `TabControl`, `ToolStrip`, `PrintPreviewDialog`).
  - `07_notifications.png`: `ListView` + `ImageList` unread/read indicators, `StatusStrip` + 30-second `Timer` refresh.

## CS-303 Course & Laboratory Mapping
- **MDI, MenuStrip, ToolStrip, StatusStrip**: `MainMDIForm` (`IsMdiContainer`, `MenuStrip`, `StatusStrip`), `RepairDetailsForm` (`ToolStrip`).
- **DateTimePicker & MonthCalendar**: `RepairJobForm` (`DateTimePicker`), `RepairTrackingForm` (`DateTimePicker` + toggleable `MonthCalendar`).
- **MaskedTextBox**: `CustomerEditForm` (`EditDialog.MaskedField` with `0000-0000000` mask).
- **ListView & ImageList**: `NotificationsForm` (`ListView` Details view + `ImageList` status dots).
- **ProgressBar & Timer**: `RepairDetailsForm` (`ProgressBar`), `MainMDIForm` (`Timer` 30s notification polling), `SearchTextBox` (`Timer` 260ms debounce).
- **TabControl**: `RepairDetailsForm` (`Overview & Summary`, `Status History`, `Parts & Billing (Part B)`).
- **Custom Controls**: `StatusBadge`, `RepairTimeline`, `SearchTextBox`, `EmptyStatePanel`, `StatCard`, `MainMDIForm.NavItem`.
- **Anchoring & Docking**: All forms, `BaseForm`, `Theme.PageHeader`, `Theme.Card`, `EditDialog`.
- **OOP, Delegates, Events, Collections, LINQ, Regex, Exception Handling, ADO.NET**: `BLL/*`, `DAL/*`, `Helpers/Validator.cs`, `Helpers/Errors.cs`, `Helpers/Passwords.cs`.
