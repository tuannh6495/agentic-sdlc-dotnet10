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

### Prospective test-writing observation

On 2026-12-25, after the two sprint snapshots, the user reported taking
**5 minutes** to write and run a test for a case-sensitive `customerId` filter.
The user reported writing the test manually; AI proposed the task and expected
behavior, so this is not a fully AI-free task-selection baseline. The test is
`List_CustomerIdDifferentCase_ReturnsEmptyList` in
`tests/OrderApi.Tests/Controllers/OrdersHttpTests.cs`. A subsequent independent
`dotnet test OrderManagement.slnx` run passed 47 cases. The elapsed time is
self-reported and was not independently timed.

This single post-sprint observation measures only one test-writing task; it is
not a baseline for the original sprints or evidence of productivity or quality
improvement. Collect comparable tasks and include human review and correction
time for any AI-assisted comparison.

On the same date, Copilot added a lowercase `pending` case to the existing
`List_InvalidStatus_ReturnsBadRequest` theory; the full suite passed 48 cases.
The user reported reviewing and accepting the test, with a total elapsed time
of **1 minute**, including review; the time was not independently measured.
This one-line addition is smaller than the manually written test above, and
the same case had previously been generated by AI and removed at the user's
request. It is therefore not a controlled comparison with the five-minute
observation.

For a more similar task, Copilot wrote
`List_StatusWithoutMatches_ReturnsEmptyList`: it creates a pending order,
filters for `Cancelled`, and verifies an empty `200 OK` response. The full
suite passed 49 cases. The user reported accepting the test after review and
taking **2 minutes** total, including review; the time was not independently
measured. Both tests create an order and check an empty filtered result, but
they exercise different filters and Copilot saw the user's test beforehand.
The reported 5-minute and 2-minute observations are not an independent,
controlled comparison and cannot establish a productivity gain.

### Prospective two-sprint measurement

This is a new measurement, separate from the historical Sprint 1 and Sprint 2
above. Record actual sprint dates before collecting results. The earlier
5-minute and 2-minute observations are not its baseline.

1. Before each task, agree on its scope and acceptance criteria. Pair distinct
   tasks of comparable size and difficulty within the same workflow: code
   review, test generation, or documentation. Record meaningful differences;
   do not assume two tasks are equivalent solely because they share a title.
2. Do one task manually without AI assistance, and the other with Copilot or
   Cursor. Do not expose one task's solution or review output to the person or
   agent doing its paired task before completion. Alternate the order when
   possible and record any AI assistance in task selection or setup.
3. Measure human active minutes for each task using the same start and end
   rules. Include understanding, prompting, writing, review, corrections, and
   validation where applicable; exclude breaks and record them separately.
   Record elapsed wall time separately, not as human effort.
4. Have a human review the output of both approaches against the same
   acceptance criteria. Record valid findings and severity, rejected findings,
   tests and CI outcomes, and corrections. Record unavailable data as unknown,
   not zero. Do not share secrets or customer data in evidence.
5. Before comparing escaped defects, choose the same post-merge observation
   window and data source for both groups. Record the window, any incomplete
   follow-up, and links to issues. Compare coverage only with the same command,
   configuration, and inclusion scope; keep generated-code limitations visible.
6. At each sprint end, summarize comparable tasks separately by workflow and
   mode, including counts, median human effort, ranges, quality outcomes, and
   known confounders. Compare medians only where both modes have observations.
   Record whether each result is inconclusive; do not infer AI causation from
   small samples, unmatched tasks, or changed conditions.

#### Sprint periods

| Period | Start | End | Review and defect observation window |
|--------|-------|-----|--------------------------------------|
| Prospective sprint A | Not yet recorded | Not yet recorded | Not yet recorded |
| Prospective sprint B | Not yet recorded | Not yet recorded | Not yet recorded |

#### Per-task log

Add one row per completed task; link the paired task and supporting PR or
evidence. Record task-selection assistance even for manually performed work.

| Sprint | Pair / task / evidence | Workflow | Mode / tool | Human active min | Wall min | Review, corrections, test/CI result | Task differences / AI in setup |
|--------|------------------------|----------|-------------|------------------|----------|-------------------------------------|--------------------------------|

#### Quality and sprint summary

| Sprint / workflow / mode | Completed tasks | Median active min / range | Valid findings by severity / rejected | Tests and CI | Escaped defects / window | Evidence, limitations, decision |
|--------------------------|-----------------|---------------------------|---------------------------------------|--------------|--------------------------|---------------------------------|

Track individual review findings in section 5 and test and documentation
outputs in sections 6 and 7, with sprint and task references. At the end of
prospective sprint B, report measured results and evidence for each workflow;
leave the conclusion inconclusive when the available observations do not
support a comparison.

### Two-sprint assessment

| Requirement | Evidence | Assessment |
|-------------|----------|------------|
| Copilot and Cursor setup | Repository instructions and Cursor rules are documented in the [operations guide](ai-agent-operations-guide.md). The user confirmed Cursor rules loaded during Sprint 1. | Configured in the repository; individual editor setups are not independently verified. |
| AI-assisted code review | Copilot CLI review and one accepted finding are recorded for Sprint 1 in section 5. | Sprint 2 review output is not recorded; do not infer that a review was performed or that no issues were found. |
| AI-assisted test generation | Sprint 1 and Sprint 2 test changes are recorded in section 6. | Tests and human review are documented; test-writing effort was not measured. |
| AI-assisted documentation | Sprint 1 and Sprint 2 documentation changes are recorded in section 7. | Changes and human review are documented; documentation effort was not measured. |
| Productivity and quality impact | PR timings, CI outcomes, test counts, and coverage snapshots are listed above. | **Inconclusive:** no pre-agent baseline, comparable effort data, or complete defect records. The snapshots are not evidence of AI-caused gains. |

The Sprint 2 Cursor actions and outputs were not recorded. Do not assign the
Sprint 2 work to Cursor without evidence. The two tracked PRs do not establish
complete sprint-wide totals. [PR #4](https://github.com/tuannh6495/agentic-sdlc-dotnet10/pull/4)
merged this partial report on 2026-12-25.

On 2026-12-25, the PR #3 description was checked: it labels the change
`agent: primary` and records 31 passing tests, but it does not identify a
specific Cursor action. GitHub returned no submitted reviews, review threads,
or PR comments for #3 at that time. The user's separate confirmation of human
review remains recorded above; the GitHub records do not establish a review
timestamp or an AI review outcome.

To improve the assessment, recover existing sprint dates, PR-level effort logs,
review outputs and decisions, defect records, and retrospective responses if
available. Identify the source and collection date for each recovered item; do
not reconstruct missing timings from memory as measurements. If no comparable
pre-agent records exist, record that limitation and collect a prospective
baseline and comparable agent-assisted data before claiming a gain. Keep the
workflow decisions in section 8 open until their inputs are available.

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
