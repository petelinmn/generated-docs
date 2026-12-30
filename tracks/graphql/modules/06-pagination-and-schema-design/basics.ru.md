---
title: "Пагинация и дизайн схемы: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Пагинация и дизайн схемы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-resolvers/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В каталоге «Лавки чая» тысячи позиций. Отдавать всё нельзя, а пока покупатель листает, товары добавляются и снимаются с продажи.

К концу модуля читатель реализует курсорную пагинацию и понимает, чем она лучше номеров страниц.

## Модель

Закладка против номера страницы: если из книги вырвали лист, «страница 3» сдвинется, а закладка останется на месте.

```mermaid
flowchart LR
  A["Tea 1, Tea 2"] -- "after: Tea 2" --> B["Tea 3, Tea 4"] -- "after: Tea 4" --> C["Tea 5"]
```

## Основные понятия

**Пагинация** — выдача списка частями.

**Offset** — «пропусти N строк».

**Курсор** — непрозрачная метка позиции; `after` — взять следующее за ней.

**Connection** — соглашение о форме: `edges { node cursor }` и `pageInfo`.

## Подготовка

Нужны Node.js и пакет `graphql`:

```bash
npm init -y
npm install graphql@17
```

## Курсорная пагинация и удаление во время листания

После первой страницы из «таблицы» удаляется первая строка:

```js
import { buildSchema, graphql } from 'graphql';

const schema = buildSchema(`
  type Product { id: ID! name: String! }
  type ProductEdge { cursor: String! node: Product! }
  type PageInfo { hasNextPage: Boolean! endCursor: String }
  type ProductConnection { edges: [ProductEdge!]! pageInfo: PageInfo! }
  type Query { products(first: Int!, after: String): ProductConnection! }
`);

const table = [1, 2, 3, 4, 5].map(id => ({ id, name: `Tea ${id}` }));
const encode = id => Buffer.from(`product:${id}`).toString('base64');
const decode = cursor => Number(Buffer.from(cursor, 'base64').toString().split(':')[1]);

const rootValue = {
  products: ({ first, after }) => {
    const from = after ? decode(after) : 0;
    const rows = table.filter(p => p.id > from).slice(0, first + 1);
    const page = rows.slice(0, first);
    return {
      edges: page.map(node => ({ node, cursor: encode(node.id) })),
      pageInfo: { hasNextPage: rows.length > first, endCursor: page.length ? encode(page.at(-1).id) : null },
    };
  },
};

async function page(after) {
  const result = await graphql({
    schema, rootValue, variableValues: { after },
    source: 'query ($after: String) { products(first: 2, after: $after) { edges { node { name } } pageInfo { hasNextPage endCursor } } }',
  });
  const c = result.data.products;
  console.log(c.edges.map(e => e.node.name).join(', '), JSON.stringify(c.pageInfo));
  return c.pageInfo;
}

let info = await page(null);
table.splice(0, 1); // the first row is deleted between requests
while (info.hasNextPage) info = await page(info.endCursor);
```

```text
Tea 1, Tea 2 {"hasNextPage":true,"endCursor":"cHJvZHVjdDoy"}
Tea 3, Tea 4 {"hasNextPage":true,"endCursor":"cHJvZHVjdDo0"}
Tea 5 {"hasNextPage":false,"endCursor":"cHJvZHVjdDo1"}
```

Разбор:

- Курсор — base64 от `product:2`. Клиент не разбирает его, а лишь возвращает серверу.
- Условие выборки — `id > from`, поэтому удаление уже показанной строки ничего не сдвинуло: вторая страница начинается с Tea 3.
- Сервер берёт `first + 1` строку: лишняя говорит, есть ли продолжение, без отдельного подсчёта.

С offset после удаления вторая страница пропустила бы две строки из уже сдвинутого списка и начиналась бы с Tea 4: Tea 3 покупатель не увидел бы вовсе.

## Зачем такая сложная форма

`edges` даёт место для данных о связи (например, когда товар добавлен в корзину), а `pageInfo` — единый способ листать любой список. Если это не нужно, достаточно `nodes` и `pageInfo`.

## Когда использовать

| | Offset | Курсор |
|---|---|---|
| переход на страницу 17 | да | нет |
| устойчивость к изменениям | нет | да |
| скорость на дальних страницах | падает | стабильна при индексе |
| простота | выше | ниже |

Offset уместен в админских таблицах с номерами страниц и редкими изменениями.

## Попробуйте сами

<details>
<summary>Запросите <code>first: 10</code>.</summary>

Все пять товаров и <code>hasNextPage: false</code>.

</details>

<details>
<summary>Удалите строку с id курсора (Tea 2).</summary>

Ничего не сломается: условие <code>id > 2</code> не требует самой строки.

</details>

<details>
<summary>Передайте <code>first: 1000000</code>.</summary>

Сервер примера отдаст всё: предел нужно проверять в резолвере.

</details>

## Ошибки новичка

- ❌ Список без пагинации «пока данных мало».
- ❌ Курсор, который клиент собирает сам.
- ❌ Нет верхнего предела `first`.
- ❌ Сортировка по неуникальному полю без второго ключа.

## Итоги

- Курсор устойчив к изменениям.
- Сервер ограничивает страницу.
- Пагинацию закладывают сразу: добавить позже — ломающее изменение.

**Дальше:** кому что можно видеть и сколько можно просить — [модуль 07](../07-auth-and-security/overview.ru.md).

## Связанные материалы

- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Learn: Pagination](https://graphql.org/learn/pagination/)
- [Relay Cursor Connections Specification](https://relay.dev/graphql/connections.htm)
