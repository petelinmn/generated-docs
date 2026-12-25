---
title: "CRUD: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# CRUD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Документная модель](../01-document-model/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-document-model/basics.ru.md) один документ был записан и прочитан. Теперь с документами выполняют все четыре операции: создание, чтение, изменение и удаление (CRUD). К концу модуля читатель умеет:

- вставлять документы и читать их фильтрами, проекциями и сортировкой;
- менять поля операторами `$set`, `$inc`, `$push` и узнавать результат по счётчикам;
- использовать `upsert` и понимать, что атомарна операция над одним документом.

## Модель: команда из фильтра и действия

Почти каждая операция MongoDB состоит из двух частей: **фильтр** (filter) — документ-условие, который выбирает, к каким документам применить действие, и **действие** — что с ними сделать. В `find` второй частью служит проекция (какие поля вернуть), в `updateOne` — документ с **операторами обновления** (`$set`, `$inc`, `$push`), в `deleteMany` действия нет. Аналогия — заявка на складе: «из ячеек, где лежит X (фильтр), взять Y или заменить Z (действие)». Результат операции — не исключение, а документ-отчёт со счётчиками найденных и изменённых документов. Запись в **один** документ атомарна: другие клиенты видят его либо до изменения, либо после, а не посередине.

```mermaid
flowchart LR
  F["filter: { age: { $gte: 18 } }"] --> M["matching documents"]
  M --> A["action: $set, $inc, $push, delete"]
  A --> R["result: matchedCount, modifiedCount"]
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе так, как описано в [модуле 01](../01-document-model/basics.ru.md). Разделы работают с коллекцией `users`; чтобы выполнить их заново, коллекцию сбрасывают командой `db.users.drop()`. Идентификаторы `ObjectId` и время на другой машине будут другими.

```javascript
use shop
db.users.drop()
```

## Вставка и чтение

```javascript
db.users.insertMany([
  { _id: 1, name: "Ada", age: 36, tags: ["admin"] },
  { _id: 2, name: "Bob", age: 17, tags: [] },
  { _id: 3, name: "Cy", age: 52 }
])
```

```text
{ acknowledged: true, insertedIds: { '0': 1, '1': 2, '2': 3 } }
```

```javascript
db.users.find({ age: { $gte: 18 } }, { _id: 0, name: 1 }).sort({ age: -1 }).toArray()
```

```text
[ { name: 'Cy' }, { name: 'Ada' } ]
```

Фильтр — документ; `$gte` — оператор сравнения; второй аргумент — проекция.

## Обновление и удаление

```javascript
db.users.updateOne({ _id: 1 }, { $set: { city: "London" }, $inc: { age: 1 }, $push: { tags: "author" } });
db.users.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Ada',
  age: 37,
  tags: [ 'admin', 'author' ],
  city: 'London'
}
```

```javascript
printjson(db.users.deleteMany({ age: { $lt: 18 } }));
db.users.countDocuments()
```

```text
{
  acknowledged: true,
  deletedCount: 1
}
2
```

## Сценарий: счётчики результата, upsert и атомарность

Заказы и счётчик посещений. Эксперимент показывает, как читать результат операции (`matchedCount`, `modifiedCount`, `upsertedCount`), чем `$addToSet` отличается от `$push`, что делает `upsert` и как `findOneAndUpdate` атомарно находит и меняет документ. Результаты печатает функция `print`.

```javascript
db.orders.insertMany([{ _id: 101, status: "new", total: 40, items: ["pen"] }, { _id: 102, status: "new", total: 15, items: [] }])

db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })

db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })

db.orders.updateOne({ _id: 999 }, { $set: { status: "paid" } })

db.orders.updateOne({ _id: 101 }, { status: "shipped" })

db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "pen" } })

db.orders.updateOne({ _id: 101 }, { $push: { items: "pen" } })

db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "book" }, $push: { items: "book" } })

db.orders.findOne({ _id: 101 })

db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })

db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })

db.visits.findOne({ _id: "home" })

db.orders.findOneAndUpdate({ status: "new" }, { $set: { status: "picked" } }, { returnDocument: "after" })

db.orders.deleteOne({ _id: 102 })

db.orders.find({}, { _id: 1, status: 1 }).toArray()
```

```text
db.orders.insertMany([{ _id: 101, status: "new", total: 40, items: ["pen"] }, { _id: 102, status: "new", total: 15, items: [] }])
{ acknowledged: true, insertedIds: { '0': 101, '1': 102 } }
db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { $set: { status: "paid" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 0,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 999 }, { $set: { status: "paid" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 0,
  modifiedCount: 0,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { status: "shipped" })
Uncaught MongoInvalidArgumentError: Update document requires atomic operators
db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "pen" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 0,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { $push: { items: "pen" } })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
db.orders.updateOne({ _id: 101 }, { $addToSet: { items: "book" }, $push: { items: "book" } })
Uncaught MongoServerError: Updating the path 'items' would create a conflict at 'items'
db.orders.findOne({ _id: 101 })
{ _id: 101, status: 'paid', total: 40, items: [ 'pen', 'pen' ] }
db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })
{
  acknowledged: true,
  insertedId: 'home',
  matchedCount: 0,
  modifiedCount: 0,
  upsertedCount: 1
}
db.visits.updateOne({ _id: "home" }, { $inc: { n: 1 }, $setOnInsert: { since: "2026-01-01" } }, { upsert: true })
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
db.visits.findOne({ _id: "home" })
{ _id: 'home', n: 2, since: '2026-01-01' }
db.orders.findOneAndUpdate({ status: "new" }, { $set: { status: "picked" } }, { returnDocument: "after" })
{ _id: 102, status: 'picked', total: 15, items: [] }
db.orders.deleteOne({ _id: 102 })
{ acknowledged: true, deletedCount: 1 }
db.orders.find({}, { _id: 1, status: 1 }).toArray()
[ { _id: 101, status: 'paid' } ]
```

### Разбор

- Первый `updateOne` нашёл заказ и изменил его: `matchedCount: 1`, `modifiedCount: 1`. Повтор той же команды нашёл документ, но менять нечего: `modifiedCount: 0`. Операция не ошибка, поэтому об «успехе» судят по счётчикам, а не по отсутствию исключения.
- Фильтр по несуществующему `_id: 999` вернул `matchedCount: 0`: исключения нет, просто ничего не найдено.
- Обновление без операторов (`{ status: "shipped" }`) драйвер отклонил: `Update document requires atomic operators`. Заменить документ целиком — отдельная операция `replaceOne`.
- `$addToSet` не добавил `'pen'`, потому что элемент уже есть (`modifiedCount: 0`), а `$push` добавил дубликат. Два оператора над одним полем в одной команде дают конфликт путей (`would create a conflict at 'items'`).
- `upsert: true` создал документ `home` при первом вызове (`upsertedCount: 1`, поля `$setOnInsert` записаны только при создании) и обновил его при втором (`modifiedCount: 1`, `n` стал 2). Операция атомарна для одного документа, поэтому счётчик не теряет приращения.
- `findOneAndUpdate` с `returnDocument: "after"` изменил заказ и вернул уже новую версию, а `deleteOne` вернул `deletedCount: 1`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| счётчик, баланс, прибавка | `$inc` в одном `updateOne` | прочитать, посчитать, записать в приложении: потерянные обновления |
| создать документ, если его нет | `upsert: true` с уникальным условием | «найти, затем вставить»: гонка |
| добавить элемент без дубликатов | `$addToSet` | `$push`, если дубликаты допустимы |
| найти и изменить одним действием, получив результат | `findOneAndUpdate` | `find` + `update`: между ними документ мог измениться |
| заменить документ целиком | `replaceOne` | `updateOne` без операторов: ошибка |
| изменение нескольких документов как одно целое | транзакция ([модуль 08](../08-transactions-and-consistency/basics.ru.md)) | `updateMany`: атомарна только каждая запись отдельно |
| удалить много документов | `deleteMany` с точным фильтром | `deleteMany({})`: удалит всё |

Сравнение с аналогами: В SQL те же операции называются `INSERT`, `SELECT`, `UPDATE`, `DELETE` ([модуль 05 SQL](../../../sql/modules/05-data-modification/basics.ru.md)), но фильтр там пишется текстом `WHERE`, а в MongoDB — документом; операторы обновления заменяют выражения `SET x = x + 1`. В реляционной базе атомарна любая команда, а изменение нескольких строк — тоже в одной транзакции; в MongoDB атомарность гарантируется на уровне документа, поэтому связанные данные часто вкладывают в один документ ([моделирование](../04-data-modeling/basics.ru.md)). Для приложений драйверы возвращают те же счётчики ([MongoDB в приложениях](../16-mongodb-in-applications/basics.ru.md)).

## Попробуйте сами

1. Что вернёт `updateOne`, если фильтр ничего не нашёл, и будет ли исключение?
2. Чем `$addToSet` отличается от `$push`?
3. Почему `upsert` с `$inc` надёжен как счётчик посещений?

<details>
<summary>Ответы</summary>

1. Документ-результат с `matchedCount: 0` и `modifiedCount: 0`; исключения нет (сценарий).
2. `$addToSet` добавляет элемент, только если его ещё нет; `$push` добавляет всегда, в том числе дубликат (сценарий).
3. Операция над одним документом атомарна, а `upsert` создаёт документ при отсутствии, поэтому приращения не теряются, а `$setOnInsert` записывается только при создании (сценарий).

</details>

## Итоги

- Операция MongoDB — это фильтр плюс действие; результат — документ со счётчиками.
- Изменение описывают операторами `$set`, `$inc`, `$push`, `$addToSet`, `$unset`; без операторов `updateOne` отклоняется.
- Об успехе судят по `matchedCount`, `modifiedCount` и `deletedCount`, а не по отсутствию ошибки.
- `upsert` создаёт документ при отсутствии; `findOneAndUpdate` находит и меняет документ за один шаг.
- Атомарна запись одного документа; несколько документов меняются атомарно только в транзакции.

**Дальше:** фильтры в этом модуле были простыми. Как строить условия с логикой, массивами и вложенными полями — в [модуле 03](../03-querying/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
