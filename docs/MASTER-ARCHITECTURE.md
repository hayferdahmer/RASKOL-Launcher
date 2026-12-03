# RASKOL Launcher — Master Architecture

**Status:** Approved architectural baseline; implementation incomplete  
**Last reviewed:** 2026-12-03

## Product definition
RASKOL Launcher is a Windows-first Minecraft launcher and entry point to the RASKOL ecosystem. It supports ordinary Minecraft use through Microsoft authentication without forcing RASKOL ID; RASKOL online services require the relevant RASKOL identity and permissions. It is both the official RASKOL launcher and a general launcher for independent Minecraft installations and user-created profiles.

## Approved technology baseline
| Concern | Approved choice |
|---|---|
| Desktop language/runtime | C# / .NET 10 LTS |
| Desktop UI | WPF + MVVM |
| Web presentation | WebView2 for selected surfaces only |
| Backend | ASP.NET Core / .NET 10 LTS |
| Public API | REST with URL major versioning |
| Realtime | SignalR |
| Contracts | OpenAPI + JSON Schema + explicit protocol contracts |
| Server database | PostgreSQL, authoritative source of truth |
| Cache/ephemeral coordination | Redis, disposable/rebuildable |
| Local database | SQLite |
| Local secret storage | Windows Credential Manager and/or DPAPI; SQLite stores references only |
| Server architecture | Modular monolith with explicit module contracts |
| Infrastructure | Hybrid API/database/object storage/CDN, independently scalable where justified |

These are approved baselines, not a claim that every component is implemented.

## System context
**Windows client:** presentation, local profile/instance lifecycle, local downloads, local game process management, local metadata and the secure boundary to Windows secret storage.

**RASKOL backend:** RASKOL identity, account links, sessions/devices, permissions, catalog, publishing/moderation, release metadata, compatibility policy, audit events and notifications.

**Artifact delivery:** game assets, libraries, modpacks and launcher releases through authenticated manifests and verified origins. External providers are accessed only through permitted official APIs/mechanisms and applicable terms.

**Minecraft ecosystem:** Vanilla and client mod loaders are client-side integration targets. Paper server plugins are not client loaders. A Paper server does not by itself require Fabric or NeoForge on the client.

## Client architecture
The WPF application uses MVVM. Views must not own business logic, process orchestration, credential handling or direct persistence operations.

Logical modules:
- Shell and navigation
- Account/session presentation
- Instance Manager
- Game Metadata and Loader Adapters
- Java Runtime Manager
- Download Engine
- Update/Recovery Engine
- Local State and Settings
- Diagnostics and logging
- Secure Secret Store adapter
- Game Process Supervisor
- WebView2 presentation bridge

WebView2 is an untrusted presentation boundary. It receives only explicitly exposed, validated capabilities. It must not receive raw tokens, arbitrary filesystem access, unrestricted process launch or unrestricted native bridge methods.

## Backend architecture
Start as a modular monolith. Do not split into microservices until scaling, deployment isolation or team ownership demonstrates a concrete need.

Initial bounded modules: Identity; Authentication; Sessions and Devices; Permissions; Catalog; Modpacks; Publishing; Moderation; Launcher Updates; Game Metadata; Notifications; Audit.

Each module owns its data and exposes application contracts. Other modules must not directly read or mutate its tables. PostgreSQL transactions enforce durable invariants. Redis is for cache, rate limiting, ephemeral coordination and other recoverable data only.

## Dependency direction
- Domain contains business rules and must not depend on UI, API or infrastructure.
- Application contains use cases and ports; it may depend on Domain and stable Contracts.
- Infrastructure implements ports and persistence/provider adapters.
- API is a composition/transport boundary, not the location for domain rules.
- Client UI depends on client-facing application abstractions, not infrastructure internals.
- Cross-module access uses explicit contracts with documented authorization, idempotency, consistency and failure semantics.

## Identity and authorization
Microsoft identity and RASKOL ID are distinct. Microsoft authentication proves control of a Microsoft account and enables the relevant Minecraft Services flow; it does not automatically grant RASKOL permissions.

Use OAuth Authorization Code + PKCE through the system browser. Never collect Microsoft passwords. Treat Microsoft, Xbox Live and Minecraft Services credentials as separate token types with their own audiences, lifetimes and refresh/revocation rules.

Authorization is hybrid RBAC + ABAC. Shared identity does not imply shared permissions across the launcher, catalog and game server. Administrative capabilities are independently scoped.

## Data ownership
- PostgreSQL: authoritative durable server state and transactional records.
- Redis: cache/ephemeral state only; loss must not destroy authoritative business data.
- SQLite: local non-authoritative launcher state, settings, instance metadata and secret references.
- Windows secret storage: actual local credential material.
- Artifact/object storage: immutable artifacts addressed and verified through authenticated metadata.

## Trust and delivery
The root trust key remains offline. Signing responsibilities are separated (release, manifest, repository). Use established secure-update framework principles rather than inventing cryptographic protocols. Metadata must support expiry, rollback/replay protection, key rotation and revocation.

A SHA-256 hash verifies byte identity against a trusted expected value; it does not establish publisher identity or prove content harmless. Mods and loaders can execute code with the Windows user's privileges.

## Update safety
Updates are staged separately from active content, validated before activation and applied transactionally where supported. Preserve saves and user-managed configuration. On failure, restore the previous known-good state. Never treat a partially downloaded artifact as installable.

## Compatibility
REST major version is explicit in the URL (for example, /api/v1). Client compatibility is a separate server policy and is not inferred from the API route. SignalR event contracts and JSON Schemas are versioned independently and tested for compatibility.

## Non-goals for the initial scaffold
The initial scaffold is not production-ready. It does not imply OAuth, authorization, catalog, signed manifests, migrations, update rollback or full loader integration are complete.

## Change control
An architectural change must identify affected decisions and module boundaries, update the decision register and relevant docs, include migration/compatibility and security impact, include automated tests and be delivered in a reviewable PR.
