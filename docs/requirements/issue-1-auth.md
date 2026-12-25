# Issue 1: Authentication and Customer-Owned Orders

## Goal

Require trusted OIDC/JWT authentication and prevent one customer from creating,
reading, listing, or cancelling another customer's orders.

## Authentication Requirements

- Protect every `/orders` endpoint with a bearer access token issued by an
  externally configured OIDC provider.
- Read the provider URL from `Authentication:Authority` and the expected
  audience from `Authentication:Audience`.
- Require an absolute HTTPS authority and a non-empty audience. Fail startup
  when either setting is absent or invalid; do not silently disable
  authentication.
- Validate the token signature, issuer, audience, and expiration using the
  provider's trusted metadata and signing keys.
- Do not mint tokens, accept unsigned tokens, trust a raw customer-ID header,
  or add a production bypass for authentication.
- Use the validated JWT `sub` claim as the customer ID. Require exactly one
  non-empty `sub`; reject an authenticated identity without one or with
  multiple subject claims.

## Ownership and HTTP Requirements

- Derive the new order's owner from the validated `sub`, never from request
  data. The create request contains product `lines`; a supplied `customerId`
  must not change the stored owner.
- Scope list results, including filtered results, to the authenticated
  customer's orders.
- A `customerId` query parameter may further narrow the caller's results; it
  must never reveal another customer's orders.
- Return `404 Not Found` for reads and cancellations of both unknown orders and
  orders owned by another customer.
- Do not mutate an order when a non-owner attempts cancellation.
- Anonymous requests return `401 Unauthorized`. An authenticated token without
  exactly one non-empty `sub` is forbidden (`403 Forbidden`).
- Preserve the existing order validation and status-filter behavior.

## Required Verification and Documentation

- Test anonymous access to every order operation.
- Test missing and duplicate subjects, server-derived ownership despite a
  spoofed request `customerId`, owner-scoped listing, cross-customer `404`
  responses, and unchanged order state after a rejected cancellation.
- Exercise JWT bearer validation with controlled test keys for valid tokens
  and invalid signature, issuer, audience, and expiration. Test keys must stay
  in test code and must not be used by production.
- Update `[ProducesResponseType]`, OpenAPI-visible request/response behavior,
  README configuration guidance, and authenticated `OrderApi.http` examples.
- Run `dotnet test OrderManagement.slnx` and `dotnet build
  OrderManagement.slnx`.

## Provider Integration Boundary

Automated tests with a controlled signing key verify local bearer-token
validation behavior, not integration with a real identity provider. Before
production use, configure the intended provider and verify its discovery
metadata, issuer, audience, signing-key rotation, and a real issued access
token. Never commit provider credentials or real tokens.
