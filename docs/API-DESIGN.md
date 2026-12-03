# Backend API and Realtime Design

**Status:** Approved protocol baseline; endpoint catalog is implemented incrementally.

## REST conventions
- Base path: /api/v1.
- JSON request/response payloads use explicit DTOs; do not expose EF entities.
- Use standard HTTP semantics and consistent problem-details error responses.
- Validate input at the boundary and enforce authorization in application/domain policy paths, not only in UI.
- Mutating operations define idempotency behavior where clients may retry.
- Pagination, sorting and filtering have bounded limits.
- Do not leak internal exception details, tokens, secrets or private infrastructure data.

## API version and client compatibility
The major API version is part of the URL. Client compatibility is a separate capability/policy endpoint and response contract. It should communicate supported client range, minimum required version, recommended version, release channel and whether an update is mandatory. The server must not infer API compatibility from a launcher marketing version.

## SignalR
Use SignalR for realtime notifications, task progress and state-change hints. REST remains the recovery/snapshot mechanism. Reconnection does not guarantee delivery of every event.

Hub requirements:
- authenticate connections;
- authorize subscriptions and group membership server-side;
- validate payload sizes and rate limits;
- avoid sending secrets or unnecessary personal data;
- define event names, payload schemas and compatibility policy;
- include event IDs or sequence/version information where consumers need deduplication/order;
- reconnect clients by fetching authoritative state through REST.

## OpenAPI and JSON Schema
Publish OpenAPI for REST endpoints. Version JSON Schemas for external manifests and structured imports. Keep SignalR event schemas in the protocol contract catalog. Validate schemas with positive and negative fixtures. Generated clients must be reproducible and reviewed.

## Planned endpoint groups
System health/readiness; client compatibility and release channels; authentication/session/device lifecycle; account linking; permissions/capabilities; catalog and pack discovery; publishing/moderation; game/loader metadata; notifications and audit-safe user activity.

These are planned groups, not claims that endpoints already exist.
