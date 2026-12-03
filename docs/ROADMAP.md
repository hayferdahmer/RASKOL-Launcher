# RASKOL Launcher — Implementation Roadmap

**Status:** Active  
**Last updated:** 2026-12-03

Roadmap checkboxes reflect verified repository work only. Current branch/PR/CI evidence and blockers are maintained in PROJECT-STATE.md.

## Phase 0 — Repository and build foundation
- [x] Establish repository and initial .NET solution scaffold (PR #1; not merged)
- [x] Add initial API health endpoint and WPF shell (scaffold only)
- [x] Add baseline CI workflow
- [x] Establish architecture source-of-truth documentation in the documentation PR (pending PR review)
- [ ] Resolve security-audit restore failures and obtain green CI on the latest PR head
- [ ] Review the complete foundation diff and merge only after explicit approval

## Phase 1 — Core launcher runtime
- [ ] Instance domain model and lifecycle invariants
- [ ] Java runtime discovery and management
- [ ] Game version and loader metadata
- [ ] Immutable shared assets/libraries with safe reference tracking
- [ ] Per-instance mods, configs, saves and settings isolation
- [ ] Download queue, retries, resume and integrity verification
- [ ] Game process supervision and diagnostics

## Phase 2 — Identity and security
- [ ] Microsoft OAuth Authorization Code + PKCE
- [ ] Xbox Live / Minecraft Services token exchange and refresh lifecycle
- [ ] RASKOL ID authentication and account linking
- [ ] Device/session management and revocation
- [ ] Local secret-store adapter and threat-model tests
- [ ] RBAC + ABAC policy enforcement and audit events

## Phase 3 — Platform API and catalog
- [ ] PostgreSQL schema, migrations and module ownership boundaries
- [ ] Redis cache/rate-limit policies and failure behavior
- [ ] API compatibility policy and OpenAPI publication
- [ ] SignalR event contracts, authorization and recovery
- [ ] Catalog, modpack publishing and moderation workflows

## Phase 4 — Verified updates and ecosystem
- [ ] Signed metadata and key rotation/revocation
- [ ] CDN/mirror fallback with authenticated hashes
- [ ] Transactional updates and rollback
- [ ] Import/export and backup
- [ ] External provider adapters subject to API terms and licensing
- [ ] Bootstrapper and launcher self-update

## Release gate
No public release until clean CI, security review, authentication/authorization tests, signed-manifest verification, update/rollback tests, user-data preservation tests, Windows runtime QA and provider/license review pass.
