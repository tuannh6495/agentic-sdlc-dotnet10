# OrderManagement API

ASP.NET Core Web API on .NET 10 used as the reference project for agentic AI in the software development lifecycle (SDLC). It shows how GitHub Copilot and Cursor are configured on a .NET project and how AI agents support code review, test generation, and documentation.

## Tech Stack

- .NET 10, ASP.NET Core Web API (controllers), C#
- OpenAPI (`Microsoft.AspNetCore.OpenApi`) with Scalar UI (`Scalar.AspNetCore`)
- Testing: xUnit, NSubstitute, coverlet

## Project Structure

```
OrderManagement.slnx
src/OrderApi/                 Web API project
  Controllers/                HTTP endpoints (no business logic)
  Services/                   Order business rules behind interfaces
  Repositories/               Order persistence (in-memory for now)
  Models/                     Order entity, lifecycle status, order lines
  Contracts/                  Request and response DTOs
  Program.cs                  Composition root, OpenAPI and Scalar setup
tests/OrderApi.Tests/         xUnit tests (Controllers/, Services/)
.github/copilot-instructions.md   GitHub Copilot agent rules
.cursor/rules/*.mdc               Cursor agent rules (code review, testing, documentation)
AGENTS.md                         Shared project context and engineering standards
docs/                             AI agent operations guide and productivity metrics
```

## Prerequisites

- .NET 10 SDK (`dotnet --list-sdks` should show `10.x`)
- Visual Studio Code with GitHub Copilot and GitHub Copilot Chat, and/or Cursor

## Build, Run, and Test

```powershell
dotnet build OrderManagement.slnx
dotnet run --project src/OrderApi --launch-profile http
dotnet test OrderManagement.slnx
dotnet test OrderManagement.slnx --collect:"XPlat Code Coverage"
```

## Endpoints

| Method | Route                | Description                                              |
|--------|----------------------|----------------------------------------------------------|
| POST   | `/orders`                  | Place a pending order; total is computed from the lines (`201 Created`, `400 Bad Request`) |
| GET    | `/orders`                  | List orders, optionally filtered by customer ID and/or status (`200 OK`, `400 Bad Request` for invalid filters) |
| GET    | `/orders/{id}`             | Get one order (`200 OK`, `404 Not Found`)                |
| POST   | `/orders/{id}/cancel`      | Cancel a pending order (`204 No Content`, `404 Not Found`, `409 Conflict` if not pending) |

Orders are stored in memory, so they are lost when the API restarts.
Order lines cannot contain null entries, and requests whose calculated total exceeds
the `decimal` range are rejected with `400 Bad Request` before an order is stored.
The `customerId` query parameter is optional; when present it must not be blank.
An unmatched ID returns an empty list. This sample has no authentication or
authorization and must not be exposed to untrusted clients without adding them.
The optional `status` filter accepts the exact, case-sensitive names `Pending`
and `Cancelled`. Combine it with `customerId` to require both filters to match;
an empty or unknown status returns `400 Bad Request`.

In the Development environment:

- OpenAPI document: `http://localhost:5062/openapi/v1.json`
- Scalar API reference: `http://localhost:5062/scalar/v1`

A sample request is in [OrderApi.http](src/OrderApi/OrderApi.http).

## Documentation

- [AI agent operations guide](docs/ai-agent-operations-guide.md): how to set up and use Copilot and Cursor for review, test generation, and documentation.
- [AI productivity metrics](docs/ai-productivity-metrics.md): measurement template for productivity and quality over two sprints.

GitHub Actions runs the build and tests on pushes and pull requests using
[CI](.github/workflows/ci.yml). Sprint results require real measurements and are not yet available.
