---
title: "Пагинация и дизайн схемы"
lang: ru
track: graphql
kind: module
doc: overview
slug: 06-pagination-and-schema-design
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Пагинация и дизайн схемы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Списки отдают страницами. Курсор указывает на место в списке и не ломается при изменении данных, в отличие от номера страницы.

## Ключевые идеи

- Connection: `edges`, `node`, `cursor`, `pageInfo`.
- Курсор непрозрачен для клиента.
- Размер страницы ограничивает сервер.
- Схема описывает предметную область, а не таблицы.

## Минимальный пример

```graphql
products(first: 2, after: "cursor") {
  edges { node { name } }
  pageInfo { hasNextPage endCursor }
}
```

## Когда это нужно

- ✅ Любой список, который может вырасти.
- ❌ Короткий перечень из нескольких значений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | курсоры и connections, устойчивость страниц |
| [2. Продвинутая теория](advanced.ru.md) | дизайн имён и мутаций, фильтры |
| [3. Экспертная теория](expert.ru.md) | сортировка по составному ключу, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 06-pagination-and-schema-design level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 06-pagination-and-schema-design level 6` |

## Связанные материалы

- Раньше: [05](../05-n-plus-one-and-dataloader/overview.ru.md)
- Дальше: [07 · Доступ и безопасность](../07-auth-and-security/overview.ru.md)
- [SQL](../../../sql/overview.ru.md)
