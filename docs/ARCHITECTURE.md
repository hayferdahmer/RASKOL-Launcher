# RASKOL Launcher — Architecture Baseline

**Status:** Initial implementation baseline  
**Last updated:** 2026-12-03

## Product scope

RASKOL Launcher is a Windows-first Minecraft launcher and an entry point to the RASKOL ecosystem. It supports official Microsoft/Minecraft authentication and RASKOL identity, multiple game loaders, isolated instances, curated and user-published modpacks, and verified artifact delivery.

## Technology decisions

| Area | Decision |
|---|---|
| Windows client | C# / .NET 10 LTS |
| Desktop UI | WPF + MVVM; WebView2 only for selected presentation surfaces |
| Backend | ASP.NET Core / .NET 10 LTS |
| API | URL-versioned REST + SignalR |
| API contracts | OpenAPI + JSON Schema + explicit event/module contracts |
| Server persistence | PostgreSQL is the source of truth |
| Ephemeral/cache | Redis; never the sole copy of critical data |
| Client persistence | SQLite |
| Secret storage | Windows Credential Manager / DPAPI; SQLite stores references/metadata only |
| Architecture | Modular monolith with enforceable module boundaries |

## Initial solution boundaries

- **Contracts:** transport DTOs and stable public contract types.
- **Domain:** business rules; no infrastructure or framework dependencies.
- **Application:** use cases and orchestration; depends on domain abstractions.
- **Infrastructure:** PostgreSQL, Redis and external-system adapters.
- **API:** HTTP endpoints, OpenAPI and real-time transport.
- **Client.Core:** launcher orchestration and client-side application abstractions.
- **Client.Data:** local SQLite persistence.
- **Client.UI:** WPF presentation and MVVM composition.

## Dependency rules

1. Domain must not reference Application, Infrastructure, API or UI.
2. Application may reference Domain and Contracts, but not concrete infrastructure.
3. Infrastructure implements application/domain abstractions.
4. API is a composition root; it must not become the home of business rules.
5. UI must call application-facing client services, never access secret stores or game files directly from view code.
6. Cross-module access must use explicit contracts. No direct reads/writes into another module's tables.

## API compatibility

Public routes are versioned in the URL (for example, `/api/v1`). Client compatibility is a separate policy and must not be inferred from the API route version. Breaking contract changes require a new API version or a documented migration window.

## Data ownership

PostgreSQL owns durable server-side state and transactional invariants. Redis is disposable and rebuildable. SQLite owns local launcher state, not server identity or authoritative account permissions.

## Delivery model

The launcher updater and game-instance updater must use staging, integrity verification and atomic activation where supported. Failed updates must restore the previous known-good state without overwriting user saves or user-managed configuration.
