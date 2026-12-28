---
title: "Метрики и диагностика: продвинутая теория"
lang: ru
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

# Метрики и диагностика: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Метрики конвейера считались по учебному файлу в формате вывода `gh run list --json`; классификатор логов — на учебных логах; команды `gh` и REST API описаны по документации GitHub CLI и REST API.

## Метрики из API

Данные о запусках выгружаются командой:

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

- Медиана CI — 6.9 минуты, p90 — 8.2, но один запуск шёл 31.7: среднее исказило бы картину.
- Очередь обычно 16 секунд, но был всплеск до 417: в это время не хватало раннеров.
- 6 из 30 запусков CI позеленели только со второй попытки — заметная нестабильность.
- Main была красной до 33.7 часа подряд — это сильнее всего тормозит команду.
- `createdAt → startedAt` — ожидание; `startedAt → updatedAt` — выполнение (для завершённых запусков).

## Разбор упавших запусков

```bash
gh run list --status failure -L 10            # the latest failed runs
gh run view 9030 --log-failed                  # only the logs of failed steps
gh run view 9030 --json jobs --jq '.jobs[] | {name, databaseId, conclusion}'
gh run view --log --job 456789                 # the full log of one job
gh run rerun 9030 --failed                     # rerun failed jobs (and their dependencies)
gh run rerun 9030 --failed --debug             # the same with debug logging
```

Сначала — к какому классу относится падение. Простой классификатор логов:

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

| Класс | Что делать |
|---|---|
| Тест | воспроизвести локально; если нестабилен — [17 · Скорость и монорепозитории](../17-performance-and-monorepos/advanced.ru.md#нестабильные-тесты) |
| Зависимость | lock-файл, версия, доступность реестра |
| Сеть | перезапуск может помочь; повторяется — retry в шаге, зеркало, кэш |
| Тайм-аут | что зависло: шаг, тест, внешний сервис; не поднимать лимит вслепую |
| Линтер, конфигурация | исправить код или настройки |

Правила работают на первой подходящей строке — первой ошибке, а не на итоговом `exit code 1`.

## Debug-логи

- `ACTIONS_STEP_DEBUG=true` (секрет или переменная репозитория) — показываются сообщения `::debug::` и подробности работы actions.
- `ACTIONS_RUNNER_DEBUG=true` — в архив логов добавляются диагностические логи раннера.
- Для одного перезапуска: галочка debug-логирования в интерфейсе, `gh run rerun --debug` или `enable_debug_logging` в REST API.
- Если заданы и секрет, и переменная с одним именем, приоритет у секрета.

## Перезапуски и REST API

```bash
# jobs and steps of a run with timings
gh api repos/acme/shop/actions/runs/9030/jobs \
  --jq '.jobs[] | {name, started_at, completed_at, steps: [.steps[] | {name, conclusion}]}'

# the log archive of a run (a redirect to a link valid for 1 minute)
gh api repos/acme/shop/actions/runs/9030/logs > logs.zip
```

- `gh run rerun --failed` — упавшие jobs и их зависимые; `--job <databaseId>` — конкретный job (ID — из `gh run view --json jobs`, а не номер из URL).
- REST: `POST …/runs/{run_id}/rerun`, `…/rerun-failed-jobs`, `…/jobs/{job_id}/rerun` с `enable_debug_logging`.
- У объекта запуска есть `run_attempt`, `run_started_at`, `created_at`, `updated_at`; у job — `started_at`, `completed_at`, шаги со статусами.

## Best practices

- Метрики DORA — из данных о развёртываниях (environments, деплой-события), а не вручную.
- Дашборд здоровья CI: медиана и p90, очередь, зелёные после перезапуска, время красной main.
- Шаг сбора диагностики с `if: failure()`: отчёты тестов, логи сервисов, состояние окружения.
- Аннотации из линтеров и тестов, сводка в `$GITHUB_STEP_SUMMARY`.
- `timeout-minutes` на каждый job.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md) — переменные и секреты для debug
- [System design: наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [GitHub CLI: gh run list](https://cli.github.com/manual/gh_run_list)
- [GitHub CLI: gh run view](https://cli.github.com/manual/gh_run_view)
- [GitHub CLI: gh run rerun](https://cli.github.com/manual/gh_run_rerun)
- [REST API: Workflow runs](https://docs.github.com/en/rest/actions/workflow-runs)
- [REST API: Workflow jobs](https://docs.github.com/en/rest/actions/workflow-jobs)
- [GitHub Docs: Enabling debug logging](https://docs.github.com/en/actions/how-tos/monitor-workflows/enable-debug-logging)
