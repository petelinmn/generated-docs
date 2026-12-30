---
title: "Резолверы: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Резолверы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Алгоритм

Собрать поля выбранного типа (с учётом фрагментов и директив) → для каждого вызвать резолвер → «завершить» значение по типу: скаляр сериализуется, объект обходится дальше, список — поэлементно, `null` в non-null поднимается вверх.

## info

`info.fieldNodes`, `info.path`, `info.returnType` позволяют, например, выбрать из базы только нужные столбцы.

## Подвохи

- Поля верхнего уровня мутации идут по очереди, вложенные — параллельно.
- Резолвер может вернуть функцию-свойство объекта — она тоже вызывается.
- После ошибки non-null соседние асинхронные резолверы могут ещё выполняться.

## Компромиссы

Оптимизация по `info` быстра, но связывает слой данных с формой запроса.

## Code review

Плохо:

```js
const context = { user: null, cache: new Map() };
server.on('request', req => { context.user = authenticate(req); /* ... */ });
```

Замечания: один объект на все запросы: пользователь одного запроса подменяется другим, кеш отдаёт чужое.

Лучше: создавать context внутри обработчика запроса. Фрагмент не запускался.

## Чек-лист code review

- Создаётся ли context на запрос?
- Тонки ли резолверы?
- Что увидит клиент при исключении?
- Где проверяются права?

## Вопросы с собеседований

**1. Аргументы резолвера?**

<details><summary>Ответ</summary>

parent, args, context, info.

</details>

**2. Что делает резолвер по умолчанию?**

<details><summary>Ответ</summary>

Берёт одноимённое свойство.

</details>

**3. Выполняются ли соседние поля параллельно?**

<details><summary>Ответ</summary>

В `query` — да, если асинхронны.

</details>

**4. Что такое частичный ответ?**

<details><summary>Ответ</summary>

`data` вместе с `errors`.

</details>

**5. Зачем `extensions.code`?**

<details><summary>Ответ</summary>

Машинная обработка ошибок.

</details>

**6. Schema-first против code-first?**

<details><summary>Ответ</summary>

Текст против кода как источника.

</details>

**7. Где держать пользователя?**

<details><summary>Ответ</summary>

В context.

</details>

**8. Что в `path`?**

<details><summary>Ответ</summary>

Путь к полю в ответе.

</details>

**9. Как тестировать без HTTP?**

<details><summary>Ответ</summary>

`graphql()` напрямую.

</details>

**10. Вызывается ли резолвер незапрошенного поля?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

- Тонкий резолвер, context на запрос, nullable там, где может сломаться.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [graphql-js: errors](https://www.graphql-js.org/docs/graphql-errors/)
- [Spec: Errors](https://spec.graphql.org/September2025/#sec-Errors)
