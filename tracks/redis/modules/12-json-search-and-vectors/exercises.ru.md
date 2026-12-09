---
title: "Упражнения: JSON, поиск и векторы"
lang: ru
track: redis
kind: module
doc: exercises
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, vector-set, time-series]
status: draft
updated: 2026-12-09
---

# Упражнения: JSON, поиск и векторы

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md) (контейнер `learn-redis`, клиент redis-py 8.x). Сначала попробуйте сами; подсказки и решения — под спойлерами. Перед началом очистите базу `r.flushall()` — только в учебном контейнере.

Общая заготовка:

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
r.flushall()
```

## 1. Заказ в JSON

Сохраните заказ `order:1`: `{"id": 1, "items": ["pen"], "total": 10, "customer": {"name": "Ann", "vip": false}}`. Добавьте товар `book`, увеличьте `total` на 5, слейте в `customer` значения `{"vip": true, "city": "Paris"}`, прочитайте документ целиком, затем первый товар и сумму. Попробуйте записать `total = 0` с условием `NX`.

<details><summary>Подсказка</summary>

`r.json().set/arrappend/numincrby/merge/get`. См. [основы JSON](basics.ru.md#json).

</details>

<details><summary>Решение</summary>

```python
r.json().set("order:1", "$", {"id": 1, "items": ["pen"], "total": 10,
                              "customer": {"name": "Ann", "vip": False}})
r.json().arrappend("order:1", "$.items", "book")
r.json().numincrby("order:1", "$.total", 5)
r.json().merge("order:1", "$.customer", {"vip": True, "city": "Paris"})
print(r.json().get("order:1"))
print(r.json().get("order:1", "$.items[0]", "$.total"))
print(r.json().set("order:1", "$.total", 0, nx=True))
```

```text
{'id': 1, 'items': ['pen', 'book'], 'total': 15, 'customer': {'name': 'Ann', 'vip': True, 'city': 'Paris'}}
{'$.items[0]': ['pen'], '$.total': [15]}
None
```

Условная запись с `NX` не выполнилась, потому что путь существует: результат `None`, ошибки нет.

</details>

## 2. Индекс и запросы

Создайте индекс по хэшам `p:*` (поля `name` TEXT sortable, `age` NUMERIC sortable, `city` TAG, `bio` TEXT) и данными: Ann (30, Paris, «loves cats and coffee»), Bob (20, Berlin, «runs marathons»), Cy (40, Paris, «coffee roaster and cat lover»). Найдите: слово `coffee`; людей из Парижа от 35 лет; двоих самых старших; тех, у кого в `bio` есть `coffee`, но кроме Cy.

<details><summary>Подсказка</summary>

`FT.CREATE`, `Query(...).return_fields(...)`, `sort_by`, `paging`, отрицание `-`. См. [первый индекс](basics.ru.md#поиск-первый-индекс).

</details>

<details><summary>Решение</summary>

```python
from redis.commands.search.field import TextField, NumericField, TagField
from redis.commands.search.index_definition import IndexDefinition, IndexType
from redis.commands.search.query import Query

for i, (n, a, c, b) in enumerate([("Ann", 30, "Paris", "loves cats and coffee"),
                                  ("Bob", 20, "Berlin", "runs marathons"),
                                  ("Cy", 40, "Paris", "coffee roaster and cat lover")]):
    r.hset(f"p:{i}", mapping={"name": n, "age": a, "city": c, "bio": b})
r.ft("idx").create_index(
    [TextField("name", sortable=True), NumericField("age", sortable=True),
     TagField("city"), TextField("bio")],
    definition=IndexDefinition(prefix=["p:"], index_type=IndexType.HASH))

def show(q):
    res = r.ft("idx").search(q)
    print(res.total, [(d.id, d.name) for d in res.docs])

show(Query("coffee").return_fields("name"))
show(Query("@city:{Paris} @age:[35 +inf]").return_fields("name"))
show(Query("*").sort_by("age", asc=False).paging(0, 2).return_fields("name"))
show(Query("@bio:coffee -@name:Cy").return_fields("name"))
```

```text
2 [('p:0', 'Ann'), ('p:2', 'Cy')]
1 [('p:2', 'Cy')]
3 [('p:2', 'Cy'), ('p:0', 'Ann')]
1 [('p:0', 'Ann')]
```

В третьем запросе `total` равен 3 (все документы), а возвращены два из-за `paging(0, 2)`.

</details>

## 3. Агрегация

Для того же индекса посчитайте по каждому городу число людей и средний возраст, отсортировав по числу.

<details><summary>Подсказка</summary>

`AggregateRequest`, `group_by`, `reducers.count()`, `reducers.avg()`. См. [агрегации](advanced.ru.md#агрегации).

</details>

<details><summary>Решение</summary>

```python
from redis.commands.search import aggregation as agg, reducers
req = (agg.AggregateRequest("*")
       .group_by("@city", reducers.count().alias("n"), reducers.avg("@age").alias("avg"))
       .sort_by("@n"))
print(r.ft("idx").aggregate(req).rows)
```

```text
[['city', 'Berlin', 'n', '1', 'avg', '20'], ['city', 'Paris', 'n', '2', 'avg', '35']]
```

</details>

## 4. Vector set с атрибутами

Добавьте в vector set `vs` элементы `cat` (1, 0, 0), `kitten` (0.9, 0.1, 0) с атрибутом `{"kind":"animal"}` и `car` (0, 1, 0) с атрибутом `{"kind":"vehicle"}`. Найдите три ближайших к `cat`, затем только транспорт, затем ближайшего к вектору (0, 1, 0).

<details><summary>Подсказка</summary>

`VADD … SETATTR`, `VSIM ELE`, `FILTER '.kind == "vehicle"'`. См. [vector sets](advanced.ru.md#vector-sets).

</details>

<details><summary>Решение</summary>

```python
for n, v, a in [("cat", (1, 0, 0), '{"kind":"animal"}'),
                ("kitten", (0.9, 0.1, 0), '{"kind":"animal"}'),
                ("car", (0, 1, 0), '{"kind":"vehicle"}')]:
    r.execute_command("VADD", "vs", "VALUES", 3, *v, n, "SETATTR", a)
print(r.execute_command("VSIM", "vs", "ELE", "cat", "COUNT", 3))
print(r.execute_command("VSIM", "vs", "ELE", "cat", "FILTER", '.kind == "vehicle"', "COUNT", 3))
print(r.execute_command("VSIM", "vs", "VALUES", 3, 0, 1, 0, "COUNT", 1))
```

```text
['cat', 'kitten', 'car']
['car']
['car']
```

Первый запрос возвращает сам `cat` первым, затем более близкого `kitten`.

</details>

## 5. Метрики и сводный ряд

Создайте ряд `cpu` и ряд `cpu:1m` с правилом «среднее за минуту». Запишите точки (0, 10), (30000, 20), (60000, 30), (90000, 50), (120000, 70). Получите среднее по минутным окнам из исходного ряда и содержимое сводного, объясните разницу.

<details><summary>Подсказка</summary>

`ts.create`, `ts.createrule`, `ts.add`, `ts.range(..., aggregation_type="avg", bucket_size_msec=60000)`. Правило создавайте до записи данных. См. [time series](advanced.ru.md#time-series).

</details>

<details><summary>Решение</summary>

```python
rr = redis.Redis(decode_responses=True)
ts = rr.ts()
ts.create("cpu", labels={"host": "a"})
ts.create("cpu:1m")
ts.createrule("cpu", "cpu:1m", "avg", 60000)
for t, v in [(0, 10), (30000, 20), (60000, 30), (90000, 50), (120000, 70)]:
    ts.add("cpu", t, v)
print(ts.range("cpu", "-", "+", aggregation_type="avg", bucket_size_msec=60000))
print(ts.range("cpu:1m", "-", "+"))
print(ts.get("cpu"))
```

```text
[(0, 15.0), (60000, 40.0), (120000, 70.0)]
[(0, 15.0), (60000, 40.0)]
(120000, 70.0)
```

В сводном ряду нет окна `120000`: оно ещё открыто (в него попала одна точка и могут прийти новые), а в запросе по исходному ряду агрегируются все данные.

</details>
