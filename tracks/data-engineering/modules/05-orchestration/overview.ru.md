---
title: "Оркестрация"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 05-orchestration
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (по документации)"
status: draft
updated: 2026-12-30
---

# Оркестрация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Оркестратор запускает задачи конвейера в нужном порядке и по расписанию, повторяет упавшие и показывает, что именно сломалось. Самый распространённый — Apache Airflow, где конвейер описывают кодом на Python.

## Ключевые идеи

- Конвейер — ориентированный граф задач без циклов.
- Задача запускается, когда готовы предыдущие.
- Повтор помогает от временных ошибок, но не от постоянных.
- Задача получает период параметром.

## Минимальный пример

```python
extract >> clean >> daily_revenue >> send_report
```

## Когда это нужно

- ✅ Несколько зависимых шагов, расписание, повторы, история запусков.
- ❌ Один скрипт раз в сутки — хватит планировщика задач системы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | DAG, зависимости, расписание, повторы |
| [2. Продвинутая теория](advanced.ru.md) | сенсоры, пулы, передача данных, backfill |
| [3. Экспертная теория](expert.ru.md) | устройство планировщика, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 05-orchestration level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 05-orchestration level 6` |

## Связанные материалы

- Раньше: [01 · Конвейеры данных](../01-data-pipelines/overview.ru.md), [04 · Стратегии загрузки](../04-loading-strategies/overview.ru.md)
- Дальше: [06 · Преобразования в dbt](../06-transformations-with-dbt/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
