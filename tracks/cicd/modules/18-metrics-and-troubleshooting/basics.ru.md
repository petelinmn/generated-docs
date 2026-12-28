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
updated: 2026-12-28
---

# Метрики и диагностика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md#метрики-dora) и [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md). Метрики считались скриптами на Python 3.13 по учебным данным; workflow с аннотациями запускался в act 0.2.

## О чём этот модуль

Пока конвейер «вроде работает», его проблемы не видны: нестабильные тесты, растущее время, редкие, но дорогие сбои. Метрики превращают ощущения в числа, а журналы и аннотации помогают разобрать конкретный сбой. Модуль объясняет метрики DORA (частота выкатов, время изменения, доля неудачных развёртываний и восстановление), показатели здоровья самого конвейера и работу с журналами; сквозной сценарий на Python по истории запусков считает долю сбоев и перцентили времени, находит нестабильные задания и группирует причины сбоев. Опирается на весь модуль «Сборка и тесты» ([модуль 04](../04-build-and-test/basics.ru.md)), [контроль качества](../09-quality-gates/basics.ru.md), [стратегии развёртывания](../11-deployment-strategies/basics.ru.md) и [скорость конвейера](../17-performance-and-monorepos/basics.ru.md): здесь измеряется то, что там строилось. Метрики сервисов — в треке [«Наблюдаемость»](../../../observability/overview.ru.md).

К концу модуля читатель умеет:

- назвать метрики DORA и группы «скорость» и «стабильность»;
- считать долю сбоев и перцентили времени по истории запусков;
- находить нестабильные (flaky) задания;
- группировать сбои по причине.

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

## Аналогия: приборная панель автомобиля

Водитель без приборов узнаёт о перегреве, когда из-под капота идёт пар. Скорость, температура и уровень топлива показывают проблему заранее. Метрики DORA — спидометр и расход топлива команды (как быстро и как надёжно едем); показатели здоровья конвейера — датчик масла (долго ли идёт сборка, часто ли падают тесты без причины).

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

## Сценарий: здоровье конвейера по истории запусков

`RUNS` — выдуманная история запусков: коммит, задание, результат, минуты и первая строка ошибки из журнала. Скрипт считает для каждого задания долю сбоев, медиану и 90-й перцентиль времени; нестабильным называет задание, которое на одном и том же коммите и успешно проходило, и падало; затем группирует причины сбоев. Скрипт `health.py` использует только стандартную библиотеку (Python 3.13):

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

### Разбор

- Показатели: у `unit` из 7 запусков 29% сбоев, медиана 6 минут, но 90-й перцентиль 13,8 минуты — один запуск на 21 минуту тянет хвост вверх. Среднее (около 8,6) скрыло бы это; поэтому время смотрят по медиане и перцентилям.
- Нестабильные: `b2/unit` и `c3/unit` прошли после повторного запуска без изменения кода — признак flaky-тестов или зависимости от окружения. Такие задания надо чинить, а не перезапускать: каждый повтор скрывает проблему и тратит минуты.
- Причины: сбои сгруппированы по первой строке ошибки — `AssertionError`, `TimeoutError`, `E501`. С большим числом запусков такая группировка показывает, что чинить первым: повторяющийся таймаут базы важнее единичной опечатки.

## Когда что использовать

| Метрика | Подходит | Не подходит, лучше |
|---|---|---|
| метрики DORA | оценка команды и динамики во времени | сравнение команд между собой и личные оценки |
| доля сбоев и перцентили | здоровье конвейера | единственное число «среднее» |
| поиск flaky по повторам | наведение порядка в тестах | единичные сбои без повторов |
| группировка по причине | выбор приоритета исправлений | малое число запусков: выводы случайны |

Сравнение: метрика, ставшая целью, перестаёт быть мерой (закон Гудхарта): если мерить только частоту выкатов, команда начнёт дробить изменения на пустые. DORA используют в связке (скорость и стабильность вместе) и для динамики. Вывод журналов, аннотаций и сводок описан ниже в разделе о журналах.

## Попробуйте сами

1. Уберите из `RUNS` повторный запуск `b2/unit` (успешный). Что покажет поиск нестабильных?
2. Почему для времени лучше медиана и 90-й перцентиль, чем среднее?
3. Что делать с заданием, которое «починилось перезапуском»?

<details>
<summary>Ответы</summary>

1. Останется только `('c3', 'unit')`: у `b2` теперь только сбой, и повтор без изменений не зафиксирован.
2. Среднее смешивает типичное и редкое: один долгий запуск сдвигает его вверх, хотя большинство идёт за 6 минут. Медиана показывает типичное, перцентиль — худший ожидаемый случай.
3. Считать это сигналом: найти причину (состояние гонки, таймаут, общее состояние), исправить или временно изолировать тест, а не перезапускать молча.

</details>

## Итоги

- DORA измеряет скорость и стабильность поставки и показывает динамику, а не оценивает людей.
- Здоровье конвейера — доля сбоев, перцентили времени, число повторов.
- Нестабильные задания находят по разным исходам на одном коммите.
- Сбои группируют по причине, чтобы чинить самое частое.

**Дальше:** основы CI/CD разобраны от первого конвейера до метрик; продвинутые приёмы каждой темы — в материалах [следующего уровня](advanced.ru.md), а закрепить пройденное помогают [квиз и упражнения](quiz.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): API, разбор падений, debug, перезапуски
- [17 · Скорость и монорепозитории](../17-performance-and-monorepos/basics.ru.md) — критический путь

## Источники

- [DORA: software delivery performance metrics](https://dora.dev/guides/dora-metrics/)
- [DORA: history of the metrics](https://dora.dev/insights/dora-metrics-history)
- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Actions metrics](https://docs.github.com/en/actions/concepts/metrics)
