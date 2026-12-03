# RASKOL Launcher — Implementation Roadmap

**Status:** Active  
**Last updated:** 2026-12-03

## Phase 0 — Repository and build foundation

- [x] Establish repository and architecture baseline
- [x] Create .NET solution and initial project boundaries
- [x] Add initial API health endpoint and WPF shell
- [x] Add CI build/test workflow
- [ ] Verify first CI run and fix all failures

## Phase 1 — Core launcher runtime

- [ ] Instance model and lifecycle
- [ ] Java runtime discovery and management
- [ ] Game version and loader metadata
- [ ] Immutable shared assets/libraries with safe reference tracking
- [ ] Per-instance mods, configs, saves and settings isolation
- [ ] Download queue, retries, resume and integrity verification

## Phase 2 — Identity and security

- [ ] Microsoft OAuth Authorization Code + PKCE
- [ ] Xbox Live / Minecraft Services token exchange and refresh lifecycle
- [ ] RASKOL ID authentication and account linking
- [ ] Device/session management and revocation
- [ ] Local secret-store adapter and threat-model tests

## Phase 3 — Platform API and catalog

- [ ] PostgreSQL schema, migrations and ownership boundaries
- [ ] Redis cache/rate-limit policies
- [ ] API compatibility policy and OpenAPI publication
- [ ] SignalR event contracts and authorization
- [ ] Catalog, modpack publishing and moderation workflows

## Phase 4 — Verified updates and ecosystem

- [ ] Signed metadata and key rotation/revocation
- [ ] CDN/mirror fallback with authenticated hashes
- [ ] Transactional updates and rollback
- [ ] Import/export and backup
- [ ] External provider adapters subject to API terms and licensing

## Release gate

No public release until clean CI, security review, update/rollback tests, authentication tests, and Windows runtime QA pass.
