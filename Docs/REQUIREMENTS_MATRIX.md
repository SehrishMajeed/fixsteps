# Requirements and evidence

Evidence labels distinguish source inspection, automated checks and live application observations. Automated coverage does not imply that each workflow was manually completed through the UI.

| Requirement | Implementation | Evidence and status |
| --- | --- | --- |
| Windows Forms desktop application and multi-form navigation | C# 7.3, .NET Framework 4.8, MDI shell | Release build passed; app launch to sign-in verified |
| Customer and device management | Services and parameterized repositories; phone normalization and IMEI validation | CRUD, duplicate rejection and persistence covered by the isolated test suite |
| Repair tracking | Repair jobs, status workflow, history, notifications and concurrency checks | Automated status, rollback, access and persistence checks passed; a prior live balance settlement and paid delivery were observed |
| Inventory and parts | Products, categories, suppliers, stock log, reorder level and repair-part usage | Automated create/read, stock adjustment, insufficient stock and repeat-operation checks passed; complete manual UI CRUD remains unverified |
| Billing and receipts | Accessory and repair sales, saved receipt data, balance settlement and native print preview | Automated billing/settlement checks passed; live receipt preview and reprint observed; PDF/physical output remains unverified |
| Reporting | Date-filtered sales and low-stock information | Populated report and print preview observed; exported print output remains unverified |
| Data safety | Foreign keys, checks, unique indexes, parameterized SQL and transactions | Isolated integration checks passed; application database initialization refuses to overwrite an existing `FixStepsDB` |
| Academic deliverables | Course report and source archive | Private nine-page report is included in the extracted 91-entry archive. Report contribution and instructor statements are present but have not been independently corroborated |

Latest automated evidence and remaining manual checks are recorded in [TEST_RESULTS.md](TEST_RESULTS.md). See [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md) for attribution and provenance limits.
