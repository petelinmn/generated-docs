---
title: "Log analytics: expert"
lang: en
track: opensearch
kind: recipe
doc: expert
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Log analytics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Guard rails of the stream, free-form context, volumes and delivery.

## What a stream forbids

```python
from opensearchpy.exceptions import RequestError

first = client.indices.get_data_stream(name="logs-app")["data_streams"][0]["indices"][0]["index_name"]
try:
    client.index(index="logs-app", id="1", body={"line": "x"})
except RequestError as e:
    print(e.status_code, e.info["error"]["type"])
try:
    client.indices.delete(index=client.indices.get_data_stream(name="logs-app")["data_streams"][0]["indices"][-1]["index_name"])
except RequestError as e:
    print(e.status_code, e.info["error"]["reason"][:60])
```

```text
400 illegal_argument_exception
400 index [.ds-logs-app-000003] is the write index for data stre
```

A write with an explicit `_id` through the ordinary `index` operation is rejected, and so is deleting the current write index. A single event can only be changed or removed in the backing index directly, or with `_delete_by_query`.

## Free-form context

```python
client.index(index="logs-app", body={"line": "2026-12-07T11:01:00Z billing 200 5 /api/pay",
                                     "context": {"user": {"id": "u-42"}, "trace": "abc"}}, params={"refresh": "true"})
r = client.search(index="logs-app", body={"query": {"term": {"context.user.id": "u-42"}}})
print(r["hits"]["total"]["value"])
mapping = client.indices.get_mapping(index="logs-app")
print(sorted({k for m in mapping.values() for k in m["mappings"]["properties"]}))
```

```text
1
['@timestamp', 'context', 'level', 'message', 'ms', 'path', 'service', 'status']
```

Thousands of distinct keys in `context` do not bloat the mapping. The price is that values behave like `keyword`: no full-text analysis and no numeric ranges.

## Sizing

```python
daily_gb, retention_days, replicas, index_overhead, headroom = 100, 14, 1, 1.1, 0.75

stored = daily_gb * index_overhead * (1 + replicas) * retention_days
print(f"on disk: {stored:,.0f} GB")
print(f"disk to provision: {stored / headroom:,.0f} GB")
print(f"primary shards per day at 30 GB each: {-(-daily_gb * index_overhead // 30):.0f}")
```

```text
on disk: 3,080 GB
disk to provision: 4,107 GB
primary shards per day at 30 GB each: 4
```

The coefficients (indexing overhead, headroom for watermarks and merges) are assumptions: measure on your own logs. Keep a log shard around 30–50 GB.

## Delivery and operations

- The application writes to stdout or a file; an agent (Fluent Bit, Vector, Data Prepper) delivers with buffering and retries. The application must not depend on OpenSearch being up.
- For spikes and several consumers put [Kafka](../../../kafka/overview.en.md) between the agent and the cluster.
- Raise `refresh_interval` (say `30s`) for heavy writes.
- Cut passwords, tokens and personal data before shipping; restrict access with roles.
- Monitor the pipeline itself: lag, rejected documents, the `unparsed` share.
- Sample or lower the level of noisy services: log retention often costs more than the services themselves.

> ⚠️ Check: the shipping agents and Kafka were not run in this recipe.

## Interview questions

<details><summary>1. What does `dynamic: false` do?</summary>

Leaves unknown fields unindexed.

→ [basics](basics.en.md#the-template-and-data-stream)

</details>

<details><summary>2. Which write operation does a data stream need?</summary>

`create`.

→ [basics](basics.en.md#writing)

</details>

<details><summary>3. Why always filter by time?</summary>

It cuts data and shards.

→ [basics](basics.en.md#searching-messages)

</details>

<details><summary>4. Why p99 rather than the average?</summary>

The average hides the tail.

→ [advanced](advanced.en.md#percentiles)

</details>

<details><summary>5. What to do with unparsed lines?</summary>

Keep them marked and watch.

→ [advanced](advanced.en.md#parsing-on-the-way-in)

</details>

<details><summary>6. Where does a stream write after rollover?</summary>

Into the new backing index.

→ [advanced](advanced.en.md#rollover)

</details>

<details><summary>7. Why did parsing vanish after a rollover?</summary>

The setting was not in the template.

→ [advanced](advanced.en.md#settings-after-a-rollover)

</details>

<details><summary>8. How to remove old logs?</summary>

Dropping indices with ISM.

→ [advanced](advanced.en.md#a-retention-policy)

</details>

<details><summary>9. Can the write index be deleted?</summary>

No.

→ [expert](expert.en.md#what-a-stream-forbids)

</details>

<details><summary>10. What can `flat_object` not do?</summary>

Text analysis and numeric ranges.

→ [expert](expert.en.md#free-form-context)

</details>

<details><summary>11. Why an agent between app and cluster?</summary>

Buffering and retries.

→ [expert](expert.en.md#delivery-and-operations)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [13 · Ingest pipelines](../../modules/13-ingest-pipelines/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [OpenSearch Dashboards](../../tools/opensearch-dashboards/overview.en.md)
- [Kubernetes: observability](../../../kubernetes/modules/16-observability/overview.en.md)

## Sources

- [Data streams](https://docs.opensearch.org/latest/im-plugin/data-streams/)
- [ISM policies](https://docs.opensearch.org/latest/im-plugin/ism/policies/)
- [Date histogram aggregation](https://docs.opensearch.org/latest/aggregations/bucket/date-histogram/)
- [Flat object field type](https://docs.opensearch.org/latest/mappings/supported-field-types/flat-object/)
