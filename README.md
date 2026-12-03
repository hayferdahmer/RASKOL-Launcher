# RASKOL Launcher

A Windows-first Minecraft launcher and platform for the RASKOL ecosystem.

## Project status

**Phase:** Initial implementation foundation  
**Client:** C# / .NET 10 LTS, WPF + MVVM, selectively hosted WebView2  
**Backend:** ASP.NET Core / .NET 10 LTS  
**API:** Versioned REST + SignalR  
**Server data:** PostgreSQL (source of truth) + Redis (cache and ephemeral coordination)  
**Client data:** SQLite; secrets remain in Windows Credential Manager / DPAPI

The repository is under active development. The initial scaffold and architecture documents are not a production-ready release. See docs/PROJECT-STATE.md for verified implementation, PR and CI status.

## Documentation — start here

1. [AI Working Guide](docs/AI-WORKING-GUIDE.md) — mandatory workflow and context recovery rules.
2. [Current Project State](docs/PROJECT-STATE.md) — implemented, unimplemented, blocked and next.
3. [Master Architecture](docs/MASTER-ARCHITECTURE.md) — system architecture and boundaries.
4. [Architecture Decisions](docs/ARCHITECTURE-DECISIONS.md) — approved decisions and change policy.
5. [Implementation Roadmap](docs/ROADMAP.md) — phased implementation and release gates.

### Technical specifications
- [System Modules](docs/SYSTEM-MODULES.md)
- [API and Realtime Design](docs/API-DESIGN.md)
- [Database Design](docs/DATABASE-DESIGN.md)
- [Identity and Authentication](docs/IDENTITY-AUTH.md)
- [Game Manager](docs/GAME-MANAGER.md)
- [Download and Update Delivery](docs/UPDATE-DELIVERY.md)
- [Security Baseline](docs/SECURITY.md)
- [Contracts](docs/CONTRACTS.md)
- [Testing and CI/CD](docs/TESTING-CI-CD.md)

## Repository workflow

Implementation is developed on feature branches and integrated through pull requests. The main branch is the stable integration baseline. Do not merge a PR until its review and required CI gates are complete and the product owner approves integration.
