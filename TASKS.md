# Release acceptance status

FixSteps v1.0.0 is published as a GitHub prerelease, not a stable release. The recorded automated baseline remains 76/76 checks passed and a Release build with 0 warnings and 0 errors; neither was rerun for these documentation-only changes.

| Gate | Evidence / status |
| --- | --- |
| Published Windows package | ZIP integrity and SHA-256 verified; package extracted and executable launched. |
| Sign-in and basic navigation | Signed in with the seeded demo account and opened Customers from the Navigate menu. |
| Customer-to-paid-delivery workflow | Not verified end to end through the UI. |
| Inventory CRUD and repair-parts consumption | Automated service/database coverage exists; full manual UI acceptance remains unverified. |
| Receipt PDF output | Print preview was observed; PDF creation and opening were not verified. |
| Persistence after application restart | Not verified through the desktop application. |
| Setup on a second Windows computer | Not verified. |
| Logo and screenshot distribution rights | Not confirmed; do not promote the prerelease to stable until resolved. |

See [Docs/TEST_RESULTS.md](Docs/TEST_RESULTS.md) for evidence, release integrity details and acceptance limits.
