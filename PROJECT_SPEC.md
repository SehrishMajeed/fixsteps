# FixSteps — From broken to fixed.
CS-303 A16. Deadline: 15 December 2026. Source: supplied FixSteps_Project_Plan_and_Roadmap.pdf (20 pages).

## Required Part A
Login with Admin/Counter/Technician permissions; native multi-form shell; real dashboard; customer CRUD/search; device CRUD with unique IMEI and Regex/Luhn; repair intake with sequential unique job number, assignment, estimate/advance/date; allowed status transitions; transactional history and notifications; 30-second refresh; details and repair intake print preview; custom controls; validation; LINQ; exception handling; SQL Server persistence.

## Shared contract
Users, Customers, Devices, RepairJobs, RepairStatusLog, Notifications, Categories, Suppliers, Products, RepairParts, Sales, SaleItems, StockLog. Protect customer/device ownership, unique normalized phones, IMEI and repair billing. No negative stock or repeated stock operations. Monetary values use decimal. Delivered requires a paid bill from Part B.

## Part B deferred
Inventory CRUD, stock adjustments/consumption, low-stock alerts UI, billing, receipt printing, sales reports. Schema and integration entry points only in this delivery. Never attribute work to an absent teammate.

## Decisions overriding roadmap suggestions
- User's blue/neutral design system replaces the older navy/teal PDF palette.
- main is the validated foundation; feature/part-a contains Part A. No develop branch required.
- PBKDF2 salted hashes replace the PDF's simple SHA-256 suggestion.
- No fake stubs or unannounced administrator workflow bypasses.
- Networking/XML web services are optional, excluded from the current milestone.
- The original teacher brief is not separately supplied; mandatory requirements are traced through roadmap section 2.
