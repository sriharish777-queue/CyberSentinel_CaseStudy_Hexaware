# CyberSentinel
C# console SIEM using ADO.NET and SQL Server. Entity, DAO, service, processing, analytics, utility and presentation layers.

## Setup (Windows / VS Code)
Keep your existing SQL Server database and original appsettings.json locally. The distributed configuration is sanitized; replace YOUR_SQL_SERVER with your SQL Server instance. This project retains the uploaded net11.0 target and package versions. Install the matching SDK and restore packages.

```powershell
dotnet restore CyberSentinel.csproj
dotnet build CyberSentinel.csproj
dotnet run --project CyberSentinel.csproj
dotnet test Tests/CyberSentinel.Tests.csproj
```

Menu 20 runs bounded queues with workers; workers buffer for 50 ms and insert up to 100 events per transaction. Menu 21 displays concurrent client summaries. Menu 22 displays an on-demand SOC dashboard (refresh by selecting 22 again). Event rate is the last-minute average. Unassigned open incidents are used as an acknowledgement proxy because the schema has no acknowledgement timestamp.

## Limitations and verification
Automatic silent-source monitoring and on-call paging are deferred by request. The existing monitor file is not started. Correlation uses retained per-source windows, not a fully incremental per-rule algorithm. The dashboard is not a continuous background display. Event persistence and correlation incident creation are separate transactions; an error after a batch commits can leave events persisted without incidents. Assignment updates analyst and status in one atomic SQL statement. Resolution notes and suppression reasons are not persisted by the original schema. The SQL Server schema and seed data must already exist, including rule subtype columns. No database migration is included. The SDK and SQL Server were unavailable in the editing environment: build, tests, integration, and 5,000 events/sec latency benchmark are unverified. Do not claim full case-study compliance until deferred features and verification are complete.
