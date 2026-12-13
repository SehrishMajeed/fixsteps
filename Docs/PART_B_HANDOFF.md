# Part B Teammate Handoff

## Scope boundary
Part A (Customer, Device, Repair Intake/Tracking, History, Notifications, Dashboard, Login/RBAC, Shared UI Shell & Design System) is complete and verified on `feature/part-a`.

Part B belongs to your teammate and covers:
- Inventory CRUD (`Categories`, `Suppliers`, `Products`, `StockLog`)
- Stock adjustments and repair parts consumption (`RepairParts`)
- Low-stock alerts UI
- Repair billing & accessories POS (`Sales`, `SaleItems`)
- Receipt printing and sales reports

## Integration entry points already prepared
1. **`FixSteps/BLL/PartBContracts.cs` (`IPartBModule`)**:
   - `Form CreateInventoryForm()`
   - `Form CreateSalesForm()`
   - `Form CreateReportsForm()`
   - `Form CreateRepairBillForm(int jobId)`
   - `bool UseInRepair(int jobId, int productId, int quantity, Guid operationId)`
   - `int GetLowStockCount()`
   - `decimal GetTodaySalesTotal()`
2. **Database tables ready in `Database/01_schema.sql`**:
   - `Categories`, `Suppliers`, `Products`, `RepairParts`, `Sales`, `SaleItems`, `StockLog`
   - Enforced constraints: non-negative stock, unique repair billing (`RepairJob` → `Sales`), `Delivered` status requires a paid bill.
3. **UI integration hooks**:
   - `MainMDIForm`: Sidebar `PART B · PENDING` items (`Inventory`, `Sales & billing`, `Reports`) call `Pending(...)` and can be wired directly to `IPartBModule`.
   - `RepairDetailsForm`: `Generate bill (Part B)` toolbar button and `Parts & Billing (Part B)` tab (`_service.Parts(id)`).
   - `DashboardForm`: `Low-stock items` `StatCard` already reads live SQL `LowStock` count.
