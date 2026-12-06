# Infrastructure

Code that talks to the **outside world**: database, file system, real-time connections.

Planned:
- `Data/`          — `AppDbContext` (EF Core + SQLite), `AddDatabase()`, `Configurations/` (one per entity), migrations, seed data
- `Notifications/` — `NotificationHub` used by the live (SSE) notifications stream

Rule: slices use these services; the services know nothing about slices.
