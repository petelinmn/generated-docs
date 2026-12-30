---
title: "Конвейеры данных: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Конвейеры данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Слои данных

| Слой | Содержимое | Правило |
|---|---|---|
| raw (bronze) | как прислал источник | только добавляем |
| staging (silver) | типы, дубли, имена | без бизнес-логики |
| marts (gold) | ответы на вопросы | пересчитываемо из слоёв ниже |

## Сбои

- **Временные** (сеть, лимит API) — повтор с растущей паузой.
- **Постоянные** (неверный формат) — повтор не поможет: строку откладывают в таблицу ошибок (dead-letter) и сообщают.
- **Частичные** — запись периода должна быть атомарной.

## Обещания получателям

SLA формулируют измеримо: «витрина за вчера готова к 07:00 в 99% дней». Отслеживают свежесть (когда обновлялось), объём и нарушения схемы.

## Лучшие практики

- Каждая задача — один период и один результат.
- Метка загрузки и идентификатор запуска в каждой строке сырого слоя.
- Код и расписание в репозитории.

## Частые ошибки

- ❌ Бесконечные повторы постоянной ошибки.
- ❌ Молча отбрасывать плохие строки.

## Связанные материалы

- [Оркестрация](../05-orchestration/overview.ru.md), [Качество данных](../10-data-quality/overview.ru.md)

## Источники

- [Azure Architecture Center: Retry pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry)
- [Databricks: Medallion architecture](https://docs.databricks.com/aws/en/lakehouse/medallion)
