---
title: "Оркестрация: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (по документации)"
status: draft
updated: 2026-12-30
---

# Оркестрация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-data-pipelines/overview.ru.md), [модуль 04](../04-loading-strategies/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В «Лавке чая» пять скриптов стоят в расписании с интервалом в полчаса: выгрузить заказы, выгрузить платежи, очистить, посчитать выручку, отправить отчёт. Когда выгрузка платежей однажды заняла час, отчёт всё равно ушёл вовремя — с половиной выручки.

К концу модуля читатель понимает, что такое DAG, как описать зависимости и что происходит при сбое задачи.

## Модель

Оркестратор — диспетчер на кухне: знает, что соус нельзя начинать до бульона, просит повторить, если подгорело, и не отдаёт блюдо, пока не готовы все части.

```mermaid
flowchart LR
  A["extract_orders"] --> C["clean"]
  B["extract_payments"] --> C
  C --> D["daily_revenue"] --> E["send_report"]
```

## Основные понятия

**Задача** (task) — один шаг: запрос, скрипт, копирование.

**DAG** (directed acyclic graph) — задачи и зависимости между ними без циклов.

**Оркестратор** — система, которая запускает DAG по расписанию или событию и хранит состояние каждого запуска.

**Запуск DAG** (DAG run) — один прогон для конкретного периода.

**Интервал данных** (data interval) — период, за который запуск обрабатывает данные.

**Повтор** (retry) — новая попытка задачи после ошибки, обычно с паузой.

**Backfill** — запуски за прошлые интервалы.

## Как выполняется граф

Ниже — не Airflow, а двадцать строк на стандартном модуле `graphlib`: порядок по зависимостям и повторы видны целиком. Выгрузка платежей дважды падает, расчёт выручки падает всегда.

```python
from graphlib import CycleError, TopologicalSorter

# task -> tasks it depends on
dag = {
    "extract_orders": set(),
    "extract_payments": set(),
    "clean": {"extract_orders", "extract_payments"},
    "daily_revenue": {"clean"},
    "send_report": {"daily_revenue"},
}

attempts = {}
def run_task(name):
    attempts[name] = attempts.get(name, 0) + 1
    if name == "extract_payments" and attempts[name] < 3:
        raise ConnectionError("provider is unavailable")
    if name == "daily_revenue":
        raise ValueError("revenue is negative")

def run(retries=2):
    order = TopologicalSorter(dag)
    order.prepare()
    state = {}
    while order.is_active():
        for name in sorted(order.get_ready()):
            if any(state[d] != "success" for d in dag[name]):
                state[name] = "upstream_failed"
            else:
                for attempt in range(1, retries + 2):
                    try:
                        run_task(name)
                        state[name] = "success"
                        break
                    except Exception as error:
                        state[name] = "failed"
                        print(f"  {name}, attempt {attempt}: {error}")
            order.done(name)
    return state

for name, result in run().items():
    print(f"{name:17} {result}")

try:
    TopologicalSorter({"a": {"b"}, "b": {"a"}}).prepare()
except CycleError as error:
    print("cycle:", error.args[1])
```

```text
  extract_payments, attempt 1: provider is unavailable
  extract_payments, attempt 2: provider is unavailable
  daily_revenue, attempt 1: revenue is negative
  daily_revenue, attempt 2: revenue is negative
  daily_revenue, attempt 3: revenue is negative
extract_orders    success
extract_payments  success
clean             success
daily_revenue     failed
send_report       upstream_failed
cycle: ['a', 'b', 'a']
```

Разбор:

- Временная ошибка платёжного провайдера прошла с третьей попытки.
- Отрицательная выручка — ошибка в данных: три попытки дали одно и то же.
- Отчёт не запускался: его предшественник не успешен. Расписание по часам отправило бы неверный отчёт.
- Цикл обнаруживается до запуска: выполнить такой граф нельзя.

Настоящий оркестратор добавляет к этому расписание, параллельность, историю, интерфейс, уведомления и перезапуск отдельных задач.

## То же в Airflow

```python
from datetime import datetime, timedelta
from airflow.sdk import DAG, task

with DAG("daily_sales", schedule="0 6 * * *", start_date=datetime(2026, 1, 1),
         catchup=False, default_args={"retries": 2, "retry_delay": timedelta(minutes=5)}):

    @task
    def extract_orders(data_interval_start=None):
        print("loading", data_interval_start)

    @task
    def daily_revenue():
        ...

    extract_orders() >> daily_revenue()
```

> ⚠️ Проверить: код не запускался — Airflow не поддерживает запуск прямо в Windows.

`schedule` задаёт расписание в формате cron, `>>` — зависимость, `default_args` — общие настройки задач. Период приходит в задачу от оркестратора, а не вычисляется по часам.

## Когда что использовать

| Инструмент | Подходит | Не подходит |
|---|---|---|
| cron, планировщик Windows | один независимый скрипт | зависимости и повторы |
| Airflow | много зависимых пакетных задач | обработка событий за секунды |
| Dagster, Prefect | похожие задачи с другим подходом к описанию | команда уже живёт на Airflow |
| CI/CD | сборка и выкладка кода | регулярная обработка данных с backfill |

Оркестратор управляет работой, но не выполняет тяжёлые вычисления сам: большие данные обрабатывают база или [Spark](../07-distributed-processing/overview.ru.md).

## Попробуйте сами

<details>
<summary>Задайте <code>retries=0</code>.</summary>

Выгрузка платежей упадёт с первой ошибки, и всё ниже получит `upstream_failed`.

</details>

<details>
<summary>Уберите исключение в <code>daily_revenue</code>.</summary>

Все пять задач завершатся успешно, отчёт отправится.

</details>

<details>
<summary>Добавьте задачу без зависимостей.</summary>

Она выполнится независимо от сбоев в остальной части графа.

</details>

## Ошибки новичка

- ❌ Одна огромная задача вместо нескольких.
- ❌ `datetime.now()` вместо интервала данных.
- ❌ Неидемпотентные задачи с повторами.
- ❌ Большие данные передаются между задачами через оркестратор.
- ❌ Тяжёлый код на уровне файла DAG.

## Итоги

- DAG описывает порядок, а не время.
- Повторы — только для идемпотентных задач.
- Сбой останавливает зависимые шаги.
- Период приходит извне.

**Дальше:** шаги преобразования удобно описывать как зависимые SQL-модели — [модуль 06](../06-transformations-with-dbt/overview.ru.md). Сенсоры и пулы — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Observability](../../../observability/overview.ru.md)

## Источники

- [Python: graphlib](https://docs.python.org/3/library/graphlib.html)
- [Airflow: DAGs](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/dags.html)
- [Airflow: Tasks](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/tasks.html)
