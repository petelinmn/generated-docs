---
title: "Схема и типы: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Схема и типы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Распространение null

Ошибка выполнения в поле даёт `null` в нём; если тип non-null — в ближайшем nullable предке. Соседние поля этого предка теряются, ошибка в `errors` остаётся одна.

## Порядок выбора типа

Для interface и union сервер определяет конкретный тип: `resolveType`, `isTypeOf` или `__typename` в данных.

## Подвохи

- Добавление значения `enum` или члена `union` ломает клиентов с исчерпывающим `switch`.
- Интерфейс может реализовывать интерфейс.
- Типы для ввода не могут быть union; для «одного из» есть `@oneOf`.
- Пустой объектный тип запрещён.

## Компромиссы

Строгость `!` удобна клиенту, но хрупка при частичных отказах.

## Code review

Плохо:

```graphql
type Query { me: User! recommendations: [Product!]! }
```

Замечания: отказ сервиса рекомендаций обнулит весь ответ вместе с профилем.

Лучше: `recommendations: [Product!]` — тогда пропадут только рекомендации.

## Чек-лист code review

- Что обнулится при отказе каждого источника?
- Есть ли описания и причины устаревания?
- Не скрывается ли структура в `JSON`?
- Отделены ли input-типы?

## Вопросы с собеседований

**1. Какие встроенные скаляры?**

<details><summary>Ответ</summary>

`Int`, `Float`, `String`, `Boolean`, `ID`.

</details>

**2. Nullable или нет по умолчанию?**

<details><summary>Ответ</summary>

Nullable.

</details>

**3. Что такое `[T!]`?**

<details><summary>Ответ</summary>

Список может быть `null`, элементы — нет.

</details>

**4. Куда поднимается `null`?**

<details><summary>Ответ</summary>

К ближайшему nullable предку.

</details>

**5. Interface против union?**

<details><summary>Ответ</summary>

Общие поля против их отсутствия.

</details>

**6. Что такое `__typename`?**

<details><summary>Ответ</summary>

Имя конкретного типа.

</details>

**7. Зачем `input`?**

<details><summary>Ответ</summary>

Типы аргументов отдельны от выходных.

</details>

**8. Как передать дату?**

<details><summary>Ответ</summary>

Своим скаляром.

</details>

**9. Опасно ли добавить значение enum?**

<details><summary>Ответ</summary>

Для клиентов — да.

</details>

**10. Что делает `@skip`?**

<details><summary>Ответ</summary>

Пропускает поле по условию.

</details>

## Шпаргалка

- `!` — только там, где значение есть всегда.

## Связанные материалы

- [Базы данных: SQL](../../../sql/overview.ru.md)

## Источники

- [Spec: Type System](https://spec.graphql.org/September2025/#sec-Type-System)
- [graphql-js: custom scalars](https://www.graphql-js.org/docs/custom-scalars/)
