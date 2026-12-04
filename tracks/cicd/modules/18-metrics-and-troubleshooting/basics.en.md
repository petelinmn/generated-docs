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
updated: 2026-12-04
---

# Metrics and troubleshooting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [01 · What is CI/CD](../01-what-is-cicd/expert.en.md#dora-metrics) and [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md). The metrics were computed with Python 3.13 scripts on sample data; the workflow with annotations was run in act 0.2.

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

## Related materials

- [Advanced theory](advanced.en.md): the API, triaging failures, debug, reruns
- [17 · Performance and monorepos](../17-performance-and-monorepos/basics.en.md) — the critical path

## Sources

- [DORA: software delivery performance metrics](https://dora.dev/guides/dora-metrics/)
- [DORA: history of the metrics](https://dora.dev/insights/dora-metrics-history)
- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Actions metrics](https://docs.github.com/en/actions/concepts/metrics)
