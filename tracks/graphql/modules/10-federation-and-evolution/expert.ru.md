---
title: "Федерация и развитие: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Федерация и развитие: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Владение

У каждого типа и поля есть команда; изменения общей части проходят ревью схемы.

## Альтернативы федерации

Schema stitching, шлюз с ручными резолверами, BFF. Открытый стандарт композиции разрабатывается рабочей группой GraphQL.

## Подвохи

- Расширение `union` и `enum` «опасно», а не ломающее, но ломает исчерпывающие `switch`.
- Ужесточение входного типа ломает, ослабление — нет; для выходного наоборот.
- Отказ одного subgraph даёт частичные ответы: нужны nullable-поля.
- Композиция может не собраться из-за конфликта типов.

## Компромиссы

Автономия команд против сложности платформы.

## Code review

Плохо:

```graphql
# "small cleanup"
type Product { id: ID! title: String! }
```

Замечания: поле `name` удалено сразу: все старые клиенты получат ошибку проверки.

Лучше: добавить `title`, пометить `name` устаревшим, удалить после метрик.

## Чек-лист code review

- Есть ли ломающие изменения?
- Указана ли причина устаревания?
- Кто использует удаляемое?
- Кто владелец типа?

## Вопросы с собеседований

**1. Как версионируют GraphQL?**

<details><summary>Ответ</summary>

Обычно никак: добавление и устаревание.

</details>

**2. Что ломает клиента?**

<details><summary>Ответ</summary>

Удаление, смена типа, новый обязательный аргумент.

</details>

**3. Безопасно ли добавить поле?**

<details><summary>Ответ</summary>

Да.

</details>

**4. А значение enum?**

<details><summary>Ответ</summary>

Опасно.

</details>

**5. Что такое supergraph?**

<details><summary>Ответ</summary>

Объединённая схема.

</details>

**6. Что делает `@key`?**

<details><summary>Ответ</summary>

Задаёт ключ сущности.

</details>

**7. Роль роутера?**

<details><summary>Ответ</summary>

План и объединение.

</details>

**8. Когда федерация оправдана?**

<details><summary>Ответ</summary>

Несколько независимых команд.

</details>

**9. Как понять, что поле не нужно?**

<details><summary>Ответ</summary>

Метрики использования.

</details>

**10. Что проверять в CI?**

<details><summary>Ответ</summary>

Совместимость схемы.

</details>

## Шпаргалка

- Добавить → пометить → измерить → удалить.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Federation directives](https://www.apollographql.com/docs/graphos/schema-design/federated-schemas/reference/directives)
- [GraphQL composite schemas working group](https://github.com/graphql/composite-schemas-spec)
