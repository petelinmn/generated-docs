---
title: "Scaling and cost: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-16
---

# Scaling and cost: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Long-term storage and scale

- The local storage of Prometheus is not distributed: one server, its own disk, `--storage.tsdb.retention.time` (15 days by default).
- `remote_write` sends samples to Mimir, Thanos Receive and other systems with object storage.
- Thanos Sidecar uploads blocks and gives a common query over several Prometheus servers.
- Sharding the scraping: different servers scrape different targets (`hashmod`).

> ⚠️ Verify: Thanos, Mimir and `remote_write` were not run here.

## Downsampling and storage tiers

Old data is aggregated to a coarse step and put into cheap storage; for incident analysis the fresh detailed data matters.

## Reference

| What to limit | Setting |
|---|---|
| samples per scrape | `sample_limit` |
| number of labels | `label_limit` |
| retention time | `--storage.tsdb.retention.time` |
| size | `--storage.tsdb.retention.size` |
| extra series | `metric_relabel_configs` with `drop` |

## Gotchas

### Gotcha 1. Identifiers in labels

Prometheus memory grows, queries slow down, the server falls.

### Gotcha 2. A histogram with many buckets and labels

Each bucket is a separate series: everything multiplies.

### Gotcha 3. Keeping everything equally long

You pay for detailed data nobody reads.

## Code review checklist

- [ ] Labels with bounded values
- [ ] There are scrape limits
- [ ] Retention is justified
- [ ] Expensive metrics are known
- [ ] Trace sampling is configured
- [ ] Costs are visible to owners

## Interview questions

**1. What is cardinality?**

<details><summary>Answer</summary>

The number of different series.

</details>

**2. Why is high cardinality dangerous?**

<details><summary>Answer</summary>

Memory, query speed, cost.

</details>

**3. Which labels are not allowed?**

<details><summary>Answer</summary>

With unbounded values.

</details>

**4. How to estimate the volume?**

<details><summary>Answer</summary>

Series / interval × time × bytes per sample.

</details>

**5. Trick: does a label with one value add series?**

<details><summary>Answer</summary>

No.

</details>

**6. What is remote write?**

<details><summary>Answer</summary>

Sending samples to external storage.

</details>

**7. Why Thanos or Mimir?**

<details><summary>Answer</summary>

Long-term storage and a common query.

</details>

**8. What is downsampling?**

<details><summary>Answer</summary>

Coarsening old data.

</details>

**9. How to cut logs?**

<details><summary>Answer</summary>

Levels, sampling, retention.

</details>

**10. Where to look for heavy metrics?**

<details><summary>Answer</summary>

TSDB Status.

</details>

## Cheat sheet

```text
series = product of label values that actually occur
samples/s = series / interval
bounded labels; sample_limit; drop unused series
long term: remote_write -> Mimir/Thanos
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
- [Thanos](https://thanos.io/tip/thanos/getting-started.md/)
- [Grafana Mimir](https://grafana.com/docs/mimir/latest/)
