# RASKOL Launcher — Architecture Baseline

**Status:** Approved baseline; see the master architecture for the complete target design.  
**Last updated:** 2026-12-03

This document is the concise architecture entry point. The detailed source of truth is split into:
- [Master Architecture](MASTER-ARCHITECTURE.md)
- [Architecture Decision Register](ARCHITECTURE-DECISIONS.md)
- [System Modules and Ownership](SYSTEM-MODULES.md)
- [API and Realtime Design](API-DESIGN.md)
- [Database and Persistence Design](DATABASE-DESIGN.md)
- [Identity and Authentication](IDENTITY-AUTH.md)
- [Game Manager](GAME-MANAGER.md)
- [Download and Update Delivery](UPDATE-DELIVERY.md)
- [Testing and CI/CD](TESTING-CI-CD.md)
- [AI Working Guide](AI-WORKING-GUIDE.md)
- [Current Project State](PROJECT-STATE.md)
- [Implementation Roadmap](ROADMAP.md)

## Approved technology decisions
| Area | Decision |
|---|---|
| Windows client | C# / .NET 10 LTS |
| Desktop UI | WPF + MVVM; WebView2 for selected presentation surfaces |
| Backend | ASP.NET Core / .NET 10 LTS |
| API | URL-versioned REST + SignalR |
| Contracts | OpenAPI + JSON Schema + explicit protocol contracts |
| Server persistence | PostgreSQL authoritative; Redis cache/ephemeral only |
| Client persistence | SQLite |
| Secret storage | Windows Credential Manager / DPAPI; SQLite stores references only |
| Architecture | Modular monolith with enforceable module boundaries |

## Implementation status
The initial repository scaffold is a starting point, not a production-ready launcher. Read PROJECT-STATE.md for the verified branch/PR/CI status. Never infer implementation from this target architecture.
