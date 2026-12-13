# CS-303 requirement-to-evidence matrix

Source basis: `PROJECT_SPEC.md` and the supplied FixSteps roadmap. A separate teacher-issued rubric was not available for this review. “Code verified” means inspected in source; “test verified” means covered by the isolated SQL suite. Live evidence is identified separately.

| Requirement | Implementation and source | Evidence | Status |
| --- | --- | --- | --- |
| C# WinForms, .NET Framework 4.8 | `FixSteps/FixSteps.csproj`; `Program.cs` | Release build 0 warnings, 0 errors; app launched and signed in | Verified |
| MDI, multi-form navigation | `Forms/Shared/MainMDIForm.cs` (`IsMdiContainer`, `Open`) | Live Dashboard, Inventory, Sales and Reports opened | Verified |
| Custom controls, Dock and Anchor | `Controls/*`; `Helpers/Theme.cs` (`Grid`, `PageHeader`); `MainMDIForm` | Source inspected; normal-size Part B screens viewed | Code and normal UI verified; high-DPI pending |
| OOP, collections, LINQ, events | `BLL/*`, `Models/Entities.cs`, `RepairService.Search`, `SearchTextBox.SearchChanged` | Source inspected; service checks in suite | Code verified |
| Exceptions and Regex | `Helpers/Validator.cs` (`ValidationException`, `Phone`, `IsValidImei`), `BLL/*` | Invalid-input integration checks | Test verified |
| SQL Server and ADO.NET | `DAL/DbHelper.cs` (`Open`, `Table`, `Command`); `Database/01_schema.sql` | Isolated LocalDB test suite | Test verified |
| `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataTable`, `DataGridView` | `DAL/DbHelper.cs`; `Helpers/Theme.Grid` and list forms | Source inspected; live tables viewed | Code and UI verified |
| Parameterized CRUD | `DAL/CustomerRepository.cs`, `DeviceRepository.cs`, `InventoryRepository.cs` | Create, update, search, duplicate and rejection checks | Test verified; manual inventory CRUD pending |
| Device registration and IMEI | `BLL/DeviceService.cs`, `Helpers/Validator.cs` | Luhn, duplicate and persistence checks | Test verified |
| Repair tracking and notifications | `BLL/RepairService.cs`, `DAL/RepairRepository.cs`, `OverviewRepository.cs` | Status, history, notification and rollback checks | Test verified |
| Spare parts, accessories and stock | `InventoryService`, `InventoryRepository`, `BillingRepository.UseInRepair`; `InventoryForm` | Adjustment, low-stock, insufficient stock, retry and cancelled-job checks | Test and normal UI verified |
| Billing and receipt printing | `BillingService`, `BillingRepository`, `ReceiptPrinter` | Totals, duplicate bill and receipt-line checks; live paid accessory receipt and preview | Database test, checkout and preview verified; PDF/physical output pending |
| Sales reports | `Forms/PartB/ReportsForm.cs`, `BillingRepository.SalesList` | Normal-size report opened with live SQL data | UI opened; populated report and printed output pending |
| Source code and SQL scripts | Solution, `Database/01_schema.sql`, `02_seed_data.sql`, `Initialize.ps1` | Tracked files present | Verified; submission ZIP pending |
| Academic PDF report | Requested final deliverable | Student names and roll numbers awaiting verification | Pending |

Optional portfolio polish includes the shared design system, dashboard cards, role-aware shell, and repository screenshots. These do not replace mandatory tests or the academic PDF.
