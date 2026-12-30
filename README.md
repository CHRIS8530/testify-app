# Testify

![CI](https://github.com/CHRIS8530/testify-app/actions/workflows/ci.yml/badge.svg)

Testify is a lightweight test run and defect tracker. You create projects, write test cases, run a selection of them and record Pass, Fail or Blocked, raise defects from failed results, and see a dashboard per project. The API is C# on .NET 10 with PostgreSQL, the web app is React with TypeScript.

Built for an AI-assisted engineering challenge. Every significant decision is recorded in [docs/DECISIONS.md](docs/DECISIONS.md) and the security model in [docs/SECURITY.md](docs/SECURITY.md).

**Status:** every core feature in the brief works end to end locally and the app is deployed over HTTPS on Render. The API and web app are separate services, with the database in Neon. See Deployment and Known Limitations below.

## What you can do

- **Register and sign in.** The access token lives in memory only and lasts 15 minutes. A refresh token in an httpOnly cookie renews it, and it rotates on every use.
- **Projects.** Create a project, list your projects, open one. The creator is the owner. Other users can be invited as editor or viewer (through the API, there is no screen for it yet).
- **Test cases.** Title, preconditions, steps, expected result and priority (Low, Medium, High, Critical). Create, edit and delete.
- **Test runs.** Create a run from a chosen set of test cases, mark each one Pass, Fail, Blocked or Not run, add notes, and watch the pass rate update. A run can be completed and reopened.
- **Defects.** Raise a defect from a failed result on a run. Each has a severity and a status (Open, In Progress, Resolved, Closed) and links back to its test case and run. The Defects tab lists them and filters by status.
- **Dashboard.** Per project: total test cases, runs completed, the pass rate of the latest run, open defects by severity, and the most recent defects.

## Architecture

```mermaid
flowchart LR
  Browser["Browser: React and TypeScript, built with Vite"]
  API["ASP.NET Core API under /api/v1"]
  DB[("PostgreSQL")]
  Browser -->|"JSON over HTTP with a Bearer access token"| API
  API -->|"EF Core, parameterised queries"| DB
  Browser -.->|"httpOnly refresh cookie, auth endpoints only"| API
```

- The browser talks only to the API. The API address comes from `VITE_API_URL`.
- Every project endpoint checks the signed in user's role on that project (owner, editor or viewer). No token gives 401, an unknown project 404, not enough access 403.
- The pass rate is calculated in one place (`api/Services/RunStats.cs`) so the run list, the run page and the dashboard always agree.
- Writes are recorded in an audit log. Schema changes go through EF Core migrations, which are applied when the API starts.

## Tech stack

| Part | What |
|---|---|
| API | C#, .NET 10, ASP.NET Core controllers, Entity Framework Core |
| Database | PostgreSQL (Neon) |
| Web | React 19, TypeScript, Vite, React Router 7.18.8, plain CSS |
| API tests | xUnit, 187 tests: 173 use the in-memory database and 14 use PostgreSQL in a Testcontainers container |
| Browser tests | Playwright (Chromium), 8 tests, run locally and in CI |
| CI | GitHub Actions |

## Run it locally

You need the .NET 10 SDK, Node 22, and a PostgreSQL database (a local one, or a Neon branch kept for development, separate from the one the deployed app uses).

**1. Store the API secrets with user secrets.** They live in your user profile, outside the repo, and only load in the Development environment. Replace the placeholders with your own values, and never commit them.

```bash
cd api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=<host>;Port=5432;Database=<db>;Username=<user>;Password=<password>;SSL Mode=Require"
dotnet user-secrets set "JWT_SECRET" "<a long random string>"
```

**2. Start the API.** Migrations are applied when it starts.

```bash
cd api
dotnet run
```

It listens on `http://localhost:5137`.

**3. Start the web app.** In a second terminal:

```bash
cd frontend
npm ci
npm run dev
```

Open `http://localhost:5173`. The API address comes from `frontend/.env.development`.

Press Ctrl+C in each terminal to stop. If `dotnet run` fails because `Testify.Api.exe` is locked, a previous run was not stopped properly. Restart the computer, or use `dotnet run --no-build`.

## Configuration

Nothing environment-specific is baked into the code. Settings come from configuration.

| Name | Used by | What it is |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | API | The PostgreSQL connection string. The API stops at startup if neither this nor `DATABASE_URL` is set. |
| `DATABASE_URL` | API | A `postgres://` or `postgresql://` URL, used when no connection string is set. This is the form Neon hands out. `sslmode` and `channel_binding` in the URL are honoured. Use the direct (not pooled) connection string. |
| `JWT_SECRET` | API | The key that signs access tokens. |
| `CORS_ALLOWED_ORIGINS` | API | Comma separated list of web app addresses allowed to call the API, never `*`. Development gets `http://localhost:5173` from `api/appsettings.Development.json`. Every other environment must set it. |
| `RATE_LIMIT_PER_MINUTE` | API | Requests allowed per minute per IP address. 100 when it is not set. The browser tests raise it, because they make many requests from one address. |
| `VITE_API_URL` | Web app | The API address, origin only, for example `http://localhost:5137`. Development reads it from `frontend/.env.development`. The app stops at startup if it is missing. In the container it is `/`, the same origin. |
| `API_UPSTREAM` | Web app container | Where nginx forwards `/api/` to, for example `http://api:8080`. Read when the container starts. |

## Tests and CI

The test levels, what each covers and what is not covered are in [docs/TEST_STRATEGY.md](docs/TEST_STRATEGY.md).

**API tests** (187 tests, xUnit: 173 on the in-memory database and 14 on a real PostgreSQL in a container):

```bash
dotnet test api.tests
```

They cover authorization, the audit log, token handling, input validation, CORS, the pass rate rule, run summaries and the dashboard. New API behaviour is written test first. The 14 PostgreSQL tests need Docker: without it they skip on a laptop, and in CI a missing Docker fails the run.

**Web app checks:**

```bash
cd frontend
npx tsc -b
npm run lint -- --deny-warnings
npm run build
```

`tsc -b` checks the app and also the browser test files.

**Browser tests** (8 Playwright tests, Chromium). They run against a throwaway copy of the API that uses an in-memory database, so the real database is never touched. In a fresh terminal, start that API:

```powershell
cd api
$env:ASPNETCORE_ENVIRONMENT = "Test"
$env:ASPNETCORE_URLS = "http://localhost:5137"
$env:JWT_SECRET = "<any long random string, only for this run>"
$env:CORS_ALLOWED_ORIGINS = "http://localhost:5173"
$env:RATE_LIMIT_PER_MINUTE = "100000"
dotnet run --no-launch-profile
```

In a second terminal, run the tests. Playwright starts the web app by itself:

```powershell
cd frontend
npx playwright install chromium
npx playwright test
```

`playwright install` is only needed the first time. When you are done, stop the API with Ctrl+C and close that terminal, so the variables do not linger.

**CI** runs on every pull request and on pushes to `main`. It has four jobs, and all four must pass before a pull request can be merged (`containers` is described under Container images below):

- `api`: a format check, a build that fails when the API and the test project use different versions of an EF Core package, and the API tests.
- `frontend`: `npm ci`, an audit of the production dependencies (high findings fail the job, the rest is only reported), lint with every warning treated as a failure, then the type-check and build.
- `e2e`: builds the API, starts it in the Test environment, waits for the health endpoint, then runs the 8 Playwright tests. If a test fails, the job prints the API log and keeps the Playwright report for 7 days.

## API

Base path `/api/v1`. Every error looks like `{ "error": { "message": "...", "code": "..." }, "status": 400 }`. Errors the framework produces itself (malformed JSON, a bad id in the address, a bare `NotFound()`) are rewritten into this shape by a result filter.

| Area | Endpoints |
|---|---|
| Auth | `POST /auth/register`, `POST /auth/login`, `POST /auth/refresh` (reads the refresh cookie), `POST /auth/logout`, `POST /auth/forgot-password`, `POST /auth/reset-password` |
| Projects | `GET /projects`, `POST /projects`, `GET /projects/{id}`, `PUT /projects/{id}`, `DELETE /projects/{id}` (returns 409 if the project has defects, add `?force=true` to delete it together with its defects, runs and test cases) |
| Members | `POST /projects/{id}/members/invite`, `DELETE /projects/{id}/members/{userId}` |
| Test cases | `GET /projects/{id}/test-cases`, `POST` the same path, `GET`, `PUT` and `DELETE /projects/{id}/test-cases/{caseId}` |
| Test runs | `GET /projects/{id}/test-runs`, `POST` the same path, `GET`, `PUT` (status) and `DELETE /projects/{id}/test-runs/{runId}` |
| Results | `GET /projects/{id}/test-runs/{runId}/results` (paginated with `limit` and `offset`), `POST` the same path (add cases), `PATCH /projects/{id}/test-runs/{runId}/results/{resultId}` |
| Defects | `GET /projects/{id}/defects`, `POST` the same path, `GET`, `PUT` (status only) and `DELETE /projects/{id}/defects/{defectId}` |
| Dashboard | `GET /projects/{id}/dashboard` |
| Audit log | `GET /admin/logs` (your own actions and the projects you own) |
| Health | `GET /health` |

The OpenAPI document is served at `/openapi/v1.json`, generated from the controllers, with no sign in needed.

## Deployment

**The app is deployed.** `render.yaml` describes the two Render web services on the free plan (the database is in Neon and is not in the Blueprint), and CI checks the Blueprint against Render's schema on every pull request.

What the Blueprint creates, all in the Oregon region (the database is on Neon and is not part of it):

| Resource | What | Notes |
|---|---|---|
| API | Docker web service built from `api/Dockerfile`, free plan | Live at `https://testify-api-e7lh.onrender.com`. Gets `DATABASE_URL` from the Render dashboard (`sync: false`), a generated `JWT_SECRET` and `PORT=8080`. Health check: `/api/v1/health`. |
| Web app | Docker web service built from `frontend/Dockerfile`, free plan | Live at `https://testify-web-b81h.onrender.com`. nginx serves the site and proxies `/api` to the API, so the browser sees one origin and the refresh cookie is sent. |

Both services deploy when a push to `main` passes its checks (`autoDeployTrigger: checksPass`).

**How to deploy or redeploy it** (steps in the Render dashboard):

1. In Neon, copy the direct (not pooled) connection string of the `production` branch. Local development uses a separate `dev` branch.
2. In Render choose New, then Blueprint, connect this repository, select `render.yaml`, and apply it. Render asks for `DATABASE_URL`, because it is marked `sync: false`; paste the Neon production string there.
3. Wait for `testify-api` to go live, open its address plus `/api/v1/health`, and check that it answers `{"status":"healthy", ...}`.
4. Open the address of `testify-web` and sign in.
5. The real deployed addresses are `testify-api-e7lh.onrender.com` and `testify-web-b81h.onrender.com`. If Render assigns different addresses after a redeploy, update `API_UPSTREAM` on the web service and `CORS_ALLOWED_ORIGINS` on the API, then redeploy.

**Free plan limits that affect the app:** a free web service goes to sleep after 15 minutes without traffic and takes about a minute to wake up (nginx waits up to 90 seconds for the API). The workspace gets 750 free instance hours a month shared by all free web services, so two services that never slept would not fit. The Neon compute may also scale to zero when idle, which would slow the first request after a quiet period. That has not been measured.

**Backup and persistence strategy:** the data lives in Neon, not on Render, so redeploying or deleting the Render services does not touch it. The schema is rebuilt by the migrations that run when the API starts, so an empty Neon database becomes usable on the next start. Neon's own backup and restore options (and what the free plan allows) have not been checked yet, so I make no claim about them. A manual copy with `pg_dump` against the direct connection string is possible, but it is not automated or tested. Local development uses a separate Neon `dev` branch, so it never touches the data the deployed app uses.

## Container images

The API has a multi-stage Dockerfile (`api/Dockerfile`) that runs as a non-root user. It builds from the repo root, and the final image holds only the ASP.NET runtime and the published files. The web app has its own multi-stage Dockerfile (`frontend/Dockerfile`). Node 22 builds the static site with `npm ci`, and the final image is `nginxinc/nginx-unprivileged`, which serves the files on port 8080 as user id 101, with no Node and no source in it. The API address is a build argument (`VITE_API_URL`, no default, so the build fails if it is missing), because Vite bakes it into the bundle at build time. Compose passes `/`, which means the same origin. `frontend/nginx.conf.template` proxies `/api/` to the API (the address comes from `API_UPSTREAM` when the container starts), so the browser only talks to one origin and needs no CORS. Any other path that is not a real file goes to `index.html`, so a direct visit to a client side route works. nginx also sends the security headers listed in [docs/SECURITY.md](docs/SECURITY.md).

The `containers` job in CI builds the API image, starts the database and the API with `docker compose up -d postgres api`, waits for `/api/v1/health` to answer, and checks that a CORS preflight from `http://localhost:3000` is allowed. It then builds the web app image and checks that it does not run as root and contains no Node. Docker Desktop does not start on the development machine, so CI is where this is proven. It then starts the web app together with the database and the API and checks four things: the site is served, a direct visit to a client side route such as `/projects/abc` gets the page (the nginx fallback works), the built JavaScript no longer contains the old API address `http://localhost:5000` (it calls the API on its own origin), and `/api/v1/health` through the web app returns the API's health JSON. It does not click through the app: a browser test against the container stack has not been written.

| Image | Size | Where it was measured |
|---|---|---|
| API (`testify-app-api`) | 356 MB | CI run for PR #70, `docker image ls` |
| Web app (`testify-app-frontend`) | 90.5 MB | the same CI run |
| PostgreSQL (`postgres:15-alpine`, pulled, not built here) | 417 MB | the same CI run |

Compare sizes within one run, not across runs. The same postgres tag showed 292 MB in an earlier CI run and 417 MB in this one, so the number depends on how the runner reports it as well as on the image.

## Known limitations

The close-out disposition for these limitations—what is accepted for this delivery and what is deliberately deferred—is recorded in [docs/DELIVERY_SCOPE.md](docs/DELIVERY_SCOPE.md).

- The deployed app has been checked through the browser, but cold-start latency has not been measured.
- The OpenAPI document has the default title and no description, it does not describe the Bearer token each endpoint needs, and it lists only a 200 response for every endpoint (the API also answers 201, 204, 400, 401, 403 and 404).
- The browser tests use Chromium only. See [docs/TEST_STRATEGY.md](docs/TEST_STRATEGY.md) for what is and is not covered.
- Most API tests use the in-memory database. 14 run against real PostgreSQL, covering smoke, date handling, deletes, and pagination; other differences between the providers are not fully covered.
- The test cases, defects, projects, test runs, test-run results and audit log lists have a paging bounds check (limit 1 to 200) and a sort order. Only the audit log returns a total count. The body of an unhandled exception (a 500) is not covered by the error shape filter.
- Rate limiting is one global limit per IP, and behind a proxy every client shares the proxy's address. Sign in has a per email throttle (5 failures in 15 minutes, then 429), kept in memory, so it resets on a restart and anyone who knows an email can block it for a while.
- Inviting a member has no screen, and no invitation email is sent. The password reset email is mocked and written to the server log, and its link goes to a page that does not exist. There is no endpoint to list a project's members.
- A defect's title, description and severity cannot be edited after it is raised.
- `npm audit` runs on production dependencies in CI. CI fails on high findings and reports non-blocking findings in build tools; Dependabot proposes updates weekly.
- The current .NET dependency audit reports a high-severity advisory for the transitive `Microsoft.Bcl.Cryptography` 10.0.2 package (GHSA-jhxf-6qff-p2jg). The full and production frontend `npm audit` checks both reported no vulnerabilities on December 28, 2026.
- More security limitations are listed in [docs/SECURITY.md](docs/SECURITY.md).

## Documentation

- [docs/DECISIONS.md](docs/DECISIONS.md): every significant decision and what was learned
- [docs/SECURITY.md](docs/SECURITY.md): the security model and its limits
- [docs/TEST_STRATEGY.md](docs/TEST_STRATEGY.md): what is tested at each level, and what is not
- [docs/DELIVERY_SCOPE.md](docs/DELIVERY_SCOPE.md): accepted delivery limits and bounded future work
- [docs/CODE_REVIEW.md](docs/CODE_REVIEW.md): historical review findings with a current-status summary
- [docs/ai-engineering-challenge-brief.md](docs/ai-engineering-challenge-brief.md): the challenge brief
- The planning documents (schema, endpoints, components, Docker) were written before coding. Where they differ from the code, the code is the source of truth.

**Last updated:** December 28, 2026