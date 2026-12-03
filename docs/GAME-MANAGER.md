# Game Manager and Minecraft Integration

**Status:** Target behavior; initial scaffold only.

## Instance model
Each game instance has a stable launcher-owned identifier and an explicit Minecraft version, loader profile, Java requirement, directory layout and update policy.

Instances isolate mods and loader-specific files, configuration, saves/worlds, resource packs/shader packs, and per-instance settings/launch options.

Immutable shared assets, libraries and verified Java runtimes may be reused across instances. Shared content must be content-addressed or otherwise integrity-identified, reference-tracked and safe to garbage-collect only when no live instance or transaction references it.

Deleting an instance must never delete shared files still used elsewhere. User saves and user-managed configuration require explicit preservation/backup behavior.

## Loader adapters
Use a common adapter contract for loader metadata resolution, compatibility checks, install planning and verification.

Initial targets: Vanilla, Fabric and NeoForge. Architectural extension points: Forge, Quilt and future loaders.

Do not hardcode loader-specific behavior throughout the UI or generic instance lifecycle. Adapters own provider-specific details and expose normalized results.

## Paper server compatibility
Paper plugins are server-side plugins. A Paper server does not inherently require a Fabric/NeoForge client. Only explicitly documented server-required client mods may affect the client profile.

## Java Runtime Manager
Resolve the Java runtime required by the selected Minecraft version/loader. Prefer launcher-managed, verified runtimes where policy allows. Validate executable identity/version and architecture. Do not silently download or execute arbitrary runtime installers.

## Metadata and compatibility
Game/loader metadata must be versioned, source-attributed and integrity-checked. Distinguish Minecraft version, loader name/version, Java major/runtime constraints, modpack manifest schema and RASKOL API client compatibility.

## Lifecycle safety
Instance creation/import/update/deletion should be explicit state transitions. Use staging and recoverable operations. Interrupted operations must be detectable and safely resumed or rolled back. Validate imported archives against path traversal, archive bombs, unexpected executable content and unsupported formats.

## Formats and provenance
Support relevant .jar, .zip and .mrpack import use cases with format-specific validation. Do not automatically execute unknown installers. Track source, publisher, version, hash, license metadata where available and user consent. Hash/signature verification does not prove a mod is safe to execute.
