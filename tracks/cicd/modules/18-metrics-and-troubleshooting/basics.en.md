---
title: "Metrics and troubleshooting: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-28
---

# Metrics and troubleshooting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [01 · What is CI/CD](../01-what-is-cicd/expert.en.md#dora-metrics) and [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md). The metrics were computed with Python 3.13 scripts on sample data; the workflow with annotations was run in act 0.2.

## What this module is about

While a pipeline "seems to work" its problems are invisible: unstable tests, growing time, rare but expensive failures. Metrics turn feelings into numbers and logs and annotations help to investigate a specific failure. The module explains the DORA metrics (deployment frequency, lead time, failed deployment rate and recovery), indicators of the health of the pipeline itself and work with logs; the through scenario in Python computes a failure rate and time percentiles from a history of runs, finds unstable jobs and groups the causes of failures. It builds on the module "Build and test" ([module 04](../04-build-and-test/basics.en.md)), [quality gates](../09-quality-gates/basics.en.md), [deployment strategies](../11-deployment-strategies/basics.en.md) and [pipeline speed](../17-performance-and-monorepos/basics.en.md): here what was built there is measured. Metrics of services are in the [Observability](../../../observability/overview.en.md) track.

By the end of the module the reader can:

- name the DORA metrics and the groups "throughput" and "instability";
- compute a failure rate and time percentiles from a history of runs;
- find unstable (flaky) jobs;
- group failures by cause.

## DORA metrics

DORA (DevOps Research and Assessment) defines five software delivery metrics. There used to be four (the "four keys"); in 2024 the deployment rework rate was added, and "time to restore" was narrowed to recovery from a failed deployment.

| Group | Metric | What it measures |
|---|---|---|
| Throughput | Deployment frequency | how many deployments per period or the time between them |
| | Change lead time | the time from a commit to version control to deployment to production |
| | Failed deployment recovery time | the time to recover from a deployment that required immediate intervention |
| Instability | Change fail rate | the share of deployments that required immediate intervention |
| | Deployment rework rate | the share of unplanned deployments caused by an incident in production |

Computing them from a list of deployments:

```json
[
  {"id": 1, "at": "2026-11-02T10:00", "commits": ["2026-11-01T15:00", "2026-11-02T09:00"], "failed": false},
  {"id": 2, "at": "2026-11-04T16:00", "commits": ["2026-11-03T11:00"], "failed": true, "recovered": "2026-11-04T17:30"},
  {"id": 3, "at": "2026-11-04T17:30", "commits": ["2026-11-04T17:10"], "failed": false, "rework": true},
  {"id": 4, "at": "2026-11-09T12:00", "commits": ["2026-11-05T10:00", "2026-11-06T14:00", "2026-11-09T09:00"], "failed": false},
  {"id": 5, "at": "2026-11-12T11:00", "commits": ["2026-11-11T16:00"], "failed": true, "recovered": "2026-11-12T15:00"},
  {"id": 6, "at": "2026-11-12T15:00", "commits": ["2026-11-12T14:20"], "failed": false, "rework": true},
  {"id": 7, "at": "2026-11-18T10:00", "commits": ["2026-11-16T12:00", "2026-11-17T18:00"], "failed": false},
  {"id": 8, "at": "2026-11-25T14:00", "commits": ["2026-11-24T10:00"], "failed": false}
]
```

```python
# dora.py
"""The five DORA software delivery metrics from a list of production deployments."""
import json
import statistics
import sys
from datetime import datetime

hours = lambda a, b: (datetime.fromisoformat(b) - datetime.fromisoformat(a)).total_seconds() / 3600
deploys = json.load(open(sys.argv[1], encoding="utf-8"))
days = hours(deploys[0]["at"], deploys[-1]["at"]) / 24

lead = [hours(c, d["at"]) for d in deploys for c in d["commits"]]
failed = [d for d in deploys if d["failed"]]
recovery = [hours(d["at"], d["recovered"]) for d in failed]

print("throughput")
print(f"  deployment frequency:            {len(deploys)} in {days:.0f} days ({len(deploys) / days * 7:.1f}/week)")
print(f"  change lead time (median):       {statistics.median(lead):.1f} h")
print(f"  failed deployment recovery time: {statistics.median(recovery):.1f} h (median)")
print("instability")
print(f"  change fail rate:                {len(failed) / len(deploys):.0%}")
print(f"  deployment rework rate:          {sum(d.get('rework', False) for d in deploys) / len(deploys):.0%}")
```

```console
$ python dora.py deploys.json
throughput
  deployment frequency:            8 in 23 days (2.4/week)
  change lead time (median):       19.0 h
  failed deployment recovery time: 2.8 h (median)
instability
  change fail rate:                25%
  deployment rework rate:          25%
```

- Deployments 3 and 6 are fixes after failures 2 and 5: that is rework.
- The metrics are looked at together and over time. Frequent releases with a growing fail rate are not progress.
- The metrics are about the system and the process, not about evaluating individual people.

## Pipeline health

DORA describes the path to production; pipeline metrics show where CI slows that path down:

| Metric | What it shows |
|---|---|
| Share of successful runs | change quality and test stability |
| Duration: median and p90 | how long a developer waits |
| Queue time | whether there are enough runners |
| Green after a rerun | flaky tests and infrastructure |
| How long main was red | how fast the main branch gets fixed |

GitHub shows usage metrics (minutes) and performance metrics (run time, queue, failures) for an organization — the Actions metrics section. A detailed computation through the API is in the [advanced theory](advanced.en.md#metrics-from-the-api).

## Logs, annotations, summaries

A workflow that reports an error as an annotation and writes a summary:

```python
# check.py
"""A tiny 'test runner' that reports failures as GitHub annotations."""
import os

PRICES = {"book": 12.5, "pen": 1.2}
CASES = [
    ("book", 12.5),
    ("pen", 1.5),         # wrong on purpose
]

failed = 0
print("::group::Running checks")
for line, (item, expected) in enumerate(CASES, start=6):
    actual = PRICES[item]
    if actual != expected:
        failed += 1
        print(f"::error file=check.py,line={line},title=Price mismatch::{item}: expected {expected}, got {actual}")
    else:
        print(f"ok {item}")
print("::endgroup::")

with open(os.environ["GITHUB_STEP_SUMMARY"], "a", encoding="utf-8") as f:
    f.write(f"### Checks\n\n| total | failed |\n|---|---|\n| {len(CASES)} | {failed} |\n")
raise SystemExit(1 if failed else 0)
```

```yaml
name: Diag
on: push
permissions:
  contents: read
jobs:
  check:
    runs-on: ubuntu-latest
    timeout-minutes: 10
    steps:
      - uses: actions/checkout@v7
        with:
          persist-credentials: false
      - name: Mask a value
        env:
          API_TOKEN: s3cr3t-value
        run: |
          echo "::add-mask::$API_TOKEN"
          echo "token is $API_TOKEN"
      - name: Checks
        run: python3 check.py
      - name: Upload logs on failure
        if: failure()
        run: echo "would upload diagnostics here"
```

```console
$ act push
[Diag/check] ⭐ Run Main Mask a value
[Diag/check]   ⚙  ***
[Diag/check]   | token is ***
[Diag/check]   ✅  Success - Main Mask a value [145.2977ms]
[Diag/check] ⭐ Run Main Checks
[Diag/check]   ❓  ::group::Running checks
[Diag/check]   | ok book
[Diag/check]   ❗  ::error file=check.py,line=7,title=Price mismatch::pen: expected 1.5, got 1.2
[Diag/check]   ❓  ::endgroup::
[Diag/check]   ❌  Failure - Main Checks [144.2083ms]
[Diag/check]   ⚙  Summary - ### Checks

| total | failed |
|---|---|
| 2 | 1 |
[Diag/check] exitcode '1': failure
[Diag/check] ⭐ Run Main Upload logs on failure
[Diag/check]   | would upload diagnostics here
[Diag/check] 🏁  Job failed
```

- `::group::…` / `::endgroup::` — a collapsible log block.
- `::error file=check.py,line=7,title=…::` — an annotation: on GitHub it appears on the run page and on line 7 of the file in the PR. There are also `::warning` and `::notice`.
- `$GITHUB_STEP_SUMMARY` — Markdown on the run page (up to 1 MiB per step).
- `::add-mask::` — the value is replaced with `***` in all following log lines.
- `if: failure()` — the diagnostics step runs only on failure.

## Common mistakes

- Looking for the cause in the last log line instead of the first error.
- Rerunning without reading the log.
- Computing the mean duration instead of the median and p90.
- Measuring DORA over one month and one metric.
- Not setting `timeout-minutes`.

## An analogy: a car dashboard

A driver without instruments learns about overheating when steam comes from under the hood. Speed, temperature and fuel level show a problem in advance. The DORA metrics are the speedometer and fuel consumption of a team (how fast and how reliably we go); the pipeline health indicators are the oil sensor (does a build take long, do tests often fail for no reason).

```mermaid
flowchart LR
  H[history of runs] --> M1[failure rate]
  H --> M2[p50 / p90 duration]
  H --> M3[flaky: same commit, pass and fail]
  H --> M4[failure causes]
  M1 --> A[where to act first]
  M2 --> A
  M3 --> A
  M4 --> A
```

## A scenario: pipeline health from a run history

`RUNS` is a fictitious run history: a commit, a job, a result, minutes and the first error line from the log. The script computes for each job a failure rate, the median and the 90th percentile of time; a job that both passed and failed on the same commit is called unstable; then it groups the causes of failures. The script `health.py` uses only the standard library (Python 3.13):

```python
import statistics
from collections import Counter, defaultdict

# (sha, job, conclusion, minutes, first error line of the log or "")
RUNS = [
    ("a1", "unit", "success", 6, ""), ("a1", "lint", "success", 1, ""),
    ("b2", "unit", "failure", 5, "AssertionError: total != 22.95"), ("b2", "lint", "success", 1, ""),
    ("b2", "unit", "success", 6, ""),                                   # rerun of the same commit -> flaky signal
    ("c3", "unit", "failure", 9, "TimeoutError: db not ready"), ("c3", "unit", "success", 7, ""),
    ("d4", "unit", "success", 6, ""), ("d4", "lint", "failure", 1, "E501 line too long"),
    ("e5", "unit", "success", 21, ""), ("e5", "lint", "success", 1, ""),
]

def percentile(values, q):
    return statistics.quantiles(values, n=100, method="inclusive")[q - 1]

by_job = defaultdict(list)
for sha, job, conclusion, minutes, _ in RUNS:
    by_job[job].append((conclusion, minutes))
for job, rows in sorted(by_job.items()):
    times = [m for _, m in rows]
    fails = sum(c == "failure" for c, _ in rows)
    print(f"{job}: runs={len(rows)} fail-rate={fails/len(rows):.0%} p50={statistics.median(times)}min p90={percentile(times, 90):.1f}min")

# Flaky = the same commit and job both failed and passed with no code change.
outcomes = defaultdict(set)
for sha, job, conclusion, _, _ in RUNS:
    outcomes[(sha, job)].add(conclusion)
print("flaky:", sorted(k for k, v in outcomes.items() if v == {"success", "failure"}))

# Triage: group failures by the first error line to see what to fix first.
causes = Counter(r[4].split(":")[0] for r in RUNS if r[2] == "failure")
print("failure causes:", dict(causes))
```

```text
lint: runs=4 fail-rate=25% p50=1.0min p90=1.0min
unit: runs=7 fail-rate=29% p50=6min p90=13.8min
flaky: [('b2', 'unit'), ('c3', 'unit')]
failure causes: {'AssertionError': 1, 'TimeoutError': 1, 'E501 line too long': 1}
```

### Walkthrough

- Indicators: `unit` has 29% failures out of 7 runs, a median of 6 minutes but a 90th percentile of 13.8 minutes — one 21-minute run pulls the tail up. The mean (about 8.6) would have hidden this; that is why time is viewed by the median and percentiles.
- Unstable: `b2/unit` and `c3/unit` passed after a rerun without a code change — a sign of flaky tests or dependence on the environment. Such jobs should be fixed and not rerun: each rerun hides a problem and spends minutes.
- Causes: failures are grouped by the first line of the error — `AssertionError`, `TimeoutError`, `E501`. With a larger number of runs such grouping shows what to fix first: a repeating database timeout is more important than a single typo.

## When to use what

| Metric | Suits | Does not suit, better |
|---|---|---|
| DORA metrics | assessing a team and its dynamics in time | comparing teams with each other and personal evaluations |
| a failure rate and percentiles | the health of a pipeline | the single number "mean" |
| finding flaky ones by reruns | tidying up tests | single failures without reruns |
| grouping by cause | choosing the priority of fixes | few runs: conclusions are random |

Comparison: a metric that becomes a goal ceases to be a measure (Goodhart's law): if only deployment frequency is measured the team will start splitting changes into empty ones. DORA is used together (throughput and stability) and for dynamics. The output of logs, annotations and summaries is described below in the section about logs.

## Try it yourself

1. Remove the repeated run `b2/unit` (the successful one) from `RUNS`. What will the search for unstable ones show?
2. Why are the median and the 90th percentile better for time than the mean?
3. What to do with a job that was "fixed by a rerun"?

<details>
<summary>Answers</summary>

1. Only `('c3', 'unit')` remains: `b2` now has only a failure and a rerun without changes is not recorded.
2. The mean mixes typical and rare: one long run shifts it up although most take 6 minutes. The median shows the typical and a percentile the worst expected case.
3. Treat it as a signal: find the cause (a race condition, a timeout, shared state) and fix it or temporarily isolate the test and not rerun silently.

</details>

## Summary

- DORA measures the speed and stability of delivery and shows dynamics and does not evaluate people.
- The health of a pipeline is the failure rate, time percentiles and the number of reruns.
- Unstable jobs are found by different outcomes on the same commit.
- Failures are grouped by cause to fix the most frequent.

**Next:** the basics of CI/CD are analyzed from the first pipeline to metrics; advanced techniques of each topic are in the materials of the [next level](advanced.en.md) and [the quiz and exercises](quiz.en.md) help consolidate what was learned.

## Related materials

- [Advanced theory](advanced.en.md): the API, triaging failures, debug, reruns
- [17 · Performance and monorepos](../17-performance-and-monorepos/basics.en.md) — the critical path

## Sources

- [DORA: software delivery performance metrics](https://dora.dev/guides/dora-metrics/)
- [DORA: history of the metrics](https://dora.dev/insights/dora-metrics-history)
- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Actions metrics](https://docs.github.com/en/actions/concepts/metrics)
