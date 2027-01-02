---
title: "Practicum: Vector and hybrid search"
lang: en
track: opensearch
kind: module
doc: practice
slug: 09-vector-search
part: 2
tags: [vector-search, knn, embeddings, hybrid-search, hnsw]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Vector and hybrid search

🌐 [Русский](practice.ru.md) · **English**

Products are described with three numbers instead of real model vectors, which shows why the nearest ones are what they are. Then a filter and a combination with word search are added.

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

## Part 1. An index with vectors

The numbers mean "electronics", "furniture", "food".

```bash
os PUT /items '{"settings":{"index.knn":true,"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"title":{"type":"text"},"category":{"type":"keyword"},"price":{"type":"integer"},"v":{"type":"knn_vector","dimension":3,"space_type":"l2","method":{"name":"hnsw","engine":"lucene"}}}}}'
bulk items <<'EOT'
{"index":{"_id":"1"}}
{"title":"wireless mouse","category":"tech","price":20,"v":[0.9,0.1,0.0]}
{"index":{"_id":"2"}}
{"title":"wired keyboard","category":"tech","price":35,"v":[0.7,0.3,0.0]}
{"index":{"_id":"3"}}
{"title":"office chair","category":"furniture","price":120,"v":[0.0,0.9,0.1]}
{"index":{"_id":"4"}}
{"title":"standing desk","category":"furniture","price":300,"v":[0.1,0.8,0.2]}
{"index":{"_id":"5"}}
{"title":"coffee beans","category":"food","price":15,"v":[0.0,0.1,0.9]}
{"index":{"_id":"6"}}
{"title":"mouse pad","category":"tech","price":8,"v":[0.8,0.2,0.1]}
EOT
near() { docker exec -i os-practice curl -s "localhost:9200/items/_search?format=yaml&filter_path=hits.hits._score,hits.hits._source.title${2}" -H 'Content-Type: application/json' -d "$1" | tr -d '\n' | sed 's/- _score:/\n_score:/g; s/_source: *//g; s/hits: *//g; s/---//' | tail -n +2 | tr -s ' "' ' '; echo; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"items"}
      1 "errors":false
      6 "status":201
```

## Part 2. The nearest

```bash
near '{"size":3,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3}}}}'
awk 'BEGIN{d=(0.9-0.85)^2+(0.1-0.15)^2; printf "1/(1+distance^2) for the mouse = %.4f\n", 1/(1+d)}'
```

```text
_score: 0.99502486 title: wireless mouse
_score: 0.9852217 title: mouse pad
_score: 0.95693785 title: wired keyboard
1/(1+distance^2) for the mouse = 0.9950
```

**Check:** the score is `1 / (1 + distance²)`: the one calculated by hand matches the answer.

## Part 3. A filter

```bash
near '{"size":3,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3,"filter":{"range":{"price":{"lte":15}}}}}}}'
near '{"size":3,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3}}},"post_filter":{"range":{"price":{"lte":15}}}}'
```

```text
_score: 0.9852217 title: mouse pad
_score: 0.39447734 title: coffee beans
_score: 0.9852217 title: mouse pad
```

**Check:** the filter inside `knn` found everything suitable; `post_filter` thinned out the three already found, so there are fewer answers.

## Part 4. A wrong dimension

```bash
os PUT /items/_doc/7 '{"title":"bad","v":[1,2]}' | why
```

```text
failed to parse field [v] of type [knn_vector] in document with id '7'. Preview of field's value: 'null'
```

## Part 5. Words and meaning together

A pipeline brings the scores of two queries to one scale and adds them with weights.

```bash
os PUT /_search/pipeline/hybrid '{"phase_results_processors":[{"normalization-processor":{"normalization":{"technique":"min_max"},"combination":{"technique":"arithmetic_mean","parameters":{"weights":[0.3,0.7]}}}}]}'
near '{"size":4,"query":{"match":{"title":"mouse"}}}'
near '{"size":4,"query":{"hybrid":{"queries":[{"match":{"title":"mouse"}},{"knn":{"v":{"vector":[0.75,0.25,0.0],"k":4}}}]}}}' '&search_pipeline=hybrid'
```

```text
{"acknowledged":true}
_score: 0.46800882 title: wireless mouse
_score: 0.46800882 title: mouse pad
_score: 0.9839837 title: mouse pad
_score: 0.937774 title: wireless mouse
_score: 0.7 title: wired keyboard
_score: 7.0000003E-4 title: standing desk
```

**Check:** the word search missed the keyboard, while the combined list has it: its vector is close.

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
