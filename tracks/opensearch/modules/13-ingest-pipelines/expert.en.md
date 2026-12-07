---
title: "Ingest pipelines: expert"
lang: en
track: opensearch
kind: module
doc: expert
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Ingest pipelines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Main processors

```python
r = client.ingest.simulate(body={"pipeline": {"processors": [
    {"date": {"field": "t", "formats": ["dd/MM/yyyy HH:mm"], "timezone": "UTC", "target_field": "@timestamp"}},
    {"split": {"field": "tags", "separator": ","}},
    {"convert": {"field": "count", "type": "integer"}},
    {"dissect": {"field": "kv", "pattern": "%{user}:%{action}"}}]},
    "docs": [{"_source": {"t": "05/11/2026 13:45", "tags": "a,b", "count": "7", "kv": "ann:login"}}]})
for key, value in sorted(r["docs"][0]["doc"]["_source"].items()):
    print(key, repr(value))
```

```text
@timestamp '2026-11-05T13:45:00.000Z'
action 'login'
count 7
kv 'ann:login'
t '05/11/2026 13:45'
tags ['a', 'b']
user 'ann'
```

| Group | Processors |
|---|---|
| Parsing | `grok`, `dissect`, `json`, `kv`, `csv`, `date`, `user_agent` |
| Fields | `set`, `remove`, `rename`, `convert`, `copy` |
| Strings | `lowercase`, `uppercase`, `trim`, `split`, `join`, `gsub` |
| Control | `pipeline`, `foreach`, `drop`, `fail`, `script` |
| Enrichment | `ip2geo`, `text_embedding` |

`dissect` is simpler and faster than `grok` when the format is strictly fixed.

## Search pipelines

```python
client.index(index="goods", body={"name": "pen", "visible": True}, refresh=True)
client.index(index="goods", body={"name": "secret pen", "visible": False}, refresh=True)
client.transport.perform_request("PUT", "/_search/pipeline/only-visible", body={
    "request_processors": [{"filter_query": {"query": {"term": {"visible": True}}}}],
    "response_processors": [{"rename_field": {"field": "name", "target_field": "title"}}]})
r = client.search(index="goods", params={"search_pipeline": "only-visible"})
print([h["_source"] for h in r["hits"]["hits"]])
print(len(client.search(index="goods")["hits"]["hits"]))
```

```text
[{'visible': True, 'title': 'pen'}]
2
```

A search pipeline alters the request or response on the cluster side. It is not access control: a request without the parameter sees everything (see [module 11](../11-security/overview.en.md)).

## Data Prepper

A separate service that accepts data (HTTP, OpenTelemetry, Kafka, S3 and more), processes it and sends it to OpenSearch:

```yaml
log-pipeline:
  source:
    http:
      ssl: false
  processor:
    - grok:
        match:
          log: ["%{COMMONAPACHELOG}"]
  sink:
    - opensearch:
        hosts: ["https://opensearch:9200"]
        index: apache-logs
```

> ⚠️ Check: Data Prepper was not run; the configuration follows the documentation.

## Monitoring and gotchas

```python
for message in ("10.0.0.5 GET /a 200 1", "garbage"):
    try:
        client.index(index="logs", body={"message": message}, params={"pipeline": "access"})
    except Exception:
        pass
s = client.nodes.stats(metric="ingest")["nodes"]
pipeline = next(iter(s.values()))["ingest"]["pipelines"]["access"]
print("count > 0:", pipeline["count"] > 0, "failed > 0:", pipeline["failed"] > 0)
```

```text
count > 0: True failed > 0: True
```

- A growing `failed` count means the source format changed.
- Deleting a pipeline set as default breaks writes to that index.
- A pipeline runs on `index`, `create` and bulk; it does not apply to partial-document `update`.
- Changing a pipeline does not recompute documents already written.
- Heavy grok patterns load nodes noticeably — dedicate ingest roles at high volume.

## Interview questions

<details><summary>1. Why `_simulate`?</summary>

To test a pipeline without writing.

→ [basics](basics.en.md#testing-with-simulate)

</details>

<details><summary>2. How to get a number from grok?</summary>

Give the type: `%{NUMBER:ms:int}`.

→ [basics](basics.en.md#using-it)

</details>

<details><summary>3. What happens to the other bulk documents when one fails?</summary>

They are written.

→ [advanced](advanced.en.md#what-happens-on-failure)

</details>

<details><summary>4. How to keep unparsed documents?</summary>

`on_failure` writing to another index.

→ [advanced](advanced.en.md#on_failure)

</details>

<details><summary>5. What does `drop` do?</summary>

Discards the document.

→ [advanced](advanced.en.md#conditions-and-scripts)

</details>

<details><summary>6. How does `final_pipeline` differ?</summary>

It always runs and a request cannot disable it.

→ [advanced](advanced.en.md#a-default-pipeline)

</details>

<details><summary>7. When `dissect` instead of `grok`?</summary>

With a fixed format.

→ [expert](expert.en.md#main-processors)

</details>

<details><summary>8. Is a search pipeline a security control?</summary>

No.

→ [expert](expert.en.md#search-pipelines)

</details>

<details><summary>9. What is Data Prepper for?</summary>

Ingestion and processing outside cluster nodes.

→ [expert](expert.en.md#data-prepper)

</details>

<details><summary>10. Does changing a pipeline recompute old documents?</summary>

No, reindex or update by query.

→ [expert](expert.en.md#monitoring-and-gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [02 · Mappings and analysis](../../modules/02-mappings-and-analysis/overview.en.md)
- [Log analytics](../../recipes/log-analytics/overview.en.md)

## Sources

- [Ingest pipelines](https://docs.opensearch.org/latest/ingest-pipelines/)
- [Ingest processors](https://docs.opensearch.org/latest/ingest-pipelines/processors/index-processors/)
- [Handling pipeline failures](https://docs.opensearch.org/latest/ingest-pipelines/pipeline-failures/)
- [Search pipelines](https://docs.opensearch.org/latest/search-plugins/search-pipelines/index/)
- [Data Prepper](https://docs.opensearch.org/latest/data-prepper/)
