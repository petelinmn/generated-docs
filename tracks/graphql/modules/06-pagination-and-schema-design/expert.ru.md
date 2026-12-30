---
title: "Пагинация и дизайн схемы: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Пагинация и дизайн схемы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Глобальные идентификаторы

Interface `Node { id: ID! }` и запрос `node(id:)` позволяют клиенту перезагрузить любой объект и кешировать по id.

## Курсор и безопасность

Base64 — не шифрование: клиент может подделать курсор, поэтому значения из него проверяют и не доверяют им права.

## Подвохи

- `hasPreviousPage` при прямом листании часто неточен по соглашению.
- Изменение поля сортировки переносит строку между страницами.
- `first: 0` и отрицательные значения нужно отклонять.

## Компромиссы

Единообразие connections против многословности.

## Code review

Плохо:

```graphql
type Query { products(page: Int, size: Int): [ProductRow] }
```

Замечания: нет предела и признака продолжения, номера страниц неустойчивы, имя отражает таблицу.

Лучше: `products(first: Int!, after: String): ProductConnection!` с пределом `first`.

## Чек-лист code review

- Есть ли предел страницы?
- Устойчива ли сортировка?
- Непрозрачен ли курсор?
- Не протекают ли таблицы в схему?

## Вопросы с собеседований

**1. Offset против курсора?**

<details><summary>Ответ</summary>

Пропуск строк против позиции.

</details>

**2. Что такое connection?**

<details><summary>Ответ</summary>

Соглашение о форме страницы.

</details>

**3. Зачем `first + 1`?**

<details><summary>Ответ</summary>

Узнать о продолжении.

</details>

**4. Почему курсор непрозрачен?**

<details><summary>Ответ</summary>

Свобода менять устройство.

</details>

**5. Составной курсор?**

<details><summary>Ответ</summary>

Поле сортировки и id.

</details>

**6. Дорого ли `totalCount`?**

<details><summary>Ответ</summary>

Часто да.

</details>

**7. Зачем `edges`?**

<details><summary>Ответ</summary>

Данные о связи и курсор.

</details>

**8. Можно ли добавить пагинацию позже?**

<details><summary>Ответ</summary>

Только ломающим изменением или новым полем.

</details>

**9. Что такое `Node`?**

<details><summary>Ответ</summary>

Интерфейс с глобальным id.

</details>

**10. Защищает ли base64?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

- `first` с пределом, `after`, уникальная сортировка.

## Связанные материалы

- [SQL](../../../sql/overview.ru.md)

## Источники

- [Relay: Global Object Identification](https://relay.dev/graphql/objectidentification.htm)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/current/queries-limit.html)
