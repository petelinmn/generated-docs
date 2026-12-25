---
title: "Запросы: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-crud/basics.ru.md) фильтры были простыми. Реальные запросы содержат логику, вложенные поля и массивы. К концу модуля читатель умеет:

- составлять условия с операторами сравнения, `$or`, `$in` и регулярными выражениями;
- искать по массивам, в том числе по нескольким полям одного элемента (`$elemMatch`);
- сортировать однозначно и делить результат на страницы по ключу.

## Модель: фильтр как образец

Фильтр в MongoDB — **образец** (pattern): документ, у которого вместо значений можно писать условия. Запись `{ total: 75 }` означает «поле `total` равно 75», а `{ total: { $gt: 50, $lt: 100 } }` — «больше 50 и меньше 100». Условия по разным полям соединяются через **И**, а `$or` выражает **ИЛИ**. Аналогия — трафарет: документы, которые «попадают в вырезы» трафарета, входят в результат. Поиск идёт и по вложенным полям (точечная запись `"address.city"`), и по массивам: условие к полю-массиву выполняется, если ему отвечает **хотя бы один** элемент. Из этого правила вытекает главная ловушка: два условия к массиву документов проверяются по отдельности, а не для одного и того же элемента.

```mermaid
flowchart LR
  P["filter pattern"] --> C["compare each document"]
  C -->|"match"| R["result cursor"]
  R --> S["sort, skip, limit"]
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекцию `orders` из раздела «Данные»; чтобы выполнить их заново, коллекцию сбрасывают командой `db.orders.drop()`.

```javascript
use shop
db.orders.drop()
```

## Данные

```javascript
db.orders.insertMany([
  { _id: 1, customer: "Ada", total: 30,  items: [{ sku: "pen", qty: 10 }, { sku: "pad", qty: 1 }] },
  { _id: 2, customer: "Bob", total: 120, items: [{ sku: "pc",  qty: 1 }] },
  { _id: 3, customer: "Ada", total: 75,  items: [{ sku: "pen", qty: 1 }, { sku: "pc", qty: 2 }] },
  { _id: 4, customer: "Cy",  total: 75,  items: [] }
]);
db.orders.countDocuments()
```

```text
4
```

## Фильтры

```javascript
const ids = f => db.orders.find(f, { _id: 1 }).toArray().map(d => d._id);
printjson(ids({ total: { $gt: 50, $lt: 100 } }));
printjson(ids({ $or: [{ customer: "Bob" }, { total: 30 }] }));
printjson(ids({ customer: { $in: ["Ada", "Cy"] } }));
printjson(ids({ customer: /^a/i }))
```

```text
[
  3,
  4
]
[
  1,
  2
]
[
  1,
  3,
  4
]
[
  1,
  3
]
```

Условия на разные поля объединяются по И; `$or` — по ИЛИ.

## Сортировка и лимит

```javascript
db.orders.find({}, { total: 1 }).sort({ total: -1, _id: 1 }).limit(3).toArray()
```

```text
[
  { _id: 2, total: 120 },
  { _id: 3, total: 75 },
  { _id: 4, total: 75 }
]
```

`_id` добавлен, чтобы порядок равных сумм был определён.

## Сценарий: массивы, отсутствующие поля и страницы по ключу

Те же четыре заказа. Эксперимент разбирает ловушку условий по элементам массива документов, смысл `null` и `$exists`, отрицание по массиву и постраничный вывод по ключу вместо `skip`. Результаты печатает функция `print`; идентификаторы получены через `.map(d => d._id)`.

```javascript
db.orders.find({ "items.sku": "pen", "items.qty": { $gt: 5 } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ "items.sku": "pen", "items.qty": 2 }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ items: { $elemMatch: { sku: "pen", qty: { $gt: 5 } } } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ items: { $elemMatch: { sku: "pen", qty: 2 } } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ "items.sku": { $ne: "pen" } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ items: { $size: 0 } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ coupon: null }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({ coupon: { $exists: true } }, { _id: 1 }).toArray().map(d => d._id)

db.orders.find({}, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()

db.orders.find({ $or: [{ total: { $lt: 75 } }, { total: 75, _id: { $gt: 3 } }] }, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()
```

```text
db.orders.find({ "items.sku": "pen", "items.qty": { $gt: 5 } }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.orders.find({ "items.sku": "pen", "items.qty": 2 }, { _id: 1 }).toArray().map(d => d._id)
[ 3 ]
db.orders.find({ items: { $elemMatch: { sku: "pen", qty: { $gt: 5 } } } }, { _id: 1 }).toArray().map(d => d._id)
[ 1 ]
db.orders.find({ items: { $elemMatch: { sku: "pen", qty: 2 } } }, { _id: 1 }).toArray().map(d => d._id)
[]
db.orders.find({ "items.sku": { $ne: "pen" } }, { _id: 1 }).toArray().map(d => d._id)
[ 2, 4 ]
db.orders.find({ items: { $size: 0 } }, { _id: 1 }).toArray().map(d => d._id)
[ 4 ]
db.orders.find({ coupon: null }, { _id: 1 }).toArray().map(d => d._id)
[ 1, 2, 3, 4 ]
db.orders.find({ coupon: { $exists: true } }, { _id: 1 }).toArray().map(d => d._id)
[]
db.orders.find({}, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()
[ { _id: 2, total: 120 }, { _id: 3, total: 75 } ]
db.orders.find({ $or: [{ total: { $lt: 75 } }, { total: 75, _id: { $gt: 3 } }] }, { _id: 1, total: 1 }).sort({ total: -1, _id: 1 }).limit(2).toArray()
[ { _id: 4, total: 75 }, { _id: 1, total: 30 } ]
```

### Разбор

- Два условия по полям массива без `$elemMatch` проверяются независимо друг от друга: `{ "items.sku": "pen", "items.qty": 2 }` нашёл заказ 3, хотя пера с количеством 2 там нет: `sku: "pen"` выполнено первым элементом, а `qty: 2` — вторым (`pc`). Условие на один и тот же элемент задаёт `$elemMatch`: он вернул пустой результат для `pen` с `qty: 2` и заказ 1 для `pen` с `qty > 5`.
- `{ "items.sku": { $ne: "pen" } }` — это «ни у одного элемента нет `pen`»: попали заказы 2 и 4, в том числе заказ с пустым массивом.
- `{ coupon: null }` совпал со всеми четырьмя заказами, потому что поля `coupon` нет ни в одном: `null` совпадает и с отсутствующим полем. Проверку «поле есть» выражает `$exists` (пустой результат).
- Страница по ключу: первая страница отсортирована по `total` убыванием и `_id` (идентификатор разрешает равные суммы). Вторая страница продолжает после последней строки первой условием `total < 75` или (`total = 75` и `_id > 3`): база не просматривает пропущенные строки, как делал бы `skip`, и страницы не дрожат при вставках.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| диапазон по числу или дате | `{ $gte, $lt }` в одном условии | два отдельных фильтра в приложении |
| одно из нескольких значений | `$in` | цепочка `$or` из равенств |
| несколько условий к одному элементу массива документов | `$elemMatch` | точечные пути: условия сработают на разных элементах |
| «поле отсутствует» | `$exists: false` | `null`: совпадает и с пустым значением |
| постраничный вывод больших выборок | условие по ключу сортировки | `skip` большого размера: база просматривает пропущенное |
| текстовый поиск по префиксу | регулярное выражение `^abc` с индексом | произвольное регулярное выражение на большой коллекции |
| текстовый поиск по смыслу | индекс текстового или полнотекстового поиска ([модуль 15](../15-search-and-time-series/basics.ru.md)) | `$regex` |

Сравнение с аналогами: В SQL условие записывается строкой `WHERE`; массив обычно выносится в отдельную таблицу, а условие к его элементам пишут соединением или `EXISTS` ([подзапросы](../../../sql/modules/07-subqueries-and-cte/basics.ru.md)). В MongoDB массив лежит внутри документа и фильтруется на месте, но `$elemMatch` приходится указывать явно. Постраничный вывод по ключу (keyset) в обеих системах быстрее `OFFSET`/`skip`. Для сложных выборок с группировкой используют конвейер агрегации ([модуль 06](../06-aggregation/basics.ru.md)), для скорости — индексы ([модуль 05](../05-indexes/basics.ru.md)).

## Попробуйте сами

1. Какой заказ найдёт `{ "items.sku": "pen", "items.qty": 2 }` и почему это не то, что ожидали?
2. Почему `{ coupon: null }` совпал со всеми заказами?
3. Почему для второй страницы нужно условие по `total` и `_id`, а не только по `total`?

<details>
<summary>Ответы</summary>

1. Заказ 3: `sku: "pen"` и `qty: 2` выполнены разными элементами; нужный результат даёт `$elemMatch` (сценарий).
2. `null` совпадает и с отсутствующим полем, а поля `coupon` нет ни в одном заказе; «поле есть» проверяет `$exists` (сценарий).
3. У нескольких заказов `total` одинаков (75): без `_id` часть строк пропадёт или повторится на границе страниц (раздел «Сортировка и лимит», сценарий).

</details>

## Итоги

- Фильтр — документ-образец: условия по разным полям соединяются через И, `$or` даёт ИЛИ.
- Вложенные поля адресуются через точку, массивы совпадают, если подходит хотя бы один элемент.
- Несколько условий к одному элементу массива документов пишут через `$elemMatch`.
- `null` совпадает и с отсутствующим полем; присутствие поля проверяет `$exists`.
- Сортировка должна быть однозначной (добавьте `_id`), а страницы лучше делить по ключу, а не через `skip`.

**Дальше:** фильтры находят документы, но стоит ли вкладывать данные друг в друга или ссылаться? Как проектировать документы — в [модуле 04](../04-data-modeling/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
