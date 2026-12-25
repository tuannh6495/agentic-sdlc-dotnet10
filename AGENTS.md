# Project Context: OrderManagement API (.NET 10)

## Tech Stack
- .NET 10, ASP.NET Core Web API (Controllers), C#
- OpenAPI + Scalar UI
- Testing: xUnit, NSubstitute, Coverlet

## Commands
- Build: `dotnet build`
- Run tests: `dotnet test`
- Run tests with coverage: `dotnet test --collect:"XPlat Code Coverage"`

## Engineering Standards
- Always pass a `CancellationToken` to `async` methods.
- Never return Entities directly from Controllers; use DTOs/records.
- Keep business logic in the Service layer; do not write logic inside Controllers.
- Unit tests follow the AAA pattern (Arrange - Act - Assert).
- Test names follow `MethodName_Scenario_ExpectedResult`.
- Public API members have XML doc comments; Controller actions declare `[ProducesResponseType]` so OpenAPI documents the real responses.
- Monetary values use `decimal`, never `double` or `float`.
- Keep `README.md` in sync with the actual code and commands.

## AI Agent Usage
- Agent behavior rules for GitHub Copilot live in `.github/copilot-instructions.md`.
- Agent behavior rules for Cursor live in `.cursor/rules/*.mdc`.
- Operating procedures and productivity tracking: see `docs/ai-agent-operations-guide.md` and `docs/ai-productivity-metrics.md`.
- Before implementing or changing behavior, read `docs/requirements/README.md` and every applicable requirement linked there. If a task has no matching requirement or its acceptance criteria are ambiguous, ask the user before changing code; do not invent requirements.