# Testing, CI and Release Gates

**Status:** Required quality policy.

## Test layers
- Unit tests: domain invariants, application use cases, parsers and state transitions.
- Architecture tests: dependency direction, module boundaries and forbidden references.
- Integration tests: PostgreSQL/Redis adapters, migrations, API behavior and local SQLite persistence.
- Contract tests: OpenAPI, JSON Schema, SignalR event payloads and compatibility.
- Security tests: OAuth state/PKCE handling, authorization, secret redaction, path traversal, archive validation, manifest verification and rollback.
- Runtime QA: Windows launcher startup, process lifecycle, Java detection, loader installation and update recovery.
- Resilience tests: cancellation, retries, source outage, partial download, disk-full and interrupted transactions.

## CI baseline
Every PR must restore deterministically, build applicable projects, run unit and architecture tests, validate contracts/schemas and publish test results with actionable logs.

Windows-specific WPF projects must be built on Windows runners. Keep portable Domain/Application/API tests separable so a cross-platform job can validate them independently where useful.

## CI integrity
- Pin action versions to reviewed major/minor or immutable commit SHAs according to repository policy.
- Use least-privilege workflow permissions.
- Do not expose secrets to untrusted pull-request code.
- Do not suppress warnings or disable tests to make CI green.
- Do not mark skipped tests as passed.
- CI status must correspond to the exact latest PR head SHA.

## Release gates
No public release until all required CI checks pass; security review is complete; OAuth/session and permission tests pass; artifact signature/manifest verification passes; update rollback and user-data preservation tests pass; supported Windows runtime QA passes; licensing/provider compliance is documented; and release signing/recovery procedures are tested.
