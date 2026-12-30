---
title: "Резолверы: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Резолверы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-queries-and-mutations/overview.ru.md), `async`/`await` · **Время:** ~4 ч

## О чём этот модуль

Страница товара «Лавки чая» показывает название, цену в валюте покупателя и отзывы из отдельного сервиса. Сервис отзывов иногда падает, и из-за этого не должна пропадать вся страница.

К концу модуля читатель понимает, когда и в каком порядке вызываются функции сервера и что происходит при ошибке.

## Модель

Поручения по цепочке: начальник получает список товаров и по каждому раздаёт задания помощникам. Следующее задание выдаётся, только когда известен его предмет, а независимые задания идут одновременно.

```mermaid
flowchart TB
  Q["Query.products"] --> P1["Product 1"]
  Q --> P2["Product 2"]
  P1 --> L1["label"]
  P1 --> R1["reviews"]
  P2 --> L2["label"]
  P2 --> R2["reviews"]
  R1 --> T1["Review.text"]
```

## Основные понятия

**Резолвер** — функция `(parent, args, context, info)`.

**parent** — значение, полученное резолвером уровнем выше.

**context** — общий для запроса объект: пользователь, подключения, загрузчики.

**info** — сведения о поле и запросе.

**Резолвер по умолчанию** — берёт `parent[имя поля]`.

**Частичный ответ** — `data` с `null` на месте неудачи и запись в `errors`.

## Подготовка

Нужны Node.js и пакет `graphql`:

```bash
npm init -y
npm install graphql@17
```

## Схема в коде и порядок вызовов

До сих пор схема записывалась текстом. Здесь она собрана объектами: так резолвер пишется прямо рядом с полем.

```js
import { GraphQLSchema, GraphQLObjectType, GraphQLString, GraphQLList, GraphQLError, graphql } from 'graphql';

const log = [];

const Review = new GraphQLObjectType({
  name: 'Review',
  fields: { text: { type: GraphQLString } },
});

const Product = new GraphQLObjectType({
  name: 'Product',
  fields: {
    name: { type: GraphQLString },
    label: {
      type: GraphQLString,
      resolve: (product, args, context) => {
        log.push(`label(${product.name})`);
        return `${product.name} [${context.currency}]`;
      },
    },
    reviews: {
      type: new GraphQLList(Review),
      resolve: async product => {
        log.push(`reviews(${product.name}) start`);
        await new Promise(done => setImmediate(done));
        log.push(`reviews(${product.name}) end`);
        if (product.name === 'Black tea') {
          throw new GraphQLError('review service is down', { extensions: { code: 'UNAVAILABLE' } });
        }
        return [{ text: 'fresh' }];
      },
    },
  },
});

const schema = new GraphQLSchema({
  query: new GraphQLObjectType({
    name: 'Query',
    fields: {
      products: {
        type: new GraphQLList(Product),
        resolve: () => {
          log.push('products');
          return [{ name: 'Green tea' }, { name: 'Black tea' }];
        },
      },
    },
  }),
});

const result = await graphql({
  schema,
  source: '{ products { label reviews { text } } }',
  contextValue: { currency: 'EUR' },
});

console.log(JSON.stringify(result, null, 2));
console.log(log.join('\n'));
```

```text
{
  "errors": [
    {
      "message": "review service is down",
      "locations": [
        {
          "line": 1,
          "column": 20
        }
      ],
      "path": [
        "products",
        1,
        "reviews"
      ],
      "extensions": {
        "code": "UNAVAILABLE"
      }
    }
  ],
  "data": {
    "products": [
      {
        "label": "Green tea [EUR]",
        "reviews": [
          {
            "text": "fresh"
          }
        ]
      },
      {
        "label": "Black tea [EUR]",
        "reviews": null
      }
    ]
  }
}
products
label(Green tea)
reviews(Green tea) start
label(Black tea)
reviews(Black tea) start
reviews(Green tea) end
reviews(Black tea) end
```

### Ответ

- `label` получил валюту из `context`, а не из аргумента: она одинакова для всего запроса.
- Отзывы чёрного чая не загрузились. Вместо всей страницы пропало одно поле: `reviews: null`. Название и отзывы зелёного чая на месте.
- В `errors` есть сообщение, путь `["products", 1, "reviews"]` и свой код в `extensions`. По пути клиент понимает, какой блок экрана показать с ошибкой.

### Журнал вызовов

1. Сначала `products`: пока список не получен, резолверы его элементов вызвать не из чего.
2. Затем для каждого товара по порядку запускаются `label` и `reviews`.
3. Оба `start` появились раньше любого `end`: сервер не ждал отзывы первого товара, чтобы начать второй. Асинхронные соседи выполняются одновременно.

Две одновременные загрузки здесь удобны, но при ста товарах это сто одновременных запросов к базе — предмет [следующего модуля](../05-n-plus-one-and-dataloader/overview.ru.md).

### Что осталось за кадром

У `Review.text` и `Product.name` резолверов нет: библиотека берёт одноимённое свойство объекта. Поэтому резолверы пишут только там, где значение нужно вычислить или получить.

## Когда использовать

| Где писать логику | Что там |
|---|---|
| резолвер | разбор аргументов, вызов сервиса |
| сервис | правила и проверки прав |
| репозиторий | обращения к базе |

Два способа задать схему: **schema-first** (текст SDL, резолверы отдельно) — договор виден целиком; **code-first** (объекты или классы) — типы и код не расходятся.

## Попробуйте сами

<details>
<summary>Не запрашивайте <code>reviews</code>.</summary>

Резолвер отзывов не вызовется: выполняется только запрошенное.

</details>

<details>
<summary>Объявите <code>reviews</code> как non-null.</summary>

Ошибка обнулит элемент списка: чёрный чай пропадёт целиком.

</details>

<details>
<summary>Бросьте обычный <code>Error</code> вместо <code>GraphQLError</code>.</summary>

Сообщение попадёт в ответ, но без <code>extensions.code</code>.

</details>

## Ошибки новичка

- ❌ Общий context или кеш на все запросы.
- ❌ Отдавать клиенту тексты исключений базы.
- ❌ Проверять права только в `Query`, а не там, где берутся данные.
- ❌ Рассчитывать на порядок выполнения соседних полей.

## Итоги

- Выполнение — обход дерева.
- context живёт один запрос.
- Ошибки локализуются nullable-полями.

**Дальше:** почему сто товаров дают сто запросов — [модуль 05](../05-n-plus-one-and-dataloader/overview.ru.md).

## Связанные материалы

- [ASP.NET Core](../../../aspnet-core/overview.ru.md)

## Источники

- [Learn: Execution](https://graphql.org/learn/execution/)
- [graphql-js: resolvers](https://www.graphql-js.org/docs/resolver-anatomy/)
