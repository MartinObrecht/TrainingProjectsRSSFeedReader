# Quickstart: MVP RSS Subscription List

## Goal

Implement and verify MVP subscription add/list behavior using ASP.NET Core Web API + Blazor WebAssembly, with in-memory backend state and no feed retrieval.

## Prerequisites

- .NET 8 SDK installed
- Local ports aligned across backend launch settings, frontend launch settings, and frontend API base URL configuration
- CORS configured to allow the frontend origin

## Implementation Steps

1. Scaffold backend project under `backend/RSSFeedReader.Api` and frontend project under `frontend/RSSFeedReader.UI` if not present.
2. Frontend template cleanup (required before feature pages): remove default template pages/routes that conflict with MVP routes.
3. Implement backend subscription state boundary (in-memory service) and DTOs.
4. Implement API contract endpoints:
   - `POST /api/subscriptions`
   - `GET /api/subscriptions`
5. Implement frontend subscription page:
   - URL input + add action
   - current-session subscription list rendering
   - empty/whitespace submit prevention feedback
6. Verify behavior against acceptance scenarios in spec.

## Required Quality Gates

Run these gates before merge:

1. Build gate:
   - `dotnet build`
2. Static analysis/lint gate:
   - `dotnet format --verify-no-changes` (or equivalent analyzer-enabled check)
3. Test gate:
   - unit/integration tests for backend add/list and empty-input handling
   - UI/component tests for add flow and list refresh visibility

## Manual Verification Checklist

1. Start backend and frontend on configured localhost ports.
2. Add a non-empty URL and verify immediate list update.
3. Add a second non-empty URL and verify insertion order.
4. Submit empty input and whitespace-only input; verify no entry is added.
5. Restart app/session and verify in-memory state reset is observable.

## Out of Scope Guardrails

Do not add in this feature:

- Feed fetching/parsing
- Item display or refresh
- Persistence/database storage
- Background polling
- Subscription removal

## Verification Evidence (2026-03-31)

- Build gate executed: `dotnet build RSSFeedReader.sln` (pass)
- Static analysis/format gate executed: `dotnet format --verify-no-changes RSSFeedReader.sln` (pass)
- Backend integration tests executed: `dotnet test backend/RSSFeedReader.Api/Tests/Integration/RSSFeedReader.Api.IntegrationTests.csproj` (pass, 4 tests)
- Frontend component tests executed: `dotnet test frontend/RSSFeedReader.UI/Tests/RSSFeedReader.UI.ComponentTests.csproj` (pass, 5 tests)

Manual verification notes:

- Add flow: non-empty URL adds subscription and updates list immediately.
- List flow: multiple subscriptions remain in insertion order.
- Validation flow: empty/whitespace submissions do not create entries and display validation message.
