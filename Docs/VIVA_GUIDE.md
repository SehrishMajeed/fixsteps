# FixSteps live demonstration and viva guide

Open with: “FixSteps helps a mobile repair shop register a device, track repair work, manage parts, bill accurately, and hand the device back with an audit trail.” Use fictional records in a fresh test database. Keep `FixStepsDB` and existing shop data untouched.

## Demonstration sequence

1. Sign in as Admin. Show the live dashboard and explain that counts come from SQL queries in `OverviewRepository`.
2. Add a fictional customer and device. Try an invalid IMEI, then a valid test IMEI. `Validator.IsValidImei` checks format and Luhn; database constraints prevent duplicates.
3. Create a repair with estimate, advance, expected date and technician. Show the job number and intake print preview.
4. Move the job through Diagnosing, In Repair and Ready for Pickup. Show `RepairStatusLog`, timeline and notification. Try an invalid transition.
5. Adjust stock on an accessory or part; show the movement log and low-stock signal. Use a part on the active repair and confirm a retry with the same operation ID does not deduct again.
6. Open repair billing. Show parts, labor, discount, advance, amount paid and balance. Save the bill, inspect receipt preview, collect the remaining balance from Receipt History, and reprint the updated receipt. Mark Delivered only after the balance reaches zero.
7. Make a separate accessory sale. Open Reports and apply a date range. Explain that “Billed total” includes unpaid balances.
8. Sign out; sign in as Technician and show that customer and billing writes are denied by `Access.Require`.

## Architecture answers

- **Why three layers?** Forms handle interaction; BLL services validate roles and business rules; DAL repositories execute parameterized SQL through `DbHelper`. This keeps SQL out of forms and makes tests possible without UI automation.
- **OOP and custom controls:** `Customer`, `Device` and `RepairJob` model records. `SearchTextBox`, `StatusBadge`, `RepairTimeline` and `StatCard` package repeatable behavior and rendering.
- **ADO.NET:** `DbHelper.Open` creates `SqlConnection`; repositories use `SqlCommand` and parameters; `DbHelper.Table` uses `SqlDataAdapter` to fill `DataTable`, which screens bind to `DataGridView`.
- **Collections, LINQ and events:** The checkout cart is a `List<SaleLineItem>`; `RepairService.Search` and reports use LINQ; `SearchTextBox.SearchChanged` is an event raised after a debounce timer.
- **MDI and layout:** `MainMDIForm.IsMdiContainer` hosts screens. Shared forms and controls use `Dock` and `Anchor` for resizing.
- **Transactions:** Repair status/history/notification changes and stock/billing operations use SQL transactions so related records commit or roll back together.
- **Password security:** `Passwords.cs` uses salted PBKDF2-SHA256 hashes. Demo credentials in the seed are for fictional local test data only.
- **Originality and reuse:** Explain the code and its limitations personally. The Microsoft reference-assembly package is a build dependency. Product references informed layout and workflows; they were not copied. AI assistance should be disclosed if university rules require it. See `THIRD_PARTY_NOTICES.md`.

Do not claim that a printed sheet, high-DPI layout or full manual workflow passed unless it was checked live. The teacher's supplied rules are preserved in `Docs/reference/teacher_rules.png`; explain the implemented automated reporting and receipt generation as the chosen advanced feature.
