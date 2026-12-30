---
title: "Основы GraphQL: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Основы GraphQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Этапы обработки

Parse (текст в дерево) → validate (по схеме) → execute (вызов резолверов) → сериализация. Первые два не трогают данные и хорошо кешируются.

## Спецификация и библиотеки

Спецификация задаёт язык, типы и выполнение, но не транспорт, не авторизацию и не пагинацию: это соглашения поверх неё.

## Операции

`query`, `mutation`, `subscription`. Поля верхнего уровня запроса могут выполняться параллельно, мутации — по очереди.

## Подвохи

- Порядок ключей в `data` повторяет порядок полей запроса.
- `ID` на выходе всегда строка.
- `Int` — 32 бита; крупные числа требуют своего скаляра.
- Один запрос может стоить как тысяча: лимиты по числу запросов недостаточны.

## Компромиссы

Свобода клиента против предсказуемости нагрузки.

## Code review

Плохо:

```js
const query = `{ product(id: "${userInput}") { name } }`;
```

Замечания: значение вклеено в текст: возможна инъекция в запрос и каждый запрос уникален для кеша.

Лучше: постоянный текст с `$id` и `variables: { id: userInput }`.

## Чек-лист code review

- Значения идут через переменные?
- Обрабатывает ли клиент `errors` вместе с `data`?
- Названы ли операции?
- Оправдана ли каждая `!` в схеме?

## Вопросы с собеседований

**1. Что такое GraphQL?**

<details><summary>Ответ</summary>

Язык запросов и система типов для API.

</details>

**2. Чем отличается от REST?**

<details><summary>Ответ</summary>

Форму ответа задаёт клиент, адрес один.

</details>

**3. Что такое резолвер?**

<details><summary>Ответ</summary>

Функция, дающая значение поля.

</details>

**4. Когда нет ключа `data`?**

<details><summary>Ответ</summary>

Когда ошибка до выполнения.

</details>

**5. Почему 200 при ошибке?**

<details><summary>Ответ</summary>

Запрос обработан; ошибки в теле.

</details>

**6. Что значит `!`?**

<details><summary>Ответ</summary>

Не бывает `null`.

</details>

**7. Что такое интроспекция?**

<details><summary>Ответ</summary>

Запрос самой схемы.

</details>

**8. Привязан ли GraphQL к HTTP?**

<details><summary>Ответ</summary>

Нет.

</details>

**9. Привязан ли к базе?**

<details><summary>Ответ</summary>

Нет: резолверы берут данные откуда угодно.

</details>

**10. Решает ли GraphQL проблему лишних запросов к базе?**

<details><summary>Ответ</summary>

Нет, может её усугубить.

</details>

## Шпаргалка

- Схема → запрос → проверка → резолверы → `data` + `errors`.

## Связанные материалы

- [Веб-платформа](../../../web-platform/overview.ru.md)

## Источники

- [Introspection](https://graphql.org/learn/introspection/)
- [GraphQL over HTTP (draft)](https://graphql.github.io/graphql-over-http/draft/)
