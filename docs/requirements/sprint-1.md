# Sprint 1: Filter Orders by Customer ID

## Goal

Let a caller narrow `GET /orders` results to one exact customer ID.

## Scope

- Add the optional `customerId` query parameter to `GET /orders`.
- Preserve the API's existing order response format and ordering.
- Keep filtering in the service layer.
- This filter must not grant access to data the caller is otherwise not
  authorized to see. Apply [Issue 1 authentication and ownership
  requirements](issue-1-auth.md) when that security scope is in effect.

## Acceptance Criteria

- **S1-AC1:** Omitting `customerId` does not apply a customer-ID filter; return
  all orders visible to the caller.
- **S1-AC2:** A supplied ID matches exactly and case-sensitively using ordinal
  comparison.
- **S1-AC3:** A supplied empty or whitespace-only `customerId` returns
  `400 Bad Request` with validation details.
- **S1-AC4:** An ID with no matches returns `200 OK` and an empty collection.
- **S1-AC5:** The filter preserves the existing order placement ordering.

## Required Verification and Documentation

- Cover exact matches, case differences, omitted filter, no matches, and blank
  input with focused tests.
- Keep the controller's OpenAPI response metadata accurate.
- Update the README and `OrderApi.http` example if the request contract changes.
- Run `dotnet test OrderManagement.slnx`.

## Out of Scope

- Partial, fuzzy, or case-insensitive customer-ID matching.
- Pagination or sorting controls.
- Authorization changes; see [Issue 1](issue-1-auth.md).
