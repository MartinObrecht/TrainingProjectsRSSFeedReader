# Data Model: MVP RSS Subscription List

## Entity: SubscriptionEntry

- Purpose: Represents one user-submitted feed subscription in the current app session.
- Fields:
  - `id` (string or GUID): Stable identifier for UI keys and response consistency.
  - `url` (string): User-provided feed reference text; stored as submitted after trim normalization.
  - `addedAtUtc` (datetime): Timestamp when the subscription was accepted.
  - `displayOrder` (integer): Monotonic insertion order used for deterministic list rendering.
- Validation Rules:
  - `url` MUST be non-empty after trimming whitespace.
  - Maximum length SHOULD be bounded for safety (exact limit implementation-defined in tasks).
- State Rules:
  - Created on successful add action.
  - Immutable for MVP (no edit/remove behavior).

## Aggregate: SubscriptionList

- Purpose: Session-scoped collection of `SubscriptionEntry` displayed to the user.
- Constraints:
  - Preserves insertion order.
  - Exists in-memory only for MVP.
  - Duplicate URLs are allowed unless later scope changes define deduplication.
- Lifecycle:
  - Starts empty at app session start.
  - Grows via add operations.
  - Resets when application process/session restarts.

## API DTOs

## AddSubscriptionRequest
- `url` (string, required)

## AddSubscriptionResponse
- `subscription` (SubscriptionEntry)

## ListSubscriptionsResponse
- `subscriptions` (array of SubscriptionEntry in insertion order)

## Relationship Notes

- `SubscriptionList` is a collection boundary that owns multiple `SubscriptionEntry` items.
- Frontend displays DTO-projected `SubscriptionEntry` values; backend owns authoritative state.
