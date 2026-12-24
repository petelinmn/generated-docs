---
title: "Aggregations: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 04-aggregations
part: 1
tags: [aggregations, buckets, metrics, cardinality, composite-aggregation]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Aggregations: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A query from [module 03](../03-search-queries/basics.en.md) answers "which documents fit". An analyst needs another answer: how many sales in each city, what the average price is, how revenue changed by months. Aggregations do this: they compute summaries on the server side without transferring documents. By the end of the module the reader can:

- compute metrics: `stats`, `cardinality`, `sum`;
- group documents into buckets: `terms`, `range`, `date_histogram`;
- nest aggregations into each other and sort buckets by a metric;
- control the scope: a query narrows aggregations while `global` ignores the query;
- notice that `terms` returns only the top and not aggregate by `text`.

## The model: a pivot table

An **aggregation** is a computation over the found documents. A **metric** returns a number or a set of numbers (a sum, an average). A **bucket** is a group of documents with a common feature (a city, a price range, a month); inside a bucket more metrics or buckets can be computed. An analogy: a pivot table in a spreadsheet where rows are buckets and columns are metrics. In SQL this is `GROUP BY` with aggregate functions.

```mermaid
flowchart TB
  Q[query: which documents] --> D[documents]
  D --> B1["bucket: Oslo"]
  D --> B2["bucket: Riga"]
  D --> B3["bucket: Bern"]
  B1 --> M1["metric: sum of revenue"]
  B2 --> M2["metric: sum of revenue"]
  B3 --> M3["metric: sum of revenue"]
```

## Data for the examples

```python
from opensearchpy import helpers

client.indices.create(index="sales", body={"settings": {"number_of_shards": 1, "number_of_replicas": 0},
    "mappings": {"properties": {"city": {"type": "keyword"}, "product": {"type": "keyword"},
        "price": {"type": "double"}, "qty": {"type": "integer"}, "day": {"type": "date"},
        "tags": {"type": "keyword"}}}})
rows = [("Riga", "mug", 10, 2, "2026-01-05", ["a", "b"]), ("Riga", "lamp", 30, 1, "2026-01-20", ["a"]),
        ("Riga", "mug", 10, 5, "2026-03-02", []), ("Oslo", "mug", 12, 1, "2026-01-11", ["b"]),
        ("Oslo", "desk", 100, 1, "2026-03-15", ["c"]), ("Oslo", "lamp", 35, 2, "2026-03-16", []),
        ("Bern", "desk", 120, 1, "2026-03-30", ["a"])]
fields = ("city", "product", "price", "qty", "day", "tags")
helpers.bulk(client, [{"_index": "sales", "_id": str(i), **dict(zip(fields, row))}
                      for i, row in enumerate(rows, 1)], refresh=True)

def agg(aggs, query=None):
    body = {"size": 0, "aggs": aggs}
    if query:
        body["query"] = query
    return client.search(index="sales", body=body)["aggregations"]
```

`size: 0` turns off returning the documents themselves: only summaries are needed.

## Metrics

```python
agg({"s": {"stats": {"field": "price"}}})
# count 7, min 10.0, max 120.0, avg 45.29, sum 317.0
agg({"u": {"cardinality": {"field": "city"}}})                          # 3
agg({"p": {"percentiles": {"field": "price", "percents": [50, 95]}}})    # 50: 30.0, 95: 120.0
```

There are also `avg`, `min`, `max`, `sum`, `value_count`, `extended_stats`.

## Buckets

```python
agg({"c": {"terms": {"field": "city"}}})            # Oslo 3, Riga 3, Bern 1
agg({"c": {"terms": {"field": "city", "size": 1}}}) # Oslo 3, sum_other_doc_count 4
agg({"h": {"histogram": {"field": "price", "interval": 50}}})   # 0: 5, 50: 0, 100: 2
agg({"r": {"range": {"field": "price", "ranges": [{"to": 30}, {"from": 30, "to": 100}, {"from": 100}]}}})
# *-30: 3, 30-100: 2, 100-*: 2     ("from" is included, "to" is not)
agg({"h": {"date_histogram": {"field": "day", "calendar_interval": "month", "format": "yyyy-MM"}}})
# 2026-01: 3, 2026-02: 0, 2026-03: 4
```

- `terms` returns the 10 most frequent values by default; the rest are summed in `sum_other_doc_count`.
- A document with an array falls into several buckets, so the sum over buckets can exceed the number of documents.

## Nested aggregations

```python
agg({"c": {"terms": {"field": "city", "order": {"rev": "desc"}}, "aggs": {
    "rev": {"sum": {"script": "doc['price'].value * doc['qty'].value"}},
    "top": {"terms": {"field": "product", "size": 1}}}}})
# Oslo: rev 182, top desk · Bern: rev 120, top desk · Riga: rev 100, top mug
```

## Scope

```python
riga = {"term": {"city": "Riga"}}
agg({"a": {"avg": {"field": "price"}},
     "all": {"global": {}, "aggs": {"a": {"avg": {"field": "price"}}}}}, riga)
# a: 16.67 (Riga only)     all.a: 45.29 (ignores the query)
agg({"in_riga": {"filter": riga, "aggs": {"a": {"avg": {"field": "price"}}}}})   # 3 docs, avg 16.67
agg({"f": {"filters": {"filters": {"cheap": {"range": {"price": {"lt": 30}}}, "riga": riga}}}})
# cheap 3, riga 3
agg({"t": {"terms": {"field": "tags", "missing": "none"}}})   # a 3, b 2, none 2, c 1
agg({"m": {"missing": {"field": "tags"}}})                    # 2
```

An empty array counts as a missing value.

## A scenario: sales by cities and months

The script loads seven sales into the index `sales` and runs aggregations with `size: 0` (documents are not returned). The function `agg` prints only the `aggregations` section. To demonstrate an error a text field `note` that got a dynamic mapping was added to the first document. The results were obtained on OpenSearch 3.10.1:

`agg.sh`:

```bash
#!/usr/bin/env bash
# Metric, bucket and nested aggregations over a small sales index.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
curl -s -X DELETE "$OSURL/sales" >/dev/null
curl -s -X PUT "$OSURL/sales" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"city":{"type":"keyword"},"product":{"type":"keyword"},"price":{"type":"double"},
 "qty":{"type":"integer"},"day":{"type":"date"},"tags":{"type":"keyword"}}}}'
curl -s -X POST "$OSURL/_bulk?refresh=true" -H 'Content-Type: application/x-ndjson' -o /dev/null --data-binary '{"index":{"_index":"sales"}}
{"city":"Riga","product":"mug","price":10,"qty":2,"day":"2026-01-05","tags":["a","b"],"note":"fast delivery"}
{"index":{"_index":"sales"}}
{"city":"Riga","product":"lamp","price":30,"qty":1,"day":"2026-01-20","tags":["a"]}
{"index":{"_index":"sales"}}
{"city":"Riga","product":"mug","price":10,"qty":5,"day":"2026-03-02","tags":[]}
{"index":{"_index":"sales"}}
{"city":"Oslo","product":"mug","price":12,"qty":1,"day":"2026-01-11","tags":["b"]}
{"index":{"_index":"sales"}}
{"city":"Oslo","product":"desk","price":100,"qty":1,"day":"2026-03-15","tags":["c"]}
{"index":{"_index":"sales"}}
{"city":"Oslo","product":"lamp","price":35,"qty":2,"day":"2026-03-16","tags":[]}
{"index":{"_index":"sales"}}
{"city":"Bern","product":"desk","price":120,"qty":1,"day":"2026-03-30","tags":["a"]}
'
# agg <title> <aggs JSON> [query JSON]: only the aggregations part of the answer
agg() {
  echo "--- $1"
  curl -s "$OSURL/sales/_search?filter_path=aggregations" -H "$J" -d "{\"size\":0,\"aggs\":$2${3:+,\"query\":$3}}"; echo
}
agg "stats on price"          '{"s":{"stats":{"field":"price"}}}'
agg "distinct cities"         '{"u":{"cardinality":{"field":"city"}}}'
agg "terms on city"           '{"c":{"terms":{"field":"city"}}}'
agg "terms, size 1"           '{"c":{"terms":{"field":"city","size":1}}}'
agg "range buckets on price"  '{"r":{"range":{"field":"price","ranges":[{"to":30},{"from":30,"to":100},{"from":100}]}}}'
agg "date_histogram by month" '{"h":{"date_histogram":{"field":"day","calendar_interval":"month","format":"yyyy-MM"}}}'
agg "revenue per city, top product" '{"c":{"terms":{"field":"city","order":{"rev":"desc"}},"aggs":{"rev":{"sum":{"script":"doc[\"price\"].value * doc[\"qty\"].value"}},"top":{"terms":{"field":"product","size":1}}}}}'
agg "query narrows the aggregation, global ignores it" '{"a":{"avg":{"field":"price"}},"all":{"global":{},"aggs":{"a":{"avg":{"field":"price"}}}}}' '{"term":{"city":"Riga"}}'
agg "terms on tags, missing" '{"t":{"terms":{"field":"tags","missing":"none"}}}'
echo "--- aggregating a dynamically mapped text field"
for f in note note.keyword; do
  echo -n "terms on $f: "
  curl -s -o /dev/null -w 'HTTP %{http_code}\n' "$OSURL/sales/_search" -H "$J" -d "{\"size\":0,\"aggs\":{\"x\":{\"terms\":{\"field\":\"$f\"}}}}"
done
curl -s -X DELETE "$OSURL/sales" >/dev/null
```

```text
--- stats on price
{"aggregations":{"s":{"count":7,"min":10.0,"max":120.0,"avg":45.285714285714285,"sum":317.0}}}
--- distinct cities
{"aggregations":{"u":{"value":3}}}
--- terms on city
{"aggregations":{"c":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"Oslo","doc_count":3},{"key":"Riga","doc_count":3},{"key":"Bern","doc_count":1}]}}}
--- terms, size 1
{"aggregations":{"c":{"doc_count_error_upper_bound":0,"sum_other_doc_count":4,"buckets":[{"key":"Oslo","doc_count":3}]}}}
--- range buckets on price
{"aggregations":{"r":{"buckets":[{"key":"*-30.0","to":30.0,"doc_count":3},{"key":"30.0-100.0","from":30.0,"to":100.0,"doc_count":2},{"key":"100.0-*","from":100.0,"doc_count":2}]}}}
--- date_histogram by month
{"aggregations":{"h":{"buckets":[{"key_as_string":"2026-01","key":1767225600000,"doc_count":3},{"key_as_string":"2026-02","key":1769904000000,"doc_count":0},{"key_as_string":"2026-03","key":1772323200000,"doc_count":4}]}}}
--- revenue per city, top product
{"aggregations":{"c":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"Oslo","doc_count":3,"rev":{"value":182.0},"top":{"doc_count_error_upper_bound":0,"sum_other_doc_count":2,"buckets":[{"key":"desk","doc_count":1}]}},{"key":"Bern","doc_count":1,"rev":{"value":120.0},"top":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"desk","doc_count":1}]}},{"key":"Riga","doc_count":3,"rev":{"value":100.0},"top":{"doc_count_error_upper_bound":0,"sum_other_doc_count":1,"buckets":[{"key":"mug","doc_count":2}]}}]}}}
--- query narrows the aggregation, global ignores it
{"aggregations":{"all":{"doc_count":7,"a":{"value":45.285714285714285}},"a":{"value":16.666666666666668}}}
--- terms on tags, missing
{"aggregations":{"t":{"doc_count_error_upper_bound":0,"sum_other_doc_count":0,"buckets":[{"key":"a","doc_count":3},{"key":"b","doc_count":2},{"key":"none","doc_count":2},{"key":"c","doc_count":1}]}}}
--- aggregating a dynamically mapped text field
terms on note: HTTP 400
terms on note.keyword: HTTP 200
```

### Walkthrough

- `stats` returned in one query `count` 7, `min` 10, `max` 120, `avg` ≈ 45.29 and `sum` 317; `cardinality` — 3 distinct cities (an approximate count, exact on small volumes).
- `terms` on `city` returned the buckets Oslo 3, Riga 3, Bern 1. With `size: 1` one bucket remained and `sum_other_doc_count = 4` shows how many documents did not get into the result: `terms` does not return all values.
- In `range` the value `from` belongs to the bucket and `to` does not: the price 30 went into "30–100" so the buckets gave 3, 2 and 2.
- `date_histogram` by months created an empty bucket `2026-02` with `doc_count: 0` too: a chart needs continuous intervals.
- Nested aggregations: inside each city the revenue `rev` (`price × qty` by a script), buckets are ordered by it (Oslo 182, Bern 120, Riga 100) and `top` shows the most frequent product of the city.
- The query `city = Riga` narrowed the aggregation: the average is 16.67 while `global` ignored the query and gave 45.29 over all 7 documents.
- The sum of buckets by `tags` is 8 for 7 documents: a document with two tags went into two buckets; `missing: none` collected documents without a tag (an empty array counts as no value).
- Aggregation by the `text` field `note` is `HTTP 400` and by `note.keyword` it is `200`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a summary over large data, facets in a catalogue | OpenSearch aggregations | exporting documents and computing in the application |
| the number of unique values | `cardinality` (approximate) | `terms` with a large `size` |
| a chart over time | `date_histogram` | `terms` on a string with a date |
| exact financial totals | a relational database (`GROUP BY`) | aggregations: `cardinality` and `terms` are approximate on large volumes |
| how many documents with each value | `terms` on `keyword` | `terms` on `text` |

Comparison with analogues: in [PostgreSQL](../../../postgresql/overview.en.md) the same is done by `GROUP BY` with exact totals and transactional consistency while OpenSearch is faster on large volumes and can give facets together with a full-text query; for analytics over billions of rows [ClickHouse](../../../clickhouse/overview.en.md) was created.

## Try it yourself

1. Compute `sum` over `qty`. What value is obtained?
2. Run `terms` on `city` with `size: 2`. What is `sum_other_doc_count`?
3. Why in `terms` on `tags` is the sum of `doc_count` greater than the number of documents?

<details>
<summary>Answers</summary>

1. 13: 2 + 1 + 5 + 1 + 1 + 2 + 1.
2. 1: Oslo and Riga (3 documents each) got into the result and Bern with one document stayed outside.
3. A document with the array of tags `["a", "b"]` goes into two buckets at once; in the scenario the sum is 8 for 7 documents (including 2 documents without tags in the bucket `none`).

</details>

## Common beginner mistakes

- Aggregating on `text`: a 400 error; a `keyword` field is needed.
- Assuming `terms` returned every value.
- Expecting `post_filter` to narrow aggregations (it is applied after them).

## Summary

- Aggregations compute summaries on the server; `size: 0` turns off the output of documents.
- Metrics (`stats`, `sum`, `cardinality`) give numbers, buckets (`terms`, `range`, `date_histogram`) group; buckets nest into each other.
- `terms` returns the top (`size`, 10 by default): the remainder is visible in `sum_other_doc_count`.
- A query narrows aggregations and `global` ignores it; a document with an array goes into several buckets.
- Aggregation is possible by `keyword`, numbers and dates but not by `text`.

**Next:** all the examples worked on seven documents. How to write millions of documents quickly and safely — in [module 05](../05-indexing-at-scale/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Search queries](../03-search-queries/basics.en.md)

## Sources

- [Aggregations](https://docs.opensearch.org/latest/aggregations/)
- [Terms aggregation](https://docs.opensearch.org/latest/aggregations/bucket/terms/)
- [Date histogram](https://docs.opensearch.org/latest/aggregations/bucket/date-histogram/)
