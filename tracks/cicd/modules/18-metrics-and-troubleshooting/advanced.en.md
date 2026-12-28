---
title: "Metrics and troubleshooting: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-28
---

# Metrics and troubleshooting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The pipeline metrics were computed on a sample file in the `gh run list --json` output format; the log classifier — on sample logs; the `gh` commands and REST API are described from the GitHub CLI and REST API documentation.

## Metrics from the API

Run data is exported with:

```bash
gh run list -L 200 \
  --json databaseId,workflowName,headBranch,event,status,conclusion,attempt,createdAt,startedAt,updatedAt \
  > runs.json
```

```json
[
 {
  "databaseId": 9039,
  "workflowName": "CI",
  "headBranch": "main",
  "event": "push",
  "status": "completed",
  "conclusion": "success",
  "attempt": 2,
  "createdAt": "2026-11-08T16:48:00Z",
  "startedAt": "2026-11-08T16:48:06Z",
  "updatedAt": "2026-11-08T16:56:11Z"
 },
 …
]
```

```python
# ci_health.py
"""Pipeline health from `gh run list --json ...` output: success rate, duration, queue time, reruns."""
import json
import statistics
import sys
from collections import defaultdict
from datetime import datetime


def ts(s: str) -> datetime:
    return datetime.fromisoformat(s.replace("Z", "+00:00"))


def p90(values: list[float]) -> float:
    return statistics.quantiles(values, n=10)[-1]


runs = json.load(open(sys.argv[1], encoding="utf-8"))
by_wf = defaultdict(list)
for run in runs:
    by_wf[run["workflowName"]].append(run)

for name, items in sorted(by_wf.items()):
    dur = [(ts(r["updatedAt"]) - ts(r["startedAt"])).total_seconds() / 60 for r in items]
    queue = [(ts(r["startedAt"]) - ts(r["createdAt"])).total_seconds() for r in items]
    ok = sum(r["conclusion"] == "success" for r in items)
    reruns = sum(r["attempt"] > 1 and r["conclusion"] == "success" for r in items)
    print(f"{name}: {len(items)} runs, success {ok / len(items):.0%}, green after rerun {reruns}")
    print(f"  duration min: median {statistics.median(dur):.1f}, p90 {p90(dur):.1f}, max {max(dur):.1f}")
    print(f"  queue s:      median {statistics.median(queue):.0f}, p90 {p90(queue):.0f}, max {max(queue):.0f}")

main_ci = sorted((r for r in runs if r["workflowName"] == "CI" and r["headBranch"] == "main"),
                 key=lambda r: r["createdAt"])
red_since = None
for r in main_ci:                 # how long main stayed red
    if r["conclusion"] != "success" and red_since is None:
        red_since = ts(r["createdAt"])
    elif r["conclusion"] == "success" and red_since is not None:
        print(f"main red for {(ts(r['updatedAt']) - red_since).total_seconds() / 3600:.1f} h (until run {r['databaseId']})")
        red_since = None
```

```console
$ python ci_health.py runs.json
CI: 30 runs, success 63%, green after rerun 6
  duration min: median 6.9, p90 8.2, max 31.7
  queue s:      median 16, p90 25, max 417
Deploy: 10 runs, success 80%, green after rerun 1
  duration min: median 2.6, p90 3.2, max 3.2
  queue s:      median 19, p90 22, max 22
main red for 8.4 h (until run 9006)
main red for 33.7 h (until run 9030)
main red for 27.9 h (until run 9039)
```

- The CI median is 6.9 minutes, p90 is 8.2, but one run took 31.7: the mean would distort the picture.
- The queue is usually 16 seconds, but there was a spike to 417: there were not enough runners at that time.
- 6 of 30 CI runs turned green only on the second attempt — noticeable flakiness.
- Main was red for up to 33.7 hours in a row — that slows the team down the most.
- `createdAt → startedAt` is waiting; `startedAt → updatedAt` is execution (for completed runs).

## Triaging failed runs

```bash
gh run list --status failure -L 10            # the latest failed runs
gh run view 9030 --log-failed                  # only the logs of failed steps
gh run view 9030 --json jobs --jq '.jobs[] | {name, databaseId, conclusion}'
gh run view --log --job 456789                 # the full log of one job
gh run rerun 9030 --failed                     # rerun failed jobs (and their dependencies)
gh run rerun 9030 --failed --debug             # the same with debug logging
```

First — which class the failure belongs to. A simple log classifier:

```python
# triage.py
"""Sort failed-run logs into causes: what to fix first and whether a rerun can help."""
import re
import sys
from pathlib import Path

RULES = [  # (cause, rerun may help?, pattern)
    ("timeout", False, r"exceeded the maximum execution time|timed out after"),
    ("network", True, r"TLS handshake timeout|Connection reset|ETIMEDOUT|Could not resolve host|502 Bad Gateway"),
    ("dependency", False, r"Could not find a version|No matching distribution|npm ERR! 404|ResolutionImpossible"),
    ("lint", False, r"Found \d+ errors?\.|would reformat"),
    ("test", False, r"^FAILED |\d+ failed"),
]

for path in sorted(Path(sys.argv[1]).glob("*.txt")):
    text = path.read_text(encoding="utf-8")
    for cause, rerun, pattern in RULES:
        if m := re.search(pattern, text, re.MULTILINE):
            line = text[:m.start()].count("\n") + 1
            print(f"{path.stem}: {cause:10} rerun={'maybe' if rerun else 'no':5} line {line}: {text.splitlines()[line - 1][:60]}")
            break
    else:
        print(f"{path.stem}: unknown — read the log")
```

```console
$ cat logs/run-103.txt
Run docker push ghcr.io/acme/shop:1.5.0
error: net/http: TLS handshake timeout
Error: Process completed with exit code 1.
```

```console
$ python triage.py logs
run-101: test       rerun=no    line 2: FAILED tests/test_cart.py::test_total - AssertionError: asse
run-102: dependency rerun=no    line 2: ERROR: Could not find a version that satisfies the requireme
run-103: network    rerun=maybe line 2: error: net/http: TLS handshake timeout
run-104: lint       rerun=no    line 3: Found 1 error.
run-105: timeout    rerun=no    line 3: ##[error]The job running on runner GitHub Actions 12 has exc
```

| Class | What to do |
|---|---|
| Test | reproduce locally; if flaky — [17 · Performance and monorepos](../17-performance-and-monorepos/advanced.en.md#flaky-tests) |
| Dependency | the lockfile, the version, registry availability |
| Network | a rerun may help; if it repeats — a retry in the step, a mirror, a cache |
| Timeout | what hung: a step, a test, an external service; do not raise the limit blindly |
| Linter, configuration | fix the code or the settings |

The rules fire on the first matching line — the first error, not the final `exit code 1`.

## Debug logs

- `ACTIONS_STEP_DEBUG=true` (a repository secret or variable) — `::debug::` messages and action details are shown.
- `ACTIONS_RUNNER_DEBUG=true` — runner diagnostic logs are added to the log archive.
- For a single rerun: the debug logging checkbox in the UI, `gh run rerun --debug` or `enable_debug_logging` in the REST API.
- If both a secret and a variable with the same name are set, the secret takes precedence.

## Reruns and the REST API

```bash
# jobs and steps of a run with timings
gh api repos/acme/shop/actions/runs/9030/jobs \
  --jq '.jobs[] | {name, started_at, completed_at, steps: [.steps[] | {name, conclusion}]}'

# the log archive of a run (a redirect to a link valid for 1 minute)
gh api repos/acme/shop/actions/runs/9030/logs > logs.zip
```

- `gh run rerun --failed` — failed jobs and their dependents; `--job <databaseId>` — a specific job (the ID comes from `gh run view --json jobs`, not the number in the URL).
- REST: `POST …/runs/{run_id}/rerun`, `…/rerun-failed-jobs`, `…/jobs/{job_id}/rerun` with `enable_debug_logging`.
- A run object has `run_attempt`, `run_started_at`, `created_at`, `updated_at`; a job has `started_at`, `completed_at`, steps with statuses.

## Best practices

- DORA metrics from deployment data (environments, deployment events), not by hand.
- A CI health dashboard: the median and p90, the queue, greens after rerun, the time main was red.
- A diagnostics step with `if: failure()`: test reports, service logs, environment state.
- Annotations from linters and tests, a summary in `$GITHUB_STEP_SUMMARY`.
- `timeout-minutes` on every job.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md) — variables and secrets for debug
- [System design: observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [GitHub CLI: gh run list](https://cli.github.com/manual/gh_run_list)
- [GitHub CLI: gh run view](https://cli.github.com/manual/gh_run_view)
- [GitHub CLI: gh run rerun](https://cli.github.com/manual/gh_run_rerun)
- [REST API: Workflow runs](https://docs.github.com/en/rest/actions/workflow-runs)
- [REST API: Workflow jobs](https://docs.github.com/en/rest/actions/workflow-jobs)
- [GitHub Docs: Enabling debug logging](https://docs.github.com/en/actions/how-tos/monitor-workflows/enable-debug-logging)
