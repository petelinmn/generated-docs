---
title: "Practicum: Aggregations"
lang: en
track: opensearch
kind: module
doc: practice
slug: 04-aggregations
part: 1
tags: [aggregations, buckets, metrics, cardinality, composite-aggregation]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Aggregations

🌐 [Русский](practice.ru.md) · **English**

Summaries are built over a sales table: by city, by month, nested ones, and ones calculated over other results.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and about 1.5 GB of free memory are needed. The node runs in its own `os-practice` container with no published ports and security turned off: such a node is for learning only.

```bash
docker run -d --name os-practice -e discovery.type=single-node -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
os() { docker exec -i os-practice curl -s -X "$1" "localhost:9200$2" -H 'Content-Type: application/json' ${3:+-d "$3"}; echo; }
bulk() { docker exec -i os-practice curl -s -X POST "localhost:9200/$1/_bulk?refresh=true&filter_path=errors,items.*.status" -H 'Content-Type: application/x-ndjson' --data-binary @- | grep -oE '"errors":[a-z]+|"status":[0-9]+' | sort | uniq -c; }
why() { grep -oE '"reason":"[^"]*' | head -1 | cut -d'"' -f4 | cut -c1-140; }
until os GET '/_cluster/health?filter_path=status' | grep -qE 'green|yellow'; do sleep 2; done
os GET '/?filter_path=version.number'
```

```text
{
  "version" : {
    "number" : "3.10.1"
  }
}
```

The `os` function sends a request: a method, a path and a body. The `bulk` function loads a batch of documents and prints how many were accepted, and `why` keeps only the reason of an error answer. The `filter_path` parameter keeps only the named fields in the answer.

```bash
os PUT /sales '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"city":{"type":"keyword"},"product":{"type":"keyword"},"price":{"type":"double"},"qty":{"type":"integer"},"day":{"type":"date"}}}}'
{ while read -r city product price qty day; do echo '{"index":{}}'; echo "{\"city\":\"$city\",\"product\":\"$product\",\"price\":$price,\"qty\":$qty,\"day\":\"$day\"}"; done <<'EOT'
Riga mug 10 2 2026-01-05
Riga lamp 30 1 2026-01-20
Riga mug 10 5 2026-03-02
Oslo mug 12 1 2026-01-11
Oslo desk 100 1 2026-03-15
Oslo lamp 35 2 2026-03-16
Bern desk 120 1 2026-03-30
EOT
} | bulk sales
agg() { docker exec -i os-practice curl -s "localhost:9200/sales/_search?size=0&format=yaml&filter_path=aggregations" -H 'Content-Type: application/json' -d "$1" | grep -vE '^---|^aggregations|doc_count_error|sum_other|buckets:|  key: [0-9]{12}' | tr -d '"'; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"sales"}
      1 "errors":false
      7 "status":201
```

## Part 1. Numbers

```bash
agg '{"aggs":{"price":{"stats":{"field":"price"}},"cities":{"cardinality":{"field":"city"}}}}'
```

```text
  cities:
    value: 3
  price:
    count: 7
    min: 10.0
    max: 120.0
    avg: 45.285714285714285
    sum: 317.0
```

## Part 2. Groups

```bash
agg '{"aggs":{"by_city":{"terms":{"field":"city"},"aggs":{"items":{"sum":{"field":"qty"}}}}}}'
agg '{"aggs":{"by_city":{"terms":{"field":"city","order":{"items":"desc"}},"aggs":{"items":{"sum":{"field":"qty"}}}}}}' | grep key
```

```text
  by_city:
    - key: Oslo
      doc_count: 3
      items:
        value: 4.0
    - key: Riga
      doc_count: 3
      items:
        value: 8.0
    - key: Bern
      doc_count: 1
      items:
        value: 1.0
    - key: Riga
    - key: Oslo
    - key: Bern
```

**Check:** by default groups are ordered by the number of documents; in the second answer by the `items` sum.

## Part 3. Months

```bash
agg '{"aggs":{"by_month":{"date_histogram":{"field":"day","calendar_interval":"month","format":"yyyy-MM"}}}}'
```

```text
  by_month:
    - key_as_string: 2026-01
      doc_count: 3
    - key_as_string: 2026-02
      doc_count: 0
    - key_as_string: 2026-03
      doc_count: 4
```

**Check:** there were no sales in February, but the bucket exists, with zero: a chart does not lose the month.

## Part 4. A filter and a summary

The query limits documents for aggregations, `post_filter` only for the list of hits.

```bash
agg '{"query":{"term":{"product":"mug"}},"aggs":{"by_city":{"terms":{"field":"city"}}}}'
agg '{"post_filter":{"term":{"product":"mug"}},"aggs":{"by_product":{"terms":{"field":"product"}}}}'
```

```text
  by_city:
    - key: Riga
      doc_count: 2
    - key: Oslo
      doc_count: 1
  by_product:
    - key: mug
      doc_count: 3
    - key: desk
      doc_count: 2
    - key: lamp
      doc_count: 2
```

**Check:** with `post_filter` the summary counts all products: that is how a shop shows a number next to each filter.

## Part 5. A calculation over a summary

```bash
agg '{"aggs":{"by_month":{"date_histogram":{"field":"day","calendar_interval":"month","format":"yyyy-MM"},"aggs":{"items":{"sum":{"field":"qty"}},"running":{"cumulative_sum":{"buckets_path":"items"}}}},"best":{"max_bucket":{"buckets_path":"by_month>items"}}}}' | grep -vE '^ +(key_as|doc)' 
```

```text
  by_month:
    - key_as_string: 2026-01
      items:
        value: 4.0
      running:
        value: 4.0
    - key_as_string: 2026-02
      items:
        value: 0.0
      running:
        value: 4.0
    - key_as_string: 2026-03
      items:
        value: 9.0
      running:
        value: 13.0
  best:
    value: 9.0
    keys:
    - 2026-03
```

## Part 6. An aggregation over text

```bash
os PUT '/notes/_doc/1?refresh=true&filter_path=result' '{"tag":"red mug"}'
os GET '/notes/_search?size=0' '{"aggs":{"t":{"terms":{"field":"tag"}}}}' | why
os GET '/notes/_search?size=0&filter_path=aggregations.t.buckets.key' '{"aggs":{"t":{"terms":{"field":"tag.keyword"}}}}'
```

```text
{"result":"created"}
Text fields are not optimised for operations that require per-document field data like aggregations and sorting, so these operations are dis
{"aggregations":{"t":{"buckets":[{"key":"red mug"}]}}}
```

**Check:** grouping by a `text` field is refused; `keyword` is for that.

## Cleaning up

```bash
docker rm -f -v os-practice
```

```text
os-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
