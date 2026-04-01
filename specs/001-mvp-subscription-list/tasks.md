# Tasks: MVP RSS Subscription List

**Input**: Design documents from `/specs/001-mvp-subscription-list/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize solution, projects, and baseline tooling for MVP delivery.

- [x] T001 Create solution file at RSSFeedReader.sln
- [x] T002 Create backend Web API project at backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
- [x] T003 Create frontend Blazor WebAssembly project at frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
- [x] T004 [P] Add backend and frontend projects to solution in RSSFeedReader.sln
- [x] T005 [P] Add baseline SDK settings and analyzer configuration in Directory.Build.props

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Build core architecture, contracts, and safety boundaries required before any user story work.

**⚠️ CRITICAL**: No user story implementation starts before this phase is complete.

- [x] T006 Implement API startup pipeline and endpoint registration in backend/RSSFeedReader.Api/Program.cs
- [x] T007 [P] Define subscription domain models and DTO contracts in backend/RSSFeedReader.Api/Models/SubscriptionModels.cs
- [x] T008 [P] Create subscription state service boundary interface and implementation in backend/RSSFeedReader.Api/Services/SubscriptionService.cs
- [x] T009 Configure frontend API client registration from configuration in frontend/RSSFeedReader.UI/Program.cs
- [x] T010 [P] Configure frontend API base URL in frontend/RSSFeedReader.UI/wwwroot/appsettings.json
- [x] T011 [P] Configure CORS and local origin policy in backend/RSSFeedReader.Api/Program.cs
- [x] T012 Remove template pages and conflicting routes in frontend/RSSFeedReader.UI/Pages/Home.razor

**Checkpoint**: Foundation complete. User stories can be implemented independently.

---

## Phase 3: User Story 1 - Add Subscription by URL (Priority: P1) 🎯 MVP

**Goal**: User can submit a non-empty URL and create a subscription entry.

**Independent Test**: Submit a non-empty URL and verify it appears immediately as a new entry.

### Tests for User Story 1

- [x] T013 [P] [US1] Add contract test for POST /api/subscriptions 201 behavior in tests/contract/subscriptions-post-contract.test.http
- [x] T014 [P] [US1] Add backend integration test for add-subscription journey in backend/RSSFeedReader.Api/Tests/Integration/AddSubscriptionTests.cs
- [x] T015 [P] [US1] Add frontend component test for add action interaction in frontend/RSSFeedReader.UI/Tests/SubscriptionsAddTests.cs

### Implementation for User Story 1

- [x] T016 [P] [US1] Implement AddSubscription request validation and mapping in backend/RSSFeedReader.Api/Endpoints/SubscriptionsEndpoints.cs
- [x] T017 [US1] Implement create-subscription behavior in service boundary in backend/RSSFeedReader.Api/Services/SubscriptionService.cs
- [x] T018 [US1] Implement POST /api/subscriptions endpoint response contract in backend/RSSFeedReader.Api/Endpoints/SubscriptionsEndpoints.cs
- [x] T019 [P] [US1] Implement add-subscription API client method in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs
- [x] T020 [US1] Implement add-subscription form and submit workflow in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
- [x] T021 [US1] Add UI state update after successful add action in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor.cs

**Checkpoint**: US1 is fully functional and independently testable.

---

## Phase 4: User Story 2 - View Current Subscription List (Priority: P2)

**Goal**: User can view full in-session subscription list, including empty state.

**Independent Test**: Add multiple subscriptions and verify list reflects all entries in insertion order.

### Tests for User Story 2

- [x] T022 [P] [US2] Add contract test for GET /api/subscriptions 200 behavior in tests/contract/subscriptions-get-contract.test.http
- [x] T023 [P] [US2] Add backend integration test for list ordering behavior in backend/RSSFeedReader.Api/Tests/Integration/ListSubscriptionsTests.cs
- [x] T024 [P] [US2] Add frontend component test for list and empty state rendering in frontend/RSSFeedReader.UI/Tests/SubscriptionsListTests.cs

### Implementation for User Story 2

- [x] T025 [US2] Implement list-subscriptions query in service boundary in backend/RSSFeedReader.Api/Services/SubscriptionService.cs
- [x] T026 [US2] Implement GET /api/subscriptions endpoint response in backend/RSSFeedReader.Api/Endpoints/SubscriptionsEndpoints.cs
- [x] T027 [P] [US2] Implement list-subscriptions API client method in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs
- [x] T028 [US2] Implement subscription list rendering and insertion-order display in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
- [x] T029 [US2] Implement explicit empty-list state UI in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: US1 and US2 both work independently.

---

## Phase 5: User Story 3 - Basic Input Safety for Add Flow (Priority: P3)

**Goal**: Empty or whitespace-only submissions are blocked and do not create entries.

**Independent Test**: Submit empty/whitespace input and verify no new subscription is added.

### Tests for User Story 3

- [x] T030 [P] [US3] Add contract test for POST /api/subscriptions 400 behavior in tests/contract/subscriptions-post-validation-contract.test.http
- [x] T031 [P] [US3] Add backend integration test for empty and whitespace rejection in backend/RSSFeedReader.Api/Tests/Integration/AddSubscriptionValidationTests.cs
- [x] T032 [P] [US3] Add frontend component test for blocked empty submit in frontend/RSSFeedReader.UI/Tests/SubscriptionsValidationTests.cs

### Implementation for User Story 3

- [x] T033 [US3] Implement trim-and-reject validation rule in backend/RSSFeedReader.Api/Services/SubscriptionService.cs
- [x] T034 [US3] Return ProblemDetails for invalid add requests in backend/RSSFeedReader.Api/Endpoints/SubscriptionsEndpoints.cs
- [x] T035 [US3] Implement frontend submit guard for empty and whitespace values in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor.cs
- [x] T036 [US3] Implement user-visible validation message behavior in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: All user stories are independently functional and testable.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final quality gates, docs alignment, and cross-story verification.

- [x] T037 [P] Update API behavior and error examples in specs/001-mvp-subscription-list/contracts/subscriptions.openapi.yaml
- [x] T038 Run full build and test verification commands documented in specs/001-mvp-subscription-list/quickstart.md
- [x] T039 [P] Capture quality gate evidence and manual verification notes in specs/001-mvp-subscription-list/quickstart.md
- [x] T040 [P] Update implementation completion notes for this feature in specs/001-mvp-subscription-list/plan.md

---

## Dependencies & Execution Order

### Phase Dependencies

- Phase 1 (Setup): No dependencies.
- Phase 2 (Foundational): Depends on Phase 1 and blocks all user stories.
- Phase 3 (US1): Depends on Phase 2.
- Phase 4 (US2): Depends on Phase 2; can run in parallel with US1 after foundation, but priority order recommends US1 first.
- Phase 5 (US3): Depends on Phase 2; can run in parallel with US1 and US2 after foundation, but priority order recommends after US1/US2 baseline.
- Phase 6 (Polish): Depends on completion of selected user stories.

### User Story Dependencies

- US1 (P1): No dependency on other stories after foundational phase.
- US2 (P2): Depends on shared subscription state and API client setup from foundational phase; functionally independent of US1 delivery.
- US3 (P3): Depends on shared add endpoint and UI form flow; can be validated independently as input-safety behavior.

### Within Each User Story

- Tests before implementation and confirm failing behavior first.
- Service/domain behavior before endpoint wiring.
- API client integration before UI interaction wiring.
- Story-level checkpoint validation before progressing.

## Parallel Opportunities

- Setup: T004 and T005 can run in parallel after T001-T003.
- Foundational: T007, T008, T010, and T011 can run in parallel once T006 starts skeleton setup.
- US1: T013, T014, and T015 can run in parallel.
- US2: T022, T023, and T024 can run in parallel.
- US3: T030, T031, and T032 can run in parallel.
- Polish: T037, T039, and T040 can run in parallel while T038 executes final verification.

---

## Parallel Example: User Story 1

- Run T013, T014, and T015 together (contract, integration, and component tests).
- Run T016 and T019 together (backend mapping and frontend API client).

## Parallel Example: User Story 2

- Run T022, T023, and T024 together (contract, integration, and component tests).
- Run T027 in parallel with T025 and T026 once interfaces are stable.

## Parallel Example: User Story 3

- Run T030, T031, and T032 together (validation-focused tests).
- Run T034 and T035 in parallel after T033 defines validation rule behavior.

---

## Implementation Strategy

### MVP First (US1 only)

1. Complete Phase 1 and Phase 2.
2. Deliver Phase 3 (US1).
3. Validate US1 independently and demo add-subscription value.

### Incremental Delivery

1. Foundation complete (Phase 1 + 2).
2. Deliver US1 (P1) and validate.
3. Deliver US2 (P2) and validate list behavior independently.
4. Deliver US3 (P3) and validate safety behavior independently.
5. Finish with Phase 6 polish and quality evidence.

### Suggested Team Parallelization

1. Developer A: Backend service and endpoints tasks.
2. Developer B: Frontend page and API client tasks.
3. Developer C: Contract and integration/component tests.

This split maximizes parallel [P] tasks while preserving story independence.
