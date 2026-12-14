# Implementation milestones
1. Inspect roadmap, environment, skills and references; establish .NET Framework 4.8 build and actual SQL connectivity.
2. Shared foundation on main: schema/seed, models/contracts, theme, connection helper, reproducible setup. Gate: clean build + schema initialization/connectivity.
3. feature/part-a: secure login, customer/device CRUD. Gate: valid/invalid inputs, duplicate phone/IMEI, foreign keys, permissions, persistence.
4. Repair workflow/history/notifications/dashboard. Gate: atomic intake/status update, illegal transitions, assignment, 30-second refresh, paid-delivery gate.
5. Intake printing, visual review, resizing and handoff. Gate: actual launch, genuine screenshots, print preview and targeted regression checks.
6. Commit verified milestones; document blockers precisely and publish only after applicable gates pass.

Time priority: mandatory correctness first, then visual polish; no optional networking.
