---
title: "Индексы: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Запросы](../03-querying/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 03](../03-querying/basics.ru.md) запросы находили документы просмотром всей коллекции, а в [модуле 04](../04-data-modeling/basics.ru.md) документы проектировались под запросы. Теперь запросы ускоряются индексами. К концу модуля читатель умеет:

- создавать одиночные и составные индексы и проверять через `explain`, использован ли индекс;
- выбирать порядок полей в составном индексе по правилу ESR;
- отличать покрывающий запрос и понимать цену индексов.

## Модель: оглавление книги

**Индекс** (index) в MongoDB — отдельная структура (B-дерево), в которой значения полей хранятся отсортированно и со ссылками на документы. Аналогия — оглавление или алфавитный указатель в книге: тему находят, не листая все страницы. Без индекса база читает всю коллекцию (стадия `COLLSCAN`); с индексом — идёт по дереву (`IXSCAN`) и забирает документы (`FETCH`). Платой служат место и время записи: каждая вставка и изменение индексированного поля обновляют все индексы. Узнать, что сделал планировщик, помогает `explain("executionStats")`: сколько ключей и документов просмотрено ради сколько результатов.

```mermaid
flowchart LR
  Q["query"] --> P{"planner"}
  P -->|"no index"| C["COLLSCAN: read all documents"]
  P -->|"index"| I["IXSCAN: walk the index"]
  I --> F["FETCH documents"]
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекцию `orders`; чтобы выполнить их заново, её сбрасывают командой `db.orders.drop()`. Функция `plan` из раздела «Данные и помощник» определяется один раз и нужна всем разделам и сценарию. Идентификаторы в сообщениях об ошибках на другой машине будут другими.

```javascript
use shop
db.orders.drop()
```

## Данные и помощник

```javascript
const docs = [];
for (let i = 1; i <= 10000; i++)
  docs.push({ _id: i, status: i % 4 ? "done" : "new", user: i % 100, total: (i * 37) % 1000, tags: ["t" + (i % 3), "all"] });
db.orders.insertMany(docs);
db.orders.countDocuments()
```

```text
10000
```

Функция `plan` печатает стадии выигравшего плана и счётчики из `explain`:

```javascript
const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "");
const plan = c => { const e = c.explain("executionStats"); const s = e.executionStats;
  print(stages(e.queryPlanner.winningPlan), "| returned", s.nReturned, "keys", s.totalKeysExamined, "docs", s.totalDocsExamined); };
```

## Скан и индекс

```javascript
plan(db.orders.find({ user: 7 }));
db.orders.createIndex({ user: 1 });
plan(db.orders.find({ user: 7 }))
```

```text
COLLSCAN | returned 100 keys 0 docs 10000
FETCH <- IXSCAN(user_1) | returned 100 keys 100 docs 100
```

Было 10000 прочитанных документов ради 100 результатов, стало 100.

## Сценарий: порядок полей в составном индексе

Запрос «новые заказы с суммой от 900, отсортированные по пользователю» и два составных индекса с одним и тем же набором полей, но в разном порядке. Функция `plan` печатает стадии выигравшего плана и счётчики из `explain`. В конце — уникальный индекс и ловушка с отсутствующим полем.

```javascript
db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, status: (i + 1) % 4 ? "done" : "new", user: (i + 1) % 100, total: ((i + 1) * 37) % 1000 }))).acknowledged

plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))

db.orders.createIndex({ status: 1, total: 1, user: 1 })

plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))

db.orders.dropIndex("status_1_total_1_user_1").ok

db.orders.createIndex({ status: 1, user: 1, total: 1 })

plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))

plan(db.orders.find({ user: 5 }))

plan(db.orders.find({ status: "new", user: 8 }, { _id: 0, status: 1, user: 1 }))

db.orders.getIndexes().map(i => i.name)

db.orders.createIndex({ code: 1 }, { unique: true })

db.orders.createIndex({ code: 1 }, { unique: true, partialFilterExpression: { code: { $exists: true } } })

db.orders.updateOne({ _id: 1 }, { $set: { code: "A" } }).modifiedCount

db.orders.updateOne({ _id: 2 }, { $set: { code: "A" } })
```

```text
db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, status: (i + 1) % 4 ? "done" : "new", user: (i + 1) % 100, total: ((i + 1) * 37) % 1000 }))).acknowledged
true
plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))
SORT <- COLLSCAN | returned 250 keys 0 docs 10000
db.orders.createIndex({ status: 1, total: 1, user: 1 })
status_1_total_1_user_1
plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))
FETCH <- SORT <- IXSCAN(status_1_total_1_user_1) | returned 250 keys 250 docs 250
db.orders.dropIndex("status_1_total_1_user_1").ok
1
db.orders.createIndex({ status: 1, user: 1, total: 1 })
status_1_user_1_total_1
plan(db.orders.find({ status: "new", total: { $gte: 900 } }).sort({ user: 1 }))
FETCH <- IXSCAN(status_1_user_1_total_1) | returned 250 keys 275 docs 250
plan(db.orders.find({ user: 5 }))
COLLSCAN | returned 100 keys 0 docs 10000
plan(db.orders.find({ status: "new", user: 8 }, { _id: 0, status: 1, user: 1 }))
PROJECTION_COVERED <- IXSCAN(status_1_user_1_total_1) | returned 100 keys 100 docs 0
db.orders.getIndexes().map(i => i.name)
[ '_id_', 'status_1_user_1_total_1' ]
db.orders.createIndex({ code: 1 }, { unique: true })
Uncaught MongoServerError: Index build failed: <uuid>: Collection shop.orders ( <uuid> ) :: caused by :: E11000 duplicate key error collection: shop.orders index: code_1 dup key: { code: null }
db.orders.createIndex({ code: 1 }, { unique: true, partialFilterExpression: { code: { $exists: true } } })
code_1
db.orders.updateOne({ _id: 1 }, { $set: { code: "A" } }).modifiedCount
1
db.orders.updateOne({ _id: 2 }, { $set: { code: "A" } })
Uncaught MongoServerError: Plan executor error during update :: caused by :: E11000 duplicate key error collection: shop.orders index: code_1 dup key: { code: "A" }
```

### Разбор

- Без индекса план `SORT <- COLLSCAN`: прочитаны все 10 000 документов ради 250 результатов, затем результат сортируется в памяти.
- Индекс `{ status, total, user }` (равенство, диапазон, сортировка) использует ключи (`keys 250`), но стадия `SORT` остаётся: диапазон по `total` разбивает порядок по `user`, и индекс не отдаёт строки в нужном порядке.
- Индекс `{ status, user, total }` (равенство, сортировка, диапазон) снимает `SORT`: строки идут по индексу уже в порядке `user`, диапазон по `total` проверяется внутри индекса. Прочитано 275 ключей и 250 документов. Это правило ESR: равенство, затем сортировка, затем диапазон.
- Запрос по `user` без `status` не может использовать индекс, который начинается с `status` (префикс): `COLLSCAN`.
- Запрос, которому хватает полей индекса и проекции без `_id`, покрывается индексом: `PROJECTION_COVERED`, документы не читаются (`docs 0`).
- Уникальный индекс по полю `code` не создался: у всех документов поля нет, то есть значение «пусто» повторяется. Частичный уникальный индекс с условием `$exists` создался; повторное значение `"A"` отклонено ошибкой `E11000`.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| частый запрос по одному полю | одиночный индекс | просмотр коллекции |
| фильтр по равенству и диапазону плюс сортировка | составной индекс по ESR: равенство, сортировка, диапазон | отдельные индексы по каждому полю |
| запрос читает только индексированные поля | покрывающий индекс и проекция без `_id` | чтение документов ради двух полей |
| уникальное значение (почта, артикул) | уникальный индекс | проверка уникальности в приложении: гонки |
| уникальность только среди документов с полем | частичный уникальный индекс | обычный уникальный: «пусто» повторяется |
| коллекция из сотен документов | индекс не нужен | индексы «про запас» |
| много записей, мало чтений | минимум индексов | индекс на каждое поле |

Сравнение с аналогами: Идея та же, что у индексов в реляционной базе ([SQL: индексы](../../../sql/modules/10-indexes/basics.ru.md)): B-дерево, правило крайнего левого префикса, цена записи. Отличия: порядок поля в составном индексе здесь подчиняется ESR (равенство, сортировка, диапазон), а `explain` показывает стадии вместо дерева узлов ([планы запросов](../07-query-plans/basics.ru.md)). Для текста и временных рядов существуют специальные индексы ([модуль 15](../15-search-and-time-series/basics.ru.md)); для массивов индекс создаётся по значениям элементов.

## Попробуйте сами

1. Почему индекс `{ status: 1, total: 1, user: 1 }` не убрал сортировку по `user`, а `{ status: 1, user: 1, total: 1 }` убрал?
2. Может ли индекс `{ status: 1, user: 1, total: 1 }` ускорить запрос только по `user`?
3. Почему обычный уникальный индекс по `code` не создался?

<details>
<summary>Ответы</summary>

1. Диапазон по `total` стоит перед `user` и ломает порядок сортировки; порядок «равенство, сортировка, диапазон» (ESR) сохраняет его (сценарий).
2. Нет: индекс начинается с `status`, а запрос его не использует; план — `COLLSCAN` (сценарий).
3. У документов нет поля `code`, и отсутствие значения для уникального индекса считается значением `null`: оно повторяется. Помогает частичный индекс с условием `$exists` (сценарий).

</details>

## Итоги

- Индекс — отсортированная структура: без него запрос читает всю коллекцию, с ним — идёт по дереву.
- Результат смотрят через `explain("executionStats")`: стадии (`COLLSCAN`, `IXSCAN`, `FETCH`, `SORT`) и числа просмотренных ключей и документов.
- Порядок полей составного индекса: равенство, сортировка, диапазон (ESR); индекс работает по префиксу полей.
- Покрывающий запрос берёт данные из индекса и не читает документы.
- Индексы стоят места и времени записи: создавайте их под реальные запросы.

**Дальше:** индекс ускоряет запросы, но для группировок и вычислений нужны конвейеры. Агрегация — в [модуле 06](../06-aggregation/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
