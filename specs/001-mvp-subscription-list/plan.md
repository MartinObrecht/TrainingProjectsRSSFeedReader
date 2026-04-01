# Implementation Plan: MVP RSS Subscription List

**Branch**: `[001-mvp-subscription-list]` | **Date**: 2026-03-31 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-mvp-subscription-list/spec.md`

## Summary

Deliver a strict-MVP subscription management slice for a single local user: add a feed URL and immediately display the in-session subscription list, with no feed fetching/parsing or persistence. The technical approach uses an ASP.NET Core Web API backend for add/list subscription operations and a Blazor WebAssembly frontend for input/list UX, while preserving clear backend/frontend boundaries for future Extended-MVP expansion.

## Technical Context

**Language/Version**: C# 12 on .NET 8  
**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly  
**Storage**: In-memory subscription collection (session-scoped)  
**Testing**: xUnit for unit/integration tests; bUnit (or equivalent component tests) for Blazor UI behavior  
**Target Platform**: Local development on Windows/macOS/Linux (localhost backend + frontend)  
**Project Type**: Web application (frontend + backend)  
**Performance Goals**: 95% of successful add actions reflected in list within 1 second in local dev conditions  
**Constraints**: MVP-only scope (add/list); no feed retrieval/parsing; no persistence; no background jobs  
**Scale/Scope**: Single-user local proof-of-concept; low-volume interaction during one app session

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] Security by Default: Untrusted input boundary is the subscription URL text from UI/API; plan enforces non-empty trim validation, safe rendering (no active-content execution), and no trust in user-provided content.
- [x] Maintainability Through Clarity: Backend handles subscription state/API contract; frontend handles interaction/rendering only; responsibilities are explicitly separated.
- [x] Testable Code Quality Gates: Planned verification includes build, static analysis/lint, unit/integration tests for API behavior, and UI/component tests for add/list flows.
- [x] API and UI Contract Discipline: Add/list API and UI interaction contracts are documented in `contracts/`; behavior changes require contract update + tests.
- [x] MVP Scope Control: Scope limited to add/list subscriptions in-memory; feed fetching, persistence, deletion, and polling are explicitly deferred.

## Project Structure

### Documentation (this feature)

```text
specs/001-mvp-subscription-list/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── subscriptions.openapi.yaml
└── tasks.md
```

### Source Code (repository root)

```text
backend/
└── RSSFeedReader.Api/
    ├── Program.cs
    ├── Endpoints/
    ├── Services/
    ├── Models/
    └── Tests/

frontend/
└── RSSFeedReader.UI/
    ├── Pages/
    ├── Components/
    ├── Services/
    ├── wwwroot/
    └── Tests/

tests/
├── integration/
└── contract/
```

**Structure Decision**: Web application split (`backend/` + `frontend/`) is selected to align with stakeholder-defined stack and constitution boundaries. API contract and UI behavior evolve independently while remaining coordinated by explicit contracts and tests.

## Phase 0 Research Output

See [research.md](./research.md) for decisions on API style, in-memory state handling, validation/sanitization posture, and test strategy.

## Phase 1 Design Output

- Data model: [data-model.md](./data-model.md)
- API contract: [contracts/subscriptions.openapi.yaml](./contracts/subscriptions.openapi.yaml)
- Developer quickstart: [quickstart.md](./quickstart.md)

## Post-Design Constitution Re-Check

- [x] Security by Default re-checked: Contract constrains input, response payload is plain data, and UI rendering remains non-executable text.
- [x] Maintainability Through Clarity re-checked: `SubscriptionService` boundary owns list state; endpoints/pages remain orchestration-only.
- [x] Testable Code Quality Gates re-checked: quickstart includes required quality gates and pass expectations.
- [x] API and UI Contract Discipline re-checked: OpenAPI contract defines request/response and status behavior; UI behavior documented and testable.
- [x] MVP Scope Control re-checked: No extended features introduced in data model, contracts, or quickstart.

## Complexity Tracking

No constitutional violations or complexity exceptions identified for this feature.

## Implementation Completion Notes

- MVP add/list subscriptions implemented with strict in-memory scope.
- API endpoints delivered:
    - `POST /api/subscriptions` with `201` on success and `400 ProblemDetails` on invalid input.
    - `GET /api/subscriptions` returning insertion-ordered subscriptions.
- Frontend delivered:
    - Root subscriptions page with add form, empty state, list rendering, and validation message handling.
    - API base URL configuration via `wwwroot/appsettings.json`.
- Test evidence recorded in `quickstart.md` and automated suites passing for backend integration and frontend component behaviors.
