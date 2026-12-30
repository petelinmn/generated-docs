---
title: "Управление данными и стоимость: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Управление данными и стоимость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ограничение по строкам и столбцам

```sql
CREATE VIEW customers_masked AS
SELECT id, city, substr(email, 1, 1) || '***' AS email FROM customers;
```

Права выдают на представление, а не на таблицу. Многие хранилища имеют встроенные политики.

## Сроки хранения

По партициям: удалить старше N; учесть копии, выгрузки, резервные копии и старые версии таблиц.

## Удаление по запросу

Lineage показывает, куда попали данные человека. Проще, когда прямые идентификаторы лежат в одной таблице, а остальные ссылаются на суррогатный ключ.

## Учёт расходов

Теги по командам и конвейерам, бюджеты и уведомления, рейтинг дорогих запросов.

## Лучшие практики

- Описания и теги PII рядом с кодом моделей.
- Пересмотр доступов по расписанию.

## Частые ошибки

- ❌ Выгрузки в личные файлы, выпадающие из учёта.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [PostgreSQL: Row security policies](https://www.postgresql.org/docs/current/ddl-rowsecurity.html)
- [FinOps Foundation: Framework](https://www.finops.org/framework/)
