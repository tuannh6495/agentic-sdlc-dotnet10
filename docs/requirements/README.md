# Product Requirements Index

These files are the source of truth for approved feature behavior. Before
implementing or changing behavior, read this index and every requirement file
that applies to the task. Keep the existing acceptance criteria intact unless
the user approves a requirement change.

| Requirement | Scope |
|-------------|-------|
| [Sprint 1: Customer ID filter](sprint-1.md) | Optional exact `customerId` filtering for `GET /orders` |
| [Sprint 2: Status filter](sprint-2.md) | Optional `status` filtering, combinable with the Sprint 1 filter |
| [Issue 1: Authentication and order ownership](issue-1-auth.md) | OIDC/JWT authentication and customer-scoped order access |

If a task has no matching requirement, or a requirement is missing or
ambiguous, stop and ask the user to define or approve it before changing code.
Do not invent acceptance criteria. When a change spans multiple requirements,
read all of them and preserve their combined behavior.
