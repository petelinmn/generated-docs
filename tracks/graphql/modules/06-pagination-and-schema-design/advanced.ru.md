---
title: "Пагинация и дизайн схемы: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Пагинация и дизайн схемы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Составной курсор

При сортировке по цене в курсор кладут цену и id:

```sql
SELECT * FROM products
WHERE (price, id) > ($1, $2)
ORDER BY price, id
LIMIT $3;
```

## Назад

`last` и `before` выбирают в обратном порядке и переворачивают результат.

## totalCount

Отдельный дорогой запрос: добавляйте полем, которое считается, только когда его просят.

## Дизайн

Имена по предметной области; связи — полями-объектами (`author`), а не `authorId`; фильтры — одним `input`.

## Частые ошибки

- ❌ Повторить в схеме таблицы базы со всеми внутренними полями.

## Связанные материалы

- [SQL](../../../sql/overview.ru.md)

## Источники

- [Relay: Global Object Identification](https://relay.dev/graphql/objectidentification.htm)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/current/queries-limit.html)
