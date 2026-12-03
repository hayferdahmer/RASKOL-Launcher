# Architecture Decision Register

**Status:** Living source of truth  
**Last reviewed:** 2026-12-03

This register records decisions explicitly confirmed by the product owner. Exploratory discussion is not automatically approval. Earlier planning choices whose historic numbering is ambiguous are grouped by topic rather than assigned invented IDs.

## Confirmed decisions 24–31
| ID | Decision | Approved choice | Consequence |
|---|---|---|---|
| 24 | Server database | PostgreSQL + Redis | PostgreSQL is authoritative; Redis is cache/ephemeral coordination and never the sole durable source. |
| 25 | Local database | SQLite | Stores local metadata/settings/instance state and secret references, never plaintext OAuth tokens. |
| 26 | Windows client technology | C# + .NET 10 LTS | Primary Windows client language/runtime. |
| 27 | Desktop UI | WPF + MVVM + WebView2 | WPF/MVVM is the native shell; WebView2 is restricted to selected presentation surfaces. |
| 28 | Backend technology | ASP.NET Core + .NET 10 LTS | Backend uses the .NET platform. |
| 29 | Client/backend communication | REST + SignalR | REST for request/response; SignalR for realtime notifications/status/events. gRPC is deferred until a demonstrated need. |
| 30 | API versioning | Hybrid | Major API version in URL plus independent client compatibility policy. |
| 31 | Contract strategy | OpenAPI + JSON Schema + Protocol Contracts | Contracts cover REST, SignalR events and internal module interactions. |

## Other approved product and security constraints

### Product and game management
- Windows is the initial client platform.
- Product is both the official RASKOL launcher and a general Minecraft instance launcher.
- Multi-loader architecture: Vanilla, Fabric and NeoForge are initial targets; Forge and Quilt are supported through extensible adapters/roadmap.
- Instances are isolated for mods, configuration, saves and settings. Shared immutable assets/libraries/Java may be reused with safe reference tracking.
- Official and user-created profiles coexist. Official profiles may require updates; user profiles follow configurable update policy.
- Catalog includes official and moderated user-published packs. Manual import supports relevant mod, resource-pack, shader-pack and pack formats with validation and provenance tracking.
- Provider integration is adapter-based and subject to provider API terms and redistribution licenses.
- A Paper server plugin is not a client mod loader requirement.

### Delivery and updates
- Stable is the default update channel; Beta and Canary remain architectural options.
- Official profiles may require updates; user profiles have configurable notification/confirmation/automatic update behavior.
- Failed updates restore a known-good prior state without overwriting user saves or user-managed configuration.
- Delivery is hybrid (RASKOL repository, CDN/mirrors and permitted external providers).
- Mirror fallback is allowed only when downloaded bytes match authenticated trusted metadata. Resume/retry is supported; unverifiable content fails closed.

### Identity and security
- Microsoft and RASKOL identity are hybrid: ordinary Minecraft use may authenticate through Microsoft without RASKOL ID; RASKOL services require RASKOL identity.
- Multiple Microsoft accounts may be managed in one launcher. Do not infer that multiple RASKOL IDs are permitted.
- Microsoft ↔ RASKOL linking is flexible but requires proof of control and server-side policy checks.
- Token storage is combined: Windows Credential Manager/DPAPI for secrets; SQLite stores metadata/references only.
- Microsoft OAuth uses Authorization Code + PKCE via system browser; never collect Microsoft passwords.
- Root trust key is offline; signing roles are separated. Apply established update-framework principles and do not invent cryptographic protocols.
- Permissions use RBAC + ABAC. Launcher and server share identity but have separately scoped permissions.
- Server architecture is a modular monolith initially; infrastructure components can scale independently without premature microservices.
- Device/session management, revocation and auditability are required platform capabilities.
- Offline mode is limited to previously installed/local gameplay under local policy; it must not fabricate Microsoft credentials or bypass official authentication.

## Decision change policy
A decision can be changed only with explicit product-owner approval. The PR changing it must include previous and proposed decision, reason/trade-offs, affected code/data/API/security boundaries, migration/compatibility plan, tests and documentation updates.

## Open decisions
Unresolved details must be recorded in PROJECT-STATE.md and discussed before implementation. Do not silently convert a recommendation or default into an approved decision.
