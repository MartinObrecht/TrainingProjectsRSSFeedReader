<!--
Sync Impact Report
- Version change: template-placeholder -> 1.0.0
- Modified principles:
	- placeholder-principle-1 -> I. Security by Default
	- placeholder-principle-2 -> II. Maintainability Through Clarity
	- placeholder-principle-3 -> III. Testable Code Quality Gates
	- placeholder-principle-4 -> IV. API and UI Contract Discipline
	- placeholder-principle-5 -> V. MVP Scope Control and Incremental Evolution
- Added sections:
	- Operational Constraints
	- Delivery Workflow & Quality Gates
- Removed sections:
	- None
- Templates requiring updates:
	- ✅ updated: .specify/templates/plan-template.md
	- ✅ updated: .specify/templates/spec-template.md
	- ✅ updated: .specify/templates/tasks-template.md
	- ✅ no action needed: .specify/templates/commands/*.md (directory not present)
	- ✅ no action needed: README.md, docs/quickstart.md (files not present)
- Deferred follow-up TODOs:
	- None
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security by Default
All code changes MUST avoid introducing known security risks, even in MVP mode.
Input accepted from users, feeds, or configuration MUST be treated as untrusted data and
validated at trust boundaries before use in API, UI rendering, or persistence layers.
The project MUST not render external HTML content without explicit sanitization and MUST
use least-privilege defaults for CORS, configuration exposure, and logging.
Rationale: MVP scope is intentionally small, but insecure defaults become expensive
technical debt when Extended-MVP and post-MVP features add network and content handling.

### II. Maintainability Through Clarity
Code MUST be simple to read, review, and modify by another developer without hidden
context. Each module/class MUST have a single, explicit responsibility, and naming MUST
reflect business intent (subscription management, feed refresh, item display).
Feature code MUST preserve clear separation between backend API concerns and frontend UI
concerns; cross-layer coupling and duplicated business logic are prohibited.
Rationale: The roadmap requires incremental growth from MVP to Extended-MVP, which is only
sustainable if changes remain localized and understandable.

### III. Testable Code Quality Gates
Every non-trivial change MUST include verification evidence appropriate to scope:
unit tests for domain logic, integration/API tests for backend endpoints, and UI/component
or interaction tests for user-facing flows when behavior changes. Build, lint, and tests
MUST pass before merge. If a test is intentionally deferred, the PR MUST include a tracked
justification and follow-up task.
Rationale: Explicit quality gates protect development speed by catching regressions early
and preserving confidence during incremental delivery.

### IV. API and UI Contract Discipline
API contracts and UI behavior contracts MUST be explicit and version-aware. Any change to
request/response shape, route behavior, state transition, or displayed user message MUST be
documented in feature specs and validated in tests. Breaking contract changes MUST include
migration notes or compatibility handling before merge.
Rationale: The project has independently evolving frontend and backend components that rely
on stable interfaces to avoid hidden runtime failures.

### V. MVP Scope Control and Incremental Evolution
Work MUST implement the smallest slice that satisfies current scope and acceptance
criteria. MVP deliverables MUST remain limited to subscription add/list behavior unless a
documented scope amendment is approved. Extended-MVP and post-MVP capabilities (feed
fetching, persistence, background polling) MUST be added incrementally with preserved
backward behavior for completed user flows.
Rationale: Strict scope control keeps delivery predictable while enabling safe growth.

## Operational Constraints

- Primary stack MUST remain ASP.NET Core Web API (backend) and Blazor WebAssembly
	(frontend) unless an approved architectural decision supersedes it.
- MVP storage MAY remain in-memory; when persistence is introduced, data access MUST be
	isolated behind a service/repository boundary and covered by tests.
- Configuration values (ports, API base URL, origins) MUST be externalized and consistent
	across launch settings, frontend configuration, and CORS policy.
- Logging MUST exclude secrets and sensitive data; diagnostics SHOULD be actionable enough
	to resolve local integration issues without exposing private information.

## Delivery Workflow & Quality Gates

1. Define work in spec artifacts with explicit acceptance scenarios and edge cases.
2. Pass Constitution Check in planning before implementation begins.
3. Implement by prioritized user story slices (P1 first), keeping each slice independently
	 testable and demonstrable.
4. Require code review for all merges; reviews MUST verify security implications,
	 maintainability impact, and test evidence.
5. Before merge, local quality gate MUST pass: build success, static analysis/lint success,
	 and test suite appropriate to the changed scope.

## Governance
This constitution overrides informal practices when conflicts arise.
Amendments require: (a) documented rationale, (b) explicit template impact review,
and (c) semantic version update according to governance policy.

Versioning policy for this constitution:
- MAJOR: Removal/redefinition of a core principle or governance rule that changes
	compliance expectations.
- MINOR: Addition of a principle/section or materially expanded mandatory guidance.
- PATCH: Clarifications, wording improvements, or non-semantic corrections.

Compliance review expectations:
- Every implementation plan MUST include a Constitution Check with pass/fail criteria.
- Every pull request review MUST confirm conformance or include approved, tracked
	exceptions.
- Periodic review cadence SHOULD occur at each milestone boundary (MVP,
	Extended-MVP, post-MVP planning).

**Version**: 1.0.0 | **Ratified**: 2026-03-31 | **Last Amended**: 2026-03-31
