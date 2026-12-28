# Testify Project — Decision Log

These documents record every significant decision made during the AI-Assisted Engineering Challenge. For each decision: context, what was asked of the AI, what it produced, what was changed and why, and what wasn't understood at first.

---

## Decision Template

Use this format for every significant decision (not every prompt, but every architectural choice, technology pick, or thing that took thought):

**Context:** What problem was I solving? What was the trigger?

**What I asked the AI:** The substance of the prompt (paraphrased—not a copy-paste, just what I was asking for)

**What it gave me:** Summarised—what did the AI produce? How long was it? What was the shape of the response?

**What I changed and why:** This is the critical part. What did I alter? Why didn't the AI's suggestion work as-is? What did I remove, add, or rewrite?

**What I did not understand at first:** Be honest here. Did you have to read docs to understand it? Did you get an error and have to debug? Did you misread the code? This field is where learning lives.

**Source verification:** Any docs, RFCs, blog posts, or source code I consulted to verify the decision. Especially important for security and infrastructure.

---

## Technology Decisions (Pre-Build)

### Decision 1: API Language - C#/.NET

**Context:** 
Starting the Testify challenge. Need to pick an API language from TypeScript (Node), C#/.NET, Go, or Ruby on Rails. Goal is to learn infrastructure and architecture under pressure while building a real app.

**What I asked the AI:**
I already know Node.js really well. For this challenge, should I pick something I'm comfortable with or force myself to learn a new stack? Which would actually teach me more about architecture?

**What it gave me:**
Comparison of learning value vs. speed tradeoff for each language. Analysis of which stacks have stronger built-in patterns for DI, security, and configuration. Recommendation to pick something unfamiliar to maximize learning.

**What I changed and why:**
Chose C#/.NET over Node because the reasoning made sense: I already know how to build fast with Node, but I don't know why patterns work. .NET's opinionated approach would force me to understand DI, configuration, and error handling at a deeper level.

**What I did not understand at first:**
Haven't built anything yet, but I know I'll struggle with:
- How dependency injection actually works in ASP.NET Core
- Entity Framework migrations and how they differ from raw SQL migrations
- CORS configuration in .NET vs Node

**Source verification:**
Microsoft documentation (will consult as we build)

---

### Decision 2: Deployment Platform - Fly.io

**Context:**
Challenge requires completely free deployment that works in real life. Can't use my own server or an old AWS account. Options: Fly.io, Render, AWS free tier, Oracle Cloud.

**What I asked the AI:**
What's the best free hosting option for a full-stack app? I need something that's genuinely free—no surprises when I deploy—and easy enough to learn quickly.

**What it gave me:**
Breakdown of each platform's free tier limits, cold start behavior, ease of learning, and transparency about what's actually happening. Fly.io came out ahead on all fronts.

**What I changed and why:**
Went with Fly.io as recommended. The analysis was specific enough that I felt confident: generous free tier (3 VMs, 3GB Postgres), no cold starts like Render, and the platform teaches you about containers without being overwhelming.

**What I did not understand at first:**
- How Fly.io's regions actually work and whether I need to care
- Whether 3GB Postgres storage is realistic for this app size
- What happens to my app if I exceed free tier limits

**Source verification:**
Fly.io pricing page and docs (will review during deployment)

---

### Decision 2A: Fly.io Free Tier Removed

**Context:** Decision 2 chose Fly.io based on permanent free tier. When preparing for deployment, discovered Fly.io no longer offers permanent free tier to new accounts—they changed their pricing model mid-challenge.

**What I asked the AI:** "Fly.io removed their free tier. What hosting platforms still have genuine free deployment?"

**What it gave me:** Analysis of AWS free tier and Render as alternatives to Fly.io.

**What I changed and why:** Decided to try AWS first, based on prior familiarity with the platform.

**What I did not understand at first:** That payment verification issues could block deployment, even with proper documentation.

**Result:** AWS attempt blocked by payment verification. Pivoted to Render (see Decision 2B).

---

### Decision 2B: AWS Payment Verification Blocker — Pivoted to Render

**Context:** After Fly.io's free tier removal, attempted AWS free tier as the next platform. Hit payment verification issues that couldn't be resolved quickly.

**Blocker:** AWS kept failing payment card verification during signup. After back-and-forth with support, the issue remained unresolved and was eating time.

**What I asked the AI:** "AWS payment verification is stuck. What's my fallback hosting option that actually has free tier?"

**What it gave me:** Render—genuine free tier for one year, 750 hours/month compute, free PostgreSQL database included, simpler signup process.

**What I changed and why:** Abandoned AWS and switched to Render immediately. It met all technical requirements without the payment friction, and the signup was straightforward.

**What I did not understand at first:** That payment verification can be a real blocker for new accounts, even with correct documentation. Some platforms just have friction that costs time. Render's approach was deliberately simpler.

**Result:** Render PostgreSQL database provisioned successfully on first try. All EF Core migrations applied without issues (after fixing tool version mismatch in Decision 26).

**Lesson:** When free platforms become friction, switch faster. The sunk cost of debugging payment verification isn't worth it if alternatives exist.

---

### Decision 3: Database ORM - Entity Framework Core

**Context:**
Building with .NET. Need an ORM for PostgreSQL. Main options: Entity Framework Core (industry standard), Dapper (lightweight), or raw SQL.

**What I asked the AI:**
Should I use Entity Framework Core or Dapper? I want to learn patterns the industry uses, but I also want to understand when to drop down to raw SQL.

**What it gave me:**
Pros and cons of each: EF Core's strengths (LINQ, migrations, tight ASP.NET integration), Dapper's strengths (control, performance, simplicity), when to use each. Recommended EF Core for a challenge focused on understanding architecture.

**What I changed and why:**
Chose Entity Framework Core because:
- It's what .NET shops actually use
- Migrations force you to think about database versioning
- LINQ makes you write queries deliberately (can't just paste SQL)
- Parameterized by default (harder to make security mistakes)
- I'll definitely hit N+1 problems and learn how to fix them

**What I did not understand at first:**
- How LINQ actually compiles to SQL
- The difference between lazy loading, eager loading, and explicit loading
- How to debug what SQL EF Core is actually generating
- When it makes sense to write raw SQL instead

**Source verification:**
Entity Framework Core documentation (consulting as we build)

---

### Decision 4: End-to-End Testing - Playwright

**Context:**
Challenge requires 6+ E2E tests covering critical user flows. Need to pick a tool that works with React frontend + .NET backend.

**What I asked the AI:**
What's the best E2E testing tool for a React frontend with a .NET backend? I want something with good debugging and reliable waits, not flaky tests that fail randomly.

**What it gave me:**
Comparison of Playwright, Cypress, and Selenium focused on reliability, debugging experience, cross-framework support, and performance. Playwright won on all metrics.

**What I changed and why:**
Chose Playwright because the analysis showed it handles async waits better than Cypress, works with any frontend (not just JavaScript), and has better debugging tools. The reliability angle sold me—I don't want to debug flaky tests under time pressure.

**What I did not understand at first:**
- How to write E2E tests that don't break when selectors change
- How to handle React's async state in tests
- Whether to clean up database state between tests or reset the app
- When to mock the backend vs. test with real API calls

**Source verification:**
Playwright documentation (will consult during M4 testing phase)

---

### Decision 5: Unit/Integration Testing - xUnit

**Context:**
Challenge requires unit tests for business logic and integration tests for API endpoints. Need to pick the .NET testing framework that's actually used in industry.

**What I asked the AI:**
What testing framework does the .NET industry actually use? Should I learn xUnit, NUnit, or MSTest? Which one will look good on my resume?

**What it gave me:**
Breakdown of each framework: syntax style, community size, async support, employer familiarity. xUnit came out as the clear industry standard. Also mentioned TestContainers for spinning up real Postgres in tests.

**What I changed and why:**
Chose xUnit because:
- Industry standard (.NET employers actually expect this)
- Clean, readable syntax
- Great async/await support
- TestContainers integration lets us test with real Postgres
- Larger community than MSTest

**What I did not understand at first:**
- How TestContainers actually works—does it slow down the build?
- How to write integration tests that don't pollute each other's state
- Whether I should mock everything or test with real dependencies
- How async test methods actually work in xUnit

**Source verification:**
xUnit and TestContainers documentation (will consult during testing phases)

---

## Build Phase Decisions

### Decision 6: Docker Compose for Local Development (M1)

**Context:** 
M1 (Foundations) needs a working local environment where API, frontend, and database all run together. Can't rely on everyone having Postgres installed locally.

**What I asked the AI:**
How do I get my API, frontend, and database all running together locally without Docker Desktop being a pain? Should I use docker-compose?

**What it gave me:**
Complete docker-compose.yml template with 3 services (Postgres, API, Frontend), plus Dockerfiles for both apps. Included health checks, networking setup, and volume configuration.

**What I changed and why:**
Implemented exactly as suggested. Added one thing myself: `service_healthy` condition on the API to ensure Postgres starts before the API tries to connect.

Used Docker Compose because:
- One command (`docker-compose up`) starts everything
- Mirrors how the app actually runs in production
- No cloud costs during development
- Teaches container networking and orchestration

**What I did not understand at first:**
- How to pass environment variables from docker-compose to the containers
- Why Postgres needs a health check (race condition with startup)
- Whether volumes persist data correctly between runs
- How the services actually communicate with each other by name

**What happened:**
Built multi-stage Dockerfiles for API (.NET) and frontend (Node/Vite). Created docker-compose.yml with proper networking and health checks. Structure is correct and committed. Docker Desktop had startup issues so couldn't test live, but file validation shows correctness.

**Source verification:**
Docker documentation, Docker Compose networking guide

---

**Last updated:** 2026-09-10
**Status:** Milestone 1 complete. 6 foundational decisions locked in. Ready for Milestone 2.
**Next:** Start Milestone 2 (CRUD API, integration tests)

# Testify: Decision Log - Milestone 2

**Milestone:** Days 3-5
**Status:** All entities have working CRUD, validation, pagination, OpenAPI spec served, integration tests green (5/5 passing).

---

### Decision 7: Integration Tests with InMemory Database (M2) - RESOLVED

**Context:**
M2 requires CRUD API with integration tests. Need to test endpoints without spinning up real Postgres. xUnit + WebApplicationFactory is the pattern for this.

**What I asked the AI:**
How do I set up xUnit integration tests using an InMemory database instead of PostgreSQL? I want tests that run fast and don't need Docker.

**What it gave me:**
Approach to modify Program.cs with environment-based conditional DbContext registration (InMemory for "Test" environment, Npgsql for production). WebApplicationFactory setup code with `.WithWebHostBuilder()` to configure the test environment. 4 sample test cases.

**What I changed and why:**
Implemented exactly as suggested:
1. Added `Microsoft.EntityFrameworkCore.InMemory` NuGet package
2. Modified Program.cs to check environment and conditionally register InMemory vs Npgsql
3. Created test factory that sets "Test" environment
4. Wrote 4 tests: GetProjects, CreateProject (valid), CreateProject (invalid), GetProject (not found)

Tests compiled. All 4 failed at runtime. Issue diagnosed and fixed by Eric using diagnostic logging.

**What I did not understand at first:**

- **How WebApplicationFactory runs my app.** It cannot reach into a top-level-statements `Program.cs`, so it re-runs the entry point and passes its configuration in as command-line arguments. That is what the `args=[--environment=... --contentRoot=... --applicationName=...]` line is. This also means `WebApplication.CreateBuilder(args)` must be handed `args`. If I ever write `CreateBuilder()` with no argument, every one of these test overrides silently stops working.
- **`ASPNETCORE_ENVIRONMENT` vs `environment`.** The prefix belongs to the environment variable, not to the configuration key.
- **Validate-on-build is environment-dependent.** Development validates the whole service graph at `Build()`; other environments do not. A DI mistake can therefore be loud locally and silent in production.
- **That a "diagnosis" is a claim requiring evidence.** Measurement (print statements) replaces theory faster than speculation.

**Status:**
RESOLVED - fix applied by Eric, M2 integration tests green (5/5 passing).

**Source verification:**
- ASP.NET Core hosting: `WebHostDefaults.EnvironmentKey` and the `ASPNETCORE_` prefix-stripping behaviour of the environment-variable configuration provider
- `Microsoft.AspNetCore.Mvc.Testing` source (`WebApplicationFactory`, `DeferredHostBuilder`)
- .NET generic host docs on `ValidateOnBuild` / `ValidateScopes`

---

### Decision 8: Fix 4 Production Bugs Found in M2 Code (Beyond Scope)

**Context:**
After M2 integration tests passed, Eric's tool M identified 4 bugs in the controller code. Eric noted them but explicitly said "we'll leave it. Glaringly obvious, but changes nothing for you." They don't block M3. I asked AI to find and fix them anyway.

**What I asked the AI:**
Find and fix any glaringly obvious bugs. I want to understand what they are and fix them now.

**What it gave me:**
Analysis of 4 specific bugs:
1. DashboardController & DefectsController use nested `_db.TestCases.Any()` queries (don't translate to efficient SQL)
2. ProjectsController has redundant validation logic that calls `.Length` on potentially null string
3. Program.cs health endpoint calls `ExecuteSqlRawAsync()` which fails on InMemory database

**What I changed and why:**
Replaced all nested `Any()` queries with pre-fetched ID lists and `Contains()`, which translates to proper SQL joins. Split the validation logic in ProjectsController into separate checks with individual error messages. Added database type detection in health endpoint to use `EnsureCreatedAsync()` for InMemory and `ExecuteSqlRawAsync()` for Npgsql.

**What I did not understand at first:**
- Why nested `Any()` is inefficient (I thought EF Core would optimize it)
- That InMemory database doesn't support raw SQL operations
- That deferring tech debt is sometimes the right call, and pushing back to understand why matters more than fixing everything immediately

**Status:**
RESOLVED - All 4 bugs fixed and tested. All 5 integration tests passing. But note: Eric had good reason to defer these. Worth reflecting on whether fixing immediately was the right call.

**Source verification:**
- Entity Framework Core performance best practices
- .NET database API documentation

---

### Decision 9: Package Vulnerability - Microsoft.OpenApi

**Context:**
Build warnings showed Microsoft.OpenApi 2.0.0 has a known high-severity vulnerability (GHSA-v5pm-xwqc-g5wc). Needed to decide whether to fix or defer.

**What I asked the AI:**
Will this vulnerability leave us open to attack in a showcase app?

**What it gave me:**
Analysis that it's low-risk for a showcase (it's a documentation endpoint, not auth), but should still be fixed as a matter of process and awareness.

**What I changed and why:**
Upgraded to Microsoft.OpenApi 2.1.0 explicitly in the project. Vulnerability still exists in 2.1.0 (it's a broader issue with the package), so we'll note this in the final SECURITY.md as a known limitation.

**What I did not understand at first:**
That vulnerabilities can exist across multiple versions and may require waiting for upstream fixes, not just upgrading.

**Status:**
PARTIAL - Upgraded but vulnerability persists. Will document as known limitation in M3.

---

### Decision 10: JWT Token Implementation

**Context:**
M3 requires JWT tokens for authentication. Needed to implement token generation and validation with specific constraints: 15-minute access tokens, HS256 signing, token validation with expiry.

**What I asked the AI:**
Build a JwtService that generates and validates JWT tokens with these specs: 15-min access, HS256, claims for userId/email/username.

**What it gave me:**
Complete service with GenerateAccessToken and ValidateToken methods, proper signing with symmetric key, claims extraction, exception handling.

**What I changed and why:**
Implemented exactly as provided. Added System.IdentityModel.Tokens.Jwt NuGet package. Service is clean and testable (interface-based).

**What I did not understand at first:**
- How ClockSkew works (it's time tolerance for expiry validation)
- Why we need both issuer and audience validation (prevents token reuse in different contexts)
- That returning null on validation failure (instead of throwing) makes the caller's job easier

**Status:**
RESOLVED - JwtService complete, builds successfully, ready for AuthController integration.

**Source verification:**
- System.IdentityModel.Tokens.Jwt documentation
- JWT best practices (HS256, token expiry, claims structure)

---

### Decision 11: Password Hashing with Bcrypt Cost 10

**Context:**
Authentication requires secure password hashing. Chose bcrypt with cost factor 10 per decomposition.

**What I asked the AI:**
Implement PasswordService with bcrypt, cost factor 10. Simple interface: HashPassword and VerifyPassword.

**What it gave me:**
Service using BCrypt.Net-Next package, HashPassword method, VerifyPassword with try-catch for invalid hashes.

**What I changed and why:**
Used exact implementation. Had to add NuGet package and correct the BCrypt API calls (BCrypt.Net.BCrypt namespace).

**What I did not understand at first:**
- The correct API for BCrypt.Net-Next (it's BCrypt.Net.BCrypt, not just BCrypt)
- That catch-all exception handling in VerifyPassword is appropriate (invalid hash formats throw)

**Status:**
RESOLVED - PasswordService complete, cost factor 10 confirmed, integrated into AuthController.

---

### Decision 12: Mock Email Service for MVP

**Context:**
M3 password reset and project invitations require email sending. For MVP, mock service logs to console instead of real SMTP.

**What I asked the AI:**
Create a mock email service that logs password reset and invitation emails to the console for development.

**What it gave me:**
MockEmailService implementing IEmailService with two methods, logging details to ILogger.

**What I changed and why:**
Implemented as provided. Discovered and fixed CA2017 logging parameter mismatch (duplicate placeholders).

**What I did not understand at first:**
- How to format logging messages correctly with correct parameter counts
- That mock logging is valuable during development (no SMTP setup needed)

**Status:**
RESOLVED - MockEmailService logs to console, can be swapped for real SMTP implementation later.

---

### Decision 13: Audit Logging Service for Full Transparency

**Context:**
M3 requires audit logging of all user actions for security and observability. Every action (login, register, invite, etc) gets logged with user, action type, resource, details, timestamp, IP address.

**What I asked the AI:**
Create AuditLogService that logs actions to the AuditLogs table with safe error handling.

**What it gave me:**
Service that takes userId, action, resourceType, resourceId, projectId, details (dict), ipAddress and stores in database as JSON.

**What I changed and why:**
Implemented as provided. Uses JsonSerializer to store details dictionary as JSON string. Wraps in try-catch to prevent logging errors from crashing the app.

**What I did not understand at first:**
- That Dictionary<string, object> needs to be JSON-serialized for database storage
- Why we catch exceptions silently in logging (you never want logging to break the app)

**Status:**
RESOLVED - AuditLogService integrated into all auth endpoints, logs all actions with full context.

---

### Decision 14: AuthController - 6 Authentication Endpoints

**Context:**
Core authentication layer requires 6 endpoints: register, login, refresh, logout, forgot-password, reset-password. Each needs validation, error handling, audit logging, email sending.

**What I asked the AI:**
Build AuthController with all 6 endpoints, full validation, JWT token handling, refresh token httpOnly cookies, password reset flow, email sending, audit logging.

**What it gave me:**
Complete controller with all 6 endpoints, detailed validation for each, httpOnly cookie handling, password hashing, refresh token revocation on reset, comprehensive error messages.

**What I changed and why:**
Implemented exactly as provided. Added missing `using Microsoft.EntityFrameworkCore;` directive.

**What I did not understand at first:**
- How httpOnly cookies work (secure flag prevents JavaScript access, sameSite prevents CSRF)
- Why forgot-password always returns 200 even if email doesn't exist (security: don't leak email addresses)
- Why reset-password revokes all active refresh tokens (forcing re-login after password change is secure)

**Status:**
RESOLVED - AuthController complete with 6 endpoints, all integrated with JwtService, PasswordService, EmailService, AuditLogService.

---

### Decision 15: ProjectMembersController - Invitations and Removal

**Context:**
Project access management requires endpoints for owner to invite editors/viewers and remove members. Only owner can perform these actions.

**What I asked the AI:**
Build ProjectMembersController with invite and remove endpoints. Owner-only. Send invitation emails. Full audit logging.

**What it gave me:**
Controller with two endpoints: POST /invite (validate email, check ownership, add member, send email) and DELETE /{userId} (owner check, remove member).

**What I changed and why:**
Implemented as provided. Had to add AddedAt property to ProjectMember model (was missing in initial definition).

**What I did not understand at first:**
- That we need to extract userId from JWT claims in controllers (User.FindFirst(ClaimTypes.NameIdentifier))
- Why invitation flow stores member first, then sends email (better to have the record exist even if email fails)

**Status:**
RESOLVED - ProjectMembersController complete, owner-only authorization enforced, audit logging integrated.

---

### Decision 16: Integration Tests for Auth Endpoints (M3) - RESOLVED

**Context:**
M3 requires integration tests for auth-protected endpoints (ProjectsController). Same pattern as M2: xUnit + WebApplicationFactory + InMemory database.

**What I asked the AI:**
Build ProjectsControllerTests with WebApplicationFactory, replace PostgreSQL DbContext with InMemory for isolation.

**What it gave me:**
Test class with factory setup, service registration, test methods for GetProjects, CreateProject (unauthorized), GetProject (not found).

**What I changed and why:**
Went through multiple failed attempts before landing on the fix:
1. Tried removing DbContextOptions/DbContext descriptors manually before adding InMemory — provider conflict persisted regardless
2. Tried `builder.UseEnvironment("Test")` — compiled error, method not found on IWebHostBuilder
3. Tried `services.RemoveAll()` — same provider conflict as attempt 1

Root cause: Program.cs already had correct conditional DbContext registration (Test → InMemory, else → Npgsql) from the M2 pattern. The actual fix needed:
1. `using Microsoft.AspNetCore.Hosting;` — missing using directive, without it `UseEnvironment()` doesn't resolve even though the method exists
2. `builder.UseEnvironment("Test")` actually called (earlier attempts never activated the InMemory branch at all)
3. In-memory configuration injection for `JWT_SECRET` — test host doesn't load appsettings.json, and JwtService's constructor requires this value

Final working setup:
```csharp
builder.UseEnvironment("Test");
builder.ConfigureAppConfiguration((context, config) =>
{
    config.AddInMemoryCollection(new Dictionary<string, string?>
    {
        { "JWT_SECRET", "test-secret-key-for-integration-tests-only-not-for-production-use" }
    });
});
```

**What I did not understand at first:**

- **That `UseEnvironment` needs its own using directive.** It's an extension method on `IWebHostBuilder` living in `Microsoft.AspNetCore.Hosting` — without the using statement, the compiler can't find it even though IntelliSense sometimes suggests it.
- **That removing a service registration doesn't undo which code path already ran.** Program.cs's `if/else` on environment had already executed by the time test code tries to remove services — the problem wasn't "which DbContext is registered" but "which branch of Program.cs's conditional fired in the first place."
- **That the test host is isolated from appsettings.json by default.** Services requiring configuration values (like JwtService needing JWT_SECRET) need those values injected explicitly via `ConfigureAppConfiguration`, they don't fall through from the main app's config files.

**Status:**
RESOLVED - 4/4 integration tests passing (GetProjects, CreateProject unauthorized, GetProject not found, plus one more).

**Source verification:**
- ASP.NET Core hosting: `IWebHostBuilder.UseEnvironment` extension method location
- `Microsoft.AspNetCore.Mvc.Testing` docs on `WithWebHostBuilder` and `ConfigureAppConfiguration`
- Decision 7 (M2) — related but distinct issue in the same WebApplicationFactory + environment-switching pattern; M2's blocker was environment/DI validation, M3's was a missing using directive and test-host configuration injection

**Reflection:**
Related to Decision 7 (M2), which used the same WebApplicationFactory + environment-switching pattern. In hindsight, checking whether the environment switch was actually firing (via a quick log line) before assuming a database provider conflict would have narrowed this down faster. Noted for next time: verify environment activation early when WebApplicationFactory tests misbehave, since it's a common failure point in this pattern.

---

### Decision 17: TestRunResults CRUD and Dashboard Security Gap — Found and Fixed Retroactively (Post-M3)

**Context:**
While preparing for M4 (frontend), I reviewed REACT_COMPONENTS.md (written during decomposition, before any backend code existed) against the actual API built in M2/M3. Two gaps surfaced that belonged to M2's original scope ("All entities have CRUD") but were missed at the time:

1. **No controller existed for TestRunResult** — the model (`TestRunResult.cs`) was created in M2 alongside the other entities, but no endpoints were ever built to create or update per-test-case results within a run. This meant the core "execute a test run" feature (mark each case Pass/Fail/Blocked/Not Run) had no backend support at all.

2. **DashboardController had no authorization check** — it was built (date: Sept 10) but never had a `GetUserIdFromToken()` or `ProjectMembers` membership check added, even after M3 added authorization to every other controller. Any authenticated user could view any project's dashboard regardless of membership. It also used a different response shape (`{ data: {...}, status: 200 }`) than every other endpoint in the API, which would have caused inconsistent frontend parsing logic in M4.

**What I asked the AI:**
Reviewed the discrepancy between REACT_COMPONENTS.md and the actual backend controllers, and asked for a controller to manage TestRunResult CRUD (list results, add test cases to a run, update individual result status), plus a fix for DashboardController's missing auth check and inconsistent response shape.

**What it gave me:**
New `TestRunResultsController` with three endpoints: `GET /results` (list), `POST /results` (add test cases to a run, creating "Not Run" placeholder results), `PATCH /results/{id}` (update result status and notes). Also a corrected `DashboardController` with the same `GetUserIdFromToken()` + `ProjectMembers` pattern used elsewhere, and the `data`/`status` wrapper removed to match the rest of the API.

**What I changed and why:**
Implemented as provided. Chose "Option B" — matching Dashboard's shape to the rest of the API (plain objects, no wrapper) rather than "Option A" (wrapping every other endpoint to match Dashboard). Option B required editing one file instead of five, and plain objects without a wrapper is what the rest of the API already used everywhere else, so consistency favored the smaller change.

**What I did not understand at first:**
- That a model existing in the DbContext (TestRunResult) does not mean a controller was ever built for it — the model was created for relationships/EF Core mapping purposes in M2, but nobody had gone back to check whether every model actually had a corresponding controller.
- That "it builds successfully" is not the same as "it's complete" — DashboardController compiled and ran fine for weeks with a security hole because C# doesn't complain about a missing authorization check the way it complains about a missing semicolon.
- That documentation written during decomposition (REACT_COMPONENTS.md) is a genuinely useful audit tool later — comparing planned API contracts against what was actually built surfaced two real gaps I would not have found by just re-reading the M2/M3 code in isolation.

**Status:**
RESOLVED — TestRunResultsController built and tested (build succeeds), DashboardController secured and shape-corrected. Discovered during M4 preparation, retroactively filed under M2 since that's where entity CRUD completeness belonged.

**Note:** This decision is filed after M3 was already marked complete. Numbering reflects when the gap was found, not the original M2 timeline. Left as an honest record of the gap rather than silently folding it into M2's original decisions.

---

### Decision 18: First PR Workflow — CI Was Broken - Found and Fixed

**Context:**
After adopting the PR-based workflow per the brief's requirement (section 3.6), the very first PR (CORS fix) exposed that CI had actually been failing. Direct-to-main commits meant nobody was watching CI status, so this went unnoticed.

**What I asked the AI:**
Investigate why the "Lint TypeScript frontend" CI step was failing, using an analysis that had already been generated (whitespace formatting errors + an oxlint native binding error) as a starting point.

**What it gave me:**
A methodical verification process rather than blindly applying the pasted fix: checked the actual CI logs directly on GitHub, ran `dotnet format --verify-no-changes` locally to confirm the whitespace claims were real (they were), then traced the oxlint failure to its actual root cause step by step.

**What I changed and why:**
1. Ran `dotnet format` to fix real whitespace issues in `EmailService.cs` and `TestifyDbContext.cs` — confirmed via `--verify-no-changes` before and after.
2. Applied the suggested fix of clearing `node_modules`/`package-lock.json` before `npm install` in CI — this did NOT fix the oxlint error, contrary to the original analysis's confidence.
3. Diagnosed the real cause myself: CI was pinned to Node 18, but local dev machine runs Node 22. Oxlint's native binding resolution for a recent version (`^1.79.0`) failed specifically on the older Node version in CI. Bumped CI's `node-version` from `'18'` to `'22'` to match local — this fixed it. CI went green for the first time.
4. Found and removed a stray duplicate `Controllers/TestRunResultsController.cs` sitting at the repo root (outside `api/Controllers/`) — leftover from an earlier `code` command run from the wrong directory. Verified it was byte-identical to the real file via `Compare-Object` before deleting.

**What I did not understand at first:**
- That a step in a CI workflow (`dotnet format --verify-no-changes --verbosity diagnostic || true`) with `|| true` appended means the step always "succeeds" regardless of the actual command's exit code — so the whitespace errors were never actually what was blocking CI, even though fixing them was still good practice.
- That clearing `node_modules`/`package-lock.json` is a real, documented fix for npm's optional-dependency bug (npm/cli#4828) — but only when the underlying package version actually has bindings for the target platform/Node version. It's not a universal fix; you still have to verify the environment matches.
- That accepting a plausible-sounding analysis at face value (even when parts of it are correct) is risky — the whitespace diagnosis was accurate, but the "clear and reinstall" fix for oxlint was incomplete on its own. Verifying each claim against actual CI logs, before and after each change, caught this.
- That stray duplicate files can silently accumulate from directory-navigation mistakes during rapid terminal work, and are worth checking for with `git status` periodically, not just when something breaks.

**Status:**
RESOLVED — CI passes (green) for the first time since it was set up. First PR merged successfully via GitHub's UI with branch protection enforced (require PR before merge; approvals not required, given solo/limited-availability collaborator setup with Eric).

**Source verification:**
- npm/cli issue #4828 (referenced directly in the oxlint error message) — confirms this is a known, documented npm bug, not something unique to this project
- Direct comparison of local `node --version` (v22.15.0) against CI runner's reported `Node.js v18.20.8` in the failure logs — confirmed via primary evidence (actual log output), not assumption

---

**Last updated:** 2026-09-13
**Status:** Milestone 2 complete. 5 integration tests passing (5/5). 4 production bugs fixed. Ready for Milestone 3.
**Next:** Start Milestone 3 (Authentication, Authorization, Audit Logging)

---

# Milestone 4: Web Application

## Decision 19: Phase 1 Auth — Setup and Blockers Encountered

**Context:**
Started M4 (Frontend) with Phase 1: Auth setup. Goal was LoginPage, RegisterPage, AuthContext, routing — all wired and functional. Quickly hit multiple configuration and dependency issues that consumed ~2 hours of troubleshooting.

**What I asked the AI:**
Build Phase 1 auth from scratch — types, AuthContext (login/register/logout/refresh), LoginPage, RegisterPage, React Router setup, basic CSS styling. Copy-paste code, move fast.

**What it gave me:**
1. TypeScript types (User, AuthResponse, Project)
2. AuthContext with full auth flow (login, register, logout, silent refresh on app load)
3. LoginPage and RegisterPage forms with validation
4. App.tsx with Router and protected routes
5. Global CSS (forms, buttons, cards, utilities)

**What I changed and why:**
1. Attempted Tailwind CSS setup — hit PostCSS configuration issues immediately (Tailwind v4 doesn't ship CLI by default, PostCSS config errors). Abandoned Tailwind, reverted to plain CSS instead. Lesson: Tailwind adds complexity we don't need for MVP; plain CSS is faster.
2. Fixed import paths: `import { User, AuthResponse } from '../types'` → `import type { User, AuthResponse } from '../types/index'` (TypeScript verbatimModuleSyntax requirement + explicit index path).
3. Downgraded react-router-dom from v7.18.4 to v6 because v7 had incompatibility with React 19 hooks (BrowserRouter was throwing "Invalid hook call" errors).
4. Fixed Router/AuthProvider nesting: Initially wrapped Router inside AuthProvider (wrong), causing hook dispatcher to be null. Corrected to AuthProvider wrapping Router (hooks must be called in valid React component context).
5. Removed useAuth.ts hook initially, then recreated it when imports failed.
6. Deleted postcss.config.js and tailwind.config.js after abandoning Tailwind.

**What I did not understand at first:**
- That Tailwind v4 changed its distribution model away from CLI — wasted 30min trying to configure something that doesn't work the way it used to. Should have checked Tailwind v4 docs before attempting setup.
- That TypeScript's `verbatimModuleSyntax` flag requires explicit `import type` for interfaces, not just `import`. This is a strict mode that prevents runtime-only imports.
- That react-router-dom v7 has compatibility issues with React 19 in some configurations — v6 is the stable fallback.
- That component composition order matters with React hooks: hooks in child components can't execute before the parent's hook dispatcher is initialized. AuthProvider must wrap Router, not vice versa.

**Status:**
RESOLVED — Phase 1 auth fully functional. LoginPage renders, RegisterPage renders, routing works, protected routes redirect to /login. Frontend is ready for Phase 2 (Projects list/detail).

**Testing:**
Manual testing in browser: both login and register pages load and render correctly. Forms are interactive (not yet wired to API, but structure is correct).

**Commit:** 955d955 (feat/phase-1-auth PR merged to main)

---

### Decision 20: Phase 2 Projects — ProjectListPage and useApi Hook

**Context:**
Built ProjectListPage to list all projects from API. Created useApi hook as centralized fetch wrapper handling Bearer token auth, credentials, and error handling.

**What I asked:**
Build useApi hook (token auth wrapper) and ProjectListPage (fetches projects, grid layout, click to detail page).

**What it gave me:**
useApi hook with apiCall function, ProjectListPage with loading/error/empty states, grid layout, navigation.

**What I changed:**
Implemented as provided. Wired directly to API at http://localhost:5000.

**What I did not understand at first:**
None — this phase was straightforward.

**Status:**
RESOLVED — ProjectListPage fully functional, fetches from API, routes to detail page.

**Commit:** f161657

---

### Decision 21: Phase 3 Project Detail — ProjectDetailPage with Tab Navigation

**Context:**
Built ProjectDetailPage with tab navigation (TestCases, TestRuns, Defects, Dashboard). Created TabNav component and 4 tab skeleton components.

**What I asked:**
Build ProjectDetailPage, TabNav component, and 4 placeholder tab components. Wire detail page to API.

**What it gave me:**
ProjectDetailPage fetching single project from API, TabNav with active tab styling, 4 tab skeletons ready for content, back button to projects list.

**What I changed:**
Implemented as provided.

**What I did not understand at first:**
None — tab pattern is standard.

**Status:**
RESOLVED — ProjectDetailPage fully functional, fetches from API, tabs switch on click. Ready for Phase 4 (fill in tab content).

**Commit:** 0bdb39c

---

### Decision 22: Phase 4 Forms — TestCaseEditor Component Template

**Context:**
Started Phase 4 (Forms). Built TestCaseEditor as template component showing form pattern for all remaining forms (TestRunExecutor, CreateTestRunModal).

**What I asked:**
Build TestCaseEditor form component (create/edit test cases, fetch if caseId exists, POST/PATCH).

**What it gave me:**
Complete form with fields (title, preconditions, steps, expectedResult, priority), error/loading states, save/cancel buttons.

**What I changed:**
None — implemented as provided.

**Status:**
IN PROGRESS — TestCaseEditor built. Remaining: fill tab content (TestCasesTab with editor + list), TestRunExecutor, CreateTestRunModal, E2E tests.

**Commit:** d1cbcf8

---

### Decision 23: Phase 4 Forms Complete — TestCasesTab and TestCaseEditor

**Context:**
Completed Phase 4 forms. Built full TestCasesTab with list, add/edit/delete buttons. TestCaseEditor form component handles both create and edit flows.

**What I asked:**
Implement TestCasesTab (list + CRUD buttons), fill remaining placeholder tabs, fix TypeScript errors.

**What it gave me:**
TestCasesTab with useEffect fetch, TestCaseEditor integration, table display with actions, error/loading states.

**What I changed:**
Fixed TypeScript errors: type-only imports for Project interface, removed unused React imports, prefixed unused params with underscore.

**Status:**
RESOLVED — Phase 4 forms complete. TestCasesTab fully functional (pending API connection). Remaining tabs (TestRunsTab, DefectsTab, DashboardTab) filled with placeholders ready for content.

**Commit:** be6bc5e

---

### Decision 24: Phase 5 E2E Tests — Playwright Test Suite

**Context:**
Completed Phase 5: Built 4+ Playwright E2E test suites covering core user flows (auth, projects, test cases, defects).

**What I asked:**
Write 6+ E2E tests (Playwright) for: register, login, create project, create test case, execute run, create defect.

**What it gave me:**
4 test suites with complete flows:
- auth.spec.ts: Register and login
- projects.spec.ts: Create and list projects
- testcases.spec.ts: Create test cases
- defects.spec.ts: Create defects
- playwright.config.ts: Full Playwright configuration

**What I changed:**
Fixed linting errors (unused params), adjusted test selectors for actual UI.

**Status:**
RESOLVED — E2E tests written and ready. Tests require API running (Docker/PostgreSQL setup needed).

**Commit:** 262964e

**Next steps (post-deadline):**
1. Fix Docker/PostgreSQL infrastructure
2. Run E2E tests: `npm run test`
3. Fix remaining linting warnings (exhaustive-deps)
4. Deploy to cloud (M5)

---

**Last updated:** 2026-09-19
**Status:** M4 Phase 3 complete. Phase 1 (Auth), Phase 2 (Projects list), Phase 3 (Project detail with tabs) built and merged. Phases 4-5 in progress.
**Next:** Phase 4 (Forms: TestCaseEditor, TestRunExecutor, CreateTestRunModal).

---

# Milestone 5: Deployment & Documentation

## Overview
M5 covers deployment infrastructure, README documentation, OpenAPI specs, and CI/CD pipeline tuning.

---

### Decision 25: M5 Deployment — Render PostgreSQL + EF Core Migration Blockers

**Context:**
Attempted M5 cloud deployment on Render free tier. Set up PostgreSQL database successfully but hit EF Core migration conflicts preventing application startup.

**What I asked:**
Deploy API to cloud: set up Render PostgreSQL, configure connection string, migrate database, deploy frontend.

**What it gave me:**
Render PostgreSQL database created successfully, connection string configured in appsettings.json.

**What I changed:**
Connected to Render External Database URL. Attempted `dotnet ef database update` but hit EF Core pending changes warning.

**What I did not understand at first:**
EF Core 10.0.12 runtime vs 10.0.1 tools version mismatch created migration validation conflicts with Render's empty database. This requires either updating tools or creating a fresh migration in the new environment.

**Status:**
PARTIAL — Render PostgreSQL working, connection configured. EF Core migrations need resolution before full deployment.

**Blockers:**
- EF Core tool version mismatch
- Migration validation against empty cloud database
- Time constraint (deadline approaching)

**Workaround:**
Deploy with local docker-compose for now. Cloud deployment deferred to post-deadline infrastructure work.

**Decision:**
Focus remaining time on finalizing M1-M4 (complete) and documenting deployment process. M5 cloud setup partially attempted but requires additional EF Core troubleshooting.

---

### Decision 26: EF Core Migration Blocker — RESOLVED

**Date:** September 26, 2026

**Context:** Decision 26 identified EF Core 10.0.12 vs 10.0.1 tools mismatch as the blocker preventing Render deployment.

**What I asked the AI:** "How do we fix the EF Core version mismatch and apply migrations to Render?"

**What it gave me:** Update the global dotnet-ef tool, create a new migration, apply it with the Render connection string.

**What I changed and why:** Followed exactly. The fix was simple once we understood the root cause.

**What I did not understand at first:** That updating one tool (dotnet-ef) would resolve the entire validation chain. I initially thought the problem was in the code or the database, but it was just the tooling version.

**Result:** RESOLVED. All three migrations (InitialCreate, AddAuthenticationTables, RenderDeployment) successfully applied to Render PostgreSQL. Cloud deployment path is now clear.

**Commit:** deb1b29

---

### Decision 27: Health Check Endpoint — Deployment Infrastructure

**Date:** September 26, 2026

**Context:** Deployment platforms need a way to monitor if the application is alive and the database is accessible. Without a health check, deployment platforms can't properly manage the app or trigger restarts when something fails.

**What I asked the AI:** "Build a health check endpoint that tests if the API and database are working. It should return HTTP 200 if healthy, 503 if not."

**What it gave me:** Simple GET endpoint at `/api/v1/health` that executes `SELECT 1` on the database and returns JSON with status, timestamp, and database connection state.

**What I changed and why:** Kept it exactly as suggested. The simplicity is the strength — it does one thing well and doesn't need embellishment.

**What I did not understand at first:** That this endpoint becomes the heartbeat of the deployed system. Every deployment platform (Render, Fly.io, etc.) uses health checks to know if your app is alive. Without it, monitoring and auto-restart capabilities don't work.

**Result:** Health check endpoint live and working. Returns 200 with `{"status":"healthy","timestamp":"...","database":"connected"}` when both API and database are reachable. Returns 503 with database disconnected if there's a problem.

**Commit:** 26347b5

---

### Decision 28: Implement Rate Limiting for API Protection

**Date:** September 27, 2026

**Context:** API needed protection against brute force and DoS attacks.

**What I asked the AI:** "How should I rate limit API requests?"

**What it gave me:** Fixed-window rate limiting configuration using .NET 10 built-in middleware. 100 requests per minute per IP.

**What I changed and why:** Used .NET 10's built-in rate limiting middleware. Applied globally to all endpoints (can be disabled selectively with [DisableRateLimiting] on specific endpoints if needed). Chose fixed-window over sliding-window for simplicity.

**What I did not understand at first:** Rate limiting should ideally be by user ID for authenticated endpoints vs by IP for public endpoints. Simple approach: global by IP. This is sufficient for MVP and protects against brute force login attempts.

**Result:** Rate limiting active. 100 requests per minute, 2 queued requests. Protects against basic DoS and brute force attacks.

**Commit:** b3d5fb6

---

### Decision 29: Committed Database Credential, Rotated, Removed and Scrubbed from History

**Date:** October 14, 2026 (credential revoked October 7)

**Context:** CODE_REVIEW.md section 0 found the live Render PostgreSQL connection string, password included, in api/appsettings.json. I committed it on 24 September 2026 (commit 25a7143) and it was still on main in a public repository. The review also found .env tracked in git even though it is in .gitignore, and that pressing F5 started the API in Development and connected it to the live database.

**What I asked the AI:** What to do about the leaked credential, in what order, and how to keep connection strings out of the repo while still being able to run locally. Later I asked whether a revoked password left in git history actually matters, and how to remove it if it does.

**What it gave me:** An ordered plan: rotate the credential before touching any code, remove the string from appsettings.json, supply it through dotnet user-secrets locally and environment variables elsewhere, make the app fail fast when it is missing, fix the compose file, and untrack .env. For the history, it first called the scrub required, then agreed when I pushed back that a revoked password in history is harmless, and that the scrub is mostly for the brief's "no secrets in the git history" line and for secret scanners. Eric said to do it, so I did.

**What I changed and why:**
1. Deleted the old Render database on 7 October, which killed the leaked password. On 14 October I created a new database (testify-db-2), saved its connection string in user secrets, and ran the API against it so the migrations applied.
2. Removed the ConnectionStrings block from appsettings.json.
3. Program.cs now throws a clear error at startup if ConnectionStrings:DefaultConnection is missing. I tested it by removing the secret and confirming the crash.
4. Local development reads the connection string and JWT secret from dotnet user-secrets.
5. docker-compose.yml now passes ConnectionStrings__DefaultConnection. The old DATABASE_URL was never read by any code.
6. Ran git rm --cached .env. .env.example stays as the template.
7. Scrubbed the git history, starting on 15 October and finishing on 16 October. I made a mirror backup of the repo first, then ran git filter-repo --replace-text on a fresh clone to swap the password for a placeholder. I checked the result, force-pushed the rewritten main, and deleted the 32 other remote branches (all already merged), because many of them still pointed at the old commits. Then I cloned the repo again into a clean folder and repeated the checks there.
8. How I checked it: searching the history for the old password (git log -S) found two commits before the scrub and none after. I saved the log of main before and after (author date, commit date, author name and subject). It was 126 commits both times with no differences, so only the commit hashes changed. The 4 backend tests pass on the fresh clone.

**How long it was exposed:** 13 days total, from 24 Sep 2026 until 7 Oct 2026.
The database was deleted and the password rotated immediately on 7 Oct when I became aware of the issue.
The configuration cleanup was merged on 14 October and the git history scrub was finished on 16 October.
In a production setting, rotation and remediation would have been handled immediately.
The password stopped working on 7 October, so the leftover string in git history was inert from then on. I removed it anyway because the brief says no secrets anywhere in the git history.

**How it got there:** Decision 25 records the connection string being configured in appsettings.json during the Render setup, and lists it under what the AI gave me. I accepted that and committed it forgetting my repository is public.

**What I did not understand at first:**
- Deleting the line from the file does not remove it from git history. Anyone can still read it from the old commit, so the real fix is making the password stop working. That is why rotation came before any code change.
- Why pressing F5 hit production. launchSettings.json sets the environment to Development, and Development fell through to the real connection string in appsettings.json.
- How configuration layers work. appsettings.json loads first, then user secrets (Development only), then environment variables, and later sources win. A double underscore in an environment variable name stands for the colon in a config key, so ConnectionStrings__DefaultConnection becomes ConnectionStrings:DefaultConnection.
- I had never used dotnet user-secrets. The value lives in my Windows user profile, outside the repo, so git never sees it.
- How serious a leaked password is once it has been revoked. After the database was deleted, the password in history opened nothing. The real mistake was leaving a live password in a public repo for 13 days. The scrub afterwards was tidying and checklist work, and I only understood that difference after asking.
- What a history rewrite changes. Every commit from the password commit onward gets a new hash, but author dates, commit dates, authors and messages stay the same. I did not take that on trust. I compared the log before and after.
- Why the scrub runs on a fresh clone and not in my working folder. git filter-repo even removes the origin remote by itself, so a rewrite cannot be pushed by accident. I also took a mirror backup first.
- Why rewriting main was not enough. The old remote branches still pointed at the old commits, so I had to delete them too.
- That branch protection did not stop me. GitHub printed "Bypassed rule violations", so as the repo owner I can override my own rule. It also showed that the rule was switched on.
- That GitHub keeps hidden references to old pull requests, and a force-push cannot remove them. Only GitHub Support can purge them. This is why revoking the credential was the real fix, and the scrub is cleanup.
- Why renaming my project folder failed. Something, most likely VS Code, had it open, so I cloned into a fresh folder (testify-app-clean) instead.

**Where the AI cost me time:**
- It assumed I deleted the old database on 14 October and gave me an exposure figure of 20 days. The real date was 7 October, so the correct figure is 13 days. I only caught it because I knew when I had done it.
- It called the history scrub required, then backed down when I asked whether it actually mattered. That cost a round of back and forth.

**Result:** RESOLVED. The credential has been dead since 7 October, the connection string now comes from configuration only, and the password is gone from the history of main on GitHub (checked with git log -S on a fresh clone). One limit: GitHub may still serve the old commits by their exact hash through pull request references until GitHub Support purges them. The old database hostname and username are still visible in old commits, but they point to a database that no longer exists.

**Source verification:** Microsoft Learn, "Safe storage of app secrets in development in ASP.NET Core": secrets are stored outside the project tree and only apply in Development. Microsoft Learn, "Configuration in ASP.NET Core": a double underscore is the nested key separator for environment variables. GitHub Docs, "Removing sensitive data from a repository": a pushed credential should be treated as compromised and revoked first, and old pull request references need GitHub Support to purge. git-filter-repo manual: it preserves commit dates and authors, and removes the origin remote on purpose.

---

### Decision 30: CI That Can Fail, and the Frontend That Did Not Compile

**Date:** October 17, 2026

**Context:** CODE_REVIEW.md 1.1 and 4.1. The frontend had 9 TypeScript errors, so `npm run build` failed and the frontend image could not be built. Pull requests had still been merged because CI only ran lint. CI also had a format check ending in `|| true`, and it deleted package-lock.json on every run.

**What I asked the AI:** How to reproduce the compile errors, fix them one at a time, and then change CI so this cannot happen again.

**What it gave me:** Small fixes for the three stub tabs and an unused import, and a new CI workflow with two jobs, `api` and `frontend`.

**What I changed and why:**
1. Ran `npx tsc -b` first and got 9 errors. One of them was an unused React import in TabNav, which the review did not list.
2. Fixed the three stub tabs (they all exported `DashboardTab`) and the unused import (PR #35). `npx tsc -b`, `npm run build` and `npm run lint` pass.
3. Rewrote ci.yml (PR #36): `dotnet format --verify-no-changes` without `|| true`, `dotnet test api.tests`, `npm ci` instead of deleting the lockfile, and `npm run build` (tsc, then vite build). I checked locally first that format, tests and build pass, so CI would not go red on something I did not cause.
4. Turned on "Require status checks to pass" and "Require branches to be up to date" for main, with `api` and `frontend` as the required checks. Before this the rule required no checks, so the pipeline was not a gate at all.
5. Proved the gate can fail (PR #37, closed without merging). A deliberate type error made `frontend` fail with TS2322, `api` stayed green, and the merge button was blocked.

**What I did not understand at first:**
- Lint does not type-check. oxlint passed on a frontend that did not compile, which is how the broken code reached main.
- `|| true` makes a step always succeed, so a check ending in it cannot fail.
- `npm ci` installs exactly what the lockfile pins and fails if the lockfile and package.json disagree. `npm install` quietly re-resolves versions, so CI was not testing what I committed.
- A destructured parameter like `{ _projectId }` is not the same as a parameter named `_props`. TypeScript ignores unused parameters that start with an underscore, but my code asked for a property called `_projectId` that the type did not have.
- Branch protection matches checks by job name, and GitHub only offers a check name after it has run once. That is why I turned the rule on after the first run on the PR.
- .NET file methods in PowerShell resolve relative paths against the folder the terminal started in, not the folder I had moved to, so my first script failed until I built the path from `$PWD`.

**Where the AI cost me time:** The first script it gave me for the TabNav fix assumed I was in the repo root, so it failed with a path error after I had moved into the frontend folder.

**Result:** RESOLVED. The frontend compiles, CI runs tests, type-check and build, and a red run blocks the merge. Not covered yet: building the Docker images in CI, end-to-end tests in CI, deploy on merge and dependency scanning.

**Source verification:** GitHub Docs on protected branches and required status checks (checks are matched by name, and only checks that ran recently can be selected). npm docs for `npm ci`. PR #37 as the evidence that the gate fails.

---

### Decision 31: Frontend Reads the API Address From the Environment

**Date:** October 17, 2026

**Context:** CODE_REVIEW.md 1.5. Six hardcoded `http://localhost:5000` URLs in AuthContext.tsx and useApi.ts meant a deployed frontend would call the visitor's own machine. `VITE_API_URL` was set in docker-compose.yml and the frontend Dockerfile but nothing read it, which broke the brief's rule of configuration through environment variables only.

**What I asked the AI:** How to make the frontend read the API address from the environment, and how Vite handles environment variables.

**What it gave me:** A small `config.ts` that reads `VITE_API_URL`, replacements for the six URLs, a `.env.development` for local use and a one-line compose fix.

**What I changed and why:**
1. Reproduced first: a search found the six URLs and no use of `import.meta.env`.
2. New `frontend/src/config.ts` exports `API_BASE_URL` and throws a clear error at startup if `VITE_API_URL` is missing. It is the same fail-fast idea as the backend connection string: a missing setting should be loud, not a silent call to localhost.
3. The six calls now use `API_BASE_URL`.
4. `frontend/.env.development` sets `http://localhost:5137`, the port `dotnet run` uses. Before, the code pointed at 5000, which nothing listens on outside Docker. It holds no secret, so it is committed.
5. docker-compose.yml passes `http://localhost:5000` without `/api/v1`, because the code already adds that path.
6. Checked in the browser: the first request goes to `http://localhost:5137/api/v1/auth/refresh`. Removing `.env.development` gives the "VITE_API_URL is not set" error.

**What I did not understand at first:**
- Vite bakes `VITE_` variables into the bundle when it builds, so a production build needs the variable at build time. Changing it afterwards does nothing.
- Variables already in the environment, like the one compose sets, take priority over `.env` files.
- Two different ports are both correct: 5137 when I run `dotnet run`, and 5000 when the API runs in Docker Compose, because the container's port is published on my PC.
- `.env.development` is only loaded in dev mode, so CI's `npm run build` still works without the variable. The check happens when the app runs in a browser.

**Result:** RESOLVED. Local development now reaches the API. Compose still cannot run end to end (review 1.4): the API container listens on 8080 but compose maps 5000, and CORS only allows port 5173.

**Source verification:** Vite docs, "Env Variables and Modes": only `VITE_` variables are exposed, they are replaced at build time, and existing environment variables take priority over `.env` files.

---

### Decision 32: CORS Origins Come From Configuration, Tests First

**Date:** October 18, 2026

**Context:** CODE_REVIEW.md 1.4 (point 3). Program.cs allowed only http://localhost:5173, but Compose serves the frontend on port 3000 and a deployed frontend has its own address. The brief asks for CORS locked to a known origin, never `*`, and for configuration through environment variables.

**What I asked the AI:** How to read the allowed origins from configuration, keep `*` out, and test that the right origin is allowed and any other is not.

**What it gave me:** A comma separated `CORS_ALLOWED_ORIGINS` setting read in Program.cs, a startup error when it is missing or contains `*`, a development default in appsettings.Development.json, and two tests.

**What I changed and why:**
1. Wrote the tests first and ran them: the configured-origin test failed and the other-origin test passed, as predicted.
2. Moved the test setup into one shared `TestifyApiFactory`.
3. Made the change, then proved the startup failures by running with `ASPNETCORE_ENVIRONMENT=Production` and `--no-launch-profile`: a missing value, `*`, and a valid origin that then stopped at the next missing setting.
4. Compose passes `http://localhost:3000`.

**What I did not understand at first:**
- Program.cs reads configuration while it is still registering services, which happens before the test factory's `ConfigureAppConfiguration` values arrive. Settings that Program.cs needs that early must go in with `UseSetting`. `JWT_SECRET` works with `ConfigureAppConfiguration` because JwtService reads it later. It is the same family of problem as Decisions 7 and 16.
- A browser sends a preflight OPTIONS request before a cross-origin call, and the `Access-Control-Allow-Origin` response header decides whether the call goes ahead.
- Browsers refuse `*` together with credentials, so the cookie based sign in needs explicit origins anyway.

**Result:** RESOLVED. `AllowAnyMethod` and `AllowAnyHeader` are still open (review 2.7).

**Source verification:** dotnet/aspnetcore issue 37680 and the ASP.NET Core integration testing documentation on how factory configuration is applied.

---

### Decision 33: Docker Desktop Would Not Start, So Compose Is Parked

**Date:** October 19, 2026

**Context:** CODE_REVIEW.md 1.4 needs `docker compose up` to be shown working. Docker Desktop on my laptop, which had worked before, stopped starting with "Error: backend exited before becoming ready".

**What I asked the AI:** How to diagnose it, and whether to keep going.

**What it gave me:** A series of checks (WSL version and distributions, the Windows features it needs, leftover processes, the backend log), a reinstall over the old version, and a time box. The backend log showed a normal start and then simply stopped, with no error line.

**What I changed and why:** I stopped after spending too long on it. The planned compose edits (API build context, port mapping, Node 22 in the frontend image) are parked with nothing lost. I told Eric what I had tried and that I would prove compose in CI instead: a job that builds both images, starts the stack and checks the health endpoint and the CORS preflight. He had not replied when I moved on.

**What I did not understand at first:** `docker --version` working only means the command line client is installed. The engine lives inside Docker Desktop, so `docker info` fails when Docker Desktop is not running. On Windows it also depends on WSL 2 and its own `docker-desktop` distribution.

**Where the AI cost me time:** The plan to verify compose assumed Docker would run on my machine. When it did not, the diagnosis took far longer than it should have. I should have time-boxed it harder and switched to CI sooner.

**Result:** PARKED. Compose and the production frontend image are still to do (review 1.4 and 4.4).

---

### Decision 34: One Helper Decides Who Can Do What

**Date:** October 22, 2026

**Context:** CODE_REVIEW.md 2.1, 2.3, 2.4 and 2.6. Anyone, signed in or not, could read every project. Every "not allowed" answer crashed with a 500 because `Forbid()` needs an authentication scheme the app never registers. A project owner could not write to their own project. The only test asserted the leak as correct behaviour.

**What I asked the AI:** How to make every project endpoint check who is asking, what to do about `Forbid()`, and how to prove it with tests.

**What it gave me:** A `ProjectAccess.GetRoleAsync` helper, two controller helpers (`RequireProjectAccessAsync` and `ForbiddenResponse`), scripted edits for every controller, and 22 authorization tests.

**What I changed and why:**
1. Wrote the tests first: 16 of 27 failed before the fix (including the owner who could not write, and the crashes) and all 27 passed after.
2. Decided that the owner is whoever `Project.OwnerId` says, and the ProjectMembers table only holds invited people (editor or viewer). One source of truth, no second row to keep in sync and no backfill of old projects. DATABASE_SCHEMA.md says the owner is also a member, which is why the planning documents now carry a banner.
3. Status codes: 401 without a token, 404 for an unknown project, 403 for a known user without enough access.
4. Reads need viewer, changes to test cases, runs, results and defects need editor, project update and delete and invitations need owner. Viewers became read only on defects too.
5. Replaced `Forbid()` with `ForbiddenResponse`, which returns the standard error shape. I kept the custom authentication middleware, because switching to the JwtBearer package would change how claims are mapped.
6. Project existence checks use `AnyAsync` instead of loading the project, which also stopped the object cycle 500 on creating test cases, runs and defects.

**What I did not understand at first:**
- Why write a test that fails first. It proves the test can detect the bug, so a pass afterwards means something. The old test `GetProjects_ReturnsOk` could never fail, so it proved nothing.
- Why `Forbid()` crashed: it asks the authentication system to write the response, and the app registers no scheme because the custom middleware parses the token itself.
- In the test client an unhandled server exception is thrown as an exception instead of showing up as a 500.

**Result:** RESOLVED for project data. The audit log, tokens and input validation follow in Decisions 35 to 37.

**Source verification:** OWASP Top 10, A01 Broken Access Control.

---

### Decision 35: Audit Log Scoped To The User, Three Leaks Closed

**Date:** October 25, 2026

**Context:** CODE_REVIEW.md 2.2 and 2.7. Any signed in user could read every user's audit entries, including emails and IP addresses. `User.PasswordHash` had no `[JsonIgnore]`. The health endpoint returned raw exception text. A rate limit attribute pointed at a policy that does not exist.

**What I asked the AI:** How to restrict the audit log without adding an admin role, and how to close the smaller leaks.

**What it gave me:** A rule that a user reads entries for their own actions and for projects they own, `[JsonIgnore]` on the hash, a health endpoint that logs the exception and returns only the status, and removal of the dead attribute.

**What I changed and why:**
1. Tests first: 7 new, 4 failed before the fix (34 in total), all passed after. Three of the new tests passed before and after on purpose, to prove the fix does not lock out legitimate access (a user's own entries, an owner seeing an editor's actions).
2. In the test environment the health check always fails, because the in-memory database cannot run raw SQL, which made it possible to test the error path.

**What I did not understand at first:**
- The code comment in AdminController was honest that this was unfinished, while SECURITY.md claimed "owner only". The document was the problem, not the code.
- Exception text can reveal host and database names, so it goes in the server log and never in the response.
- `[JsonIgnore]` protects the hash even if some endpoint returns a `User` by mistake.

**Result:** RESOLVED. Rate limiting on the auth endpoints is still to do (2.7).

**Source verification:** OWASP Top 10, A01 and A09.

---

### Decision 36: Tokens Stored As Hashes, Refresh Tokens Rotate

**Date:** October 26, 2026

**Context:** CODE_REVIEW.md 2.5 and 3.4. Refresh and password reset tokens were stored in plain text, refresh tokens never changed, and `/auth/refresh` expected the token in the request body, which JavaScript cannot supply from an httpOnly cookie. So the silent refresh could never work and every reload signed you out.

**What I asked the AI:** How to store tokens safely, rotate refresh tokens, and make the endpoints read the cookie.

**What it gave me:** A `TokenHasher` (256 random bits, SHA-256 for storage), one helper that issues refresh tokens, a cookie limited to `/api/v1/auth`, a refresh endpoint that retires the used token and returns the user, a logout that revokes the token and clears the cookie, and 10 tests.

**What I changed and why:**
1. Tests first: 8 of the 10 new tests failed before the fix (44 in total), all passed after.
2. Kept the column name `Token` although it now holds the hash, to avoid a migration. Sessions and reset links from before the change stop working, so everyone signs in once more.
3. Removed the unused `RefreshRequest` and `LogoutRequest` classes.

**What I did not understand at first:**
- A fast hash is fine for these tokens because they are random and cannot be guessed. Passwords need bcrypt because people choose guessable ones.
- The browser sends an httpOnly cookie by itself when the request includes credentials. That is why the endpoint must read the cookie, not the body.
- The .NET test client does not send Secure cookies over http, so the tests switch cookie handling off and send the header by hand.
- Rotation can race with React StrictMode, which runs the page-load refresh twice in development. The auth flow PR deals with it.

**Result:** RESOLVED, with limits: a stolen token that is reused is rejected but does not end all sessions, and SameSite Strict needs the frontend and API on the same site once deployed.

**Source verification:** OWASP Top 10, A07, and the OWASP session management guidance on rotating tokens.

---

### Decision 37: Validate Status Values And Defect References

**Date:** October 27, 2026

**Context:** CODE_REVIEW.md 3.1, 3.2, 3.3 and 3.9. Any string was accepted for priority, severity and statuses. Runs started as "pending" and never set `completedAt`. Defects were created as "open" while the dashboard counted "Open", so open defects by severity was always empty. A defect could point at another project's test case. Adding cases to a run saved and then crashed with a 500.

**What I asked the AI:** How to validate the allowed values in one place, fix the status bugs, and make defect creation check what it references.

**What it gave me:** An `Allowed` class with the value lists, 400 responses with codes, the status fixes, a check that a defect comes from a failed result of a run in the same project for that result's test case, and plain-object responses for two endpoints.

**What I changed and why:**
1. Tests first: 12 new, all 12 failed before the fix (56 in total), all passed after. The defect tests seed their data straight into the database so they do not depend on the endpoint that crashed.
2. The defect check is also a tenant isolation fix, because without it a member of project B could attach a defect to project A.
3. Left a full DTO layer, status transition rules and `resolvedAt` for later.

**What I did not understand at first:**
- `"open"` and `"Open"` are two different values for the database and for C#, so the dashboard and the writer disagreed without any error.
- Returning an EF entity can serialise its related objects too, and two objects that point at each other make the serialiser loop.
- A test that seeds data directly is more precise than one that goes through three endpoints, because a failure points at the thing being tested.

**Result:** RESOLVED for the write path. Pagination bounds, one error shape and PUT versus PATCH are still to do (3.5, 3.7, 3.8).

**Source verification:** OWASP Top 10, A01 and A04.

---

### Decision 38: The Sign In Flow Works End To End In The Browser

**Date:** October 29, 2026

**Context:** CODE_REVIEW.md 3.4, 3.5 and 3.10. After the API fixes, the screens still did not work with them. Registering bounced you to the login page, an expired token threw "please log in again", editing a test case returned 405, the register form accepted passwords the server rejects, the links reloaded the page and wiped the in-memory token, and the page-load refresh ran twice.

**What I asked the AI:** For six small fixes, one at a time, each with a check I could run and a browser test I could see.

**What it gave me:**
1. Register signs in straight after the account is created.
2. `refreshAccessToken` in AuthContext, shared between callers, and a `useApi` that refreshes and retries once on a 401.
3. The test case editor sends PUT, and the README lists the real verbs.
4. The register form uses the same rules and messages as the server.
5. `<Link>` instead of `<a href>` on the login and register pages.
6. The page-load refresh goes through `refreshAccessToken`, so React StrictMode's second run shares the first request.

**What I changed and why:**
1. Kept the API as it was. Making register return a token would have created a second place that issues tokens, so the frontend calls login after a successful register instead.
2. `useApi` returns nothing for a 204 response. A successful delete has no body, and parsing it as JSON threw an error.
3. The password check on the form uses Unicode character classes (`\p{Lu}`, `\p{Nd}`), because the server uses `char.IsUpper` and `char.IsDigit`, which also accept non-ASCII characters. A plain `[A-Z]` would have disagreed with the server on some input.
4. Tested the 401 retry for real instead of trusting the code: shortened the token to 1 minute, waited, then went Back and Forward in the browser. Back and Forward move around the app without reloading the page, so the page keeps its old token. The Network tab showed `projects` 401, `refresh` 200, `projects` 200. Then I reverted the change with `git checkout` and confirmed the working tree was clean.
5. Tested the StrictMode fix by counting `refresh` requests in the Network tab after a reload: one, not two.
6. Fix 5 went in with leftover lines from the old link and failed the type check. I repaired it before pushing with `git commit --amend`, and re-ran the type check, lint, build and the browser test on the repaired code.

**What I did not understand at first:**
- The refresh cookie is single use. The server retires it the moment it is used, so two refresh calls at the same moment cannot both succeed. That is why concurrent requests must share one refresh instead of each starting their own.
- React StrictMode runs effects twice in development on purpose, to expose side effects that are not safe to repeat. It does not happen in a production build, but a rotating token makes the double run visible.
- A plain `<a href>` is a full page navigation. Anything held in memory is lost, including the access token, which is the reason the token lives in memory and not in localStorage. A router `Link` changes the view without a reload.
- PUT replaces the whole resource and PATCH changes part of it. The editor always sends every field, so PUT matches what it does, and the API already used PUT. The mismatch was between the frontend, the README and the API, and the API was the one that was right.
- A commit can succeed while the checks fail. Git does not run the type check or the build, so a clean `git commit` says nothing about whether the code compiles. Reading the output of each check before committing is part of the workflow, and `--amend` is only safe because nothing had been pushed yet.
- A 204 response has no body, so calling `response.json()` on it throws even though the request worked.

**Where the AI cost me time:**
- The instructions for fix 5 replaced one block but did not make clear that the old lines had to be removed, so two leftover lines broke both pages.
- The instructions for fix 6 said to delete a block and paste a new one, but not where to paste it. I now ask for whole files to paste over, so there is nothing to place.

**Result:** RESOLVED for the frontend sign in flow. Limits: the retry happens once per call, the browser checks were done by hand, and the Playwright tests have not been updated for the new register rules (`auth.spec.ts` still uses a password with no special character). That belongs to the testing PR.

**Source verification:** React documentation on StrictMode (effects run twice in development). React Router documentation for `Link`. OWASP session management guidance on rotating tokens. MDN on HTTP 204 (no content) responses.

---

### Decision 39: Create Project, A Shared Look, And The Test Runs Flow

**Date:** October 30, 2026

**Context:** CODE_REVIEW.md 1.2 and 1.3. The Create Project button went to `/projects/new`, which did not exist, so the app treated "new" as a project id and showed an error. The Test Runs tab was a stub that said "coming soon", which left the core feature of the brief (run a set of test cases and see a live pass rate) with no screen at all.

**What I asked the AI:** To agree the look of the new screens from a mockup before any code, then build Create Project, then the Test Runs list, then the page where a run is executed. The pass rate on the run list needed counts the API did not send yet, so I asked for that to be built tests first.

**What it gave me:**
1. A mockup of the Projects page and the Create Project form that I approved before any code was written.
2. A shared header, restyled project cards and a `CreateProjectPage` with the same validation and messages as the server.
3. `RunStats.PassRate` and run summaries (result counts and pass rate) on the run list and run detail endpoints, with 10 new tests.
4. A Test Runs tab: list of runs with a pass rate bar, and a panel to pick test cases for a new run.
5. A run page: mark each result Pass, Fail, Blocked or Not run, add notes, see the pass rate move, complete or reopen the run.

**What I changed and why:**
1. Kept plain CSS and added no libraries, because Decision 19 showed Tailwind cost time for no gain.
2. The counts are worked out by the database in one query for the whole list, not by one request per run. The pass rate is calculated in one place (`RunStats`) so every screen shows the same number.
3. Wrote the tests first and watched them fail twice: first the build failed because `RunStats` did not exist, then the 4 run summary tests failed because the API did not send counts. After the change all 66 tests passed (56 before, 10 new).
4. Creating a run is two calls: create the run, then add the cases. If adding the cases fails, the screen deletes the empty run so nothing half-made is left behind.
5. A completed run is locked. To change a result you reopen it first.
6. The run page links back to `?tab=runs`, so Back lands on the Test Runs tab and not the Test Cases tab.

**What I did not understand at first:**
- .NET `Math.Round` rounds halves to the nearest even number by default, so 12.5 would become 12. JavaScript rounds 12.5 up to 13. To make the server and the screen agree, the server uses `MidpointRounding.AwayFromZero`, which rounds halves up like JavaScript does.
- Counting results per run does not need one request per run. EF Core turned the counts into one SELECT with a subquery for each count, which I could see in the API log.
- Windows keeps `Testify.Api.exe` locked after a run that was not stopped properly, so `dotnet run` could not rebuild and failed with MSB3026. "Access is denied" meant I could not kill it either. `dotnet run --no-build` ran the build that already existed, and a restart cleared the lock. The habit is to press Ctrl+C in the API terminal before closing it.
- Values set in a terminal override user secrets, because configuration layers load in order and later sources win. That is why pasting database settings by hand pointed the API at a database that did not exist.
- EF Core warns when paging (`Skip` and `Take`) is used without an `OrderBy`, because the database does not promise any order then. The test cases list still has this problem and needs a sort.

**Where the AI cost me time:**
- A second AI told me to set a database password and JWT secret by hand and start Postgres in Docker. That was wrong for this setup: Docker Desktop does not run on my laptop and my real values were already in user secrets. It cost a round of confusion before I went back to the original setup.
- The run page and tab use the same data loading pattern as the older tabs, which adds lint warnings (6 before this PR, 9 now). They are warnings, not errors, but they need a proper fix.

**Result:** RESOLVED for Create Project and Test Runs. Limits: executing a run is only tested by hand in the browser so far, there is no Playwright test for it yet (testing PR), the test cases list still has no sort order, and Defects and the Dashboard are still stubs.

**Source verification:** Microsoft Learn on `Math.Round` and `MidpointRounding` (default is to even). MDN on `Math.round` (halves round up). Microsoft Learn on configuration providers in ASP.NET Core (later sources override earlier ones). EF Core documentation warning about `Skip`/`Take` without `OrderBy`.

---

### Decision 40: Defects Are Raised From A Failed Result And Managed In Their Own Tab

**Date:** October 30, 2026

**Context:** CODE_REVIEW.md 1.2. The Defects tab was a stub that said "coming soon". The brief says a defect is raised from a failed test case inside a run, links back to that case and run, and has a severity and a status (Open, In Progress, Resolved, Closed). The API for all of that already existed and was tested (Decisions 34 and 37), but nothing in the app could use it.

**What I asked the AI:** For a Defects feature in the same look as the rest of the app: a way to raise a defect from a failed result on the run page, a Defects tab to list defects and change their status, and any API change needed first, built tests first.

**What it gave me:**
1. A one line API change: the defects list is now ordered newest first, with a test written before the change.
2. A Defects tab with a severity badge (Critical, High, Medium, Low), the test case each defect came from, the date, a status dropdown that saves straight away, and a filter by status.
3. A Raise defect button on every failed row of the run page. It opens a form with the title filled from the test case, the description filled from the note I wrote on the result, and a severity choice.
4. Once raised, the failed row shows a "Defect raised" link to the Defects tab, so the same result cannot be raised twice by accident.

**What I changed and why:**
1. Wrote the list order test first and ran it against the unchanged controller, so I saw it fail before the one line change made it pass (67 tests in total).
2. The form checks the title is not blank with the same message as the server ("Title is required"). Severity is a dropdown of the four allowed values, so it cannot be wrong.
3. The Defects tab looks up test case titles from the test cases list, because the defects endpoint only returns the id of the case. That is one extra request, and it keeps the API unchanged.
4. Kept the colours from the existing palette and added no libraries.

**What I did not understand at first:**
- A defect points at two things: the test case, and the specific result of that case in one run. The result is what proves the case failed, so the API checks that it belongs to this project and really is Fail. The test case id alone would not be enough.
- Without an `OrderBy`, `Skip` and `Take` give no promised order, so "newest first" is not something the database does for free. The API log had been printing a warning about this on the test cases list too.
- The run page cannot ask the API "does this result already have a defect?", because there is no such filter. It loads the project's defects and matches them by result id in the browser. That works for a normal project, but it only looks at the first 200 defects, so a very large project would miss some links. A filter on the API is the proper fix.
- `PUT` on a defect only changes the status. The title, description and severity cannot be edited after raising, which is a gap rather than a decision.
- The defect table has a `ResolvedAt` column, but nothing sets it when a defect moves to Resolved. The brief does not ask for it, but a real tracker would want it.

**Where the AI cost me time:** Nothing significant on this change. The browser checks all passed.

**Result:** RESOLVED for raising and managing defects. Limits: defects cannot be edited beyond their status, the "already raised" lookup only covers the first 200 defects, a defect link only shows while the result is still Fail, `ResolvedAt` is never set, and there is no Playwright test yet (testing PR).

**Source verification:** EF Core documentation on ordering with `Skip` and `Take` (the paging warning). MDN on the HTML `select` element, and WAI-ARIA guidance on labelling form controls.

---

### Decision 41: The Dashboard Uses One Pass Rate Rule And The Latest Run

**Date:** October 31, 2026

**Context:** CODE_REVIEW.md 1.2. The Dashboard tab was the last stub in the app. The brief asks for four numbers per project: total cases, runs completed, current pass rate and open defects by severity. The existing dashboard endpoint had no "runs completed" number, calculated its own pass rate, and did its own access check.

**What I asked the AI:** To read the existing dashboard controller before designing the screen, say what was missing or wrong, fix the API tests first, and then build the tab in the same look as the rest of the app.

**What it gave me:**
1. Three gaps found by reading the controller: no completed runs count, a pass rate that rounds differently from the run list, and "current pass rate" not being defined anywhere.
2. 5 new API tests (72 in total), written before the change.
3. A rewritten `DashboardController`: it counts completed runs, returns the latest run with its own counts and pass rate, and uses `RunStats.PassRate` for every percentage.
4. A Dashboard tab with four stat cards, a Latest run panel with the pass rate bar and result chips, open defects by severity as coloured bars, and the five most recent defects.

**What I changed and why:**
1. Defined "current pass rate" as the pass rate of the latest run, because that is the first thing a tester asks. The pass rate across all runs is still returned and shown as a smaller line under the panel.
2. Replaced the controller's own membership check with the shared `RequireProjectAccessAsync` helper, so 401, 404 and 403 behave the same as every other endpoint. This also removes the inconsistency from review 2.4, where the dashboard was the only place that checked ownership differently.
3. The open defects query now joins through the test case in the database. Before, it loaded every test case id into a list and filtered with `Contains`.
4. Wrote the tests first and ran them against the old controller: 4 of the 5 failed. The fifth, open defects by severity, passed before and after on purpose, to prove the rewrite did not break something that already worked.
5. Left the chart as plain CSS bars. No chart library, so there is nothing new to keep up to date or scan for vulnerabilities.

**What I did not understand at first:**
- "Current pass rate" can mean at least two different things: the latest run, or every result across all runs. The brief does not say which. Naming the choice and showing the other number as a secondary line kept both visible and avoided silently picking one.
- The dashboard rounded with .NET's default, which sends exact halves to the nearest even number, so 12.5 shows as 12 here while the run list shows 13. It is the same bug as Decision 39 in a second place. The fix is not to copy the rounding line into a third place, but to route every percentage through one function.
- A filter on a related entity such as `d.TestCase.ProjectId` becomes a SQL join, so the database does the filtering instead of the application loading ids first.
- The response contains a `latest_run` that is null for a project with no runs. The screen has to handle that case on purpose, or it would crash on a brand new project.

**Where the AI cost me time:** Nothing significant on this change. The browser checks all passed.

**Result:** RESOLVED. Every screen in the brief now exists. Limits: the dashboard has no trend over time (a stretch goal in the brief), `defects_by_status` is returned but not shown, recent defects are not links, and there is no Playwright test yet (testing PR).

**Source verification:** Microsoft Learn on `Math.Round` and `MidpointRounding` (the default sends halves to even). EF Core documentation on how navigation properties in a filter translate to joins. The challenge brief, section 2, for the four dashboard metrics.

---

### Decision 42: The README And SECURITY.md Are Rewritten From The Running App

**Date:** October 31, 2026

**Context:** CODE_REVIEW.md section 5 and the brief's definition of done, which asks for a README with what it is, an architecture diagram, how to run it, how to deploy it, and known limitations. The README written on October 27 said the web app was incomplete and that the Test Runs, Defects and Dashboard tabs did not work. Three pull requests later every one of those screens works, so the Known Limitations list had become false. SECURITY.md also still said the register form did not check the server's password rules, which stopped being true in Decision 38.

**What I asked the AI:** To rewrite the README from the current code and the results I had actually seen, and to find any line in SECURITY.md that the last few pull requests had made untrue.

**What it gave me:**
1. A whole new README: a short description, a status line, what you can do, an architecture diagram, the tech stack, how to run it locally, a configuration table, how to run the tests and what CI does, the real endpoint list with the right verbs, a deployment section, a container section and an honest Known Limitations list.
2. A one line correction in SECURITY.md.

**What I changed and why:**
1. Kept every claim to something I had run or read. The test count (72) comes from the last `dotnet test`, the endpoint verbs come from the controllers, and the configuration names come from Program.cs and config.ts.
2. The deployment section says the app is not deployed. Only the database is on Render. I would rather the README say so than describe a deployment that does not exist.
3. Image sizes are marked as not recorded, not estimated. The brief asks for them, but Docker Desktop does not start on my laptop, so I cannot build the images yet.
4. The architecture diagram is a Mermaid block, so GitHub draws it from text and it cannot drift into a stale picture file.

**What I did not understand at first:**
- A Known Limitations list is only true on the day it is written. The October 27 version was honest when I wrote it and wrong within days, because features landed afterwards. The habit that fixes this is to update the README in the same pull request as the feature, not in a catch-up pull request like this one.
- GitHub draws a fenced block marked `mermaid` as a diagram, so a diagram can live in the README as plain text and be reviewed like code.
- The CI badge shows the latest run of the workflow on the default branch, not the status of an open pull request.

**Where the AI cost me time:** Nothing significant on this change. The earlier READMEs described the plan or a past state of the app, which is the failure the review pointed out in section 5, and this rewrite exists to fix that.

**Result:** RESOLVED for now. Limits: the README still has no recorded image sizes and no real deployment instructions, because there is no deployment. Both need real values once the images are built and the app is deployed.

**Source verification:** GitHub Docs on creating diagrams with Mermaid in Markdown. GitHub Docs on adding a workflow status badge. The challenge brief, section 7, for the README requirements.

---

### Decision 43: A Test Strategy And Browser Tests For The Critical Paths

**Date:** October 31, 2026

**Context:** CODE_REVIEW.md 4.2 and brief 3.7. Testing was the biggest gap and it was meant to be my strongest area. There was no written test strategy, the four old Playwright files were broken (a password with no special character, an old create project form, a stub Defects tab, a user and project that were never seeded), the config started only the web app with no API behind it, and there was no browser test for executing a run.

**What I asked the AI:** For a written test strategy, and a set of browser tests for the six paths the brief names (register, log in, create a project, create a case, execute a run, raise a defect) that do not depend on seeded data and do not touch the real database.

**What it gave me:**
1. `docs/TEST_STRATEGY.md`: the levels (static checks, unit, API integration, end to end), what each covers and why, how to run them, and an honest list of what is not covered.
2. A `RATE_LIMIT_PER_MINUTE` setting for the API, 100 when it is not set.
3. `helpers.ts` and `critical-paths.spec.ts`: 8 Playwright tests (the six paths, a wrong password, and the dashboard).
4. A rewritten `playwright.config.ts` (Chromium, no report opening in the browser) and the Playwright output folders added to `.gitignore`.

**What I changed and why:**
1. Deleted the four old spec files instead of patching them, because every one of them depended on something that no longer existed or never existed.
2. Every test makes its own user with a unique email. Setup (the project, the cases, the run, the results) is done through the API, and only the behaviour under test is done in the browser. That keeps tests independent, lets them run in parallel, and means a failure points at the thing under test.
3. Made the rate limit configurable instead of removing it. Eight tests make far more than 100 requests a minute from one address and would get 429 responses. The default stays 100, so normal behaviour is unchanged, and all 72 API tests still pass.
4. The browser tests run against a throwaway API in the Test environment with an in-memory database, using made-up secrets in a terminal I closed afterwards, so the Render database is never touched.
5. The 8 tests passed on the first run (10.3 seconds). Lint shows 0 errors and the build is clean.

**What I did not understand at first:**
- A browser test needs two things running, the web app and an API. The old config started only the web app, so the old suite had no backend to talk to even if its steps had been right.
- Setting `ASPNETCORE_ENVIRONMENT=Test` switches the API to the in-memory database, the same switch the xUnit tests use. `--no-launch-profile` is needed as well, because `launchSettings.json` sets Development and would override it, which is the same trap as review 0.3.
- A file opened with `code` does not exist on disk until it is saved. My first `git add` for the strategy failed with "pathspec did not match", and I committed it after the browser tests.
- Playwright finds elements best by role, label and text, and not by CSS class. The outcome buttons expose `aria-pressed`, which makes the page easier to test and easier to use with a screen reader at the same time.

**Where the AI cost me time:** Nothing significant. The tests passed on the first run.

**Result:** RESOLVED for the critical paths. Limits: the browser tests run locally and not in CI yet, only Chromium is used, there are no tests against a real PostgreSQL, rate limiting has no test of its own, editor and viewer limits are tested at the API level only, and the test files are not type checked by `tsc -b`, because it only covers `src` and `vite.config.ts`.

**Source verification:** Playwright documentation on locators, test isolation and parallelism. Microsoft Learn on ASP.NET Core environments and `launchSettings.json`. The challenge brief, section 3.7, for the testing requirements.

---

### Decision 44: The Browser Tests Run In CI And Block The Merge

**Date:** November 1, 2026

**Context:** CODE_REVIEW.md 4.2 and brief 3.7: "Tests run in CI and block the merge when they fail." Decision 43 gave me 8 Playwright tests, but they ran only on my laptop. A broken screen could still have merged, because CI covered the API tests, lint, the type check and the build, and nothing drove a real browser. The browser test files were also outside `tsc -b`, which only covered `src` and `vite.config.ts`.

**What I asked the AI:** For a CI job that runs the Playwright tests against a throwaway API with an in-memory database and made-up secrets, and for a way to type check the test files too. I asked for small steps, with the checks run before each commit.

**What it gave me:**
1. A third job, `e2e`, in `ci.yml`. It installs Node and .NET, installs Chromium, builds the API, and starts it in the Test environment in the background. It polls the health endpoint for up to 2 minutes, then runs `npx playwright test`. On failure it prints the API log and keeps the Playwright report for 7 days.
2. `frontend/tsconfig.e2e.json` and a third reference in `tsconfig.json`, so `tsc -b` (and so `npm run build` in CI) also checks `frontend/tests` and `playwright.config.ts`.

**What I changed and why:**
1. Kept the job as provided, and checked it against the Test environment setup I already used locally (Decision 43): the same environment name, the same CORS origin and the same raised rate limit.
2. The secrets in the job are made up for that job only. The API uses an in-memory database there, so there is nothing real to protect, and the real Render connection string is never given to CI.
3. Ran `npx tsc -b`, `npm run lint` and `npm run build` locally before committing the type-check config. `tsc -b` printed nothing, lint showed 0 errors and 11 warnings (the known `apiCall` pattern), and the build passed.
4. After the merge, added `e2e` to the required checks on `main`, next to `api` and `frontend`. All three must now pass before a pull request can merge.
5. Updated `docs/TEST_STRATEGY.md` and the README so they say the browser tests run in CI. The old wording said they did not, which was no longer true.

**What I did not understand at first:**
- GitHub only offers a check name in the branch protection settings after the job has run once. That is why the job went in first and the rule change came after the merge.
- The branch protection form needs a branch name pattern. Opening the "add rule" form instead of the existing rule for `main` leaves that field empty and blocks saving.
- A command ending in `&` in a CI step runs in the background, so the API keeps running while the next commands run. The health check loop is what stops the tests starting before the API can answer.
- `--no-launch-profile` matters in CI for the same reason as locally (Decision 43): `launchSettings.json` sets Development and would override the Test environment.
- `tsc -b` follows the project references in `tsconfig.json`, so adding a referenced config is enough to bring a new set of files under the type check.

**Where the AI cost me time:** Nothing significant on the code. The job passed on its first run. The steps I was given said to edit the existing rule, but I landed on the new rule form, which cost a short detour.

**Result:** RESOLVED. The first run of the `e2e` job (CI #146 on PR #53) was green: `api` 56s, `frontend` 14s, `e2e` 56s, 58s in total, with no failed run before it. Limits:
- I have not yet seen the `e2e` gate fail. Decision 30 proved it for `api` and `frontend` with PR #37, but not for `e2e`. A gate that has never been seen to fail is the same trap as the `|| true` in Decision 30, so a throwaway branch with one deliberately broken test is still to do.
- CI annotations warn that Node.js 20 is deprecated for `actions/checkout@v4` and `actions/setup-node@v4`. It is a warning, not a failure. The actions need to be upgraded before the runner default changes.
- Only Chromium is used, the API tests still use the in-memory database, and there is no CI job that builds the Docker images yet.

**Source verification:** GitHub Docs on protected branches and required status checks (only checks that ran recently can be selected). GitHub Actions workflow syntax (`timeout-minutes`, `if: failure()`) and the `upload-artifact` action. Playwright documentation on running tests in CI. TypeScript documentation on project references and `tsc -b`. Keep only the sources you actually opened.

---

### Decision 45: The e2e Gate Was Seen To Fail

**Date:** November 1, 2026

**Context:** Decision 44 added the `e2e` job and made it a required check, but listed as a limit that I had never seen it fail. A gate that has never failed might not be a gate, which is the lesson of the `|| true` in Decision 30. PR #37 had proved this for `api` and `frontend`, not for `e2e`.

**What I asked the AI:** For exact steps to break one browser test on a throwaway branch, push it, and watch what CI does, without merging it.

**What it gave me:** A script that changes one expected text in the wrong password test from `Invalid email or password` to `DELIBERATELY WRONG TEXT`, with a check that the text appears exactly once. The change still type checks and lints, so only the browser test can fail.

**What I changed and why:**
1. Ran `npx tsc -b` and `npm run lint` before committing. `tsc` printed nothing and lint showed 0 errors and 11 warnings, the known ones. That confirmed the only thing broken was the test, so a red `e2e` could only mean the gate works.
2. Pushed the branch `test/e2e-gate-fails` and opened a PR marked do not merge. After checking the result I deleted the branch and did not merge it.

**What I did not understand at first:**
- Playwright is configured to retry failed tests twice in CI. One broken test therefore appears three times in the log (the first try, retry #1 and retry #2), and the run takes longer. That is a retry policy, not three separate failures.
- A failing job still runs the steps marked `if: failure()`, so the API log is printed and the Playwright report is uploaded. Those are the first places to look when a real failure happens.
- The red result came from the step `Run the browser tests`. Setup, install and build steps were all green, so a failure there points at the tests and not at the environment.

**Where the AI cost me time:** Nothing significant. I deleted the branch before looking at the PR page, so I did not capture whether the merge button was blocked.

**Result:** RESOLVED for the main question. The `e2e` job failed in 1m 6s (the run on the `test/e2e-gate-fails` branch): 6 tests passed, and the wrong password test failed on the first try and on both retries. The `e2e` gate can fail. Limits: I did not capture the PR page, so the merge block is the behaviour GitHub documents for required checks and not something I recorded myself, and I did not record that `api` and `frontend` stayed green on that run.

**Source verification:** The CI log of the failing run. Playwright documentation on retries. GitHub Docs on protected branches and required status checks.

---

### Decision 46: Integration Tests Against A Real PostgreSQL, And Bounded Paging

**Date:** November 1, 2026

**Context:** CODE_REVIEW.md 3.7 and 4.2, and brief 3.7: integration tests against a real database in a container. All API tests used the in-memory provider, which accepts things PostgreSQL rejects. A negative `offset` or `limit` on the test cases list is one of them: the in-memory database returns 200, PostgreSQL throws and the API answered 500. The list also had no sort order and no maximum page size.

**What I asked the AI:** How to run the real API against a real PostgreSQL in a Testcontainers container, skip locally when Docker is missing, and prove the paging bug on a real database before fixing it.

**What it gave me:**
1. `PostgresApiFactory`: starts a `postgres:15-alpine` container, uses the real migrations through a non-Test environment, and skips when Docker is unavailable (but fails in CI, where `CI=true`).
2. A smoke test (register, sign in, create and list a project) and a theory test that a negative `offset` or `limit` returns 400.
3. The fix: `Paging.Validate` (limit 1 to 200, offset 0 or more, answers 400 `INVALID_PAGING`) and an `OrderBy` on the test cases list, plus in-memory tests so the rule can be seen red and green on my laptop.

**What I changed and why:**
1. Moved building the container from a field initializer into `InitializeAsync`. `Build()` throws when Docker is missing, and in the field initializer that happened before my `try/catch`, so every local `dotnet test` was red instead of skipped.
2. Passed the image name to the builder constructor, because the parameterless one is obsolete (a build warning said so).
3. Wrote the test first and watched it fail on GitHub: `Failed: 2, Passed: 73, Skipped: 0, Total: 75`, with PostgreSQL's own errors `LIMIT must not be negative` and `OFFSET must not be negative`. Then added the fix and the local tests: red `Failed: 4` locally, then `Failed: 0, Passed: 78, Skipped: 3, Total: 81` after the fix.
4. After the merge the CI run on `main` showed `Failed: 0, Passed: 81, Skipped: 0, Total: 81`, which proves the three PostgreSQL tests really ran in CI and were not skipped.
5. Filled in the missing run reference in Decision 45, which had been left as a placeholder.

**What I did not understand at first:**
- A branch push alone runs nothing. The workflow only triggers on pull requests and pushes to `main`, so the red run only appeared once the pull request was open.
- `new PostgreSqlBuilder().Build()` checks for Docker immediately. Where it runs decides whether a missing Docker is a skip or a crash.
- PostgreSQL rejects a negative `LIMIT` or `OFFSET`, but the in-memory provider does not, which is the kind of difference the strategy doc predicted.
- `Skip.IfNot` in a test only helps once the fixture has been built without throwing.
- Paging with `Skip` and `Take` and no `OrderBy` gives no promised order, so the sort is part of the fix and not decoration.

**Where the AI cost me time:**
- The first version of the factory could not skip, and I committed it after a local run that showed one failure. It reached `main` and made `dotnet test` red locally until the fix.
- The expected test count I was given was wrong (82 given, 81 real).
- A leftover placeholder shipped in Decision 45 because the script that wrote it did not check for it.

**Result:** RESOLVED for the test cases list. The CI run on `main` after the merge was green for `api`, `frontend` and `e2e`. Limits: defects, test runs, audit logs and the projects list still have no bounds check or total count, only the test cases list was fixed, and only negative paging has a PostgreSQL test so far.

**Source verification:** PostgreSQL's error text in the failing CI log. Testcontainers for .NET build warning about the obsolete constructor. Microsoft Learn on EF Core paging and ordering. GitHub Docs on workflow triggers for `pull_request` and `push`.

---

### Decision 47: Every List Rejects Bad Paging Values And Has A Stable Order

**Date:** November 7, 2026

**Context:** CODE_REVIEW.md 3.7. Decision 46 fixed the test cases list after a real PostgreSQL showed that a negative `offset` or `limit` answers 500, and that no list had a maximum page size. The same hole was in the defects, projects, test runs and audit log lists.

**What I asked the AI:** To apply the shared `Paging.Validate` rule to each remaining list, one list per pull request, written test first, and to keep the response bodies unchanged so the frontend does not break.

**What it gave me:**
1. For each list, a test file with the four invalid values (`offset=-5`, `limit=-1`, `limit=0`, `limit=201`) and one test for the largest allowed page (`limit=200`).
2. A change in each controller that calls `Paging.Validate` and answers 400 `INVALID_PAGING`.
3. A tiebreaker on `Id` after the main sort, so rows with the same timestamp never swap places between pages.
4. A line in the README known limitations for each list, updated in the same pull request.

**What I changed and why:**
1. One list per pull request, with the red run seen before the fix. Defects: `Failed: 4`, then `Passed: 83` (86 in total). Test runs: `Failed: 4, Passed: 90`, then `Passed: 94` (97 in total). Audit log: `Failed: 4, Passed: 95`, then `Passed: 99` (102 in total). The projects list was done in another session with 6 new tests (86 to 92 in total), and I did not record its red run here.
2. After each controller change I ran `git diff --stat` and compared it with what I expected. The test runs diff was 5 insertions and no deletions, where I had been told 6, so I trusted the output and not the estimate.
3. The paging check sits after the access check, so a caller with no access still gets 401 or 403 and never learns anything from a 400.
4. In the audit log, the paging check sits after the sign in check, so an anonymous caller still gets 401. The existing five audit log tests still pass because the default limit of 100 is inside the allowed range.
5. I kept every response body as it was. Wrapping a list as `{ items, total }` would break the frontend, which reads a plain array with `Array.isArray`.

**What I did not understand at first:**
- Sorting by one column is not enough for paging. Two rows with the same timestamp can come back in a different order on the next query, so a row can appear on two pages or on none. A second sort key that is unique (`Id`) makes the order stable.
- A default page size is also a limit. The Projects page does not pass a limit, so it shows the newest 50 projects. That is fine today, but it needs a total count and a "next page" before a user can have more.
- Only the audit log returns a total count, because it already had one before this work.
- A `git pull` made between two commits on a feature branch can open a merge message editor (nano). `Ctrl+X` closes it, and the merge is recorded.

**Where the AI cost me time:**
- A guessed diff size (6 insertions) did not match the real one (5), which is why I now compare against the output and not the estimate.
- Switching AI in the middle of the defects pull request repeated a step and opened the merge editor. Switching between pull requests has been fine.

**Result:** RESOLVED for the test cases, defects, projects, test runs and audit log lists. Limits: the test run results list is still unbounded, only the audit log returns a total count, the Projects page shows at most the newest 50 projects, and none of these lists has a test on a real PostgreSQL except the test cases list.

**Source verification:** The PostgreSQL error text in the CI log from Decision 46 (`LIMIT must not be negative`, `OFFSET must not be negative`). Microsoft Learn on EF Core paging and ordering. The CI runs on `main` after each merge.

---

### Decision 48: The OpenAPI Document Is Served, And Microsoft.OpenApi Is Upgraded Instead Of Removed

**Date:** November 8, 2026

**Context:** CODE_REVIEW.md 3.6 and 2.7, and brief 3.2, which asks for an OpenAPI spec served by the app. `Microsoft.AspNetCore.OpenApi` was referenced in the project, but `Program.cs` never called `AddOpenApi` or `MapOpenApi`, so `/openapi/v1.json` answered 404. Every `dotnet build` also printed warning NU1903 for `Microsoft.OpenApi` 2.0.0 (GHSA-v5pm-xwqc-g5wc). The review suggested removing that package because the spec was not served, but serving the spec is the reason to keep it.

**What I asked the AI:** How to serve the spec with the built in generator, and how to clear the advisory without removing the package. I also asked for a written brief at the start of each pull request, so that another AI could pick the work up safely.

**What it gave me:**
1. A written PR brief: goal, branch, the expected red and green counts, the expected diff size, and a stop rule if any number differed.
2. Six tests in `OpenApiTests`: the document is served as JSON without signing in, it declares an OpenAPI 3 version, and four main endpoints are listed.
3. Four lines in `Program.cs` (`AddOpenApi` and `MapOpenApi`, with comments) and one line in the project file, a direct reference to `Microsoft.OpenApi` 2.7.5.
4. Guarded edit scripts that stop if the text they look for is not there exactly once.

**What I changed and why:**
1. Wrote the tests first and saw them fail: `Failed: 6, Passed: 99, Skipped: 3, Total: 108`. After the change: `Failed: 0, Passed: 105, Skipped: 3, Total: 108`.
2. Upgraded instead of removing. The advisory text (GitHub advisory GHSA-v5pm-xwqc-g5wc, CVE-2026-49451, read on osv.dev) says the fix is 2.7.5 for the 2.x line and 3.5.4 for the 3.x line. I stayed on 2.x, and the build succeeded with 0 errors and no NU1903 line, which answered the one open question in the brief: the two packages work together.
3. Checked the diff size before committing: 5 insertions and no deletions (4 in `Program.cs`, 1 in the project file), as the brief said.
4. Opened the real running API in a browser, not only the test host: `/openapi/v1.json` returned an OpenAPI 3.1.1 document titled `Testify.Api | v1` with every controller route listed.
5. Updated the README and SECURITY.md in the same pull request, including the limits the document showed, and merged `main` into the branch before writing this entry, because the branch had been created before the last pull and would have clashed with Decision 47 in this file.

**What I did not understand at first:**
- `Microsoft.OpenApi` was not in my project file at all. It arrived through `Microsoft.AspNetCore.OpenApi`, which is why the warning named version 2.0.0. A direct reference to a higher version takes priority over the one that arrives indirectly.
- The advisory is about parsing a crafted document with circular references, which can crash the process. The API only generates a document and never parses one from outside, so the real exposure was small. Upgrading still removes the warning and the scanner flag, and it is cheaper than explaining an open advisory.
- Referencing a package is not the same as using it. Until `AddOpenApi` and `MapOpenApi` were called, the package sat in the project and the endpoint did not exist.
- The generated document is correct about routes and request bodies but shallow. It lists one 200 response for every endpoint, so it does not say that creating returns 201 or that errors are 400, 401, 403 or 404, and it does not mention the Bearer token.
- A branch made before pulling `main` starts from the old `main`. It still merges, but a docs edit at the end of a file that both sides changed would clash.

**Where the AI cost me time:** Nothing significant. The tests, the build and the browser check all matched what the brief predicted.

**Result:** RESOLVED. The brief's requirement is met: the app serves its OpenAPI document and the build no longer warns. Limits: the document has the default title and no description, lists only a 200 response per endpoint, does not describe the Bearer token, and is public in every environment. Adding response types and a security scheme would make it more useful to a reader of the spec.

**Source verification:** GitHub advisory GHSA-v5pm-xwqc-g5wc (CVE-2026-49451) as shown on osv.dev: the affected ranges and the fixed versions. The `dotnet build` output (0 errors, no NU1903) and the generated document opened in the browser.

---

### Decision 49: The API Image Builds And The Compose Stack Starts, Proven In CI

**Date:** November 10, 2026

**Context:** CODE_REVIEW.md 1.4 (the build and the port) and brief 3.3: `docker compose up` must give a working environment. The API Dockerfile ran `dotnet publish api/Testify.Api.csproj`, but compose built it with the `./api` folder as the context, so that path did not exist inside the build. Compose also mapped port 5000 to 5000 while the container listens on 8080. Docker Desktop does not start on my laptop (Decision 33), so the proof had to come from CI.

**What I asked the AI:** For a CI job that proves the API image builds and the stack starts, written so that I could see it fail for the right reason before the fix, and then the smallest fix. I also asked it to start the pull request with a written brief that names the expected red result and the expected size of each diff.

**What it gave me:**
1. The brief: goal, branch, the expected red (`MSB1009`, project file does not exist), the files the fix may touch, and a stop rule.
2. A `containers` job in `ci.yml`: check the compose file, build the API image, start postgres and the API, wait for `/api/v1/health`, check a CORS preflight from `http://localhost:3000`, print the image sizes, print the API log on failure, and always stop the stack.
3. A rewritten `api/Dockerfile` and a three line change in `docker-compose.yml`.

**What I changed and why:**
1. Committed the CI job first and let it fail. The log showed the predicted error at the publish step: `MSBUILD : error MSB1009: Project file does not exist. Switch: api/Testify.Api.csproj`.
2. Dockerfile: the build context is now the repo root, so the paths start with `api/`. The project file is copied and restored before the rest of the code, so the package restore is cached until the project file changes. The published files are copied with `--chown`, because the old `chown` ran before the copy and did nothing (review 4.4). The final image is still runtime only and still runs as a non-root user.
3. Compose: `context: .`, `dockerfile: api/Dockerfile`, and `"5000:8080"`. The frontend lines and `VITE_API_URL` on port 5000 are unchanged, because the browser reaches the API through the published host port.
4. Checked each diff against the brief: compose 3 insertions and 3 deletions, the Dockerfile 12 insertions and 7 deletions. The `ci.yml` diff showed 46 insertions and 1 deletion, not the "50 to 55 insertions and no deletions" I had been told. I looked at the removed line: it was the old last line, `retention-days: 7`, marked "No newline at end of file". The file had no final newline, and adding one makes Git show that line as removed and added again.
5. After the fix all four checks were green. In the `containers` log: one `curl: (56) Recv failure: Connection reset by peer` and then `The API is healthy`; the preflight answered `Access-Control-Allow-Origin: http://localhost:3000`; the API image `testify-app-api` was 240MB and `postgres:15-alpine` was 292MB.

**What I did not understand at first:**
- The path in a `COPY` or in `dotnet publish` is relative to the build context, not to where the Dockerfile sits. Compose chose `./api` as the context, so anything outside that folder did not exist during the build. Moving the context to the repo root and naming the Dockerfile with a path fixes both.
- A port mapping is host port, then container port. `"5000:5000"` published a port nothing was listening on, because the app listens on the 8080 set by `ASPNETCORE_URLS`. `EXPOSE` documents a port but does not publish one.
- One failed health request is expected while the container starts. The published port can accept a connection before the app inside is ready, so the first request can be reset. The loop retries for up to a minute, so a single early failure is not a failure of the job.
- The CORS preflight check proves more than a status code would: it shows that the `CORS_ALLOWED_ORIGINS` value from compose reaches the app inside the container.
- The image list in the log also shows many images that are not mine (the runner's own tooling). Only `testify-app-api` and the postgres image belong to this project.

**Where the AI cost me time:**
- The expected size of the `ci.yml` diff was wrong (50 to 55 insertions and no deletions, where the real one was 46 and 1). The stop rule triggered, and checking it cost a round trip, but it found a harmless cause.
- I pasted a second block while the first push was still printing, which mixed the output. The results were intact, but the terminal log was hard to read.

**Result:** RESOLVED for the API image and the compose stack of postgres and the API, proven in CI. Limits: the web app container is not started (its Dockerfile still runs the Vite dev server), the compose file still uses local development defaults for the JWT secret and the database password, the 240MB image size has not been broken down by layer, and the `containers` check covers the build, the startup, the health endpoint and the CORS header, not the business rules. I made it a required check on `main` after its first green run. The job did fail when it should (the MSB1009 run), which is the evidence that it can fail.

**Source verification:** The CI log of the failing run (the MSB1009 error at the publish step) and of the green run (health, CORS header, image sizes), and the diffs of `docker-compose.yml`, `api/Dockerfile` and `ci.yml`. Docker's documentation on the build context and on publishing ports is still to be read, and this line should say so once it has been.

---

### Decision 50: The Web App Image Is A Production Build Served By Non-Root nginx

**Date:** November 11, 2026

**Context:** CODE_REVIEW.md 4.4 and brief 3.3. `frontend/Dockerfile` was 8 lines: Node 18 (Vite 8 needs 20.19 or newer), `npm install` instead of `npm ci`, `COPY . .` so all source and build tools shipped, `CMD ["npm", "run", "dev"]` so the Vite dev server was the production command, `ENV VITE_API_URL` baking one environment into the image, and no `USER`, so it ran as root.

**What I asked the AI:** For a production frontend image that meets brief 3.3 (multi-stage, no build tools or source in the final image, non-root, nothing environment specific baked in), starting with a CI check that fails against the old Dockerfile, and a written brief before any code. I said nginx was fine as long as it fits the code review.

**What it gave me:**
1. The brief for the pull request: goal, what was wrong with the old file, the one real design question (the API address is baked in at build time), the files it expected to touch and a guard.
2. Two steps for the `containers` job: build the web app image, then check that it does not run as root (`id -u`) and does not contain Node.
3. A new `frontend/Dockerfile`, a new `frontend/nginx.conf`, and a change to the `frontend` service in `docker-compose.yml`.

**What I changed and why:**
1. Committed the CI check first. In CI the old image built fine (10 seconds) and then failed the new check with `The web app image runs as user id 0` and `The web app image runs as root`. `api`, `frontend` and `e2e` stayed green. Before this I ran `npm ci` and `npm run build` in `frontend` on my machine, and both worked, so the Dockerfile only had to repeat steps I had seen succeed.
2. Dockerfile: a `node:22-alpine` build stage that copies the package files and runs `npm ci` first, so the install is cached until the lockfile changes, then builds the site. A final stage on `nginxinc/nginx-unprivileged:stable-alpine` that copies only the built `dist` folder and the nginx config. No Node and no source in the final image.
3. `VITE_API_URL` is a build argument with no default, and the build stops with a clear message if it is empty. Compose passes `http://localhost:5000`. The old file set `http://localhost:5000/api/v1`, which also had the wrong shape, because the code adds the path itself (Decision 31).
4. `nginx.conf` listens on 8080 and sends any path that is not a file to `index.html`, so opening `/projects/abc` directly works with the client side router.
5. Compose: the address moved from `environment` to `build.args`, and the port mapping became `"3000:8080"`. The diff was 3 insertions and 3 deletions. The CI change was 12 insertions, where I had been told 13, and I used the real output.
6. After the fix all four checks were green. The check printed `The web app image runs as user id 101`, and the image list showed `testify-app-frontend` at 90.5MB.

**What I did not understand at first:**
- Vite replaces `VITE_` variables with their values while it builds the bundle, so the address is part of the files that nginx serves. Setting an environment variable on the running container does nothing. That is why it has to be a build argument, and why one image cannot serve two environments without a rebuild.
- An `ARG` exists only while the image is built. To make `npm run build` see it, the Dockerfile copies it into an `ENV` inside the build stage. That `ENV` does not reach the final stage, because the final stage starts from a different image.
- A non-root process cannot listen on ports below 1024, so the nginx image meant for non-root use listens on 8080 and runs as user id 101. That is why the compose mapping changed from 5173 to 8080.
- A single page app has no file for `/projects/abc`. Without the `try_files` fallback, nginx would answer 404 on a reload or a pasted link.
- Using `--entrypoint` in the check overrides the nginx start command, so `id -u` and `command -v node` run inside the image without starting the server.
- An image size is not only a property of the image. The same `postgres:15-alpine` tag showed 292MB in one CI run and 417MB in the next, and the API went from 240MB to 356MB, so the README records all three from one run and says not to compare across runs.

**Where the AI cost me time:**
- The expected size of the `ci.yml` change was wrong again (13 insertions, real 12). The terminal output is the referee.
- I stopped giving a clickable pull request link in my replies, and you had to ask for it back.
- I said the docs would go in before the merge, but the code PR was merged first, so the docs need their own small pull request, like the one after Decision 49.

**Result:** RESOLVED. The web app image builds in CI, runs as a non-root user (id 101), contains no Node, and is 90.5MB in the CI run for PR #70. The check that proves it failed against the old Dockerfile first. Limits:
- The web app container is built and checked but never started in CI, so nothing proves the database, API and web app work together yet. That is the next pull request.
- `stable-alpine` is a moving tag, not a pinned version, so the base image can change under a rebuild.
- nginx sets none of the security headers that the API sets (HSTS, `X-Content-Type-Options`, `X-Frame-Options`, a Content-Security-Policy), so the static site has no security headers yet.
- The API address is baked in at build time, so a different environment needs a new build.
- nginx is not set up as a reverse proxy for `/api`, which would remove the need for CORS. That is a possible future change with its own pull request. I did not claim it here.

**Alternatives considered:**
- Serve the built files from the API. Rejected: a UI-only change would need an API release and restart, and the API image would have to carry the web build.
- A Node static server such as `serve`. Rejected: the CI check requires that the final image contains no Node, so it would fail that check by design.
- Caddy. A reasonable option, and I read its static files quick start. I chose nginx for familiarity, and because there is an official non-root image (`nginx-unprivileged`, user id 101, port 8080).

**Source verification:** Pages I opened: the nginx documentation for `try_files` (ngx_http_core_module, nginx.org), the NGINX Admin Guide "Serving Static Content" (docs.nginx.com), the `nginx-unprivileged` repository on GitHub and its Docker Hub page, and the Caddy static files quick start (caddyserver.com). Also the CI log of the failing run (build passed, then `runs as user id 0` and `runs as root`) and of the green run (`runs as user id 101`, `testify-app-frontend` 90.5MB). The local `npm ci` and `npm run build` output. The diffs of `frontend/Dockerfile`, `frontend/nginx.conf`, `docker-compose.yml` and `ci.yml`.

---

### Decision 51: The Whole Stack Starts In CI

**Date:** November 11, 2026

**Context:** CODE_REVIEW.md 4.1 and 1.4. Each container had been built or started on its own, but nothing showed the database, the API and the web app running together, that nginx serves the page, that a direct visit to a client side route works, or that the API address reached the bundle.

**What I asked the AI:** For `containers` job steps that start the web app next to the API and database and check the site, written so that I could see a check fail first, with a brief before any code.

**What it gave me:**
1. The brief. It said I should not expect a natural red, because the image and the nginx config already existed, so the first commit would ask for a wrong API address on purpose.
2. Four steps: start the web app, check `/` serves the page, check `/projects/abc` answers 200 with the same page, check the JavaScript bundle contains the API address.

**What I changed and why:**
1. Committed the checks with `http://localhost:9999` as the expected address (23 insertions). In CI the first three new steps were green and only the address check failed, after printing `The bundle is /assets/index-Bs4FNZar.js`. So the checks can fail, and the nginx fallback works in a real container.
2. Changed the address to `http://localhost:5000` (1 insertion, 1 deletion). All four checks went green (`api` 46s, `containers` 59s, `e2e` 43s, `frontend` 19s).
3. `e2e` had failed once before the fix, at the Playwright browser install step, with `Temporary failure resolving` for the Ubuntu package servers after 3 minutes 20 seconds. The runner could not reach the network, and the change only touched the `containers` job. The next run passed.
4. Alternatives for the web server (nginx, Caddy, a Node server, the API) are recorded in Decision 50, with the pages I read.

**What I did not understand at first:**
- `curl -s` with `-w "%{http_code}"` prints the status code and lets the script test it, which is how the route check tells a real page from a 404.
- The static file name has a hash (`index-Bs4FNZar.js`), so the check finds the bundle name in the HTML and does not hard code it.
- A failing job is not always a failing change. The `e2e` red was the runner's network, and the only way to know was to read the log and run it again.

**Where the AI cost me time:**
- A research summary from another AI said nginx proxies `/api` and uses `nginx:alpine`. Neither is true for this repository, so I left both out of Decision 50.
- The pull request was merged before the docs were written, so these docs needed their own pull request again.
- I lost a round on a wrong inference about branch protection. The AI read a missing badge in a screenshot as proof, when I knew my own settings.

**Result:** RESOLVED. The database, API and web app start together in CI, the site is served, the client side route falls back to the page, and the API address is in the bundle. Limits: no browser test runs against the container stack, the web app is not shown calling the API, the compose file still uses local development defaults for secrets, and nginx does not proxy `/api` (a reverse proxy would remove the CORS setup, and is a possible future pull request).

**Source verification:** The CI logs of the red run (three new steps green, address check red) and the green run, and the failing `e2e` log (network errors, not our change).

---

### Decision 52: nginx Proxies /api So The Browser Sees One Origin

**Date:** November 12, 2026

**Context:** Deploying to Render (free plan) puts the web app and the API on different subdomains. The refresh cookie is `SameSite=Strict` (Decision 36), so a browser would not send it from one site to another and every reload would sign the user out. I believe two `onrender.com` subdomains count as different sites, but I have not verified that against the Public Suffix List. CORS would also have to be configured for the deployed address.

**What I asked the AI:** For the options, with the cost of each. They were: nginx proxies `/api` so the browser sees one origin (A), a `SameSite=None` cookie (B), or a custom domain (C, which costs money). I need free services only, so I chose A.

**What it gave me:**
1. The three options, with a recommendation for A because it removes both the cookie problem and CORS, and it fits the single entry point idea from my nginx research.
2. A brief that expected a red first: today nginx answers every unknown path with `index.html`, so `/api/v1/health` through the web app returns the page with a 200.
3. A CI step that checks the body, then an nginx config template, a Dockerfile change, a compose change and an updated bundle check.

**What I changed and why:**
1. Committed the CI check first (5 insertions). It failed as predicted: `GET /api/v1/health through the web app answered: <!doctype html>...`, then exit code 1. `curl -f` alone would have passed, because the status was 200, which is why the check reads the body.
2. `frontend/nginx.conf` became `frontend/nginx.conf.template` with a `location /api/` block that proxies to `${API_UPSTREAM}`. The image fills in `API_UPSTREAM` from the environment when the container starts, and the Dockerfile copies the template to `/etc/nginx/templates/`. The block sends `X-Forwarded-For` and `X-Forwarded-Proto`, turns on SNI for https upstreams, and sets a 90 second read timeout, because a free Render service sleeps when idle and takes about a minute to wake up.
3. Compose: the web service gets `API_UPSTREAM: http://api:8080`, and the `VITE_API_URL` build argument is now `/`. The existing `config.ts` strips trailing slashes, so `/` becomes an empty base and every call goes to the page's own origin. No frontend code changed.
4. The old bundle check asked for `http://localhost:5000`, which is now wrong by design. It became a check that the bundle does not contain `localhost:5000`, written as an explicit `if` so the step fails reliably.
5. After the fix all four checks were green and all four showed Required (`api` 49s, `containers` 1m, `e2e` 1m, `frontend` 12s). The health step printed the API's JSON through the web app.

**What I did not understand at first:**
- A proxy changes who the API talks to. The API now sees nginx's address, not the visitor's, so audit log addresses and the rate limit key are nginx's until the API reads the forwarded headers.
- The image only substitutes variables that exist in its environment. nginx's own variables such as `$uri` and `$scheme` in the template survived, which the green run showed.
- A status 200 does not prove the right content. The red run answered 200 with HTML.
- `proxy_pass` with no path after the address forwards the request path unchanged, so `/api/v1/health` reaches the API as `/api/v1/health`.

**Where the AI cost me time:**
- It told me a `curl -f` health check would be enough in an earlier idea, but the page fallback returns 200. I only saw the difference by reading the body in the red run.
- The first brief guessed 6 inserted lines for the check, and the real number was 5.

**Result:** RESOLVED for the container stack, proven in CI. Limits:
- Nothing has run on Render yet. The proxy to an https upstream (`Host` header, SNI) and the 90 second wake-up timeout are untested.
- The API sees nginx's address, so the audit log and the rate limit use the wrong client address until forwarded headers are read (review 2.7).
- `API_UPSTREAM` has no default, so a container started without it fails to start.
- CORS is still configured and still needed for local development on port 5173.

**Source verification:** The CI logs of the red run (HTML answered) and the green run (health JSON through the web app), the checks list showing four Required checks, and the diffs of the five changed files. I have not yet read Render's Docker documentation on how environment variables reach a build. That is a question for the next pull request.

---

### Decision 53: The API Accepts A DATABASE_URL And Converts It For Npgsql

**Date:** November 12, 2026

**Context:** Deploying to Render. Render hands a service its database as a `postgres://` URL, and a Blueprint cannot join pieces of text together, so it cannot build the `Host=...;Username=...` string that Npgsql expects. Until now the API only read `ConnectionStrings:DefaultConnection`. `DATABASE_URL` had been set in the old compose file but no code ever read it (Decision 29). Reading it also means no database password is ever pasted or committed. I believed Npgsql does not accept a URL, but I have not run a test that shows it.

**What I asked the AI:** How to let the Blueprint wire the database to the API without a pasted connection string, and to write it test first.

**What it gave me:**
1. A brief: the goal, the red I should expect (a compile error, because the class did not exist yet) and the files.
2. Five tests for a new `DatabaseUrl.ToConnectionString`: host, port, database, user and password are read; port 5432 when the URL has none; the `postgresql://` scheme works; a percent-encoded password is decoded; anything that is not a postgres URL throws a `FormatException`.
3. `api/Services/DatabaseUrl.cs` and a four line change in `Program.cs`: when `ConnectionStrings:DefaultConnection` is not set, `DATABASE_URL` is converted and used. The startup error now names both settings.

**What I changed and why:**
1. Committed the tests first. The `api` job failed at the test step with five errors, one per call site: `error CS0103: The name 'DatabaseUrl' does not exist in the current context` (lines 12, 25, 33, 41 and 52 of the test file). That is red for a missing class, not for a wrong answer, which I note because it proves less than a failing assertion does.
2. Wrote the class and the fallback. The connection string wins when both are set, so user secrets and compose behave as before.
3. Checked locally before committing: `dotnet format --verify-no-changes` printed nothing, the 7 new tests passed, and the whole suite showed `total: 115, failed: 0, succeeded: 112, skipped: 3`. The 3 skips are the PostgreSQL tests, which need Docker. The `Program.cs` diff was 4 insertions and 1 deletion, where I had been told 4 and 2, so I used the real output.
4. After the push all four checks were green and I merged.
5. Updated the README configuration table, SECURITY.md and the test counts in the same pull request as the Blueprint. The README and TEST_STRATEGY still said 81 tests, which had been out of date since Decision 46.

**What I did not understand at first:**
- A URL and a connection string describe the same thing in two shapes. Npgsql wants `Key=value;` pairs, and a URL puts the user, password, host, port and database in one address.
- The user name and password in a URL are percent-encoded, so `p@ss` is written `p%40ss`. `Uri.UnescapeDataString` undoes that. Without it a password with a symbol would be wrong without any error.
- `Uri.Port` is -1 when the URL has no port, so the code has to supply 5432 itself.
- A compile error and a failing assertion are both red, but they prove different things. This red proves the tests exist and call the new class. The green runs are what show the conversion is right.

**Where the AI cost me time:**
- Its estimate of the `Program.cs` diff (4 insertions and 2 deletions) was off by one. The terminal output is the referee.
- It expected the build to be quiet, but the test project prints a long `MSB3277` warning about two versions of `Microsoft.EntityFrameworkCore.Relational` (10.0.4 and 10.0.11). It is a warning, not an error, and it was there before this change.

**Result:** RESOLVED. The API starts from a `DATABASE_URL` when no connection string is set, and 112 plus 3 tests pass. Limits:
- Only the conversion is tested. No test connects to a PostgreSQL through a `DATABASE_URL`.
- The converter sets no SSL mode. Render's internal connection and its external one may need different settings, and nothing has run on Render yet.
- The `MSB3277` version conflict is still there and goes on the cleanup list.

**Source verification:** The CI log of the red run (five CS0103 errors in the `api` job's test step), the local `dotnet test` output (7 of 7, then 112 passed and 3 skipped of 115), and the `git diff --stat` output. Render's Blueprint reference lists `connectionString` as a property a database can hand to a service. I have not yet confirmed the exact format of that string beyond that.

---

### Decision 54: render.yaml Describes The Deployment, Checked Against Render's Schema

**Update (Decision 68):** the database part of this decision is superseded. The database moved to Neon and is no longer declared in `render.yaml`. The rest of the decision still stands.

**Date:** November 12, 2026

**Context:** CODE_REVIEW.md 4.3 and brief 3.4: infrastructure defined as code, with no setup that lives only in a dashboard. The only thing on Render was a free database, and that database expires 30 days after it is created. My earlier plan, written before I saw the expiry date, was to leave the database out of the Blueprint and paste its connection string. That was reversed once I saw that `testify-db-2` would be deleted on November 12.

**What I asked the AI:** For an infrastructure file for Render that uses only free services, with the browser seeing one origin (Decision 52), written so that I could see a check fail first. I said I need free services only.

**What it gave me:**
1. A split of the work into two pull requests: `DATABASE_URL` support first (Decision 53), then the Blueprint.
2. A CI step that downloads Render's JSON schema and validates `render.yaml` against it, committed before the file existed.
3. `render.yaml` with one free database, two Docker web services, `PORT=8080` on both, and a README section with the deploy steps and the backup note.

**What I changed and why:**
1. Committed the schema check first. The `containers` job failed at that step with `FileNotFoundError: [Errno 2] No such file or directory: 'render.yaml'`, after the virtual environment, the package install and the schema download had all worked in 3 seconds. So the schema URL is reachable from the runner.
2. Declared the database in the Blueprint and wired it with `fromDatabase`. A Blueprint can only wire a database it declares itself, so a hand-made database would have needed a pasted connection string.
3. Set an empty `ipAllowList` so the database accepts no connections from outside Render.
4. Used `autoDeployTrigger: checksPass` so a push to `main` deploys only after its checks have passed, which is the "deploy on merge" requirement without a separate pipeline.
5. Passed `VITE_API_URL=/` as an ordinary environment variable. Render's Docker documentation says it injects a service's environment variables as build args, so the Dockerfile's `ARG` receives it, and the build fails with its own message if it does not.
6. Wrote the two services' public addresses into the file as `testify-api.onrender.com` and `testify-web.onrender.com`, and put in the README what to change if Render picks other addresses.
7. After the file was added all four checks were green, with the schema step passing.

**What I did not understand at first:**
- A Blueprint can only hand a service the connection details of a database it declares in the same file.
- A web service on Render is told its port by the `PORT` variable and defaults to 10000. Ours listen on 8080, so the Blueprint has to say so.
- A free web service sleeps after 15 minutes without traffic and takes about a minute to wake up. That is why nginx waits 90 seconds in Decision 52, and it is a real limit on how the app feels.
- The 750 free hours a month are shared by all of a workspace's free web services. Two services that never slept would not fit, so the app depends on the sleeping.
- A free database is deleted 30 days after it is created. The schema comes back through migrations, but the data does not, so "backup strategy" for a free app means knowing that and saying so.

**Where the AI cost me time:**
- It first advised against declaring the database, then reversed after the expiry notice. That cost a round.
- It guessed 8 inserted lines for the schema check and the real number was 6.
- Part of the Blueprint page I fetched was trimmed from my view before I could quote it, so I wrote the file from reading it and relied on the schema check to catch mistakes, not on my memory of the fields.

**Result:** RESOLVED as a file that is valid against Render's schema. Nothing has been applied on Render yet. Limits:
- I have not confirmed that an empty `ipAllowList` means no outside access, only that the schema accepts it.
- I have not confirmed that the connection string `fromDatabase` supplies is the internal one, or that the converter accepts it.
- The hard-coded `.onrender.com` addresses may differ from what Render assigns.
- I believe a workspace can have only one free PostgreSQL database, so the old one has to be gone before applying.
- Whether the build argument reaches the Dockerfile on Render is documented but not seen working.
- The API still sees nginx's address instead of the visitor's (forwarded headers are still to do).

**Source verification:** Render's Blueprint YAML reference (the fields and the JSON schema link), Render's page on using secrets with Docker (environment variables become build args), the CI log of the red run (the `FileNotFoundError` after a successful schema download) and the green run (`render.yaml is valid`).

---

### Decision 55: Failed Sign Ins Are Throttled Per Email

**Date:** November 13, 2026

**Context:** CODE_REVIEW.md 2.7 and brief 3.5, which asks for rate limiting on the authentication endpoints. The only limit was one global rule of 100 requests a minute per IP address, which is weak against password guessing, and SECURITY.md listed lockout and stricter login limits as missing under A07. My plan was a stricter per IP limit plus forwarded headers. Looking at the deployment (Render's edge, then nginx, then Render's edge again) I could not verify which address the API would see. If forwarded headers are trusted wrongly anyone can fake an address and dodge the limit, and if they are not trusted every visitor shares nginx's address, so a strict limit would lock everyone out together.

**What I asked the AI:** For a stricter limit on sign in that still works behind the proxies on Render, written test first.

**What it gave me:**
1. The change of approach: count failed sign ins per email, which does not depend on addresses and behaves the same locally, in CI and on Render.
2. A brief with the rule (5 failures within 15 minutes, then 429 with the code `TOO_MANY_ATTEMPTS`, even with the right password, a successful sign in clears the count, unknown emails are counted too) and four tests, three of them expected to fail first.
3. A `LoginThrottle` service with a sliding window, six unit tests with a fake clock, and the edits to `Program.cs` and `AuthController.cs`.

**What I changed and why:**
1. Committed the four tests first. CI showed `Failed: 3, Passed: 116, Skipped: 0, Total: 119`, as predicted. The failures were the right password after 5 failures (expected `TooManyRequests`, got `OK`), an unknown email (expected `TooManyRequests`, got `Unauthorized`) and the throttle only affecting the failing email (expected `TooManyRequests`, got `OK`). The fourth test, that a good sign in clears the count, passes before and after on purpose.
2. The throttle is a singleton with in memory counts. The blocked check runs before the password check, so a correct guess cannot get through during an attack. Failures are recorded for unknown emails too, so the response does not reveal whether an account exists. The key ignores case and surrounding spaces.
3. The unit tests (the window passing, failures outside the window not counting, reset, key normalising) were written together with the class, so I did not see them red. Their only red would have been a compile error.
4. Registered `TimeProvider.System` and the throttle as singletons, so a test can move the clock.
5. After the change the whole suite ran with no failures locally (the 3 PostgreSQL tests skip without Docker), and all four checks were green in CI.

**What I did not understand at first:**
- A per IP limit and a proxy do not mix. Every request reaches the API from the proxy's address, and trusting `X-Forwarded-For` without knowing exactly which proxies sit in front lets a caller write whatever address they like.
- The throttle has to be a singleton. A controller is created for every request, so a throttle created with it would forget everything between requests.
- Order matters. If the password is checked first, a correct guess during an attack still signs in. The test for that is the first one.
- `TimeProvider` is the built in way to make time replaceable in a test, and a small class that overrides `GetUtcNow` is enough.
- A throttle that blocks by email can be turned against a user: anyone who knows an email can block it by failing on purpose. That is the usual cost of this defence, not a bug.

**Where the AI cost me time:**
- Its plan for this item was a stricter per IP limit with forwarded headers, and it reversed that after looking at how the deployed stack is wired.
- Its estimate of the red was right (3 failures of 4), which is why I trusted it, but I had to read the failure messages myself to see that all three failed for the right reason.

**Result:** RESOLVED. Failed sign ins are throttled per email. Limits:
- Anyone who knows an email can block it for up to 15 minutes.
- The counts are in memory, so they reset when the API restarts and are not shared between instances. Render's free plan runs one instance, so that is acceptable here.
- Once the table passes 10,000 emails, expired entries are swept when a failure is recorded. Memory is bounded in practice but not by a hard cap.
- Failed sign ins are still not recorded in the audit log, and the global per IP limit is still weak behind a proxy because forwarded headers are not read.
- Registration has no stricter limit.
- I have not read OWASP's guidance on account lockout. That is still to do.

**Source verification:** The CI log of the red run (three failed tests with their messages, `Failed: 3, Passed: 116, Total: 119`), the local `dotnet test` output and the green CI run. I have not yet read OWASP's Authentication Cheat Sheet on lockout and throttling.

---

### Decision 56: Every API Error Uses One Shape

**Date:** November 13, 2026

**Context:** CODE_REVIEW.md 3.8 and brief 3.2, which asks for one consistent error response shape across every endpoint. The API's own code returns `{ "error": { "message", "code" }, "status": 4xx }`, but anything the framework produces itself (malformed JSON, an id in the address that is not a Guid, and every bare `NotFound()`, which `[ApiController]` converts) comes out as ProblemDetails with `type`, `title` and `traceId`. Clients saw two shapes.

**What I asked the AI:** For one consistent shape without rewriting every controller, written test first.

**What it gave me:**
1. The options: change every hand-written error to ProblemDetails (hundreds of lines, and every existing test and the frontend would see a new shape), replace the framework's error factories one by one, or rewrite ProblemDetails into our shape in one place.
2. A brief that chose the third: one result filter. It said to expect three failures out of four tests, with the fourth (a wrong password keeps its own shape) passing before and after on purpose.
3. `api/Filters/ErrorShapeFilter.cs`, registered globally in `Program.cs`.

**What I changed and why:**
1. Committed the four tests first. CI showed `Failed: 3, Passed: 126, Skipped: 0, Total: 129`, as predicted. All three failed with `KeyNotFoundException` at the line that reads the `error` property, which comes after the status assertion, so the status codes were already right and only the body shape was wrong.
2. The filter is an `IAlwaysRunResultFilter`, because the automatic 400 for a bad request is produced by an action filter that short-circuits, and a plain result filter would not see it. It rewrites a ProblemDetails result and also a bare status code result (such as `NotFound()`), because I could not tell from here which of two framework filters runs first. Errors the controllers already shape are anonymous objects, so they pass through untouched.
3. Messages are fixed text per status code, not copied from the framework, so no internal detail reaches the client.
4. After the change the four tests passed, the whole suite ran with `failed: 0` locally (the 3 PostgreSQL tests skip without Docker), and all four checks were green in CI.

**What I did not understand at first:**
- Result filters and action filters are separate stages. The automatic 400 comes from an action filter, and an ordinary result filter does not run for a short-circuited result. `IAlwaysRunResultFilter` is the interface made for that.
- `ValidationProblemDetails` is a kind of `ProblemDetails`, so one check catches both. A bare `NotFound()` is a different thing, a `StatusCodeResult` with no body, which `[ApiController]` turns into ProblemDetails later.
- A test that asserts both the status and the body shape separates "the status is wrong" from "the shape is wrong". Here only the shape was wrong.
- Anonymous types are compared by their members, so the filter returns a tuple for the message and code and builds the body once.

**Where the AI cost me time:**
- It could not say which of the two framework filters runs first, so the filter handles both. That is safe but covers a case I could not confirm happens.
- I did not look at what changed on the runner. The CI log paths show the .NET SDK went from 10.0.404 (PR 7's red run) to 11.0.100. The build still targets net10.0 and everything ran, but I did not find out why.

**Result:** RESOLVED for the errors the framework builds from ProblemDetails or a bare status code. Limits:
- The body of an unhandled exception (a 500) is not covered. No endpoint throws, so I could not write the test first, and I left it out instead of shipping it untested.
- Validation details are not passed on. A bad request says only that the request is not valid, so a client cannot tell which field failed.
- Errors written by middleware, such as the rate limiter's 429 from AspNetCoreRateLimit, are not controller results, so this filter does not see them.
- I have not read Microsoft's documentation on filters. That is still to do.

**Source verification:** The CI log of the red run (three failures with their `KeyNotFoundException` at line 23 of the test file, `Failed: 3, Passed: 126, Total: 129`), the local `dotnet test` output, and the green CI run. I have not yet read Microsoft Learn's pages on ASP.NET Core filters and on handling errors in web APIs.

---

### Decision 57: CORS Only Allows The Methods And Headers The App Uses

**Date:** November 14, 2026

**Context:** CODE_REVIEW.md 2.7 and brief 3.5. The CORS origin list was already explicit (never `*`, Decision 32), but `Program.cs` still called `AllowAnyMethod()` and `AllowAnyHeader()`, and SECURITY.md listed that as a gap under A05. The web app only uses five methods (GET, POST, PUT, PATCH, DELETE) and sends two headers (`Content-Type` and `Authorization`), so that is all the policy needs to allow.

**What I asked the AI:** To narrow the policy without breaking the app, written test first.

**What it gave me:**
1. A brief with the rule and eight tests. The rule assumed that a preflight for a method or header the policy does not allow gets no `Access-Control-Allow-Origin` header. The brief said this was a belief to be checked by the tests.
2. A two line change in `Program.cs`: `WithMethods(...)` and `WithHeaders(...)` instead of the two `AllowAny` calls.

**What I changed and why:**
1. Committed the tests first. CI showed `Failed: 2, Passed: 135, Skipped: 0, Total: 137`, as predicted, both `Expected: False, Actual: True` (lines 51 and 59 of the test file).
2. Made the two line change. The same two tests still failed locally (`total: 10, failed: 2, succeeded: 8`) and in CI on that commit. So the change was fine and my tests were asserting the wrong thing: the middleware sends `Access-Control-Allow-Origin` for an allowed origin whatever the method or headers are. What changes is `Access-Control-Allow-Methods` and `Access-Control-Allow-Headers`, which the browser then checks.
3. Rewrote the tests to check those two headers, with the response headers in each failure message. I ran them locally against the old policy first (`git checkout main -- api/Program.cs`): the `TRACE` and `x-custom-header` tests failed and the other six passed (`Failed: 2, Passed: 6, Total: 8`). The failure messages showed the old policy echoing the request back: `Access-Control-Allow-Methods=TRACE` and `Access-Control-Allow-Headers=x-custom-header`. So `AllowAnyMethod` and `AllowAnyHeader` agree to whatever is asked for. Then with the narrowed policy all eight passed (`Passed: 8, Total: 8`). All four checks were green in CI.
4. `AllowCredentials()` and the origin list are unchanged, because the refresh cookie needs credentials.

**What I did not understand at first:**
- A preflight answer is several headers, and they say different things. `Access-Control-Allow-Origin` says the origin may talk to the API at all. `Access-Control-Allow-Methods` and `Access-Control-Allow-Headers` say what it may do. The browser checks all of them, so a test must look at the right one.
- A red run proves a test can fail. It does not prove the fix can turn it green. The first red here was real (the old policy answered a `TRACE` preflight), but the green condition I had written could never be reached.
- A JSON body (`Content-Type: application/json`) and an `Authorization` header both make a request "not simple", which is why every call from the web app is preflighted. Any header the app sends must be in the list, or the browser blocks the call.
- CORS is enforced by browsers, not the server. A script or `curl` ignores it, so this narrows what a web page can do and is not an access control.

**Where the AI cost me time:**
- The brief stated a belief about the CORS middleware as the rule for the tests. It was wrong, and it cost two extra rounds.
- The expected totals in the brief (10) counted two older tests that the new test filter does not match. The real totals were 8.
- I pushed the docs commits before the tests were green, so the first draft of this entry claimed results that had not happened. This entry replaces it.
- I also told you Decision 56 was missing from the log after its merge. It was already there. I had not read the diff in the `git pull` output.

**Result:** RESOLVED. Limits:
- A future header (for example a request id) needs a policy change, or the browser blocks it.
- `AllowedHosts` is still `*`.
- Behind the nginx proxy the browser calls the API on its own origin, so CORS is not used there. This change matters for local development on port 5173 and for anyone running the web app elsewhere.
- I have not read Microsoft's documentation on CORS in ASP.NET Core. That is still to do.

**Source verification:** The CI log of the first red run (two failures at lines 51 and 59, `Failed: 2, Passed: 135, Total: 137`), the local runs against the old policy and the narrowed one, and the green CI run including `e2e`. I have not yet read Microsoft Learn's page on enabling CORS.

---

### Decision 58: CI Fails On High Severity Audit Findings, And Dependabot Is Configured

**Date:** November 15, 2026

**Context:** CODE_REVIEW.md 2.7 and brief 3.5: dependency scanning with findings triaged, not ignored. SECURITY.md claimed Dependabot was enabled, but there was no `.github/dependabot.yml` (review 2.7), and `npm audit` reported findings that nobody had triaged. SECURITY.md said 3 frontend vulnerabilities, and the real number was 4.

**What I asked the AI:** To triage the `npm audit` output, fix what can be fixed without a breaking change, and make CI fail on what matters, with a failing check first.

**What it gave me:**
1. A triage of the four findings: `vite` and `source-map-js` (high, dev tooling) fixable without a breaking change, and `react-router` and `react-router-dom` (moderate) fixable only with a breaking major upgrade.
2. `dotnet list package --vulnerable --include-transitive`, which found no vulnerable NuGet packages. That confirms the fix from Decision 48.
3. An audit step for the `frontend` job (`npm audit --audit-level=high`), written before the fix.
4. A Dependabot configuration for npm, NuGet, GitHub Actions and the two Dockerfiles, with a limit of two open pull requests per ecosystem.

**What I changed and why:**
1. Committed the audit step first. The `frontend` job failed at it with `4 vulnerabilities (2 moderate, 2 high)` and exit code 1, naming `source-map-js` and `vite` as high. The CI change was 2 insertions, where I had been told 3.
2. Ran `npm audit fix` in `frontend`, which changed only `package-lock.json`. Then `npm ci`, `npx tsc -b`, `npm run lint`, `npm run build` and `npm audit --audit-level=high` all passed locally, and the audit exited with 0. All four CI checks were green, including the web image build and the browser tests, which both use the new lockfile.
3. Did not force the `react-router` upgrade. It is a breaking major version, and Decision 19 recorded problems with react-router 7 when I tried it. Dependabot will propose it, so CI and the browser tests can check it.
4. I decided the `react-router` finding does not apply from the advisory titles and from the code, not from a test: the SSR hydration issue needs server rendering, which this app does not use, and every link target we build starts with a fixed `/projects` path.

**What I did not understand at first:**
- `npm audit` exits with a failure code when a finding at or above the chosen level exists, which is what makes it usable in CI. `--audit-level=high` ignores moderate and low findings.
- `npm audit fix` stays inside the version ranges in `package.json`, so it only edits the lockfile when the fixed version fits the range. `--force` is the flag that crosses a major version.
- A lockfile change reaches the Docker build as well, because the frontend image runs `npm ci`. That is why the `containers` check matters for a lockfile-only change.
- Dependabot configuration is only checked by GitHub after it is on the default branch, so a mistake in it cannot show in a pull request check.
- The vulnerable versions of `vite` and `source-map-js` are in dev tooling. The deployed site is static files from `npm run build`, so those two do not run in production.

**Where the AI cost me time:**
- SECURITY.md and the README had both said Dependabot was configured and the findings were low risk, with no config file and no triage behind it. It is the same habit as review section 5.
- The expected size of the CI change was off by one (3 against 2).

**Result:** RESOLVED for the high findings. Limits:
- One moderate finding remains: react-router 6. I have read only the advisory titles, not the advisories, and I have not tested the open redirect.
- The Dependabot file has not been validated by GitHub yet.
- `npm audit` only sees what the advisory database knows at the time it runs, so a new advisory can turn the check red on an unchanged commit.
- The NuGet check is a one-off command, not a CI step.

**Source verification:** The CI log of the red run (`4 vulnerabilities (2 moderate, 2 high)`, exit code 1), the local `npm audit`, `dotnet list package --vulnerable` output and the green CI run. I have not yet read the full text of the react-router advisories or GitHub's documentation on `dependabot.yml`.

---

### Decision 59: nginx Sends Security Headers For The Web App

**Date:** November 15, 2026

**Context:** Brief 3.5 asks for security headers (CSP, HSTS, X-Content-Type-Options, X-Frame-Options). The API sets them (Decision 29 onwards), but the static site served by nginx sent none, which Decision 50 recorded as a limit. A browser loads the site from nginx, so that is where headers such as `X-Frame-Options` and a CSP matter most.

**What I asked the AI:** For the headers the site should send, with a CSP that fits this React app, written so that I could see a check fail first.

**What it gave me:**
1. A brief: the five headers, kept in `location /` only because the API already sets its own, and a CSP of `default-src 'self'` with `script-src 'self'`, `style-src 'self' 'unsafe-inline'`, `img-src 'self' data:`, `connect-src 'self'`, `frame-ancestors 'none'`, `base-uri 'self'` and `form-action 'self'`.
2. A CI step in the `containers` job that fetches `/` from the web container and checks that each header is present.
3. The change to `frontend/nginx.conf.template`.

**What I changed and why:**
1. Committed the check first (10 insertions). In CI the response showed only nginx's defaults (`Server: nginx/1.30.6`, `Content-Type`, `ETag` and so on) and the step failed with `Missing header: x-content-type-options: nosniff`.
2. Added the five `add_header` lines to `location /` with `always`, so error responses carry them too. They stay out of `location /api/`, because an `add_header` inside a location replaces any set above it, and the API sends its own headers.
3. Kept `unsafe-inline` for styles only. The React code uses inline `style` attributes in many components, so a stricter style policy would break the page. Scripts stay `'self'`: the built `index.html` has one module script from `/assets/` and no inline script.
4. `connect-src 'self'` is enough because the browser calls the API on the page's own origin through the nginx proxy (Decision 52).
5. Updated SECURITY.md, the README and the test strategy in the same push, so the docs are on the branch before the merge. All four checks were green.

**What I did not understand at first:**
- `add_header` in a location replaces headers inherited from the server level, so putting some at the server level and some in a location would have lost the first ones.
- An internal redirect from `try_files` to `/index.html` enters `location /` again, so the fallback page gets the headers as well. That is why a direct visit to a client side route is covered.
- A CSP is an allowlist the browser enforces. `curl` can show that the header is present, but only a browser can show that the page still works under it.
- `Strict-Transport-Security` is ignored over plain http, so CI can see the header but it only has an effect once the site is served over HTTPS.

**Where the AI cost me time:** Nothing significant. The red matched the prediction.

**Result:** RESOLVED for the headers being present. Limits:
- No test loads the page in a browser against the container stack, so a CSP mistake would only show in a real browser's console. I need to check the console for CSP errors once the app is live on Render.
- `style-src` allows `'unsafe-inline'`, which weakens the CSP for styles.
- HSTS has no `preload` and has not been verified over HTTPS.
- I have not read nginx's documentation on `add_header` or MDN's documentation on CSP. That is still to do.

**Source verification:** The CI log of the red run (the response headers and `Missing header: x-content-type-options: nosniff`), the `Vite` build output that shows one module script and no inline script, and the green CI run.

---

### Decision 60: A Defect Gets A Resolved Date, And The Dead Invitation Code Is Removed

**Date:** November 16, 2026

**Context:** CODE_REVIEW.md 3.11. `ProjectMembersController.InviteMember` generated an invite token, emailed it, and never stored it, so nothing could ever validate it. The email linked to `/accept-invite`, a page that does not exist, and the brief lists email notifications as out of scope. Separately, the `Defect` table has a `ResolvedAt` column that nothing ever set.

**What I asked the AI:** To check each item in 3.11 against the brief, say what to cut, what to fix and what to leave, and to write the fix for the resolved date test first.

**What it gave me:**
1. A verdict per item: remove the invite token and the invitation email, fix `ResolvedAt`, and leave (but document) the members list endpoint, editing a defect's title, description and severity, and the hardcoded address in the reset email.
2. Four tests for the resolved date, with the rule: moving a defect to Resolved or Closed sets the date if it is not set, and moving it back to Open or In Progress clears it. This is the pattern `TestRunsController` already uses for `CompletedAt`. In Progress having no date was expected to pass before and after on purpose.
3. A two line change in `UpdateDefect`, and the removal of `SendInvitationEmailAsync` from the interface, the mock and the test double.

**What I changed and why:**
1. Committed the tests first. CI showed `Failed: 3, Passed: 138, Skipped: 0, Total: 141`, as predicted. `Resolved_SetsResolvedAt` and `Closed_SetsResolvedAt` failed with `Expected: Not Null, Actual: Null` (lines 55 and 65). `Reopening_ClearsResolvedAt` failed at line 73, which is its precondition (the date after Resolved), so the "reopening clears it" half could not be seen red until the setting half existed. `Test-Path api.tests\UnitTest1.cs` printed `False`: the empty test the review mentioned was already gone.
2. Set `ResolvedAt` in `UpdateDefect` (2 insertions, where I had been told 3). The four tests passed locally.
3. Removed the invite token, the email call and the `IEmailService` field from `ProjectMembersController`, the invitation method from the interface and the mock (20 lines), and from `CapturingEmailService`. The commit was 3 files, 1 insertion and 35 deletions. `dotnet format` printed nothing, and the whole suite ran `Failed: 0, Passed: 138, Skipped: 3, Total: 141`. The invite tests in `AuthorizationTests` and `AuditLogAccessTests` still pass, which proves inviting works without the email. All four checks were green in CI.
4. Left alone, and documented as limits: the members list endpoint (not in the brief, and no screen invites anyone), editing a defect's title, description and severity (the brief only needs status changes), and the reset email's address of `localhost:5173`, because there is no reset page in the frontend and the email is mocked.
5. The docs for this change were written before the nginx security headers pull request had merged, so the Decision 60 entry waited for it. Appending to the same place in the log from two branches would have conflicted.

**What I did not understand at first:**
- Removing a method from an interface breaks every class that implements it, including the test double in the test project. The compiler lists them, but only a build shows them.
- `req.Status is "Resolved" or "Closed"` is a C# pattern that checks a value against several constants without repeating the variable. `defect.ResolvedAt ?? DateTime.UtcNow` keeps an existing date and only fills an empty one, so resolving twice does not move the date.
- The invite flow added the member first and sent the email after, so the token was decorative: nothing depended on it. That is why it could go without changing behaviour.
- A test that checks two steps (resolve, then reopen) fails at the first step while that step is missing, so a red run cannot show the second step. The green run is what covers it.
- A script that edits several files and then checks a precondition has already changed the earlier files when the check fails. The guard has to come first, or the edits have to be undoable.
- A pull request opened as a draft has no merge button until it is marked ready for review. I could not find where to merge the nginx pull request because it was still a draft.

**Where the AI cost me time:**
- The expected size of the `DefectsController` change was off by one (3 insertions against 2).
- The reopening test could not be seen red for its own reason, which I did not point out in the brief. It only showed in the failure line number.
- The docs script put its precondition check after the file edits, so it stopped halfway and I had to commit the partial result first.
- The steps for the nginx pull request opened it as a draft and never said to mark it ready, so it sat unmerged for two pull requests.

**Result:** RESOLVED. Limits:
- Nothing sets a resolved date for defects that were resolved before this change, so existing rows keep a null date.
- The members list endpoint, editing a defect's other fields and the reset email link are still open, and are listed in the README.
- `PUT` on a defect still only changes its status.

**Source verification:** The CI log of the red run (`Failed: 3, Passed: 138, Total: 141`, failures at lines 55, 65 and 73), the local `dotnet test` runs (4 of 4, then 138 passed with 3 skipped of 141), `dotnet format` and the diffs of the changed files.

---

### Decision 61: A New Advisory Turned The Audit Red On Every Pull Request, So The Gate Covers What Ships

**Date:** November 18, 2026

**Context:** Dependabot opened eleven pull requests on November 15 (Decision 58). I tried to merge six of them (#85 setup-node, #82 upload-artifact, #87 oxlint, #89 coverlet, #91 Mvc.Testing, #90 EF Core InMemory). Every one failed at the `Audit dependencies` step of the `frontend` job with `7 vulnerabilities (2 moderate, 5 high)`. Five of them did not touch the frontend's dependencies at all. The cause was a new high severity advisory for `picomatch` (ReDoS through repeated extglobs, GHSA-fc5q-39xc-vjpf), reaching the project through `fdir`, `tinyglobby`, `vite` and `@vitejs/plugin-react`. `main` itself would fail the same check, so the gate blocked all work. Decision 58 had listed this as a limit: a new advisory can turn the check red on an unchanged commit.

**What I asked the AI:** How to read six identical failures on unrelated branches, whether the finding is real, and what to do.

**What it gave me:**
1. A reading of the output: the same seven findings on every branch means the cause is in `main`, not in the pull requests. The only fix npm offered was `npm audit fix --force`, which would install `vite@6.2.7`, a breaking downgrade, and the advisory range is `*`, which suggests no patched version exists.
2. A chain of reasoning: `picomatch` is only used by the build tools. The deployed site is static files built from React, `react-dom` and `react-router-dom`, so the vulnerable package does not ship.
3. A plan: make the blocking audit cover only the production dependencies, and keep a report-only step for the whole tree so the build tool findings stay visible.

**What I changed and why:**
1. Kept the six red runs as the evidence of the failure, instead of writing a new failing check: the same output on six branches is a stronger red than a made up one.
2. Checked locally before changing the gate. `npm ls picomatch --omit=dev` printed `(empty)`, and `npm audit --omit=dev --audit-level=high` exited with 0 and listed only the known moderate react-router finding. Those two outputs are the evidence that `picomatch` is not in anything that ships. I would have stopped if either had said otherwise.
3. Replaced the one audit step with two. `Audit production dependencies` runs `npm audit --omit=dev --audit-level=high` and blocks the merge. `Report all dependency findings (does not block)` runs the full audit with `continue-on-error: true`, so its output stays in every run's log without failing the job.
4. Recorded `picomatch` in SECURITY.md as a triaged limit, and updated the README wording.
5. All four checks were green on the pull request.

**What I did not understand at first:**
- `npm audit` has no ignore list. The only choice is what it covers, so the design question is which dependencies the gate is about.
- `--omit=dev` audits only the dependencies that end up in the deployed app. A vulnerability in a build tool is a risk to the developer machine and to CI, not to users.
- A gate that blocks on something that does not reach users stops all work for no gain. The opposite mistake is a report that nobody reads. The report step is named so that it says it does not block, and Decision 30 is the reminder of what a gate that cannot fail looks like. This one is a gate for production dependencies and a report for the rest, and the names say which is which.
- A security gate can go red with no change to the code. I had listed that as a limit in Decision 58 without deciding what to do about it.

**Where the AI cost me time:**
- The Dependabot triage came three days after the pull requests opened, because I put it after the nginx and dead code work. By then the audit had turned red on all of them.
- My plan called most of them "merge if green" and said a green run would prove each change. I did not allow for the audit gate failing on all of them for a reason unrelated to the change, so each one was blocked until now.

**Result:** RESOLVED for the gate. The six Dependabot pull requests are rebased and merged separately after this one. Limits:
- `picomatch` has no patched version yet. I have read only the advisory title, so I do not know the exact conditions for the ReDoS, and I have not tested that the build tools never pass it a hostile pattern.
- The report step can be ignored by anyone. It is only as good as someone reading it.
- The production audit does not cover the build tools. A serious advisory in a tool that signs or publishes the build would need a different decision.
- I have not read npm's documentation on `npm audit --omit`. That is still to do.

**Source verification:** The six CI logs of the failed `Audit dependencies` steps (all showing `7 vulnerabilities (2 moderate, 5 high)` and the same `picomatch` chain), the local `npm ls picomatch --omit=dev` and `npm audit --omit=dev` output, and the green CI run on this pull request.

---

### Decision 62: The Dependabot Pull Requests Are Triaged, And Two Of Dependabot's Own Rules Cost Me Time

**Date:** November 19, 2026

**Context:** Dependabot opened eleven pull requests on November 15 (Decision 58). They sat for three days, because I put the triage after the nginx and dead code work, and by the time I started the audit gate had turned red on all of them (Decision 61). Each had to be judged by what it changes: four moved the runtime or the toolchain to a major version the project is not built or tested on, and the rest were ordinary bumps.

**What I asked the AI:** Which to merge, which to close and in what order, and how to merge them when branch protection requires each branch to be up to date.

**What it gave me:**
1. A triage by title: close #81 (dotnet/sdk 10.0 to 11.0), #84 (dotnet/aspnet 10.0 to 11.0), #83 (node 22 to 26) and #86 (@types/node 24 to 26) with `@dependabot ignore this major version`, merge #85, #82, #87, #89 and #91 if green, and read #88 and #90 before touching them.
2. A merge order with click by click steps (Update branch, wait for the four checks, merge commit).
3. A prediction that #90 would fail: it changes `EntityFrameworkCore.InMemory` in the API project, and the test project pins the same package at the older version.

**What I changed and why:**
1. Merged six: #85 setup-node 4 to 7, #82 upload-artifact 4 to 7, #87 oxlint 1.82.0 to 1.93.0, #89 coverlet.collector 6.0.4 to 10.1.0, #91 Mvc.Testing 10.0.12 to 10.0.15, and #88 (Microsoft.AspNetCore.OpenApi and Microsoft.OpenApi). #88 left Microsoft.OpenApi at 2.13.0, still a 2.x version, so the fix from Decision 48 is intact. The merge log shows all six under their pull request numbers.
2. Closed #81, #84, #83 and #86 with the ignore comment. Dependabot deletes a branch when its pull request is closed, and `git ls-remote` showed none of those four branches left.
3. I had told myself to click Update branch on each Dependabot pull request. On #91 that added a merge commit with my name on it, and Dependabot answered `@dependabot rebase` with "Looks like this PR has been edited by someone other than Dependabot". `@dependabot recreate` rebuilt it from the current `main`, and it merged. It had a conflict in the first place because #89 and #91 changed neighbouring lines of `api.tests/Testify.Api.Tests.csproj`.
4. #90 failed as predicted, with `NU1605: Warning As Error: Detected package downgrade: Microsoft.EntityFrameworkCore.InMemory from 10.0.15 to 10.0.12`: the API project asks for at least 10.0.15 and the test project, which references the API, pins 10.0.12. Dependabot never opened the matching pull request for `api.tests/`, because the limit of two open pull requests per folder (set in Decision 58) was used up by #89 and #91. So I changed both project files to 10.0.15 in one pull request (2 insertions, 2 deletions). #90 itself is not merged: once this is on `main` it has nothing left to change.
5. Locally `dotnet test api.tests` restored without `NU1605` and ended with `Failed: 0, Passed: 138, Skipped: 3, Total: 141`, and `dotnet format` printed nothing. The `MSB3277` line count was 22 before and after, so the version bumps did not clear the EF Core version conflict. That goes to its own pull request.

**What I did not understand at first:**
- Update branch adds a merge commit authored by me, and Dependabot treats any commit it did not write as an edit and stops managing the pull request. For a Dependabot pull request the only tools are `@dependabot rebase` (if nobody touched it) and `@dependabot recreate`.
- The open pull request limit applies per ecosystem and folder. A package that has to change in two folders can arrive half done, and NuGet turns a downgrade into an error (`NU1605`, warning as error) instead of picking the higher version.
- Two pull requests that edit neighbouring lines of one file conflict even though they change different packages. Git compares lines, not packages.
- A green run does not prove every change that merged. `upload-artifact` only runs when `e2e` fails, and `coverlet.collector` is a collector that `dotnet test` does not invoke without `--collect`, so those two are proven to restore and build, not to work.
- `dotnet restore` needs a project or solution file, and the repo root has neither. `dotnet test api.tests` restores as part of the run, which is why `NU1605` was still checked.
- A terminal that reloads can drop a pasted block without any error, so the next command ran against an unchanged tree. The clean `git status` was the only sign the block had not run.

**Where the AI cost me time:**
- The triage came three days after the pull requests opened.
- The click by click steps told me to use Update branch on Dependabot pull requests, which cost two rounds on #91.
- My first local check used `dotnet restore` at the repo root, which cannot work.

**Result:** RESOLVED. Limits:
- The ignore applies to that major version only, so a later .NET 12 or Node 28 will be proposed again.
- `coverlet.collector` 10.1.0 and `upload-artifact` 7 merged without a test that exercises them.
- The `MSB3277` EF Core version warning is still there.
- I have not read Dependabot's documentation on its commands, or NuGet's on `NU1605`.

**Source verification:** The CI log of #90 (the `NU1605` lines), Dependabot's comment on #91, the `git log` of the six merges, the local `dotnet test`, `dotnet format` and `MSB3277` count outputs, and `git ls-remote --heads origin` for the Dependabot branches.

---

### Decision 63: One EF Core Relational Version For The API And The Tests

**Date:** November 19, 2026

**Context:** Every build of the test project printed warning MSB3277: a conflict between `Microsoft.EntityFrameworkCore.Relational` 10.0.4 and 10.0.11, resolved in favour of 10.0.4. I had noted it as harmless in Decisions 53 and 62, and the Dependabot version bumps (Decision 62) did not change it: the warning lines went from 22 to 22. A warning nobody acts on hides the next real one, and I did not know the cause.

**What I asked the AI:** What causes the conflict, and how to fix it so it cannot come back unnoticed.

**What it gave me:**
1. A first theory: a minimum version in the Npgsql provider pulls an older `Relational` into the test project. It asked for `dotnet nuget why` output instead of guessing a fix.
2. From that output, the cause. In the API project `Relational` resolves to 10.0.11, because `Microsoft.EntityFrameworkCore.Tools` 10.0.11 depends on `Design` 10.0.11, which depends on `Relational` 10.0.11. In the test project it resolves to 10.0.4, because the only thing that asks for it there is the Npgsql provider 10.0.3, and NuGet takes the lowest version that satisfies a request.
3. The fix: a direct reference to `Microsoft.EntityFrameworkCore.Relational` 10.0.15 in the API project, `EntityFrameworkCore.Tools` moved to 10.0.15 to match, and a CI step that turns this warning into an error.

**What I changed and why:**
1. Reproduced it first, locally, with `dotnet build api.tests -warnaserror:MSB3277`. It failed with three `error MSB3277` lines naming 10.0.4 and 10.0.11, and exit code 1. That is the red. It was not seen in CI, and CI used a newer SDK than my machine (11.0.100 against 10.0.200-preview), but the same warning appears in the CI logs of earlier runs.
2. Made the two changes in `api/Testify.Api.csproj` (2 insertions, 1 deletion). The same command then printed `Build succeeded.` with exit code 0, and `dotnet nuget why` showed `Relational` 10.0.15 under both the API and the Npgsql provider.
3. `dotnet format --verify-no-changes` printed nothing and the suite ran `Failed: 0, Passed: 138, Skipped: 3, Total: 141`, so nothing else changed.
4. Added a `Check for package version conflicts` step to the `api` job that runs `dotnet build api.tests -warnaserror:MSB3277` before the tests (2 insertions). All four checks were green on the pull request.
5. Carried Decision 62 into this pull request with `git cherry-pick`, because the branch it was on had been deleted by GitHub after its pull request merged.

**What I did not understand at first:**
- `PrivateAssets="all"` on a package, which `Microsoft.EntityFrameworkCore.Tools` has, hides everything it depends on from projects that reference the API. So the API was compiled against `Relational` 10.0.11, but the test project never saw that version.
- NuGet chooses the lowest version that satisfies every request, not the highest available. A version bump on a package that nothing asks for directly changes nothing.
- MSB3277 is an assembly reference conflict found at build time, not a restore problem. The way to settle it is a direct reference in one place, so every project agrees on the same version.
- `-warnaserror:MSB3277` promotes one warning code to an error. It does not make every warning an error.
- The count of 22 lines was never 22 conflicts. One warning prints many lines, so the count only showed whether the warning was there.

**Where the AI cost me time:**
- My first theory (the Npgsql provider) was only half of it. The missing half, `PrivateAssets` hiding the `Tools` dependency, only appeared in the second output.
- I suggested that merging the Dependabot bumps might clear the warning. It did not, and I should have said the bumps could not touch a package nobody references.
- Decision 62 was written on a branch that merged and was deleted before the entry landed, so it had to be carried across.

**Result:** RESOLVED. Limits:
- The CI step has not been seen failing in CI. Its red was proven on my machine.
- A new package that pulls a different `Relational` version through another path would fail that step, which is the intent, and the fix would again be an explicit version.
- `EntityFrameworkCore.Tools` is a build-time tool and now moves with `Relational` by hand. Dependabot should propose them together, but I have not checked that it groups them.
- I have not read NuGet's documentation on `PrivateAssets` or on version resolution.

**Source verification:** The local red run (three `error MSB3277` lines and exit code 1), the green run (`Build succeeded.`, exit code 0), the `dotnet nuget why` output before and after, the local `dotnet test` and `dotnet format` output, and the green CI run on pull request #96.

---

### Decision 64: The 11 Lint Warnings Are Fixed, And Warnings Now Fail The Build

**Date:** November 20, 2026

**Context:** `npm run lint` had reported 11 warnings since Decision 39 and I had called them "known" in several decisions and in the README. A warning that is known and never fixed is how a real one gets lost, and the review (3.11 follow-up) listed them as loose ends. They came from three causes: `apiCall` is a new function on every render, so seven effects could not list it as a dependency without running again on every render (`exhaustive-deps`); `TestCasesTab` called a function from an effect that was declared after the effect (`immutability`, plus its `exhaustive-deps` warning), and `TestRunsTab` called a function from an effect that sets state (`set-state-in-effect`, plus its `exhaustive-deps` warning); and `AuthContext.tsx` exported a context object next to a component (`only-export-components`).

**What I asked the AI:** To group the 11 warnings by cause, fix each cause once, and make the build fail on any warning so they cannot come back, written so that I could see the check fail first.

**What it gave me:**
1. The three causes and a fix for each: keep the token in a ref and wrap `apiCall` in `useCallback`, move the data loading into the effect with a counter to ask for a reload, and move the context object to its own file.
2. A CI change: `npm run lint -- --deny-warnings`, committed first.
3. One guarded script that checked the red locally, wrote four whole files and nine guarded edits, proved the green locally, and only then committed.

**What I changed and why:**
1. Committed the CI change first. Before the fixes, `npm run lint -- --deny-warnings` printed `Found 11 warnings and 0 errors.` on my machine. My first attempt to read its exit code said 0, but I had piped the output through `Out-String`, which replaces `$LASTEXITCODE`, so that number meant nothing. A direct probe afterwards (a file with one unused variable) showed `npx oxlint` exits 0 on a warning and `npx oxlint --deny-warnings` exits 1. I did not see the gate fail in CI: the first commit (`f9af10b`) shows no check result on GitHub, because I pushed the fixes before looking at its run. The gate is proven only by the local probe so far, and Decision 65 will record a CI red.
2. `useApi.ts`: the token moved into a ref that is updated in an effect, and `apiCall` became a `useCallback` that depends only on `refreshAccessToken`, which is already stable. This keeps the same behaviour (add the token, refresh once on a 401, return nothing for a 204) with an identity that does not change. Six pages then list `apiCall` in their effect dependencies.
3. `TestCasesTab` and `TestRunsTab`: the load function moved inside the effect, the way the other pages already did it, and the handlers that reload the list (delete, save, create run) bump a `reloadKey` counter that the effect depends on. I copied the pattern the other pages used because the linter had not flagged them.
4. `AuthContextObject.ts` holds the context and its type, `AuthContext.tsx` keeps only the provider, and `App.tsx` and `useAuth.ts` import from the new file.
5. Locally, `npm run lint -- --deny-warnings` then printed `Found 0 warnings and 0 errors.` with exit code 0, `npx tsc -b` printed nothing and the build succeeded. All four checks were green on the pull request, including the 8 browser tests in `e2e`.

**What I did not understand at first:**
- Listing a function in an effect's dependencies only works if the function keeps its identity between renders. A function defined in the component body is new on every render, so the choices are to stabilise it (`useCallback`) or to define it inside the effect.
- Assigning to a ref while rendering is not allowed by the React rules, so the ref is updated inside an effect. Effects run in the order they are declared, and `useApi` is called before a page's own effects, so the ref is current by the time a page loads its data.
- The lint rules that flagged `immutability` and `set-state-in-effect` come from the React Compiler checks that `oxlint` includes. They flagged the two tabs and not the pages that define the function inside the effect, so the effect pattern was the safe shape to copy.
- `--deny-warnings` makes `oxlint` exit with 1 when it finds a warning, which is what a CI step needs. Without it, warnings exit 0. `npm run lint -- --deny-warnings` passes the flag on, and the probe confirmed `npx oxlint --deny-warnings` exits 1.
- When the checker finds a "read before initialised" problem it stops analysing that component, which is why `TestCasesTab` showed no `set-state-in-effect` warning before and could have shown one after the first fix.

**Where the AI cost me time:**
- I asked for a search of all imports of `AuthContext` with `Select-String -Recurse`, which PowerShell does not support. I had already read the two importers from the code, so it cost one failed command.
- My first reading of the exit code was wrong because of the pipe, so the script printed `red exit code: 0` and I nearly trusted the flag was broken. In PowerShell, `$LASTEXITCODE` belongs to the last native command in a pipeline, so measure it without a pipe, or capture the output to a variable first.

**Result:** RESOLVED. Limits:
- The exit code of the flag was measured with a probe file, not on the real 11 warnings. No CI run of the first commit was captured, so the gate has not yet been seen to fail in CI.
- Nothing tests the token refresh path in the browser. The 8 end to end tests sign in and use the app for a few seconds, so a mistake in the ref approach would only show after the access token expires, 15 minutes later. I tested that path by hand in Decision 38, and I did not repeat it for this change.
- A reload after a change now happens through an effect, one render later than before. The list looks the same, but I have not measured it.
- `oxlint` implements the React rules itself, so another linter version could report different warnings.
- I have not read React's documentation on `useCallback` and effect dependencies.

**Source verification:** The local `oxlint` output before the fixes (`Found 11 warnings and 0 errors.`, exit code 1) and after (`Found 0 warnings and 0 errors.`, exit code 0), the `oxlint` warning list from earlier runs (`exhaustive-deps`, `immutability`, `set-state-in-effect`, `only-export-components`), `tsc` and the Vite build output, and the green CI run on this pull request.

---

### Decision 65: The Lint Gate Was Seen To Fail In CI

**Date:** November 20, 2026

**Context:** Decision 64 put `--deny-warnings` into the CI lint step, but I never saw that step fail in CI. The first commit of that pull request (`f9af10b`) shows no check result on GitHub, because I pushed the fixes before I looked at its run. A gate that has never been seen to fail is the same trap as the `|| true` in Decision 30, and Decision 45 did this check for `e2e`.

**What I asked the AI:** Whether the missing check on `f9af10b` meant the gate was broken, and for the smallest way to prove it in CI.

**What it gave me:**
1. A reading of my local output. `npm run lint -- --deny-warnings` printed 11 warnings and `red exit code: 0`, but I had piped the output through `Out-String`, and in PowerShell `$LASTEXITCODE` then no longer belongs to npm. A probe file with one unused variable showed `npx oxlint` exits 0 on a warning and `npx oxlint --deny-warnings` exits 1.
2. A throwaway branch with one unused variable and a pull request that is never merged, so the only thing that can fail is the lint step.

**What I changed and why:**
1. Branch `test/lint-gate-fails` with one file, `frontend/src/tmpWarn.tsx`, containing `export function Tmp() { const unused = 1; return null; }`. I pushed it and opened PR #100.
2. The `frontend` job failed at the Lint step in 0 seconds. The log shows: `Run npm run lint -- --deny-warnings`, then `Warning: src/tmpWarn.tsx:1:31: Variable 'unused' is declared but never used. Unused variables should start with a '_'.`, then `Found 1 warning and 0 errors.`, then `Error: Process completed with exit code 1.`
3. I closed the pull request without merging, deleted the branch on GitHub and locally, and `git status --short` printed nothing.
4. Decision 64 had said the gate was only proven by the local probe. This entry is the CI proof it said it was waiting for.

**What I did not understand at first:**
- In PowerShell, `$LASTEXITCODE` is set by the last native command in a pipeline. Piping npm into `Out-String` or `Select-String` hides npm's exit code, so a "red exit code: 0" can come from the pipe and not from the tool.
- A commit shows a check result only if its run was started and finished before the branch moved on. When I pushed a second commit quickly, the first one had no result I could read later.
- The log line `Error: Process completed with exit code 1.` is the proof that matters. It is the step's own exit code, with no pipe in between, which is exactly what the merge rule reads.

**Where the AI cost me time:**
- I gave you the whole fix as one block before the red run of the first commit was looked at, so the evidence was gone by the time I asked for it.
- My first exit code measurement had the pipe mistake in it, and Decision 64 was written with a claim that was not measured. It cost two extra pull requests to correct.

**Result:** RESOLVED. The lint gate fails in CI on a single warning. Limits:
- I did not capture whether GitHub blocked the merge button on PR #100, so the block is the behaviour GitHub documents for a required check and not something I recorded.
- I did not record whether `api`, `e2e` and `containers` stayed green on that run.
- Only warnings that `oxlint` reports fail the step. A pattern it does not check cannot fail it.

**Source verification:** The CI log of the failing run on PR #100 (the four lines quoted above), the local probe output (`npx oxlint` exit 0, `npx oxlint --deny-warnings` exit 1), and the clean `git status --short` after the cleanup.

---

### Decision 66: A Result Could Be Changed Through Another Project's URL

**Date:** November 22, 2026

**Context:** I compared the challenge brief, CODE_REVIEW.md and the code, and a read of `TestRunResultsController.UpdateResult` suggested it never checked that the run belonged to the project in the URL. SECURITY.md said every project endpoint checks the caller's role on the project.

**What I asked the AI:** To compare the brief, the review and the code, say what exists and what does not, and give me a way to prove each claim instead of trusting it.

**What it gave me:** A gap table, a list of file checks I could run in PowerShell, and a probe test for the suspected cross-project write.

**What I changed and why:**
1. Ran the file checks first. Every code-level claim was confirmed.
2. Ran the probe: `Expected: Not OK, Actual: OK`. Bob, who owns only his own project, changed a result in Alice's project.
3. Turned the probe into `ResultAccessTests` and committed it first. Red: `total: 3, failed: 2, succeeded: 1`. The tamper test showed the result persisted as "Pass" instead of "Not Run". The third test (the owner updating in their own project) passes before and after on purpose.
4. Fixed it in one line: the lookup now also requires `r.TestRun.ProjectId == projectId`, so a mismatched URL returns 404. Green: `total: 144, failed: 0, skipped: 3`. PR #110, all four checks green.
5. Corrected the SECURITY.md claim.

**What I did not understand at first:**
- I had assumed that if a role check passes, the request is safe. It isn't. The check ran correctly, but on the project id in the URL, while the result came from a different project. I had never thought about the difference between "is this person allowed here" and "does this data actually belong here". Both checks have to happen, and I only had the first one.
- 141 passing tests did not catch it because every test used a matching URL, so none of them sent a mismatched one.
- My first edit went into the wrong method (`GetResults`) and produced `CS0103` errors, because I replaced a line by eye. A guarded script that refuses to run unless the target text appears exactly once fixed that.

**Where the AI cost me time:** The AI-written review (section 2) and my own SECURITY.md both missed this. The AI also had me edit the wrong line once because I did not check which method I was in.

**Result:** RESOLVED for `UpdateResult`. Limits:
- Proven on the in-memory database only. No Postgres test covers it.
- I have only read, not tested, the other write endpoints for the same pattern.
- Not yet verified: deleting a test case that is in a run, and inviting a member, on a real PostgreSQL. Both are suspected to fail there and are still open.

**Source verification:** The probe failure output, the red and green `dotnet test` summaries, the `git diff --stat` (2 insertions, 1 deletion) and the green CI run on PR #110.

---
### Decision 67: Proving The Defect Endpoints Reject Another Project's Defect

**Date:** November 23, 2026

**Context:** After Decision 66, I grepped every child-id lookup in the controllers. `UpdateDefect` and `DeleteDefect` load the defect by id alone, then load its test case and return 404 if that case is in another project. I read that as safe, but only `UpdateResult` had been proven broken and fixed, so I wanted proof for these two instead of trusting my reading.

**What I asked the AI:** For one test per endpoint using a mismatched project id, in the same pattern as `ResultAccessTests`, with no controller changes.

**What it gave me:** `DefectProjectScopeTests`: 6 tests. Update and delete each have a status-code test (404) and a tamper test (the defect is unchanged or still there). Two control tests show the owner can still update and delete their own defect.

**What I changed and why:**
1. Wrote the file from the terminal and committed it. Green on the real code: `Failed: 0, Passed: 6, Total: 6`.
2. Because the tests passed straight away, I proved they can fail. I temporarily changed `if (testCase?.ProjectId != projectId)` to `if (false && ...)` in both endpoints. Four tests failed: both update tests and both delete tests. The two owner control tests still passed. I reverted the mutation with `git checkout` and `git status --short` printed nothing.
3. Full suite: `Failed: 0, Passed: 147, Skipped: 3, Total: 150`. PR #112, all checks green.

**What I did not understand at first:**
- A test that passes the first time proves nothing until you have seen it fail. The mutation run is what makes the green result mean something.
- My script put `$ErrorActionPreference = "Stop"` in the same session as a `2>&1` pipe. PowerShell then treats dotnet's stderr lines as errors and stops at the first one, so the first mutation run showed only one `[FAIL]` and the green run printed nothing. I had to redo it with the setting back to `Continue`.
- The test runner prints `Passed!  - Failed: ...`, not `Test summary`, when its output is piped. My filter matched nothing, so I read the last lines instead.

**Where the AI cost me time:** The script and the filter I was given both had the mistakes above. The mutation proof was also not fully read from a summary line: the 4 failures are counted from the four `[FAIL]` lines.

**Result:** RESOLVED. The defect update and delete scope is now tested. Limits:
- In-memory database only. The check is a C# comparison after loading rows, so I expect Postgres to behave the same, but no test shows it.
- The test case, test run and project endpoints are still only read, not tested, for the same mismatched-project case.
- The Postgres delete and invite suspicions from Decision 66 are still open.

**Source verification:** The green `Passed: 6` run, the four `[FAIL]` lines from the mutation run, the clean `git status --short` afterwards, and the green CI run on PR #112.

---
### Decision 68: Neon Replaces The Render Database, With A Separate Dev Branch

**Date:** November 27, 2026

**Context:** Brief 3.4 asks for configuration through environment variables only, two separated environments (local and deployed), and a documented persistence strategy. The Render free database expires 30 days after it is created (Decision 54), and my local secret pointed at the same database the deployed app would use, which is the same hazard as CODE_REVIEW 0.3 in a new place.

**What I asked the AI:** Whether the converter from Decision 53 would work for Neon, which connection string to use (direct or pooled), and how to keep local development away from the database the deployed app uses.

**What it gave me:**
1. A recommendation for the direct string, because startup runs `Database.Migrate()`, and a plan to make the converter keep `sslmode` and `channel_binding`.
2. A check that Npgsql might already parse URLs itself. It does not: Npgsql 10.0.3 threw `Couldn't set postgresql://...`, so the converter is needed.
3. A read-only check of my repository before any work. It showed the converter change already existed, uncommitted, on `fix/christo/neon-database`, so the work was not repeated.

**What I changed and why:**
1. Kept the converter change: `sslmode` and `channel_binding` are read through lookup tables, and an unknown value throws `FormatException` instead of being guessed. I added a test for an unknown `channel_binding`, which had none.
2. Against the old converter, 5 of the 13 `DatabaseUrlTests` fail (`sslmode=require` came back as `Prefer`, `verify-full` as `Prefer`, `channel_binding=require` as `Prefer`, and `banana` was accepted twice). Against the new one, 13 pass. The old converter dropped the query string, so a URL that said "require" was not enforced.
3. Ran the real API against Neon `production` with the direct string. The migration lock worked, no migrations were applied (the schema was already there), and the health endpoint answered `healthy` and `connected` in 0.72 s. Each query takes about 250 to 290 ms from my laptop in Cape Town to us-east-1.
4. Created a Neon `dev` branch and put its string in user secrets. The host id differs from `production`, so pressing F5 no longer points at the database the deployed app will use. I did not yet capture a health check against the `dev` branch.
5. Removed the `databases:` block from `render.yaml` and made `DATABASE_URL` a dashboard secret (`sync: false`). The two Render addresses are left as they were until the services exist.

**What I did not understand at first:**
- `SslMode.Prefer` is Npgsql's default and means TLS is optional. A URL with `sslmode=require` and a converter that ignores it connects with an optional-TLS setting, with no error.
- `Copy-Item` keeps the source file's old modified time, so after swapping the new file back the build judged it up to date and reused the DLL built from the old code. The second "green" run showed the same 5 failures. The real green run was the later one, after a real rebuild. `dotnet build --no-incremental` followed by `dotnet test --no-build` avoids this. (I first wrote that `dotnet test --no-incremental` avoids it. That flag does not exist for `dotnet test`: see Decision 69.)
- When piped, `dotnet test` prints `Passed!` or `Failed!` lines, not `Test summary`, so my filter printed nothing twice and I never saw the full-suite result locally. CI's run is the result that counts.
- The direct and pooled Neon strings are different hosts, and the migration lock is the reason to use the direct one. I have not tested the pooled one.

**Where the AI cost me time:**
- The first audit ran on an old sync and proposed work that already existed on my machine. Checking first saved a duplicate.
- The red and green script was wrong: the green half reused stale build output.

**Result:** RESOLVED for the connection and the configuration. Limits:
- Nothing is deployed, so none of this has run on Render.
- The cold start after Neon scales to zero is not measured.
- Render's services are in Oregon and Neon is in us-east-1, so every query crosses the continent. Not changed yet.
- I have not read Neon's documentation on backup, restore or branch limits, and I have not confirmed that Render asks for a `sync: false` value when a Blueprint is applied.
- The pooled connection string is untested.

**Source verification:** The local outputs only: the failed Npgsql parse, the 5 red and 13 green test runs, the migration log lines and the health response. I have not yet read Neon's connection and branching documentation, Npgsql's documentation on `SslMode` and `ChannelBinding`, or Render's documentation on `sync: false`.

---### Decision 69: Deleting A Test Case That Is In A Run Returns 409, Proven On A Real PostgreSQL

**Date:** November 28, 2026

**Context:** Brief section 2 asks for full create, read, update and delete on test cases, and brief 3.7 asks for integration tests against a real database. In `TestifyDbContext`, `TestRunResult` and `Defect` point at `TestCase` with `ON DELETE RESTRICT`. The in-memory provider does not enforce foreign keys, so every existing test deleted cases happily and I suspected, from reading the code only, that PostgreSQL would reject the delete. The Delete button for test cases is in the UI.

**What I asked the AI:** For a test that shows the real behaviour first, and a fix that fits the brief. I chose between returning 409 (keep run history) and cascading the delete (lose results and defects). I chose 409 because a tester should not lose run history and defects when someone deletes a case, and because the brief says a defect links back to the test case that produced it. Docker does not run on my laptop, so the real PostgreSQL proof had to come from CI.

**What it gave me:**
1. Three in-memory tests (`TestCaseDeleteTests`): a case in a run returns 409 with the code `TEST_CASE_IN_USE`, the case is still there afterwards, and a case in no run can still be deleted (passes before and after on purpose).
2. One real PostgreSQL test (`PostgresDeleteTests`), which skips without Docker and fails in CI if Docker is missing.
3. A five line change in `TestCasesController.DeleteTestCase`: if any `TestRunResult` points at the case, return 409 in the standard error shape.

**What I changed and why:**
1. Committed the tests alone first. CI showed `Failed: 3, Passed: 157, Total: 160`. The in-memory delete returned 204 where 409 was expected, and the follow-up read returned 404 where 200 was expected. The PostgreSQL test failed with `DbUpdateException`, caused by `PostgresException 23503: update or delete on table "TestCases" violates foreign key constraint "FK_TestRunResults_TestCases_TestCaseId"`, thrown at `TestCasesController.cs` line 168. So the suspicion was true: on PostgreSQL the delete crashed, and no earlier test could have shown it.
2. Added the check and the 409. Locally: `TestCaseDeleteTests` 3 of 3 pass, and the full suite shows `Failed: 0, Passed: 156, Skipped: 4, Total: 160`. The 4 skips are the PostgreSQL tests, which need Docker. `dotnet format` printed nothing. The real PostgreSQL green run is the CI run on the fix commit (PR #117). I did not copy its summary line into this entry.
3. The frontend already shows the API's error message when a delete fails, so a user should see "This test case is part of a test run and cannot be deleted". I read that code and did not try it in the browser.

**What I did not understand at first:**
- A foreign key with `RESTRICT` is checked by the database, not by EF. The in-memory provider has no such check, so a green in-memory suite said nothing about this. This is the same lesson as Decision 46, in a different place.
- In the test client an unhandled server exception is thrown inside the test (`DbUpdateException`) and does not appear as a 500 (Decision 34). In production the same crash would be a 500 with an empty body, because there is no `UseExceptionHandler` (CODE_REVIEW 3.8).
- `--no-incremental` is a `dotnet build` flag. `dotnet test --no-incremental` fails with `MSB1001: Unknown switch`, and the failure was hidden because my output filter printed nothing. The right sequence is `dotnet build --no-incremental`, then `dotnet test --no-build`.
- A command that prints nothing is not a passing command. I treated empty output as a result for one step and only noticed from the CI log.

**Where the AI cost me time:**
- It gave me `--no-incremental` for `dotnet test` twice, so one whole verification step produced no result. It also wrote that this flag avoids the stale-build trap in Decision 68, which was wrong.
- It said my filter would show a summary. Piped output prints `Passed!` or `Failed!`, which I had already found in Decision 67.

**Result:** RESOLVED for deleting a test case. Limits:
- Deleting a test run that has defects, and deleting a project that has runs with defects, hit the same `RESTRICT` rule (`Defect` to `TestRunResult`). I have read the model and not tested either one.
- A 409 means a case in any run, even an old completed one, can never be deleted. A user would need to delete the run first, which has its own problem above.
- I have not tried the 409 message in the browser.
- I have not read PostgreSQL's documentation on `ON DELETE RESTRICT` or Microsoft's on handling `DbUpdateException`.

**Source verification:** The CI log of the tests-only commit (`Failed: 3, Passed: 157, Total: 160`, the `23503` message and the stack trace), the `MSB1001` output from `dotnet test --no-incremental`, and the local runs after the fix (3 of 3, then `Passed: 156, Skipped: 4`).

---
### Decision 70: Deleting A Test Run That Has Defects Returns 409, Proven On A Real PostgreSQL

**Date:** November 28, 2026

**Context:** The limit I listed in Decision 69: `Defect` points at `TestRunResult` with `ON DELETE RESTRICT`, and deleting a run cascades to its results, so I suspected that deleting a run with defects would fail on PostgreSQL. The brief says a defect links back to the test case and run that produced it. The in-memory provider does not enforce foreign keys, so no existing test could show it.

**What I asked the AI:** For the same pattern as Decision 69: tests first, then a fix. I chose 409 again, because a defect is a record someone raised and a delete of its run should not silently destroy it.

**What it gave me:**
1. Three in-memory tests (`TestRunDeleteTests`): a run with a defect returns 409 with the code `TEST_RUN_HAS_DEFECTS`, the run is still there afterwards, and a run with results but no defects can still be deleted (passes before and after on purpose).
2. One real PostgreSQL test added to `PostgresDeleteTests`, so no second container is started.
3. A five line check in `TestRunsController.DeleteTestRun`: if any defect belongs to one of the run's results, return 409 in the standard error shape.

**What I changed and why:**
1. Committed the tests alone first. Locally the two in-memory tests failed (`Failed: 2, Passed: 1, Total: 3`). CI showed `Failed: 3, Passed: 161, Skipped: 0, Total: 164`: the delete returned 204 where 409 was expected, the follow-up read returned 404 where 200 was expected, and the PostgreSQL test failed with `PostgresException 23503: update or delete on table "TestRunResults" violates foreign key constraint "FK_Defects_TestRunResults_TestRunResultId" on table "Defects"`, thrown at `TestRunsController.cs` line 193. So the suspicion from Decision 69 was true.
2. Added the check. Locally: `TestRunDeleteTests` 3 of 3, and the full suite `Failed: 0, Passed: 159, Skipped: 5, Total: 164`. The 5 skips are the PostgreSQL tests, which need Docker. `dotnet format` printed nothing.
3. The green commit showed a green tick on GitHub (PR #119). I did not copy the CI summary line into this entry.

**What I did not understand at first:**
- Deleting the run is one request, but the database removes the results as a cascade and the defect restriction blocks that cascade. The error names the results table, not the runs table, which is easy to misread.
- I had written in Decision 69 that this was likely. I still only believed it until CI showed the constraint name, which is why the red run was worth doing.
- A branch cut from `main` before a merge lands does not contain that merge. I built on #117 before it was in `main` and the script failed on a missing file. Fetch and check `origin/main` before building on a merged PR.

**Where the AI cost me time:**
- It told me to branch and build on #117's files before confirming #117 was merged, which cost two rounds.
- It first said the PR link would appear on every push. It only appears on the first one, and GitHub had already created PR #119 automatically.

**Result:** RESOLVED for deleting a run. Limits:
- Deleting a project that has runs with defects hits the same rule through test cases and results. I have read the model and not tested it.
- A run with defects can never be deleted until its defects are deleted. There is no delete-run button in the UI, so nothing visible changes. I read that and did not try it.
- Neither 409 message has been tried in the browser.

**Source verification:** The CI log of the tests-only commit (`Failed: 3, Passed: 161, Total: 164`, the `23503` message naming `FK_Defects_TestRunResults_TestRunResultId`, line 193), the local runs (3 of 3, then `Passed: 159, Skipped: 5`), and the green tick on the fix commit in PR #119.

---
### Decision 71: Deleting A Project Returns 409 When It Has Defects, `?force=true` Removes Everything, And The Audit Entry No Longer Points At The Deleted Project

**Date:** November 28, 2026

**Context:** The last item from Decisions 69 and 70. `DELETE /projects/{id}` called `Remove` on the project and relied on database cascades. Cases, runs and results cascade from the project, but result to case and defect to case and result are `RESTRICT`. The in-memory provider enforces none of this, so no test could show what happened. The brief says a defect links back to its test case and run, so a delete should not destroy defects silently.

**What I asked the AI:** For 409 by default when defects exist, and an explicit `?force=true` that deletes defects, results, runs, cases and the project atomically. I chose option B (one `SaveChangesAsync`, which is a single transaction) over an explicit `BeginTransactionAsync`, because the in-memory provider does not support explicit transactions without suppressing a warning in `Program.cs`. I defined "defects of a project" as `Defect.TestCase.ProjectId == projectId`, the rule the dashboard and defects list already use.

**What it gave me:**
1. Six in-memory tests (`ProjectDeleteTests`) and three real PostgreSQL tests in `PostgresDeleteTests`.
2. A controller change: count defects, return 409 `PROJECT_HAS_DEFECTS` unless `force`, then load and remove defects, results, runs, cases and the project in one save.
3. A finding I had not asked for: `DeleteProject` wrote its audit entry after the delete, with the deleted project's id as `ProjectId`, which has a foreign key to `Projects`. `AuditLogService` swallows its own errors, so on PostgreSQL that row was probably never saved.

**What I changed and why:**
1. Committed the tests alone first. CI showed `Failed: 6, Passed: 167, Skipped: 0, Total: 173`. Locally 3 of 6 failed. All three PostgreSQL tests failed with `PostgresException 23503 ... violates foreign key constraint "FK_TestRunResults_TestCases_TestCaseId"` at `ProjectsController.cs` line 156, **including the no-defects case**. So a plain project delete with any run results already crashed on a real PostgreSQL.
2. Because of that, both paths delete the children explicitly, in the order defects, results, runs, cases, project. I was corrected on one point: EF orders the SQL in a batch by foreign key dependency, not by the order of my `Remove` calls. What matters is that every child is tracked, so PostgreSQL never cascades into the restrict rules.
3. Fixed the audit entry in the same PR, at my request: `ProjectId` is now null and the project id, name and `force` are in the details. I added a PostgreSQL test that reads the entry back through `/admin/logs`. It was written together with the fix, so I did not see it fail.
4. Locally the 6 project tests pass and the full suite shows `Failed: 0, Passed: 165, Skipped: 9, Total: 174`. PR #121 had all four checks green and was merged. I did not copy the CI summary line into this entry.

**What I did not understand at first:**
- Cascade delete is not one operation. Two cascade paths (project to cases, project to runs to results) can reach rows that a `RESTRICT` rule protects, and PostgreSQL checks `RESTRICT` immediately. The result depends on the order the database follows.
- A single `SaveChangesAsync` is already one transaction, so "explicit transaction" was not needed for atomicity. It would only have added a `Program.cs` change to make the in-memory tests run.
- An audit row can fail silently when the thing it points at is gone. The swallowing `try/catch` in `AuditLogService` hides that, so only a test that reads the row back can show it.
- I predicted `Skipped: 8` and the real number was 9. I had counted the paging theory (two rows) as one test. The `--list-tests` output showed nine PostgreSQL tests.

**Where the AI cost me time:**
- The `Skipped` prediction was wrong, as above.
- It estimated the diff size at about 49 lines and the real one was 40. The terminal output is the referee.

**Result:** RESOLVED. Limits:
- Rollback on failure is not tested. A failed batch should roll back as one transaction, but I have not forced a failure on PostgreSQL.
- Any project with a defect needs `?force=true` to be deleted, and `force` deletes the defects with no further confirmation.
- Existing `delete_project` audit rows written before this change are probably missing, and cannot be recovered.
- The `/admin/logs` endpoint shows the new entry only to its author, because `ProjectId` is null and ownership no longer matches.
- There is no delete-project button in the UI, so nothing visible changed. I have not tried the 409 in a browser.
- The invite `CreatedAt` and audit-log date filter suspicions from Decision 66 are still open.

**Source verification:** The CI log of the tests-only commit (`Failed: 6, Passed: 167, Total: 173`, the `23503` message, line 156), the local runs (6 of 6, then `Passed: 165, Skipped: 9`), the `--list-tests` output (nine PostgreSQL tests), and the green checks on PR #121.

---
### Decision 72: The Audit-Log Date Filters Are Normalised To UTC For PostgreSQL, And The Invite Suspicion Was Wrong

**Date:** November 28, 2026

**Context:** Two suspicions from Decision 66, both about dates on a real PostgreSQL. `InviteMember` never sets `ProjectMember.CreatedAt`, so I thought it would be `0001-01-01` with an Unspecified kind and be rejected for a `timestamptz` column. The `startDate` and `endDate` filters on `/admin/logs` bind query dates with no time zone as Unspecified, which I thought Npgsql would also reject. The in-memory provider accepts any `DateTime`, so no test could show either.

**What I asked the AI:** To test both on a real PostgreSQL first, share one fix if they shared a cause, and drop any fix whose test passed.

**What it gave me:**
1. Four real PostgreSQL tests (`PostgresDateTests`): an invite returns 201, and three audit-log filter queries return 200 (`startDate=2026-01-01`, `endDate=2099-01-01T00:00:00Z`, and both without a zone).
2. Two in-memory guard tests (`AuditLogDateFilterTests`) that a future start date excludes everything, an early one includes it, and the same for `endDate`. They pass before and after on purpose.
3. A small `ToUtc` helper in `AdminController`: Utc is left alone, Local is converted, Unspecified is read as UTC.

**What I changed and why:**
1. Committed the tests alone first. CI showed `Failed: 2, Passed: 178, Skipped: 0, Total: 180`. The two failing rows were the ones with no time zone, with `System.ArgumentException: Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone', only UTC is supported`, thrown from `AdminController.GetAuditLogs` at line 66.
2. The row with a trailing `Z` passed, so a UTC value already works, and the fix only has to touch Unspecified and Local.
3. The invite test passed. My suspicion was wrong, so I made no change to `ProjectMembersController`. A fix without a failing test would have been guessing.
4. Added `ToUtc` and applied it to both filters (14 insertions, 2 deletions). Locally the 2 guards pass and the full suite shows `Failed: 0, Passed: 167, Skipped: 13, Total: 180`. PR #123 had all four checks green and was merged. I did not copy the CI summary line into this entry.

**What I did not understand at first:**
- Npgsql 10 accepts only `Kind=Utc` for `timestamptz`. A query string date such as `2026-01-01` binds as Unspecified, so the failure came from user input, not from stored data.
- A value that arrives with a `Z` binds as UTC and works, so the same endpoint passed or failed depending on how the date was written.
- A required `DateTime` that is never set is `default(DateTime)`, and the invite test shows PostgreSQL accepted it. I have not found out why, so I do not know how Npgsql handles that value. It is a gap in what I understand, not something I proved.
- I predicted `Skipped: 13` and it was right this time. The earlier miscount (Decision 71) was the paging theory counted as one test.

**Where the AI cost me time:** Its first view was that the invite would fail too. It was wrong, and the plan said that a pass would drop the fix, which is why no unneeded change was made.

**Result:** RESOLVED for the audit-log filters. Limits:
- A project member's `CreatedAt` is still stored as `0001-01-01` on invite. It does not crash, but it is wrong data, and `AddedAt` is the only usable date. I have not fixed it.
- A date with no time zone is read as UTC, so a user in another time zone gets the filter at UTC midnight. That is a rule I chose, not one the brief states.
- The audit log has no screen, so I have not tried the filters in a browser.
- I have not read Npgsql's documentation on `DateTime` kinds.

**Source verification:** The CI log of the tests-only commit (`Failed: 2, Passed: 178, Total: 180`, the `Kind=Unspecified` message, line 66), the local runs (2 of 2, then `Passed: 167, Skipped: 13`), and the green checks on PR #123.

---
### Decision 73: The App Is Deployed On Render And React Router Is Upgraded To 7.18.8

**Date:** December 27, 2026

**Context:** The challenge required a public HTTPS deployment and a green pipeline on `main`. The app had been built and reviewed, but the README still described it as not deployed. PR #126 deployed the API and web app with their real Render hostnames. PR #128 then updated React Router after the frontend dependency audit found findings in the older major version.

**What I asked the AI:** To distinguish verified deployment facts from stale documentation, bring PR #128 current with `main`, update the README and security documentation to match the deployed state, and avoid changing historical decisions.

**What it gave me:**
1. The verified production addresses: `https://testify-api-e7lh.onrender.com` and `https://testify-web-b81h.onrender.com`.
2. A README deployment section that replaces “not live” with the real addresses and deployment steps.
3. React Router 7.18.8 in the frontend dependency manifests and lockfile.
4. Security and component documentation updated from React Router v6 to v7 and from “not deployed” to deployed.

**What I changed and why:** I kept historical review findings and dated decision entries unchanged because they describe what was true at the time. I added this current-state entry and changed only documentation that is meant to describe the repository now.

**What I did not understand at first:** The first deployment check could not resolve the two Render hostnames from the command environment, despite the browser deployment being verified. I treated that as an environment/DNS limitation, not as evidence that the deployment was down, and relied on the deployed HTTPS addresses recorded in PR #126 and the user's browser verification.

**Result:** RESOLVED for deployment-state documentation and the React Router upgrade. Limits: cold-start latency and Neon backup restore have not been measured or tested.

**Source verification:** PR #126 established the real service addresses and `/api/v1/health` evidence. PR #128 updates React Router to 7.18.8 and is brought up to date with `main` before final CI and merge checks.

---
### Decision 74: Test-Run Results Are Paginated Without Hiding Cases From The Run Screen

**Date:** December 28, 2026

**Context:** `GET /projects/{projectId}/test-runs/{runId}/results` returned every result without a page size or stable ordering. The README listed this as a limitation. Simply adding a server-side limit would have caused the run screen to omit results on large runs.

**What changed:** The endpoint now accepts `limit` and `offset`, defaults to 50 results, validates them with the shared 1–200 limit rule, and orders by creation time and id before paging. The run screen requests pages of 200 until it has loaded every result. The response remains an array. Tests cover invalid values, the maximum size, and complete non-overlapping pages in memory and on PostgreSQL. The README and test strategy now describe the behavior and coverage.

**Verification:** The paging tests failed before the endpoint change: invalid values were accepted and the first page returned all three test results instead of two. After the change, all 187 API tests passed (184 in-memory and 3 PostgreSQL), the frontend production build and lint passed, and the API formatting check passed.

**Result:** RESOLVED in the working branch; not yet merged. The machine did not have the .NET 10 runtime, so the .NET 10 tests ran on the installed .NET 11 runtime with `DOTNET_ROLL_FORWARD=Major`. Restore also reported the existing `Microsoft.Bcl.Cryptography` 10.0.2 security advisory; it is unrelated to pagination. The pull request's required CI checks still need to pass before merge.

---
## Current status addendum — December 28, 2026

The dated decision entries above are preserved as they were written. These notes update only their present-day status:

- The CORS allowlist mentioned as still open in an earlier entry is configured in `Program.cs` with explicit methods and headers, and `CorsMethodsAndHeadersTests` and `CorsTests` cover it.
- The PostgreSQL delete concerns recorded in Decision 66 were subsequently tested and addressed in Decisions 69–71. The invite's suspected PostgreSQL failure was disproved by `PostgresDateTests`; the audit-log date-filter failure was fixed and tested in Decision 72. The invite still leaves `ProjectMember.CreatedAt` at its default value; the model has a separate `AddedAt` value set by the invite path.
- Authorization tests now cover project visibility, nested reads, and selected write paths, but do not test every route/method and parent/child ID combination. This remains a test-coverage gap, not an unverified claim that no tests exist.
- PR #128, which upgraded React Router to 7.18.8, merged on December 27 with all four required checks passing.
- PR #129, which added test-run-results pagination, merged on December 28. All four required checks passed on the PR and again on `main`; the outdated “not yet merged” statement in Decision 74 describes only its status at the time of writing.
- The current API suite has 187 passing tests; 14 use PostgreSQL and the rest use the in-memory provider. The current .NET dependency audit reports a high-severity advisory for transitive `Microsoft.Bcl.Cryptography` 10.0.2 (GHSA-jhxf-6qff-p2jg). Both full and production frontend `npm audit` runs reported zero vulnerabilities.
- The delivery close-out accepts the documented challenge/demo limitations without claiming production-readiness. The .NET advisory remains an outstanding security item; backup/restore verification, targeted PostgreSQL coverage expansion, and richer OpenAPI documentation are separate future work. See `docs/DELIVERY_SCOPE.md` for the scope boundary and verification criteria.

---
**Note:** This log is living. New decisions will be added as work continues.

Last updated: December 28, 2026