---
title: "Practicum: Ingest pipelines"
lang: en
track: opensearch
kind: module
doc: practice
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Ingest pipelines

🌐 [Русский](practice.ru.md) · **English**

Log lines are parsed into fields as they are written. The pipeline is tried on samples first, then applied, and bad lines are not lost.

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

## Part 1. A trial on samples

```bash
PIPE='{"description":"parse access lines","processors":[{"grok":{"field":"message","patterns":["%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"]}},{"lowercase":{"field":"method"}},{"remove":{"field":"message"}}]}'
os POST '/_ingest/pipeline/_simulate?filter_path=docs.doc._source,docs.error.reason' "{\"pipeline\":$PIPE,\"docs\":[{\"_source\":{\"message\":\"10.0.0.5 GET /api/items 200 12\"}},{\"_source\":{\"message\":\"garbage\"}}]}"
```

```text
{"docs":[{"doc":{"_source":{"path":"/api/items","method":"get","ms":12,"client":"10.0.0.5","status":200}}},{"error":{"reason":"Provided Grok expressions do not …
```

**Check:** the first line was parsed into fields with numbers, the second gave an error. Nothing was written to an index.

## Part 2. A pipeline for an index

```bash
os PUT /_ingest/pipeline/access "$PIPE"
os PUT /logs '{"settings":{"number_of_replicas":0,"default_pipeline":"access"}}'
os POST '/logs/_doc?refresh=true&filter_path=result' '{"message":"10.0.0.7 POST /api/orders 500 840"}'
os GET '/logs/_search?filter_path=hits.hits._source' '{"query":{"range":{"status":{"gte":500}}}}'
os POST /logs/_doc '{"message":"garbage"}' | why
```

```text
{"acknowledged":true}
{"acknowledged":true,"shards_acknowledged":true,"index":"logs"}
{"result":"created"}
{"hits":{"hits":[{"_source":{"path":"/api/orders","method":"post","ms":840,"client":"10.0.0.7","status":500}}]}}
Provided Grok expressions do not match field value: [garbage]
```

**Check:** `default_pipeline` was applied by itself, and `status` is a number. The bad line was refused, and without error handling it is lost.

## Part 3. Bad lines aside

```bash
SAFE="${PIPE%\}},\"on_failure\":[{\"set\":{\"field\":\"error\",\"value\":\"{{_ingest.on_failure_message}}\"}},{\"set\":{\"field\":\"_index\",\"value\":\"logs-failed\"}}]}"
os PUT /_ingest/pipeline/access "$SAFE"
os POST '/logs/_doc?refresh=true&filter_path=_index,result' '{"message":"garbage"}'
os GET '/logs-failed/_search?filter_path=hits.hits._source'
```

```text
{"acknowledged":true}
{"_index":"logs-failed","result":"created"}
{"hits":{"hits":[{"_source":{"message":"garbage","error":"Provided Grok expressions do not match field value: [garbage]"}}]}}
```

**Check:** the line is kept in `logs-failed` with the reason: it can be parsed after the pattern is fixed.

## Part 4. A condition and a calculation

```bash
os PUT /_ingest/pipeline/orders '{"processors":[{"script":{"source":"ctx.total = ctx.price * ctx.qty"}},{"set":{"field":"big","value":true,"if":"ctx.total >= 100"}},{"set":{"field":"received","value":"{{_ingest.timestamp}}"}}]}'
os PUT '/orders/_doc/1?pipeline=orders&filter_path=result' '{"price":60,"qty":2}'
os PUT '/orders/_doc/2?pipeline=orders&refresh=true&filter_path=result' '{"price":5,"qty":2}'
os GET '/orders/_search?filter_path=hits.hits._source' | sed -E 's/"received":"[^"]*"/"received":"<time>"/g'
```

```text
{"acknowledged":true}
{"result":"created"}
{"result":"created"}
{"hits":{"hits":[{"_source":{"big":true,"total":120,"price":60,"qty":2,"received":"<time>"}},{"_source":{"total":10,"price":5,"qty":2,"received":"<time>"}}]}}
```

## Part 5. Processing again

Old documents go through a new pipeline while being copied.

```bash
os POST '/raw/_doc?refresh=true&filter_path=result' '{"message":"10.0.0.9 GET /old 404 3"}'
os POST '/_reindex?refresh=true&filter_path=created' '{"source":{"index":"raw"},"dest":{"index":"logs2","pipeline":"access"}}'
os GET '/logs2/_search?filter_path=hits.hits._source'
os GET '/_nodes/stats/ingest?filter_path=nodes.*.ingest.pipelines.access.count,nodes.*.ingest.pipelines.access.failed' | grep -oE '"(count|failed)":[0-9]+'
```

```text
{"result":"created"}
{"created":1}
{"hits":{"hits":[{"_source":{"path":"/old","method":"get","ms":3,"client":"10.0.0.9","status":404}}]}}
"count":4
"failed":1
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
