# FixSteps
**From broken to fixed.**

CS-303 A16 desktop application for a mobile repair and accessories shop.

## Stack and architecture
C# 7.3 · Windows Forms · .NET Framework 4.8 · Microsoft SQL Server · ADO.NET.
Forms → BLL services → DAL repositories → SQL Server. Shared native controls and design tokens keep screens consistent.

## Setup
1. Install Visual Studio with .NET desktop development and .NET Framework 4.8 targeting support, or use a .NET SDK with the included Microsoft reference-assembly NuGet package to compile the net48 target.
2. Install SQL Server Express LocalDB or SQL Server Express. Start LocalDB with `SqlLocalDB start MSSQLLocalDB`.
3. Run `powershell -File Database/Initialize.ps1`. It refuses to modify an existing FixStepsDB. For an Express instance, pass `-Server '.\SQLEXPRESS'`.
4. Edit the centralized `FixSteps/App.config` connection string if using another SQL Server instance. Integrated authentication is the default.
5. Open `FixSteps.sln` in Visual Studio, or run `dotnet build FixSteps.sln -c Release`.
6. Launch `FixSteps/bin/Release/net48/FixSteps.exe` directly; this is a .NET Framework application.

Fictional local demo accounts: `admin`, `technician`, `counter`; password for each: `FixSteps!Demo26`. These are public demo credentials, never production accounts. Passwords are stored as independently salted PBKDF2-SHA256 hashes.

## Scope and status
Shared foundation is in progress. Part A implementation and validation are tracked in TASKS.md.
Part B inventory, billing and sales reports are pending teammate implementation. No collaborator has been invited.
See PROJECT_SPEC.md, PLAN.md and Docs/TEST_RESULTS.md for scope and actual evidence.

## Branches
`main`: shared foundation. `feature/part-a`: Part A implementation. Private repository; preserve existing history.

## References
One focused review of [ShopManagementApp](https://github.com/Bhavesh-png/ShopManagementApp), [winforms-inventory-management](https://github.com/adeeshperera/winforms-inventory-management), [warehouse-management-system](https://github.com/IanChristopherTandog/warehouse-management-system) and [Mobile-shop-management-system-project](https://github.com/shiamshajibb/Mobile-shop-management-system-project). No third-party project source was copied. Implementation is original; schema starts from the user-supplied roadmap and adds integrity constraints.
