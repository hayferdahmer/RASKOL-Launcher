# Database and Persistence Design

**Status:** Approved storage choices; schemas and migrations are future implementation work.

## PostgreSQL — authoritative server store
PostgreSQL owns durable RASKOL platform state and transactional invariants, including identity, account links, sessions/devices, permissions, catalog, publishing/moderation, release metadata and audit records.

Rules:
- Each module owns its schema/tables and migration history.
- Cross-module table access is prohibited; use module contracts.
- Enforce uniqueness, foreign keys, check constraints and transactional invariants in the database where appropriate.
- Use explicit transaction boundaries and concurrency handling.
- Store timestamps consistently as UTC instants; keep user-facing timezone as presentation data.
- Never store provider access/refresh tokens in plaintext.
- Use least-privilege database roles and separate migration credentials from runtime credentials.
- Backups, restore drills, retention and migration rollback strategy are required before production.

## Redis — disposable supporting store
Permitted uses include cache, rate limiting, short-lived coordination, ephemeral locks and transient task state where loss is recoverable.

Rules:
- Redis is not authoritative for accounts, permissions, publishing ownership or audit history.
- Define TTL, eviction, invalidation and failure behavior for each key family.
- Cache misses and Redis outage must degrade safely to PostgreSQL or controlled service unavailability.
- Never assume cache contents are durable.

## SQLite — local client store
SQLite stores local settings, instance metadata, launcher state, download bookkeeping and references to secrets.

Rules:
- Do not store plaintext OAuth tokens, passwords, private keys or recovery secrets.
- Define schema versioning and migrations.
- Use transactions for local state transitions.
- Enable integrity checks and safe backup behavior.
- Handle concurrent launcher processes explicitly; do not assume one process unless enforced.

## Windows secret storage
Use Windows Credential Manager and/or DPAPI-backed storage according to secret type and lifecycle. SQLite stores opaque references and metadata only. Secret access is isolated behind a narrow adapter and secrets are redacted from diagnostics.

## Artifact storage
Large immutable artifacts belong in object/artifact storage and CDN, not PostgreSQL rows or Redis. Authenticated manifests bind artifact identity, version, size, hash, publisher/signing metadata and permitted mirrors.
