# Phase 0 Research: MVP RSS Subscription List

## Decision 1: Expose Minimal REST Endpoints for Add/List

- Decision: Use two backend endpoints for MVP contract: `POST /api/subscriptions` (add) and `GET /api/subscriptions` (list).
- Rationale: Matches required user flows directly, keeps API surface minimal, and preserves compatibility for future Extended-MVP expansion.
- Alternatives considered:
  - Single combined endpoint with action parameter: rejected due to weaker contract clarity.
  - UI-only in-memory state without backend API: rejected because stakeholder stack explicitly requires Web API + Blazor separation.

## Decision 2: Keep Subscription State in a Dedicated In-Memory Service

- Decision: Maintain subscription collection in a backend service boundary (for example `SubscriptionService`) with insertion-order preservation.
- Rationale: Satisfies MVP in-memory requirement while preventing state logic from leaking into endpoint handlers or frontend pages.
- Alternatives considered:
  - Store directly in endpoint static fields: rejected due to poor testability and maintainability.
  - Add database now (EF Core + SQLite): rejected because persistence is explicitly out of MVP scope.

## Decision 3: Validate Only Non-Empty Input, Defer URL Reachability/Format Validation

- Decision: Accept any non-empty trimmed string as subscription URL input; reject empty/whitespace-only input.
- Rationale: Aligns with stakeholder MVP speed objective and explicit "no validation of feed URLs" guidance while still preventing useless entries.
- Alternatives considered:
  - Full URI format and network validation: rejected as Extended-MVP/post-MVP concern.
  - No validation at all: rejected because blank entries reduce usability and violate spec FR-002.

## Decision 4: Treat Input as Untrusted for Rendering Safety

- Decision: Persist/display subscription value as plain text only, without rendering as HTML/markup.
- Rationale: Satisfies constitution "Security by Default" and spec FR-SEC while preserving MVP simplicity.
- Alternatives considered:
  - Render raw HTML from user input: rejected as unsafe.
  - Introduce rich sanitization library now: rejected as unnecessary for plain-text MVP display.

## Decision 5: Quality Gate Strategy for MVP

- Decision: Require build pass, static analysis/lint pass, API tests for add/list behavior, and UI/component tests for input/list interactions.
- Rationale: Aligns with constitution quality gates and ensures independently testable user stories.
- Alternatives considered:
  - Manual-only testing: rejected for weak regression protection.
  - Heavy end-to-end-only suite: rejected for slower feedback and MVP overhead.

## Decision 6: External Interface Contract Format

- Decision: Document API contract as OpenAPI YAML under `contracts/`.
- Rationale: Provides explicit, versionable request/response behavior and contract discipline for backend/frontend integration.
- Alternatives considered:
  - Markdown-only prose contract: rejected because less precise and harder to verify.
  - No formal contract artifact: rejected due to constitution API/UI contract requirement.
