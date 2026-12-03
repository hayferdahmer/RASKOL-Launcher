# Download, Artifact Trust and Transactional Updates

**Status:** Target security design; implementation pending.

## Artifact sources
Use a unified provider abstraction for RASKOL artifact/catalog repository, RASKOL CDN and verified mirrors, permitted Modrinth/CurseForge integrations, manual user imports and future providers behind adapters.

Use official APIs and supported mechanisms. Confirm API access, rate limits, attribution, licensing and redistribution rights before implementing a provider. Do not mirror or repackage third-party artifacts without permission.

## Authenticated metadata
Artifact metadata binds at minimum artifact identifier/version, byte size and cryptographic hash, source/publisher provenance, target Minecraft/loader/runtime constraints, manifest/schema version, signing key identity, metadata expiry and allowed mirrors/source policy.

A hash is meaningful only when the expected hash comes from trusted authenticated metadata. Fail closed if trusted metadata is unavailable or verification fails.

## Download engine
Required behavior: bounded concurrency and queue priorities; retry with bounded exponential backoff and jitter; resumable downloads only when range semantics and partial-file validation permit; timeout/cancellation; disk-space checks; temporary partial files; hash/size verification before promotion; per-source diagnostics without credential leakage.

## Mirror fallback
Fallback is allowed only across approved sources and only when bytes match the authenticated manifest. Never silently accept a different hash because the primary source failed. If all sources fail verification or are unavailable, stop installation and report a recoverable error.

## Transactional update lifecycle
1. Resolve and authenticate update metadata.
2. Create isolated staging area.
3. Download required artifacts to temporary paths.
4. Verify size, hash, signature/metadata and compatibility.
5. Prepare transaction plan and preserve user data.
6. Activate using atomic filesystem operations where supported.
7. Verify resulting installation.
8. Commit transaction state and retain rollback material according to policy.
9. On failure, restore previous known-good state and report the failure.

The launcher updater must be independently updateable (bootstrapper/updater boundary) so the running launcher can be safely replaced on restart.

## Data preservation
Never overwrite player saves or user-managed configuration as an incidental part of an update. Official profile files may be managed under explicit policy, but user data remains separately owned and backed up.

## Key lifecycle
Keep the root trust key offline. Separate release, manifest and repository signing roles. Define rotation, revocation, expiry and recovery procedures before production. Prefer established secure-update frameworks and vetted libraries over custom cryptographic formats.
