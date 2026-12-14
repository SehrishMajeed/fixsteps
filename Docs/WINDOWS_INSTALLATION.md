# Windows installation

## Requirements

- Windows 10 or 11
- .NET Framework 4.8
- SQL Server Express LocalDB (`MSSQLLocalDB`)

## Install and start

1. Extract the application package.
2. Open PowerShell in the extracted folder and start LocalDB:

   ```powershell
   SqlLocalDB start MSSQLLocalDB
   ```

3. Initialize the database and fictional sample accounts:

   ```powershell
   powershell -ExecutionPolicy Bypass -File Database\Initialize.ps1
   ```

   Initialization stops if `FixStepsDB` already exists. It will not overwrite a database.

4. Run `FixSteps.exe`. Sign in with the local demonstration account `admin` and password `FixSteps!Demo26`.

The demonstration account is for local evaluation only. Change or remove the seeded accounts before using real shop data.

## Setup scripts

- `Database\01_schema.sql` creates the database schema.
- `Database\02_seed_data.sql` inserts fictional users and sample inventory.
- `Database\Initialize.ps1` initializes `FixStepsDB` only when it does not already exist.
- `Database\Initialize-Showcase.ps1` can initialize the separate `FixStepsShowcase` fictional showcase database on a clean LocalDB instance.

Do not run setup scripts against a database containing real shop data.
