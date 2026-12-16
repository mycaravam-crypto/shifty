# Schichtplaner

Full concept (German, source of truth for architecture/data model/decisions): [readme.md](readme.md).
§23–26 cover security/login, external API keys, Docker+Postgres, and deployment.

Ongoing/planned work lives in [GitHub Issues](https://github.com/mycaravam-crypto/shifty/issues),
not here and not in readme.md — readme.md stays a stable concept doc, this file stays a factual
snapshot of what exists right now.

## Current state

readme.md §22 "Phase 1: Foundation" is done (Employee, Team, Contract, ShiftType, backend +
basic frontend). "Phase 2: Planung" (Schedule, ShiftAssignment, Wochenansicht, Drag & Drop,
Stundenberechnung) is also now built, backend + frontend. Phase 3 (Validierung) is now fully
built, including the two rules needing cross-assignment history (Ruhezeit, max-consecutive-days
— issues #8/#9, see below). Phase 4 (Usability: month-copy/filters/search/shortcuts/optimized
drag-and-drop) is now fully built too, frontend-only. Phase 5 (Erweiterungen) has also
just started — hourly wage rates (issue #14), touch/mobile drag-and-drop for the
Wochenansicht (issue #19), absence tracking (issue #17), the overtime ledger built on top of
it (issue #18), a public holiday calendar (issue #15), and shift-type wage surcharges
(issue #16) — see below. All Phase 5 issues filed so far are now built; issue #16 was the
last one open. An operational dashboard (issue #27) is now also underway, scoped into three
sub-issues per the parent issue's own suggestion: the backend read-model endpoint (issue #29),
the frontend view (issue #30), and its Action Required feed (issue #31) are all now built —
issue #27 is fully closed out. Two structural gaps were then closed: there was no automated
test coverage anywhere (readme.md §19 named a `ShiftPlanner.Tests` project that never got
built) and no CI gate before `deploy.yml`'s push-to-`main` (issues #50/#51, see below). A
backlog of eight frontend UX-polish issues (#36–#43) had also accumulated with no toast/
confirm-dialog system, loading skeletons, filter persistence, a keyboard-shortcuts hint, or
mobile-responsive tables on the two main list views — all closed now, including #43 (a real
`SettingsView`, see below), which was the last one open. Two more features landed with no
issue filed for either (same as the earlier PDF export): `Employee.PhoneNumber` rounds out
contact info alongside the pre-existing (and already-editable) Email field, and a first cut of
readme.md §17's "später können hier Arbeitszeitpräferenzen ergänzt werden" — per-employee
shift-type/weekday preferences plus a ShiftSuggestionEngine that ranks candidates for an open
(date, ShiftType) slot, surfaced as a "Vorschlagen" action in the Wochenansicht. Issue #57 then
closed the per-Bundesland public holiday gap the original issue #15 cut had left open, and that
suggestion engine has since been extended into a bulk/auto-fill mode (issue #63): a dry-run
preview of proposed assignments for every understaffed slot in a Schedule, which a manager can
trim before committing — see below. Server-side refresh-token revocation (issue #55, the
original ask behind issue #3 that never got built) is now also done — see below. Issue #56 then
followed up on the dashboard's own trimmed scope (issue #27/#29): three of the four deferred
items came back (cost breakdown by regular/night/Sunday/holiday, a per-employee utilization
table, and the exact ±6-day `historyAssignments` lookback `/validate` already had) — the
Location filter and a budget comparison are still deliberately out, both needing a new domain
concept (a `Location` entity; a stored budget figure) that nothing else in the app needs yet.
See below. A fresh batch of 25 issues (#55–#82) came in from an external code review of the
whole codebase; several have landed since (issues #55/#57/#56 above, issue #71's
refresh-token-as-Bearer fix, issue #82's atomic month-copy, issues #76/#78 on the Dienstplan
grid — see below for all of these), and issue #68 (enforcing the Schedule Draft/Published/
Archived lifecycle server-side, flagged by that review as the single most impactful integrity
gap in the app) is now built too. Issue #79 then followed up on #68 by surfacing that lifecycle
in the UI itself — a Draft/Published/Archived status badge, a "Veröffentlichen"/"Archivieren"
action pair, and a read-only Dienstplan grid once a schedule isn't Draft — see below. Of the
batch's remaining issues, #69 (staffing demand modeling), #70 (Sollstunden/contract-segment
handling), #72 (Planning-Board read model), #73 (decompose `ScheduleView.vue`), #74 (week/month
split), #75 (integration/E2E/concurrency test coverage), #77 (inline staffing coverage), #80
(touch targets/keyboard nav), and #81 (cross-midnight shifts — a design decision only, not full
support, see its own entry below) are now all built too — see below for each. #80's GitHub issue
itself is still technically open since the PR that implemented it didn't use a closing keyword —
treat it as done, not open, per its own entry below.
A German in-app user-help system (no
issue filed, requested directly for an upcoming stakeholder demo) has also since landed — a
global "Hilfe" entry point in `AppShell.vue` opening a topic-based explanation modal, covering
every view non-technically for people testing the app for the first time — see below. Issue
#79's Draft-only edit lock was then relaxed (no issue filed, requested directly): a Published
schedule stays editable now too, since shifts get switched in reality after publishing — only
Archived freezes writes — see below. A second, smaller batch of issues (#110, #156, #157, #158)
came in afterward — #110 (pagination on the four `GetAll` list endpoints), #158 (CancellationToken
on the data-heaviest endpoints), #156 (optimistic concurrency control on ShiftAssignment writes),
and #157 (turning issue #81's cross-midnight design decision into a real feature — whole-shift,
not pro-rated, Sunday/holiday surcharge, per a direct decision on that exact question) are all now
built too — see below for each. The PDF export (originally landed with no issue filed) was then
redesigned end-to-end (again no issue filed, requested directly as a usability follow-up) — a
dedicated print-only layout replacing the old approach of just toggling `print:` classes on the
same dark, glassy interactive grid — see below. Issue #165 then added Ist/Soll hour tracking
proper — admin-entered deviation corrections with a required reason, and a printable/signable
per-employee monthly hour report built on top of the existing Ist/Soll/Übertrag math — see below.
`Contract` then gained a monthly-hours-contingent mode (no issue filed, requested directly) for
employees with a fixed monthly hours budget instead of a regular weekly schedule — see below.
A cross-cutting error-message clarity pass followed (no issue filed, requested directly —
"delete a user fails with no significant error message") — a global exception-handling
middleware plus a specific pre-check on `EmployeesController.Delete`, and a shared frontend
error-extraction helper wired into every write flow's error handling — see below. A follow-up
report on that same flow ("disabling a member while trying to delete him caused an error")
turned out to be a separate, frontend-only bug: every `ConfirmDialog`-driven delete handler but
one left its dialog open (backdrop blocking every click) after a failed delete instead of
closing it the way the one correct existing example already did — fixed across all five
affected handlers — see below. A direct follow-up on that same report then added the actual
escape hatch for the underlying "old test data I don't care about" case: a `deleteAssignments`
option on the employee-delete endpoint, offered as a second, more explicit confirmation once
the plain delete 409s, that deletes the employee's shift history right along with them — see
below. A "Nach Schicht" view for the Dienstplan's week editor (no issue filed, requested
directly — with only a handful of shift types but 20+ employees, dragging shifts onto employee
rows was the wrong way round) then added a second, toggleable layout with the axes swapped:
shift types as the grid's rows and employees as the draggable palette, alongside the original
"Nach Mitarbeiter" layout rather than replacing it — made the default right after (same direct
request), then given eligibility/absence hints on the sidebar chips as a follow-up so dragging
isn't blind — see below for both.
Only #61 (verify the compose stack against a real deployment — needs actual VPS access this
environment doesn't have) remains open.
What's built:

- **Backend** (`src/`): 4-project skeleton (Domain → Application → Infrastructure → Api)
  matching readme.md §19/§20. Builds clean (`dotnet build ShiftPlanner.sln`, verified via
  the .NET 10 SDK — **no dotnet SDK installed on this machine**, use the Docker container
  shown below). Program.cs wires Postgres/EF Core, ASP.NET Identity, JWT + API-key auth
  schemes, rate limiting, CORS, Swagger, `/health`, and `--migrate`.
  - Domain entities (`Domain/Employees/Team.cs`, `Employee.cs`, `Domain/Contracts/Contract.cs`,
    `Domain/Scheduling/ShiftType.cs`) plus the pre-existing `ApiKey`/`AuditLog` support types.
  - `Infrastructure/Persistence/Migrations/Phase1Foundation` — first migration, covers Identity's
    tables too since nothing had been applied before. Unique constraints per readme.md §11
    (`Employee.PersonnelNumber`, `Team.Name`, `ShiftType.Name`, `Contract.EmployeeId+ValidFrom`)
    and FKs (`Employee.TeamId` restrict, `Contract.EmployeeId` cascade) are in the DbContext's
    `OnModelCreating`, not just app-level checks. Verified end-to-end against a real local
    Postgres via `docker compose` — both migrations apply cleanly, CRUD + the eligibility
    endpoint work, unique-constraint conflicts return 409, and `ApiRead`/`ApiWrite` scope
    checks behave (401 unauthenticated, 403 for a ReadOnly key on write)
    ([issue #1](https://github.com/mycaravam-crypto/shifty/issues/1)).
  - `Api/Controllers/`: `EmployeesController` (full CRUD), `TeamsController` (GET/POST — matches
    §18's minimal cut exactly, no PUT/DELETE), `ShiftTypesController` (GET/POST/PUT, no DELETE,
    matching §18), `ContractsController` (full CRUD, nested under
    `/api/employees/{id}/contracts` for list/create — §18 doesn't spell this one out but Contract
    is a named Phase 1 entity so it needs *some* API surface). Plain CRUD, no
    Application-layer services yet — there's no business logic to put there until Phase 3
    validation exists, so controllers talk to `ApplicationDbContext` directly.
  - `Api/Authorization/ApiWriteRequirement.cs` + policies in Program.cs (`ApiRead`,
    `AdminWrite`, `ManagerWrite`): both JWT and `X-Api-Key` can hit these endpoints per
    readme.md §24 — an API key just needs `Scope: ReadWrite`; a JWT/Staff user additionally
    needs the right role per §23's split (`AdminWrite` on `TeamsController`/
    `ShiftTypesController` — Stammdaten; `ManagerWrite` on `EmployeesController`/
    `ContractsController` — Mitarbeiter; Admin can do both, roles aren't hierarchical data
    but Admin is still "manages everything"). `Api/Controllers/AuthController.cs` +
    `Api/Authentication/JwtTokenFactory.cs` add the login/refresh JWT flow itself — didn't
    exist before, so `AdminWrite`/`ManagerWrite` would've been untestable dead code
    otherwise. Three roles (Admin/Manager/Employee) are seeded by `--migrate`; since there's
    no Benutzer-management endpoint yet, `--seed-user` (env vars `SeedUser:Email/Password/Role`)
    bootstraps the first Staff accounts. Refresh tokens are self-contained JWTs (`token_use`
    claim distinguishes them from access tokens) — login/refresh + seeding were an unplanned
    but necessary add-on to the original ask
    ([issue #3](https://github.com/mycaravam-crypto/shifty/issues/3)). Verified
    end-to-end (login, role-gated writes, refresh, tampered/wrong-purpose-token rejection)
    against a real local Postgres.
  - **Server-side refresh-token revocation** ([issue #55](https://github.com/mycaravam-crypto/shifty/issues/55),
    issue #3's deferred original ask) — a refresh token is still a self-contained JWT (that
    check still runs first), but each one issued is now *also* tracked as a `RefreshToken` row
    (`Domain/Common/RefreshToken.cs`, same folder/shape as `ApiKey`/`AuditLog`: `Id`, `UserId`
    as a plain string FK — not a navigation property, Domain can't reference Infrastructure's
    `ApplicationUser` — `TokenHash` (SHA-256 hex, same `Convert.ToHexString(SHA256.HashData(...))`
    pattern `ApiKeyAuthenticationHandler` already used, raw token never stored), `IssuedAt`,
    `ExpiresAt`, nullable `RevokedAt`, `IsActive` computed from the latter two). Migration
    `AddRefreshTokens` (unique index on `TokenHash`, cascade FK to `AspNetUsers`) — generated
    for real via `dotnet ef migrations add` (Docker reachable, proxy CA installed into the SDK
    container + `--network host`, same approach prior sessions documented). `JwtTokenFactory`
    gets `CreateRefreshTokenRecord` (builds the row for a just-issued token) and
    `ValidateRefreshTokenAsync` (requires BOTH the JWT check and a matching active DB row —
    exists, not revoked, not expired). **Rotation decision: refresh tokens rotate on use** —
    `AuthController.Refresh` revokes the presented token's DB row and issues a brand-new
    token/row on every refresh, rather than reusing one long-lived row until natural expiry;
    this caps a stolen refresh token to one silent exchange before the next refresh attempt
    (by either party) fails loudly. New endpoints, both `[Authorize(Policy = "Staff")]`:
    `POST /v1/auth/logout` (revokes just the DB row behind the caller's own refresh cookie —
    matched by `TokenHash` *and* the access token's `UserId`, so it can't be used to revoke
    someone else's session) and `POST /v1/auth/logout-all` ("log out other sessions" from the
    issue — revokes every non-revoked row for the current user, including this one). Both clear
    the refresh cookie via `Set-Cookie` with an epoch expiry. `ShiftPlanner.Tests`: the DB-lookup
    half of validation needs a live `ApplicationDbContext` and isn't unit-tested, but the pure
    logic around it (`RefreshToken.Hash`, `IsActive`'s revoked/expired states) is — 9 new tests,
    94 total, all passing. Verified: `dotnet build`/`dotnet test` clean (Debug and Release), and
    `dotnet ef migrations script` confirms the exact expected `CREATE TABLE "RefreshTokens"`
    DDL — **not exercised against a live Postgres** (no live DB used this session, matching
    prior sessions' own precedent when one wasn't available; only build/test/migration-script
    level). Frontend: `stores/auth.ts`'s `logout()` now calls the new endpoint (best-effort —
    still clears local state if the call fails, e.g. an already-expired access token) instead
    of the old `document.cookie` write, which never actually worked anyway (an httpOnly cookie
    can't be cleared from JS at all — only the real fix, a `Set-Cookie` from the server, does).
    A new `logoutAll()` action + a "Alle Sitzungen abmelden" button in `SettingsView.vue` cover
    the issue's optional "log out other sessions" UI ask. `npm run lint`/`npm run build` clean —
    not clicked through in an actual browser (same Playwright-install gap noted elsewhere in
    this file).
  - `Employee.EligibleShiftTypes` (EF many-to-many, join table `EmployeeShiftType`) models
    "mögliche Schichten" (readme.md §3) — GET/PUT `/api/employees/{id}/eligible-shift-types`,
    enforced by `EligibilityValidator` (below) — closes
    [issue #6](https://github.com/mycaravam-crypto/shifty/issues/6).
  - `Domain/Scheduling/Schedule.cs` + `ShiftAssignment.cs` + `WorkingTimeCalculator.cs` (Phase
    2, readme.md §6/§7/§14) — a `Schedule` (Name/StartDate/EndDate/Status: Draft/Published/
    Archived) owns `ShiftAssignment`s (EmployeeId/ShiftTypeId/Date/StartTime/EndTime/
    BreakMinutes; no `Status` field — readme.md never defines what values it'd take, and
    nothing needs one yet). `WorkingTimeCalculator.NetHours` is a static Domain method (no
    Application-layer services exist yet, same as everywhere else) — single source of truth
    for `End − Start − BreakMinutes`, called from the controller so the frontend never
    re-derives the arithmetic. `SchedulesController`: `GET/POST /api/schedules`,
    `GET/PUT /api/schedules/{id}` (nests assignments with `netHours` precomputed; `PUT` is
    also how `Status` transitions — no dedicated `/publish` action),
    `POST /api/schedules/{id}/assignments`, `PUT/DELETE /api/assignments/{id}`, and now
    `GET /api/schedules/{id}/validate`. No unique/overlap DB constraint on assignments —
    `ShiftOverlapValidator` (below) flags it as a Warning at read time instead, matching the
    readme's own §13 example where overlap is a Warning, not a hard Error. `ManagerWrite` on
    writes, matching Program.cs's existing "Manager covers Planung/Mitarbeiter" comment.
    Verified end-to-end against a real local Postgres: create schedule → add assignment →
    `netHours` computed correctly, move via `PUT`, dangling-FK `BadRequest`s, 404s,
    unauthenticated 401.
  - **Phase 3 "Validierung"** (readme.md §12/§13): a new `ShiftPlanner.Application`
    layer — `PlanningDomain`'s actual first tenant, no controller talks to the DB for this.
    `Application/Validation/ValidationResult.cs` mirrors the readme's exact shape
    (`IsValid`/`Errors[]`/`Warnings[]`, not a bool). `ScheduleValidator.Validate(...)` runs
    seven rules (each its own static class, matching the readme's `PlanningDomain` diagram
    naming where it named one): `ShiftOverlapValidator` (Warning), `ContractValidator`
    (planned hours vs. the Contract active at the schedule's start, Error — the only two
    outcomes the readme's own JSON example spells out; scales `Contract.WeeklyHours` by the
    Schedule's actual span in days/7 rather than assuming a 7-day Schedule, since Schedules
    are month-long in practice — see the Wochenansicht note below), `EligibilityValidator` (issue #6,
    Error — an employee with an empty `EligibleShiftTypes` list is treated as unrestricted,
    since that's every employee's default today), `BreakMinutesValidator` (issue #10, ArbZG
    §4 minimums — 30min over 6h worked, 45min over 9h — Error), `StaffingValidator` (issue
    #7, needs the new nullable `ShiftType.MinStaffing`/`MaxStaffing` fields + migration
    `ShiftTypeStaffing`; only checks (ShiftType, Date) pairs that actually have an
    assignment — a day nobody scheduled a shift for isn't flagged; both directions are
    Warnings, it's a target, not a legal minimum), `RestTimeValidator` (issue #8, ArbZG §5 —
    11h min rest between an employee's shifts, Error), `ConsecutiveDaysValidator` (issue #9,
    ArbZG — max 6 consecutive workdays before a rest day is required, Error). The last two
    need history beyond the Schedule being validated (an employee's shift the evening before
    the visible week starts, say), so `SchedulesController`'s `validate` endpoint fetches a
    second, wider `historyAssignments` list (the employees' assignments across every Schedule
    within ±6 days of the one being validated, not just this Schedule's own) and passes it
    into `ScheduleValidator` alongside the normal schedule-scoped `assignments` — the other
    five rules still only see the latter. Cross-midnight shifts (`EndTime < StartTime`) are
    rejected outright — not modeled/supported in v1, closing
    [issue #11](https://github.com/mycaravam-crypto/shifty/issues/11): `ShiftTypesController`
    and `SchedulesController`'s `Create`/`UpdateAssignment` return 400 when `EndTime <=
    StartTime`, so the validators (`RestTimeValidator`'s own `EndTime > StartTime` filter is
    now just defense-in-depth for any pre-existing rows) never see negative-duration data.
    `SchedulesController`
    loads the needed data (assignments, employees with `EligibleShiftTypes` included, shift
    types, contracts) and calls the static validator — still no DI/service layer, matching
    every other controller. Verified end-to-end against a real local Postgres: each rule
    triggered individually via the API (staffing, eligibility, break minutes, overlap,
    contract hours, rest time, consecutive days — the last two via two adjacent Schedules for
    the same employee) and confirmed in the `ValidationResult` JSON; 401/404 on the new
    endpoint. Closes issues #6/#7/#8/#9/#10.
  - `AuditLog` (readme.md §23) previously existed only as an entity + `DbSet` — nothing ever
    wrote to it. Now wired up for real, and extended with `OldValues`/`NewValues` JSON
    snapshot columns (migration `AuditLogValueSnapshots`), closing
    [issue #12](https://github.com/mycaravam-crypto/shifty/issues/12) properly rather than
    just adding columns nothing populates. `ApplicationDbContext.SaveChangesAsync` auto-logs
    every Create/Update/Delete on the six write-controller entities (Team, Employee, Contract,
    ShiftType, Schedule, ShiftAssignment) by walking the EF Core change tracker — no
    per-controller code needed, matching the "no service layer" pattern everywhere else.
    Actor resolution: JWT `NameIdentifier` (the Staff user id) → API key `Name` → `"system"`
    (CLI-driven writes like `--seed-user`, which run outside the HTTP pipeline). `OldValues`
    is a full property snapshot for Delete, `NewValues` likewise for Create; for Update both
    are diffs of only the actually-changed properties. Requires `IHttpContextAccessor` in
    Infrastructure (not an `Sdk.Web` project, so added via an explicit `FrameworkReference` to
    `Microsoft.AspNetCore.App`) to resolve the current actor. The migration file was
    hand-written (not generated via `dotnet ef migrations add`) since no dotnet SDK is
    installed on this machine — `dotnet build ShiftPlanner.sln` (via the Docker SDK container)
    now passes clean, `dotnet ef migrations list` recognizes it in the right order, and
    `dotnet ef migrations script` (no live DB needed) generates exactly the expected
    `ALTER TABLE "AuditLogs" ADD "NewValues"/"OldValues" text;`. **Not runtime-verified against
    a live Postgres** — this session's Docker daemon could pull `mcr.microsoft.com` images
    (used for the build/script checks above) but Docker Hub pulls (`postgres:16-alpine`) were
    blocked by the sandbox's egress policy, so the actual `SaveChangesAsync` audit-writing
    behavior hasn't been exercised end-to-end yet the way earlier phases were.
  - `Contract.HourlyRate` (nullable decimal, issue #14) — Phase 5's first cut, scoped as labor
    *cost estimation*, not payroll processing (readme.md §21 excludes actual Payroll): no
    tax/social-security calc, no payslips. `Domain/Scheduling/WageCalculator.cs` is the single
    source of truth for `NetHours × HourlyRate` (`null` when the rate is unset), mirroring how
    `WorkingTimeCalculator` owns the hours math. `SchedulesController` resolves the *contract
    active on the assignment's own date* (not the schedule's start — a schedule can span a
    month, long enough for a mid-month rate change) and returns `LaborCost` per assignment in
    `ShiftAssignmentDto`; per-employee/schedule-wide totals are summed client-side from that,
    same pattern as the existing hour totals. `dotnet build` clean, and the migration
    (`ContractHourlyRate`) was this time generated via a real `dotnet ef migrations add` (Docker
    was reachable this session) rather than hand-written — `dotnet ef migrations script`
    confirms the exact expected `ALTER TABLE "Contracts" ADD "HourlyRate" numeric;`. Same
    live-Postgres caveat as AuditLog above: Docker Hub pulls are blocked in this sandbox, so
    `SaveChangesAsync`/the API surface hasn't been exercised against a real database — only
    build + migration-script level.
  - **Wage surcharges** (issue #16) — night/Sunday/holiday premiums on top of `HourlyRate ×
    NetHours`. Per the issue's own framing, rates are driven by *when* a shift falls, not
    *what kind* of shift it is, so this is a second `WageCalculator.LaborCost` overload taking
    the raw `StartTime`/`EndTime`/`DayOfWeek`/`isHoliday` rather than a new `ShiftType` field
    or a settings entity — three global percentage constants (night 25%, Sunday 50%, holiday
    125%, common German Tarifvertrag baseline figures — not legally mandated beyond the
    tax-free-allowance thresholds, so these are a starting point, not a compliance claim),
    night window 20:00–06:00. Night stacks additively with Sunday or holiday (works a
    different axis — time-of-day vs. day-type); Sunday and holiday don't stack with each
    other, holiday wins when a holiday lands on a Sunday. Night hours were originally the raw
    shift-time overlap with the night window, not break-adjusted — see issue #58 below, which
    closed that gap when a break's timing is known. `isHoliday` comes from
    the existing `GermanPublicHolidays` (issue #15) — `SchedulesController` builds one
    `HashSet<DateOnly>` per schedule load and reuses it across all assignments; `CreateAssignment`
    checks the single date directly. No frontend change needed — the Wochenansicht's existing
    "Lohnkosten" readouts already sum whatever `laborCost` the backend sends. Verified against
    a real local Postgres (this machine's existing `docker compose` stack, rebuilt with
    `docker compose build api`): `dotnet build` clean, then all four cases round-tripped via
    curl on both the create-assignment and schedule-detail endpoints — a plain Tuesday shift
    (no surcharge), an 18:00–22:00 shift (2h night overlap → correct partial surcharge), a
    Sunday shift (+50%), and 1. Weihnachtstag (+125%) — each matched hand-computed expected
    `laborCost` exactly.
  - **Break-adjusted night hours** (issue #58, on top of issue #16 above) — the night-surcharge
    overlap used to be the shift's raw `StartTime`–`EndTime` overlap with 20:00–06:00, with no
    way to subtract a break that itself fell inside that window (flagged inline by a `ponytail:`
    comment). Rather than reworking `BreakMinutes` into a real time range, this adds a single
    nullable `ShiftAssignment.BreakStartTime` (`TimeOnly?`, migration `BreakStartTime`) —
    unset/null means "unknown/unspecified break timing" and `WageCalculator`'s night-surcharge
    overload falls back to the EXACT pre-issue-#58 approximation for that case (no behavior
    change for existing/unset data, regression-proofed by a dedicated test). When it IS set,
    `WageCalculator.NightOverlapHours` computes the break's own `[BreakStartTime,
    BreakStartTime+BreakMinutes]` overlap with the night window (same same-day assumption as the
    shift's own times — issue #11 already rejects cross-midnight shifts, so a break within one
    never wraps past midnight either) and subtracts it from the raw shift/night-window overlap.
    `SchedulesController`'s assignment DTOs/create/update and `DashboardController`'s cost
    aggregation both thread the new field through. Frontend: `ShiftAssignmentModal.vue` gets an
    optional "Pausenbeginn" time input next to the existing break-minutes field (blank = null,
    same "unknown" meaning as the backend), and `ScheduleView.vue`'s month-copy/drag-move flows
    now carry `breakStartTime` along with the rest of an assignment's fields instead of dropping
    it. The migration was generated via a real `dotnet ef migrations add` (Docker was reachable
    this session, same CA-trust-plus-`--network host` approach documented elsewhere in this
    file) — `dotnet build`/`dotnet test` (Release, matching CI) are clean at 89 tests (4 new:
    break unset matches the old approximation exactly, break entirely inside/outside the night
    window, and a break straddling the window's 20:00 boundary), and `dotnet ef migrations
    script` confirms the exact expected `ALTER TABLE "ShiftAssignments" ADD "BreakStartTime"
    time without time zone;`. `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`) clean.
    No live Postgres/Docker-compose stack was spun up this session (by design, to avoid
    conflicting with other concurrent sessions on this host) — build/test/migration-script level
    only, not round-tripped via curl or clicked through in a browser.
  - **Absence tracking** (issue #17, readme.md §8) — the `Absence` entity readme.md always
    defined but nothing had ever built: `Domain/Employees/Absence.cs` (EmployeeId/From/To/
    `AbsenceType` enum Vacation/Sick/Training/Other/Comment), same "doesn't live on Employee
    directly" shape as Contract, cascade-deletes with the Employee. `AbsencesController` is a
    line-for-line mirror of `ContractsController` (`GET`/`POST /employees/{id}/absences`,
    `GET`/`PUT`/`DELETE /absences/{id}`, `ManagerWrite` — Absence is employee data, same policy
    split). A new `AbsenceValidator` (readme.md §8's own framing, "Darf dieser Mitarbeiter an
    diesem Zeitpunkt eingeplant werden?") flags a `ShiftAssignment` falling inside an
    employee's Absence range as an Error; `SchedulesController`'s `validate` endpoint now also
    fetches Absences overlapping the Schedule's span (no lookback needed, unlike the rest-time/
    consecutive-days history window) and passes them into `ScheduleValidator`.
    `ContractValidator` also now takes the same Absence list and subtracts absence days
    overlapping the Schedule's span from the day-count it scales `Contract.WeeklyHours` by
    (`OverlapDays` helper), so a week of vacation doesn't get counted as under- or (once made
    up elsewhere) over-planned hours — the Wochenansicht's own "Xh / Yh" target-hours
    calculation was given the equivalent client-side treatment (`overlapDays` in
    `ScheduleView.vue`, mirroring the backend helper) for the same reason. This session's
    sandbox could reach both `mcr.microsoft.com` (SDK image) and, for the first time, `nuget.org`
    itself — Docker Hub's CDN is still blocked (`api.nuget.org`/`mcr.microsoft.com` aren't behind
    it, `docker.io`'s cloudfront-backed blob storage is), but installing the proxy's CA into the
    SDK container's trust store and running with `--network host` got `dotnet ef migrations add`
    working directly instead of hand-writing the migration. It also turned out this machine
    already has a local PostgreSQL 16 install (previous sessions hadn't found/used it, only ever
    tried Docker Hub's `postgres` image) — starting that directly gave a real database without
    Docker Hub at all. Verified properly end-to-end this time, not just build/script level:
    `dotnet build`/`dotnet ef migrations add` clean, migrated + seeded against the local
    Postgres, then exercised via curl — absence CRUD (including the `To < From` 400 and 401/404
    cases), an assignment placed during an Absence correctly triggers `AssignedDuringAbsence`
    on `/validate` (and a same-employee assignment outside the Absence range correctly doesn't),
    and a contract/absence combination chosen so the *unscaled* day-count would pass but the
    *absence-scaled* one correctly trips `ContractHoursExceeded` (confirms the day-subtraction
    logic is actually being applied, not just present in the code). Frontend: `vue-tsc -b` and
    `vite build` clean, and — Playwright's browser install issue from earlier sessions no longer
    reproduces on this machine — actually clicked through in real headless Chromium against the
    live local stack above: login, create-employee, open `EmployeeDetailModal`, add an Absence
    (row appears with the right German type label), and the Dienstplan/Wochenansicht loading
    with no console errors with an employee that has both a Contract and an Absence (exercises
    `targetHoursFor`'s new absence-day subtraction without throwing). Delete was verified at the
    API level (curl) rather than through the browser, since the second Playwright pass reused
    state from the first and produced a duplicate row that made the delete-button locator
    ambiguous — a test-script artifact, not a product issue.
  - **Dashboard read model** (issue #29, sub-issue of #27) — `GET /api/dashboard?from=&to=
    &teamId=&shiftTypeId=` (new `DashboardController`, mirrors `SchedulesController`'s pattern:
    DTO records at file scope, static aggregation helpers, `ApiRead` policy, no service layer).
    `from`/`to` default server-side to the current week (Mon–Sun) when omitted. Every number is
    derived from existing calculators/validators, not re-derived: `ScheduleValidator` run once
    per Schedule overlapping the period is the source for the flat `PainPoints` list (also feeds
    `PlanningStatus.ConflictCount`/`AffectedSchedules` — a schedule "conflicts" if it has Errors);
    `StaffingValidator`'s `(ShiftTypeId, Date)` grouping is reused (new code) to turn its
    pass/fail Warnings into a `Coverage` percentage/Green-Yellow-Red list (95%/85% thresholds,
    computed server-side so there's one source of truth); `WorkingTimeCalculator`/
    `WageCalculator`/`GermanPublicHolidays` back the cost and hours sums exactly as
    `SchedulesController` already uses them; `ContractValidator`'s `WeeklyHours × day-span −
    absence-days` formula is reused for both `Utilization.ContractCapacityHours` and the
    `OvertimeHours` KPI (`Max(0, actual − expected)` summed, vs. `ContractValidator`'s
    boolean-ish flag). Scope was deliberately trimmed from the parent issue's mockup — no
    Location filter (no such entity exists), `PlanningStatus` redefined onto
    Draft/Published/Conflict counts instead of the mockup's Draft/Published/Incomplete/Conflicts
    (`Schedule.Status` has no "Incomplete" concept), Cost Overview is total + delta vs previous
    period only (no regular/overtime/premium/weekend breakdown or budget comparison — no such
    concepts exist in `WageCalculator` or anywhere else), no per-employee utilization table, and
    `historyAssignments` was omitted when calling `ScheduleValidator` here (cross-schedule-
    boundary rest-time/consecutive-day precision was lost at the edges of the period) — three of
    these four gaps were later closed by issue #56, see below; only the Location filter and the
    budget comparison are still deliberately out. Team/ShiftType filters narrow the
    KPI/coverage/cost/utilization numbers; Pain Points are only filtered by team (via each
    issue's `EmployeeId`, when set — issues like `Understaffed` that aren't employee-specific are
    always included) since `ValidationIssue` has no structured `ShiftTypeId` to filter by.
    Along the way, `OverlapDays` (the absence-overlap day-count helper) — already duplicated
    verbatim as a *private* method in both `ContractValidator` (Application layer) and
    `HoursBalanceCalculator` (Domain layer), split apart originally only because Domain can't
    depend on Application — got extracted to a new public `WorkingTimeCalculator.OverlapDays`
    (Domain layer, sits below both) now that this endpoint became a 3rd caller needing the same
    math; both private copies were deleted in favor of it. Verified against a real local Postgres
    (this machine's existing `docker compose` stack, rebuilt with `docker compose build api`):
    `dotnet build` clean, then a hand-built scenario (one employee, a 20h/week €15/h contract, a
    ShiftType with `MinStaffing=2`, three assignments in one week — two weekdays, one Sunday)
    round-tripped via curl and checked against hand-computed values — coverage 50% (1/2 staffed)
    on all three dates, labor cost €393.75 (two €112.50 weekday shifts + one €168.75 Sunday
    shift with the existing 50% surcharge), `ContractHoursExceeded` correctly trips at 22.5h
    planned vs 20h expected, overtime 2.5h, utilization 112.5%, conflict count 1 with the right
    `AffectedSchedules` entry, and a second overlapping Draft schedule with no assignments
    correctly adds to `DraftCount` without adding issues. Also checked: `teamId`/`shiftTypeId`
    filters correctly zero out non-matching KPIs while leaving team-unfilterable Pain Points
    (Understaffed) in place, and unauthenticated requests 401. Test data was deleted again
    afterward to leave the dev DB clean. Not yet clicked through in a browser — there's no
    frontend for this endpoint yet (issue #30).
  - **`src/ShiftPlanner.Tests`** (issue #50) — an xUnit project that didn't exist before despite
    readme.md §19 naming one; every phase up to now was only verified by hand (curl against a
    real Postgres, or build/`vue-tsc` cleanliness). Covers every Domain calculator
    (`WorkingTimeCalculator`, `WageCalculator`, `GermanPublicHolidays`, `HoursBalanceCalculator`)
    and every Application validator including `ScheduleValidator` integration cases — 74 tests,
    all pure logic over plain POCOs, no EF Core/Postgres dependency, so no test-container/DB
    setup was needed. `.github/workflows/build.yml` (issue #51) now runs `dotnet build`+
    `dotnet test` and the frontend's `lint`/`build` scripts on every push and PR — `deploy.yml`
    was untouched, so push-to-`main` still deploys the same way, just with a build/test gate
    that didn't exist before it. Verified via the `mcr.microsoft.com/dotnet/sdk:10.0` Docker
    image in both Debug and the Release configuration CI actually uses: solution builds clean,
    all 74 tests pass.
  - **Contact info + Arbeitszeitpräferenzen / shift suggestions** (no issue filed) —
    `Employee.PhoneNumber` (nullable string) sits alongside the pre-existing Email field, same
    optional-contact-field shape, migration `EmployeePreferences`. Two new small entities cover
    readme.md §17's "später können hier Arbeitszeitpräferenzen ergänzt werden":
    `ShiftTypePreference` (EmployeeId+ShiftTypeId, unique) and `WeekdayPreference`
    (EmployeeId+DayOfWeek, unique), both just a `PreferenceLevel` enum (`Preferred`/`Avoid` —
    no stored `Neutral`; the absence of a row already means neutral, so the enum only needs the
    two poles). `EmployeesController` gets `GET`/`PUT /employees/{id}/shift-type-preferences`
    and `/weekday-preferences`, both full-replace PUTs mirroring the existing
    `eligible-shift-types` endpoint's shape exactly (distinct concept, though — eligibility is
    "allowed", preference is "wanted").
    `Application/Suggestions/ShiftSuggestionEngine.cs` (new `PlanningDomain`-adjacent static
    class, same stateless-over-POCOs pattern as every validator) ranks active employees for one
    open (date, ShiftType) slot: `Eligible` mirrors exactly the four rules ScheduleValidator
    treats as Errors for that employee/date/shiftType (`EligibilityValidator`,
    `AbsenceValidator`, `RestTimeValidator`'s 11h-rest check against the shift immediately
    before/after, `ConsecutiveDaysValidator`'s 6-day-streak check) — a suggestion shouldn't
    recommend something the validator would immediately flag red. A second same-day shift
    (which `ShiftOverlapValidator` only Warns about, not Errors) stays eligible but scores -3,
    same Error-vs-Warning severity split as the validators themselves. Everything else is a
    scored nudge, not a filter: ShiftType preference (±2), weekday preference (±1), and a +1
    "under contract target" bonus reusing `ContractValidator`'s exact expected-vs-actual-hours
    formula (scaled to the Schedule's span, Absence days excluded) to favor whoever's furthest
    under their contracted hours for this Schedule. `SchedulesController`'s new
    `GET /schedules/{id}/suggestions?date=&shiftTypeId=` loads the same shape of data the
    existing `/validate` endpoint already does (±6-day history window for the two cross-schedule
    rules, absences overlapping the one date, this Schedule's own assignments, contracts,
    both preference tables) and returns employees ranked eligible-first then score-descending.
    `ShiftPlanner.Tests`: 11 new tests for the engine (one per hard-exclude rule, the
    Warning-not-Error same-day case, each scoring dimension, and the final ordering) — 85 tests
    total now, all passing.
    Verified end-to-end against a real local Postgres (this session's Docker daemon wasn't
    running by default but `dockerd` itself was installable and reachable, and the .NET SDK
    came from the same `mcr.microsoft.com/dotnet/sdk:10.0` image the rest of this file already
    uses — a local `postgresql-16` package turned out to already be installed too, same
    resourcefulness prior sessions used when Docker Hub was blocked): `dotnet build`/`dotnet
    test` clean, migration applied, then curl round-tripped every rule individually — phone
    number persists, both preference PUT/GETs round-trip, a preferred ShiftType scores +2 vs. an
    avoided one at -2, restricting `EligibleShiftTypes` correctly flips `Eligible` to false,
    an Absence on the target date does too, an adjacent shift with <11h gap correctly trips
    `InsufficientRest`, and six consecutive prior days correctly trips `TooManyConsecutiveDays`
    on the would-be 7th. Test data deleted again afterward to leave the dev DB clean.
  - **Bulk auto-fill** (issue #63) — extends `ShiftSuggestionEngine`'s single-slot `Suggest`
    into a new `AutoFill(...)` method on the same class rather than a separate service: walks
    every open `(date, ShiftType)` slot in a date range (a `ShiftType` with `MinStaffing` set
    whose currently-assigned count for that date is below it — `StaffingValidator`'s own
    grouping), and for each one calls `Suggest` and takes the top-ranked *eligible* candidate,
    same as one "Zuweisen" click in `ShiftSuggestionModal`. Slots are visited date-then-
    ShiftType-name order for determinism. Each pick is folded into working copies of
    `scheduleAssignments`/`historyAssignments` before the next `Suggest` call — no separate
    double-booking check was needed, reusing `Suggest` on updated data already makes a
    just-picked employee show up as already-assigned-that-day (scored down, not excluded,
    matching `ShiftOverlapValidator`) and, if relevant, rest-time/consecutive-day-excluded for
    a later slot the same run. A slot with no eligible candidate left is skipped, and so are any
    further not-yet-filled instances of that same slot (the candidate pool for it only shrinks).
    Per the issue's own "wants a dry-run/preview step" framing, this is exposed as two
    `SchedulesController` endpoints rather than one: `GET /schedules/{id}/auto-fill-preview
    ?from=&to=` (defaults to the Schedule's own range, `ApiRead` like `/suggestions`) loads the
    same shape of data `/suggestions` already does and returns every proposal
    (employee/ShiftType/date/score/reasons) without persisting anything; `POST
    /schedules/{id}/auto-fill` (`ManagerWrite`) commits a given, possibly manager-trimmed, list
    of `{employeeId, shiftTypeId, date}` items exactly as given — it does not recompute, so what
    the manager reviewed in the preview is exactly what gets written, built from each ShiftType's
    template times the same way `CreateAssignment`/`ShiftSuggestionModal`'s existing "Zuweisen"
    already do. `ShiftPlanner.Tests`: 8 new orchestration-focused tests (one open slot fills,
    a slot with no eligible candidate is skipped, `MinStaffing=2` picks two *different*
    employees rather than double-booking one, an already-fully-staffed slot produces no
    proposal, a ShiftType with no `MinStaffing` has no open slots, a pick for an earlier slot
    the same day correctly shows up as `AlreadyAssignedThatDay` scoring on a later same-day
    slot, and open slots spanning multiple days are all filled) — 93 tests total now, all
    passing. Frontend: a "Automatisch füllen" toolbar button next to "Monat kopieren" in
    `ScheduleView.vue` opens a new `AutoFillModal.vue` (mirrors `ShiftSuggestionModal.vue`'s
    `ModalShell` pattern) that loads the preview for the visible month, lists every proposal
    with a per-row "discard" button (dropped rows stay visible but dimmed, rather than being
    spliced out, so the "N von M werden übernommen" summary reads clearly), and a "Bestätigen"
    button that POSTs only the kept rows to `/auto-fill` and refreshes the grid — toast
    notifications on both success and failure, same pattern as every other write flow in this
    file. Verified with `dotnet build`/`dotnet test` (Docker `mcr.microsoft.com/dotnet/sdk:10.0`,
    93/93 passing) and `vue-tsc -b`/`vite build`/`npm run lint` all clean, no live Postgres was
    spun up (deliberately, to avoid conflicting with other concurrent sessions on this host) —
    and, unlike several other frontend features logged in this file, **was** clicked through in
    a real headless Chromium this session (Playwright's browser install worked fine here): a
    scratch script drove the actual dev server with `/api/*` mocked at the network layer (same
    technique prior sessions used for the same reason, e.g. issue #19/#43) — opened the modal,
    confirmed both mocked proposals rendered with their scores, discarded one row, confirmed the
    "1 von 2" summary updated, clicked "Bestätigen", and confirmed the POST body contained only
    the kept proposal — no console errors throughout. Not exercised against a real backend/
    Postgres, so the actual `ShiftSuggestionEngine.AutoFill` orchestration logic is verified only
    by the new unit tests above, not end-to-end.
  - **Dashboard scope restore, backend** (issue #56, follow-up on #27/#29) — three of the four
    items the original dashboard mockup trimmed: a cost breakdown, a per-employee utilization
    table, and the exact ±6-day `historyAssignments` lookback. The other two (a Location filter,
    a budget comparison) are still explicitly out, same reasoning as before — both need a new
    domain concept (`Location` entity; a stored budget figure) nothing else in the app needs yet,
    so adding either speculatively for a dashboard-only feature isn't worth it. `WageCalculator`
    gained a `Breakdown(...)` overload returning a new `LaborCostBreakdown` (Regular/Night/
    Sunday/Holiday, `Total` computed) — the existing `LaborCost(...)` overload is now a one-line
    wrapper (`Breakdown(...)?.Total`) instead of its own surcharge arithmetic, so there's exactly
    one place the night/Sunday/holiday math lives. "Overtime" is deliberately *not* a cost bucket
    here (unlike the mockup's literal "regular/overtime/premium/weekend" wording) — there's no
    separate overtime pay rate anywhere in this codebase, every hour is charged at the same
    `HourlyRate`, so an overtime-cost line would just be a redundant subset of Regular; the
    existing `OvertimeHours` KPI already covers overtime as an hours figure.
    `DashboardController.BuildCostBreakdown` reuses `WageCalculator.Breakdown` per assignment and
    sums each component — `CostOverviewDto` gained a `Breakdown` field
    (`CostBreakdownDto.Regular/Night/Sunday/Holiday`). Per-employee utilization
    (`EmployeeUtilizationDto[]` on `UtilizationDto.ByEmployee`) reuses `ContractValidator`'s
    exact expected-vs-actual formula, grouped by employee instead of summed — which meant
    extracting that formula for real: it was independently duplicated inline in
    `ContractValidator`, `HoursBalanceCalculator`, *and* `DashboardController`'s own private
    `ExpectedHours` (three copies of `WeeklyHours × effectiveDays / 7` with the same absence-day
    subtraction), so it's now one public `WorkingTimeCalculator.ExpectedHours` (Domain layer,
    same place `OverlapDays` — which it calls — already lives), with all three call sites updated
    to use it; behavior is unchanged, this is extraction only, same reasoning `OverlapDays`
    itself was extracted for when it hit a 3rd caller. The schedule-wide `Utilization`/
    `OvertimeHours` KPIs are now aggregates over the per-employee list rather than their own
    separate pass over the same assignments. `historyAssignments` is fetched once per dashboard
    load as a pool spanning every schedule's combined ±6-day window, then sliced back down
    per-schedule inside `BuildPainPoints` to exactly the window `SchedulesController`'s
    `/validate` endpoint would use for that one schedule — a single query instead of one per
    schedule, same result. `ShiftPlanner.Tests`: `WageCalculatorTests` gained `Breakdown` cases
    (including a theory asserting `Breakdown(...).Total` always equals `LaborCost(...)` across
    every surcharge combination) and `WorkingTimeCalculatorTests` gained `ExpectedHours` cases
    (null contract, span-scaling, absence-exclusion, cross-employee isolation) — 100 tests total
    now, all passing; `DashboardController`'s own aggregation (looping/DTO-shaping) stays covered
    only indirectly, matching how `BuildCoverage`/`BuildPlanningStatus` already were before this
    issue, since the substantive logic now lives in the two testable Domain methods it calls.
    Verified via `dotnet build`/`dotnet test` (Docker `mcr.microsoft.com/dotnet/sdk:10.0`, both
    clean, 100/100 passing) — no live Postgres attempted this time, per this task's own
    instructions (other agents may be running concurrently on this host; build+test level matches
    this codebase's established precedent). Frontend below.
- **Frontend** (`frontend/`): Vite + Vue 3 + TS + Tailwind v4 + Pinia + Vue Router + Axios +
  ESLint/Prettier + `@lucide/vue` (the `lucide-vue-next` package readme.md/issue #5 named is
  deprecated upstream in favor of this). `services/api.ts`'s JWT-attach + 401-refresh now
  actually gets used — fixed its `baseURL` (`/api/v1` didn't match any controller route; only
  `AuthController` lives under `v1`, everything else is `/api/{controller}`). `stores/auth.ts`
  decodes the JWT's role/email claims for display and does a silent refresh on boot (via the
  httpOnly cookie) so a page reload doesn't force a re-login. `router/index.ts` gates every
  route but `/login` behind having an access token.
  - `views/Login/LoginView.vue` — email/password against `POST /v1/auth/login`; didn't exist
    before, nothing else works without it.
  - `views/Employees/EmployeesView.vue` — list (`GET /employees`, `GET /teams` for the team
    column) + create form + delete, wired to the real API
    ([issue #2](https://github.com/mycaravam-crypto/shifty/issues/2)). Clicking a row opens
    `EmployeeDetailModal.vue` (in a reusable `components/ModalShell.vue`, pm-tool2-style):
    edit/team-assignment, eligible-shift-types checkboxes (`GET`/`PUT
    /employees/{id}/eligible-shift-types`), and Contract list/create/edit/delete
    (`/employees/{id}/contracts`, `/contracts/{id}`) — the Contract form/table now also
    carries the optional `HourlyRate` (issue #14, "€/Std", blank means untracked). Editing an
    existing Contract (issue #62) reuses that same create form rather than a second one: a
    Pencil icon per row (mirroring `ShiftTypeDetailModal.vue`'s click-to-edit for the other
    PUT-only-no-PATCH entity) pre-fills it and an `editingContractId` ref switches the one
    submit handler from `POST` to `PUT /contracts/{id}`, with an "Abbrechen" button back to
    create mode — previously the only way to fix a mistyped field was delete+recreate, which
    lost the id and showed up in `AuditLog` as Delete+Create instead of a single Update.
    Frontend-only (`ContractsController`'s `PUT` already existed, unchanged); verified via
    `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`, both clean) — not clicked
    through in an actual browser (same Playwright-install gap noted elsewhere in this file). A
    new Abwesenheiten section (issue #17) below Verträge, same list/create/delete table pattern —
    `AbsenceType`'s numeric enum values are mapped to German labels client-side
    (Urlaub/Krankheit/Fortbildung/Sonstiges) since the backend serializes enums as their
    ordinal, not a string.
  - `views/Stammdaten/StammdatenView.vue` — Teams (list + create only; the backend has no
    `PUT`/`DELETE` for Teams) and ShiftTypes (list + create + click-to-edit via
    `views/Stammdaten/ShiftTypeDetailModal.vue`, since `ShiftTypesController` does have a
    `PUT`) on one page, mirroring `EmployeesView.vue`'s list/create pattern. Reachable at
    `/stammdaten` in the sidebar nav — previously this data was only reachable via
    Swagger/API key. **Component-level parity pass** ([issue #60](https://github.com/mycaravam-crypto/shifty/issues/60))
    — the Teams table was the one concrete gap found against `EmployeesView.vue`: the
    ShiftTypes table already got issue #40's `md:hidden` stacked-card / `hidden md:block`
    table split, but the Teams table next to it in the same file never did (still an
    unscrollable table below `md`), so it now gets the identical split. The color `<input>`
    in both `StammdatenView.vue`'s create form and `ShiftTypeDetailModal.vue` was also missing
    the `outline-none focus-visible:ring-2 focus-visible:ring-indigo-500` every other input in
    the app carries — added to both for consistency. Everything else audited against
    `EmployeesView.vue`/`EmployeeDetailModal.vue` (skeleton loading, toast/`ConfirmDialog`
    usage, gradient/`bg-white/10` button split, `inputClass`, glass panels, chip styling,
    hover/`cursor-pointer` on clickable rows) was already at parity from earlier work, so
    nothing else changed. `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`) clean;
    not clicked through in an actual browser (same Playwright-install gap noted elsewhere in
    this file).
  - `views/Schedule/ScheduleView.vue` — the Wochenansicht (readme.md §15/§16), no longer a
    placeholder. In practice a Schichtplan is always created for a full calendar month (not a
    week — an earlier cut used Mon–Sun `Schedule`s, but that didn't match how the user actually
    plans), so the grid is Employees (rows) × the current month's days (columns, ~28–31 of
    them, generated from the Schedule's actual `StartDate..EndDate` — the column-generation
    logic itself didn't need to change, only what date range gets passed to it); the table's
    existing `overflow-x-auto` wrapper handles the wider column count with horizontal scroll,
    no layout rework needed. Prev/next nav moves by calendar month (plain `Date` math, no
    dependency); an empty-state "Diesen Monat anlegen" button (`POST /schedules`, 1st–last of
    month, named e.g. "August 2026") when no Schedule exists yet for the visible month. A
    palette of active ShiftTypes above the grid, and both palette chips and placed assignment
    chips drive drag-and-drop off raw Pointer Events (`pointerdown`/`pointermove`/`pointerup`
    on `window`, `touch-action: none` on the chips) rather than native HTML5 `draggable` —
    the native API has no touch support, and Pointer Events give mouse and touch the same code
    path instead of two parallel implementations ([issue #19](https://github.com/mycaravam-crypto/shifty/issues/19),
    closing the touch/mobile drag gap readme.md §1 calls out as a goal distinct from a native
    Mobile App). A small movement threshold (6px) gates when a pointer-down actually becomes a
    drag, so a plain tap/click still opens the assignment modal instead of misfiring as a
    zero-distance drag; dragging shows a small floating chip following the pointer and
    highlights the day cell currently under it (`dragOverKey`, via `elementFromPoint` +
    `data-employee-id`/`data-date` attributes on each `<td>`, since native `dragover`/`drop`
    targeting doesn't apply here either). Dropping a palette chip on a cell `POST`s a new
    assignment from the ShiftType's template times, dropping an existing chip on a different
    cell `PUT`s the same assignment onto the new employee/date (a move) — both funnel through
    one `performDrop` used by both create and move, same as the old native-DnD code did.
    `components/ModalShell.vue`'s click-outside-to-close also needed a fix alongside this: a
    touch tap that opens a modal (e.g. tapping an assignment chip) is followed by the browser's
    synthetic compatibility `click` event at the same coordinates, which — once the backdrop
    exists — lands on it and would immediately close what the tap just opened; the backdrop
    now ignores its own `click.self` for 500ms after mount to absorb that one ghost click
    without weakening real click-outside-to-close (verified both still work, mouse and touch).
    Each
    employee row shows a `font-mono` "Xh / Yh ⚠" hour readout + progress bar — sums the
    backend's already-computed `netHours` (never re-derives the subtraction client-side),
    target hours scaled from the active Contract's `WeeklyHours` by the visible month's day
    count ÷ 7 (a Contract still only defines a weekly figure — no separate monthly-target field
    was added), now also reduced by any Absence days (issue #17) overlapping the visible month
    per employee, matching `ContractValidator`'s equivalent backend scaling. Below that, a
    `€`-formatted labor-cost line (issue #14) shown only when at
    least one of the employee's assignments has a non-null backend-computed `laborCost`; a
    schedule-wide "Lohnkosten" total sits in the toolbar row, same client-side-sum-of-backend-
    values pattern as the hour totals. A first cut of the overtime ledger (issue #18,
    "Übertrag: +Xh"/"-Xh" beneath the Xh/Yh line, green/rose, hidden when zero) landed
    alongside this: `GET /api/employees/{id}/hours-balance?before=` (new, `EmployeesController`)
    returns a cumulative over/under-hours balance — every `Schedule` that's fully elapsed before
    the given date (`EndDate < before`), same expected-vs-actual math `ContractValidator` already
    does per-schedule, just summed across all of them instead of checked against one. Backend
    is `Domain/Scheduling/HoursBalanceCalculator.cs`, a stateless static method next to
    `WorkingTimeCalculator` — derived at read time from existing `Schedule`/`ShiftAssignment`/
    `Contract`/`Absence` rows, no stored running-total column, matching the "no persisted
    derived state" design note the issue itself called for. `Absence` days (issue #17, which
    landed after this was first cut) are excluded from each elapsed Schedule's expected hours
    the same way `ContractValidator` already does per-schedule, so an approved absence doesn't
    show as under-hours. The frontend fetches it per visible employee with `before` = the
    visible month's start (so the figure shown is the balance carried *into* this month, not
    double-counting the in-progress month the Xh/Yh bar already covers) — on initial load and
    again on month nav. Verified against a real local Postgres (`dotnet build` clean, `vue-tsc
    -b` clean): balance is 0 for a not-yet-elapsed schedule, correctly sums to the expected
    over/under figure once a schedule's `EndDate` is in the past, excludes Absence-overlapping
    days from that figure, and 404s for an unknown employee id — not yet clicked through in an
    actual browser (same Playwright-install gap as the rest of the Wochenansicht work). Clicking
    an assignment chip opens `views/Schedule/ShiftAssignmentModal.vue`
    (`ModalShell`-based, mirrors `EmployeeDetailModal.vue`'s shape) to change ShiftType/times/
    break or delete — content edits only, moving stays drag-only, and it has no create mode.
    Each day column header now gets a small amber dot (+ `title` tooltip with the holiday's
    name) when it's a gesetzlicher Feiertag (issue #15) — `GET /api/public-holidays?start=&end=`
    (new `PublicHolidaysController`) is *computed*, not a stored table: `Domain/Scheduling/
    GermanPublicHolidays.cs` derives the 9 nationwide holidays for any year from Gauss's Easter
    algorithm plus fixed calendar dates, so there's no yearly seed job and no migration, matching
    the "no persisted derived state" pattern the codebase already uses for
    `HoursBalanceCalculator`/`WorkingTimeCalculator`. First cut was nationwide-only — no
    per-Bundesland holidays (e.g. Fronleichnam, Reformationstag) — since nothing consuming this
    yet needed that precision; readme.md has no §-reference for holidays at all, this is a new
    Phase 5 feature. Verified: the Easter algorithm checked against four known Easter Sundays
    (2024–2027) by hand, `dotnet build` clean, `vue-tsc -b` clean, and round-tripped against a
    real local Postgres/API (August 2026 correctly returns no nationwide holiday, a
    Dec-2026→Jan-2027 range correctly crosses the year boundary and returns Christmas + New
    Year's, `end < start` 400s, unauthenticated 401s) — not yet clicked through in an actual
    browser (same Playwright-install gap as the rest of the Wochenansicht work). Issue #16
    (wage surcharges, backend-only, see above) builds on this and is now done.
    **Per-Bundesland holidays** (issue #57) close that first-cut gap: `GermanPublicHolidays`
    gets an optional `Bundesland?` parameter (default `null`, so every pre-existing caller
    reproduces the original 9-nationwide-only behavior exactly — regression-tested) adding
    Heilige Drei Könige (BW/BY/ST), Fronleichnam (Easter+60, only the six states where it's a
    full state-wide holiday — BW/BY/HE/NW/RP/SL, deliberately excluding Sachsen/Thüringen where
    it's only observed in specific Catholic municipalities, since a per-Bundesland model can't
    represent that), Reformationstag (Oct 31, the nine states that observe it since 2018),
    Allerheiligen (Nov 1, BW/BY/NW/RP/SL), Buß- und Bettag (Sachsen only — the Wednesday
    strictly before Nov 23, unit-tested against both a normal year and the edge case where
    Nov 23 itself falls on a Wednesday), and Internationaler Frauentag (Mar 8, Berlin only per
    the issue's own conservative scoping — Mecklenburg-Vorpommern added it too from 2023 but
    that's deliberately left out rather than guessing beyond what was asked). `Team` gets a new
    nullable `Bundesland` field (migration `TeamBundesland`, generated via a real
    `dotnet ef migrations add` — this session's Docker daemon could reach `mcr.microsoft.com`
    for the SDK image and, with the agent proxy's CA installed into the container's trust store
    plus `--network host`, `api.nuget.org` too) — Team rather than Employee, per the issue's own
    framing ("wherever a team operates"); Employee already carries `TeamId` to key off of. Null
    means nationwide-only, matching every existing Team's behavior unchanged. `TeamsController`
    exposes it on both the list and create DTOs (Teams still have no `PUT`, matching every
    other note about that in this file); `PublicHolidaysController` takes an optional
    `bundesland` query param. The wage-surcharge holiday lookup in `SchedulesController`
    (`GetById` and `CreateAssignment`) now resolves each assignment's own employee's Team's
    Bundesland rather than a single nationwide `HashSet` shared across the whole schedule — a
    schedule mixing employees from different Bundesländer gets the right holiday set per
    employee, not just per date. The Wochenansicht's holiday-dot grid, by contrast, can only
    show one visual state at a time: `ScheduleView.vue`'s `loadHolidays()` now passes a
    Bundesland only when the team filter resolves to exactly one team with one set; with no
    filter (or multiple teams in view) the dots stay nationwide-only — a known, intentionally
    accepted UI limitation, since the wage-calculation correctness above is the more important
    half of this fix. A Bundesland `<select>` was added to `StammdatenView.vue`'s Team create
    form (still create-only — confirmed Teams still have no edit endpoint before assuming so)
    plus a Bundesland column on the Teams table, both using a client-side German label array
    keyed by the enum's ordinal (same pattern as `AbsenceType`'s labels elsewhere in this file,
    since the backend serializes enums as numbers, not strings). 35 new
    `GermanPublicHolidaysTests` cases (one date-appears-in-the-right-states check per new
    holiday type, an absent-in-other-states check per type, the Buß- und Bettag Wednesday-math
    edge case, and the null/omitted-parameter regression check) — 120 tests total now, all
    passing. Verified: `dotnet build`/`dotnet test` clean (0 warnings — one `Dictionary<TKey,
    TValue>`'s `notnull`-constraint nullable-analysis warning on the per-Bundesland holiday
    cache, CS8714, is deliberately suppressed rather than worked around with an artificial
    sentinel type, since `Bundesland?` is a perfectly valid runtime dictionary key), all new
    date/state assignments cross-checked against real calendars (Buß- und Bettag additionally
    checked against two known real-world dates: 2022 where Nov 23 itself falls on a Wednesday,
    confirming the "strictly before" edge case lands a full week earlier rather than same-day;
    2023 as an ordinary case), and `dotnet ef migrations script` confirms the exact expected
    `ALTER TABLE "Teams" ADD "Bundesland" integer;`. `npm run lint`/`npm run build` (`vue-tsc
    -b` + `vite build`) both clean. **Not verified against a live Postgres/API or in an actual
    browser** — per this task's own instructions, no live stack was started this session
    (other agents may have been running concurrently on this host), so the wage-surcharge
    per-employee-Bundesland resolution and the Stammdaten Bundesland `<select>`/Wochenansicht
    holiday-dot behavior are unverified beyond build/test/lint level, same caveat class as
    several other Phase 5 entries in this file.
    Saturday/Sunday day columns ([issue #64](https://github.com/mycaravam-crypto/shifty/issues/64))
    now get a subtle `bg-white/[0.03]` shade on both the header `<th>` and each employee's `<td>`
    — a plain `Date.getDay()` check (`isWeekend`), same `data-date`-driving `Date` objects the
    grid already builds for drag-and-drop, no backend change. Composes alongside the holiday dot
    rather than replacing it (a weekend holiday shows both), and is skipped on drag-over/highlighted
    cells so it never fights the existing blue highlight tint. Frontend-only. Verified via
    `npm run lint`/`npm run build` clean, and — Playwright's browser install worked in this
    session — actually clicked through in real headless Chromium against the dev server with
    `/api/*` mocked at the network layer: the Dienstplan grid for August 2026 (1st a Saturday)
    loads with no console errors and the Sat/Sun columns are visibly shaded darker than the
    weekday columns in both the header and body rows.
    A glass panel above the palette lists every issue from `GET
    /schedules/{id}/validate` (❌ red for Errors, ⚠ amber for Warnings), refetched alongside
    the assignments on every load/move/create — the existing per-employee "Xh / Yh ⚠" bar is
    unchanged (still a client-side glance, not fed by `ValidationResult`) since it already
    covers the same ground `ContractValidator` does for the common case (`ContractValidator`
    itself was updated alongside this — see above — to scale by the Schedule's actual span
    rather than assume 7 days, since it would otherwise flag almost every month-long Schedule
    as over-hours). **Phase 4 "Usability"** (readme.md §22) has started: a "Monat kopieren"
    button (visible once the visible month has assignments; was "Woche kopieren" before the
    week→month switch) copies every assignment to the same day-of-month one month later
    (clamped into shorter months, e.g. the 31st → the 28th/29th/30th), creating that month's
    `Schedule` first if it doesn't exist yet — pure client-side orchestration of the existing
    `/schedules`/`assignments` endpoints, no backend change. Guards against clobbering: aborts
    with an inline error if the target month's `Schedule` already has assignments. A search
    box + team `<select>` (reusing `Employee.TeamId` and `GET /teams`, same as
    `EmployeesView.vue`'s existing pattern) filters the employee rows client-side — covers both
    "Filter" and "Suche" from readme.md's Phase 4 list in one toolbar since they're the same
    filter-the-row-set operation here; a dedicated shift-type/date filter wasn't added since
    the palette + month nav already cover that. **Shortcuts and optimized drag-and-drop**
    (the rest of Phase 4) are now also built: `components/ModalShell.vue` closes on `Escape`
    (one fix, so it covers every modal built on it — `EmployeeDetailModal`,
    `ShiftTypeDetailModal`, `ShiftAssignmentModal` — not a per-modal change). In
    `ScheduleView.vue`, `ArrowLeft`/`ArrowRight` move a month (mirroring the existing
    chevron buttons) and `/` focuses the search box — both are no-ops while an input/select
    is focused (so typing itself, and arrow-key cursor movement inside the search box, isn't
    hijacked) or while the assignment modal is open. The drag-and-drop "optimization" is edge
    auto-scroll for the table's own `overflow-x-auto` wrapper: a month can have 28–31 day
    columns, wider than the viewport, and previously a drag had no way to reach an off-screen
    day except releasing and re-dragging after scrolling manually. Scrolling runs off a
    `setInterval` (16ms) reading the drag's last-known pointer position rather than off
    `pointermove` directly — a pointer parked at the edge stops firing move events, but the
    scroll needs to keep going while it's held there. Verified in a real headless Chromium
    against the live local stack (Docker `api`/`db`, `npm run dev`): logged in, confirmed `/`
    focuses search, `ArrowRight`/`ArrowLeft` navigate months and are correctly inert while
    typing in the search box, dragged a palette chip to the table's right edge and confirmed
    the wrapper's `scrollLeft` kept advancing while held there (not just on movement), dropped
    it on a day that had been off-screen before the auto-scroll (assignment created via a real
    `POST`, confirmed via the API and then deleted again to leave the dev DB clean), and
    confirmed `Escape` closes the resulting `ShiftAssignmentModal`.
  - **PDF export** (new Phase 5 feature, no issue filed) — "PDF exportieren" in
    `ScheduleView.vue`'s header (all employees) and a small printer icon per employee row (that
    employee only) both just call the browser's native `window.print()` rather than a
    PDF-generation dependency — no library added, users save the resulting print dialog as PDF
    themselves (every major browser's print dialog offers "Save as PDF" natively). Originally
    implemented by toggling `print:` Tailwind classes on the same interactive grid — **redesigned
    below** once that stopped fitting well and reading well on paper.
  - **PDF export redesign** (no issue filed, requested directly — "doesn't fit well on one page,
    style it smarter, make it valuable for a member") — the original approach reused the
    interactive Dienstplan grid for print, just hiding non-matching rows/toolbar chrome via
    `print:` classes; three real problems fell out of that once looked at closely rather than
    guessed at: the grid's dark theme (`.glass` panels, `#0b0d13` body, white text) printed
    as-is with no light-mode override, `body`'s own background had no print override at all so it
    bled through print unless the browser's "print background graphics" happened to be off, and a
    single employee's export was still a one-row slice of the same cramped multi-employee table —
    sparse, tiny chip cells, no real value to a member trying to check "when do I work this
    week." Fix was a completely separate, print-only component,
    `views/Schedule/SchedulePrintSheet.vue` (`hidden print:block`, rendered nothing on screen),
    with its own light/ink-friendly CSS sharing nothing from the dark theme — `PlanningGrid.vue`'s
    wrapper became unconditionally `print:hidden` instead of fighting sticky positioning/shadows
    with print overrides (removed now-dead `print:static`/`print:shadow-none` classes and the
    `printEmployeeId`-driven per-row `print:hidden` toggle that came with it, both now redundant
    once the whole grid is hidden), and `style.css` gained a global
    `@media print { html, body { background: #fff !important; ... } }` override so the page starts
    from white paper regardless of the browser's background-graphics setting. Two layouts inside
    the one component, chosen by whether `printEmployeeId` is set:
    - **Single employee** (the actual "valuable for a member" ask): a plain day-by-day list —
      full weekday name, full date (with a "Feiertag" tag), the shift(s) that day as
      `Name · Start–End`, and net hours — always all 7 days of the displayed week, so a day off
      shows as plainly as a worked one ("Frei", or "Abwesend" when `isAbsentOn` — issue #17's
      Absence data — covers it). A summary footer below: hours in the printed period (summed from
      exactly the displayed days, a new `periodNetHours` local to this component — distinct from
      the existing `netHoursFor`/`targetHoursFor`/`carriedOverFor` it also shows, which (matching
      the interactive row they're read from, unchanged) are the whole month's Ist/Soll/Übertrag
      regardless of which week is being printed, labeled "(Monat)" so the distinction is explicit
      rather than silently conflating the two).
    - **Whole team**: a compact, still-light table — same 7-column shape as the interactive grid,
      just print-styled (thin borders, 8.5–9.5pt text, a "Feiertag" tag instead of the on-screen
      amber dot, weekend columns lightly shaded) so it reliably fits the week view's 7 columns on
      one landscape page; a team large enough to need more rows than one page holds paginates
      naturally (`break-inside: avoid` per employee row, the browser's native `<thead>` repeat on
      each subsequent page) rather than being forced onto one page at the cost of legibility.
    Both layouts share a header (schedule name, period, a status badge reusing
    `PlanningToolbar.vue`'s own Entwurf/Veröffentlicht/Archiviert labels, a generated-at
    timestamp) and a footer. `PlanningToolbar.vue`'s own on-screen header row (the `h1`, month
    label, status badge — previously not `print:hidden` at all, so it doubled up against the new
    sheet's own header) and `App.vue`'s bottom-right version tag are now both `print:hidden` too.
    Verified with a scratch Playwright script (this session's Chromium install worked fine, no
    repeat of the install gaps noted elsewhere in this file) against the real dev server with
    `/api/*` mocked: both the single-employee and whole-team print layouts render correctly under
    print media emulation (light background, correct day/shift/hours content, holiday tag, status
    badge) with zero console errors, `page.pdf()` confirms both render as a single landscape page
    (792×612pt `MediaBox`) for realistic data, and a stress test (20 employees, some with two
    shifts on one day) confirmed the team table paginates cleanly rather than overflowing or
    clipping. `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`) both clean.
  - `views/Dashboard/DashboardView.vue` (issues #30/#31, frontend-only — the backend read model
    from issue #29 needed no changes) — new `/dashboard` route, reachable via a new "Übersicht"
    nav entry (placed first, as the landing overview). One `GET /dashboard` fetch per
    filter/period change (native `<input type="date">` × 2 + Team/ShiftType `<select>`s, no new
    filter-option endpoints needed), no client-side KPI computation — every number rendered is
    read straight off the backend DTO. Six KPI cards (Besetzung/Auslastung/Lohnkosten/Planung/
    Offene Probleme/Überstunden), a Besetzungsgrad coverage list and a Planungsstatus panel
    (both `.glass rounded-xl`, matching `ScheduleView.vue`'s panel style), a Pain Points panel
    reusing that same file's ❌/⚠ row pattern, and — issue #31 — a capped (top 8),
    severity-sorted "Handlungsbedarf" action feed built from the same already-fetched
    `painPoints[]`, one sub-issue on top of the other's data with no second backend call.
    `PainPointDto` carries no per-issue date, only `ScheduleId`/`ScheduleName`, so the feed
    sorts by severity only (ties keep the backend's own order) — noted inline rather than
    adding a backend field for it. Each pain-point/affected-schedule row links back into
    `ScheduleView` via a new `?scheduleId=` query param — `ScheduleView.vue`'s existing `load()`
    now looks it up against the `schedules` list it already fetches and jumps `anchorDate` to
    that schedule's month (then strips the query param via `router.replace`), rather than
    adding a second lookup endpoint. Verified end-to-end in a real headless Chromium against
    the local stack (Docker `db`/`api` + `npm run dev`): `vue-tsc -b`/`vite build` clean, the
    empty-state dashboard for the current week loads with no console errors, then a real
    break-minutes-violation assignment was posted via the API to exercise a non-empty state —
    the Pain Points panel, Planungsstatus conflict count, and Handlungsbedarf feed all rendered
    the live issue, and clicking "Öffnen" navigated to Dienstplan and landed on the correct
    month (August 2026) for the affected schedule. Test assignment deleted again afterward to
    leave the dev DB clean.
  - `components/AppShell.vue` — sidebar nav (Übersicht/Dienstplan/Mitarbeiter/Stammdaten/
    Einstellungen) + user identity + logout, applying CLAUDE.md's "Visual design" tokens (dark
    glass, Inter, blue→indigo accent) — a functional cut of
    [issue #5](https://github.com/mycaravam-crypto/shifty/issues/5), not the full pm-tool2/
    vanspace3d component-level parity pass.
  - **German in-app user help** (no issue filed — requested directly ahead of a stakeholder demo,
    since several features aren't self-explanatory to someone testing the app for the first
    time) — a new `components/HelpModal.vue` (built on the existing `ModalShell` pattern) shows
    non-technical German explanations grouped into topics (Allgemein incl. the Entwurf/
    Veröffentlicht/Archiviert lifecycle and every validation rule in plain language, Übersicht,
    Dienstplan-Monatsübersicht, Dienstplan-Wochenansicht, Mitarbeiter, Stammdaten, Einstellungen),
    content sourced from a new `data/helpTopics.ts` kept separate from the component so it can
    grow independently. `AppShell.vue` gets a global "Hilfe" entry point reachable from every
    page — a sidebar button (desktop) and a "?" icon button in the mobile top bar — rather than
    a per-view button, since the same modal serves every view; opening it auto-selects the topic
    matching the page it was opened from (`topicIdForRoute`, matched against the current route
    name) via a topic list on the left, so a stakeholder testing e.g. the Wochenansicht doesn't
    have to hunt for the relevant section. Deliberately separate from the Dienstplan's
    pre-existing "Tastenkürzel" panel (issue #42, still its own `HelpCircle` button in
    `PlanningToolbar.vue`) — that one lists keyboard shortcuts for the week editor specifically,
    this one explains what the features across the whole app actually do and mean. Verified via
    `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`, both clean) and a scratch
    Playwright script driving the real dev server with `/api/*` mocked at the network layer (same
    technique this file's other frontend-only sessions used): logged in, opened Hilfe from the
    sidebar on the Dienstplan month-overview page and confirmed it auto-selected "Dienstplan —
    Monatsübersicht" (not the first topic in the list), switched to "Mitarbeiter" and confirmed
    its content rendered, and confirmed `Escape` closes it (the same `ModalShell` keyboard
    handling every other modal in this app already gets) — no console errors beyond the
    pre-existing benign 401 `stores/auth.ts`'s silent-refresh-on-boot already produces elsewhere
    in this file.
  - `views/Settings/SettingsView.vue` ([issue #43](https://github.com/mycaravam-crypto/shifty/issues/43))
    — no longer just the account-info placeholder: a first real, scoped-down cut per the
    issue's own "pick what's actually useful" framing. Only one setting landed — a default
    team filter for the Dienstplan, picked from `GET /teams` in a new `stores/settings.ts`
    Pinia store, persisted to `localStorage` (there's no backend concept of per-user settings
    to persist it server-side, and none of Phase 5 needed one badly enough to add it here).
    The other two candidates the issue named were both dead ends right now: notification
    preferences need something non-transient to configure first (the toast system, issue #36,
    is still purely live/session-only — no digest concept exists anywhere; issue #59, below,
    later builds that "something non-transient" client-side and lands the setting), and a
    light/dark toggle is explicitly out of scope per this file's own "Visual design" section
    (dark-only by design). `ScheduleView.vue`'s `load()` now applies the stored default as the initial
    `teamFilter` — but only when the URL has no `?team=` of its own, so issue #41's existing
    URL-query-string filter persistence (a bookmarked/shared link, or the dashboard's
    `?scheduleId=` deep link) always wins over the user's own default; the two coexist rather
    than one replacing the other. Verified via `vue-tsc -b`/`vite build` clean, and — Docker
    wasn't reachable at all this session, so no live backend/Postgres existed to hit — a
    scratch Playwright script drove the real dev server with `/api/*` mocked at the network
    layer (same technique issue #19's session used for the same reason): the Settings select
    renders the mocked teams, picking one persists to `localStorage` and shows a toast, a fresh
    Dienstplan load with no `?team=` in the URL picks up the stored default (URL gains
    `?team=`), an explicit `?team=` in the URL is left untouched (overrides the default), and
    resetting to "Alle Teams" clears `localStorage` and a subsequent fresh load carries no team
    param — no console/page errors throughout.
  - **Notification preferences** ([issue #59](https://github.com/mycaravam-crypto/shifty/issues/59))
    — unblocks the "notification preferences" candidate `SettingsView` (issue #43) deferred
    above, by first implementing the issue's own suggested concept: a client-side "new since
    last visit" digest of the Dashboard's existing Pain Points feed (issue #31), not an
    email/push digest — that would need a mail-sending integration this codebase has nothing
    like today (no SMTP/mail-provider client anywhere in `src/`), so it's explicitly out of
    scope here, same as this file's other "not this yet" calls (e.g. per-Bundesland holidays
    under issue #15). Entirely frontend-only, no backend/DB change and no persisted
    notification log, per the issue's own framing. `stores/settings.ts` gains
    `notificationsEnabled` (bool, default on) plus `lastSeenAt`/`seenPainPointKeys`
    (`markDashboardSeen(keys)` action), all `localStorage`-persisted like the existing
    default-team-filter setting. `PainPointDto` carries no per-issue timestamp (same
    limitation `DashboardView.vue`'s `actionFeed` sort already documents for issue #31), so
    there's no real "since `<lastSeenAt>`" check possible — `DashboardView.vue`'s new
    `painPointKey()` approximates an issue's identity instead (`type` + `scheduleId` +
    `employeeId` + `message`), and "new" means "that identity wasn't in the previous visit's
    snapshot", not "created after a real timestamp" (documented inline in
    `DashboardView.vue`, in the same spirit as `WageCalculator`'s `ponytail:` comment for its
    own night-hours approximation — a resolved-then-recreated identical issue won't re-flag as
    new, for instance). The very first-ever Dashboard visit (`lastSeenAt` still null) is
    special-cased to show no badges rather than flagging every pre-existing issue as new. The
    snapshot updates on every `load()` (including a filter change), so "new" is scoped to
    "since the last time this data was fetched", not literally "since the user last had the
    tab open" — a coarser but simpler rule, also documented inline. Pain Points panel rows and
    the Handlungsbedarf feed both get a small blue "Neu" badge; `SettingsView.vue` gets a
    second panel with a "Benachrichtigungen für neue Probleme" checkbox wired to
    `notificationsEnabled` via the same toast-confirmation pattern the default-team-filter
    select already uses, with inline copy stating plainly that this is the client-side
    highlighting described above, not a real digest/email. Verified via `npm run lint`
    (0 errors) and `npm run build` (`vue-tsc -b` + `vite build`, clean); this session's
    Playwright browser install worked (no repeat of the `onExit is not a function` gap noted
    elsewhere in this file) — a scratch script drove the real dev server with `/api/*` mocked
    (same technique issue #43's session used): a first Dashboard visit with two mocked Pain
    Points shows zero "Neu" badges, a second visit with a third Pain Point added shows exactly
    two badges (Pain Points panel + Handlungsbedarf feed) for that one issue, a third visit
    with the same data again shows zero new badges, and the Settings checkbox toggles,
    persists to `localStorage`, and shows the save toast — no console/page errors throughout.
  - **Contact info + Arbeitszeitpräferenzen / shift suggestions** (backend above, no issue
    filed) — `EmployeeDetailModal.vue` gets a "Telefon" input next to the existing E-Mail one
    (`EmployeesView.vue`'s create form too), and a new "Präferenzen" section below "Mögliche
    Schichten": one chip row per ShiftType and one per Wochentag, each chip a 3-state
    click-to-cycle toggle (neutral → 👍 bevorzugt → 👎 vermeiden → neutral again, emerald/rose/
    neutral styling) rather than a `<select>` — matches the app's existing chip aesthetic
    (palette chips, eligibility chips) more than the form-select pattern Absence/Contract use.
    One shared "Speichern" button PUTs both preference endpoints in parallel. In
    `ScheduleView.vue`, each palette ShiftType chip gets a small `Sparkles` icon button
    ("Vorschlagen") that opens the new `ShiftSuggestionModal.vue`: a date picker (defaulting to
    and clamped within the visible month) plus the ranked suggestion list from
    `GET /schedules/{id}/suggestions`, each row showing a ✓/✗ eligibility icon, the score, and
    every reason with a 👍/👎 icon (ineligible rows stay visible and clickable — same
    flag-don't-block philosophy `ScheduleValidator`'s Errors already use elsewhere in this
    view — just styled rose/dimmed). Clicking "Zuweisen" `POST`s the assignment (same payload
    shape `performDrop`'s ShiftType-drop branch already sends) and re-fetches the suggestion
    list in place, so assigning one employee immediately re-scores the rest (e.g. the
    just-assigned employee now shows the same-day/rest-time reasons for a second slot) without
    closing the modal — a manager filling several open shifts doesn't have to reopen it each
    time. The `@pointerdown.stop`/`@click.stop` on that icon button keep it from being swallowed
    by the chip's own drag-start handler. Verified end-to-end in real headless Chromium against
    the local stack this session actually had running (Docker daemon + `dockerd`, the local
    `postgresql-16` install, the API run via `dotnet run` in the SDK container, `npm run dev`) —
    not the usual "not clicked through, no Docker" caveat seen elsewhere in this file: logged
    in, opened Anna Schmidt, changed and saved the phone number (toast confirmed, modal closes
    on Stammdaten-save same as before — pre-existing behavior, not new), reopened the modal and
    cycled/saved a ShiftType preference and a Wochentag preference, reopened a third time and
    confirmed both persisted (phone value intact, the cycled chip still emerald). On
    Dienstplan, clicked the Sparkles icon on a ShiftType chip, confirmed the modal opened with
    the right title/date, saw the preferred-ShiftType employee ranked with the correct score and
    reason text, clicked "Zuweisen", confirmed the success toast and that the suggestion list
    live-updated to show the same employee now ineligible for a second same-day slot (rest-time
    + already-assigned reasons) — no console/page errors throughout, aside from the pre-existing
    benign 401 every page load already produces from `stores/auth.ts`'s silent-refresh-on-boot
    attempt when no session cookie exists yet.
  - Verified end-to-end in a real headless browser against the local stack below: login
    success/failure, employee list load, create, 409-conflict surfaced in the UI, logout,
    Dienstplan empty-state schedule creation, drag-to-place, drag-to-move, hour-bar update,
    modal edit, and delete. Re-verified after the validation panel landed: an assignment
    violating `BreakMinutesValidator` renders the ❌ banner live in the browser. "Woche
    kopieren" is only verified against the real API directly (curl, mirroring the exact
    request sequence the button makes) — no browser tooling was available in that session, so
    it hasn't been clicked in an actual browser yet. Same for the search/team-filter toolbar:
    confirmed `GET /teams` returns 200 and `Employee` already carries `teamId` matching the
    new frontend types, and the dev server boots with no console/runtime errors, but not
    interactively exercised in a browser (no local Team data exists yet to click through
    either). The week→month switch (creation, nav, "Monat kopieren", the scaled hour target,
    and the matching `ContractValidator` fix) is verified the same indirect way — `vue-tsc -b`
    clean, the backend rebuilt and `dotnet build` clean, and the exact request sequence each
    button makes round-tripped against a real local Postgres via curl (including a
    31-assignment month that correctly triggers `ContractHoursExceeded` at the scaled monthly
    limit, where the old unscaled check would've false-flagged nearly every month). Playwright's
    browser install is broken in this environment (`TypeError: onExit is not a function`), so
    none of this has actually been clicked through in a browser yet. The hourly-wage-rate UI
    (issue #14 — Contract form's `€/Std` field, the per-employee/schedule-wide "Lohnkosten"
    readouts) is verified the same indirect way as the week→month switch: `vue-tsc -b`/
    `vite build` clean, `dotnet build` clean — but not round-tripped against a real Postgres
    (this session's Docker daemon could reach `mcr.microsoft.com` but Docker Hub pulls were
    blocked by the sandbox's egress policy, so no local Postgres was available at all this
    time, not even via curl) and not clicked through in a browser. The touch/mobile
    drag-and-drop rework (issue #19) **is** verified in a real headless Chromium (this session's
    Docker daemon wasn't reachable at all — not even for a container to build against, so no
    live backend/Postgres existed to hit): a scratch Playwright script drove the actual dev
    server with the `/api/*` calls mocked at the network layer, using CDP
    `Input.dispatchTouchEvent` for genuine touch-sourced Pointer Events (not just JS-dispatched
    synthetic ones) — palette-chip-to-cell (create), assignment-chip-to-different-cell (move),
    and a stationary tap (opens the edit modal) all confirmed on a touch-capable context, plus
    the pre-existing mouse-drag path re-confirmed unbroken on a mouse-only context. That pass
    caught a real bug, not a test artifact: a touch tap that opens `ShiftAssignmentModal` is
    followed by the browser's synthetic compatibility `click` at the same coordinates, which
    landed on the freshly-mounted `ModalShell` backdrop and closed it again immediately via
    `@click.self` — fixed in `ModalShell.vue` (see above) and re-verified, including that
    mouse click-to-open and click-outside-to-close still both work.
  - **UX-polish batch** (issues #36/#37/#38/#39/#40/#41/#42) — a backlog filed but not yet
    built: `stores/toast.ts` + `components/ToastContainer.vue` (mounted once in `App.vue`) is a
    small global success/error toast system, wired into every create/update/delete flow across
    Employees, Stammdaten, Contract/Absence CRUD, and Schedule assignment CRUD (drag-drop
    create/move, the assignment modal, month-copy) — closes #36. `components/ConfirmDialog.vue`,
    built on the existing `ModalShell` pattern, replaces all four native `confirm()` dialogs
    (employee/contract/absence/shift-assignment delete) — closes #37. `ScheduleView.vue`,
    `EmployeesView.vue`, `StammdatenView.vue`, and `DashboardView.vue`'s loading states swap the
    old plain "Lädt…" text for `animate-pulse` skeleton blocks shaped like the eventual content
    — closes #38. `ScheduleView.vue`'s search/team filter now round-trips through the route
    query string (`?q=&team=`), surviving navigation away and back, coexisting with the existing
    `?scheduleId=` dashboard deep link — closes #41. A "?" toolbar button (and `?` keyboard
    shortcut) opens a small `ModalShell` listing the Dienstplan's keyboard shortcuts, which
    previously had no in-UI hint beyond the search box's placeholder text — closes #42.
    Validation panel issues are now clickable when they carry an `employeeId`/
    `shiftAssignmentId`: clicking scrolls to and briefly highlights the relevant employee row or
    day cell, reusing the existing drag-over highlight style — closes #39. `EmployeesView.vue`
    and `StammdatenView.vue`'s tables get a stacked-card layout below the `md` breakpoint
    (matching `ScheduleView.vue`'s existing mobile-first treatment) instead of an unscrollable
    overflowing table, plus responsive form grids (the Contract form's tightest 3-column grid
    also collapses to 2 columns on narrow viewports) — closes #40. Verified via `npm run lint`
    (0 errors) and `npm run build` (`vue-tsc -b` + `vite build`, clean) — not clicked through in
    an actual browser (same Playwright-install gap noted elsewhere in this file). Issue #43 (a
    real `SettingsView`) is the one issue from this batch left open.
  - **Dashboard scope restore, frontend** (issue #56, backend above) — `DashboardView.vue`'s
    Lohnkosten KPI card gained a small stacked-bar + legend for the four cost segments (Regulär/
    Nachtzuschlag/Sonntagszuschlag/Feiertagszuschlag, only non-zero segments shown, widths as
    shares of the total so the bar always fills regardless of the absolute cost), and a new
    "Auslastung nach Mitarbeiter" table panel (Soll/Ist/Auslastung/Überstunden per employee) sits
    below the existing Besetzungsgrad/Planungsstatus panels — both plain and matching the app's
    existing `.glass rounded-xl` panel style, no new components, no over-engineering (no sorting,
    no drill-down, per the issue's own "keep it simple" framing). Verified via `npm run lint`/
    `npm run build` clean, and — unlike several earlier frontend-only sessions in this file, no
    Playwright-install gap this time — actually clicked through in a real headless Chromium:
    logged in against a `/api/*`-mocked dev server, navigated to Übersicht client-side (not
    `page.goto`, since the access token is memory-only and a full page load would drop it), and
    confirmed both the cost-breakdown bar (all four labeled segments, correct proportions) and
    the per-employee utilization table (correct Soll/Ist/Auslastung/Überstunden figures for two
    mocked employees) render with no console/page errors.
- **Reject a refresh token used as a Bearer access token** (issue #71) — a genuine security gap
    from a fresh batch of 25 issues an external code review filed against the whole codebase
    (issues #55–#82): access and refresh JWTs (`JwtTokenFactory`) are both self-contained tokens
    differing only by a `token_use` claim, and the JWT bearer scheme in `Program.cs` validated
    signature/issuer/audience/lifetime but never checked that claim — so a refresh token, valid
    for 7 days vs. the access token's 15 minutes, worked as a Bearer token against every
    protected endpoint if obtained by an attacker. Fixed with an `OnTokenValidated` handler on
    the bearer scheme's `JwtBearerEvents` that fails authentication unless `token_use == access`
    — matches the issue's own suggested approach without needing a schema change (no separate
    `aud` values). No test added to `ShiftPlanner.Tests` — that project is pure Domain/
    Application unit tests over POCOs with no ASP.NET Core hosting/HTTP layer at all (adding one
    is exactly issue #75's "integration test coverage" ask, not a one-off addition here).
    Verified end-to-end instead, the same way this file's earlier auth work was: `dotnet build`/
    `dotnet test` clean (85 tests, unaffected), then a real local Postgres (this machine's
    `postgresql-16` install) + the API run via `dotnet run` in the SDK container — logged in via
    `POST /v1/auth/login`, confirmed the access token still returns `200` from `GET /employees`,
    confirmed the refresh-cookie token used as `Authorization: Bearer` on that same endpoint now
    returns `401` (previously `200`), and confirmed `POST /v1/auth/refresh` (which reads the
    refresh token from its httpOnly cookie, not as a Bearer header) still works normally.
- **Dienstplan grid: sticky employee column and sticky date header** (issue #76, frontend-only)
    — `ScheduleView.vue`'s month grid previously had no sticky positioning at all, so scrolling
    right past a month's ~28–31 day columns lost the employee-name column, and scrolling down
    past a long employee roster lost the date header. `sticky left-0` on the employee-name
    `<th>`/`<td>` cells, `sticky top-0` on the header `<tr>`, and both (`sticky left-0` inside
    the already-`sticky top-0` row) on the corner cell — each with its own opaque `#11141c`
    background (else the underlying cells show through, since sticky cells paint over whatever
    scrolls beneath them) and a subtle drop shadow on the pinned edges. The employee-column cell
    also keeps the existing row-highlight tint (`highlightKey === e.id`, issue #39's click-to-
    scroll) via an inline `:style` background swap rather than a second Tailwind `bg-*` class,
    since two classes both setting `background-color` race on cascade order rather than actually
    layering. Getting this working exposed (and required fixing) two real CSS bugs the sticky
    positioning would otherwise silently no-op against, neither previously visible because
    nothing in the app used `position: sticky` before this:
    - The grid's `overflow-x-auto` wrapper looked horizontal-only, but CSS's own overflow rules
      force `overflow-y` to compute as `auto` too whenever the two axes disagree on
      visible-vs-not (there's no way to specify one axis as `auto` and the other `visible` and
      have the browser respect it) — so the wrapper was already an unconditional scroll
      container on *both* axes, just one that (with no height constraint) never actually
      needed to scroll internally, since it grew to fit its content and the whole page scrolled
      past it instead. `position: sticky` binds to the *nearest* such container regardless of
      whether that container ever actually scrolls — so the header/column were binding to this
      always-static wrapper and just riding along with the page scroll, never appearing to
      stick. Fix: given the ~30-employee-row grids this is meant for, embrace a bounded,
      genuinely-scrolling panel instead of fighting the CSS rule — `max-h-[70vh]` +
      `overflow-auto` (both axes explicitly, matching what the browser was already forcing) on
      the wrapper, so it becomes the real 2D scrollport the sticky cells correctly bind to
      (`print:max-h-none` alongside the pre-existing `print:overflow-visible` keeps printing
      unclipped). A short employee list just never grows tall enough to trigger the internal
      scrollbar, same visual result as before.
    - Confirming the above also surfaced that `AppShell.vue`'s `<main class="overflow-y-auto">`
      has been dead CSS since it was written: `<div class="flex min-h-screen">`'s `min-h-screen`
      (a floor, not a cap) lets the flex row grow past 100vh to fit tall content, so `<main>`
      (a `flex-1` child) never ends up shorter than its own content and its `overflow-y-auto`
      never actually clips anything — confirmed empirically (`main.scrollHeight ===
      main.clientHeight` even with far more content than the viewport) rather than just reasoned
      from the CSS. The page has always scrolled at the document/`<body>` level, on every view,
      not inside `<main>` — harmless before now since nothing needed a real scroll boundary to
      bind sticky positioning to, but left as-is here (not touched) since the Dienstplan fix
      above no longer depends on it and changing shared shell behavior for every other view is
      outside this issue's scope.
    Verified with a scratch Playwright script (same technique prior sessions used for this app
    when no live backend was available) driving the real dev server with `/api/*` mocked at the
    network layer and a synthetic 20-employee/31-day dataset sized to force both scroll axes:
    screenshots confirm the header row and employee column both stay visually pinned through
    independent horizontal-only, vertical-only, and combined scrolling, with the corner cell
    correctly layered above both (z-index), and a separate empty-state load produced no console
    errors or warnings. `npm run lint` (0 errors) and `npm run build` (`vue-tsc -b` + `vite
    build`) both clean.
- **Redesign the Dienstplan validation panel as a grouped summary** (issue #78, frontend-only,
    `ScheduleValidator`'s output shape untouched) — the panel used to render every
    error/warning as one flat list of `<p>` rows, which didn't scale past a handful of issues.
    Now: a compact header ("● 4 Fehler ▲ 3 Warnungen", per the issue's own example) followed by
    one collapsible row per rule *type* (`ValidationIssue.type`, e.g. `ContractHoursExceeded`,
    `InsufficientRest`, `Understaffed`), each showing a German label + count and expanding to the
    individual messages underneath — still clickable per issue #39's existing click-to-scroll
    (that handler, `focusIssue`, was untouched, just relocated into the new nested template).
    Groups sort errors-before-warnings then by size. `ISSUE_TYPE_LABELS` is a small hardcoded
    map from the 9 `type` strings the 7 backend validators actually emit (grepped from
    `Application/Validation/*.cs` rather than guessed) to German labels — falls back to the raw
    type string for anything unmapped, so a future validator doesn't silently disappear from the
    panel. Verified with a scratch Playwright script (mocked `/api/*`, a hand-built
    `ValidationResult` covering 5 of the 9 rule types across both severities): screenshots
    confirm the header counts, the five grouped rows with correct counts/labels, and that
    expanding two of them reveals the right individual messages with the chevron rotated — no
    console errors. `npm run lint` (0 errors) and `npm run build` clean.
- **Make "Monat kopieren" an atomic, transactional backend operation** (issue #82) —
    previously `ScheduleView.vue` created each copied assignment via its own
    `POST /schedules/{id}/assignments` call in a per-assignment loop; a failure partway through
    a ~30-assignment month left a partial copy behind with no rollback. New
    `POST /api/schedules/{id}/copy` (`SchedulesController`, `ManagerWrite`) computes the whole
    change set — the target `Schedule` (created if it doesn't exist yet) plus every copied
    `ShiftAssignment` — and applies it in one `SaveChangesAsync` call, which EF Core already
    wraps in a single DB transaction; no explicit `BeginTransactionAsync` needed since it's one
    `SaveChanges` call, not several. Returns `409 Conflict` (not partially applying anything) if
    the target month already has assignments, matching the frontend's existing abort-with-message
    behavior exactly. The day-of-month clamping logic (31st → 28th/29th/30th in a shorter target
    month) moved server-side unchanged from the old frontend loop. `ScheduleView.vue`'s
    `onCopyMonth` now makes one API call instead of N+1, and only pushes the returned `target`
    Schedule into local state when it wasn't already known (avoids a duplicate list entry when
    copying into an existing empty month). Also copies the new `BreakStartTime` field (issue #58,
    merged mid-session — this work rebased onto it, since the copy endpoint otherwise would've
    silently dropped it on every copied assignment). Verified against a real local Postgres
    (this machine's `postgresql-16` install): `dotnet build`/`dotnet test` clean (97 tests,
    unaffected), `npm run lint`/`npm run build` clean, then curl round-tripped the full scenario
    — a two-assignment August schedule (one on the 3rd, one on the 31st) copied into September
    (30 days) correctly landed on the 3rd and the 30th (clamped) with `copiedCount: 2`; retrying
    the same copy correctly returned `409` with the target's assignment count unchanged at 2
    (confirming the conflict check runs before any writes, not a partial-then-rollback); copying
    from a schedule with zero assignments still atomically creates the (empty) target; and
    401/404 on unauthenticated/nonexistent-source requests.
- **Enforce Schedule lifecycle server-side** (issue #68, backend-only) — flagged by the same
    external code review as "the most impactful integrity gap" in the app: nothing previously
    stopped assignments from being created/moved/deleted on a `Published`/`Archived` Schedule,
    and no endpoint checked that an assignment's `Date` actually falls within its owning
    Schedule's `StartDate..EndDate`. `Schedule` gains `PublishedAt`/`PublishedBy` (migration
    `SchedulePublishInfo`) and two new gated transitions, both `SchedulesController`, both
    `ManagerWrite`: `POST /schedules/{id}/publish` (Draft → Published — 409 if not currently
    Draft; otherwise re-runs the exact same `ValidateScheduleAsync` helper `/validate` already
    exposes and 409s with the full `ValidationResult` body if it has any blocking Errors, so a
    manager can't freeze a schedule that's still legally/operationally broken; success sets
    `PublishedAt`/`PublishedBy` — no explicit AuditLog call needed, `ApplicationDbContext`'s
    existing change-tracker walk already audits every `Schedule` field change) and
    `POST /schedules/{id}/archive` (Published → Archived — 409 otherwise; no re-validation,
    since archiving just marks a period as over, not a quality gate). `PUT /schedules/{id}` no
    longer accepts a `Status` field at all (a Schedule only ever transitions through the two
    endpoints above) and now 409s on any edit once the Schedule isn't Draft, since a Published
    schedule's span is exactly what its own `/publish` check was already run against. Every
    assignment-mutating endpoint (`CreateAssignment`, `UpdateAssignment`, `DeleteAssignment`,
    `AutoFillCommit`) now loads the owning Schedule and 409s unless it's Draft; `CreateAssignment`/
    `UpdateAssignment` also 400 when the assignment's `Date` falls outside the Schedule's own
    range (`AutoFillCommit` already had this date check from issue #63, just needed the Draft
    guard added alongside it). `CopyMonth` (issue #82) gained the same Draft guard on its
    *target* schedule, on top of the pre-existing "target already has assignments" check.
    Deliberately left out of scope, per the review's own suggested approach listing it
    separately: optimistic concurrency control (a `Version`/`xmin` check) for two managers
    editing the same schedule at once — a real gap, but one that would need coordinated
    frontend changes (every mutation would need to carry and check a version token) that
    nothing in the frontend does today; flagged here rather than folded in half-built. No
    frontend change in this session either — surfacing Publish/Archive as UI actions (a visible
    lifecycle state, a disabled-with-reason "Veröffentlichen" button, a read-only grid once
    Published) is issue #79, which explicitly depends on this one and was left for it rather
    than duplicating that scope here. No `ShiftPlanner.Tests` addition — same reasoning as
    issue #71's token_use fix: that project is pure Domain/Application unit tests over POCOs,
    no ASP.NET Core hosting, so controller-level 409/400 behavior isn't unit-testable there
    (that gap is issue #75's own ask). Verified end-to-end instead, against a real local
    Postgres (this session got both a working Docker daemon — `dockerd` started cleanly and
    could pull `mcr.microsoft.com/dotnet/sdk:10.0` — and this machine's local `postgresql-16`
    install running side by side): `dotnet build`/`dotnet test` clean (97/97, unaffected),
    `dotnet ef migrations script` confirms the exact expected
    `ALTER TABLE "Schedules" ADD "PublishedAt" timestamp with time zone; ADD "PublishedBy"
    text;`, `npm run lint`/`npm run build` clean (no frontend code touched, checked anyway).
    Then curl round-tripped the full lifecycle end-to-end: created a schedule, added an
    in-range assignment (201) and confirmed an out-of-range one 400s; published it (200,
    `PublishedAt`/`PublishedBy` set, confirmed in the `AuditLogs` table as an auto-captured
    `Schedule` Update row) and confirmed create/update/delete/auto-fill-commit on it now all
    409, `PUT` on it 409s, and re-publishing it 409s; archived it (200) and confirmed
    re-archiving and publishing-an-archived-schedule both 409; confirmed a genuine blocking
    Error (a break-minutes violation) correctly 409s `/publish` with the violating
    `ValidationIssue` in the body; confirmed `/copy` 409s against a Published target; and
    401/404 on unauthenticated/nonexistent-schedule requests. Test data deleted again
    afterward to leave the dev DB clean.
- **Make Schedule publish a primary, lifecycle-aware action in the UI** (issue #79,
    frontend-only — the backend from issue #68 above needed no changes) — `ScheduleView.vue`
    previously treated `Schedule.Status` as an incidental field never even sent to the API
    (issue #68 removed it from `PUT` entirely); this surfaces the Draft/Published/Archived
    lifecycle directly rather than relying on the backend's 409s to be the only thing stopping
    a manager from trying to edit a frozen schedule. A status badge (Entwurf/Veröffentlicht/
    Archiviert, colored slate/emerald/violet, `title` showing the `publishedAt`/`publishedBy`
    once set) sits next to the month label. A "Veröffentlichen" button (`POST
    /schedules/{id}/publish`) appears while Draft, disabled with an inline `title` reason
    ("N Fehler müssen zuerst behoben werden") whenever the already-fetched `/validate` result
    has blocking Errors — mirrors the backend's own gate exactly rather than guessing at it
    independently, and still handles a 409 from a race (e.g. another manager's concurrent edit)
    by refetching `/validate` and toasting rather than trusting the disabled state alone. An
    "Archivieren" button (`POST /schedules/{id}/archive`, gated behind the existing
    `ConfirmDialog` component per issue #37's pattern rather than a native `confirm()`) appears
    once Published. The grid itself becomes read-only once the Schedule isn't Draft: the
    ShiftType palette chips stay visible as a color legend but lose their drag-to-create
    (`onChipPointerDown` only attaches `v-if`-style when `isDraft`) and their "Vorschlagen"
    Sparkles button, "Automatisch füllen" is hidden, and clicking an existing assignment chip
    swaps from the drag-detecting pointer handler to a plain `@click` that opens
    `ShiftAssignmentModal` in a new `readonly` mode (inputs `disabled`, Save/Delete buttons
    hidden, title reads "Schicht ansehen" instead of "Schicht bearbeiten", with an inline note
    explaining why). "Monat kopieren" is deliberately left available regardless of the *current*
    schedule's status — issue #82's `/copy` endpoint only requires the *target* month to be
    Draft-or-nonexistent, not the source, so copying out of a Published month into a fresh Draft
    next month is still a legitimate action. Verified via `npm run lint` (0 errors) and
    `npm run build` (`vue-tsc -b` + `vite build`, clean), and — this session's sandbox had no
    live backend, so `playwright` was installed transiently (`npm install --no-save`, not added
    to `package.json`) and pointed at this environment's pre-installed Chromium binary directly
    — actually clicked through in real headless Chromium against the dev server with `/api/*`
    mocked at the network layer: a Draft schedule's "Veröffentlichen" button renders disabled
    while a mocked blocking Error exists and becomes enabled once it's cleared; clicking it
    flips the badge to "Veröffentlicht" and hides "Automatisch füllen"/the Sparkles button;
    clicking an assignment chip opens the modal titled "Schicht ansehen" with no Save/Delete
    buttons visible; and confirming "Archivieren" flips the badge to "Archiviert" — no console
    errors beyond the pre-existing benign 401 `stores/auth.ts`'s silent-refresh-on-boot already
    produces elsewhere in this file. **Superseded by the entry directly below** — the grid is no
    longer read-only once Published, only once Archived.
- **Model staffing demand independently of assignments** ([issue #69](https://github.com/mycaravam-crypto/shifty/issues/69))
    — `ShiftType.MinStaffing`/`MaxStaffing` and `StaffingValidator` only ever grouped *existing*
    `ShiftAssignment` rows, so a `(ShiftType, Date)` slot nobody scheduled anyone for produced no
    signal at all — a fully unstaffed day was invisible to both the validator and the dashboard's
    coverage numbers. New Domain entity `StaffingRequirement`
    (`Domain/Scheduling/StaffingRequirement.cs`: `TeamId` nullable-for-all-teams, `ShiftTypeId`,
    `DayOfWeek`, `MinimumStaffing`) models this as a **weekly pattern**, not per-date rows, so a
    recurring need ("always ≥2 on Frühschicht on Mondays") doesn't need years of seeded dates.
    `StaffingRequirementsController` (GET/GET-by-id/POST/PUT/DELETE, `AdminWrite` — Stammdaten/
    planning-configuration, like Team/ShiftType). `StaffingValidator.ValidateRequirements` walks
    the schedule's date range × every matching active requirement (rather than only grouping
    assignments that already exist) and flags `Understaffed` (same Warning severity as the
    pre-existing group-based check, which is left untouched/additive) including the previously-
    invisible zero-assignment case — wired into `ScheduleValidator.Validate` via a new optional
    trailing parameter and `SchedulesController`'s `ValidateScheduleAsync`. `DashboardController`'s
    `BuildCoverage` also emits coverage rows for requirement-driven zero-assignment slots (deduped
    against the existing assignment-groupby loop), and `BuildPainPoints` threads
    `StaffingRequirement`s through so the new `Understaffed` issues show up in Pain Points/the
    conflict count too. No frontend UI for managing `StaffingRequirement`s was added in this pass
    (CRUD API only) — issue #77 below is the frontend-facing staffing-coverage surface, and it
    turned out not to depend on this one (see its own entry). Verified: `dotnet build`/`dotnet
    test` clean, 163/163 passing (new `StaffingValidatorValidateRequirementsTests`: zero-assignment
    slot flags Understaffed, an unconfigured combo still doesn't flag, requirement met → no
    warning, `DayOfWeek` mismatch not checked, team-scoped vs. global requirement counting,
    multiple matching dates each checked).
- **Centralize Sollstunden/contract-segment handling** ([issue #70](https://github.com/mycaravam-crypto/shifty/issues/70))
    — extracts `Contract.ActiveOn(...)` ("which contract applies to employee X on date Y") and
    `Contract.Overlaps(...)` as Domain-layer helpers on `Contract` (alongside
    `WorkingTimeCalculator`), and uses `ActiveOn` at every site independently duplicating that
    lookup: `SchedulesController.HourlyRateOn`, `DashboardController`'s `ActiveContract`,
    `HoursBalanceCalculator`, `ShiftSuggestionEngine`, `ContractValidator` — `ShiftSuggestionEngine`
    turned out to have a sixth duplicate too, re-implementing the whole `WeeklyHours × days / 7`
    target-hours formula inline instead of calling `WorkingTimeCalculator.ExpectedHours` (now
    shared there as well). **Fixes a real correctness bug**: `ExpectedHours` (extracted earlier by
    issue #56) picked one `Contract` once at the schedule's *start* date and scaled the whole span
    by it — since a Schedule is usually a full calendar month, any employee whose contract changed
    mid-month got the wrong target hours for the entire period. `ExpectedHours` now takes the full
    contracts list and resolves the applicable one **per day**, grouping days by contract identity
    so the common single-contract case still does the exact same arithmetic as before (no
    decimal-rounding drift) while correctly blending segments when a contract changes partway
    through; all four remaining callers were updated to pass the full list instead of a
    pre-resolved contract. `ContractsController.Create`/`Update` now also reject a `Contract` whose
    validity range overlaps another one for the same employee (409, matching the existing
    `EmployeeId+ValidFrom` unique-index conflict pattern) rather than letting every `ActiveOn`
    call site's `MaxBy(ValidFrom)` silently pick a winner — an application-level check, not a
    Postgres exclusion constraint (would need `btree_gist`), flagged as possible future hardening.
    `ScheduleView.vue`'s client-side target-hours duplicate was updated to match (resolves the
    contract per day of the visible month, not once at month-start); the larger "send
    `targetHours` from the backend directly" idea was left for issue #72 below, which overlaps it.
    Verified: `dotnet build`/`dotnet test` clean, 170/170 passing (14 new — `ActiveOn`/`Overlaps`
    cases, mid-schedule-contract-change/gap cases, a `ContractValidator` case confirming a
    mid-span contract change no longer false-flags `ContractHoursExceeded`); `npm run lint`/
    `npm run build` clean; not exercised against a live Postgres this session.
- **Add a Planning-Board read model** ([issue #72](https://github.com/mycaravam-crypto/shifty/issues/72))
    — `ScheduleView.vue` used to issue one `GET /employees/{id}/contracts` + `/absences` +
    `/hours-balance` call *per employee* (dozens to low-hundreds of requests with more than a
    handful of employees) plus a separate `GET /schedules/{id}` for assignments. New
    `GET /api/planning-board?from=&to=&teamId=` (`PlanningBoardController`) returns everything the
    grid needs per employee in one call: assignments (same `netHours`/`laborCost` shape
    `SchedulesController` already sends), target/planned/carried-over-balance hours, and absences
    overlapping the period. The per-employee aggregation is extracted into
    `Application/Planning/PlanningBoardAggregator.BuildStats` (unit-testable without a live
    `ApplicationDbContext`), reusing the same Domain calculators every other read model already
    relies on (`WorkingTimeCalculator.ExpectedHours`/`NetHours`,
    `HoursBalanceCalculator.CumulativeBalance`) — the numbers match exactly what the old
    per-employee endpoints produced, not a re-derived calculation. `ScheduleView.vue` now calls
    this one endpoint (`loadPlanningBoard`) instead of the old `Promise.all` loops, normalizing the
    response once into `assignmentsByEmployeeAndDate` (grid cell lookups) and a `planningBoard` map
    (target/planned/carried-over readouts). `/schedules/{id}/validate` and all assignment CRUD are
    unchanged — read-path only, no schema changes. Verified: `dotnet build`/`dotnet test` clean,
    163/163 passing (7 new `PlanningBoardAggregatorTests` — contract-selection fallback, a
    hand-computed target/planned/balance scenario, absence-day exclusion, cross-employee
    isolation); `npm run lint`/`npm run build` clean; not exercised against a live Postgres/API
    this session.
- **Decompose `ScheduleView.vue`** ([issue #73](https://github.com/mycaravam-crypto/shifty/issues/73))
    — a pure refactor, no behavior change: the ~1100-line monolith (DTOs, date/currency
    formatting, data loading, filter/URL-query state, drag-and-drop mechanics, mutation calls, and
    rendering all in one file) split into `types.ts`/`format.ts` (shared DTOs and pure formatting
    helpers), `composables/useScheduleFilters.ts` (search/team filter state, the `?q=&team=` URL
    sync, the Settings default-team fallback, the dashboard `?scheduleId=` deep link),
    `composables/usePlanningBoard.ts` (all reference/derived state plus month navigation and the
    per-employee stat functions), `composables/usePlanningActions.ts` (create-schedule/copy-month/
    drop mutations), `composables/useScheduleDnD.ts` (the pointer-based drag-and-drop + auto-scroll
    mechanics, decoupled from any specific DOM node via an `onAutoScroll` callback), and
    presentational components `PlanningToolbar.vue`/`ShiftPalette.vue`/`ValidationSummary.vue`/
    `PlanningGrid.vue`/`EmployeeScheduleRow.vue`. `ScheduleView.vue` is now orchestration only,
    wiring the composables to the components and to the three pre-existing modals
    (`ShiftAssignmentModal`/`ShiftSuggestionModal`/`AutoFillModal`, left untouched). Every existing
    feature is preserved as-is (drag-and-drop create/move, month-copy, auto-fill/suggestion
    modals, the grouped validation panel, keyboard shortcuts, edge auto-scroll, print, holiday
    dots, weekend shading, sticky header/column, search/team filter with URL sync). This is the
    component/composable structure every Schedule-area entry from this point in the file onward
    (including issues #74/#77/#79/#80 and the Published-editing entry below) is written against.
    Verified: `npm run lint` clean, `npm run build` clean (type-checks every new prop/emit
    contract), and a scratch Playwright script against the mocked dev server (drag-create,
    drag-move, click-to-open/Escape-to-close, `/` search focus, month-nav arrows, "Vorschlagen"/
    "Automatisch füllen" both still open their modals) — zero console errors.
- **Split the Dienstplan into a month-overview and week-scoped editing view**
    ([issue #74](https://github.com/mycaravam-crypto/shifty/issues/74)) — the single full-month
    grid was trying to be both a detailed drag-and-drop editor and a monthly coverage overview at
    once, hence the horizontal scroll and dense day columns. Frontend-presentation-only split,
    `Schedule` stays month-scoped server-side: new `MonthOverviewView.vue` is now the default `/`
    landing view — one compact cell per employee/day (colored shift-type initial, absence marker,
    conflict dot, all sourced from the same `/validate` result the detail view already used), days
    grouped into calendar weeks with an "open week" action per group; month-copy and auto-fill live
    here now since both operate on the whole month-scoped `Schedule`. `ScheduleView.vue` keeps the
    full editing experience unchanged, now fed a 7-day range at `/dienstplan/woche/:date` instead
    of the whole month (clamped into the owning Schedule's own span at a month boundary, so a week
    straddling two months shows only the in-month portion). The validation panel narrows to issues
    tied to an assignment within the displayed week, plus schedule-wide issues with no specific
    date (e.g. `ContractHoursExceeded`), which still show every week. Shared date-math helpers
    (`firstOfMonth`, `addDays`, `toIso`, `startOfWeek`, etc.) extracted to
    `frontend/src/utils/weekDates.ts`. The dashboard's `?scheduleId=` pain-point deep link now
    lands on the month overview (its natural home) instead of the old full-month grid. Verified:
    `npm run lint`/`npm run build` clean, and a scratch Playwright script (month overview renders a
    shift-type initial + conflict dot for a mocked issue, days group into the right week buttons,
    clicking a week navigates into the week view with drag-and-drop still working, "Monatsübersicht"
    navigates back) — no unexpected console errors.
- **Dienstplan grid: show staffing coverage inline** ([issue #77](https://github.com/mycaravam-crypto/shifty/issues/77))
    — adds a small per-day/shift-type coverage indicator directly to the grid's day column headers
    (e.g. "1/3 ⚠"), so understaffing is visible where a manager is already looking while placing
    shifts, not only in the validation panel above the grid. For every active `ShiftType` with
    `MinStaffing`/`MaxStaffing` set, each day header shows one small row per such ShiftType: a
    color dot matching the palette chip, the distinct-employee count for that `(date, shiftType)`
    pair, and the target — rose+⚠ understaffed, amber+⚠ overstaffed, dim neutral within range.
    Entirely a frontend computed property over data `PlanningGrid.vue`/`usePlanningBoard.ts`
    already fetch (`shiftTypes` already carries `minStaffing`/`maxStaffing`, `assignments` is
    already loaded) — no new backend endpoint, and turned out **not to depend on issue #69 above**
    despite first appearing to: the backend's `StaffingValidator` only flags a slot once it already
    has an assignment (exactly the gap #69's `StaffingRequirement` closes for the validation panel),
    but `MinStaffing` is a property of the `ShiftType` itself, so this inline indicator can already
    show a true "0/3 ⚠" for a zero-assignment day with no dependency on #69 — the two surfaces just
    agree on more cases once #69 is in. Verified: `npm run lint`/`npm run build` clean, and a
    Playwright smoke test (synthetic 3-employee/3-shift-type dataset: one understaffed day renders
    "1/3 ⚠" rose, one overstaffed renders "3/2 ⚠" amber, one fully-staffed renders neutral "3/3") —
    no console errors.
- **Design decision: cross-midnight (overnight) shift support**
    ([issue #81](https://github.com/mycaravam-crypto/shifty/issues/81), which explicitly framed
    this as a decision to revisit, not a small fix) — **does not implement cross-midnight shifts**;
    still rejected exactly as issue #11 established (`EndTime <= StartTime` is a 400 everywhere).
    What this did land: a decision plus one small, additive, provably-inert schema step.
    **Decision**: an explicit `ShiftAssignment.EndsNextDay bool` (default `false`) rather than
    replacing `Date`/`StartTime`/`EndTime` with `StartAt`/`EndAt` timestamps — the timestamp model
    is theoretically cleaner (no wraparound ambiguity) but isn't additive (`Date`/`StartTime`/
    `EndTime` are read across `WorkingTimeCalculator`, `WageCalculator`, all 7 `ScheduleValidator`
    rules, `ShiftSuggestionEngine`, `DashboardController`, `SchedulesController`'s DTOs, and the
    whole frontend grid/drag-drop/month-copy/PDF layout — every one would need to change in the
    same PR just to keep compiling), needs a real data migration instead of an additive column, and
    doesn't even solve the hardest part for free (the grid is fundamentally per-day-column; an
    overnight shift still has to anchor to one column either way). `EndsNextDay` keeps `Date` as
    "the day this shift is assigned to" and is purely a modifier on how `EndTime` is interpreted —
    every existing row defaults to `false`, which is exactly the behavior every calculator/
    validator already assumes, so nothing else had to change to keep compiling or passing tests.
    Migration `EndsNextDayFlag` (`ALTER TABLE "ShiftAssignments" ADD "EndsNextDay" boolean NOT NULL
    DEFAULT FALSE`) is the only code change — no DTO/controller/validator/calculator reads or
    writes the field yet, by construction (the write boundary never sets it to anything but its
    default). The PR body has a full table mapping each downstream consumer (`NetHours`,
    `WageCalculator`'s night/Sunday/holiday surcharges, `RestTimeValidator`,
    `ConsecutiveDaysValidator`, `ShiftOverlapValidator` — flagged as needing an actual grouping
    redesign, not just a formula tweak, since it'd need to compare against the *previous* day's
    assignments too — `ShiftSuggestionEngine`, the frontend) to what it would need once the flag is
    real, plus a list of suggested (unfiled) follow-up issues — worth reading in full before anyone
    picks this up. Verified: `dotnet build`/`dotnet test` clean, 156/156 passing unaffected (no
    behavioral change), `dotnet ef migrations script` confirms the exact additive DDL.
- **Dienstplan grid: larger touch targets and keyboard navigation**
    ([issue #80](https://github.com/mycaravam-crypto/shifty/issues/80) — implemented and merged,
    but the GitHub issue itself was never closed since the merging PR didn't use a closing keyword;
    treat it as done, not open, despite what the tracker shows) — icon-only buttons
    (`ScheduleView.vue`/`AutoFillModal.vue`) enlarged to roughly the 40–44px touch-target minimum:
    isolated toolbar buttons (month-nav chevrons, the shortcuts-help icon) get real `p-3` padding +
    a hover background; icons sitting inline in dense text/chips (the per-employee print icon, the
    palette's "Vorschlagen" sparkle, `AutoFillModal`'s per-row discard icon) instead get an
    invisible `absolute -inset-3.5` hit-slop overlay, enlarging only the clickable area without
    changing what's rendered. Keyboard navigation for the grid was added as an *addition* alongside
    drag-and-drop, not a replacement: a roving-tabindex model (exactly one day cell is a Tab stop
    at a time — the focused cell, or the first employee/first day before anything's focused),
    arrow keys move that focus between cells (up/down = employee row, left/right = day) but only
    once a grid cell already has keyboard focus (the pre-existing ArrowLeft/ArrowRight month
    navigation is untouched everywhere else), Enter reuses the exact same "open
    `ShiftAssignmentModal`" logic a chip's click/tap already triggers (a no-op on an empty cell,
    since creation is drag-only), and Delete/Backspace opens the same `ConfirmDialog` +
    `DELETE /assignments/{id}` call the modal's own delete button already uses. The "?"
    shortcuts-help modal documents the new keys. Verified: `npm run lint`/`npm run build` clean,
    and a scratch Playwright script (Tab-into-grid lands on exactly one of N day cells;
    ArrowRight/ArrowDown move focus without triggering month nav; Enter opens the edit modal,
    Escape closes it; Delete opens the confirm dialog and confirming removes the chip; ArrowLeft/
    ArrowRight still navigate months correctly outside the grid; toolbar icon buttons measured at
    42×42px) — no visual regression, no console errors. Not exercised against a real backend.
- **Add integration test coverage + a CI gate for it** ([issue #75](https://github.com/mycaravam-crypto/shifty/issues/75))
    — the issue asked for four things (integration tests, CI wiring, E2E/Playwright, a concurrency
    test); per its own scoping note this delivered the first two solidly and documented the rest as
    follow-up rather than skipping them silently. New `src/ShiftPlanner.IntegrationTests` project:
    a real `WebApplicationFactory<Program>` (`Program.cs` now exposes `public partial class
    Program` for this) against a real, throwaway Postgres via `Testcontainers.PostgreSql` — actual
    EF Core migrations run (`Database.MigrateAsync()`, not `EnsureCreated()`), so a broken migration
    is itself something these tests catch. One shared factory/container per test run
    (`IntegrationTestFixture`, an `ICollectionFixture`) rather than one per class, both for speed
    and to avoid exhausting `AuthController`'s global 10-logins/minute rate limiter across test
    classes. Four test classes: `AuthenticationTests` (login success/failure, unauthenticated 401,
    refresh-token rotation-on-use including a reused/rotated-out token failing, a refresh token
    rejected as a Bearer access token); `EmployeeCrudTests` (full CRUD round trip, duplicate-
    personnel-number 409, unauthenticated 401, role-gated 403); `ScheduleFlowTests` (the full
    `Schedule` → `ShiftAssignment` → `/validate` → `/publish` → `/archive` lifecycle — see the
    Published-editing entry below for how this test was later updated); `ConcurrencyTests`
    (documents, rather than fixes, that two concurrent `PUT`s to the same `ShiftAssignment` both
    succeed today with no optimistic concurrency control — deferred explicitly by issue #97 — with
    an inline comment flagging it to fail the day real concurrency control lands). Along the way
    this surfaced a real bug: `JwtTokenFactory` built tokens with no per-token entropy beyond
    second-granularity `iat`/`exp`, so two logins for the same user within the same UTC second
    produced byte-identical JWTs — and since refresh tokens hash into a uniquely-indexed
    `RefreshTokens.TokenHash` column (issue #55), the second login's insert threw a raw 500 instead
    of succeeding (a real risk: double-clicked login button, two tabs, a client retry) — fixed by
    adding a `jti` claim. `.github/workflows/build.yml`'s existing `backend` job gained an
    "Integration tests" step — deliberately **no `services: postgres:` block**, since
    `Testcontainers.PostgreSql` starts and tears down its own throwaway container via the Docker
    daemon GitHub's hosted runners already have, so a fixed service container would just sit
    unused. E2E/Playwright setup was deferred entirely (no Playwright config exists anywhere in
    this repo — a from-scratch setup, not an incremental addition) and full concurrency *control*
    (as opposed to the test documenting its absence) is still open, tracked here rather than as
    separate filed issues. Verified: `dotnet build`/`dotnet test` (unit) clean, 156/156 unaffected;
    14/14 new integration tests pass (this sandbox's own Docker Hub access is blocked, same
    documented limitation as elsewhere in this file, so the suite was verified by temporarily
    pointing at this machine's local `postgresql-16` install instead, fully reverted before commit
    — the real `Testcontainers.PostgreSql` path is exactly what runs in CI, where GitHub's hosted
    runners have full Docker Hub access).
- **Allow editing assignments on a Published schedule** (no issue filed, requested directly) —
    shifts get switched in reality after a schedule is published (someone's sick, a swap gets
    agreed), so the Draft-only write lock issue #68 built (and issue #79 above then surfaced in
    the UI) was one notch too strict. The freeze now happens only at Archived, everywhere it
    was previously at "not Draft": `SchedulesController`'s `CreateAssignment`/`UpdateAssignment`/
    `DeleteAssignment`/`AutoFillCommit` all 409 on `Status == Archived` instead of
    `Status != Draft`. `Publish`/`Archive`/the schedule-level `Update` (name/dates) are untouched
    — those transitions, and the Draft-only-target check on `/copy`, are a different concern
    (freezing a schedule's own identity/span, and not bulk-overwriting an already-live month)
    from freezing individual shift edits. Frontend: `usePlanningBoard.ts` gained `isEditable`
    (`status !== Archived`) alongside the pre-existing `isDraft`/`isPublished`, and the
    editing-gate prop threaded through `ShiftPalette`/`PlanningGrid`/`EmployeeScheduleRow`/
    `ShiftAssignmentModal`'s `readonly` flag was renamed from `isDraft` to `isEditable` and
    re-pointed at it — so drag-to-create/move, delete, "Automatisch füllen", and "Vorschlagen"
    all keep working on a Published schedule now, only locking once Archived.
    `PlanningToolbar.vue`'s own `isDraft`/`isPublished` (Veröffentlichen/Archivieren button
    visibility) are unchanged, since publishing/archiving themselves are still exactly
    Draft-only/Published-only transitions. In-app help (`data/helpTopics.ts`) and the readonly
    modal's inline copy were updated to match (no longer claim Published is read-only).
    Verified: `dotnet build`/`dotnet test` clean (286 unit tests, unaffected), `npm run lint`/
    `npm run build` clean, and the `ShiftPlanner.IntegrationTests` real-Postgres suite (issue
    #75, Testcontainers-backed) — `ScheduleFlowTests`'s full-lifecycle test was updated to assert
    an assignment write on a Published schedule now succeeds (previously asserted 409) and a new
    assertion confirms it still 409s once Archived; 14/14 integration tests pass.
- **Implement cross-midnight (overnight) shift support** ([issue #157](https://github.com/mycaravam-crypto/shifty/issues/157))
    — turns issue #81's schema-only groundwork (`ShiftAssignment.EndsNextDay`, unused until now)
    into a real, working feature, following its own dependency-ordered plan closely:
    1. `WorkingTimeCalculator.IsValidShiftTiming`/`NetHours` both gained an `endsNextDay = false`
       parameter (default preserves every pre-existing call site exactly). `IsValidShiftTiming`
       now accepts `EndTime` strictly *before* `StartTime` when the flag is set (e.g. 22:00 ->
       06:00) — `EndsNextDay` always means exactly one midnight crossing, never more, so
       `EndTime > StartTime` with the flag set is rejected too (would be a >24h span).
       `NetHours` now computes via explicit absolute-minute math (`endMinutes = end + 24*60` when
       crossing) instead of leaning on `TimeOnly`'s own `-` operator wraparound quirk the way the
       pre-#157 code implicitly could have — deliberate, since the wraparound can't distinguish a
       real crossing from corrupted same-day data where `EndTime < StartTime` by mistake (a
       dedicated test, `NetHours_BackwardsShift_EndsNextDayFalse_ClampsToZero`, locks down the new
       "clamps to 0" behavior for that case, replacing an old test that pinned down the wraparound
       quirk itself).
    2. `RestTimeValidator` and `ShiftSuggestionEngine.EvaluateRestTime`'s identical filter both
       stopped excluding `EndsNextDay` rows as if they were malformed (they're structurally valid
       now) and compute each shift's real end instant as `Date.ToDateTime(EndTime).AddDays
       (EndsNextDay ? 1 : 0)`.
    3. `ShiftOverlapValidator` — the "trickiest piece" per the issue's own framing — needed an
       actual grouping redesign: it used to group by `(EmployeeId, Date)` and only compare shifts
       sharing the exact same calendar date, which structurally couldn't catch an overnight shift
       bleeding into the next day overlapping an early shift assigned to *that* day. Redesigned to
       group by `EmployeeId` only and compare every pair by absolute start/end instant instead — a
       strict generalization (same-day-only employees get the exact same adjacent-pair comparisons
       as before; the redesign only *adds* the cross-day case, verified end-to-end via curl:  a
       22:00->07:00 overnight shift correctly produces a `ShiftOverlap` warning against a 04:00-
       12:00 shift the next day, and correctly produces none against an 08:00-16:00 one).
    4. **Domain decision, resolved directly rather than guessed at**: a shift crossing into a
       Sunday or public holiday gets the wage surcharge for its FULL duration, not split pro-rata
       at the actual midnight boundary — simpler, and matches this app's existing all-or-nothing
       surcharge model (a shift is either "a Sunday shift" or not). New
       `WorkingTimeCalculator.TouchesSunday`/`TouchesHoliday` centralize that "either calendar day
       this shift spans qualifies" check (holiday still wins over Sunday, unchanged); every
       `WageCalculator.LaborCostWithSurcharges`/`Breakdown` call site (`SchedulesController`,
       `PlanningBoardController`, `DashboardAggregator`) now resolves its `dayOfWeek`/`isHoliday`
       arguments through these instead of reading `a.Date.DayOfWeek`/a plain `.Contains(a.Date)`
       directly — every holiday-lookup range at those call sites was also widened by +1 day so an
       assignment on a schedule/period's own last day can still see a holiday landing just past it.
       Separately, `WageCalculator.ShiftTiming` gained its own `EndsNextDay` (default false) since
       the *night*-surcharge overlap math is a distinct concern from the Sunday/holiday one:
       `NightOverlapHours`'s three fixed absolute-minute windows (`[0,360)`, `[1200,1800)`,
       `[2640,2880)`) replace the old two-window, same-day-only version — proven to reduce to the
       exact old formula whenever `EndsNextDay` is false (regression-safe by construction, not just
       by testing), and correctly handles a `BreakStartTime` that itself falls on the following
       day (resolved via a shared `ResolveMinute` helper: any clock time at or before the shift's
       own start minute is assumed to be the next day, matching how a human would read it).
    5. `SchedulesController`/`ShiftTypesController` now accept `EndTime <= StartTime` when
       `EndsNextDay` is set on `CreateAssignmentRequest`/`UpdateAssignmentRequest`/
       `CreateShiftTypeRequest`/`UpdateShiftTypeRequest` (all default `false`, so every existing
       caller is unaffected) — `ShiftType` itself also gained `EndsNextDay` (migration
       `ShiftTypeEndsNextDay`, a plain additive column — confirmed via `dotnet ef migrations
       script`) so a recurring overnight template (e.g. "Nachtschicht" 22:00-06:00) carries the
       flag through automatically into every assignment created from it — drag-drop create,
       `ShiftSuggestionModal`'s "Zuweisen", and `AutoFillCommit` (auto-fill preview → commit) all
       thread it through now. `CopyMonth` copies the field on every copied assignment too.
    6. Frontend: `ShiftAssignmentModal.vue` and both `ShiftType` forms (`StammdatenView.vue`'s
       create form, `ShiftTypeDetailModal.vue`'s edit form) gained an "Endet am nächsten Tag
       (Nachtschicht)" checkbox; `EmployeeScheduleRow.vue`'s assignment chips and both Stammdaten
       ShiftType tables show a small `(+1)` marker when set.
    `ShiftPlanner.Tests`: 304 tests total now (up from 286) — new cases for
    `IsValidShiftTiming`/`NetHours`/`TouchesSunday`/`TouchesHoliday` with `endsNextDay: true`,
    `WageCalculator`'s cross-midnight night-hours math (fully-within-window, straddling-both-sides,
    and a next-day break reducing the overlap), `ShiftOverlapValidator`'s cross-day catch (and
    non-catch), `RestTimeValidator`'s pushed-end-instant rest measurement, and
    `ShiftSuggestionEngine.EvaluateRestTime`'s identical case. Verified: `dotnet build`/`dotnet
    test` clean (Debug and Release), `dotnet ef migrations script` confirms the exact expected
    `ALTER TABLE "ShiftTypes" ADD "EndsNextDay" boolean NOT NULL DEFAULT FALSE;`, the
    `ShiftPlanner.IntegrationTests` suite (14/14, unaffected — no existing test exercises
    `EndsNextDay`) — and, beyond the ShiftOverlapValidator curl check in step 3 above, the whole
    feature was round-tripped end-to-end against a real local Postgres: an overnight ShiftType and
    assignment created correctly (`netHours` 7.5h for a 22:00->06:00 shift minus a 30min break); a
    Saturday-start shift crossing into Sunday correctly billed the *whole* shift's Sunday surcharge
    (hand-computed `laborCost` 132.50 matched exactly); a shift crossing into 1. Weihnachtstag
    (holiday) correctly billed the whole-shift holiday surcharge instead (188.75, holiday winning
    over Sunday as designed) — `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`) both
    clean; the frontend checkbox/`(+1)` indicator additions were not clicked through in an actual
    browser this session (time was spent on the backend curl round-trip above instead, which is
    where the actual cross-midnight arithmetic risk lived).
- **Propagate CancellationToken on data-heavy endpoints** ([issue #158](https://github.com/mycaravam-crypto/shifty/issues/158),
    backend-only) — scoped to exactly the three call sites the issue itself named as priority
    ("the data-heaviest actions first"), not every controller action: `DashboardController.Get`,
    `SchedulesController.Validate` (and its shared `ValidateScheduleAsync` helper, also used by
    `Publish`), and `AutoFillPreview`. Each gained a `CancellationToken ct` parameter (bound
    automatically by ASP.NET Core from the request) threaded through every `ToListAsync(ct)` call
    in that method, so a disconnected client stops the in-flight DB queries instead of the server
    finishing several sequential round trips nobody's waiting on anymore. `ValidateScheduleAsync`
    defaults the parameter (`CancellationToken ct = default`) so its other pre-existing callers
    didn't need touching. Verified: `dotnet build`/`dotnet test` clean, 286/286 passing (unaffected
    — this is a plumbing-only change, no behavior to newly test).
- **No pagination on list endpoints** ([issue #110](https://github.com/mycaravam-crypto/shifty/issues/110))
    — `EmployeesController`/`SchedulesController`/`ShiftTypesController`/`TeamsController`'s
    `GetAll()` all gained optional `skip`/`take` query params (negative values 400), applied via
    plain `IQueryable<T>.Skip()/.Take()` before `ToListAsync()`. Deliberately unbounded when both
    are omitted — every existing frontend view fetches the whole list once and filters/searches
    client-side (Employees search+team filter, Dienstplan's team filter, Stammdaten's tables), and
    forcing a default page size would have silently truncated all of them with no frontend changes
    to match; no issue asked for that frontend rework, so this session only implements the
    opt-in capability the issue's own suggested approach describes, not a forced limit. Verified:
    `dotnet build`/`dotnet test` clean, 286/286 passing (unaffected, no existing caller passes
    `skip`/`take`) — not exercised via curl against a live Postgres this session (no behavior
    change for any existing caller, low-risk mechanical addition).
- **Add optimistic concurrency control for ShiftAssignment writes** ([issue #156](https://github.com/mycaravam-crypto/shifty/issues/156))
    — `ConcurrencyTests` (issue #75) used to document, not fix, that two concurrent `PUT`s to the
    same `ShiftAssignment` both silently succeeded (last-write-wins). `ShiftAssignment` now carries
    a `RowVersion` — a shadow property (no CLR field on the Domain entity, matching how EF Core
    concerns stay out of every other entity in that file) mapped onto Postgres's own `xmin` system
    column (`ApplicationDbContext.OnModelCreating`, `a.Property<uint>("RowVersion")
    .HasColumnName("xmin").HasColumnType("xid").ValueGeneratedOnAddOrUpdate().IsConcurrencyToken()`)
    rather than a hand-maintained counter column — no schema to manage, Postgres bumps `xmin` on
    every row update for free. **Migration note**: `dotnet ef migrations add` generates an
    `AddColumn`/`DropColumn "xmin"` pair for this by default, which Postgres rejects outright
    (`xmin` is a reserved system column name you cannot `ALTER TABLE ADD/DROP`) — confirmed the
    hard way against a real Postgres, not assumed; the migration
    (`ShiftAssignmentXminConcurrency`) was hand-edited to an empty `Up`/`Down` instead, matching
    this file's own past precedent for hand-editing a generated migration when the default output
    doesn't fit (e.g. issue #12's `AuditLogValueSnapshots`). `ShiftAssignmentDto` gained a
    `RowVersion` field, and `UpdateAssignmentRequest` gained a required `RowVersion` the client
    must echo back — `UpdateAssignment`/`DeleteAssignment` (the latter via a new `rowVersion` query
    param, since `DELETE` carries no JSON body in this app's client) pin EF's tracked "original
    value" to the client-supplied figure (`db.Entry(assignment).Property("RowVersion")
    .OriginalValue = request.RowVersion`) before saving, so the generated `UPDATE`/`DELETE`'s
    `WHERE` clause checks against what the client actually read, not whatever `FindAsync` just
    loaded — a `DbUpdateConcurrencyException` (the row's real `xmin` no longer matches) now returns
    `409 Conflict` with a clear message instead of silently overwriting. Reading `RowVersion`
    back out for the DTO turned out to need more care than expected: `EF.Property<T>()` only works
    inside a LINQ query's expression tree, not against an already-materialized object — confirmed
    by a runtime `InvalidOperationException` when first tried directly in `ToAssignmentDto`. Fixed
    by removing `.AsNoTracking()` from the two read queries that feed a `ShiftAssignmentDto`
    (`SchedulesController.GetById`'s assignments list, `PlanningBoardController`'s
    `assignmentsInRange`) so the entities are genuinely tracked, and turning both `ToAssignmentDto`
    helpers from `static` into instance methods that read `db.Entry(a).Property("RowVersion")
    .CurrentValue` off the ChangeTracker — `CreateAssignment`/`AutoFillCommit`'s freshly-`Add`ed
    entities were already tracked, so those needed no query change. `ConcurrencyTests` was rewritten
    from documenting last-write-wins to asserting the real behavior (one concurrent `PUT` succeeds,
    the other 409s; a stale-`RowVersion` `DELETE` 409s and doesn't delete) — plus
    `ScheduleFlowTests`'s pre-existing assignment-update call needed a `RowVersion` added to its
    request body, since the field is now required. No frontend change was optional here (unlike
    issue #110 above) — `ShiftAssignmentModal.vue`'s save/delete, `ScheduleView.vue`'s
    keyboard-Delete path (issue #80), and `usePlanningActions.ts`'s drag-move `PUT` all now send
    `rowVersion`, and all three (plus the `Assignment`/`ShiftAssignmentDto` frontend types) handle
    a `409` the same way the Publish button already handles its own race (issue #79/#68): toast a
    clear message and reload the affected data instead of leaving the UI showing a write that
    didn't actually apply. Verified end-to-end against a real local Postgres (this session's Docker
    daemon could reach both `mcr.microsoft.com` and Docker Hub): `dotnet build`/`dotnet test` clean
    (286/286, unaffected), `dotnet ef migrations script` confirms the hand-edited migration
    produces no DDL for it, and the `ShiftPlanner.IntegrationTests` Testcontainers suite passes
    17/17 including the two new/rewritten concurrency tests. Also curl-round-tripped directly
    against a throwaway `dotnet run` + Postgres before writing the integration tests, to be sure of
    the exact failure mode before committing to a fix: create (returns `rowVersion`), update with
    the current `rowVersion` (`204`), a second update with the now-stale `rowVersion` (`409`),
    delete with a stale `rowVersion` (`409`, row still present), delete with the current one
    (`204`). `npm run lint`/`npm run build` (`vue-tsc -b` + `vite build`) both clean — the frontend
    409-handling paths were not clicked through in an actual browser this session (no Docker-Hub-
    blocked caveat this time; simply not reached given the scope already covered above).
- **Ist/Soll hour tracking: admin deviation adjustments + signable monthly report**
  ([issue #165](https://github.com/mycaravam-crypto/shifty/issues/165)) — Ist (recorded
  `ShiftAssignment` hours) vs. Soll (`WorkingTimeCalculator.ExpectedHours`) and a running
  Ist−Soll balance (`HoursBalanceCalculator.CumulativeBalance`) already existed as the
  Wochenansicht's "Xh / Yh ⚠"/"Übertrag" readouts (issue #18); this session added the two
  pieces that didn't: an admin-only manual correction to that balance, and a printable/signable
  monthly report built on top of it. New Domain entity `HoursAdjustment`
  (`Domain/Employees/HoursAdjustment.cs`: `EmployeeId`, `Date`, `HoursDelta`, a required
  `Reason`, `CreatedBy`/`CreatedAt`) — same "doesn't live on Employee directly" shape as
  `Absence`/`Contract`, `Create`/`Validate` reject a blank `Reason` or a zero `HoursDelta` (a
  zero-delta "adjustment" wouldn't mean anything on the printed report). `HoursAdjustmentsController`
  mirrors `AbsencesController`'s CRUD shape (`GET`/`POST /employees/{id}/hours-adjustments`,
  `GET`/`PUT`/`DELETE /hours-adjustments/{id}`) but is gated by `AdminWrite`, not `ManagerWrite`
  — this overrides a computed balance rather than recording routine Mitarbeiter data, matching
  the issue's own "admin function" framing; the list itself stays readable to any signed-in
  Staff user (`ApiRead`), same read/write split every other entity in this file uses.
  `HoursBalanceCalculator.CumulativeBalance` gained an `adjustments` parameter, gated by the
  exact same `before` cutoff as elapsed Schedules (an adjustment dated within the still-open
  period isn't carried into the balance yet either — it only shows as its own line item on that
  period's report until the period elapses) — every existing caller (`EmployeesController`'s
  `hours-balance` endpoint, `PlanningBoardAggregator.BuildStats` via `PlanningBoardController`)
  now also fetches and threads `HoursAdjustment`s through, so the Wochenansicht's own Übertrag
  figure picks up adjustments automatically with no frontend change needed there. `HoursAdjustment`
  was also added to `AuditSaveChangesInterceptor`'s audited-entity list, same as every other
  write-controller entity. New `GET /employees/{id}/hours-report?from=&to=`
  (`EmployeesController`) is the report's data source — a day-by-day breakdown (shifts worked,
  net hours, Absence/holiday flags) plus the period's Soll/Ist/deviation, the balance carried in
  and out of the period, and every `HoursAdjustment` in range with its `Reason` — built entirely
  from existing calculators/validators data (`WorkingTimeCalculator.ExpectedHours`/`NetHours`,
  `GermanPublicHolidays`, `HoursBalanceCalculator`), no new derived-state storage. Frontend:
  `EmployeeDetailModal.vue` gets a "Korrekturen" section (list/create/delete, same table pattern
  as Verträge/Abwesenheiten) with create/delete gated behind `auth.claims.role === 'Admin'`
  client-side (matching the backend's `AdminWrite` gate) while the list stays visible to any
  signed-in user. `EmployeesView.vue` gets a per-employee printer-icon entry point
  ("Monatsbericht drucken", both the mobile card and desktop table rows) opening a new
  `HoursReportModal.vue` — a month picker that fetches the report and calls `window.print()`.
  The actual printed page is `HoursReportPrintSheet.vue`, a separate print-only component in
  the same family as `views/Schedule/SchedulePrintSheet.vue` (its own light/ink-friendly CSS,
  `hidden print:block`, nothing shared with the dark interactive theme) — a day-by-day table
  (weekday, date, shift(s) or "Frei"/"Abwesend", net hours, a Feiertag tag), a Korrekturen table
  when any exist, a Soll/Ist/Abweichung/Übertrag-davor/Übertrag-danach summary, and two
  signature lines ("Mitarbeiter" / "Vorgesetzte:r, Datum/Unterschrift") — the "sign this and
  hand it back" ask the issue itself named. `HoursReportModal.vue` is deliberately not built on
  the shared `ModalShell.vue` — it needs the on-screen picker to vanish on print
  (`print:hidden`) while the print sheet (a sibling root node, Vue 3 multi-root) does not,
  which `ModalShell`'s single shared overlay doesn't expose. `ShiftPlanner.Tests`: 10 new tests
  (`HoursAdjustmentTests` for the `Create`/`Validate` invariants; `HoursBalanceCalculatorTests`
  gained cases for a positive/negative adjustment before the cutoff, an adjustment on/after the
  cutoff being ignored, cross-employee isolation, and a combined Schedule-deviation-plus-
  adjustment scenario) — 314 tests total now, all passing. Verified against a real local
  Postgres (this session's Docker daemon reachable via the same proxy-CA-trust-plus-
  `--network host` approach documented elsewhere in this file, `mcr.microsoft.com/dotnet/sdk:10.0`
  for build/test/`dotnet ef`, this machine's local `postgresql-16` install for the database):
  `dotnet build`/`dotnet test` clean (Debug and Release, 314/314), `dotnet ef migrations script`
  confirms the exact expected `CREATE TABLE "HoursAdjustments"` DDL, and the full flow was
  curl-round-tripped end-to-end — a Manager correctly 403s creating a `HoursAdjustment` while an
  Admin's create succeeds (`201`) and a blank-reason create `400`s, a Manager can still read the
  list (`200`), `GET hours-balance` picks up a pre-cutoff adjustment correctly, `GET hours-report`
  for a full month returns the right `sollHours`/`istHours`/`deviation`/`balanceBefore`/
  `balanceAfter` (hand-verified: `balanceAfter = balanceBefore + (istHours − sollHours) +
  Σadjustments`) with all 31 days and the adjustment's `Reason` present, `PUT`/`DELETE` round-trip
  correctly (`204`/`404` after delete), and unauthenticated requests `401`. `npm run lint`
  (0 errors) and `npm run build` (`vue-tsc -b` + `vite build`) both clean — the frontend
  Korrekturen section and print flow were not clicked through in an actual browser this session
  (time was spent on the backend curl round-trip above instead, which is where the balance
  arithmetic risk lived).
- **Monthly-hours contingent contracts** (no issue filed, requested directly — "a special type
  of employee that has a monthly contingent of hours") — `Contract` gained a nullable
  `MonthlyHours` (migration `ContractMonthlyHours`), additive and optional by the same
  convention as `HourlyRate`/`BreakStartTime` elsewhere in this file: null (every pre-existing
  row) reproduces the `WeeklyHours`-scaled behavior exactly; set, it takes priority and
  `WeeklyHours` is ignored for expected-hours purposes. Rather than a new entity/enum, this
  reuses the *single* funnel every expected-vs-actual comparison in the app already goes
  through — `WorkingTimeCalculator.ExpectedHours` (extracted by issue #56/#70) — so
  `ContractValidator`, `HoursBalanceCalculator`, `PlanningBoardAggregator`,
  `DashboardAggregator`, `ShiftSuggestionEngine`, and the new `hours-report` endpoint (issue
  #165) all pick up the new model automatically with no call-site changes of their own. The
  semantics: a monthly-contingent day is grouped by `(contract, calendar month)` instead of by
  contract alone, and each month's quota is prorated by its own day count/days-in-that-month —
  a full-calendar-month period (this app's normal Schedule shape) reduces to *exactly*
  `MonthlyHours`, not a `WeeklyHours × days/7` approximation; a partial period (a week view, a
  mid-month contract start, a month boundary spanning two calendar months) prorates linearly
  within whichever month each day falls in. `ContractsController`'s DTO/Create/Update requests
  gained `MonthlyHours` (`[Range(0, 750)]`, optional trailing parameter on `Contract.Create` so
  every pre-existing call site is unaffected). Frontend: `EmployeeDetailModal.vue`'s contract
  form gained a "Stundenmodell" select (Wochenstunden / Stundenkontingent (monatlich)) that
  swaps the `Std/Woche` input for a `Std/Monat` one — submitting always sends exactly one of
  `weeklyHours`/`monthlyHours` as the live figure and the other as 0/null, so the contracts
  table's "Stunden" column (now showing `N Std/Wo` or `N Std/Mon`) never displays a stale
  number from the unused model; `usePlanningBoard.ts`'s `targetHoursFor` (the Wochenansicht's
  own Xh/Yh client-side mirror of `ExpectedHours`, per issue #70's precedent) got the identical
  contract-and-month grouping so the two stay in lockstep. `ShiftPlanner.Tests`: 10 new tests —
  6 `WorkingTimeCalculatorTests.ExpectedHours` cases (exact full-month figure across two
  different month lengths, linear partial-month proration, proration split correctly across a
  month boundary, absence-day exclusion, `MonthlyHours` taking precedence over a simultaneously-
  set `WeeklyHours`, a mid-month contract change blending a weekly segment with a
  monthly-contingent one), 2 `ContractValidatorTests` cases (within-budget/over-budget against a
  full-month Schedule), 2 `ContractTests` cases (`Create`'s new optional parameter defaulting to
  null / persisting when given) — 324 tests total now, all passing. Verified against a real
  local Postgres (this session's Docker daemon reachable via the same proxy-CA-trust-plus-
  `--network host` approach documented elsewhere in this file, `mcr.microsoft.com/dotnet/sdk:10.0`
  for build/test/`dotnet ef`, this machine's local `postgresql-16` install for the database, since
  Docker Hub's `postgres` image pull was blocked again this session): `dotnet build`/`dotnet test`
  clean (324/324), `dotnet ef migrations script` confirms the exact expected `ALTER TABLE
  "Contracts" ADD "MonthlyHours" numeric;`, and the full flow was curl-round-tripped end-to-end
  against a running API — created a 60h/month contract, a full-August Schedule with 40h of
  assignments correctly produced no `ContractHoursExceeded` while adding shifts up to 64h
  correctly did, with the exact message "64h geplant, Vertrag sieht 60h für diesen Zeitraum vor."
  (not a `WeeklyHours`-scaled figure); `GET hours-report` for a 7-day slice of August returned
  `sollHours` matching the hand-computed `60 × 7/31` proration exactly; switching the same
  contract back to `weeklyHours` via `PUT` (with `monthlyHours: null`) correctly flipped the
  same report back to the plain `WeeklyHours × days/7` figure, confirming the precedence rule
  both ways. `npm run lint` (0 errors) and `npm run build` (`vue-tsc -b` + `vite build`) both
  clean — the new "Stundenmodell" form control was not clicked through in an actual browser this
  session (time was spent on the backend curl round-trip above, which is where the proration
  arithmetic risk lived).
- **Mobile/tablet responsiveness pass** (no issue filed, requested directly) — the app's mobile
  layout was already largely in good shape (AppShell's off-canvas drawer nav, EmployeesView/
  StammdatenView's stacked-card tables from issue #40, the Dienstplan grid's own horizontal-scroll-
  by-design pattern), so this was a targeted audit rather than a rebuild: a scratch Playwright
  script drove the real dev server with `/api/*` mocked, navigating every view client-side (not
  `page.goto`, since the access token is memory-only — same lesson prior sessions' notes elsewhere
  in this file already flag) at 375px (phone) and 768px (tablet, the iPad-portrait width other
  fixes in this file hadn't specifically checked) and measuring actual `scrollWidth` vs
  `clientWidth` on every element to catch real overflow rather than eyeballing screenshots alone.
  Found and fixed three confirmed bugs: (1) `PlanningToolbar.vue`'s Dienstplan-week-view header
  (title, month nav, status badge, help/publish/archive/PDF buttons) was one un-wrapped flex row
  needing ~755px in as little as 311px of actual space at 375px width, visibly cutting off the
  status badge and crowding every button — now `flex-wrap` on both the outer row and the button
  group, so it degrades into 2-3 rows on narrow viewports instead of overflowing; (2) the
  Dashboard's 6-card KPI grid jumped to 3 columns at exactly the `md` (768px) breakpoint, too
  narrow for the Lohnkosten card's `4.820,50 €` figure at `text-2xl` — confirmed overflowing on
  both 375px (2-column) and 768px (3-column) — regraded to `grid-cols-1 sm:grid-cols-2
  lg:grid-cols-3 xl:grid-cols-6` so every breakpoint has enough room per card without touching
  font sizes; (3) `EmployeeDetailModal.vue`'s three data tables (Verträge/Abwesenheiten/
  Korrekturen, 5-7 columns each) wrapped their `<table>` in `overflow-hidden` rather than
  `overflow-x-auto` — on a 375px phone (a ~300px-wide modal content area after padding) this
  silently clipped columns with no way to scroll to them, unlike every other wide table in the
  app; switched to `overflow-x-auto` (still visually clips to the container's `rounded-xl`
  corners — `overflow: auto` establishes the same clipping context as `hidden`, it just also
  allows scrolling) plus a `min-w-[…]` floor per table so cells scroll instead of squeezing/
  wrapping. Also gave the Dashboard's "Auslastung nach Mitarbeiter" table (issue #56) the same
  `md:hidden` stacked-card / `hidden md:block` table split issue #40 established for Employees/
  Stammdaten, rather than leaving it as a scroll-only table — the one list-shaped table in the
  app that had never gotten that treatment. Audited but found already correct, no changes needed:
  `AppShell.vue`'s mobile nav drawer, `AutoFillModal.vue`/`ShiftSuggestionModal.vue`/
  `ShiftAssignmentModal.vue` (all already use `min-w-0 flex-1`/`shrink-0` correctly), the
  Dienstplan month-overview and week-grid's own horizontal-scroll (by design, matching the
  sticky-column pattern issue #76 already built). Verified: `npm run build` (`vue-tsc -b` +
  `vite build`) and `npm run lint` both clean; re-ran the same overflow-measurement script after
  each fix to confirm zero unintended-overflow elements remained (excluding the app's existing
  intentional horizontal-scroll containers and `absolute`-positioned issue #80 touch-target hit-
  slop overlays, which register as "overflowing" their own bounding box by design but don't
  affect layout) at both viewport widths, plus full-page screenshots re-confirming each fix
  visually (toolbar wraps cleanly into 2-3 rows instead of clipping, KPI cards fit at every
  breakpoint, the three EmployeeDetailModal tables scroll instead of clipping, the new
  utilization card list renders correctly). Not clicked through with real touch input on an
  actual device — verified via Chromium's viewport emulation only, consistent with how every
  other frontend-only session in this file has been verified. Follow-up in the same session (user
  feedback: "the sidenav on tablet is very wide") — `AppShell.vue`'s sidebar switched from the
  off-canvas drawer to a permanently-visible `w-72` (288px) rail at the `md` breakpoint (768px),
  the same width an iPad-portrait tablet uses, so it ate over a third of the screen there. Every
  `md:` in that file (the mobile top bar's visibility, the drawer backdrop, the aside's
  `static`/`translate-x-0`, its close button, `<main>`'s top padding) moved to `lg:` (1024px)
  instead, so tablets now get the same compact hamburger/drawer nav phones already had, and only
  genuinely desktop-width screens keep the persistent rail. Verified: `npm run build`/`npm run
  lint` clean, and screenshots at 375/768/1024/1280px confirm the drawer-vs-rail switch now lands
  at 1024px (768px shows the slim top bar + hamburger, full content width; 1024px+ shows the
  rail).
- **Error-message clarity pass** (no issue filed, requested directly — "trying to delete a
  user fails with no significant error message, we want maximal transparency"). The specific
  bug behind that report: `ShiftAssignment.EmployeeId` is a Restrict FK
  (`ApplicationDbContext`), so deleting an `Employee` who still has any `ShiftAssignment` threw
  an unhandled `DbUpdateException` straight out of `EmployeesController.Delete` — and since no
  exception-handling middleware existed anywhere in the pipeline, that came back to the browser
  as Kestrel's default 500 with an **empty body**, which the frontend's `catch` then papered
  over with its own generic hardcoded toast, so the manager saw "delete failed" with no reason
  anywhere. Fixed two ways:
  - `EmployeesController.Delete` now checks for referencing `ShiftAssignment`s up front and
    409s with a specific, actionable German message naming the count and offering both fixes
    ("remove the shifts first" or "deactivate the employee instead, via `Active`, to keep the
    history") — the same shape of precondition check every other controller in this codebase
    already does for its own constraints (uniqueness, existence, lifecycle state), just missing
    here.
  - `Api/Middleware/GlobalExceptionMiddleware.cs` (new), registered first in `Program.cs`'s
    pipeline so it wraps everything downstream: a backstop for whatever slips past a
    controller's own precondition checks, turning an unhandled `DbUpdateException` (foreign-key
    or unique-constraint violation, matched by Postgres's `SqlState` via `Npgsql
    .PostgresErrorCodes` — transitively available in the Api project via its `ProjectReference`
    to Infrastructure, which already depends on the `Npgsql.EntityFrameworkCore.PostgreSQL`
    package) or any other exception into a real `409`/`500` response with a readable message,
    instead of an empty body — writes a plain JSON string, matching every controller's own
    `BadRequest("...")`/`Conflict("...")` responses elsewhere in this codebase, so no frontend
    parsing changes were needed for it specifically.
  Frontend: a new `frontend/src/utils/errors.ts` (`extractErrorMessage`) centralizes what had
  already been duplicated ad hoc in a handful of create/update flows
  (`axios.isAxiosError(e) && e.response?.data ? e.response.data : fallback`) but was missing
  from almost every delete flow, which always showed a generic hardcoded string even once the
  backend had a specific reason to give — every `toast.error(...)` catch across
  `EmployeesView`/`EmployeeDetailModal`/`StammdatenView`/`ShiftTypeDetailModal`/
  `HoursReportModal`/`DashboardView`/`ScheduleView`/`ShiftAssignmentModal`/`ShiftSuggestionModal`/
  `AutoFillModal`/`usePlanningActions`/`usePlanningBoard` now goes through it instead, and it
  also covers cases with structurally no backend string (a network failure, a bare 401/403).
  Auditing the existing 409-handling call sites (`ShiftAssignmentModal.vue`'s save/delete,
  `ScheduleView.vue`'s keyboard-Delete path, `usePlanningActions.ts`'s drag-move/publish/copy)
  surfaced a second, sharper bug of the same "wrong message shown" kind, not just a missing
  one: each of those endpoints can 409 for more than one reason (issue #156's optimistic-
  concurrency conflict vs. issue #68's schedule-lifecycle lock vs. issue #82's copy-target
  checks vs. issue #68's publish-validation-errors), but the frontend collapsed all of them into
  whichever single hardcoded message happened to be written for the first case anyone tested —
  so e.g. trying to edit a shift on a schedule that got Archived in the meantime showed "someone
  else changed this, please reload" instead of the true "Schedule is Archived; assignments can
  no longer be edited." Fixed by checking the actual response content (a concurrency conflict's
  message always contains "changed by someone else"; `/publish`'s validation-blocked case is
  the only one of its three 409 sources whose body isn't a plain string) before picking which
  message to show, rather than branching on status code alone. `LoginView.vue`'s login failure
  handler had the same shape of bug for a different reason — it hardcoded "email or password is
  wrong" for every failure, including the "auth" rate limiter's `503` (`429` since the auth rate-limit fix) (10 logins/minute, shared
  across all callers) and any network failure, both of which need their own message instead of
  a misleading credentials one. `ShiftPlanner.IntegrationTests`: a new
  `EmployeeCrudTests.Delete_WithAssignedShift_ReturnsConflictWithActionableMessage` (create an
  employee + shift type + schedule + assignment, delete the employee, assert `409` with a
  message containing "Schicht"/"Dienstplan", assert the employee still exists afterward) — 18
  integration tests total now. Verified end-to-end against a real local Postgres (this
  session's Docker daemon reachable via the same proxy-CA-trust approach documented elsewhere
  in this file, `mcr.microsoft.com/dotnet/sdk:10.0` for build, this machine's local
  `postgresql-16` install + the API run via `dotnet publish`+`dotnet run` in the
  `mcr.microsoft.com/dotnet/aspnet:10.0` runtime image for the database/API): `dotnet build`
  clean, `dotnet test` clean (314/314 unit tests, unaffected — this is controller/middleware-
  level behavior with no ASP.NET Core hosting in that project, same reasoning issue #71/#68
  documented for their own controller-level fixes), and the exact reported scenario
  curl-round-tripped — creating an employee, assigning them a shift, then deleting the employee
  now returns `409` with "Mitarbeiter 'Anna Test' kann nicht gelöscht werden: es ist noch 1
  Schicht im Dienstplan zugewiesen. ..." instead of an empty `500`, the employee is confirmed
  still present afterward, and deleting the shift first lets the employee delete succeed
  (`204`) — plus confirmed the pre-existing duplicate-personnel-number `409` and unknown-id
  `404` behavior is unchanged. The new `ShiftPlanner.IntegrationTests` case itself was not run
  against Testcontainers this session (Docker Hub's cloudfront-backed blob storage was blocked
  by the sandbox's egress policy for both `postgres:16-alpine` and `testcontainers/ryuk:0.9.0`,
  same documented limitation as elsewhere in this file) — it will run for real in CI, which has
  full Docker Hub access; this session verified the identical scenario by hand against a real
  Postgres+API instead. `npm run lint` (0 errors, including a `sonarjs/cognitive-complexity`
  fix on `extractErrorMessage` itself, split into two small helpers to stay under the limit)
  and `npm run build` (`vue-tsc -b` + `vite build`) both clean — the frontend message changes
  were not clicked through in an actual browser this session (verified at the type-check/lint
  level plus the backend behavior they now surface being confirmed for real via curl above).
- **Fix: the delete-confirm dialog stayed open (and blocking) after a failed delete** (no issue
  filed, reported directly — "disabling a member while trying to delete him caused an error").
  Root cause turned out to be frontend-only, not the `EmployeesController.Delete` 409 flow
  itself (verified that already works correctly, backend and frontend, end-to-end — a real
  local Postgres + the API run via `dotnet run`, and a scratch Playwright script against the
  real dev server hitting that real backend, not mocked): every `ConfirmDialog`-driven delete
  handler except one (`usePlanningActions.ts`'s `onArchiveConfirmed`, and `ScheduleView.vue`'s
  `onDeleteAssignmentConfirmed` from issue #80) only cleared its `xxxToDelete` ref — the flag
  controlling the dialog's `v-if` — on the success path, never in the `catch`. So a failed
  delete (e.g. exactly the "still has shifts assigned, deactivate instead?" `409` this
  session's own error-message clarity pass above made specific and actionable) left the
  `ConfirmDialog` open with its fixed `bg-black/60` backdrop still up, silently intercepting
  every click on the page underneath it — a user who read the toast's suggestion to deactivate
  the employee instead of deleting them would click on the row to open `EmployeeDetailModal`
  and nothing would happen, reads as the app being broken/erroring rather than as a dialog they
  still need to dismiss. Reproduced directly this way (a scratch Playwright script driving the
  real dev server against a real local `dotnet run` API + local Postgres, not mocked — create
  an employee with a shift assigned, click delete, confirm, see the `409` toast, then try to
  click the row again to open the edit modal and disable them): the click timed out because the
  still-open `ConfirmDialog`'s backdrop intercepted it. Fixed by moving each handler's
  `xxxToDelete.value = null` (and `ShiftAssignmentModal.vue`'s own `confirmingDelete.value =
  false`, same bug, separate component) into a `finally` block instead of only the success
  path — matching the pattern the two exceptions above already used correctly, so this was a
  missed-elsewhere fix, not a new pattern: `EmployeesView.vue`'s `onDeleteConfirmed` (the
  employee-delete flow the report actually hit), `EmployeeDetailModal.vue`'s
  `onDeleteContractConfirmed`/`onDeleteAbsenceConfirmed`/`onDeleteHoursAdjustmentConfirmed`, and
  `ShiftAssignmentModal.vue`'s `onDeleteConfirmed`. Re-ran the same Playwright script after the
  fix against the same real backend: the dialog now closes on the `409`, the toast still shows
  the full actionable message, and the previously-blocked click on the employee row now opens
  the modal, where unchecking "Aktiv" and saving succeeds cleanly (confirmed via the API too —
  `active: false` persisted). `npm run lint` (0 errors) and `npm run build` (`vue-tsc -b` +
  `vite build`) both clean.
- **Force-delete an employee along with their shift history** (no issue filed, requested
  directly as a follow-up on the fix above — "I had old test user data I wanted to remove and
  don't care about the history"). `EmployeesController.Delete` gains an optional
  `deleteAssignments` query bool (default `false`, so every existing caller keeps the safe
  409-and-suggest-alternatives behavior unchanged): when `true` and the employee has
  `ShiftAssignment`s, those are `RemoveRange`d in the same `SaveChangesAsync` call as the
  `Employee` itself, so EF Core's one implicit transaction covers both — no separate
  `BeginTransactionAsync` needed, same reasoning issue #82's `/copy` already documented for
  atomicity. `AuditSaveChangesInterceptor` still logs each deleted `ShiftAssignment` and the
  `Employee` individually, so "don't care about the Dienstplan history" doesn't mean losing the
  audit trail of what was force-deleted and by whom. Frontend: `EmployeesView.vue`'s
  `onDeleteConfirmed` now also sets a new `employeeToForceDelete` ref when the plain delete
  409s (in addition to still toasting the reason) — a second `ConfirmDialog` ("Mitarbeiter
  endgültig löschen", rose-styled, explicit "Das kann nicht rückgängig gemacht werden." wording)
  offers deleting the employee and their shifts together; confirming calls the same endpoint
  with `?deleteAssignments=true`. Same `ManagerWrite` policy as the plain delete — this doesn't
  need Admin, since a Manager can already delete every one of those shift assignments
  individually via the Dienstplan; the new endpoint parameter is a shortcut for that, not a new
  capability. Verified against a real local Postgres + API (`dotnet run`, same setup as the fix
  above): `dotnet build`/`dotnet test` clean (324/324, unaffected — this is controller-level
  behavior, no `ShiftPlanner.Tests` project has ASP.NET Core hosting, same reasoning issue #71/
  #68 documented for their own controller-level checks), then curl-round-tripped directly — a
  plain `DELETE` on an employee with 2 assignments still 409s with the exact original message,
  `DELETE ?deleteAssignments=true` on the same employee returns `204` and removes both the
  employee and both assignments in one call, and the `AuditLogs` table confirms 3 `Delete` rows
  (`Employee` + 2 `ShiftAssignment`) alongside the original `Create` rows. Then re-verified the
  full UI flow with a scratch Playwright script against that same real backend (not mocked):
  clicking delete on an employee with a shift shows the original confirm dialog → 409 toast →
  the new "Mitarbeiter endgültig löschen" dialog appears automatically → confirming it removes
  the employee, closes the dialog, and the list correctly shows "Keine Mitarbeiter." afterward.
  `npm run lint` (0 errors) and `npm run build` (`vue-tsc -b` + `vite build`) both clean.
- **Dienstplan "Nach Schicht" view** (no issue filed, requested directly — with only a handful
  of shift types but 20+ employees, dragging shift-type chips onto 20+ employee rows was the
  wrong way round; the axes needed swapping) — frontend-only, week-scoped `ScheduleView.vue`
  only (the month-overview grid and `Schedule`'s own server-side shape are both untouched). A
  toggle in `PlanningToolbar.vue` ("Nach Mitarbeiter" / "Nach Schicht") switches between the
  original employee-rows grid (unchanged) and a new axes-swapped layout — **"Nach Schicht" is
  now the default** (`viewMode` initializes to `'shift'`, changed right after this landed, same
  direct request), the better fit for the common few-shift-types/many-employees case; the
  original employee-rows grid is still one click away via the toggle, unchanged otherwise:
  `ShiftPlanningGrid.vue`/`ShiftTypeScheduleRow.vue` render one row per active ShiftType instead
  of per Employee, and a new `EmployeeSidebar.vue` (a scrollable, search/team-filtered panel —
  reusing the same `visibleEmployees` the employee-rows grid already filters, so it stays usable
  with 20+ names) replaces `ShiftPalette.vue` as the drag source; each employee chip carries the
  same Xh/Yh/Übertrag/Lohnkosten readouts `EmployeeScheduleRow.vue` shows per row, since there's
  no employee row left to show them on in this view. Coverage (issue #77) moves from the day
  header into each shift row's own cells (one row is already one shift type, so a per-shift-type
  breakdown in the header would be redundant now).
  `composables/useScheduleDnD.ts`/`useGridKeyboardNav.ts` (issue #80) were both generalized from
  employee-specific to a generic "row id" concept (`data-row-id` replaces `data-employee-id`
  throughout, including `EmployeeScheduleRow.vue`'s own cells) rather than duplicated, since the
  pointer-drag/touch and roving-tabindex-keyboard-nav mechanics themselves don't care what a
  "row" is — a second `useGridKeyboardNav` instance (rows = ShiftTypes) drives the new grid's
  keyboard nav side by side with the original (rows = Employees) instance. A new `'employee'`
  `DragPayload` kind (`employeeDragPayload`) is the sidebar's drag-to-create equivalent of the
  existing `'shiftType'` kind; `usePlanningActions.ts` gained `performShiftDrop` alongside the
  existing `performDrop`, sharing a `reportDropError` helper — dropping an employee chip creates
  an assignment from the target row's ShiftType template (mirroring a shiftType-chip drop in the
  employee-rows view), and dragging an existing assignment chip onto a different ShiftType row
  re-templates its times from the new ShiftType (onto the same row, just a different date, times
  stay as-is — matching how a move in the employee-rows view never resets times either).
  `usePlanningBoard.ts` gained `employeeById`/`assignmentsForShift` (the latter also respecting
  the search/team filter, same as the employee-rows grid hiding filtered-out employees'
  assignments entirely). `focusIssue` (issue #39, jump-to-and-highlight from the validation
  panel) is view-mode-aware: in 'shift' mode it resolves to the assignment's ShiftType row when
  the issue carries a `shiftAssignmentId`, and no-ops for a whole-employee issue with no
  assignment (e.g. `ContractHoursExceeded`) since there's no employee row left to jump to in
  that view. Verified: `npm run lint` (0 errors, including a `sonarjs/cognitive-complexity` fix
  splitting `performShiftDrop` into two smaller helpers) and `npm run build` (`vue-tsc -b` +
  `vite build`) both clean; no backend touched, checked anyway (`dotnet build`/`dotnet test` not
  re-run — no `src/` files changed). Clicked through in real headless Chromium against the dev
  server with `/api/*` mocked at the network layer (same technique this file's other
  frontend-only sessions used): logged in, opened the week view, toggled to "Nach Schicht" and
  confirmed the employee sidebar and both ShiftType rows rendered (including the pre-existing
  assignment showing under its correct shift row), dragged an employee chip from the sidebar
  onto a different day's Frühschicht cell and confirmed the resulting `POST` carried the right
  employeeId/shiftTypeId/date and the ShiftType's own template times, dragged the existing
  assignment chip onto the Spätschicht row (same day) and confirmed the resulting `PUT`
  re-templated its times to Spätschicht's while keeping the same employee and date, then toggled
  back to "Nach Mitarbeiter" and confirmed the original grid still rendered correctly — no
  console errors beyond the pre-existing benign 401 `stores/auth.ts`'s silent-refresh-on-boot
  already produces elsewhere in this file.
- **"Nach Schicht" sidebar: eligibility hints** (no issue filed, requested directly as a
  follow-up on the view above — "you'd only find out via a toast after dropping") —
  `EmployeeSidebar.vue`'s chips gain two static signals so dragging isn't blind: a small dot per
  visible `ShiftType` (dim + ringed when the employee isn't eligible for it — same "empty
  `EligibleShiftTypes` list means unrestricted" rule `EligibilityValidator` itself uses, not a
  new one invented here) and an "Abwesend" badge when the employee is absent on any day of the
  displayed period (reusing `isAbsentOn`, already loaded — no new fetch for that half). Backend
  is still the sole source of truth — dropping on a flagged cell still round-trips through the
  same validators/409s as before, this only surfaces what those would say up front. The
  eligibility half needed new data no batch endpoint returns (`GET /employees` doesn't carry
  it, and `GET /employees/{id}/eligible-shift-types` has no bulk equivalent), so
  `usePlanningBoard.ts` gained `loadEligibility()` — one request per employee, same N+1 shape
  `load()`'s own contracts/absences fetches already use — called **on demand** from
  `ScheduleView.vue`'s `onMounted` (after `load()`, not folded into it) rather than eagerly for
  every `usePlanningBoard` consumer, so `MonthOverviewView.vue` (a separate instance, never
  needs this) doesn't pay for it. Also: the sidebar's own Xh/Yh line now distinguishes
  over-target (rose) from under-target (amber) — previously both were the same amber, and
  over-target is the sharper signal in a view a manager is actively assigning more work from
  (`EmployeeScheduleRow.vue`'s equivalent line in the "Nach Mitarbeiter" grid is untouched).
  Verified: `npm run lint` (0 errors) and `npm run build` (`vue-tsc -b` + `vite build`) both
  clean; no backend touched. Clicked through in real headless Chromium against the dev server
  with `/api/*` mocked (a hand-built scenario: one employee unrestricted, one eligible for only
  one of two shown ShiftTypes, one absent across the displayed week): confirmed the restricted
  employee's dot for the ineligible ShiftType renders dim/ringed with the right title while the
  eligible one renders solid, the unrestricted employee shows both as eligible, the absent
  employee's "Abwesend" badge renders (and doesn't on a non-absent one), and drag-to-create
  still round-trips the correct `POST` body with the hints present — no console errors beyond
  the pre-existing benign 401.
- **Docker/deploy**: `docker-compose.yml` (db/api/firewizz/web) validated with `docker compose config`,
  never actually deployed. No `.env` exists anywhere yet (only `.env.example`).
- **Firewizz request firewall** (no issue filed, requested directly; first real
  [firewizz](https://github.com/mycaravam-crypto/firewizz) integration, its issue #24) — a
  `firewizz` service now sits between `web` (Caddy, `deploy/Caddyfile`'s `/api/*` handler now
  points at `firewizz:8080`) and `api`, forwarding only requests that match an OpenAPI
  allowlist. Networks: `web` on `default`+`firewall`, `firewizz` on `firewall`+`protected`,
  `api` on `protected`+`data`, `db` on `data` — the last three are `internal: true`, so `web`
  can't reach `api`/`db` at all (not even DNS), and `api`/`db` have no outbound internet
  (`api` makes no outbound calls). No firewizz release image exists yet, so Compose builds it
  from a pinned firewizz commit (Git URL build context); bump the SHA there to update.
  **The policy is the Swagger spec**, committed as `deploy/firewizz/openapi.json` and never
  hand-edited: `IntegrationTests/FirewizzPolicyTests` regenerates it from `ISwaggerProvider`
  (no DB needed) and fails when it's stale — regenerate with
  `UPDATE_FIREWIZZ_POLICY=1 dotnet test src/ShiftPlanner.IntegrationTests --filter FirewizzPolicy`.
  Build.yml's `firewizz-policy` job builds the pinned image and runs its offline `check` on the
  committed policy, since firewizz refuses to start on a policy it can't compile (every `/api`
  route would be down after the deploy). Making the spec usable as a policy needed: a schema
  filter (`Api/OpenApi/RecordParameterValidationSchemaFilter`) because Swashbuckle ignores
  `[MaxLength]`/`[Range]`/`[Required]` on positional record parameters (every limit was missing
  from the spec), `SupportNonNullableReferenceTypes()`, `MapType<uint>` (Swashbuckle labels
  `uint` RowVersion as int32, which firewizz enforces), `ApiKeyHeaderOperationFilter` (declares
  the optional `X-Api-Key` header on every operation whose policy accepts the API-key scheme —
  firewizz blocks undeclared headers in enforce mode), and bounds on the few request fields
  that had none (login email/password, employee email, ShiftType color, the list bodies,
  `HoursDelta`). Frontend: both silent-refresh calls now send no body instead of `{}` —
  firewizz blocks a body on an endpoint that declares none, which would have logged everyone
  out every 15 minutes once enforced. `deploy/firewizz/firewizz.toml` starts in
  `mode = "observe"`, which since firewizz #35 is a full learning mode: every request is
  forwarded unchanged and anything enforce would block is logged `would_block` with its reason
  (only transport-level framing/size/time problems are still blocked). Switch to `enforce` once
  `docker compose logs firewizz` shows no `would_block` for real traffic; enforce also stops
  forwarding browser metadata headers (User-Agent, Referer, Accept-Language, Sec-*, firewizz
  #40), none of which the API reads. Verified: unit 324/324, integration 18/18, lint/build
  clean, the pinned image built and `check`ed locally exactly like CI, and the whole stack run
  end-to-end under a separate Compose project (login, silent refresh, reads/writes, filters
  through Caddy→firewizz→api; unknown route/oversized field/injected query value blocked or
  flagged; `web` → `api`/`db` unreachable). Not deployed.
- **Versioning**: same scheme as vanspace3d. `frontend/package.json`'s `version` is shown
  subtly in the app UI (`App.vue`, bottom-right corner) and gets bumped (patch) + committed
  by [deploy/deploy.sh](deploy/deploy.sh) on every deploy — not yet exercised since the
  pipeline hasn't run (issue #4).

## Run it locally

Full stack — db + api via Docker (no local SDK needed), frontend via Vite:

```bash
cp .env.example .env   # fill in a real POSTGRES_PASSWORD / JWT_SIGNING_KEY for local use
docker compose up -d db
docker compose run --rm api dotnet ShiftPlanner.Api.dll --migrate
docker compose run --rm -e SeedUser__Email=admin@shifty.local \
  -e SeedUser__Password=DevAdmin123! -e SeedUser__Role=Admin \
  api dotnet ShiftPlanner.Api.dll --seed-user
docker compose up -d api

cd frontend && npm install && npm run dev   # http://localhost:5173
```

The `api` service in `docker-compose.yml` has no host port mapping (only firewizz talks to it,
over internal networks) — add an untracked `docker-compose.override.yml` (see `.gitignore`)
exposing `api`'s 8080 to a free host port **and adding `api` to the `default` network**
(`networks: [default, protected, data]` — a container only on internal networks can't publish
ports), and point `frontend/vite.config.ts`'s proxy at that same port. `deploy.sh` excludes this
file from the rsync, so it never reaches the server and can't open a firewizz bypass there. Both currently assume **8081** on this machine (8080 was already
taken by an unrelated container) — adjust if that's not your situation.

Backend build/test only:
```bash
docker run --rm -v "$PWD":/src -w /src mcr.microsoft.com/dotnet/sdk:10.0 dotnet build ShiftPlanner.sln
```

## Deploy target

Live at `shifty.vi0lins.de`, same VPS as
[vanspace3d](https://github.com/mycaravam-crypto/vanspace3d), behind that host's existing
shared Caddy instance (not a containerized one). Deploy pipeline is
[.github/workflows/deploy.yml](.github/workflows/deploy.yml) →
[deploy/deploy.sh](deploy/deploy.sh), triggered on push to `main` (one at a time, `concurrency: deploy`) — it bumps
`frontend/package.json`'s patch version, rsyncs the repo to the server, then
`docker compose build && up -d` + runs pending migrations there, and only then commits and pushes
the `Release vX [skip ci]` bump (a failed deploy reverts it) ([issue #4](https://github.com/mycaravam-crypto/shifty/issues/4),
closed).

First-time setup on a fresh target server (already done for `shifty.vi0lins.de`, needed again
only for a new host):

1. GitHub repo secrets: `SHIFTPLANNER_DEPLOY_SSH_KEY`, `SHIFTPLANNER_DEPLOY_HOST`,
   `SHIFTPLANNER_DEPLOY_PATH` (read by `deploy.yml`).
2. `.env` created on the server at `$SHIFTPLANNER_DEPLOY_PATH/.env` (from `.env.example` —
   real `POSTGRES_PASSWORD`/`JWT_SIGNING_KEY`, no local dotnet SDK needed since everything
   runs in the `api` container).
3. One-time host-side Caddy block from [deploy/Caddyfile](deploy/Caddyfile)'s header comment
   (`shifty.vi0lins.de { reverse_proxy 127.0.0.1:8090 }`, then `systemctl reload caddy`) — the
   in-repo Caddyfile only runs *inside* the `web` container and has no TLS/public exposure of
   its own.
4. DNS: `shifty.vi0lins.de` → the server.
5. Push to `main` (or run `deploy/deploy.sh` manually with `SHIFTPLANNER_DEPLOY_HOST`/`_PATH`
   set) — first run needs `docker compose run --rm api dotnet ShiftPlanner.Api.dll --migrate`
   and `--seed-user` on the server once, same as the local dev steps above, since a fresh DB
   has no schema or Staff accounts yet.

## Visual design

Frontend should look and feel like the other two apps in this account —
[pm-tool2](https://github.com/mycaravam-crypto/pm-tool2) ("ChronosPM", Vue) and
[vanspace3d](https://github.com/mycaravam-crypto/vanspace3d) (vanilla+Tailwind). Both share
one dark, glassy design system; pull up their source directly for real component code
(`client/src/components/*.vue` in pm-tool2, `prototype/index.html` in vanspace3d) rather than
re-deriving patterns from scratch. Tokens pulled from both:

- **Theme**: dark-only, near-black base (pm-tool2 `#080a0f`, vanspace3d `#0f172a`), body
  background is a subtle radial gradient toward the accent color, not a flat fill.
- **Panels**: `bg-[#11141c]`/`#121620`-ish solids or a `.glass` gradient-+-blur variant,
  `border border-white/8` (10% on inputs), `rounded-lg`/`rounded-xl`/`rounded-2xl` by size
  (button → panel → modal).
- **Accent**: blue→indigo/violet gradient for primary actions (pm-tool2 leans violet,
  vanspace3d leans blue — either reads as "this family," pick one and stay consistent).
  Semantic colors on top: emerald = success/positive, amber = warning, red/rose = destructive.
- **Typography**: Inter (body/UI), JetBrains Mono for numeric readouts — vanspace3d uses it
  for dimensions, this app's natural fit is hour totals/shift times (`08:00–16:30`, `32h/36h`).
  Section eyebrows are `text-[10px] uppercase tracking-wider font-bold text-slate-500`.
- **Icons**: `@lucide/vue` (pm-tool2 used `lucide-vue-next`, now deprecated upstream in favor
  of this) — reuse it rather than adding a second icon set.
- **Chrome**: thin custom scrollbars (`rgba(255,255,255,.14)` thumb), `focus-visible` rings in
  the accent color on every interactive element, `transition-colors` on hover states, modals as
  a fixed `bg-black/60 backdrop-blur` overlay + centered panel (see pm-tool2's `ModalShell.vue`).
- **App shell**: fixed-width sidebar (pm-tool2: `w-72`, dark, own border) + flex-1 content
  area — maps well onto this app's Mitarbeiter-list-as-sidebar + Wochenplanung-as-main-content
  shape from readme.md §15.

Applied at the shell level (`components/AppShell.vue`, `views/Login/LoginView.vue`,
`views/Employees/EmployeesView.vue`) and now `views/Schedule/ScheduleView.vue` — sidebar, glass
panels, gradient buttons, Inter. The `components/ModalShell.vue` pattern (fixed `bg-black/60
backdrop-blur` overlay, centered glass panel) is reused by both
`views/Employees/EmployeeDetailModal.vue` and `views/Schedule/ShiftAssignmentModal.vue`.
JetBrains Mono (`font-mono`) is now in real use for shift times and the Wochenansicht's hour
totals. `SettingsView` still picks up the theme via the shell but has no real content to style
yet. Issue #5 is closed; any further component-level parity work (e.g. Teams/ShiftTypes UI)
would be a new issue.
