---
title: "Метрики и диагностика: базовая теория"
lang: ru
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

# Метрики и диагностика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md#метрики-dora) и [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md). Метрики считались скриптами на Python 3.13 по учебным данным; workflow с аннотациями запускался в act 0.2.

## Метрики DORA

DORA (DevOps Research and Assessment) выделяет пять метрик поставки ПО. Раньше их было четыре («four keys»); в 2024 году добавлена доля внеплановых развёртываний (deployment rework rate), а «время восстановления» уточнено до восстановления после неудачного развёртывания.

| Группа | Метрика | Что измеряет |
|---|---|---|
| Пропускная способность | Deployment frequency | сколько развёртываний за период или время между ними |
| | Change lead time | время от коммита в системе контроля версий до развёртывания в production |
| | Failed deployment recovery time | время восстановления после развёртывания, которое потребовало немедленного вмешательства |
| Нестабильность | Change fail rate | доля развёртываний, после которых потребовалось немедленное вмешательство |
| | Deployment rework rate | доля внеплановых развёртываний, вызванных инцидентом в production |

Расчёт по списку развёртываний:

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

- Развёртывания 3 и 6 — исправления после сбоев 2 и 5: это rework.
- Метрики смотрят вместе и в динамике. Частые выпуски при растущей доле сбоев — не прогресс.
- Метрики — про систему и процесс, а не про оценку отдельных людей.

## Здоровье конвейера

DORA описывает путь до production; метрики конвейера показывают, где CI тормозит этот путь:

| Метрика | Что показывает |
|---|---|
| Доля успешных запусков | качество изменений и стабильность тестов |
| Длительность: медиана и p90 | сколько ждёт разработчик |
| Время в очереди | хватает ли раннеров |
| Зелёные после перезапуска | нестабильные тесты и инфраструктура |
| Сколько main была красной | как быстро чинят основную ветку |

GitHub показывает метрики использования (минуты) и производительности (время выполнения, очередь, падения) для организации — раздел Actions metrics. Подробный расчёт по API — в [продвинутой теории](advanced.ru.md#метрики-из-api).

## Логи, аннотации, сводки

Workflow, который выводит ошибку аннотацией и пишет сводку:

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

- `::group::…` / `::endgroup::` — сворачиваемый блок лога.
- `::error file=check.py,line=7,title=…::` — аннотация: на GitHub она появится на странице запуска и на строке 7 файла в PR. Есть также `::warning` и `::notice`.
- `$GITHUB_STEP_SUMMARY` — Markdown на странице запуска (до 1 МиБ на шаг).
- `::add-mask::` — значение заменяется на `***` во всех следующих строках лога.
- `if: failure()` — шаг сбора диагностики выполняется только при падении.

## Частые ошибки

- Искать причину в последней строке лога, а не в первой ошибке.
- Перезапускать, не читая лог.
- Считать среднюю длительность вместо медианы и p90.
- Мерить DORA по одному месяцу и одной метрике.
- Не задавать `timeout-minutes`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): API, разбор падений, debug, перезапуски
- [17 · Скорость и монорепозитории](../17-performance-and-monorepos/basics.ru.md) — критический путь

## Источники

- [DORA: software delivery performance metrics](https://dora.dev/guides/dora-metrics/)
- [DORA: history of the metrics](https://dora.dev/insights/dora-metrics-history)
- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Actions metrics](https://docs.github.com/en/actions/concepts/metrics)
