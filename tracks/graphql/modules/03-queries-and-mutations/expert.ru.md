---
title: "Запросы и мутации: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Запросы и мутации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Объединение полей

Одинаковые имена в ответе объединяются, только если поле и аргументы совпадают; иначе нужен алиас.

## Алиасы и нагрузка

Алиасами можно вызвать дорогое поле или мутацию входа сотни раз в одном запросе — ограничители по числу HTTP-запросов этого не видят.

## Подвохи

- Не переданный и переданный `null` аргумент различаются.
- Значение по умолчанию переменной и аргумента применяются в разных случаях.
- Циклы во фрагментах запрещены.
- Транзакция на всю мутацию — решение реализации, не языка.

## Компромиссы

Точные мутации под действие (`cancelOrder`) против общих (`updateOrder`): первые яснее, вторые компактнее.

## Code review

Плохо:

```graphql
type Mutation { updateOrder(id: ID, status: String, total: Float, note: String): Boolean }
```

Замечания: всё необязательно, клиент может менять сумму, результат ничего не говорит.

Лучше: `cancelOrder(input: CancelOrderInput!): CancelOrderPayload!` с заказом и `userErrors`.

## Чек-лист code review

- Есть ли один `input` и payload?
- Что при повторном вызове?
- Какие отказы ожидаемы и описаны?
- Не меняет ли `query` данные?

## Вопросы с собеседований

**1. Query против mutation?**

<details><summary>Ответ</summary>

Чтение против изменения; мутации идут по очереди.

</details>

**2. Зачем переменные?**

<details><summary>Ответ</summary>

Безопасность, кеш, типы.

</details>

**3. Что такое алиас?**

<details><summary>Ответ</summary>

Другое имя поля в ответе.

</details>

**4. Что такое фрагмент?**

<details><summary>Ответ</summary>

Именованный набор полей.

</details>

**5. Транзакционна ли мутация из двух полей?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Где отказы бизнес-правил?**

<details><summary>Ответ</summary>

В данных payload.

</details>

**7. Что такое `input`?**

<details><summary>Ответ</summary>

Тип объекта-аргумента.

</details>

**8. Как сделать повтор безопасным?**

<details><summary>Ответ</summary>

Ключ идемпотентности.

</details>

**9. Чем опасны алиасы?**

<details><summary>Ответ</summary>

Умножают работу в одном запросе.

</details>

**10. `null` и отсутствие аргумента?**

<details><summary>Ответ</summary>

Различаются.

</details>

## Шпаргалка

- `input` + payload + `userErrors`.

## Связанные материалы

- [SQL](../../../sql/overview.ru.md), [микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Spec: Normal and Serial Execution](https://spec.graphql.org/September2025/#sec-Normal-and-Serial-Execution)
- [graphql-js: mutations](https://www.graphql-js.org/docs/mutations-and-input-types/)
