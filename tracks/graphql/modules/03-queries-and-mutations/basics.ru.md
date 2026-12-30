---
title: "Запросы и мутации: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Запросы и мутации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-schema-and-types/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Покупатель «Лавки чая» оформляет заказ. Нужно передать товар и количество, получить созданный заказ, а при количестве 0 — объяснить, какое поле неверно, чтобы приложение подсветило его.

К концу модуля читатель пишет такие операции и различает два вида ошибок.

## Модель

Бланк заказа. Переменные — пустые графы с указанным форматом; фрагмент — часто используемый набор граф; ответ мутации — квитанция: либо заказ, либо перечень замечаний.

```mermaid
flowchart TB
  M["mutation placeOrder"] --> V{"input valid for the schema?"}
  V -->|no| E["errors, nothing runs"]
  V -->|yes| B{"business rules ok?"}
  B -->|no| U["userErrors in data"]
  B -->|yes| O["order in data"]
```

## Основные понятия

**Аргумент** — параметр поля: `order(id: "1")`.

**Переменная** — `$input`, значение передаётся отдельно.

**Фрагмент** — именованный набор полей.

**Алиас** — другое имя поля в ответе: `first: order(…)`.

**Input-тип** — тип аргумента-объекта.

**Payload** — тип ответа мутации.

**userErrors** — ожидаемые отказы, описанные полями схемы.

## Подготовка

Нужны Node.js и пакет `graphql` — эталонная реализация на JavaScript:

```bash
npm init -y
npm install graphql@17
```

## Заказ: успех и два отказа

```js
import { buildSchema, graphql } from 'graphql';

const schema = buildSchema(`
  type Order { id: ID! item: String! quantity: Int! }

  input OrderInput { item: String! quantity: Int! = 1 }

  type OrderPayload { order: Order userErrors: [UserError!]! }
  type UserError { field: String! message: String! }

  type Query { order(id: ID!): Order }
  type Mutation { placeOrder(input: OrderInput!): OrderPayload! }
`);

const orders = new Map();
const rootValue = {
  order: ({ id }) => orders.get(id),
  placeOrder: ({ input }) => {
    if (input.quantity < 1) {
      return { order: null, userErrors: [{ field: 'quantity', message: 'must be positive' }] };
    }
    const order = { id: String(orders.size + 1), ...input };
    orders.set(order.id, order);
    return { order, userErrors: [] };
  },
};

async function run(source, variableValues) {
  console.log(JSON.stringify(await graphql({ schema, source, rootValue, variableValues }), null, 2));
}

const place = `
  mutation Place($input: OrderInput!) {
    placeOrder(input: $input) { order { ...OrderFields } userErrors { field message } }
  }
  fragment OrderFields on Order { id item quantity }
`;

await run(place, { input: { item: 'Sencha' } });
await run(place, { input: { item: 'Sencha', quantity: 0 } });
await run(place, { input: { quantity: 2 } });
await run('{ first: order(id: "1") { item } second: order(id: "2") { item } }');
```

```text
{
  "data": {
    "placeOrder": {
      "order": {
        "id": "1",
        "item": "Sencha",
        "quantity": 1
      },
      "userErrors": []
    }
  }
}
{
  "data": {
    "placeOrder": {
      "order": null,
      "userErrors": [
        {
          "field": "quantity",
          "message": "must be positive"
        }
      ]
    }
  }
}
{
  "errors": [
    {
      "message": "Variable \"$input\" has invalid value: Expected value of type \"OrderInput\" to include required field \"item\", found: { quantity: 2 }.",
      "locations": [
        {
          "line": 2,
          "column": 18
        }
      ]
    }
  ]
}
{
  "data": {
    "first": {
      "item": "Sencha"
    },
    "second": null
  }
}
```

Разбор по порядку вызовов:

1. Передан только `item`. `quantity` получил значение по умолчанию 1 из схемы.
2. `quantity: 0` соответствует типу `Int!`, поэтому мутация выполнилась и сама вернула отказ: `order: null` и `userErrors`. Это обычные данные: клиент выбирает нужные поля и получает их.
3. Без `item` переменная не соответствует типу. Ошибка в `errors`, резолвер не вызывался.
4. Алиасы `first` и `second` позволяют запросить одно поле дважды. Заказа 2 нет, потому что вторая мутация ничего не создала.

Фрагмент `OrderFields` объявлен в том же документе и подставляется на место `...OrderFields`.

## Какая ошибка куда

| Случай | Где | Пример |
|---|---|---|
| запрос не соответствует схеме | `errors` | нет обязательного поля |
| ожидаемый отказ по правилам | поле payload | товара нет в наличии |
| сбой сервера или источника | `errors` | база недоступна |

Ожидаемые отказы — часть интерфейса: их видно в схеме, для них генерируются типы, и клиент не разбирает тексты сообщений.

## Когда использовать

| Приём | Когда |
|---|---|
| переменные | всегда, когда значение приходит извне |
| фрагменты | один набор полей нужен в нескольких местах или компоненте |
| алиасы | одно поле с разными аргументами |
| `userErrors` или union результата | отказы, которые клиент обрабатывает |

Альтернатива `userErrors` — `union PlaceOrderResult = Order | OutOfStock`: строже, но многословнее.

## Попробуйте сами

<details>
<summary>Передайте <code>quantity: "2"</code> строкой.</summary>

Ошибка: строка не преобразуется в <code>Int</code>.

</details>

<details>
<summary>Уберите алиасы в последнем запросе.</summary>

Ошибка проверки: два поля <code>order</code> с разными аргументами не объединяются.

</details>

<details>
<summary>Отправьте первую мутацию дважды.</summary>

Будет два заказа: мутации сами по себе не идемпотентны.

</details>

## Ошибки новичка

- ❌ Мутация с именем `updateData`.
- ❌ Возвращать из мутации `Boolean`.
- ❌ Отказы бизнес-правил только строкой в `errors`.
- ❌ Десять аргументов вместо одного `input`.

## Итоги

- Значения — переменными.
- Мутация возвращает объект и `userErrors`.
- Тип проверяет схема, правила — код.

**Дальше:** как сервер выполняет всё это — [модуль 04](../04-resolvers/overview.ru.md).

## Связанные материалы

- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [Learn: Mutations](https://graphql.org/learn/mutations/)
- [Spec: Variables](https://spec.graphql.org/September2025/#sec-Language.Variables)
