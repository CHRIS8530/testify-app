# Delivery scope and accepted limitations

**Status checked:** December 28, 2026

This records what is accepted for the current challenge delivery and what is deliberately left for separate follow-up. Acceptance here means the limitation does not block this close-out; it does not mean the app has production-grade security, recovery, or test coverage.

## Accepted for this delivery

- The generated OpenAPI document is served at `/openapi/v1.json`, but has only default metadata and limited security and response detail. A richer specification is useful, but is not needed to complete the current app workflow.
- The API suite has 187 passing tests; 14 run against PostgreSQL and the rest use the in-memory provider. This is meaningful coverage, not proof that all PostgreSQL-specific behavior is covered.
- Browser automation uses Chromium. There is no automated browser check against the container stack, no browser test that waits for access-token refresh, and no automated accessibility or load testing.
- Email is mocked. Invitations add members directly, without email; there is no member-list endpoint or screen, and password reset has no working page.
- Rate limiting and logging have known operational limits: the per-IP limit is shared behind the proxy, the sign-in throttle is in memory, failed sign-ins are not recorded, and there is no central alerting.
- Most paginated list responses do not include a total count, and unhandled 500 response bodies are not covered by the error-shape filter.
- Deployment cold-start latency and database backup/restore have not been measured or tested.

These are accepted only for the current challenge/showcase delivery. Do not describe the app as having complete production recovery, security, or quality assurance.

## Added at close-out

- A pull request template now exists in `.github/pull_request_template.md` (brief 3.6).
- The reasoning for the JWT access token plus refresh cookie is written in `docs/SECURITY.md` (brief 3.5).

Still verification work, not yet done: the `API_UPSTREAM` value in Render's dashboard, a check of the live site on the current bundle, a console check for CSP errors, and a cold start measured after the free services have been idle.
## Separate follow-up work

1. **Triage the .NET security advisory.** The current package audit reports high-severity `Microsoft.Bcl.Cryptography` 10.0.2 (GHSA-jhxf-6qff-p2jg) transitively. Identify the parent dependency and a compatible fix or mitigation; verify it with the package audit and required CI before treating the finding as resolved. This is an outstanding security item, not an accepted clean bill of health.
2. **Prove database recovery.** Review the Neon plan's backup and retention guarantees, document a recoverable procedure, and perform a restore test using a disposable isolated branch or database. Verify known data and API health after restore. Do not run a restore experiment against production.
3. **Expand PostgreSQL coverage selectively.** Add tests for specific database-sensitive behavior when changing those areas, prioritizing authorization scope, migrations, constraints, and date handling. Do not turn this into a goal of duplicating every in-memory test.
4. **Improve the OpenAPI contract.** Add a useful title and description, document Bearer authentication, and describe success and error responses. Keep the existing served endpoint; treat this as a bounded API documentation task.
5. **Add quality checks only when there is a concrete need.** Consider other browsers, token refresh in a browser, container-stack browser coverage, accessibility, and load tests as separate, scoped work with explicit acceptance criteria.

The membership, email, password-reset UI, rate-limit, and observability gaps above remain product or operations follow-ups; they are not silently included in this close-out.
