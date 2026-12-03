# RASKOL Launcher — Current Project State

**Last verified:** 2026-12-03  
**Repository:** hayferdahmer/RASKOL-Launcher  
**Default branch:** main

## Verified GitHub state
- Initial foundation PR: https://github.com/hayferdahmer/RASKOL-Launcher/pull/1
- PR #1 branch: feat/initial-foundation
- PR #1 head observed during initial CI review: 03856c5e3c9a387013af4e8e55ee6ad473e94fea
- PR #1 is open and Draft; it targets main.
- Initial CI run: https://github.com/hayferdahmer/RASKOL-Launcher/actions/runs/47039720451
- Job “Build and Test (.NET 10)” completed with failure. Setup and checkout succeeded; Restore failed; Build and Test were skipped.

## Diagnosed initial CI failure
Detailed job logs were retrieved. Restore failed because NuGet audit warnings were treated as errors:
- NU1903: Microsoft.OpenApi 2.0.0 was affected by GHSA-v5pm-xwqc-g5wc (fixed 2.x line begins at 2.7.5).
- NU1903: SQLitePCLRaw.lib.e_sqlite3 2.1.11 was affected by GHSA-2m69-gcr7-jv3q (the advisory affects versions through 2.1.11).

A documentation/foundation follow-up branch updates the dependency baseline:
- Microsoft.AspNetCore.OpenApi 10.0.15
- Microsoft.OpenApi 2.7.5, explicitly referenced by the API project
- EF Core / EF Core SQLite 10.0.15
- Microsoft.Extensions.Caching.StackExchangeRedis 10.0.15
- Npgsql EF Core provider 10.0.4
- SQLitePCLRaw bundle/core 2.1.14, explicitly referenced by the local data project

NuGet audit remains enabled; no advisory suppression or warning downgrade was introduced. The dependency fix is a proposed change until CI on the updated PR head confirms the resolved graph and build.

## Current documentation work
Branch: docs/architecture-source-of-truth  
Base: feat/initial-foundation

The branch adds the master architecture, architecture decision register, AI working guide, project state, module map, API design, database design, identity/authentication, game manager, update/delivery and testing/CI documentation. It also expands the existing architecture, contracts, roadmap and security documents.

This branch must remain Draft until its full diff is reviewed and CI passes. It is intentionally based on PR #1 so the documentation and dependency baseline can be reviewed together with the scaffold; it must not be merged independently onto main before the foundation PR is resolved.

## Present in initial foundation PR (not yet merged)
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
1. The dependency remediation has not yet been validated by a new CI run. The initial failure is diagnosed; the proposed versions must be verified by NuGet restore and the full build.
2. WPF and Windows-specific projects must be built/tested on Windows runners; portable backend/domain tests should remain independently runnable where practical.
3. Initial scaffold still requires review of project references, package versions, configuration defaults, secret handling and solution build.
4. The scaffold is not production-ready; security-critical capabilities remain unimplemented.

## Immediate next actions
1. Open a Draft documentation/source-of-truth PR from docs/architecture-source-of-truth to feat/initial-foundation.
2. Inspect its complete file diff and confirm the security dependency graph through CI.
3. Fix any remaining restore/build/test failures without suppressing audit or weakening tests.
4. Review PR #1 and the follow-up PR together for overlapping files and architecture contradictions.
5. Only after the foundation is green and reviewed, start the first functional slice: Game Instance domain model and lifecycle tests.

## Update rule
Update this file in every PR that materially changes implementation status, active blockers, branch/PR ownership or next steps. Record verification timestamp and exact head SHA. Roadmap checkboxes alone are not evidence of completion.
