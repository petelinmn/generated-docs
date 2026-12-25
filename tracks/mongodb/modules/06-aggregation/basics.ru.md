---
title: "Aggregation pipeline: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Aggregation pipeline: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Запросы](../03-querying/overview.ru.md), [Индексы](../05-indexes/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 05](../05-indexes/basics.ru.md) запросы возвращали документы целиком. Теперь данные группируют, считают и преобразуют на стороне базы. К концу модуля читатель умеет:

- собирать конвейер из стадий `$match`, `$unwind`, `$group`, `$project`, `$sort`, `$lookup`;
- сопоставлять стадии с SQL и понимать порядок их выполнения;
- считать выражения над массивами без разворачивания.

## Модель: конвейер на фабрике

**Конвейер агрегации** (aggregation pipeline) — это последовательность **стадий** (stage): документы входят в первую стадию, результат каждой стадии становится входом следующей. Аналогия — фабричная лента: на ней одна станция отбраковывает детали, другая сортирует, третья упаковывает по коробкам. Стадия `$match` отбирает документы, `$unwind` разворачивает массив в отдельные документы, `$group` собирает их по ключу и считает суммы, `$project` выбирает и вычисляет поля, `$sort` и `$limit` упорядочивают и обрезают, `$lookup` присоединяет другую коллекцию. Порядок важен: чем раньше `$match`, тем меньше документов пройдёт через дорогие стадии, а в начале конвейера он может воспользоваться индексом.

```mermaid
flowchart LR
  A["sales"] --> M["$match"]
  M --> U["$unwind"]
  U --> G["$group"]
  G --> S["$sort"]
  S --> R["result"]
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекцию `sales` из раздела «Данные»; сценарий дополнительно использует справочник `products` (`pen` — Pen, `pc` — Computer). Чтобы выполнить примеры заново, коллекции сбрасывают командами `db.sales.drop()` и `db.products.drop()`.

```javascript
use shop
db.sales.drop()
db.products.drop()
db.products.insertMany([{ _id: "pen", title: "Pen" }, { _id: "pc", title: "Computer" }])
```

## Данные

```javascript
db.sales.insertMany([
  { _id: 1, day: ISODate("2026-01-05"), region: "north", items: [{ sku: "pen", qty: 3, price: 2 }] },
  { _id: 2, day: ISODate("2026-01-20"), region: "south", items: [{ sku: "pc",  qty: 1, price: 900 }] },
  { _id: 3, day: ISODate("2026-02-02"), region: "north", items: [{ sku: "pc", qty: 1, price: 900 }, { sku: "pen", qty: 10, price: 2 }] },
  { _id: 4, day: ISODate("2026-02-09"), region: "south", items: [] }
]);
db.sales.countDocuments()
```

```text
4
```

## Выручка по регионам

```javascript
db.sales.aggregate([
  { $unwind: "$items" },
  { $group: { _id: "$region", revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } }, lines: { $sum: 1 } } },
  { $sort: { revenue: -1 } }
]).toArray()
```

```text
[
  { _id: 'north', revenue: 926, lines: 3 },
  { _id: 'south', revenue: 900, lines: 1 }
]
```

`$unwind` делает по документу на каждую позицию, `$group` собирает их по `_id`.

| Стадия | SQL |
|---|---|
| `$match` | `WHERE` / `HAVING` |
| `$group` | `GROUP BY` |
| `$sort`, `$limit` | `ORDER BY`, `LIMIT` |
| `$lookup` | `LEFT JOIN` |
| `$project` | `SELECT` |

## Сценарий: конвейер за конвейером

Продажи из раздела «Данные» плюс справочник `products`. Шесть конвейеров показывают, что делает `$unwind` с пустым массивом, как группировать по месяцу, как присоединить справочник через `$lookup` и как посчитать выражение внутри документа без разворачивания массива.

```javascript
db.sales.aggregate([{ $unwind: "$items" }, { $group: { _id: null, lines: { $sum: 1 } } }])

db.sales.aggregate([{ $unwind: { path: "$items", preserveNullAndEmptyArrays: true } }, { $group: { _id: null, lines: { $sum: 1 } } }])

db.sales.aggregate([
  { $match: { day: { $gte: ISODate("2026-01-01") } } },
  { $unwind: "$items" },
  { $group: { _id: { month: { $dateToString: { format: "%Y-%m", date: "$day" } }, region: "$region" }, revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } } } },
  { $sort: { "_id.month": 1, "_id.region": 1 } }
])

db.sales.aggregate([
  { $unwind: "$items" },
  { $lookup: { from: "products", localField: "items.sku", foreignField: "_id", as: "p" } },
  { $group: { _id: { $first: "$p.title" }, qty: { $sum: "$items.qty" } } },
  { $sort: { qty: -1 } }
])

db.sales.aggregate([{ $project: { _id: 1, lines: { $size: "$items" }, revenue: { $sum: { $map: { input: "$items", as: "i", in: { $multiply: ["$$i.qty", "$$i.price"] } } } } } }, { $sort: { _id: 1 } }])

db.sales.aggregate([{ $group: { _id: "$region", orders: { $sum: 1 }, first: { $min: "$day" } } }, { $match: { orders: { $gte: 2 } } }, { $sort: { _id: 1 } }])
```

```text
db.sales.aggregate([{ $unwind: "$items" }, { $group: { _id: null, lines: { $sum: 1 } } }])
[ { _id: null, lines: 4 } ]
db.sales.aggregate([{ $unwind: { path: "$items", preserveNullAndEmptyArrays: true } }, { $group: { _id: null, lines: { $sum: 1 } } }])
[ { _id: null, lines: 5 } ]
db.sales.aggregate([
  { $match: { day: { $gte: ISODate("2026-01-01") } } },
  { $unwind: "$items" },
  { $group: { _id: { month: { $dateToString: { format: "%Y-%m", date: "$day" } }, region: "$region" }, revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } } } },
  { $sort: { "_id.month": 1, "_id.region": 1 } }
])
[
  { _id: { month: '2026-01', region: 'north' }, revenue: 6 },
  { _id: { month: '2026-01', region: 'south' }, revenue: 900 },
  { _id: { month: '2026-02', region: 'north' }, revenue: 920 }
]
db.sales.aggregate([
  { $unwind: "$items" },
  { $lookup: { from: "products", localField: "items.sku", foreignField: "_id", as: "p" } },
  { $group: { _id: { $first: "$p.title" }, qty: { $sum: "$items.qty" } } },
  { $sort: { qty: -1 } }
])
[ { _id: 'Pen', qty: 13 }, { _id: 'Computer', qty: 2 } ]
db.sales.aggregate([{ $project: { _id: 1, lines: { $size: "$items" }, revenue: { $sum: { $map: { input: "$items", as: "i", in: { $multiply: ["$$i.qty", "$$i.price"] } } } } } }, { $sort: { _id: 1 } }])
[
  { _id: 1, lines: 1, revenue: 6 },
  { _id: 2, lines: 1, revenue: 900 },
  { _id: 3, lines: 2, revenue: 920 },
  { _id: 4, lines: 0, revenue: 0 }
]
db.sales.aggregate([{ $group: { _id: "$region", orders: { $sum: 1 }, first: { $min: "$day" } } }, { $match: { orders: { $gte: 2 } } }, { $sort: { _id: 1 } }])
[
  {
    _id: 'north',
    orders: 2,
    first: ISODate('2026-01-05T00:00:00.000Z')
  },
  {
    _id: 'south',
    orders: 2,
    first: ISODate('2026-01-20T00:00:00.000Z')
  }
]
```

### Разбор

- `$unwind` по умолчанию отбрасывает документ с пустым массивом: из четырёх продаж получилось 4 строки (заказ 4 исчез). С `preserveNullAndEmptyArrays: true` документ остаётся, и строк 5. Если «пустые» заказы важны в отчёте, это нужно включать явно.
- Группировка по составному ключу: `$dateToString` превращает дату в месяц `%Y-%m`, `_id` содержит месяц и регион. `$match` стоит первым и отсекает документы до дорогих стадий.
- `$lookup` присоединил название товара из `products` по артикулу; `{ $first: "$p.title" }` берёт первый элемент найденного массива. Перьев продано 13 (3 + 10), компьютеров 2.
- `$project` с `$map` и `$sum` посчитал выручку каждого заказа без `$unwind`: массивы остаются в документе, а у заказа 4 результат `0`. Если нужно значение на документ, выражение над массивом дешевле разворачивания.
- `$match` после `$group` работает как `HAVING`: оба региона набрали по 2 заказа.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| итоги по группам (выручка по регионам) | `$group` | выборка и подсчёт в приложении |
| значение на документ из массива (сумма позиций) | `$map` и `$sum` без разворачивания | `$unwind` + `$group` по `_id` документа |
| присоединить справочник | `$lookup` по индексированному полю | вложение справочника в каждый документ |
| фильтровать до группировки | `$match` в начале | `$match` после `$group`, если фильтр можно применить раньше |
| фильтровать группы | `$match` после `$group` (аналог `HAVING`) | отбор в приложении |
| отчёт по неделям и месяцам | `$dateToString`, `$dateTrunc` | группировка по строкам, собранным вручную |
| сложная аналитика по огромным данным | колоночная база ([ClickHouse](../../../clickhouse/overview.ru.md)) | конвейер по всей коллекции |

Сравнение с аналогами: Конвейер выражает те же операции, что и SQL ([агрегация](../../../sql/modules/04-aggregation/basics.ru.md), [соединения](../../../sql/modules/03-joins/basics.ru.md)): `$match` — `WHERE` и `HAVING`, `$group` — `GROUP BY`, `$lookup` — `LEFT JOIN`, но порядок стадий задаётся явно, а оптимизатор переставляет стадии только там, где результат не меняется. `$lookup` работает медленнее соединения реляционной базы на больших коллекциях, поэтому справочники часто вкладывают ([моделирование](../04-data-modeling/basics.ru.md)). Для ежедневных отчётов результат сохраняют стадией `$merge` в отдельную коллекцию.

## Попробуйте сами

1. Сколько строк даёт `$unwind` по `items` для четырёх продаж и почему не 5?
2. Как посчитать выручку каждого заказа, не разворачивая массив?
3. Зачем ставить `$match` в начале конвейера?

<details>
<summary>Ответы</summary>

1. 4: заказ 4 с пустым массивом `$unwind` отбрасывает; с `preserveNullAndEmptyArrays: true` строк будет 5 (сценарий).
2. Выражением `$sum` над `$map` в `$project`: `$map` считает позицию, `$sum` складывает по массиву (сценарий).
3. Он отсекает документы до дорогих стадий и может использовать индекс; поздний `$match` обрабатывает уже весь поток (раздел «Выручка по регионам», сценарий).

</details>

## Итоги

- Конвейер — это стадии, соединённые по цепочке: вход каждой — выход предыдущей.
- Основные стадии: `$match`, `$unwind`, `$group`, `$project`, `$sort`, `$limit`, `$lookup`; они соответствуют `WHERE`, развороту массива, `GROUP BY`, `SELECT`, `ORDER BY`, `LIMIT`, `LEFT JOIN`.
- Фильтр ставят как можно раньше; `$unwind` по умолчанию отбрасывает пустые массивы.
- Выражения над массивами (`$map`, `$sum`, `$size`) заменяют `$unwind` там, где нужно значение на документ.
- Документ, который стадия формирует (например, `$group` в один массив), ограничен 16 МиБ, поэтому большие объёмы фильтруют заранее.

**Дальше:** конвейер можно написать по-разному, и скорость зависит от плана. Как смотреть и сравнивать планы — в [модуле 07](../07-query-plans/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Aggregation pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [MongoDB Manual: Pipeline stages](https://www.mongodb.com/docs/manual/reference/operator/aggregation-pipeline/)
- [MongoDB Manual: Pipeline optimization](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-optimization/)
- [MongoDB Manual: Pipeline limits](https://www.mongodb.com/docs/manual/core/aggregation-pipeline-limits/)
