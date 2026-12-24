---
title: "Mappings and analysis: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 02-mappings-and-analysis
part: 1
tags: [mapping, analyzer, inverted-index, text-keyword, nested, dynamic-mapping]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Mappings and analysis: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 01](../01-opensearch-basics/basics.en.md) documents were written and read by `_id`. The real search task is to find "mugs" by the query "mug" or "Blue Mug" by "blue". For this OpenSearch does not compare whole strings but breaks the text into words and searches by them. By the end of the module the reader can:

- explain what an inverted index and an analyzer are;
- check the result of text analysis through `_analyze`;
- read a dynamic mapping and understand which types the server chose;
- tell the fields `text` and `keyword` apart and choose the query `term` or `match`;
- set a mapping explicitly and know that the type of an existing field cannot be changed.

## The model: an index at the end of a book

An **inverted index** is a structure "word → list of documents", like a subject index at the end of a book: there is no need to leaf through all pages to find a word. A **term** is a word after processing. An **analyzer** is a chain that turns a string into terms: splitting into words, lowercasing, dropping the superfluous and sometimes taking the stem of a word (stemming, "mugs" → "mug"). A **mapping** is a description of the field types of an index. Analysis is done twice: when a document is written and when a text query is parsed, so what gave identical terms will be found.

```mermaid
flowchart LR
  T["Blue Mugs, 2 pcs!"] --> A[analyzer]
  A --> TERMS["blue · mug · 2 · pc"]
  TERMS --> II[("inverted index: term → documents")]
  Q["query: mugs"] --> A2[same analyzer] --> II
```

## The inverted index

Instead of "document → words" the index stores "term → list of documents". That makes word search fast, and **which terms exactly** came out of a string decides whether it is found.

## Analyzers

```python
def analyze(text, analyzer, index=None):
    r = client.indices.analyze(index=index, body={"text": text, "analyzer": analyzer})
    return [t["token"] for t in r["tokens"]]

text = "The QUICK brown-foxes, 2 jumped! user@mail.com"
```

| Analyzer | Result |
|---|---|
| `standard` | `the, quick, brown, foxes, 2, jumped, user, mail.com` |
| `simple` | `the, quick, brown, foxes, jumped, user, mail, com` |
| `whitespace` | `The, QUICK, brown-foxes,, 2, jumped!, user@mail.com` |
| `stop` | `quick, brown, foxes, jumped, user, mail, com` |
| `keyword` | the whole string as one term |
| `pattern` | `the, quick, brown, foxes, 2, jumped, user, mail, com` |
| `english` | `quick, brown, fox, 2, jump, user, mail.com` |

For Russian there is the `russian` analyzer: «Быстрые лисы прыгали через ленивых собак» → `быстр, лис, прыга, ленив, собак` (the stop word «через» is dropped, endings are cut). `standard` only lowercases: `быстрые, лисы, и, ёжик`.

## Dynamic mapping

```python
client.index(index="d", id="1", params={"refresh": "true"}, body={
    "title": "Hello World", "n": 5, "f": 1.5, "b": True, "when": "2026-01-15T10:00:00Z",
    "day": "2026-01-15", "numstr": "42", "obj": {"a": 1}, "list": [1, 2], "nul": None})
print(client.indices.get_mapping(index="d")["d"]["mappings"]["properties"])
```

| Value | Type |
|---|---|
| `"Hello World"`, `"42"` | `text` with a sub-field `keyword` (`ignore_above: 256`) |
| `5`, `[1, 2]` | `long` |
| `1.5` | `float` |
| `true` | `boolean` |
| `"2026-01-15T10:00:00Z"`, `"2026-01-15"` | `date` |
| `{"a": 1}` | an object with field `a` |
| `null` | no field is created |

## `text` and `keyword`

```python
def ids(query, index="d"):
    return [h["_id"] for h in client.search(index=index, body={"query": query})["hits"]["hits"]]

ids({"term": {"title": "Hello World"}})          # []      the indexed terms are "hello", "world"
ids({"term": {"title": "hello"}})                # ['1']
ids({"term": {"title.keyword": "Hello World"}})  # ['1']
ids({"match": {"title": "WORLD"}})               # ['1']   match analyzes the query
```

| | `text` | `keyword` |
|---|---|---|
| Analyzed | yes | no |
| Full-text search | yes | no |
| Exact match, filters | awkward | yes |
| Sorting and aggregations | not by default | yes |

Sorting on `text` fails: `Text fields are not optimised for operations that require per-document field data ...`. Use `title.keyword`.

## Explicit mapping

```python
client.indices.create(index="goods", body={"mappings": {"properties": {
    "name": {"type": "text", "analyzer": "english", "fields": {"raw": {"type": "keyword"}}},
    "category": {"type": "keyword"},
    "price": {"type": "double"},
    "created": {"type": "date"}}}})
```

## What can be changed

You can add a new field. You cannot change the type of an existing one: `mapper [n] cannot be changed from type [long] to [keyword]`. You need a new index and a data transfer (reindex).

## A scenario: how a string becomes terms

The script uses the same `OSURL` and `call` as in [module 01](../01-opensearch-basics/basics.en.md). It compares three analyzers on one string, shows the mapping chosen by the server for a document with different value types, checks `term` and `match` against a `text` field, tries sorting by `text`, sets a mapping explicitly with the English analyzer and tries to change the type of a field. The results were obtained on OpenSearch 3.10.1:

`map.sh`:

```bash
#!/usr/bin/env bash
# Analyzers, dynamic and explicit mappings, term vs match.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
call DELETE /d >/dev/null; call DELETE /goods >/dev/null

echo "--- analyzers"
for a in standard english keyword; do
  echo -n "$a: "
  call POST '/_analyze?filter_path=tokens.token' "{\"analyzer\":\"$a\",\"text\":\"Blue Mugs, 2 pcs!\"}"
done

echo "--- dynamic mapping"
call PUT '/d/_doc/1?refresh=true' '{"title":"Hello World","n":5,"f":1.5,"b":true,"day":"2026-01-15","numstr":"42","obj":{"a":1}}' >/dev/null
call GET '/d/_mapping?filter_path=d.mappings.properties.title,d.mappings.properties.n,d.mappings.properties.f,d.mappings.properties.day,d.mappings.properties.numstr'

echo "--- term vs match on a text field"
count() { curl -s "$OSURL/d/_count?filter_path=count" -H "$J" -d "$1"; echo; }
echo -n "term title 'Hello World': ";  count '{"query":{"term":{"title":"Hello World"}}}'
echo -n "term title 'hello': ";        count '{"query":{"term":{"title":"hello"}}}'
echo -n "term title.keyword exact: ";  count '{"query":{"term":{"title.keyword":"Hello World"}}}'
echo -n "match title 'WORLD': ";       count '{"query":{"match":{"title":"WORLD"}}}'

echo "--- sorting by a text field"
curl -s "$OSURL/d/_search?filter_path=error.reason" -H "$J" -d '{"sort":["title"]}' | grep -o 'Text fields are not optimised[^.]*\.' | head -1

echo "--- explicit mapping"
call PUT /goods '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},"category":{"type":"keyword"},"price":{"type":"double"}}}}'
call POST '/goods/_analyze?filter_path=tokens.token' '{"field":"name","text":"Blue Mugs"}'

echo "--- changing the type of an existing field"
call PUT /goods/_mapping '{"properties":{"price":{"type":"keyword"}}}' | grep -o 'mapper \[price\][^"]*' | head -1
call PUT /goods/_mapping '{"properties":{"stock":{"type":"integer"}}}'
call DELETE /d >/dev/null; call DELETE /goods >/dev/null
```

```text
--- analyzers
standard: {"tokens":[{"token":"blue"},{"token":"mugs"},{"token":"2"},{"token":"pcs"}]}
english: {"tokens":[{"token":"blue"},{"token":"mug"},{"token":"2"},{"token":"pc"}]}
keyword: {"tokens":[{"token":"Blue Mugs, 2 pcs!"}]}
--- dynamic mapping
{"d":{"mappings":{"properties":{"day":{"type":"date"},"f":{"type":"float"},"n":{"type":"long"},"numstr":{"type":"text","fields":{"keyword":{"type":"keyword","ignore_above":256}}},"title":{"type":"text","fields":{"keyword":{"type":"keyword","ignore_above":256}}}}}}}
--- term vs match on a text field
term title 'Hello World': {"count":0}
term title 'hello': {"count":1}
term title.keyword exact: {"count":1}
match title 'WORLD': {"count":1}
--- sorting by a text field
Text fields are not optimised for operations that require per-document field data like aggregations and sorting, so these operations are disabled by default.
--- explicit mapping
{"acknowledged":true,"shards_acknowledged":true,"index":"goods"}
{"tokens":[{"token":"blue"},{"token":"mug"}]}
--- changing the type of an existing field
mapper [price] cannot be changed from type [double] to [keyword]
{"acknowledged":true}
```

### Walkthrough

- The same string `Blue Mugs, 2 pcs!` gives different terms: `standard` — `blue, mugs, 2, pcs` (lowercase, punctuation removed), `english` — `blue, mug, 2, pc` (and word stems too), `keyword` — the whole string as one term.
- Dynamic mapping: `5` became `long`, `1.5` — `float`, a string with a date — `date`. The string `"42"` and ordinary text became `text` with a `keyword` subfield: a number in quotes is not considered a number.
- `term` does not analyze the query: `Hello World` did not match the terms `hello` and `world` (0), `hello` matched (1). `match` parses the query with the same analyzer so `WORLD` found the document. For an exact match of the whole string `title.keyword` serves.
- Sorting by `text` was rejected with the message `Text fields are not optimised…`: `keyword` is taken for sorting and aggregations.
- In the explicit mapping `name` is analyzed by the English analyzer (`Blue Mugs` → `blue, mug`) and the subfield `name.raw` stays `keyword`. An attempt to turn `price` from `double` into `keyword` was rejected and adding the new field `stock` passed.

## When to use what

| Field | Suits | Does not suit, better |
|---|---|---|
| a name or description to search by words | `text` + `match` | `keyword`: finds only the whole string |
| a category, status, article number, email | `keyword` + `term` | `text`: the article "AB-12" would be split |
| numbers and dates for ranges | `long`, `double`, `date` | numbers as `text` or `keyword` |
| sorting and aggregations by a string | `keyword` (subfield) | `text` |
| a language with word forms | a language analyzer (`english`, `russian`) | `standard`: "mugs" and "mug" are different terms |

Comparison with analogues: in a relational database a column type is set in `CREATE TABLE` and text search is a separate feature (see `tsvector` in [PostgreSQL](../../../postgresql/overview.en.md)); in OpenSearch the field type determines both the way of storing and the allowed queries and it cannot be changed without a new index. [Elasticsearch](../15-elasticsearch/basics.en.md) uses the same notions of mapping and analyzer.

## Try it yourself

1. In an index with the English analyzer the field `name` holds `Blue Mugs`. What do `term` with `mugs`, `term` with `mug` and `match` with `mugs` return?
2. Run `_analyze` with the analyzer `english` for the string `The running dogs`. What terms are obtained?
3. What to do if `price` must be turned from `double` into `keyword`?

<details>
<summary>Answers</summary>

1. `term` with `mugs` — 0 documents (the index holds the term `mug`), `term` with `mug` — 1, `match` with `mugs` — 1: `match` parses the query with the same analyzer (checked by running).
2. `run, dog`: the stop word `the` is dropped and endings are cut (checked by running).
3. The type of an existing field cannot be changed: create a new index with the needed mapping and move the data (reindex).

</details>

## Common beginner mistakes

- Relying on dynamic mapping: quoted numbers become text.
- `term` on a `text` field.
- Storing identifiers as `text`.
- Not checking an analyzer with `_analyze`.

## Summary

- An inverted index stores "term → documents"; what gave identical terms in the index and in the query is found.
- The analyzer determines terms; the result is checked through `_analyze`.
- Dynamic mapping guesses types: a number in quotes becomes `text` and a string becomes `text` with a `keyword` subfield.
- `term` looks for an exact term without analysis and `match` analyzes the query; an exact value is stored in `keyword`, sorting and aggregation use `keyword`.
- The type of an existing field cannot be changed: a new index and a reindex are needed.

**Next:** with a ready mapping queries with conditions, ranges and ranking can be built. They are in [module 03](../03-search-queries/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics](../01-opensearch-basics/basics.en.md) · [03 · Queries](../03-search-queries/basics.en.md)

## Sources

- [Mappings and field types](https://opensearch.org/docs/latest/field-types/)
- [Text analysis](https://opensearch.org/docs/latest/analyzers/)
- [Analyze API](https://opensearch.org/docs/latest/api-reference/analyze-apis/)
