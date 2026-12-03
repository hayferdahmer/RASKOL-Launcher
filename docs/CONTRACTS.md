# API and Module Contract Rules

**Status:** Approved baseline; contracts are implemented incrementally.

## REST
- All public REST routes include an explicit major version prefix, such as /api/v1.
- OpenAPI is the source artifact for HTTP endpoint documentation and reviewed client generation.
- Breaking changes require a new major API route or a documented compatibility transition.
- Client compatibility is checked independently from route versioning.
- Transport DTOs are separate from persistence/domain entities.

## SignalR
- Hub event names and payloads are versioned contracts, not informal implementation details.
- Every event payload has a documented schema and compatibility policy.
- Events exposing account, device, publishing or moderation data require authenticated and authorized connections.
- Reconnection is not proof that no events were missed; important state must be recoverable through REST snapshots.
- Event IDs/sequence values are used where consumers require deduplication or ordering.

## JSON Schema
- JSON Schema validates externally supplied manifests and structured import metadata.
- Schemas are versioned and tested against valid and invalid fixtures.
- Unknown critical fields and unsupported schema versions fail closed.

## Internal modules
- Modules communicate through explicit application contracts.
- A module must not query or mutate another module's tables directly.
- Shared contracts are reviewed for ownership, authorization, idempotency, consistency and failure semantics.

## Related specifications
See API-DESIGN.md, SYSTEM-MODULES.md and MASTER-ARCHITECTURE.md. The approved technology and versioning choices are recorded in ARCHITECTURE-DECISIONS.md.
