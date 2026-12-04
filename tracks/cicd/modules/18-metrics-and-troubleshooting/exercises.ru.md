---
title: "Упражнения: Метрики и диагностика"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-04
---

# Упражнения: Метрики и диагностика

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Пять метрик DORA

**Задача:** по JSON-списку развёртываний (время, коммиты, признак сбоя, время восстановления, признак rework) посчитайте пять метрик DORA.

**Ожидаемый результат:** `8 in 23 days (2.4/week)`, lead time 19.0 h, восстановление 2.8 h, обе доли 25%.

<details><summary>Подсказка</summary>

Lead time — по каждому коммиту, медиана.

</details>

<details><summary>Решение</summary>

```python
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

</details>

## 2. 🟡 Здоровье CI

**Задача:** по выводу `gh run list --json …` посчитайте для каждого workflow успешность, медиану и p90 длительности и очереди, число зелёных после перезапуска и периоды красной main.

**Ожидаемый результат:** `CI: 30 runs, success 63%, green after rerun 6`; `main red for 33.7 h`.

<details><summary>Подсказка</summary>

`statistics.quantiles(values, n=10)[-1]` — p90.

</details>

<details><summary>Решение</summary>

```python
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

</details>

## 3. 🟡 Аннотации и сводка

**Задача:** скрипт проверок выводит ошибки аннотациями с файлом и строкой, группирует вывод и пишет таблицу в сводку; workflow маскирует токен и собирает диагностику только при падении.

**Ожидаемый результат:** в act: `token is ***`, `::error file=check.py,line=7…`, сводка `| 2 | 1 |`, шаг диагностики выполнен.

<details><summary>Подсказка</summary>

`::group::`, `::error file=…,line=…::`, `$GITHUB_STEP_SUMMARY`, `if: failure()`.

</details>

<details><summary>Решение</summary>

```python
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

</details>

## 4. 🔴 Классификатор падений

**Задача:** напишите классификатор логов упавших запусков: класс причины, поможет ли перезапуск, строка первой ошибки.

**Ожидаемый результат:** пять логов → test, dependency, network (`rerun=maybe`), lint, timeout.

<details><summary>Подсказка</summary>

Список правил (класс, перезапуск, regex); `re.MULTILINE`; номер строки по числу `\n` до совпадения.

</details>

<details><summary>Решение</summary>

```python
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
$ python triage.py logs
run-101: test       rerun=no    line 2: FAILED tests/test_cart.py::test_total - AssertionError: asse
run-102: dependency rerun=no    line 2: ERROR: Could not find a version that satisfies the requireme
run-103: network    rerun=maybe line 2: error: net/http: TLS handshake timeout
run-104: lint       rerun=no    line 3: Found 1 error.
run-105: timeout    rerun=no    line 3: ##[error]The job running on runner GitHub Actions 12 has exc
```

</details>
