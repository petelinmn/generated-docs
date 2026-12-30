---
title: "Преобразования в dbt: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Преобразования в dbt: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Материализации

| Вид | Что | Когда |
|---|---|---|
| view | запрос без хранения | лёгкие преобразования |
| table | пересоздаётся целиком | умеренный объём |
| incremental | добавляет новое | большие таблицы |
| ephemeral | подставляется в запрос | промежуточные шаги |

## Инкрементальная модель

```sql
{{ config(materialized='incremental', unique_key='order_id') }}
select * from {{ ref('stg_orders') }}
{% if is_incremental() %}
where updated_at > (select max(updated_at) - interval 1 day from {{ this }})
{% endif %}
```

Действуют [те же ловушки](../04-loading-strategies/basics.ru.md), что у любого инкремента. `dbt build --full-refresh` пересоздаёт таблицу.

## Snapshots

Сохраняют историю изменяющейся таблицы по правилам SCD 2.

## Sources

Объявленные источники участвуют в графе и проверяются на свежесть.

## Лучшие практики

- Слои `staging` → `intermediate` → `marts`.
- В CI строить только изменённое и зависимое (`state:modified+`).

## Частые ошибки

- ❌ Инкремент без `unique_key` при обновляемых строках.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [dbt: Incremental models](https://docs.getdbt.com/docs/build/incremental-models)
- [dbt: Node selection](https://docs.getdbt.com/reference/node-selection/syntax)
