# CS-303 requirement-to-evidence matrix

Source basis: the teacher's supplied `Docs/reference/teacher_rules.png`, `PROJECT_SPEC.md`, and the FixSteps roadmap. “Code verified” means inspected in source; “test verified” means covered by the isolated SQL suite. Live evidence is identified separately. The teacher assigned topic A16; no originality score or uniqueness approval is claimed.

| Requirement | Implementation and source | Evidence | Status |
| --- | --- | --- | --- |
| C# WinForms, .NET Framework 4.8 | `FixSteps/FixSteps.csproj`; `Program.cs` | Release build 0 warnings, 0 errors; app launched and signed in | Verified |
| MDI, multi-form navigation | `Forms/Shared/MainMDIForm.cs` (`IsMdiContainer`, `Open`) | Live Dashboard, Inventory, Sales and Reports opened | Verified |
| Custom controls, Dock and Anchor | `Controls/*`; `Helpers/Theme.cs` (`Grid`, `PageHeader`); `MainMDIForm` | Source inspected; populated screens viewed at 150% scaling | Code and sampled high-DPI UI verified |
| OOP, collections, LINQ, events | `BLL/*`, `Models/Entities.cs`, `RepairService.Search`, `SearchTextBox.SearchChanged` | Source inspected; service checks in suite | Code verified |
| Exceptions and Regex | `Helpers/Validator.cs` (`ValidationException`, `Phone`, `IsValidImei`), `BLL/*` | Invalid-input integration checks | Test verified |
| SQL Server and ADO.NET | `DAL/DbHelper.cs` (`Open`, `Table`, `Command`); `Database/01_schema.sql` | Isolated LocalDB test suite | Test verified |
| `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataTable`, `DataGridView` | `DAL/DbHelper.cs`; `Helpers/Theme.Grid` and list forms | Source inspected; live tables viewed | Code and UI verified |
| Parameterized CRUD | `DAL/CustomerRepository.cs`, `DeviceRepository.cs`, `InventoryRepository.cs` | Create, update, search, duplicate and rejection checks | Test verified; manual inventory CRUD pending |
| Device registration and IMEI | `BLL/DeviceService.cs`, `Helpers/Validator.cs` | Luhn, duplicate and persistence checks | Test verified |
| Repair tracking and notifications | `BLL/RepairService.cs`, `DAL/RepairRepository.cs`, `OverviewRepository.cs` | Status, history, notification and rollback checks | Test verified |
| Spare parts, accessories and stock | `InventoryService`, `InventoryRepository`, `BillingRepository.UseInRepair`; `InventoryForm` | Adjustment, low-stock, insufficient stock, retry and cancelled-job checks | Test and normal UI verified |
| Advanced feature: automated reporting / receipt generation | `ReportsForm`, `ReceiptPrinter`, `BillingService` | Live populated report and paid accessory/repair receipt previews | Implemented and preview verified; PDF/physical print output pending |
| Billing and receipt printing | `BillingService`, `BillingRepository`, `ReceiptPrinter` | 76 isolated checks include settlement, paid delivery and duplicate rejection; live accessory sale, balance settlement, receipt reprint, and delivery | Database tests and core UI path verified; PDF/physical output pending |
| Sales reports | `Forms/PartB/ReportsForm.cs`, `BillingRepository.SalesList` | Normal-size populated report and report print preview viewed | UI and preview verified; PDF/physical output pending |
| Source code and SQL scripts | Solution, `Database/01_schema.sql`, `02_seed_data.sql`, `Initialize.ps1` | Tracked files and exact source submission ZIP present; archive extraction/CRC checked | Verified |
| Academic PDF report with screenshots and member contributions | Teacher's deliverable rule | Seven-page `SecA_A16_141_110_Report.pdf`; genuine screenshots; contributions supplied by group | Verified artifact; independent contribution audit not claimed |
| Named ZIP and live demonstration | Teacher's deliverable rule | `SecA_A16_141_110.zip` extracted and checked; prior live checkout and paid delivery observed | Package verified; complete fresh live demonstration still pending |

Optional portfolio polish includes the shared design system, dashboard cards, role-aware shell, and repository screenshots. These do not replace mandatory tests or the academic PDF.
