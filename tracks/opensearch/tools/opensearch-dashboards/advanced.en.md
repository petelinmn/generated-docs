---
title: "OpenSearch Dashboards: advanced"
lang: en
track: opensearch
kind: library
doc: advanced
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# OpenSearch Dashboards: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Saved objects, moving them between environments, and the API.

## CSRF protection

```python
import urllib.error

try:
    urllib.request.urlopen(urllib.request.Request(BASE + "/api/saved_objects/index-pattern/x", method="POST",
        data=b'{"attributes": {"title": "x"}}', headers={"Content-Type": "application/json"}))
except urllib.error.HTTPError as e:
    print(e.code, json.loads(e.read())["message"])
```

```text
400 Request must contain the osd-xsrf header.
```

Without the `osd-xsrf` header a modifying request is rejected. Any value will do.

## Saved objects

```python
source = {"query": {"query": "status >= 500", "language": "kuery"}, "filter": [],
          "indexRefName": "kibanaSavedObjectMeta.searchSourceJSON.index"}
call("POST", "/api/saved_objects/search/errors?overwrite=true", {
    "attributes": {"title": "Server errors", "columns": ["status", "path"], "sort": [["@timestamp", "desc"]],
                   "kibanaSavedObjectMeta": {"searchSourceJSON": json.dumps(source)}},
    "references": [{"name": "kibanaSavedObjectMeta.searchSourceJSON.index", "type": "index-pattern", "id": "web"}]})
found = json.loads(call("GET", "/api/saved_objects/_find?type=search&type=index-pattern"))
for item in sorted(found["saved_objects"], key=lambda o: o["type"]):
    print(item["type"], item["id"], item["attributes"]["title"])
```

```text
index-pattern web web-*
search errors Server errors
```

The search refers to the index pattern through `references`. All of it is stored in an ordinary system index:

```python
rows = client.cat.indices(index=".kibana*", params={"format": "json", "h": "index,health", "expand_wildcards": "all"})
for row in rows:
    print(row["index"])
```

```text
.kibana_1
```

## Export

```python
ndjson = call("POST", "/api/saved_objects/_export",
              {"objects": [{"type": "search", "id": "errors"}], "includeReferencesDeep": True})
for line in ndjson.splitlines():
    item = json.loads(line)
    print(item.get("type", "summary"), item.get("id", item.get("exportedCount")))
```

```text
index-pattern web
search errors
summary 2
```

`includeReferencesDeep` pulls in everything the object depends on. The last NDJSON line is a summary.

## Import

```python
ndjson = call("POST", "/api/saved_objects/_export", {"type": ["search"], "includeReferencesDeep": True})
call("DELETE", "/api/saved_objects/search/errors")

boundary = "learnboundary"
body = (f"--{boundary}\r\nContent-Disposition: form-data; name=\"file\"; filename=\"objects.ndjson\"\r\n"
        f"Content-Type: application/ndjson\r\n\r\n{ndjson}\r\n--{boundary}--\r\n")
request = urllib.request.Request(BASE + "/api/saved_objects/_import?overwrite=true", data=body.encode(),
                                 headers={"osd-xsrf": "true", "Content-Type": f"multipart/form-data; boundary={boundary}"})
result = json.loads(urllib.request.urlopen(request).read())
print(result["success"], result["successCount"])
```

```text
True 2
```

This is how dashboards move from test to production and live in git. `overwrite=true` replaces objects with the same ids without asking.

## Related materials

- [Expert theory](expert.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Log analytics](../../recipes/log-analytics/overview.en.md)

## Sources

- [OpenSearch Dashboards quickstart](https://docs.opensearch.org/latest/dashboards/quickstart/)
- [Docker installation of Dashboards](https://docs.opensearch.org/latest/install-and-configure/install-dashboards/docker/)
- [Saved objects API](https://docs.opensearch.org/latest/dashboards/management/saved-objects-api/)
- [Discover and DQL](https://docs.opensearch.org/latest/dashboards/dql/)
