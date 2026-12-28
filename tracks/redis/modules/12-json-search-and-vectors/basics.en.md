---
title: "JSON, search and vectors: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, secondary-index, full-text-search]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# JSON, search and vectors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [03 · Hashes, lists, sets](../03-hashes-lists-and-sets/overview.en.md) · **Time:** ~2 h


## What this module is about

The hash from [module 03](../03-hashes-lists-and-sets/basics.en.md) is flat and Redis can be searched only by key. Real data is nested (a user with an address and tags) and must be searched by words, numbers and categories. The module shows JSON documents with changing of parts and a secondary `FT.*` index over hashes. By the end of the module the reader can:

- store a document with `JSON.SET` and change parts by path;
- read a part of a document and understand why a `$` path returns an array;
- create an `FT.CREATE` index and search by text, tags and numbers;
- choose between a hash, JSON and an index.

## The model: a book and a subject index

A **JSON document** is a nested structure (objects, arrays, strings, numbers) any part of which can be addressed by a **path**, for example `$.addr.city`. A **secondary index** is a separate structure that lays fields out by value in advance so as to search by content and not by key. An analogy: a book and a subject index at the end; finding a word in the index is faster than leafing through the whole book but the index takes room and is updated on every edit of the book. A Redis index follows changes of keys with a given prefix by itself.

```mermaid
flowchart LR
  W["HSET / JSON.SET p:0 ..."] --> K[(keys with prefix p:)]
  K -->|"auto-updated"| I["index idx: TEXT, TAG, NUMERIC"]
  Q["FT.SEARCH idx query"] --> I
  I -->|"matching keys"| Q
```

## Why this matters

A hash ([module 03](../03-hashes-lists-and-sets/overview.en.md)) is flat: field values are strings. If a user has a nested address and a list of tags, you have to serialize them into a string and rewrite it whole on every edit. **JSON** stores the document as is and lets you read and change its parts. And to search documents by content ("everyone from Paris over 35"), an **index** is built over the keys: without it you would have to scan all keys.

## JSON

A document is written with `JSON.SET` at the root path `$`:

```text
> JSON.SET user:1 $ '{"name":"Ann","age":30,"tags":["a","b"],"addr":{"city":"Paris","zip":"75"}}'
OK
> JSON.GET user:1
"{\"name\":\"Ann\",\"age\":30,\"tags\":[\"a\",\"b\"],\"addr\":{\"city\":\"Paris\",\"zip\":\"75\"}}"
> TYPE user:1
ReJSON-RL
```

The key type in `TYPE` is `ReJSON-RL`. A path selects a part of the document. Expressions that start with `$` always return an **array** of found values (a path may match several places):

```text
> JSON.GET user:1 $.name
"[\"Ann\"]"
> JSON.GET user:1 $.addr.city $.age
"{\"$.addr.city\":[\"Paris\"],\"$.age\":[30]}"
> JSON.GET user:1 name
"\"Ann\""
```

A path without `$` (the old syntax) returns a single value rather than an array. Write new code with `$`.

### Changing parts

To change part of a document without rewriting it, there are commands by type:

```text
> JSON.NUMINCRBY user:1 $.age 1
"[31]"
> JSON.STRAPPEND user:1 $.name '"ie"'
1) (integer) 5
> JSON.ARRAPPEND user:1 $.tags '"c"'
1) (integer) 3
> JSON.ARRLEN user:1 $.tags
1) (integer) 3
> JSON.DEL user:1 $.addr.zip
(integer) 1
> JSON.GET user:1
"{\"name\":\"Annie\",\"age\":31,\"tags\":[\"a\",\"b\",\"c\"],\"addr\":{\"city\":\"Paris\"}}"
```

String values in `JSON.STRAPPEND` and `JSON.ARRAPPEND` are passed as JSON, that is, with the quotes (`'"ie"'`). Each such command runs atomically, like other Redis commands.

`JSON.SET` supports conditional writes: `NX` only if the path does not exist yet, `XX` only if it exists. If the condition is not met, the reply is `nil`:

```text
> JSON.SET user:1 $.age 99 NX
(nil)
> JSON.SET user:1 $.nick '"an"' XX
(nil)
```

A new key can only be created by writing to the root:

```text
> JSON.SET user:2 $.a 1
(error) ERR new objects must be created at the root
```

### redis-py

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
r.json().set("user:1", "$", {"name": "Ann", "age": 30, "tags": ["a", "b"], "addr": {"city": "Paris"}})
print(r.json().get("user:1", "$.name"))
print(r.json().numincrby("user:1", "$.age", 1), r.json().arrappend("user:1", "$.tags", "c"))
print(r.json().get("user:1"))
```

```text
['Ann']
[31] [3]
{'name': 'Ann', 'age': 31, 'tags': ['a', 'b', 'c'], 'addr': {'city': 'Paris'}}
```

The client serializes Python objects to JSON itself.

## Search: the first index

An index is created by `FT.CREATE`. It describes **which keys** to index (`ON HASH` or `ON JSON`, `PREFIX`) and **which fields** (`SCHEMA`) with their types. Take hashes `p:*`:

```python
from redis.commands.search.field import TextField, NumericField, TagField
from redis.commands.search.index_definition import IndexDefinition, IndexType
from redis.commands.search.query import Query

people = [("Ann", 30, "Paris", "loves cats and coffee"),
          ("Bob", 20, "Berlin", "runs marathons"),
          ("Cy", 40, "Paris", "coffee roaster and cat lover")]
for i, (n, a, c, b) in enumerate(people):
    r.hset(f"p:{i}", mapping={"name": n, "age": a, "city": c, "bio": b})

r.ft("idx").create_index(
    [TextField("name", sortable=True), NumericField("age", sortable=True),
     TagField("city"), TextField("bio")],
    definition=IndexDefinition(prefix=["p:"], index_type=IndexType.HASH))
```

The equivalent in `redis-cli`:

```text
> FT.CREATE idx ON HASH PREFIX 1 p: SCHEMA name TEXT SORTABLE age NUMERIC SORTABLE city TAG bio TEXT
OK
```

The three main field types:

| Type | What for | Example condition |
|---|---|---|
| `TEXT` | full-text search with words and morphology | `coffee`, `@bio:coffee` |
| `TAG` | exact values (category, city, status) | `@city:{Paris}` |
| `NUMERIC` | numbers and ranges | `@age:[35 +inf]` |

The index already knows the existing keys with the prefix and itself tracks new, changed and deleted ones. Queries are run by `FT.SEARCH`:

```python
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

Breakdown:

- `coffee`: the word is searched in all `TEXT` fields; two people were found.
- `@city:{Paris} @age:[35 +inf]`: conditions separated by a space are combined with AND: from Paris and aged 35 or more.
- `*` is all documents; `sort_by("age", asc=False)` sorts in descending order (the field must be `SORTABLE`), `paging(0, 2)` takes the first two, and `total` shows 3: the total number of matches.
- `-@name:Cy` is an exclusion.

The same queries in `redis-cli`: `FT.SEARCH idx "@city:{Paris} @age:[35 +inf]" RETURN 1 name`.

## What to choose

| Need | What to take |
|---|---|
| Read and change parts of a nested document | JSON |
| Fetch a whole value by key | a plain string or hash |
| Search by several fields, ranges, words | an `FT.*` index over hashes or JSON |
| Only point reads by key | no index needed |

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| read and change parts of a nested document | JSON | a string with JSON (whole rewrite) |
| fetch a value by key as a whole | a string or a hash | JSON |
| search by words, tags and ranges | an `FT.*` index | `SCAN` with a filter in the application |
| only point reads by key | no index needed | an index (memory and writes cost more) |
| complex analytics and aggregations over big data | [OpenSearch](../../../opensearch/overview.en.md) or [ClickHouse](../../../clickhouse/overview.en.md) | a Redis index |

Comparison with analogues: Redis full-text indexes are close to [OpenSearch](../../../opensearch/overview.en.md) but live in memory and are meant for small fast selections; for large text corpora and analytics a search engine is better. A document JSON resembles [MongoDB](../../../mongodb/overview.en.md) without the query capabilities of a DBMS. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Run `JSON.GET u1 $.missing` for a document without such a field. What is returned?
2. For the document `{"a":[1,2],"n":1}` run `JSON.NUMINCRBY u1 $.n 4` and `JSON.ARRAPPEND u1 $.a 3`. What does each command return?
3. In the index from the text run `FT.SEARCH idx cat`. How many documents are found if the texts contain "cats" and "cat"?

<details>
<summary>Answers</summary>

1. An empty array `[]`: a `$` path always returns an array of matches and there are none.
2. `[5]` (commands with a `$` path return an array of results) and `[3]`; then `JSON.GET u1 $.a` returns `[[1,2,3]]`.
3. Two: a word is reduced to its stem (morphology) so "cats" and "cat" match the query `cat`.

</details>

## Common beginner mistakes

- ❌ Expecting `JSON.GET key $.name` to return just a string → ✅ a path with `$` returns an array.
- ❌ Passing a string to `JSON.ARRAPPEND` without quotes → ✅ values are passed as JSON: `'"c"'`.
- ❌ Creating an index without `PREFIX` or with the wrong prefix → ✅ only keys with that prefix are indexed.
- ❌ Sorting by a field not declared `SORTABLE` → ✅ declare such fields in advance (details in the [advanced level](advanced.en.md)).
- ❌ Using `FT.SEARCH` as a replacement for `SCAN` over the whole database → ✅ an index is expensive in memory and is for queries by content.

## Summary

- `JSON.SET key $ '{...}'` writes a document; parts are changed by `JSON.NUMINCRBY`, `JSON.ARRAPPEND`, `JSON.STRAPPEND`, `JSON.DEL` by path.
- A `$` path returns an array of matches and the old path without `$` returns one value; values in commands are passed as JSON.
- `FT.CREATE` describes which keys to index by prefix and which fields: `TEXT`, `TAG`, `NUMERIC`.
- The index follows changes of keys with the prefix by itself; sorting is possible by `SORTABLE` fields.
- An index costs memory and write time: create it only where search is needed and not for reads by key.

**Next:** what to do when Redis is slow or takes too much memory — in [module 13](../13-performance-and-memory/basics.en.md).

## Related materials

- Back: [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md). Next: [advanced theory](advanced.en.md).
- [03 · Hashes, lists, sets](../03-hashes-lists-and-sets/overview.en.md); [OpenSearch](../../../opensearch/overview.en.md) as a specialized search engine.

## Sources

- [JSON](https://redis.io/docs/latest/develop/data-types/json/), [JSON paths](https://redis.io/docs/latest/develop/data-types/json/path/)
- [Redis Search: queries and indexes](https://redis.io/docs/latest/develop/ai/search-and-query/), [`FT.CREATE`](https://redis.io/docs/latest/commands/ft.create/), [`FT.SEARCH`](https://redis.io/docs/latest/commands/ft.search/)
