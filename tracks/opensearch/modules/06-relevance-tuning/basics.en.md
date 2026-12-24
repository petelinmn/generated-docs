---
title: "Relevance: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 06-relevance-tuning
part: 2
tags: [relevance, bm25, boosting, function-score, synonyms]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Relevance: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 03](../03-search-queries/basics.en.md) queries returned documents with a score `_score` but why does exactly this document go first? A customer expects a fresh and accurate article to land above a long random one. The module explains how the score is computed and what controls it. By the end of the module the reader can:

- explain what BM25 depends on: the rarity of a word, its frequency in the field and the length of the field;
- search several fields at once and choose between `best_fields`, `most_fields` and `tie_breaker`;
- strengthen a field (`title^5`) and raise or lower documents (`should` with `boost`, `boosting`);
- connect synonyms in search;
- not compare scores of different queries with each other.

## The model: a jury score with weights

**Relevance** is how well a document matches a query. OpenSearch computes it with the **BM25** formula: a word is worth more if it is **rare** in the index (idf), occurs in the field **more often** but with saturation (the tenth repeat adds almost nothing) and if the field is **shorter** than average. An analogy: a jury gives points and a match in a title weighs more than in the text. Relevance tuning is changing the weights so that the order meets users' expectations.

```mermaid
flowchart LR
  T["term frequency in field (saturates)"] --> S[BM25 score]
  I["rarity of the term (idf)"] --> S
  L["field length vs average"] --> S
  S --> B["boost: title^5, should, boosting"]
  B --> R[final _score → order]
```

## Data for the examples

```python
from opensearchpy import helpers

client.indices.create(index="art", body={
    "settings": {"number_of_shards": 1, "number_of_replicas": 0, "analysis": {
        "filter": {"syn": {"type": "synonym_graph", "synonyms": ["laptop, notebook computer", "mice => mouse"]}},
        "analyzer": {"search_syn": {"type": "custom", "tokenizer": "standard", "filter": ["lowercase", "syn"]}}}},
    "mappings": {"properties": {"title": {"type": "text", "search_analyzer": "search_syn"},
        "body": {"type": "text"}, "views": {"type": "integer"}, "published": {"type": "date"}}}})
rows = [
    ("1", "Search engines", "search search search", 10, "2026-11-01"),
    ("2", "Search", "a very long article about many things where search appears just once among lots of other words here", 1000, "2026-06-01"),
    ("3", "Cooking", "search for the best recipe", 5000, "2025-01-01"),
    ("4", "Laptop review", "the laptop is fine", 50, "2026-11-20"),
    ("5", "Notebook computer deals", "cheap notebook computer", 70, "2026-10-01"),
    ("6", "Paper notebook", "a notebook for writing", 20, "2026-10-01"),
    ("7", "Mouse guide", "choose a mouse", 30, "2026-09-01"),
]
fields = ("title", "body", "views", "published")
helpers.bulk(client, [{"_index": "art", "_id": i, **dict(zip(fields, rest))} for i, *rest in rows], refresh=True)

def search(query, **extra):
    r = client.search(index="art", body={"query": query, **extra})
    return [(h["_id"], round(h["_score"], 3)) for h in r["hits"]["hits"]]

body_q = {"match": {"body": "search"}}
```

## BM25

```python
search(body_q)      # [('1', 0.657), ('3', 0.396), ('2', 0.2)]
```

Document 1 comes first: the word occurs three times in a short field. Document 2 comes last: one occurrence in a long field. Three factors: term rarity (idf), saturating frequency and field length relative to the average.

## Several fields

```python
base = {"query": "search", "fields": ["title", "body"]}
search({"multi_match": base})                              # [('1', 0.657), ('2', 0.652), ('3', 0.396)]  best_fields
search({"multi_match": {**base, "type": "most_fields"}})   # [('1', 1.17), ('2', 0.852), ('3', 0.396)]
search({"multi_match": {**base, "tie_breaker": 0.3}})      # [('1', 0.811), ('2', 0.712), ('3', 0.396)]
search({"multi_match": {**base, "fields": ["title^5", "body"]}})  # [('2', 3.259), ('1', 2.563), ('3', 0.396)]
```

| `type` | How scores are combined |
|---|---|
| `best_fields` (default) | takes the best field; `tie_breaker` adds a share of the others |
| `most_fields` | sums the fields |
| `cross_fields` | treats the fields as one |

`title^5` multiplies the title's contribution by 5 — and the first two documents swap.

## Raising and lowering

```python
search({"bool": {"must": body_q, "should": {"range": {"published": {"gte": "2026-10-01", "boost": 2}}}}})
# [('1', 2.657), ('3', 0.396), ('2', 0.2)]     fresh documents get a bonus
search({"boosting": {"positive": body_q, "negative": {"match": {"body": "recipe"}}, "negative_boost": 0.1}})
# [('1', 0.657), ('2', 0.2), ('3', 0.04)]      pushed down, not removed
```

## A scenario: seven articles and several ways of ranking

The script creates the index `art` with a synonym analyzer for searching by title (`laptop` ↔ `notebook computer`, `mice` → `mouse`), loads seven articles and runs queries with different settings. The function `search` prints pairs `id=score`. At the end the composition of the score of document 1 is shown. The results were obtained on OpenSearch 3.10.1:

`rel.sh`:

```bash
#!/usr/bin/env bash
# Relevance: BM25, multi_match, boosts and synonyms. Prints "id=score" for each hit.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
curl -s -X DELETE "$OSURL/art" >/dev/null
curl -s -X PUT "$OSURL/art" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0,"analysis":{
  "filter":{"syn":{"type":"synonym_graph","synonyms":["laptop, notebook computer","mice => mouse"]}},
  "analyzer":{"search_syn":{"type":"custom","tokenizer":"standard","filter":["lowercase","syn"]}}}},
 "mappings":{"properties":{"title":{"type":"text","search_analyzer":"search_syn"},"body":{"type":"text"},
  "views":{"type":"integer"},"published":{"type":"date"}}}}'
curl -s -X POST "$OSURL/_bulk?refresh=true" -H 'Content-Type: application/x-ndjson' -o /dev/null --data-binary '{"index":{"_index":"art","_id":"1"}}
{"title":"Search engines","body":"search search search","views":10,"published":"2026-11-01"}
{"index":{"_index":"art","_id":"2"}}
{"title":"Search","body":"a very long article about many things where search appears just once among lots of other words here","views":1000,"published":"2026-06-01"}
{"index":{"_index":"art","_id":"3"}}
{"title":"Cooking","body":"search for the best recipe","views":5000,"published":"2025-01-01"}
{"index":{"_index":"art","_id":"4"}}
{"title":"Laptop review","body":"the laptop is fine","views":50,"published":"2026-11-20"}
{"index":{"_index":"art","_id":"5"}}
{"title":"Notebook computer deals","body":"cheap notebook computer","views":70,"published":"2026-10-01"}
{"index":{"_index":"art","_id":"6"}}
{"title":"Paper notebook","body":"a notebook for writing","views":20,"published":"2026-10-01"}
{"index":{"_index":"art","_id":"7"}}
{"title":"Mouse guide","body":"choose a mouse","views":30,"published":"2026-09-01"}
'
search() {
  printf '%-30s' "$1"
  curl -s "$OSURL/art/_search?filter_path=hits.hits._id,hits.hits._score" -H "$J" -d "$2" |
    grep -oE '"_(id|score)":("[0-9]+"|[0-9.]+)' | tr -d '"' | sed -E 's/_id:/ /; s/_score:/=/' | tr -d '\n'
  echo
}
echo "--- BM25 on one field"
search "match body: search"        '{"query":{"match":{"body":"search"}}}'
echo "--- several fields"
search "best_fields"               '{"query":{"multi_match":{"query":"search","fields":["title","body"]}}}'
search "most_fields"               '{"query":{"multi_match":{"query":"search","fields":["title","body"],"type":"most_fields"}}}'
search "best_fields, tie_breaker"  '{"query":{"multi_match":{"query":"search","fields":["title","body"],"tie_breaker":0.3}}}'
search "title^5"                   '{"query":{"multi_match":{"query":"search","fields":["title^5","body"]}}}'
echo "--- raise and lower"
search "should + boost (fresh)"    '{"query":{"bool":{"must":{"match":{"body":"search"}},"should":{"range":{"published":{"gte":"2026-10-01","boost":2}}}}}}'
search "boosting (demote recipe)"  '{"query":{"boosting":{"positive":{"match":{"body":"search"}},"negative":{"match":{"body":"recipe"}},"negative_boost":0.1}}}'
echo "--- synonyms applied at search time"
search "title: laptop"             '{"query":{"match":{"title":"laptop"}}}'
search "title: mice"               '{"query":{"match":{"title":"mice"}}}'
echo "--- why a document scored: explain for id 1"
curl -s "$OSURL/art/_explain/1" -H "$J" -d '{"query":{"match":{"body":"search"}}}' | grep -oE '"description":"(weight\([^"]*\)|idf[^"]*|tf[^"]*)"' | head -4
curl -s -X DELETE "$OSURL/art" >/dev/null
```

```text
--- BM25 on one field
match body: search             1=0.65739846 3=0.39601368 2=0.19992226
--- several fields
best_fields                    1=0.65739846 2=0.6517655 3=0.39601368
most_fields                    1=1.1699734 2=0.8516878 3=0.39601368
best_fields, tie_breaker       1=0.81117094 2=0.7117422 3=0.39601368
title^5                        2=3.2588277 1=2.5628746 3=0.39601368
--- raise and lower
should + boost (fresh)         1=2.6573985 3=0.39601368 2=0.19992226
boosting (demote recipe)       1=0.65739846 2=0.19992226 3=0.039601367
--- synonyms applied at search time
title: laptop                  5=1.0302417 4=0.7376845
title: mice                    7=0.7376845
--- why a document scored: explain for id 1
"description":"idf, computed as log(1 + (N - n + 0.5) / (n + 0.5)) from:"
"description":"tf, computed as freq / (freq + k1 * (1 - b + b * dl / avgdl)) from:"
```

### Walkthrough

- In `match` on the field `body` document 1 goes first (0.657): the word occurs three times in a short field. Document 2 with one occurrence in a long field is last (0.200). The explanation (`_explain`) shows the components `idf` and `tf`; `tf` includes the field length `dl` relative to the average `avgdl`.
- `multi_match` on `title` and `body`: `best_fields` takes the best field (document 2 is close to document 1: 0.652 against 0.657), `most_fields` sums the fields (1.170 for document 1), `tie_breaker: 0.3` adds a share of the worse field.
- `title^5` multiplies the title contribution by 5: document 2 where the word `Search` is the whole title overtook document 1 (3.259 against 2.563).
- `should` with `boost` gave document 1 a bonus for freshness (0.657 → 2.657), the others stayed in place. `boosting` lowered document 3 because of the word `recipe` (0.396 → 0.040) but did not remove it from the result unlike `must_not`.
- Synonyms in search: the query `laptop` on the title found document 5 "Notebook computer deals" (a multi-word synonym) and document 4; `mice` turned into `mouse` and found document 7. Document 6 "Paper notebook" is not found: the word `notebook` alone is not a synonym of `laptop`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a title matters more than text | `multi_match` with `title^N` | one field with concatenation |
| fields are different wordings of one meaning | `most_fields` | `best_fields` |
| fresh materials higher | `should` with `range` and `boost` | sorting by date (turns the score off) |
| lower the undesirable without removing | `boosting` | `must_not` |
| different words with one meaning | synonyms in `search_analyzer` | listing words in the query by hand |
| take user behaviour into account | `function_score` (see [advanced theory](advanced.en.md)) | choosing weights from one query |

Comparison with analogues: in the full-text search of [PostgreSQL](../../../postgresql/overview.en.md) ranking (`ts_rank`) is simpler and without per-field weights in one query while [Elasticsearch](../15-elasticsearch/basics.en.md) uses the same BM25 formula with the same `boost` and `function_score`. Vector search ([module 09](../09-vector-search/basics.en.md)) ranks by meaning and not by words.

## Try it yourself

1. Change `title^5` to `title^1`: how does the order of documents 1 and 2 change?
2. What happens to document 3 if `must_not` on the word `recipe` is used instead of `boosting`?
3. Why can a `_score` of one query not be compared with a `_score` of another?

<details>
<summary>Answers</summary>

1. The order becomes the same as for plain `best_fields` (1 above 2: 0.657 against 0.652) because the title weight stops prevailing.
2. It disappears from the result: `must_not` excludes the document while `boosting` only lowers the score (from 0.396 to 0.040).
3. The score depends on index statistics and on the shape of the query and is not normalized so it makes sense only within one result.

</details>

## Common beginner mistakes

- Comparing `_score` across queries: the score is not normalised.
- Excluding with `must_not` what should only be demoted.
- Tuning weights on a single query.

## Summary

- The BM25 score depends on the rarity of a word, its frequency in the field with saturation and the field length.
- `multi_match`: `best_fields` takes the best field, `most_fields` sums, `tie_breaker` adds a share of the rest; `^N` strengthens a field.
- `should` with `boost` raises, `boosting` lowers without excluding and `must_not` excludes.
- Synonyms are set in the search analyzer (`search_analyzer`) without changing the index.
- Scores of different queries are not comparable; weights must be chosen from a set of queries and not from one.

**Next:** queries and ranking work on one node. How an index is distributed over nodes and what happens at a failure — in [module 07](../07-cluster-and-shards/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Search queries](../03-search-queries/expert.en.md)

## Sources

- [Multi-match query](https://docs.opensearch.org/latest/query-dsl/full-text/multi-match/)
- [Boosting query](https://docs.opensearch.org/latest/query-dsl/compound/boosting/)
