# RASKOL Launcher — Current Project State

**Last verified:** 2026-12-03  
**Repository:** hayferdahmer/RASKOL-Launcher  
**Default branch:** main

## Pull requests and branches
- PR #1 — Initial foundation: https://github.com/hayferdahmer/RASKOL-Launcher/pull/1
  - Branch: feat/initial-foundation
  - Base: main
  - Status: open, Draft
  - Initial head reviewed: 03856c5e3c9a387013af4e8e55ee6ad473e94fea
- PR #2 — Architecture source of truth and dependency remediation: https://github.com/hayferdahmer/RASKOL-Launcher/pull/2
  - Branch: docs/architecture-source-of-truth
  - Base: feat/initial-foundation
  - Status: open, Draft
  - Last branch head inspected: d71966a287158fb8ad9477758c11c370aa804808
  - PR #2 depends on PR #1 and must not be merged independently to main before the foundation PR is resolved.

Always inspect the live PR head SHA and Actions state before continuing; a SHA recorded here is a historical checkpoint, not a substitute for live GitHub state.

## CI findings and dependency remediation
Initial CI run https://github.com/hayferdahmer/RASKOL-Launcher/actions/runs/47039720451 failed at Restore because NuGet audit warnings were treated as errors:
- NU1903: Microsoft.OpenApi 2.0.0 was affected by GHSA-v5pm-xwqc-g5wc (fixed 2.x line begins at 2.7.5).
- NU1903: SQLitePCLRaw.lib.e_sqlite3 2.1.11 was affected by GHSA-2m69-gcr7-jv3q (the advisory affects versions through 2.1.11).

The first remediation attempt on head d71966a287158fb8ad9477758c11c370aa804808 removed those two NU1903 findings but then failed with NU1605: Microsoft.AspNetCore.OpenApi 10.0.15 requires Microsoft.OpenApi >= 2.13.0 and < 3.0.0, while the direct pin was 2.7.5.

The current proposed dependency set therefore uses:
- Microsoft.AspNetCore.OpenApi 10.0.15
- Microsoft.OpenApi 2.13.0, explicitly referenced by the API project (satisfies the package dependency and is above the advisory's patched 2.x floor)
- EF Core / EF Core SQLite 10.0.15
- Microsoft.Extensions.Caching.StackExchangeRedis 10.0.15
- Npgsql EF Core provider 10.0.4
- SQLitePCLRaw bundle/core 2.1.14, explicitly referenced by the local data project

NuGet audit remains enabled; no advisory suppression or warning downgrade was introduced. The current proposed set is not verified until CI passes Restore, Build and Test on the live PR head.

## Documentation source of truth
PR #2 adds the master architecture, architecture decision register, AI working guide, project state, module map, API design, database design, identity/authentication, game manager, update/delivery and testing/CI documentation. It also expands README navigation, architecture, contracts, roadmap and security documents.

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
1. The updated Microsoft.OpenApi 2.13.0 pin and SQLitePCLRaw 2.1.14 graph must be verified by a new CI run.
2. WPF and Windows-specific projects must be built/tested on Windows runners; portable backend/domain tests should remain independently runnable where practical.
3. Initial scaffold still requires review of project references, package versions, configuration defaults, secret handling and solution build.
4. The scaffold is not production-ready; security-critical capabilities remain unimplemented.

## Immediate next actions
1. Inspect CI for the live PR #2 head SHA.
2. Fix any remaining restore/build/test failures without suppressing audit or weakening tests.
3. Review PR #1 and PR #2 together for dependency order, overlapping files and architecture contradictions.
4. Once the foundation is green and reviewed, start the first functional slice: Game Instance domain model and lifecycle tests.

## Update rule
Update this file in every PR that materially changes implementation status, active blockers, branch/PR ownership or next steps. Record verification timestamp and the last inspected commit SHA. Roadmap checkboxes alone are not evidence of completion.
