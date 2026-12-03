# RASKOL Launcher — Current Project State

**Last verified:** 2026-12-03  
**Repository:** hayferdahmer/RASKOL-Launcher  
**Default branch:** main

## Verified GitHub state
- Initial foundation PR: https://github.com/hayferdahmer/RASKOL-Launcher/pull/1
- PR #1 branch: feat/initial-foundation
- PR #1 head observed during review: 03856c5e3c9a387013af4e8e55ee6ad473e94fea
- PR #1 is open and Draft; it targets main.
- Initial PR contains the .NET solution scaffold, API health endpoint, WPF shell, local data boundary, initial infrastructure registration, four baseline docs and Windows CI.
- Initial CI run: https://github.com/hayferdahmer/RASKOL-Launcher/actions/runs/47039720451
- Job “Build and Test (.NET 10)” completed with failure. Setup and checkout succeeded; Restore failed; Build and Test were skipped.
- Exact restore diagnostic was not available from the retrieved job summary when this state was recorded. Do not guess the cause. Retrieve detailed logs or reproduce in CI before changing package versions/project configuration.

## Current documentation work
A separate documentation/source-of-truth branch is being prepared from the initial foundation branch. It must remain a Draft PR until expanded architecture and decision register are reviewed, project state and AI guide are present, CI restore failure is diagnosed rather than hidden, and the documentation diff is checked against approved choices.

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
1. CI Restore failure: root cause not yet established. No package downgrade or warning suppression is approved as a workaround.
2. WPF and Windows-specific projects must be built/tested on Windows runners; portable backend/domain tests should remain independently runnable where practical.
3. Initial scaffold still requires review of project references, package versions, configuration defaults, secret handling and solution build.
4. The scaffold is not production-ready; security-critical capabilities remain unimplemented.

## Immediate next actions
1. Retrieve detailed Restore failure output for the latest PR #1 head.
2. Fix the root cause in a focused commit and rerun CI.
3. Complete the source-of-truth documentation PR and verify consistency with decisions 24–31.
4. Review PR #1 and the documentation PR together for overlapping files and architecture contradictions.
5. Only after the foundation is green and reviewed, start the first functional slice: Game Instance domain model and lifecycle tests.

## Update rule
Update this file in every PR that materially changes implementation status, active blockers, branch/PR ownership or next steps. Record verification timestamp and exact head SHA. Roadmap checkboxes alone are not evidence of completion.
