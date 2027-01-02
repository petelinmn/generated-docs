---
title: "Practicum: Relevance"
lang: en
track: opensearch
kind: module
doc: practice
slug: 06-relevance-tuning
part: 2
tags: [relevance, bm25, boosting, function-score, synonyms]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Relevance

🌐 [Русский](practice.ru.md) · **English**

The order of results is changed step by step: field weights, synonyms, freshness and popularity. Each time the list is compared before and after, and at the end the quality is measured with a number.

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
os PUT /art '{"settings":{"number_of_shards":1,"number_of_replicas":0,"analysis":{"filter":{"syn":{"type":"synonym_graph","synonyms":["laptop, notebook computer"]}},"analyzer":{"with_syn":{"type":"custom","tokenizer":"standard","filter":["lowercase","syn"]}}}},"mappings":{"properties":{"title":{"type":"text"},"body":{"type":"text"},"views":{"type":"integer"},"published":{"type":"date"}}}}'
bulk art <<'EOT'
{"index":{"_id":"1"}}
{"title":"Search engines","body":"search search search","views":10,"published":"2026-11-01"}
{"index":{"_id":"2"}}
{"title":"Search","body":"a long article about many things where search appears just once among lots of other words here","views":900,"published":"2026-11-20"}
{"index":{"_id":"3"}}
{"title":"Cooking","body":"search for the best recipe","views":5000,"published":"2025-01-01"}
{"index":{"_id":"4"}}
{"title":"Laptop review","body":"the laptop is fine","views":50,"published":"2026-11-20"}
{"index":{"_id":"5"}}
{"title":"Notebook computer deals","body":"cheap notebook computer","views":70,"published":"2026-10-01"}
EOT
rank() { docker exec -i os-practice curl -s "localhost:9200/art/_search?format=yaml&filter_path=hits.hits._score,hits.hits._source.title" -H 'Content-Type: application/json' -d "$1" | tr -d '\n' | sed 's/- _score:/\n_score:/g; s/_source: *//g; s/hits: *//g; s/---//' | tail -n +2 | tr -s ' "' ' '; echo; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"art"}
      1 "errors":false
      5 "status":201
```

## Part 1. What the score is made of

```bash
rank '{"query":{"match":{"body":"search"}}}'
os GET '/art/_explain/2?format=yaml&filter_path=explanation.details.details.value,explanation.details.details.description' '{"query":{"match":{"body":"search"}}}' | grep -E 'description|value' | tr -d '\n' | sed 's/- value/\nvalue/g' | grep -E 'idf|tf,' | tr -s ' '
```

```text
_score: 0.43445563 title: Search engines
_score: 0.2690778 title: Cooking
_score: 0.14604476 title: Search
value: 0.5389965 description: "idf, computed as log(1 + (N - n + 0.5) / (n + 0.5)) from:"
value: 0.2709568 description: "tf, computed as freq / (freq + k1 * (1 - b + b * dl / avgdl))\
```

**Check:** a frequent word in a short text weighs more than a single word in a long one.

## Part 2. Field weight

```bash
rank '{"query":{"multi_match":{"query":"search","fields":["title","body"]}}}'
rank '{"query":{"multi_match":{"query":"search","fields":["title^5","body"]}}}'
```

```text
_score: 0.48637152 title: Search
_score: 0.43445563 title: Search engines
_score: 0.2690778 title: Cooking
_score: 2.4318576 title: Search
_score: 1.9031928 title: Search engines
_score: 0.2690778 title: Cooking
```

**Check:** the order is the same, but the lead of the articles with the word in the title over `Cooking`, where the word is only in the text, grew from 1.8 to 9 times.

## Part 3. Synonyms

```bash
rank '{"query":{"match":{"title":"laptop"}}}'
rank '{"query":{"match":{"title":{"query":"laptop","analyzer":"with_syn"}}}}'
```

```text
_score: 0.60273665 title: Laptop review
_score: 0.9902103 title: Notebook computer deals
_score: 0.60273665 title: Laptop review
```

**Check:** the query `laptop` also found `Notebook computer`. Synonyms are applied to the query, so no reindexing is needed.

## Part 4. Popularity and freshness

```bash
rank '{"query":{"function_score":{"query":{"match":{"body":"search"}},"field_value_factor":{"field":"views","modifier":"log1p"}}}}'
rank '{"query":{"function_score":{"query":{"match":{"body":"search"}},"functions":[{"gauss":{"published":{"origin":"2026-11-25","scale":"30d","decay":0.5}}}]}}}'
```

```text
_score: 0.9953341 title: Cooking
_score: 0.45243892 title: Search engines
_score: 0.43152207 title: Search
_score: 0.2787958 title: Search engines
_score: 0.1432597 title: Search
_score: 0.0 title: Cooking
```

**Check:** by views the cooking article came first, by freshness it went down with almost a zero score. One factor easily outweighs the meaning of the query, so its effect is limited.

## Part 5. Measuring quality

For the query the useful documents are marked beforehand: 1 and 2. `_rank_eval` computes what share of the first two answers is useful.

```bash
quality() { os GET '/art/_rank_eval?filter_path=metric_score' '{"requests":[{"id":"q1","request":{"query":'"$1"'},"ratings":[{"_index":"art","_id":"1","rating":1},{"_index":"art","_id":"2","rating":1}]}],"metric":{"precision":{"k":2,"relevant_rating_threshold":1}}}'; }
quality '{"match":{"body":"search"}}'
quality '{"multi_match":{"query":"search","fields":["title^5","body"]}}'
```

```text
{"metric_score":0.5}
{"metric_score":1.0}
```

**Check:** the title weight raised precision to 1: the change is confirmed by a number, not by an impression.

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
