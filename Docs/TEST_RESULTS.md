# Verification record

## Automated verification

The latest recorded Release build completed with **0 warnings and 0 errors**. `Tests/Run-Integration.ps1` passed **76/76** checks against isolated LocalDB database `FixStepsTests_20261214171544`. The existing `FixStepsDB` was not reinitialized.

These are the existing recorded results. The final documentation-only changes did not trigger a rebuild or test rerun.

The suite covers validation and access rules; customer and device CRUD; repair intake, transitions, history and persistence across fresh service/database connections; inventory product creation and stock changes; repair-parts consumption; accessory and repair billing; receipt data; balance settlement; and delivery authorization after full payment.

The successful automated run verifies service/database behavior, not every screen operation or a Windows application restart.

## Live application evidence

- On isolated fictional data, an accessory sale and saved receipt preview/reprint were observed. A SQL check confirmed the paid total and stock decrement.
- On isolated fictional data, an existing repair's Rs. 3,500 balance was settled, zero balance was confirmed in the saved receipt data, and the repair was moved to `Delivered` with a handoff remark. This was not a new customer-to-delivery flow from the first UI form.
- The standalone demo executable launched to the FixSteps sign-in window. Credentials were not submitted during this verification, so successful sign-in and navigation are not claimed.
- Genuine showcase screenshots document the populated dashboard, customer/device records, repair workspace, inventory, checkout, receipt history and reports. The showcase data is fictional.
- Populated screens were visually reviewed at 150% scaling. In a separate attempt against `FixStepsShowcase`, the Customers screen opened but an always-on-top SimpleTimer window covered the primary controls; no new records were created in that attempt.
- `FixSteps-Windows-v1.0.0.zip` was assembled from the existing Release executable and configuration without rebuilding. Its nine entries include the executable, configuration, SQL schema/seed/showcase scripts, setup scripts, installation guide and third-party notices. The archive extracted successfully; its executable was launched and reached the sign-in window. The package is not a published GitHub release.

## Not verified

- A complete new customer-to-device-to-repair-to-delivery workflow through the UI, including manual inventory create/edit, adjustment and part consumption.
- Receipt export to Microsoft Print to PDF or physical printing. The application's print preview is not evidence that output was produced.
- Record persistence after closing and restarting the desktop application.
- Fresh installation on a second Windows computer.

These remaining actions require an operator at the Windows application: create an isolated test database and fictional records; exercise the forms and stock/billing flow; use **Print** and select **Microsoft Print to PDF**, save and open the resulting PDF; restart the app and confirm the records remain; and repeat setup on a separate Windows machine. Do not use production shop data.
