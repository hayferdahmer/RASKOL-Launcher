# AI Working Guide — RASKOL Launcher

**Mandatory reading before every task.**  
**Last reviewed:** 2026-12-03

## 1. Source-of-truth order
Before every repository task, read:
1. This file.
2. PROJECT-STATE.md.
3. MASTER-ARCHITECTURE.md.
4. ARCHITECTURE-DECISIONS.md.
5. The task-specific module documents.
6. IMPLEMENTATION-ROADMAP.md and current PR/CI state.

Repository documentation and current GitHub state take precedence over model memory and assumptions. If documents conflict, stop and resolve the conflict; do not choose whichever is convenient.

## 2. Mandatory workflow
Before editing:
- inspect current branch, base branch, open PRs and latest CI;
- read relevant source files and tests;
- identify approved decisions and constraints;
- define a small, testable scope and acceptance criteria;
- check whether another open PR already owns overlapping files or behavior.

During work:
- use a dedicated branch and reviewable PR;
- keep changes focused;
- update documentation in the same PR as behavior changes;
- add/update automated tests;
- never claim a build, test, review or deployment succeeded unless a real result confirms it;
- report blocked checks and exact evidence;
- never invent file contents, SHAs, PR numbers, workflow outcomes or implementation status.

After work:
- inspect the complete diff;
- verify CI on the latest head SHA;
- update PROJECT-STATE.md, roadmap checkboxes and module docs;
- summarize changed files, test evidence, known gaps and next task;
- do not merge unless explicitly authorized.

## 3. Approval and safety boundaries
- Do not merge PRs, publish releases, deploy services, rotate keys or change production settings without explicit approval.
- Do not change approved architecture decisions without explicit approval.
- Do not add credentials, tokens, private keys or production secrets to repository files, issues, logs or examples.
- Do not weaken tests, security gates or integrity checks to make CI green.
- Do not use unofficial authentication bypasses or cracked-account flows.
- Do not redistribute third-party mods/loaders without confirming license and provider terms.
- Never claim hashes/signatures make arbitrary third-party code safe.
- Prefer GitHub-based work and CI evidence over local-machine instructions.

## 4. Engineering rules
- Keep Domain independent from frameworks and infrastructure.
- Keep Application use cases independent from concrete adapters.
- Infrastructure implements ports; API/UI are boundaries.
- Enforce module ownership and dependency direction with tests.
- Use PostgreSQL for authoritative server state; Redis must be disposable/rebuildable.
- Use SQLite only for local launcher state; secrets stay in Windows secret storage.
- Treat WebView2 content as untrusted and expose a narrow capability bridge.
- Use explicit cancellation, timeouts, bounded retries, idempotency and structured diagnostics where appropriate.
- Prefer immutable artifacts and authenticated manifests.
- Preserve user saves/configuration across updates and rollbacks.
- Never put a Paper server plugin in the client-loader pipeline.

## 5. Definition of done
A task is done only when acceptance criteria are met, relevant tests are added and pass, architecture boundaries remain valid, security/failure behavior is considered, docs and roadmap/state are updated, CI passes on the exact latest PR head SHA (or remaining failure is explicitly documented as a blocker), and no unapproved changes are included.

## 6. Required reporting
Every progress report distinguishes:
- Implemented: confirmed files/commits/PR changes.
- Verified: actual CI/test/review evidence and exact SHA.
- Not implemented: planned work not yet present.
- Blocked: concrete failure and evidence.
- Next: one immediate task with acceptance criteria.

Avoid vague statements such as “everything is ready” unless repository state and verification prove them.
