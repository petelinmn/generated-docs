---
title: "Планы запросов: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Планы запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../05-indexes/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 05](../05-indexes/basics.ru.md) индекс проверялся одним запросом, в [модуле 06](../06-aggregation/basics.ru.md) данные считали конвейерами. Теперь читается план запроса целиком: какой индекс выбрал планировщик, сколько работы он выполнил и что можно улучшить. К концу модуля читатель умеет:

- получать план через `explain` и различать режимы `queryPlanner` и `executionStats`;
- читать стадии плана и счётчики `keys`, `docs`, `returned`;
- сравнивать индексы через `hint` и находить запросы без индекса.

## Модель: маршрут с отчётом о поездке

**План запроса** (query plan) — это выбранный базой способ найти документы: какой индекс взять и в каком порядке выполнить стадии. Метод `explain` — отчёт о поездке: сколько километров пройдено (`totalKeysExamined`, `totalDocsExamined`) и сколько пассажиров доставлено (`nReturned`). Главный показатель — **отношение просмотренного к возвращённому**: если для 10 результатов прочитано 20 000 документов, запрос неэффективен. Планировщик MongoDB не считает стоимость по статистике, а **пробует** подходящие индексы на малой порции данных и оставляет победителя; отвергнутые планы видны в `rejectedPlans`. Режим `executionStats` выполняет запрос и показывает реальные счётчики, режим `queryPlanner` только строит план.

```mermaid
flowchart LR
  Q["query"] --> C["candidate plans: user_1, city_1"]
  C --> T["trial on a small batch"]
  T --> W["winning plan"]
  W --> X["execute: keys, docs, returned"]
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Нужна коллекция `orders` из 20 000 документов с двумя индексами и две функции для вывода плана одной строкой. Чтобы выполнить примеры заново, коллекцию сбрасывают командой `db.orders.drop()`.

```javascript
use shop
db.orders.drop()

db.orders.insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i + 1, user: (i + 1) % 200, city: "c" + (Math.floor((i + 1) / 200) % 10), total: ((i + 1) * 13) % 500 }))).acknowledged

db.orders.createIndex({ user: 1 })

db.orders.createIndex({ city: 1 })

const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "") + (p.inputStages ? " [" + p.inputStages.map(stages).join(", ") + "]" : "")

const info = c => { const e = c.explain("executionStats"); const s = e.executionStats;
  print(stages(e.queryPlanner.winningPlan), "| rejected", e.queryPlanner.rejectedPlans.length, "| returned", s.nReturned, "keys", s.totalKeysExamined, "docs", s.totalDocsExamined); }
```

## Сценарий: как планировщик выбирает индекс

Коллекция из 20 000 заказов с индексами по `user` и по `city`. Функция `info` печатает выигравший план, число отвергнутых планов и три счётчика: `returned` (сколько вернулось), `keys` (сколько ключей индекса просмотрено) и `docs` (сколько документов прочитано). Затем создаётся составной индекс, и те же запросы сравниваются снова.

```javascript
db.orders.countDocuments()

Object.keys(db.orders.find({ user: 5, city: "c5" }).explain("executionStats"))

info(db.orders.find({ user: 5, city: "c5" }))

info(db.orders.find({ city: "c5" }))

info(db.orders.find({ total: 100 }))

info(db.orders.find({ user: 5, city: "c5" }).hint({ user: 1 }))

info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))

db.orders.createIndex({ user: 1, city: 1 })

info(db.orders.find({ user: 5, city: "c5" }))

info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))
```

```text
db.orders.countDocuments()
20000
Object.keys(db.orders.find({ user: 5, city: "c5" }).explain("executionStats"))
[
  'explainVersion',
  'queryPlanner',
  'executionStats',
  'queryShapeHash',
  'command',
  'serverInfo',
  'serverParameters',
  'ok',
  '$clusterTime',
  'operationTime'
]
info(db.orders.find({ user: 5, city: "c5" }))
FETCH <- IXSCAN(user_1) | rejected 1 | returned 10 keys 100 docs 100
info(db.orders.find({ city: "c5" }))
FETCH <- IXSCAN(city_1) | rejected 0 | returned 2000 keys 2000 docs 2000
info(db.orders.find({ total: 100 }))
COLLSCAN | rejected 0 | returned 40 keys 0 docs 20000
info(db.orders.find({ user: 5, city: "c5" }).hint({ user: 1 }))
FETCH <- IXSCAN(user_1) | rejected 0 | returned 10 keys 100 docs 100
info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))
FETCH <- IXSCAN(city_1) | rejected 0 | returned 10 keys 2000 docs 2000
db.orders.createIndex({ user: 1, city: 1 })
user_1_city_1
info(db.orders.find({ user: 5, city: "c5" }))
FETCH <- IXSCAN(user_1_city_1) | rejected 2 | returned 10 keys 10 docs 10
info(db.orders.find({ user: 5, city: "c5" }).hint({ city: 1 }))
FETCH <- IXSCAN(city_1) | rejected 0 | returned 10 keys 2000 docs 2000
```

### Разбор

- Ответ `explain` — документ с разделами `queryPlanner` (выбранный и отвергнутые планы), `executionStats` (реальные счётчики) и `serverInfo`. В режиме `executionStats` запрос выполняется, поэтому счётчики настоящие.
- Запрос по двум полям с индексами `user_1` и `city_1`: выбран `user_1`, отвергнут один план. Чтобы вернуть 10 результатов, прочитано 100 ключей и 100 документов: индекс сузил выборку до 100 документов пользователя, а условие по `city` проверялось уже в документах. Принцип выбора: планировщик пробует кандидатов на небольшой порции данных и оставляет лучший.
- Запрос по одному `city`: индекс `city_1`, вернулось 2 000 документов, прочитано столько же: индекс помогает, но результат сам большой.
- Запрос по `total` без индекса: `COLLSCAN`, прочитаны все 20 000 документов ради 40 результатов. Это сигнал к индексу.
- `hint` заставляет использовать выбранный индекс: по `user_1` — 100 документов, по `city_1` — 2 000 для тех же 10 результатов. Планировщик выбрал верно: индекс по `user` избирательнее.
- После создания `{ user: 1, city: 1 }` тот же запрос просматривает 10 ключей и читает 10 документов, то есть ровно столько, сколько вернул. Разница от 100 до 10 растёт вместе с коллекцией. Отвергнуто 2 плана: старые одиночные индексы.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| медленный запрос | `explain("executionStats")`, сравнить `docs` и `returned` | гадать по времени одного запуска |
| `COLLSCAN` на большой коллекции | индекс по полям фильтра | оставить как есть |
| фильтр по двум полям | один составной индекс | два одиночных: берётся один, второе поле проверяется в документах |
| планировщик выбрал плохой индекс | `hint` для проверки, затем исправить индексы | `hint` в коде приложения навсегда |
| найти медленные запросы в работе | профилировщик с порогом времени | логирование всех запросов |
| неиспользуемые индексы | `$indexStats` | оставить «на всякий случай» |
| проверка на реальных объёмах | та же коллекция по размеру и распределению | выводы по 100 документам |

Сравнение с аналогами: В реляционной базе план строится по статистике и стоимости ([SQL: планы запросов](../../../sql/modules/11-query-plans/basics.ru.md)), а `EXPLAIN` показывает оценки; в MongoDB планировщик выбирает победителя опытным путём и кэширует план, а `executionStats` сообщает реальные числа. Принцип чтения одинаков: сравнить просмотренное с возвращённым. Индексы и порядок полей — в [модуле 05](../05-indexes/basics.ru.md); для аналитики по сотням миллионов строк подходят колоночные базы ([ClickHouse](../../../clickhouse/overview.ru.md)).

## Попробуйте сами

1. Что означают `keys 100 docs 100 returned 10` в плане с индексом `user_1`?
2. Почему индекс `{ user: 1, city: 1 }` лучше двух одиночных индексов для запроса по обоим полям?
3. Как узнать, что запрос выполняется полным просмотром коллекции?

<details>
<summary>Ответы</summary>

1. Чтобы вернуть 10 документов, просмотрено 100 ключей и прочитано 100 документов: индекс по `user` сузил выборку, а условие по `city` проверялось в документах (сценарий).
2. Составной индекс сразу сужает выборку по обоим полям: просмотрено 10 ключей и прочитано 10 документов вместо 100 (сценарий).
3. В плане стадия `COLLSCAN`, а `docs` равно размеру коллекции (запрос по `total`, сценарий).

</details>

## Итоги

- `explain("executionStats")` выполняет запрос и показывает план и реальные счётчики.
- Главный показатель — отношение просмотренных ключей и документов к возвращённым.
- Планировщик пробует кандидатов на малой порции и оставляет лучшего; отвергнутые планы видны в `rejectedPlans`.
- `COLLSCAN` на большой коллекции — повод создать индекс, `hint` помогает сравнить варианты.
- Составной индекс по полям запроса снижает объём чтения; проверять нужно на реальных объёмах.

**Дальше:** планы показали, как база читает данные. Как она меняет их согласованно — в [модуле 08](../08-transactions-and-consistency/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
