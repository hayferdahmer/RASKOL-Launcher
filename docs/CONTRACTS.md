# API and Module Contract Rules

**Status:** Initial baseline

## REST

- All public REST routes include an explicit major version prefix, such as `/api/v1`.
- OpenAPI is the source artifact for HTTP endpoint documentation and client generation.
- Breaking changes require a new major API route or a documented compatibility transition.
- Client compatibility is checked independently from route versioning.

## SignalR

- Hub event names and payloads are versioned contracts, not informal implementation details.
- Every event payload must have a documented schema and compatibility policy.
- Events that expose account, device, publishing or moderation data require authenticated and authorized connections.
- Reconnection must not be treated as proof that no events were missed; important state must be recoverable through REST snapshots.

## JSON Schema

- JSON Schema validates externally supplied manifests and structured import metadata.
- Schemas must be versioned and tested against valid and invalid fixtures.
- Unknown critical fields and unsupported schema versions fail closed.

## Internal modules

- Modules communicate through explicit application contracts.
- A module must not query or mutate another module's tables directly.
- Shared contracts must be reviewed for ownership, authorization, idempotency and failure semantics.
