---
title: "Exercises: JSON, search and vectors"
lang: en
track: redis
kind: module
doc: exercises
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, vector-set, time-series]
status: draft
updated: 2026-12-09
---

# Exercises: JSON, search and vectors

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md) (container `learn-redis`, client redis-py 8.x). Try on your own first; hints and solutions are under spoilers. Clear the database before starting with `r.flushall()`, only in the learning container.

Common setup:

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
r.flushall()
```

## 1. An order in JSON

Store the order `order:1`: `{"id": 1, "items": ["pen"], "total": 10, "customer": {"name": "Ann", "vip": false}}`. Add the item `book`, increase `total` by 5, merge `{"vip": true, "city": "Paris"}` into `customer`, read the whole document, then the first item and the total. Try writing `total = 0` with the `NX` condition.

<details><summary>Hint</summary>

`r.json().set/arrappend/numincrby/merge/get`. See the [JSON basics](basics.en.md#json).

</details>

<details><summary>Solution</summary>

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

The conditional write with `NX` did not happen because the path exists: the result is `None`, with no error.

</details>

## 2. Index and queries

Create an index over the hashes `p:*` (fields `name` TEXT sortable, `age` NUMERIC sortable, `city` TAG, `bio` TEXT) with the data: Ann (30, Paris, "loves cats and coffee"), Bob (20, Berlin, "runs marathons"), Cy (40, Paris, "coffee roaster and cat lover"). Find: the word `coffee`; people from Paris aged 35 or more; the two oldest; those with `coffee` in `bio` except Cy.

<details><summary>Hint</summary>

`FT.CREATE`, `Query(...).return_fields(...)`, `sort_by`, `paging`, negation `-`. See [the first index](basics.en.md#search-the-first-index).

</details>

<details><summary>Solution</summary>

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

In the third query `total` is 3 (all documents), but two are returned because of `paging(0, 2)`.

</details>

## 3. Aggregation

For the same index count the people and the average age per city, sorted by count.

<details><summary>Hint</summary>

`AggregateRequest`, `group_by`, `reducers.count()`, `reducers.avg()`. See [aggregations](advanced.en.md#aggregations).

</details>

<details><summary>Solution</summary>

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

## 4. A vector set with attributes

Add to the vector set `vs` the elements `cat` (1, 0, 0) and `kitten` (0.9, 0.1, 0) with the attribute `{"kind":"animal"}`, and `car` (0, 1, 0) with the attribute `{"kind":"vehicle"}`. Find the three nearest to `cat`, then only vehicles, then the nearest to the vector (0, 1, 0).

<details><summary>Hint</summary>

`VADD … SETATTR`, `VSIM ELE`, `FILTER '.kind == "vehicle"'`. See [vector sets](advanced.en.md#vector-sets).

</details>

<details><summary>Solution</summary>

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

The first query returns `cat` itself first, then the closer `kitten`.

</details>

## 5. Metrics and a downsampled series

Create a series `cpu` and a series `cpu:1m` with a "one-minute average" rule. Write the points (0, 10), (30000, 20), (60000, 30), (90000, 50), (120000, 70). Get the average over one-minute windows from the source series and the content of the downsampled one, and explain the difference.

<details><summary>Hint</summary>

`ts.create`, `ts.createrule`, `ts.add`, `ts.range(..., aggregation_type="avg", bucket_size_msec=60000)`. Create the rule before writing data. See [time series](advanced.en.md#time-series).

</details>

<details><summary>Solution</summary>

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

The downsampled series has no `120000` window: it is still open (one point got into it and more may come), while the query on the source series aggregates all the data.

</details>
