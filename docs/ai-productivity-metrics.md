# AI Productivity and Quality Metrics

This document tracks the impact of AI agents (GitHub Copilot and Cursor) on the OrderManagement API over two sprints. It defines what is measured, how, and where results are recorded.

**Status:** Partial report. The two tracked PRs have merged, but sprint dates,
effort logs, retrospective survey results, and a pre-agent baseline were not
recorded. Do not fill in estimates; record measured values only.

## Current evidence

On 2026-12-23, GitHub Copilot CLI was used to review the initial local project,
generate regression tests, and update documentation. Those initial activities
were not recorded as PR-level work or a pre-agent baseline.

On 2026-12-23, Copilot CLI assisted with a Sprint 1 customer-order filter,
including review, implementation, tests, and documentation. The user confirmed
that they reviewed the code, tests, documentation, and finding on 2026-12-23.
The user also confirmed that Cursor rules were loaded and Cursor was used for
the workflow; the specific Cursor actions and outputs were not recorded.
The initial HTTP regression cases failed before implementation and passed afterward.
Timing, productivity impact, and sprint-end results have not been measured.

On 2026-12-23, the current Sprint 1 worktree passed 24 test cases with
`dotnet test OrderManagement.slnx --no-restore --configuration Release
--collect:"XPlat Code Coverage"`; the raw report recorded 203/340 lines
(59.70%). This is a point-in-time observation, not a sprint-end result or a
pre-AI baseline. Coverage includes generated code, so use the same coverage
scope and configuration for comparisons.

Sprint 1 PR [#2](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/2)
was tagged `agent: primary`, opened on 2026-12-23 at 15:30:07 UTC, and merged
at 15:31:41 UTC. Its PR-open-to-merge time was 94 seconds (0.026 hours);
the first-push CI run succeeded. These are PR-level observations, not confirmed
sprint-wide totals. The human review was confirmed in conversation rather than
recorded as a GitHub review event, so review turnaround cannot be calculated.
Sprint dates, effort times, survey responses, and a pre-agent baseline were not
provided; productivity gains cannot be established from the available data.

On 2026-12-23, Copilot CLI assisted with Sprint 2 status filtering, tests, and
documentation. The six status-filter HTTP cases failed before implementation
and passed afterward. The user confirmed in conversation that they reviewed and
merged [#3](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/3).
Cursor usage for Sprint 2, effort times, and sprint-end results were not recorded.

PR #3 was tagged `agent: primary`, opened on 2026-12-23 at 15:50:22 UTC,
and merged at 15:52:41 UTC. Its PR-open-to-merge time was 139 seconds
(0.039 hours); its first-push CI run succeeded. As with PR #2, these are
PR-level observations, not confirmed sprint-wide totals or review turnaround.

The Sprint 2 worktree passed 31 test cases using the same Release coverage
command as above. The raw report recorded 217/350 lines (62.00%), including
generated code. This point-in-time result is 2.30 percentage points above the
Sprint 1 observation but does not establish a productivity gain or a change
against a pre-agent baseline.

### Observed comparison

| Observation | Sprint 1: PR #2 | Sprint 2: PR #3 |
|-------------|-----------------|-----------------|
| PR-open-to-merge | 94 seconds | 139 seconds |
| First-push CI | [Passed](https://github.com/tuannh6495/agentic-sdlc-dotnet10/actions/runs/51369314294) | [Passed](https://github.com/tuannh6495/agentic-sdlc-dotnet10/actions/runs/51373577897) |
| Test cases, local snapshot | 24 | 31 |
| Raw line coverage, local snapshot | 203/340 (59.70%) | 217/350 (62.00%) |

These are two different changes, not a controlled comparison. Coverage includes
generated code and the line denominator changed. Test count and coverage do not
measure defects or establish that AI caused an improvement. The missing
pre-agent baseline, effort logs, review timestamps, and survey prevent a
credible productivity or quality-impact conclusion. Collect these prospectively
before applying the workflow decision rules in section 8.

## 1. Goals

1. Measure whether agent-assisted work reduces effort for code review, test generation, and documentation.
2. Measure whether quality (defects, review findings, test coverage) stays the same or improves.
3. Decide, at the end of Sprint 2, whether to keep, adjust, or drop each agent workflow.

## 2. Measurement Design

| Item | Value |
|------|-------|
| Baseline period | Sprint 0 (last sprint before agent use), used for comparison |
| Measured period | Sprint 1 and Sprint 2 |
| Scope | All changes to `src/OrderApi` and `tests/OrderApi.Tests` |
| Team | Same team across all periods |
| Unit of work | Pull request (PR) |

Each PR is tagged in its description with one of: `agent: none`, `agent: partial` (agent used for review, tests, or docs only), or `agent: primary` (agent wrote most of the change). Tags make the comparison possible; without them, the data cannot be split.

## 3. Metrics

### 3.1 Productivity

| Metric | Definition | Source | How to collect |
|--------|------------|--------|----------------|
| Cycle time | Hours from PR creation to merge | GitHub PR timestamps | PR `createdAt` to `mergedAt` |
| Review turnaround | Hours from PR open to first human review | GitHub PR timeline | First review event |
| Test-writing time | Minutes spent writing tests for a change | Team time log | Self-reported per PR, tagged |
| Documentation time | Minutes spent writing XML docs and README updates | Team time log | Self-reported per PR, tagged |
| Throughput | Story points or items completed per sprint | Sprint board | Sprint review |

### 3.2 Quality

| Metric | Definition | Source | How to collect |
|--------|------------|--------|----------------|
| Review findings per PR | Count of Critical, Major, and Minor findings from review | Review log (section 5) | Count per PR |
| Agent false-positive rate | Findings rejected by the reviewer / total agent findings | Review log | Reviewer marks each finding |
| Defects escaped | Bugs found after merge, traced to a PR | Issue tracker | Label `escaped-defect`, link PR |
| Test count | Number of xUnit tests in `OrderApi.Tests` | `dotnet test` output | Record at sprint end |
| Line coverage | Line coverage of `OrderApi` | `dotnet test --collect:"XPlat Code Coverage"` | Record at sprint end |
| Build and test health | Share of PRs where CI passes on first push | CI history | CI run results |

### 3.3 Team Experience

| Metric | Definition | How to collect |
|------|------------|----------------|
| Perceived usefulness | 1-5 rating per sprint | Short survey at retro |
| Trust in agent output | 1-5 rating per sprint | Short survey at retro |

## 4. Sprint Results

Fill these tables at the end of each sprint. Leave a cell blank if the data is not available, and note why.

### 4.1 Summary

| Metric | Sprint 0 (baseline) | Sprint 1 | Sprint 2 | Change (S2 vs S0) |
|--------|---------------------|----------|----------|-------------------|
| Sprint dates | | | | |
| PRs merged | | | | |
| PRs tagged `agent: none` | | | | |
| PRs tagged `agent: partial` | | | | |
| PRs tagged `agent: primary` | | | | |
| Median cycle time (h) | | | | |
| Median review turnaround (h) | | | | |
| Total test-writing time (min) | | | | |
| Total documentation time (min) | | | | |
| Throughput (story points) | | | | |
| Review findings per PR (Critical / Major / Minor) | | | | |
| Agent false-positive rate (%) | n/a | | | |
| Defects escaped to production or QA | | | | |
| Test count | | | | |
| Line coverage (%) | | | | |
| First-push CI pass rate (%) | | | | |
| Perceived usefulness (1-5) | n/a | | | |
| Trust in agent output (1-5) | n/a | | | |

### 4.2 Per-Workflow Notes

For each workflow, record what worked, what did not, and the decision for next sprint.

| Workflow | Sprint 1 notes | Sprint 2 notes | Decision (keep / adjust / drop) |
|----------|----------------|----------------|----------------------------------|
| Code review (Copilot and Cursor) | | | |
| Test generation (Copilot and Cursor) | | | |
| Documentation (XML docs, OpenAPI, README) | | | |

## 5. Review Log

One row per agent-generated finding. Use this to compute false-positive rate and severity mix.

| Date | PR | File and line | Severity | Agent (Copilot / Cursor) | Valid? (Y/N) | Fixed before merge? (Y/N) | Notes |
|------|----|---------------|----------|--------------------------|--------------|---------------------------|-------|
| 2026-12-23 | [#2](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/2) | `src/OrderApi/Program.cs` (`MapControllers`) | Major | Copilot CLI | Y | No | User accepted this risk for an internal demo only; tracked in [#1](https://github.com/tuannh6495/agentic-sdlc-dotnet10/issues/1). Do not expose to untrusted clients before access controls are in place. |

## 6. Test Generation Log

| Date | PR | Class under test | Tests generated | Tests kept after review | Tests fixed manually | Notes |
|------|----|------------------|-----------------|-------------------------|----------------------|-------|
| 2026-12-23 | [#2](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/2) | `OrdersController` (HTTP and OpenAPI), `OrderService` | 4 HTTP/OpenAPI and 4 service cases | 8 | Not measured | User confirmed review. Filtering, exact casing, empty input, no match, all orders, OpenAPI metadata, and cancellation-token forwarding. Filter HTTP cases were run before and after implementation. |
| 2026-12-23 | [#3](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/3) | `OrdersController` (HTTP and OpenAPI), `OrderService` | 6 HTTP and 1 service cases; 1 OpenAPI test extended | 7 new cases; 1 test extended | Not measured | User confirmed review. Six HTTP cases were run before and after implementation. |

## 7. Documentation Log

| Date | PR | Files changed | Type (XML doc / OpenAPI / README) | Time spent (min) | Agent drift found? (Y/N) |
|------|----|---------------|-----------------------------------|------------------|--------------------------|
| 2026-12-23 | [#2](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/2) | `OrdersController.cs`, `IOrderService.cs`, `README.md`, `OrderApi.http` | XML docs, OpenAPI response metadata, README, example | Not measured | Not reported; user confirmed review |
| 2026-12-23 | [#3](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/3) | `OrdersController.cs`, `IOrderService.cs`, `README.md`, `OrderApi.http` | XML docs, OpenAPI, README, example | Not measured | Not reported; user confirmed review |

## 8. Decision Rules

Apply these rules at the end of Sprint 2. They are fixed in advance so the decision is not made after seeing the results.

| Condition | Decision |
|-----------|----------|
| Cycle time or review turnaround improves, and escaped defects do not increase | Keep the workflow |
| Productivity improves, but escaped defects increase | Keep the workflow with stricter review gates; re-measure next sprint |
| False-positive rate above 50% for code review | Adjust the review rules in `code-review.mdc` and `copilot-instructions.md` |
| Generated tests need more manual fixes than they save | Drop agent test generation for that area; keep it for simple cases |
| No measurable change in either direction | Keep the workflow only if team satisfaction is 4 or higher |

## 9. Collection Checklist

- [ ] Sprint 0 baseline recorded before Sprint 1 starts.
- [ ] Every PR has an `agent:` tag in its description.
- [ ] Review findings logged in section 5 during review, not after.
- [ ] Test and documentation time logged per PR.
- [ ] `dotnet test` and coverage recorded at each sprint end.
- [ ] Retrospective survey completed at each sprint end.
- [ ] Results and decisions written in section 4 at the end of Sprint 2.
