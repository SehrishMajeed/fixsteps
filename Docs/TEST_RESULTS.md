# Verification record

## Automated verification

The latest recorded Release build completed with **0 warnings and 0 errors**. `Tests/Run-Integration.ps1` passed **76/76** checks against isolated LocalDB database `FixStepsTests_20261214171544`. The existing `FixStepsDB` was not reinitialized.

These are the existing recorded results. The final documentation-only changes did not trigger a rebuild or test rerun.

The suite covers validation and access rules; customer and device CRUD; repair intake, transitions, history and persistence across fresh service/database connections; inventory product creation and stock changes; repair-parts consumption; accessory and repair billing; receipt data; balance settlement; and delivery authorization after full payment.

The successful automated run verifies service/database behavior, not every screen operation or a Windows application restart.

## Live application evidence

- On isolated fictional data, an accessory sale and saved receipt preview/reprint were observed. A SQL check confirmed the paid total and stock decrement.
- On isolated fictional data, an existing repair's Rs. 3,500 balance was settled, zero balance was confirmed in the saved receipt data, and the repair was moved to `Delivered` with a handoff remark. This was not a new customer-to-delivery flow from the first UI form.
- During this review, the published package's extracted executable accepted the seeded `admin` / `FixSteps!Demo26` credentials and opened the Dashboard. The Navigate menu opened Customers, where six fictional records were visible. No new customer, device or repair was created in this check.
- Genuine showcase screenshots document the populated dashboard, customer/device records, repair workspace, inventory, checkout, receipt history and reports. The showcase data is fictional.

## Published Windows prerelease

- GitHub release `v1.0.0` is published as a prerelease and targets commit `ca697b11deaeb3262c60cb6060184468edb8dc18`. It has not been promoted to stable.
- The Windows asset is [FixSteps-Windows-v1.0.0.zip](https://github.com/SehrishMajeed/fixsteps/releases/download/v1.0.0/FixSteps-Windows-v1.0.0.zip). Its SHA-256 is `E5D3EE25A0814FB2110017F8819DAD7D257DE769164536C2BD4842993A155626`.
- The nine-entry archive was read and extracted successfully. It contains the executable and configuration, SQL schema/seed/showcase scripts, database setup scripts, installation guide and third-party notices. The packaged executable hash matches the existing Release executable. Database initialization stops rather than overwriting an existing `FixStepsDB`.

## Not verified

- A complete new customer-to-device-to-repair-to-paid-delivery workflow through the UI, including manual inventory create/edit/delete, adjustment and part consumption.
- Receipt export to Microsoft Print to PDF or physical printing. The application's print preview is not evidence that output was produced.
- Record persistence after closing and restarting the desktop application.
- Fresh installation on a second Windows computer.

These remaining acceptance checks require interactive form operations and a real PDF print target. Do not use production shop data. Distribution rights for the logo and screenshots also remain unconfirmed; keep the GitHub release marked as a prerelease.
