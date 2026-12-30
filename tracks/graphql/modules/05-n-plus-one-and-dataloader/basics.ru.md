---
title: "N+1 и DataLoader: базовая теория"
lang: ru
track: graphql
kind: module
doc: basics
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 и DataLoader: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-resolvers/overview.ru.md), промисы · **Время:** ~3 ч

## О чём этот модуль

Страница отзывов «Лавки чая» показывает пять отзывов с именами авторов. В журнале базы — шесть запросов, а при пятистах отзывах их будет пятьсот один.

К концу модуля читатель видит эту проблему в журнале и устраняет её.

## Модель

Курьер, бегающий в магазин за каждым яйцом отдельно, против списка покупок: сначала собрать, что всем нужно, потом сходить один раз.

```mermaid
sequenceDiagram
  participant R as resolvers
  participant L as DataLoader
  participant D as database
  R->>L: load(1)
  R->>L: load(2)
  R->>L: load(1)
  L->>D: SELECT ... WHERE id IN (1, 2)
  D-->>L: two rows
  L-->>R: values by key
```

## Основные понятия

**N+1** — один запрос за списком и по запросу на каждый из N элементов.

**Пакетирование** (batching) — объединение обращений в одно.

**DataLoader** — небольшая библиотека для пакетирования и кеша по ключу.

**Пакетная функция** — принимает массив ключей и возвращает промис массива той же длины и в том же порядке.

**Кеш запроса** — повторный `load` того же ключа не обращается к источнику.

## Подготовка

Кроме `graphql` нужен пакет `dataloader`:

```bash
npm init -y
npm install graphql@17 dataloader
```

## Один запрос, два способа

Объект `db` изображает базу и записывает «выполненные запросы», чтобы их можно было посчитать.

```js
import { buildSchema, graphql } from 'graphql';
import DataLoader from 'dataloader';

const schema = buildSchema(`
  type Author { id: ID! name: String! }
  type Review { text: String! author: Author! }
  type Query { reviews: [Review!]! }
`);

const authors = { 1: 'Ann', 2: 'Bob' };
let queries = [];

const db = {
  author: async id => {
    queries.push(`SELECT * FROM authors WHERE id = ${id}`);
    return { id, name: authors[id] };
  },
  authors: async ids => {
    queries.push(`SELECT * FROM authors WHERE id IN (${ids.join(', ')})`);
    return ids.map(id => ({ id, name: authors[id] }));
  },
};

const reviews = [1, 2, 1, 2, 1].map((authorId, i) => ({ text: `review ${i + 1}`, authorId }));

async function run(title, load) {
  queries = [];
  const rootValue = {
    reviews: () => reviews.map(r => ({ text: r.text, author: (args, context) => load(context, r.authorId) })),
  };
  const contextValue = { authorLoader: new DataLoader(ids => db.authors(ids)) };
  const result = await graphql({ schema, source: '{ reviews { author { name } } }', rootValue, contextValue });
  console.log(`${title}: ${result.data.reviews.length} reviews, ${queries.length} queries`);
  console.log(queries.join('\n'));
}

await run('naive', (context, id) => db.author(id));
await run('dataloader', (context, id) => context.authorLoader.load(id));
```

```text
naive: 5 reviews, 5 queries
SELECT * FROM authors WHERE id = 1
SELECT * FROM authors WHERE id = 2
SELECT * FROM authors WHERE id = 1
SELECT * FROM authors WHERE id = 2
SELECT * FROM authors WHERE id = 1
dataloader: 5 reviews, 1 queries
SELECT * FROM authors WHERE id IN (1, 2)
```

### Наивный вариант

Пять отзывов — пять запросов за авторами, причём авторов всего двое и одни и те же строки читаются повторно. Резолвер `author` отзыва ничего не знает о соседях, поэтому сам объединить обращения не может.

### С DataLoader

Резолвер вызывает `load(id)` и получает промис. Загрузчик не идёт в базу сразу: он копит ключи, пока выполняются синхронные вызовы текущего шага, а затем один раз вызывает пакетную функцию. Повторные ключи отсеяны кешем, поэтому в запросе только `1, 2`.

### Почему загрузчик создаётся на запрос

`contextValue` строится заново при каждом `run`. Общий на все запросы загрузчик отдавал бы устаревшие данные, а при проверке прав — чужие.

## Порядок результатов

База не обязана возвращать строки в порядке `IN (…)` и пропускает отсутствующие. Поэтому пакетная функция раскладывает их по ключам:

```js
async function batchAuthors(ids) {
  const rows = await db.authorsByIds(ids);
  const byId = new Map(rows.map(r => [r.id, r]));
  return ids.map(id => byId.get(id) ?? null);
}
```

## Когда использовать

| Способ | Плюсы | Минусы |
|---|---|---|
| DataLoader | работает для любой вложенности и источника | нужно писать пакетные функции |
| JOIN в резолвере списка | один запрос | читает лишнее, когда поле не запрошено |
| выборка по `info` | точно под запрос | сложный код, связь со схемой |
| денормализация | быстро читать | сложнее изменять |

## Попробуйте сами

<details>
<summary>Добавьте шестой отзыв автора 3.</summary>

Наивный вариант сделает 6 запросов, с загрузчиком — по-прежнему 1: <code>IN (1, 2, 3)</code>.

</details>

<details>
<summary>Вызывайте <code>load</code> после <code>await</code> разной длительности.</summary>

Ключи попадут в разные пакеты: запросов станет больше.

</details>

<details>
<summary>Создайте один загрузчик вне <code>run</code> и выполните запрос дважды.</summary>

Во второй раз запросов не будет: всё взято из кеша, даже если данные изменились.

</details>

## Ошибки новичка

- ❌ Результаты не в порядке ключей.
- ❌ Один загрузчик на всё приложение.
- ❌ `for` с `await` вместо одновременных `load`.
- ❌ Не проверять число запросов.

## Итоги

- N+1 видно в журнале запросов.
- DataLoader собирает ключи в пакет.
- Загрузчик живёт один запрос.

**Дальше:** как не отдавать тысячи строк сразу — [модуль 06](../06-pagination-and-schema-design/overview.ru.md).

## Связанные материалы

- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)

## Источники

- [DataLoader](https://github.com/graphql/dataloader)
- [Learn: Performance](https://graphql.org/learn/performance/)
