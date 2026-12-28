# Source audit and TODO review

- Reviewed the original setup/build checklist and traced its history and current state.
- Retired the one-time setup and build notes; kept the chat-log requirement as a privacy-safe project instruction in `CLAUDE.md`.
- Audited source references, frontend imports, API registration, dependency injection, and database model usage. No application code was confirmed unused, so no source code was removed.
- Validation: 187 API tests passed; the frontend production build and lint passed; API and API-test formatting checks passed. Local .NET 10-targeted tests used runtime roll-forward to the installed .NET 11 runtime.
