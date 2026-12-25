# AI Agent Operations Guide

This guide explains how the team sets up and operates GitHub Copilot and Cursor on the OrderManagement API. It covers three agent workflows in the SDLC: code review, test generation, and documentation.

## 1. How the Agent Context Is Organized

| File | Read by | Purpose |
|------|---------|---------|
| [AGENTS.md](../AGENTS.md) | Cursor, Copilot agents, and humans | Single source of truth: tech stack, commands, engineering standards |
| [docs/requirements/README.md](requirements/README.md) | Cursor, Copilot agents, and humans | Index of approved sprint and issue acceptance criteria; read it before implementation |
| [docs/requirements/](requirements/) | Cursor, Copilot agents, and humans | Feature-specific requirements linked from the index |
| [.github/copilot-instructions.md](../.github/copilot-instructions.md) | GitHub Copilot (repository custom instructions) | Role and task rules for Copilot: review, tests, documentation |
| [.cursor/rules/code-review.mdc](../.cursor/rules/code-review.mdc) | Cursor, applied to `src/**/*.cs` | Review checklist and output format |
| [.cursor/rules/testing.mdc](../.cursor/rules/testing.mdc) | Cursor, applied to `tests/**/*.cs` | Test generation rules |
| [.cursor/rules/documentation.mdc](../.cursor/rules/documentation.mdc) | Cursor, applied to `src/**`, `README.md`, `docs/**` | XML docs, OpenAPI, README sync |

**Rule:** when a standard changes, update `AGENTS.md` first, then mirror the change in the Copilot and Cursor files. Do not let the three drift apart.

## 1.1 Requirements-First Implementation

Before implementing or changing behavior, every agent must read the
[requirements index](requirements/README.md) and each requirement file that
applies to the task. Preserve approved acceptance criteria unless the user
approves a change. If no requirement exists or the requirement is ambiguous,
ask the user before editing code rather than inventing behavior.

## 2. Setup

### 2.1 Prerequisites

1. Install the .NET 10 SDK and verify with `dotnet --list-sdks`.
2. Clone the repository and restore packages: `dotnet restore OrderManagement.slnx`.
3. Verify the baseline: `dotnet build OrderManagement.slnx` and `dotnet test OrderManagement.slnx` must both succeed before any agent work starts.

### 2.2 GitHub Copilot (VS Code)

1. Install **GitHub Copilot** and **GitHub Copilot Chat** extensions and sign in with a licensed account.
2. Open the repository in VS Code. Copilot loads `.github/copilot-instructions.md` automatically for chat and inline suggestions.
3. In Copilot Chat, enable agent mode when a task needs multiple file edits or terminal runs (for example, generating tests and running `dotnet test`).
4. Confirm the instructions are active: ask Copilot "What is the response format for code review findings?". The answer must mention Critical, Major, and Minor.

### 2.3 Cursor

1. Install Cursor and open the repository folder.
2. Cursor reads `AGENTS.md` at the root and `.cursor/rules/*.mdc` automatically. Rules with `globs` apply only when a matching file is in context.
3. Confirm the rules are loaded: open the rules panel (Cursor Settings > Rules) and check that the three `.mdc` files appear.
4. Use Agent mode for multi-step tasks. Cursor may run `dotnet test`; review the output before accepting its claim that tests pass.

### 2.4 Team Configuration Checklist

- [ ] `dotnet build` and `dotnet test` pass on a clean clone.
- [ ] `AGENTS.md`, `copilot-instructions.md`, and the three `.mdc` files are in English and consistent.
- [ ] Every developer confirmed the agent rules load in their editor.
- [ ] Secrets and tokens are never pasted into prompts or committed to the repository.

## 3. Workflow A: Code Review

### 3.1 Purpose

Find security issues, null reference risks, async/await misuse, business edge cases, and SOLID violations before a human reviews the pull request. The agent finds issues; a human decides.

### 3.2 How to Run

- **Copilot Chat:** open the changed file or select the code, then ask: "Review this code following the project's code review rules. Output a table with File & Line, Severity, Issue, and Suggested Fix."
- **Cursor:** open the changed file and ask the same prompt in Agent or Chat mode. The `code-review.mdc` rule applies automatically to `src/**/*.cs`.
- **Pull request:** use the GitHub Copilot code review feature on the PR, then compare its findings with the local review.

### 3.3 Severity Levels

| Severity | Meaning | Action |
|----------|---------|--------|
| Critical | Security hole, data loss, crash in a normal path | Must fix before merge |
| Major | Wrong behavior in an edge case, missing error handling, async misuse | Fix in this PR or create a tracked issue |
| Minor | Naming, readability, small refactor | Optional; fix if cheap |

### 3.4 Verifying Agent Findings

Agents produce false positives and miss context. For every finding, the reviewer:

1. Opens the referenced line and confirms the issue exists.
2. Confirms the suggested fix compiles and keeps behavior unchanged.
3. Records the finding in the metrics log (see section 6) as valid or false positive.

### 3.5 Example: Review Checklist for This Project

When reviewing [OrderService.cs](../src/OrderApi/Services/OrderService.cs), check the points that matter for order business logic: money uses `decimal` (`Order.Total` sums `Quantity * UnitPrice` in `decimal`), every async call passes the `CancellationToken`, cancellation is allowed only from `Pending` (the `Order.Cancel()` guard), and the controller declares `[ProducesResponseType]` for each response it returns. A finding of this kind is classified Critical, Major, or Minor as described in [AGENTS.md](../AGENTS.md).

## 4. Workflow B: Test Generation

### 4.1 Standards

- Framework: xUnit (`[Fact]`, `[Theory]`, `[InlineData]`) and NSubstitute for dependencies.
- Naming: `MethodName_Scenario_ExpectedResult`.
- Structure: Arrange - Act - Assert, with `// Arrange`, `// Act`, `// Assert` comments.
- Coverage of each public method: happy path, boundary values (zero, negative, empty), and exception or cancellation cases.
- Test only behavior the change introduces or fixes. Do not write tests that only restate constants or framework behavior.

### 4.2 How to Run

1. Select the class under test and ask the agent: "Generate xUnit tests for this class following `testing.mdc`. Use NSubstitute for dependencies."
2. The agent must run `dotnet test` and fix any compile errors or failures. Ask it explicitly if it skipped this step.
3. Read the generated tests before accepting them. Check that assertions verify behavior, not implementation details.

### 4.3 Handling Non-Virtual Members

NSubstitute can only fake virtual or interface members. Example: `TimeProvider.GetLocalNow()` is non-virtual, so tests that need local time must fake `GetUtcNow()` and `LocalTimeZone` instead. [OrderService](../src/OrderApi/Services/OrderService.cs) only uses `GetUtcNow()`, which is virtual, so [OrderServiceTests.cs](../tests/OrderApi.Tests/Services/OrderServiceTests.cs) substitutes `TimeProvider` directly. Agents often miss this; when a substitute test fails with a `null` or default-value exception, check for non-virtual members first.

### 4.4 Measuring Coverage

```powershell
dotnet test OrderManagement.slnx --collect:"XPlat Code Coverage"
```

Coverage reports are written under `tests/**/TestResults/`. Coverage is a signal, not a goal: do not add tests just to raise the number.

## 5. Workflow C: Documentation

### 5.1 Standards

- Add XML doc comments (`<summary>`, `<param>`, `<returns>`) to public types and members in `src/`. Keep them short and describe behavior.
- Controller actions declare `[ProducesResponseType]` for every status code they return, so OpenAPI and Scalar show accurate responses.
- `README.md` must match the real structure, commands, and endpoints.
- Comments only where logic needs clarification; do not comment obvious code.
- All documentation and source are written in English.

### 5.2 How to Run

- **Copilot Chat:** "Add XML doc comments to the public members of this file. Add `[ProducesResponseType]` for each status code this action can return. Do not change behavior."
- **Cursor:** the `documentation.mdc` rule applies to `src/**/*.cs`, `README.md`, and `docs/**/*.md`. Ask the agent to update `README.md` after structural changes.

### 5.3 Verification

1. Run `dotnet build` and confirm there are no new warnings.
2. Configure `Authentication__Authority` and `Authentication__Audience` for the
   intended OIDC provider before starting the API. Run `dotnet run --project
   src/OrderApi --launch-profile http` and open the Scalar UI at
   `http://localhost:5062/scalar/v1`. Check that documented responses match the
   real behavior; authenticated calls require a valid access token.
3. Compare `README.md` commands and endpoints with the code, and fix any drift.

## 6. Quality Gates

A change that uses agent output must pass all of these before merge:

1. `dotnet build` has zero errors and no new warnings.
2. `dotnet test` passes locally and in CI.
3. Every Critical and Major review finding is fixed or explicitly accepted by a reviewer.
4. A human has read every generated test and doc change.
5. The PR description states which parts were agent-assisted.

## 7. Working Practices and Limits

- **Keep prompts specific:** name the file, the method, and the expected output format.
- **Work in small steps:** one class or one review per request. Large requests produce large, hard-to-review diffs.
- **Review every diff:** agents make confident mistakes. Never merge code you have not read.
- **Never share secrets:** do not paste credentials, connection strings, or customer data into prompts.
- **Keep context current:** when a standard changes, update `AGENTS.md` and the agent rule files in the same PR.
- **Record agent usage:** log each agent-assisted task in the productivity metrics (see [ai-productivity-metrics.md](ai-productivity-metrics.md)) so gains and quality impact can be measured.

## 8. Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| Agent ignores project rules | Rule files not loaded or wrong folder open | Open the repository root in the editor; check the rules panel |
| Generated tests do not compile | Missing `using` or wrong type | Ask the agent to run `dotnet build` and fix errors; check `ImplicitUsings` |
| NSubstitute test throws on a property | Non-virtual member faked | Fake the virtual members the method uses (see section 4.3) |
| `dotnet test` fails after agent edit | Agent changed behavior, not just tests | Revert the source change and re-run the review workflow |
| Scalar UI returns 404 | Not running in Development | Start with `--launch-profile http` (sets `ASPNETCORE_ENVIRONMENT=Development`) |
