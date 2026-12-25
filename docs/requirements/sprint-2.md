# Sprint 2: Filter Orders by Status

## Goal

Let a caller narrow `GET /orders` results by lifecycle status, while retaining
the Sprint 1 customer-ID filter.

## Scope

- Add the optional `status` query parameter to `GET /orders`.
- Accept only the exact, case-sensitive values `Pending` and `Cancelled`.
- Apply `customerId` and `status` together as AND filters.
- Retain the Sprint 1 customer-ID behavior in
  [sprint-1.md](sprint-1.md).
- Do not let either filter broaden the caller's authorized data; see
  [Issue 1](issue-1-auth.md).

## Acceptance Criteria

- **S2-AC1:** Omitting `status` does not filter by status.
- **S2-AC2:** `Pending` and `Cancelled` each return only orders with that exact
  status.
- **S2-AC3:** An empty, whitespace-only, unknown, incorrectly cased, numeric,
  or comma-separated status returns `400 Bad Request` with validation details.
- **S2-AC4:** When both filters are supplied, every result matches both the
  exact customer ID and the selected status.
- **S2-AC5:** A valid filter combination with no matches returns `200 OK` and
  an empty collection.
- **S2-AC6:** Existing Sprint 1 validation, matching, and ordering behavior
  remains unchanged.

## Required Verification and Documentation

- Test both supported statuses, invalid values, each filter independently,
  combined filters, and no-match results.
- Keep the controller's OpenAPI response metadata accurate.
- Update the README and `OrderApi.http` example when behavior or request
  contracts change.
- Run `dotnet test OrderManagement.slnx`.

## Out of Scope

- Adding new order statuses.
- Case-insensitive or multi-status queries.
- Pagination or sorting controls.
