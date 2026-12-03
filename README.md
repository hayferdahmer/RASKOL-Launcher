# RASKOL Launcher

A Windows-first Minecraft launcher and platform for the RASKOL ecosystem.

## Project status

**Phase:** Initial implementation  
**Architecture:** Modular monolith with explicit module contracts  
**Client:** C# / .NET 10 LTS, WPF + MVVM, selectively hosted WebView2  
**Backend:** ASP.NET Core / .NET 10 LTS  
**API:** Versioned REST + SignalR  
**Server data:** PostgreSQL (source of truth) + Redis (cache and ephemeral coordination)  
**Client data:** SQLite; secrets remain in Windows Credential Manager / DPAPI

## Repository

Implementation is developed on feature branches and integrated through pull requests. The `main` branch is the stable integration baseline.

## Documentation

Architecture and implementation documentation will be added under `docs/` as the initial foundation is implemented.
