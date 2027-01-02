---
title: "Practicum: OpenSearch basics"
lang: en
track: opensearch
kind: module
doc: practice
slug: 01-opensearch-basics
part: 1
tags: [opensearch, index, document, shard, replica, refresh, bulk, optimistic-concurrency]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: OpenSearch basics

🌐 [Русский](practice.ru.md) · **English**

The first index, document and search, all with plain HTTP requests. On the way it shows what an update does and why a new document is not found at once.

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

## Part 1. An index and a document

```bash
os PUT /products '{"settings":{"number_of_shards":1,"number_of_replicas":0}}'
os PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":12.5}'
os PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":13}'
os GET /products/_source/1
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"products"}
{"_version":1,"result":"created"}
{"_version":2,"result":"updated"}
{"name":"Blue mug","price":13}
```

**Check:** the first request answered `created`, the second `updated` with a higher `_version`: the document was replaced as a whole.

## Part 2. A partial update and a delete

```bash
os POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14}}'
os POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14}}'
os DELETE '/products/_doc/1?filter_path=result'
os GET '/products/_doc/1?filter_path=found'
```

```text
{"_version":3,"result":"updated"}
{"_version":3,"result":"noop"}
{"result":"deleted"}
{"found":false}
```

**Check:** repeating the same change gave `noop`: nothing was written.

## Part 3. Search

```bash
bulk products <<'EOT'
{"index":{"_id":"1"}}
{"name":"Blue mug","price":12.5}
{"index":{"_id":"2"}}
{"name":"Red mug","price":9}
{"index":{"_id":"3"}}
{"name":"Blue pen","price":2}
EOT
os GET '/products/_search?q=name:mug&filter_path=hits.total.value,hits.hits._source'
os GET '/products/_search?filter_path=hits.hits._id,hits.hits._score' '{"query":{"match":{"name":"blue mug"}}}'
```

```text
      1 "errors":false
      3 "status":201
{"hits":{"total":{"value":2},"hits":[{"_source":{"name":"Blue mug","price":12.5}},{"_source":{"name":"Red mug","price":9}}]}}
{"hits":{"hits":[{"_id":"1","_score":0.21923822},{"_id":"2","_score":0.10961911},{"_id":"3","_score":0.10961911}]}}
```

**Check:** the two-word query found all three documents: one matching word is enough, but the document with both comes first.

## Part 4. Why a document is not visible at once

Search sees documents after an index refresh, usually once a second. Reading by id sees them at once.

```bash
os PUT /products/_settings '{"index":{"refresh_interval":"-1"}}'
os PUT '/products/_doc/4?filter_path=result' '{"name":"Green mug","price":10}'
os GET '/products/_count?q=name:green&filter_path=count'
os GET '/products/_source/4'
os POST '/products/_refresh?filter_path=_shards.failed'
os GET '/products/_count?q=name:green&filter_path=count'
```

```text
{"acknowledged":true}
{"result":"created"}
{"count":0}
{"name":"Green mug","price":10}
{"_shards":{"failed":0}}
{"count":1}
```

**Check:** before `_refresh` the search found nothing, although `GET` by id already returned the document.

## Part 5. The state of the node

```bash
os GET '/_cat/indices?v&h=health,index,pri,rep,docs.count'
os GET '/_cat/nodes?v&h=name,heap.percent,node.role' | sed -E 's/^[0-9a-f]{12}/<node>/'
```

```text
health index    pri rep docs.count
green  products   1   0          4
name         heap.percent node.role
<node>           30 dimr
```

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
