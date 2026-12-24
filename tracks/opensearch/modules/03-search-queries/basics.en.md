---
title: "Search queries: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 03-search-queries
part: 1
tags: [query-dsl, full-text-search, bool-query, relevance, bm25, pagination]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Search queries: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A customer types "wireless mouse" and expects the most fitting products first and the rest after; another wants only electronics cheaper than 60 in stock. In [module 02](../02-mappings-and-analysis/basics.en.md) text was broken into terms, now queries are built from these terms. By the end of the module the reader can:

- search by text with the queries `match` and `match_phrase` and allow typos (`fuzziness`);
- filter exactly with the queries `term`, `terms`, `range`;
- combine conditions through `bool` and tell `must` from `filter`;
- sort, split into pages and highlight what is found;
- read the relevance score `_score`.

## The model: "find" and "weed out"

An OpenSearch query is JSON in the **Query DSL** language. Conditions are of two kinds: **full-text** ones answer "how well does the document fit" and give the number `_score` (the relevance score), **exact** ones (`term`, `range`) answer "fits or not" and do not change the score if they stand in `filter`. An analogy: in a shop a salesperson first sets aside everything that does not fit by price and category (the filter) and then picks from the rest the one most similar to the description (the score).

```mermaid
flowchart LR
  Q[bool query] --> M["must: match → affects _score"]
  Q --> F["filter: term, range → yes/no, no score"]
  Q --> N["must_not: excluded"]
  Q --> S["should: bonus to _score"]
  M & F & N & S --> H[hits sorted by _score]
```

## Data for the examples

```python
from opensearchpy import helpers

client.indices.create(index="shop", body={"settings": {"number_of_shards": 1, "number_of_replicas": 0},
    "mappings": {"properties": {
        "name": {"type": "text", "analyzer": "english", "fields": {"raw": {"type": "keyword"}}},
        "description": {"type": "text", "analyzer": "english"},
        "category": {"type": "keyword"}, "price": {"type": "double"},
        "stock": {"type": "integer"}, "created": {"type": "date"}}}})

rows = [
    ("1", "Wireless Mouse", "Ergonomic wireless mouse with silent buttons", "electronics", 25.0, 10, "2026-01-10"),
    ("2", "Wired Keyboard", "Mechanical keyboard with a wired connection", "electronics", 70.0, 0, "2026-02-05"),
    ("3", "Wireless Keyboard", "Compact keyboard, wireless and quiet", "electronics", 55.0, 3, "2026-03-20"),
    ("4", "Coffee Mug", "Ceramic mug for coffee and tea", "kitchen", 9.5, 100, "2025-12-01"),
    ("5", "Mouse Pad", "Soft pad for your mouse", "accessories", 7.0, 50, "2026-03-01"),
]
fields = ("name", "description", "category", "price", "stock", "created")
helpers.bulk(client, [{"_index": "shop", "_id": i, **dict(zip(fields, rest))} for i, *rest in rows], refresh=True)

def search(**body):
    r = client.search(index="shop", body=body)
    return [(h["_id"], h["_score"] and round(h["_score"], 3)) for h in r["hits"]["hits"]]
```

## Full-text queries

```python
search(query={"match": {"name": "wireless mouse"}})
# [('1', 0.796), ('3', 0.398), ('5', 0.398)]            any of the words
search(query={"match": {"name": {"query": "wireless mouse", "operator": "and"}}})
# [('1', 0.796)]                                        all words
search(query={"match": {"name": "keyboards"}})
# [('2', 0.398), ('3', 0.398)]                          stemmed
search(query={"match_phrase": {"description": "wireless mouse"}})
# [('1', 0.738)]                                        words in order
search(query={"match_phrase": {"description": {"query": "mouse silent", "slop": 1}}})
# [('1', 0.604)]                                        one gap allowed; with slop 0: []
search(query={"multi_match": {"query": "mouse", "fields": ["name^3", "description"]}})
# [('1', 1.194), ('5', 1.194)]                          name weighs three times more
search(query={"match": {"name": {"query": "keybord", "fuzziness": "AUTO"}}})
# [('2', 0.341), ('3', 0.341)]                          typo tolerated
```

## Term-level queries

```python
search(query={"term": {"category": "kitchen"}})                      # [('4', 1.0)]
search(query={"term": {"name": "Wireless"}})                         # []  text is lowercased in the index
search(query={"terms": {"category": ["kitchen", "accessories"]}})    # ids 4, 5
search(query={"range": {"price": {"gte": 25, "lt": 70}}})            # ids 1, 3
search(query={"range": {"created": {"gte": "2026-03-01||-1M", "lt": "2026-03-01"}}})  # id 2
search(query={"prefix": {"name.raw": "Wire"}})                       # ids 1, 2, 3
search(query={"wildcard": {"name.raw": "*Key*"}})                    # ids 2, 3
search(query={"ids": {"values": ["2", "4"]}})                        # ids 2, 4
```

## Combining: `bool`

| Clause | Must match | Affects `_score` |
|---|---|---|
| `must` | yes | yes |
| `filter` | yes | no |
| `should` | depends on `minimum_should_match` | yes |
| `must_not` | must not | no |

```python
search(query={"bool": {"must": [{"match": {"description": "keyboard"}}],
    "filter": [{"term": {"category": "electronics"}}, {"range": {"stock": {"gt": 0}}}]}})
# [('3', 0.406)]
search(query={"bool": {"filter": [{"term": {"category": "electronics"}}]}})     # ids 1, 2, 3 with score 0.0
search(query={"bool": {"must_not": [{"term": {"category": "electronics"}}]}})   # ids 4, 5 with score 0.0
```

## Sorting, fields and pages

```python
search(sort=[{"price": "asc"}])                  # ids 5, 4, 1, 3, 2; _score is None
search(sort=[{"name.raw": "desc"}], size=3)      # ids 1, 3, 2
search(**{"from": 2, "size": 2, "sort": [{"price": "asc"}]})   # ids 1, 3
```

By default results are ordered by `_score` and 10 documents are returned. When sorting by a field the score is not computed.

## Highlighting and field selection

```python
r = client.search(index="shop", body={"query": {"match": {"description": "mouse"}},
    "_source": ["name", "price"], "highlight": {"fields": {"description": {}}}})
# highlights: 'Soft pad for your <em>mouse</em>',
#             'Ergonomic wireless <em>mouse</em> with silent buttons'
```

## A scenario: searching a catalogue of five products

The script creates the index `shop` with the mapping from module 02, loads five products in a batch and runs a series of queries. The function `search` prints pairs `id=score` in the order of the result. The results were obtained on OpenSearch 3.10.1:

`q.sh`:

```bash
#!/usr/bin/env bash
# Search queries over a small product index. Prints "id=score" for every hit.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
curl -s -X DELETE "$OSURL/shop" >/dev/null
curl -s -X PUT "$OSURL/shop" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},
 "description":{"type":"text","analyzer":"english"},"category":{"type":"keyword"},
 "price":{"type":"double"},"stock":{"type":"integer"}}}}'
curl -s -X POST "$OSURL/_bulk?refresh=true" -H 'Content-Type: application/x-ndjson' -o /dev/null --data-binary '{"index":{"_index":"shop","_id":"1"}}
{"name":"Wireless Mouse","description":"Ergonomic wireless mouse with silent buttons","category":"electronics","price":25.0,"stock":10}
{"index":{"_index":"shop","_id":"2"}}
{"name":"Wired Keyboard","description":"Mechanical keyboard with a wired connection","category":"electronics","price":70.0,"stock":0}
{"index":{"_index":"shop","_id":"3"}}
{"name":"Wireless Keyboard","description":"Compact keyboard, wireless and quiet","category":"electronics","price":55.0,"stock":3}
{"index":{"_index":"shop","_id":"4"}}
{"name":"Coffee Mug","description":"Ceramic mug for coffee and tea","category":"kitchen","price":9.5,"stock":100}
{"index":{"_index":"shop","_id":"5"}}
{"name":"Mouse Pad","description":"Soft pad for your mouse","category":"accessories","price":7.0,"stock":50}
'
# search <title> <json body>: id=score pairs in result order
search() {
  printf '%-34s' "$1"
  curl -s "$OSURL/shop/_search?filter_path=hits.hits._id,hits.hits._score" -H "$J" -d "$2" |
    grep -oE '"_(id|score)":("[0-9]+"|[0-9.]+|null)' | tr -d '"' | sed -E 's/_id:/ /; s/_score:/=/' | tr -d '\n'
  echo
}
search "match: any word"          '{"query":{"match":{"name":"wireless mouse"}}}'
search "match: all words"         '{"query":{"match":{"name":{"query":"wireless mouse","operator":"and"}}}}'
search "match: plural (stemming)" '{"query":{"match":{"name":"keyboards"}}}'
search "match_phrase"             '{"query":{"match_phrase":{"description":"wireless mouse"}}}'
search "match: typo, fuzziness"   '{"query":{"match":{"name":{"query":"keybord","fuzziness":"AUTO"}}}}'
search "term on keyword"          '{"query":{"term":{"category":"kitchen"}}}'
search "term on text, wrong case" '{"query":{"term":{"name":"Wireless"}}}'
search "range on price"           '{"query":{"range":{"price":{"gte":25,"lt":70}}}}'
search "must + filter"            '{"query":{"bool":{"must":[{"match":{"description":"keyboard"}}],"filter":[{"term":{"category":"electronics"}},{"range":{"stock":{"gt":0}}}]}}}'
search "filter only"              '{"query":{"bool":{"filter":[{"term":{"category":"electronics"}}]}}}'
search "sort by price"            '{"sort":[{"price":"asc"}]}'
search "page 2 (from 2, size 2)"  '{"from":2,"size":2,"sort":[{"price":"asc"}]}'
echo "--- highlight"
curl -s "$OSURL/shop/_search?filter_path=hits.hits.highlight" -H "$J" -d '{"query":{"match":{"description":"mouse"}},"highlight":{"fields":{"description":{}}}}'; echo
curl -s -X DELETE "$OSURL/shop" >/dev/null
```

```text
match: any word                    1=0.7958806 3=0.3979403 5=0.3979403
match: all words                   1=0.7958806
match: plural (stemming)           2=0.3979403 3=0.3979403
match_phrase                       1=0.73834705
match: typo, fuzziness             2=0.3410917 3=0.3410917
term on keyword                    4=1.0
term on text, wrong case          
range on price                     1=1.0 3=1.0
must + filter                      3=0.40584642
filter only                        1=0.0 2=0.0 3=0.0
sort by price                      5=null 4=null 1=null 3=null 2=null
page 2 (from 2, size 2)            1=null 3=null
--- highlight
{"hits":{"hits":[{"highlight":{"description":["Soft pad for your <em>mouse</em>"]}},{"highlight":{"description":["Ergonomic wireless <em>mouse</em> with silent buttons"]}}]}}
```

### Walkthrough

- `match` for `wireless mouse` looks for **any** of the words: document 1 contains both words and got the maximum score 0.796, documents 3 and 5 have one word each (0.398). With `operator: and` only document 1 remained.
- `keyboards` found documents 2 and 3: the English analyzer reduced the word to the stem (`keyboard`).
- `match_phrase` requires the words in a row and in order: only document 1 is found. With `slop: 1` one word between "mouse" and "silent" is allowed (with `slop: 0` the result is empty).
- `fuzziness: AUTO` allows a typo: `keybord` found documents 2 and 3 with a lower score (0.341).
- `term` on a `keyword` found `kitchen` while `term` on a `text` field with the word `Wireless` found nothing: terms in the index are lowercase.
- `range` on the price — 25 inclusive, 70 exclusive: documents 1 and 3, the score `1.0` is the same as this is an exact condition.
- In `bool` `must` with `match` gives a score (0.406) while the `filter` on category and stock only selects: document 2 with `stock = 0` is dropped. A query of `filter` alone returns the score `0.0` and when sorting by a field the score is absent (`null`).
- `from: 2, size: 2` skipped the first two documents by price and returned the next two (1 and 3). Highlighting wrapped the found word in `<em>`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| search by words with ranking | `match`, `multi_match` | `term`: does not analyze the query |
| an exact phrase | `match_phrase` | `match` with `operator: and` (order does not matter) |
| typos | `fuzziness: AUTO` | exact queries |
| category, status, a price range | `filter` with `term` and `range` | `must`: computes an unneeded score |
| exclude products | `must_not` | filtering on the application side |
| deep pages | `search_after` (see [advanced theory](advanced.en.md)) | a large `from` |

Comparison with analogues: the SQL query `WHERE name LIKE '%mouse%' AND price < 60` returns matches without an order of closeness while `bool` with `must` and `filter` ranks what is found. The same task with a ready "did you mean" hint is solved by [Elasticsearch](../15-elasticsearch/basics.en.md) and the full-text search of [PostgreSQL](../../../postgresql/overview.en.md) but with a smaller set of ranking features.

## Try it yourself

1. Run `match` on `name` for `wireless keyboard` with `operator: and`. Which documents are returned?
2. What does `bool` with one `must_not` on the category `electronics` return and what is the score of the results?
3. How does the result of `match_phrase` on `description` for `mouse silent` change with `slop: 0` and `slop: 1`?

<details>
<summary>Answers</summary>

1. Only document 3 (score 0.796): "Wireless Keyboard" contains both words.
2. Documents 4 and 5 with the score `0.0`: `must_not` only excludes.
3. With `slop: 0` — empty (the words are not adjacent), with `slop: 1` — document 1 (score 0.604). All answers were checked by running.

</details>

## Common beginner mistakes

- `term` on a `text` field.
- Putting every condition into `must`, exact filters included.
- Confusing word order: `match` ignores it, `match_phrase` respects it.
- Paging far with `from`.

## Summary

- `match` parses the query with the analyzer and ranks by `_score`; `match_phrase` requires word order and `fuzziness` tolerates typos.
- `term`, `terms`, `range` are exact conditions for `keyword`, numbers and dates; on a `text` field `term` will not find a word with a capital letter.
- `bool`: `must` and `should` affect the score while `filter` and `must_not` only select; exact conditions go into `filter`.
- Sorting by a field turns the score off (`_score = null`); pages are `from` and `size`.
- `highlight` returns fragments with the found words in `<em>`.

**Next:** queries find documents but how to count how many products are in each category and what the average price is? Aggregations serve for this — [module 04](../04-aggregations/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Mappings and analysis](../02-mappings-and-analysis/basics.en.md)

## Sources

- [Query DSL](https://opensearch.org/docs/latest/query-dsl/)
- [Boolean query](https://opensearch.org/docs/latest/query-dsl/compound/bool/)
- [Match query](https://opensearch.org/docs/latest/query-dsl/full-text/match/)
