# RASKOL Launcher — Current Project State

**Last verified:** 2026-12-03  
**Repository:** hayferdahmer/RASKOL-Launcher  
**Default branch:** main

## Verified GitHub state
- Initial foundation PR #1: https://github.com/hayferdahmer/RASKOL-Launcher/pull/1
- PR #1 branch: feat/initial-foundation; open Draft; base main.
- PR #1 head at initial CI review: 03856c5e3c9a387013af4e8e55ee6ad473e94fea.
- Documentation/dependency PR #2: https://github.com/hayferdahmer/RASKOL-Launcher/pull/2
- PR #2 branch: docs/architecture-source-of-truth; open Draft; base feat/initial-foundation.
- PR #2 latest head at this state update: 4d634e7f53c9c73276e3fe849035720c300a087f.
- PR #2 intentionally depends on PR #1 and must not be merged independently to main before the foundation PR is resolved.
- CI run for the PR #2 branch head: https://github.com/hayferdahmer/RASKOL-Launcher/actions/runs/47040650155. It was in progress when this file was updated; do not report it as passing until the completed result is inspected.

## Diagnosed initial CI failure
Detailed logs for initial run https://github.com/hayferdahmer/RASKOL-Launcher/actions/runs/47039720451 were retrieved. Restore failed because NuGet audit warnings were treated as errors:
- NU1903: Microsoft.OpenApi 2.0.0 was affected by GHSA-v5pm-xwqc-g5wc (fixed 2.x line begins at 2.7.5).
- NU1903: SQLitePCLRaw.lib.e_sqlite3 2.1.11 was affected by GHSA-2m69-gcr7-jv3q (the advisory affects versions through 2.1.11).

PR #2 updates the dependency baseline:
- Microsoft.AspNetCore.OpenApi 10.0.15
- Microsoft.OpenApi 2.7.5, explicitly referenced by the API project
- EF Core / EF Core SQLite 10.0.15
- Microsoft.Extensions.Caching.StackExchangeRedis 10.0.15
- Npgsql EF Core provider 10.0.4
- SQLitePCLRaw bundle/core 2.1.14, explicitly referenced by the local data project

NuGet audit remains enabled; no advisory suppression or warning downgrade was introduced. The dependency fix is proposed until CI confirms the resolved graph and full build.

## Documentation source of truth
PR #2 adds:
- Master architecture and approved decision register.
- Mandatory AI working guide and current project state.
- System module ownership map.
- API/realtime, database, identity/authentication, game manager, update/delivery, testing/CI specifications.
- Expanded README navigation, architecture, contracts, roadmap and security documents.

Before every task, an AI agent must read AI-WORKING-GUIDE.md, PROJECT-STATE.md, MASTER-ARCHITECTURE.md, ARCHITECTURE-DECISIONS.md, relevant module docs, ROADMAP.md and live PR/CI state. Repository documentation and GitHub state outrank model memory.

## Present in PR #1 (not yet merged)
- .NET 10 solution and initial project boundaries.
- ASP.NET Core API with a versioned health endpoint.
- Initial PostgreSQL/Redis registration and local compose file.
- WPF shell and SQLite persistence boundary.
- Basic Domain architecture boundary test.
- Initial Windows GitHub Actions workflow.
- Initial architecture/security/contracts/roadmap documents.

## Not yet implemented / not production-ready
- Microsoft OAuth Authorization Code + PKCE.
- Xbox Live and Minecraft Services token exchange/refresh lifecycle.
- RASKOL ID, account linking, permissions and device/session revocation.
- Full PostgreSQL schema, migrations, repository/query behavior and transaction policies.
- Redis cache/rate-limit implementation and invalidation policy.
- SignalR hubs, authorization and durable event recovery.
- Catalog, modpack publishing and moderation.
- Java runtime discovery and management.
- Game instance lifecycle and safe shared-asset reference tracking.
- Vanilla/Fabric/NeoForge/Forge/Quilt adapters and version metadata.
- Download queue, resume, integrity verification and provenance.
- Signed release metadata, key rotation/revocation, secure launcher updater and rollback.
- Full diagnostics, Windows runtime QA, packaging and release automation.

## Active blockers and risks
1. PR #2 dependency remediation has not yet been validated by a completed CI run.
2. WPF and Windows-specific projects must be built/tested on Windows runners; portable backend/domain tests should remain independently runnable where practical.
3. Initial scaffold still requires review of project references, package versions, configuration defaults, secret handling and solution build.
4. The scaffold is not production-ready; security-critical capabilities remain unimplemented.

## Immediate next actions
1. Inspect CI for the latest PR #2 head SHA.
2. Fix any remaining restore/build/test failures without suppressing audit or weakening tests.
3. Review PR #1 and PR #2 together for dependency order, overlapping files and architecture contradictions.
4. Once the foundation is green and reviewed, start the first functional slice: Game Instance domain model and lifecycle tests.

## Update rule
Update this file in every PR that materially changes implementation status, active blockers, branch/PR ownership or next steps. Record verification timestamp and exact head SHA. Roadmap checkboxes alone are not evidence of completion.
