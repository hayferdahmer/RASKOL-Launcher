# Security Baseline

**Status:** Approved security principles; implementation incomplete.  
**Last updated:** 2026-12-03

## Identity and authentication
- Microsoft authentication uses OAuth Authorization Code with PKCE through the system browser.
- Never collect or store a Microsoft account password.
- Microsoft, Xbox Live and Minecraft Services tokens have distinct issuers, audiences, lifetimes and refresh/revocation rules.
- RASKOL ID is a separate platform identity. Microsoft authentication alone does not grant RASKOL permissions.
- Linking identities requires proof of control and explicit server-side policy checks.

## Local secrets
- Store refresh/access tokens only in Windows Credential Manager or DPAPI-protected storage according to secret type and lifecycle.
- SQLite stores secret references and non-secret metadata only.
- Never write tokens, authorization codes, passwords or private keys to logs, crash reports or analytics.

## Trust and signing
- Keep the root trust key offline.
- Separate release, manifest and repository signing roles.
- Use established update-framework principles (expiry, rollback/replay protection, key rotation and revocation); do not invent cryptographic protocols.
- Verify artifact hashes against authenticated metadata before activation. A hash alone does not establish publisher identity.

## Third-party content
Mods and loaders can execute code with the Windows user's privileges. Signatures and hashes prove integrity/provenance, not benign behavior. Show source and trust information, isolate staging, and require explicit consent for risky imports.

## Server boundaries
- PostgreSQL is authoritative; Redis data must be recoverable.
- Apply least privilege to database roles, API credentials and signing identities.
- Keep secrets out of source control and use environment/secret-provider configuration.
- Administrative actions require authorization, audit records and stronger confirmation for sensitive operations.
- WebView2 is an untrusted presentation boundary with a narrow, validated bridge.

## Dependency security and CI findings
NuGet audit remains enabled and security warnings are treated as build failures. The initial CI Restore failure exposed:
- GHSA-v5pm-xwqc-g5wc in Microsoft.OpenApi 2.0.0. The fixed 2.x line begins at 2.7.5.
- GHSA-2m69-gcr7-jv3q affecting SQLitePCLRaw.lib.e_sqlite3 versions through 2.1.11.

The remediation pins Microsoft.OpenApi 2.7.5 and SQLitePCLRaw bundle/core 2.1.14, alongside current compatible .NET 10 servicing packages. This is a proposed remediation until CI confirms the resolved dependency graph and full build. Do not suppress advisories to obtain a green build.

Advisories:
- https://github.com/advisories/GHSA-v5pm-xwqc-g5wc
- https://github.com/advisories/GHSA-2m69-gcr7-jv3q

## Current implementation gaps
Authentication, authorization policies, key management, signed manifests, audit events and rate limiting are not yet implemented. Do not expose this scaffold as a production service until these controls and security tests are complete.
