# System Modules and Ownership

**Status:** Target module map; many modules are not implemented yet.

## Windows client modules
| Module | Owns | Must not own |
|---|---|---|
| Shell/UI | Navigation, views, view models, presentation state | Game rules, tokens, raw persistence |
| Client Application/Core | Use cases, orchestration, client-facing ports | WPF controls, SQL details |
| Accounts | Account selection and account lifecycle orchestration | Microsoft password collection |
| Secret Store | Windows-protected secret read/write/delete | UI state or account policy |
| Instance Manager | Instance metadata, lifecycle and per-instance layout | Authoritative catalog permissions |
| Game Metadata | Minecraft version and loader compatibility metadata | Artifact trust root |
| Java Runtime Manager | Runtime discovery, selection and verification | Arbitrary system-wide mutation |
| Loader Adapters | Loader-specific installation metadata and steps | Cross-instance shared-state mutation |
| Download Engine | Queue, retry, resume, hash verification and staging | Trust decisions without authenticated metadata |
| Update/Recovery | Transaction plans, activation and rollback | User save/config overwrite |
| Process Supervisor | Launch arguments, process lifecycle and exit diagnostics | Secret exposure in command lines/logs |
| Diagnostics | Redacted logs, support bundles and health state | Secret/token capture |

## Backend modules
| Module | Responsibility |
|---|---|
| Identity | RASKOL user identity and identity lifecycle |
| Authentication | Provider authentication orchestration and credential metadata |
| Sessions & Devices | Server-side sessions, device records and revocation |
| Permissions | RBAC roles, ABAC policies and scoped grants |
| Catalog | Discoverable official/user-published content metadata |
| Modpacks | Pack versions, dependencies and compatibility metadata |
| Publishing | Submission workflow and publisher ownership |
| Moderation | Review decisions, policy enforcement and appeal/audit trail |
| Launcher Updates | Client release channels, compatibility and update metadata |
| Game Metadata | Supported Minecraft versions/loaders/runtime metadata |
| Notifications | User-facing and realtime notification state |
| Audit | Security/admin event records and actor/action context |

## Shared infrastructure
PostgreSQL persistence/migrations; Redis cache/rate limiting/ephemeral coordination; artifact/object storage; CDN and verified mirror adapters; observability; vetted cryptographic metadata verification.

## Cross-module contract requirements
Every contract defines owner and consumers, request/response or event schema/version, authorization and actor context, idempotency/retry behavior, transaction/consistency guarantees, timeout/cancellation/failure semantics, and audit/privacy classification.

## Dependency restrictions
No module may access another module's database tables directly. Cross-module workflows use contracts or explicitly designed domain events. Avoid synchronous circular module dependencies. Use outbox/inbox when durable cross-module event delivery is required.
