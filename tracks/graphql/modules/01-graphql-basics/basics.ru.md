---
title: "Основы GraphQL: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Основы GraphQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** JavaScript, HTTP и JSON · **Время:** ~3 ч

## О чём этот модуль

Мобильному приложению «Лавки чая» на карточке товара нужны название и цена, а веб-сайту — ещё описание, остаток и отзывы. С обычным REST API приходится выбирать: отдавать всем всё, заводить отдельные адреса под каждый экран или делать несколько запросов подряд.

GraphQL решает это иначе: сервер один раз описывает, что у него есть, а клиент в каждом запросе говорит, что ему нужно. К концу модуля читатель умеет написать простую схему, выполнить запрос локально и по HTTP и прочитать ответ с ошибками.

## Модель

Меню и заказ. Схема — это меню: что вообще бывает и из чего состоит. Запрос — заказ: выбранные позиции. Кухня (сервер) приносит ровно заказанное, а блюдо, которого нет в меню, отклоняется сразу, ещё до кухни.

```mermaid
sequenceDiagram
  participant C as client
  participant S as GraphQL server
  participant D as data
  C->>S: query: the fields it wants
  S->>S: parse and validate against the schema
  S->>D: resolve the fields
  S-->>C: data with the same shape, plus errors
```

## Основные понятия

**Схема** (schema) — описание типов и того, что можно запросить и изменить.

**Тип** — именованный набор полей, например `Product`.

**Поле** — то, что выбирают в запросе: `name`, `price`.

**Запрос** (query) — операция чтения; **мутация** — операция изменения.

**Резолвер** — функция на сервере, которая добывает значение поля.

**Эталонная реализация** — библиотека graphql-js, следующая спецификации.

Запись `!` после типа означает «не бывает `null`», а `[Product!]!` — непустое по значению поле со списком, в котором нет `null`.

## Подготовка

Нужны Node.js и пакет `graphql` — эталонная реализация на JavaScript:

```bash
npm init -y
npm install graphql@17
```

Схема и данные, общие для примеров модуля, — файл `shop.mjs`:

```js
import { buildSchema } from 'graphql';

export const schema = buildSchema(`
  type Query {
    product(id: ID!): Product
    products: [Product!]!
  }

  type Product {
    id: ID!
    name: String!
    price: Float!
    stock: Int
  }
`);

const products = [
  { id: '1', name: 'Green tea', price: 4.5, stock: 12 },
  { id: '2', name: 'Black tea', price: 3.9, stock: 0 },
];

export const root = {
  product: ({ id }) => products.find(p => p.id === id),
  products: () => products,
};
```

Схема записана на языке SDL (Schema Definition Language). Объект `root` содержит функции верхнего уровня: по одной на поле типа `Query`. Поля `name` и `price` резолверов не требуют: по умолчанию берётся свойство объекта с тем же именем.

## Первые запросы

Файл `first.mjs`, запуск `node first.mjs`:

```js
import { graphql } from 'graphql';
import { schema, root } from './shop.mjs';

async function run(source) {
  const result = await graphql({ schema, source, rootValue: root });
  console.log(JSON.stringify(result, null, 2));
}

await run('{ product(id: "1") { name price } }');
await run('{ products { name } }');
await run('{ product(id: "1") { title } }');
await run('{ product(id: "9") { name } }');
```

Вывод:

```text
{
  "data": {
    "product": {
      "name": "Green tea",
      "price": 4.5
    }
  }
}
{
  "data": {
    "products": [
      {
        "name": "Green tea"
      },
      {
        "name": "Black tea"
      }
    ]
  }
}
{
  "errors": [
    {
      "message": "Cannot query field \"title\" on type \"Product\".",
      "locations": [
        {
          "line": 1,
          "column": 22
        }
      ]
    }
  ]
}
{
  "data": {
    "product": null
  }
}
```

Разбор:

1. Ответ повторяет форму запроса: попросили `name` и `price` — получили ровно их, без `stock`.
2. Список `products` вернул объекты с одним полем, потому что запрошено одно.
3. Поле `title` в схеме отсутствует. Запрос отклонён **до выполнения**: в ответе есть `errors`, а ключа `data` нет вовсе. Ни один резолвер не вызывался.
4. Товара с `id: "9"` нет — это не ошибка: поле `product` объявлено без `!`, поэтому `null` — законный ответ.

Разница между третьим и четвёртым случаем важна клиенту: в одном запрос написан неверно и повторять его бесполезно, в другом всё верно, просто данных нет.

## По HTTP

В настоящем приложении запрос идёт по сети. Обычно это `POST` на один адрес с JSON из полей `query` и `variables`. Минимальный сервер на стандартной библиотеке Node.js:

```js
import { createServer } from 'node:http';
import { graphql } from 'graphql';
import { schema, root } from './shop.mjs';

const server = createServer(async (request, response) => {
  let body = '';
  for await (const chunk of request) body += chunk;
  const { query, variables } = JSON.parse(body);
  const result = await graphql({ schema, source: query, rootValue: root, variableValues: variables });
  response.writeHead(200, { 'content-type': 'application/json' });
  response.end(JSON.stringify(result));
});

await new Promise(done => server.listen(0, '127.0.0.1', done));
const url = `http://127.0.0.1:${server.address().port}/graphql`;

for (const query of ['query ($id: ID!) { product(id: $id) { name stock } }', '{ nope }']) {
  const reply = await fetch(url, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ query, variables: { id: '2' } }),
  });
  console.log(reply.status, await reply.text());
}

server.close();
```

```text
200 {"data":{"product":{"name":"Black tea","stock":0}}}
200 {"errors":[{"message":"Cannot query field \"nope\" on type \"Query\".","locations":[{"line":1,"column":3}]}]}
```

Оба ответа пришли с кодом 200, хотя второй запрос ошибочен. Клиент не может судить об успехе по коду HTTP — нужно смотреть на `errors`. Значение `$id` передано отдельно в `variables`, а не вклеено в текст запроса.

> ⚠️ Проверить: черновая спецификация GraphQL over HTTP и тип `application/graphql-response+json` предписывают в части случаев коды 4xx; поведение конкретного сервера проверяйте по его документации.

В готовых проектах вместо такого кода берут сервер вроде Apollo Server или GraphQL Yoga: они добавляют разбор запросов, веб-интерфейс для экспериментов и обработку ошибок.

## Когда использовать

Подходит: экраны с разными наборами полей; данные, связанные в граф (товар → отзывы → авторы); несколько команд клиентов, которым нужна одна договорённость с типами.

Не подходит: простое API из нескольких операций; передача файлов и потоков байтов; случаи, где всё держится на кешировании HTTP по адресу.

| Критерий | REST | GraphQL | [gRPC](../../../grpc-and-protobuf/overview.ru.md) |
|---|---|---|---|
| форму ответа задаёт | сервер | клиент | сервер |
| схема | по желанию (OpenAPI) | обязательна | обязательна (`.proto`) |
| формат | обычно JSON | JSON | двоичный |
| HTTP-кеш по адресу | естественный | требует приёмов | нет |
| из браузера | напрямую | напрямую | через прослойку |
| типичное место | публичные API | API для приложений | между сервисами |

## Попробуйте сами

<details>
<summary>Добавьте в запрос поле <code>stock</code>.</summary>

Оно появится в ответе; сервер менять не нужно: поле уже есть в схеме.

</details>

<details>
<summary>Запросите <code>{ product(id: "1") }</code> без вложенных полей.</summary>

Ошибка проверки: у объектного типа нужно выбрать поля. Звёздочки в GraphQL нет.

</details>

<details>
<summary>Уберите у товара свойство <code>name</code>.</summary>

Поле объявлено <code>String!</code>: придёт ошибка, а товар целиком станет <code>null</code>.

</details>

## Ошибки новичка

- ❌ Считать код 200 признаком успеха.
- ❌ Склеивать значения с текстом запроса.
- ❌ Ставить `!` везде «для строгости».
- ❌ Переносить REST один в один: поле на каждый адрес.

## Итоги

- Схема объявляет, клиент выбирает.
- Неверный запрос отклоняется до выполнения.
- `data` и `errors` могут прийти вместе.
- Транспорт обычно — `POST` с JSON.

**Дальше:** какие типы бывают и что делает `null` — [модуль 02](../02-schema-and-types/overview.ru.md).

## Связанные материалы

- [ASP.NET Core](../../../aspnet-core/overview.ru.md), [JavaScript](../../../javascript/overview.ru.md)

## Источники

- [Learn: Queries](https://graphql.org/learn/queries/)
- [Serving over HTTP](https://graphql.org/learn/serving-over-http/)
- [graphql-js](https://www.graphql-js.org/)
