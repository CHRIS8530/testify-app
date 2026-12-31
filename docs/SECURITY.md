# Testify Security Documentation

This describes the code as it is today: what it protects, how, and what it does not. It is updated when the code changes. Where a claim depends on tests, the test class is named. The reasoning behind each change is in `docs/DECISIONS.md` (Decisions 29, 32 to 37, 55 to 59 and 61). Current package-audit status below was checked December 28, 2026.

## OWASP Top 10: where we stand

| Risk | Status | What we do, and what is missing |
|---|---|---|
| A01 Broken Access Control | Addressed, with test-coverage limits | Project routes check the signed-in user's project role. `AuthorizationTests` covers project access, nested reads, and selected write permissions. `ResultAccessTests` covers a cross-project result update; `DefectProjectScopeTests` covers cross-project defect update and delete. These tests do not exercise every route and HTTP-method combination or every mismatched parent/child ID. The earlier cross-project result-update flaw was fixed in PR #110. Missing: an admin role. |
| A02 Cryptographic Failures | Partly | Passwords use bcrypt (cost 10). Refresh and password reset tokens are random 256 bit values stored as SHA-256 hashes. HTTPS redirection and HSTS are on. Missing: key rotation and a secrets manager. |
| A03 Injection | Addressed | Entity Framework Core parameterises every query and no user input is concatenated into SQL. React escapes rendered values. |
| A04 Insecure Design | Partly | Access tokens last 15 minutes, refresh tokens rotate, roles follow least privilege. Missing: a formal threat model, detection of a stolen refresh token being reused, account lockout. |
| A05 Security Misconfiguration | Partly | Security headers are set on the API and by nginx on the web app, CORS only allows the configured origins (never `*`), five methods and two headers, and the API refuses to start without its secrets. Missing: `AllowedHosts` is `*`. |
| A06 Vulnerable Components | Partly | The previously reported `Microsoft.OpenApi` advisory is no longer reported. The current .NET audit finds high-severity transitive `Microsoft.Bcl.Cryptography` 10.0.2 (GHSA-jhxf-6qff-p2jg). Both the full and production frontend `npm audit` checks reported zero vulnerabilities on December 28, 2026. CI blocks high-severity production npm findings and reports development-tool findings; Dependabot proposes updates weekly. React Router 7.18.8 was merged in PR #128, whose four required checks passed. |
| A07 Authentication Failures | Partly | Password rules, short lived JWT access tokens, an httpOnly, Secure, SameSite Strict refresh cookie limited to `/api/v1/auth`, and single use reset tokens that expire after 1 hour. Covered by `TokenSecurityTests`. Failed sign ins are throttled per email (5 within 15 minutes, then 429). Missing: multi factor authentication, and a block that survives an API restart. |
| A08 Software and Data Integrity | Partly | Changes reach main through pull requests with required checks, the frontend installs from the lockfile (`npm ci`), and the schema changes through migrations. Missing: signed commits and artifact signing. |
| A09 Logging and Monitoring | Partly | Writes and sign in events go to an audit log (who, what, which project, IP address, when). Missing: failed sign ins are not recorded, there is no central logging or alerting, and the IP address is the proxy's when deployed behind one. |
| A10 Server Side Request Forgery | Not applicable | The server makes no outgoing requests based on user input. |

## Authentication and sessions

- Registration takes an email, a username (3 to 50 characters) and a password of at least 8 characters with an uppercase letter, a digit and a special character. Passwords are hashed with bcrypt, cost 10.
- Login returns a JWT access token (HS256, 15 minutes, issuer and audience checked) and sets the refresh token cookie (7 days, httpOnly, Secure, SameSite Strict, path `/api/v1/auth`). The browser keeps the access token in memory, never in localStorage.
- `POST /auth/refresh` reads the cookie, retires the used token, issues a new one and returns a new access token and the user. `POST /auth/logout` revokes the token and clears the cookie. Only SHA-256 hashes of tokens are stored.
- Password reset: `forgot-password` always answers 200, so it does not reveal which emails are registered. The token is valid for 1 hour, works once, and a successful reset revokes every session. Emails are currently mocked and written to the server log.

## Why a JWT access token plus a refresh cookie

The brief asks me to justify how sessions are handled, so here is what I chose and why.

**The choice.** Signing in gives the browser a short-lived JWT access token that lasts 15 minutes and is kept in memory only. A separate refresh token lives in an httpOnly, Secure, SameSite Strict cookie that is only sent to `/api/v1/auth`. The server stores just a SHA-256 hash of it and swaps it for a new one every time it is used.

**Why not keep the JWT in localStorage?** Any script running on the page can read localStorage, so a single XSS bug would hand an attacker a credential. A token held in memory disappears when the tab closes, and because it expires after 15 minutes, a stolen one is not worth much.

**Why not use a cookie for everything?** A cookie that the browser sends on every request opens the door to CSRF. My API calls use an `Authorization` header, which the browser never adds by itself. The cookie only goes to the auth endpoints, and SameSite Strict narrows that further.

**Why not one long-lived JWT?** It cannot be taken back before it expires. The refresh token is stored on the server, so logging out or resetting a password can revoke it straight away.

**What this costs me.**
- A page reload loses the in-memory token, so the app asks `/auth/refresh` for a new one when it loads.
- SameSite Strict needs the web app and the API to share one site. That is why nginx proxies `/api` (Decision 52).
- If a used refresh token is replayed it is rejected, but that does not end the user's other sessions.
- XSS can still use the in-memory token while the page is open. The Content Security Policy and React's escaping are what defend against that, not where the token is stored.

I checked these points against `AuthController`, `AuthContext`, the nginx config and `TokenSecurityTests`. I have not tested a cross-site request in a browser.
## Authorization

- Each project has one owner, the user who created it. Others can be invited as editor or viewer.
- Viewers can read. Editors can also create, change and delete test cases, runs, results and defects. Only the owner can change or delete the project and invite or remove members.
- A defect can only be raised from a failed result of a run in the same project.
- The audit log endpoint returns entries for your own actions and for projects you own.
- A signed in user can tell whether a project id exists (404 versus 403). Ids are random GUIDs.

## Input validation

- The server validates email, username and password rules, required titles and names, and the allowed values for priority, severity, run status, defect status and test result. Invalid values return 400 with a code.
- The register form checks the same rules as the server (username length, password length, uppercase, digit and special character) and shows the same messages.
- Responses are JSON and the frontend renders values through React, which escapes them.

## CORS

Allowed origins come from `CORS_ALLOWED_ORIGINS` (comma separated). The API stops at startup if it is missing or contains `*`. Credentials are allowed, because the refresh cookie needs them. Only GET, POST, PUT, PATCH and DELETE and the Content-Type and Authorization headers are allowed. CORS is enforced by browsers, so this narrows what a web page can do and does not stop other kinds of client. Behind the nginx proxy the browser calls the API on its own origin, so CORS is not used there. It still applies when the web app runs on another address, such as local development on port 5173.

## Rate limiting

A global limit of 100 requests per minute per IP address (AspNetCoreRateLimit). Behind a proxy every client shares the proxy's address until forwarded headers are configured, so this limit is weak on its own. Sign in has a second limit that does not depend on addresses: after 5 failed attempts for an email within 15 minutes, further attempts for that email get 429 with the code `TOO_MANY_ATTEMPTS`, even with the right password. A successful sign in clears the count, and unknown emails are counted too, so the response does not reveal whether an account exists. The counts are kept in memory, so they reset when the API restarts and are not shared between instances. Someone who knows an email can block it for up to 15 minutes by failing on purpose. Registration has no stricter limit.

## Security headers

The web app (nginx) sends `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Strict-Transport-Security` and a `Content-Security-Policy` that only allows its own origin for scripts, connections and frames. Styles also allow `unsafe-inline`, because the React code uses inline style attributes. HSTS is ignored by browsers over plain http, so it only takes effect on Render. Every API response includes:

- `Strict-Transport-Security: max-age=31536000; includeSubDomains`
- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `X-XSS-Protection: 1; mode=block` (legacy)
- `Content-Security-Policy: default-src 'self'`
- `Referrer-Policy: strict-origin-when-cross-origin`

## Secrets and configuration

The API reads `ConnectionStrings__DefaultConnection` (or `DATABASE_URL`), `JWT_SECRET` and `CORS_ALLOWED_ORIGINS` from configuration: user secrets locally, environment variables when deployed. The frontend reads `VITE_API_URL`. Nothing secret is committed, `.env` is not tracked, and the API refuses to start when a required value is missing. The JWT secret in `docker-compose.yml` and `.env.example` is a local development default only.

## Testing

The 187 API tests (xUnit) cover authorization, the audit log, token handling, input validation, CORS and hardening fixes. They run on every pull request and the checks are required before merging. Fourteen tests use real PostgreSQL in a container; the browser tests run in CI. Not covered yet: rate limiting and many behaviors that differ between the in-memory and PostgreSQL providers.

## Known limitations

- A current .NET dependency audit reports a high-severity advisory for transitive `Microsoft.Bcl.Cryptography` 10.0.2 (GHSA-jhxf-6qff-p2jg). The production and full frontend dependency audits reported zero vulnerabilities on December 28, 2026. Recheck both ecosystems' advisories when dependency updates are reviewed.
- The OpenAPI document at `/openapi/v1.json` is served without signing in, in every environment, so anyone can read the list of endpoints.
- A refresh token that is reused after rotation is rejected, but this does not end the user's other sessions.
- SameSite Strict needs the frontend and the API to share a site. In the container stack nginx proxies `/api`, so the browser sees one origin and the refresh cookie is sent. If the API were called directly from another site, the cookie would not be sent.
- The database is on Neon and is reached over TLS with a password. A `DATABASE_URL` that says `sslmode=require` and `channel_binding=require` is enforced (`DatabaseUrlTests`). I have not set an IP allow list and have not reviewed Neon's own access controls. The production string lives only in the Render dashboard, and local development uses a separate Neon `dev` branch with its own string in user secrets. The API and web app are deployed on Render and the browser flow has been verified.
- Invitations add the member straight away. No invitation email is sent, and the password reset email is mocked.
- Tokens that existed before they were hashed stopped working when that change was deployed.

### Past incident: committed database credential

A live database connection string, password included, was committed to `api/appsettings.json` on 24 September 2026 and was visible in the public repository from then on. The password worked for 13 days, until the database was deleted on 7 October 2026. The string was removed from the code on 14 October 2026 and scrubbed from the git history on 15 and 16 October 2026. GitHub may still serve the old commits by their exact hash until GitHub Support purges them, but the password no longer works. Full write-up: Decision 29 in `docs/DECISIONS.md`.

## Reporting a vulnerability

Please open a private security advisory on GitHub: https://github.com/CHRIS8530/testify-app/security/advisories

Do not open public issues for security findings.
