---
title: "Practicum: Search queries"
lang: en
track: opensearch
kind: module
doc: practice
slug: 03-search-queries
part: 1
tags: [query-dsl, full-text-search, bool-query, relevance, bm25, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Practicum: Search queries

🌐 [Русский](practice.ru.md) · **English**

Queries to a shop catalogue: words, filters, both together, typos, sorting and pages.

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
os PUT /shop '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},"description":{"type":"text","analyzer":"english"},"category":{"type":"keyword"},"price":{"type":"double"},"stock":{"type":"integer"}}}}'
bulk shop <<'EOT'
{"index":{"_id":"1"}}
{"name":"Wireless Mouse","description":"Ergonomic mouse with silent buttons","category":"electronics","price":25,"stock":10}
{"index":{"_id":"2"}}
{"name":"Wired Keyboard","description":"Mechanical keyboard","category":"electronics","price":70,"stock":0}
{"index":{"_id":"3"}}
{"name":"Wireless Keyboard","description":"Compact and quiet, works with a mouse","category":"electronics","price":55,"stock":3}
{"index":{"_id":"4"}}
{"name":"Coffee Mug","description":"Ceramic mug for coffee and tea","category":"kitchen","price":9.5,"stock":100}
{"index":{"_id":"5"}}
{"name":"Mouse Pad","description":"Soft pad","category":"accessories","price":7,"stock":50}
EOT
find() { docker exec -i os-practice curl -s "localhost:9200/shop/_search?format=yaml&filter_path=hits.hits._score,hits.hits._source.name,hits.hits._source.price" -H 'Content-Type: application/json' -d "$1" | tr -d '\n' | sed 's/- _score:/\n_score:/g; s/_source: *//g; s/hits: *//g; s/---//' | tail -n +2 | tr -s ' "' ' '; echo; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"shop"}
      1 "errors":false
      5 "status":201
```

The `find` function prints one line per document: the score, the name and the price.

## Part 1. Words

```bash
find '{"query":{"match":{"name":"wireless mouse"}}}'
find '{"query":{"match":{"name":{"query":"wireless mouse","operator":"and"}}}}'
find '{"query":{"multi_match":{"query":"mouse","fields":["name^3","description"]}}}'
```

```text
_score: 0.7958806 name: Wireless Mouse price: 25
_score: 0.3979403 name: Wireless Keyboard price: 55
_score: 0.3979403 name: Mouse Pad price: 7
_score: 0.7958806 name: Wireless Mouse price: 25
_score: 1.193821 name: Wireless Mouse price: 25
_score: 1.193821 name: Mouse Pad price: 7
_score: 0.361018 name: Wireless Keyboard price: 55
```

**Check:** by default any document with one of the words matches, with `and` both are needed. The `^3` weight put matches in the name above a match in the description.

## Part 2. Filters

```bash
find '{"query":{"bool":{"filter":[{"term":{"category":"electronics"}},{"range":{"price":{"lte":60}}}]}}}'
find '{"query":{"bool":{"must":{"match":{"name":"keyboard"}},"filter":{"range":{"stock":{"gt":0}}},"must_not":{"term":{"category":"kitchen"}}}}}'
```

```text
_score: 0.0 name: Wireless Mouse price: 25
_score: 0.0 name: Wireless Keyboard price: 55
_score: 0.3979403 name: Wireless Keyboard price: 55
```

**Check:** filters alone give a score of 0: they answer "yes or no". In the second query the words gave a score, and the filter removed the product out of stock.

## Part 3. Typos and word beginnings

```bash
find '{"query":{"match":{"name":{"query":"keybord","fuzziness":"AUTO"}}}}'
find '{"query":{"match_phrase_prefix":{"name":"wireless k"}}}'
```

```text
_score: 0.3410917 name: Wired Keyboard price: 70
_score: 0.3410917 name: Wireless Keyboard price: 55
_score: 0.7958806 name: Wireless Keyboard price: 55
```

## Part 4. Sorting and pages

```bash
find '{"query":{"match_all":{}},"sort":[{"price":"desc"}],"size":2}'
find '{"query":{"match_all":{}},"sort":[{"price":"desc"}],"size":2,"from":2}'
os GET '/shop/_search?filter_path=hits.hits.sort' '{"query":{"match_all":{}},"sort":[{"price":"desc"},{"name.raw":"asc"}],"size":2}'
find '{"query":{"match_all":{}},"sort":[{"price":"desc"},{"name.raw":"asc"}],"size":2,"search_after":[55,"Wireless Keyboard"]}'
```

```text
_score: null name: Wired Keyboard price: 70
_score: null name: Wireless Keyboard price: 55
_score: null name: Wireless Mouse price: 25
_score: null name: Coffee Mug price: 9.5
{"hits":{"hits":[{"sort":[70.0,"Wired Keyboard"]},{"sort":[55.0,"Wireless Keyboard"]}]}}
_score: null name: Wireless Mouse price: 25
_score: null name: Coffee Mug price: 9.5
```

**Check:** `from` and `search_after` gave the same second page. `search_after` takes the `sort` values of the last document and does not get more expensive with the page number.

## Part 5. Why a document is not found

```bash
os GET '/shop/_explain/5?filter_path=matched,explanation.description' '{"query":{"match":{"name":"wireless"}}}'
os GET '/shop/_validate/query?explain=true&filter_path=explanations.explanation' '{"query":{"match":{"name":"Wireless Mice"}}}'
```

```text
{"matched":false,"explanation":{"description":"no matching term"}}
{"explanations":[{"explanation":"name:wireless name:mice"}]}
```

**Check:** `_validate` showed the terms after analysis: the plural `Mice` stayed `mice` and will not match `mous`.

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
