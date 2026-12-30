---
title: "Стратегии загрузки: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Стратегии загрузки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## CDC на основе журнала

Инструмент читает журнал упреждающей записи (PostgreSQL WAL, MySQL binlog) и выдаёт события `insert`, `update`, `delete`. Запросами к таблицам источник не нагружается.

> ⚠️ Проверить: запуск Debezium и настройки конкретных СУБД здесь не выполнялись.

## Порядок и дубли

События доставляются минимум один раз. Применяют по ключу только если позиция в журнале новее сохранённой:

```sql
ON CONFLICT (id) DO UPDATE SET status = excluded.status, lsn = excluded.lsn
WHERE excluded.lsn > target.lsn
```

## Слоты репликации

В PostgreSQL слот удерживает WAL, пока потребитель не прочитал; остановленный потребитель заполняет диск. Мониторинг обязателен.

## Дедупликация пакета

```sql
SELECT * FROM changes
QUALIFY row_number() OVER (PARTITION BY id ORDER BY updated_at DESC) = 1
```

## Лучшие практики

- Хранить водяной знак вместе с результатом, в одной транзакции.
- Сверять счётчики и суммы по расписанию.

## Частые ошибки

- ❌ Две версии одного ключа в одном upsert: порядок не определён.

## Связанные материалы

- [Kafka](../../../kafka/overview.ru.md)

## Источники

- [PostgreSQL: Replication slots](https://www.postgresql.org/docs/current/logicaldecoding-explanation.html)
- [Debezium: PostgreSQL connector](https://debezium.io/documentation/reference/stable/connectors/postgresql.html)
