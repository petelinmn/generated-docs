---
title: "Моделирование данных: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Моделирование данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Запросы](../03-querying/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 03](../03-querying/basics.ru.md) документы запрашивались, а как они устроены, считалось заданным. Теперь устройство документов выбирается осознанно. К концу модуля читатель умеет:

- решать, вкладывать связанные данные в документ или хранить ссылку;
- применять снимок значения там, где важна история, и осознавать цену дублирования;
- соединять коллекции через `$lookup` и ограничивать рост массивов.

## Модель: что читается вместе, то и хранится вместе

В реляционной базе схему проектируют от данных: сущности, нормальные формы, связи. В MongoDB её проектируют **от запросов**: какие данные читаются вместе, те и кладут в один документ. Аналогия — чемодан для поездки: вещи, которые нужны вместе, лежат в одном отделении, а редко нужные — в другом. Есть два способа связать данные. **Вложение** (embedding): дочерние данные лежат внутри документа, и заказ с его строками читается одним запросом. **Ссылка** (reference): в документе хранится идентификатор другого документа, а склеивает их `$lookup` или второй запрос. Вложение быстрее читается и атомарно меняется, ссылка не плодит копий и не раздувает документ.

```mermaid
flowchart LR
  subgraph E["Embedding"]
    O1["order"] --- L1["lines inside"]
  end
  subgraph R["Reference"]
    P1["post"] -->|"authorId"| A1["author"]
  end
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекции `orders`, `authors` и `posts`; чтобы выполнить их заново, коллекции сбрасывают командами `db.orders.drop()`, `db.authors.drop()` и `db.posts.drop()`.

```javascript
use shop
db.orders.drop()
db.authors.drop()
db.posts.drop()
```

## Вложение

```javascript
db.orders.insertOne({
  _id: 100,
  customer: { id: 7, name: "Ada" },          // a snapshot of the name
  lines: [{ sku: "pen", title: "Pen", qty: 3, price: 2 }],
  status: "new"
});
db.orders.findOne({ _id: 100 }).lines
```

```text
[ { sku: 'pen', title: 'Pen', qty: 3, price: 2 } ]
```

Заказ читается одним запросом. Имя покупателя и цена — **снимки** на момент заказа: это не дубликат по ошибке, а история.

## Ссылка

```javascript
db.authors.insertOne({ _id: 1, name: "Ada" });
db.posts.insertMany([{ _id: 1, authorId: 1, title: "One" }, { _id: 2, authorId: 1, title: "Two" }]);
db.posts.aggregate([
  { $match: { authorId: 1 } },
  { $lookup: { from: "authors", localField: "authorId", foreignField: "_id", as: "author" } },
  { $unwind: "$author" },
  { $project: { _id: 0, title: 1, "author.name": 1 } }
]).toArray()
```

```text
[
  { title: 'One', author: { name: 'Ada' } },
  { title: 'Two', author: { name: 'Ada' } }
]
```

Статьи ссылаются на автора по `_id`; объединяет их `$lookup`.

## Как выбрать

| Вопрос | Вложить | Ссылаться |
|---|---|---|
| читаются вместе? | да | нет |
| связь | один — немного | один — очень много, многие — многие |
| дочерние растут без предела? | нет | да |
| нужно менять отдельно и часто? | редко | часто |

## Сценарий: снимок и ссылка, цена дублирования

Что происходит с итогом заказа, если цена товара изменилась позже, когда лучше хранить копию значения, а когда ссылку, сколько стоит обновление дублей и почему массив нельзя делать неограниченным. Размеры документов измеряет функция `bsonsize`.

```javascript
db.products.insertOne({ _id: "pen", title: "Pen", price: 2 }).acknowledged

db.orders.insertMany([{ _id: 1, lines: [{ sku: "pen", qty: 3, price: 2 }] }, { _id: 2, lines: [{ sku: "pen", qty: 3 }] }])

db.products.updateOne({ _id: "pen" }, { $set: { price: 3 } }).modifiedCount

db.orders.findOne({ _id: 1 }).lines.reduce((s, l) => s + l.qty * l.price, 0)

db.orders.aggregate([{ $match: { _id: 2 } }, { $unwind: "$lines" }, { $lookup: { from: "products", localField: "lines.sku", foreignField: "_id", as: "p" } }, { $project: { _id: 0, total: { $multiply: ["$lines.qty", { $first: "$p.price" }] } } }])

db.authors.insertOne({ _id: 1, name: "Ada" }).acknowledged

db.posts.insertMany([{ _id: 1, authorId: 1, authorName: "Ada" }, { _id: 2, authorId: 1, authorName: "Ada" }])

db.authors.updateOne({ _id: 1 }, { $set: { name: "Ada Lovelace" } }).modifiedCount

db.posts.updateMany({ authorId: 1 }, { $set: { authorName: "Ada Lovelace" } }).modifiedCount

Math.floor(16 * 1024 * 1024 / bsonsize({ _id: ObjectId(), user: "ada", text: "Nice post!", at: ISODate("2026-01-01") }))

bsonsize({ lines: Array.from({ length: 1000 }, (_, i) => ({ sku: "s" + i, qty: 1, price: 2 })) })
```

```text
db.products.insertOne({ _id: "pen", title: "Pen", price: 2 }).acknowledged
true
db.orders.insertMany([{ _id: 1, lines: [{ sku: "pen", qty: 3, price: 2 }] }, { _id: 2, lines: [{ sku: "pen", qty: 3 }] }])
{ acknowledged: true, insertedIds: { '0': 1, '1': 2 } }
db.products.updateOne({ _id: "pen" }, { $set: { price: 3 } }).modifiedCount
1
db.orders.findOne({ _id: 1 }).lines.reduce((s, l) => s + l.qty * l.price, 0)
6
db.orders.aggregate([{ $match: { _id: 2 } }, { $unwind: "$lines" }, { $lookup: { from: "products", localField: "lines.sku", foreignField: "_id", as: "p" } }, { $project: { _id: 0, total: { $multiply: ["$lines.qty", { $first: "$p.price" }] } } }])
[ { total: 9 } ]
db.authors.insertOne({ _id: 1, name: "Ada" }).acknowledged
true
db.posts.insertMany([{ _id: 1, authorId: 1, authorName: "Ada" }, { _id: 2, authorId: 1, authorName: "Ada" }])
{ acknowledged: true, insertedIds: { '0': 1, '1': 2 } }
db.authors.updateOne({ _id: 1 }, { $set: { name: "Ada Lovelace" } }).modifiedCount
1
db.posts.updateMany({ authorId: 1 }, { $set: { authorName: "Ada Lovelace" } }).modifiedCount
2
Math.floor(16 * 1024 * 1024 / bsonsize({ _id: ObjectId(), user: "ada", text: "Nice post!", at: ISODate("2026-01-01") }))
243148
bsonsize({ lines: Array.from({ length: 1000 }, (_, i) => ({ sku: "s" + i, qty: 1, price: 2 })) })
43797
```

### Разбор

- Заказ 1 хранит цену в строке заказа (снимок), заказ 2 — только артикул. После повышения цены товара с 2 до 3 итог заказа 1 остался `6` (цена на момент покупки), а итог заказа 2, посчитанный через `$lookup`, стал `9`: ссылка всегда указывает на текущее значение. Для исторического факта нужен снимок.
- Имя автора продублировано в постах. Переименование автора затронуло одну запись в `authors`, а записи в `posts` пришлось обновлять отдельно: `updateMany` изменил 2 документа. Чем больше копий, тем дороже обновление, и пока оно не закончено, данные расходятся.
- Документ ограничен 16 МиБ. Один комментарий весит около 69 байт (`bsonsize`), поэтому в документ влезло бы порядка 243 тысяч таких комментариев; на практике массив, который растёт без ограничения, мешает задолго до лимита: каждое чтение и запись обрабатывают документ целиком. Тысяча строк заказа занимает около 43 КБ.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| заказ и его строки читаются вместе | вложение | ссылка: лишний запрос |
| профиль и три адреса | вложение (один ко многим, но «немногим») | отдельная коллекция адресов |
| автор и десятки тысяч постов | ссылка из поста на автора | массив постов в документе автора |
| значение должно сохранить историю (цена, имя на момент заказа) | снимок: копия в документе | ссылка на изменяемый справочник |
| данные «многие ко многим» (студенты и курсы) | ссылки (массив идентификаторов с ограничением размера или отдельная коллекция) | вложение с обеих сторон |
| данные меняются часто и отдельно | ссылка | вложение: переписывается весь документ |
| нужна целостность между документами | ссылки и транзакции | вложение дублей без процесса обновления |

Сравнение с аналогами: В реляционной базе ([SQL: проектирование схемы](../../../sql/modules/13-schema-design/basics.ru.md)) нормализация — выбор по умолчанию, а соединения выполняет база. В документной базе по умолчанию вкладывают, а ссылки пишут там, где вложение не подходит; `$lookup` существует, но на больших коллекциях дороже соединения с индексом. Ограничение 16 МиБ и атомарность одного документа делают границу документа границей согласованности. Другие документные хранилища ([Redis](../../../redis/overview.ru.md) с JSON, [OpenSearch](../../../opensearch/overview.ru.md)) устроены сходно, но с разными ограничениями.

## Попробуйте сами

1. Почему итог заказа 1 не изменился, когда цена товара выросла?
2. Что потребуется сделать, если имя автора скопировано в посты и автор сменил имя?
3. Почему массив комментариев внутри документа поста лучше ограничивать, даже если до 16 МиБ далеко?

<details>
<summary>Ответы</summary>

1. В строке заказа хранится снимок цены на момент покупки; ссылка на товар показывала бы текущую цену (сценарий).
2. Обновить имя в каждом посте, например `updateMany`; пока обновление не закончено, копии расходятся (сценарий).
3. Каждое чтение и запись обрабатывает документ целиком, поэтому растущий массив замедляет всё задолго до предела размера; такие данные выносят в отдельную коллекцию (сценарий).

</details>

## Итоги

- Документы проектируют от запросов: что читается вместе, то хранится вместе.
- Вложение даёт чтение одним запросом и атомарное изменение; ссылка не плодит копии и хороша для неограниченных и общих данных.
- Копия значения оправдана там, где важна история (цена на момент заказа); остальные копии придётся обновлять.
- Размер документа ограничен 16 МиБ, а массивы не должны расти без границ.
- Целостность между документами обеспечивает приложение или транзакция, а не внешний ключ.

**Дальше:** запросы по большим коллекциям должны быть быстрыми. Как устроены индексы и когда они помогают — в [модуле 05](../05-indexes/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
