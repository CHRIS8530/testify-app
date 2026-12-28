# Source audit and TODO review

- Reviewed the original setup/build checklist and traced its history and current state.
- Retired the one-time setup and build notes; kept the chat-log requirement as a privacy-safe project instruction in `CLAUDE.md`.
- Audited source references, frontend imports, API registration, dependency injection, and database model usage. No application code was confirmed unused, so no source code was removed.
- Marked `docs/CODE_REVIEW.md` as a historical snapshot and added a current-facing summary of the limitations recorded in the maintained README, security, and test-strategy documents; kept the original findings unchanged.
- Removed the historical directions for retrieving the exposed credential, while retaining the finding and linking to its incident record.
- Recorded which limitations are accepted for the challenge close-out and bounded future work for the dependency advisory, database restore, PostgreSQL coverage, and OpenAPI documentation.
- Validation for the scope update: documentation-only change; `git diff --check` passes.
- Validation: 187 API tests passed; the frontend production build and lint passed; API and API-test formatting checks passed. Local .NET 10-targeted tests used runtime roll-forward to the installed .NET 11 runtime.
