---
title: "Practicum: Mappings and text analysis"
lang: en
track: opensearch
kind: module
doc: practice
slug: 02-mappings-and-analysis
part: 1
tags: [mapping, analyzer, inverted-index, text-keyword, nested, dynamic-mapping]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Mappings and text analysis

🌐 [Русский](practice.ru.md) · **English**

Text is turned into the terms that searches look for. Here it is visible which terms came out, how `text` differs from `keyword`, and how to fix a wrong field type.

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

## Part 1. Analyzers

```bash
terms() { os GET '/_analyze?filter_path=tokens.token' "{\"analyzer\":\"$1\",\"text\":\"$2\"}" | grep -oE '"token":"[^"]*"' | cut -d'"' -f4 | tr '\n' ' '; echo; }
terms standard 'The QUICK brown-foxes, 2 jumped!'
terms english  'The QUICK brown-foxes, 2 jumped!'
terms whitespace 'The QUICK brown-foxes, 2 jumped!'
terms keyword  'The QUICK brown-foxes, 2 jumped!'
```

```text
the quick brown foxes 2 jumped
quick brown fox 2 jump
The QUICK brown-foxes, 2 jumped!
The QUICK brown-foxes, 2 jumped!
```

**Check:** `english` dropped `The` and cut words to their stems, `keyword` kept the whole string.

## Part 2. Guessed types

```bash
os PUT '/d/_doc/1?refresh=true&filter_path=result' '{"title":"Hello World","n":5,"price":"42","day":"2026-01-15","list":[1,2]}'
os GET '/d/_mapping' | grep -oE '"[a-z]+":\{"type":"[a-z]+"' | sed 's/{"type":/ /'
```

```text
{"result":"created"}
"day": "date"
"list": "long"
"n": "long"
"price": "text"
"keyword": "keyword"
"title": "text"
"keyword": "keyword"
```

**Check:** the number in quotes became `text`: a range over such a "price" compares strings.

## Part 3. text and keyword

```bash
count() { os GET '/d/_count?filter_path=count' "{\"query\":$1}"; }
count '{"term":{"title":"Hello World"}}'                     # 0: the index holds hello and world
count '{"term":{"title.keyword":"Hello World"}}'             # 1: the exact string
count '{"match":{"title":"WORLD"}}'                          # 1: the query is analyzed too
```

```text
{"count":0}
{"count":1}
{"count":1}
```

## Part 4. An explicit mapping

```bash
os PUT /goods '{"settings":{"number_of_replicas":0},"mappings":{"dynamic":"strict","properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},"price":{"type":"double"},"created":{"type":"date"}}}}'
os PUT '/goods/_doc/1?refresh=true&filter_path=result' '{"name":"Blue Mugs","price":12.5,"created":"2026-01-15"}'
os PUT /goods/_doc/2 '{"name":"Pen","colour":"red"}' | why
os PUT /goods/_doc/3 '{"name":"Pen","price":"cheap"}' | why
os GET '/goods/_search?filter_path=hits.hits._source.name' '{"query":{"match":{"name":"mug"}}}'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"goods"}
{"result":"created"}
mapping set to strict, dynamic introduction of [colour] within [_doc] is not allowed
failed to parse field [price] of type [double] in document with id '3'. Preview of field's value: 'cheap'
{"hits":{"hits":[{"_source":{"name":"Blue Mugs"}}]}}
```

**Check:** `strict` refused the unknown field, the wrong price failed too, and `mug` found `Mugs` thanks to the `english` analyzer.

## Part 5. Changing a field type

The type of an existing field cannot be changed. A new index is created and the documents are copied.

```bash
os PUT /d/_mapping '{"properties":{"price":{"type":"double"}}}' | why
os PUT /d2 '{"mappings":{"properties":{"price":{"type":"double"}}}}'
os POST '/_reindex?refresh=true&filter_path=created,failures' '{"source":{"index":"d"},"dest":{"index":"d2"}}'
os GET '/d2/_count?filter_path=count' '{"query":{"range":{"price":{"gt":5}}}}'
```

```text
mapper [price] cannot be changed from type [text] to [double]
{"acknowledged":true,"shards_acknowledged":true,"index":"d2"}
{"created":1,"failures":[]}
{"count":1}
```

**Check:** in `d2` the price range works: the string `"42"` became a number.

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
