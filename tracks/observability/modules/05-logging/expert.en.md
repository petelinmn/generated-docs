---
title: "Logging: expert"
lang: en
track: observability
kind: module
doc: expert
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Logging: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Loki consists of components that in one process (single-binary mode) work together: the distributor accepts records and spreads them over streams; the ingester gathers a stream's records into chunks in memory and flushes them into storage (local files or object storage); the index (TSDB) links a set of labels to chunks. A query first finds, through the index, the chunks of streams that match the selector, then reads the chunks and applies the filter pipeline. So fast queries begin with a narrow label selector, while `|= "text"` is a scan of the selected chunks' content.

For scale the components are run separately (distributor, ingester, querier, query-frontend) and chunks are kept in S3-compatible storage.

## Reference

### LogQL elements

| Element | Example | Meaning |
|---|---|---|
| Stream selector | `{service="api", env=~"dev\|stage"}` | choose streams (`=`, `!=`, `=~`, `!~`) |
| Line filter | `\|= "text"`, `!= "text"`, `\|~ "re"`, `!~ "re"` | by content |
| Parsers | `\| json`, `\| logfmt`, `\| pattern`, `\| regexp` | extract fields |
| Field filter | `\| level="error"`, `\| duration_ms > 50` | by extracted fields |
| Formatting | `\| line_format "..."`, `\| label_format` | change the line and labels |
| Metrics | `count_over_time`, `rate`, `bytes_over_time`, `sum by` | numbers from logs |
| Numbers from a field | `\| unwrap f`, `avg_over_time`, `quantile_over_time` | aggregates by a field's value |

### HTTP API

| Method and path | Purpose |
|---|---|
| `POST /loki/api/v1/push` | accept records (204) |
| `GET /loki/api/v1/query` | an instant query |
| `GET /loki/api/v1/query_range` | a range query |
| `GET /loki/api/v1/labels`, `.../label/<name>/values` | labels and their values |
| `GET /loki/api/v1/series` | streams by selector |
| `GET /ready` | readiness |

## Gotchas

### Labels you did not create

```console
$ curl -s localhost:3100/ready
ready
$ curl -s localhost:3100/loki/api/v1/labels
{"status":"success","data":["env","service","service_name"]}
$ curl -s localhost:3100/loki/api/v1/label/service/values
{"status":"success","data":["api","web"]}
$ curl -s -G localhost:3100/loki/api/v1/series --data-urlencode 'match[]={env="dev"}'
{'env': 'dev', 'service': 'web', 'service_name': 'web'}
{'service': 'api', 'service_name': 'api', 'env': 'dev'}
```

Loki added `service_name`, and query results contain `detected_level`. These are labels (or structured metadata) built automatically: take them into account in queries and when counting streams.

### An empty result is not an error

```console
$ {service=~".*"}
parse error : queries require at least one regexp or equality matcher that does not have an empty-compatible value. For instance, app=~".*" does not meet this requirement, but app=~".+" will
$ |= "failed"
parse error at line 0, col 1: syntax error: unexpected |=
$ {service="api"} | json | level=error
parse error at line 1, col 32: syntax error: unexpected IDENTIFIER
$ {service="nonexistent"}          # an unknown stream is not an error
{"status":"success","data":{"resultType":"streams","result":[], ...
```

A query for an unknown stream returns an empty list without an error. A typo in a label looks like "there are no logs".

### `unwrap` and fields as labels

```logql
sum by (service) (count_over_time({env="dev"}[10m]))
  {service="api"} 5     {service="web"} 2
sum by (level) (count_over_time({service="api"} | json [10m]))
  {level="error"} 2     {level="info"} 3
rate({service="api"} |= "failed" [5m])
  0.00667                # 2 lines per 300 seconds
avg_over_time({service="api"} | json | unwrap duration_ms [10m])
  # one value per stream after parsing: 40, 95, 60 (the fields are labels, so each line is its own series)
```

After `| json` every unique combination of field values gives a separate series in a metric query: `avg_over_time` returned one value per record, not a single mean. To get one number, aggregate: `avg(avg_over_time(... [10m]))` or keep only the needed labels (`by (service)`).

### The window and "empty" metrics

`count_over_time` and `rate` count records over a window. If there are no logs in the window there is no series at all, not zero; dividing by such a series gives nothing.

### Record time

The timestamp is set by the sender. Records with too old a time may be rejected (limits on "old" records and ordering), and records from the future distort windows.

## Trade-offs and alternatives

| Solution | Plus | Minus |
|---|---|---|
| Loki | cheap, small index | text search is a scan |
| OpenSearch / Elasticsearch | a full-text index, rich search | costly in disk and memory |
| Cloud logs (CloudWatch, Azure Monitor) | nothing to operate | price, cloud lock-in |
| Metrics from code instead of logs | fast and cheap | no event detail |
| systemd journal/files + grep | simple on one machine | does not scale |

## Interview questions

**1. What does Loki index?**

<details><summary>Answer</summary>

Only the streams' labels; line content is stored as compressed chunks and searched by scanning.

</details>

**2. What is a stream?**

<details><summary>Answer</summary>

A sequence of records with the same set of labels.

</details>

**3. Why should `order_id` not be a label?**

<details><summary>Answer</summary>

Each value would create a separate stream: a cardinality explosion and a degraded index.

</details>

**4. What does `| json` do?**

<details><summary>Answer</summary>

It parses the line as JSON and makes the fields query labels for filtering and aggregation.

</details>

**5. How does `|=` differ from `|~`?**

<details><summary>Answer</summary>

`|=` is a substring, `|~` a regular expression.

</details>

**6. When use metrics from logs and when not?**

<details><summary>Answer</summary>

For one-off questions, yes; for permanent graphs and alerts application metrics are better: log queries are expensive.

</details>

**7. Gotcha: a query returned an empty list. Does that mean there are no records?**

<details><summary>Answer</summary>

Not necessarily: there may be a label typo, a wrong time window, or records that never arrived.

</details>

**8. Why a `trace_id` in records?**

<details><summary>Answer</summary>

To find all records of one request and jump to its trace.

</details>

**9. What data must not be written to logs?**

<details><summary>Answer</summary>

Secrets (passwords, tokens) and personal data without need.

</details>

**10. How does Loki differ from OpenSearch?**

<details><summary>Answer</summary>

Loki indexes only labels and is cheaper but searches by scanning; OpenSearch builds a full-text index, search is faster and richer, but costs more.

</details>

**11. What is a log collector?**

<details><summary>Answer</summary>

An agent (for example Grafana Alloy) that reads logs, adds labels and sends them to the store.

</details>

**12. How do you get requests per second from logs?**

<details><summary>Answer</summary>

`rate({service="api"}[5m])` (with the needed filters).

</details>

## Cheat sheet

```logql
{service="api"}
{service="api"} |= "error"
{service="api"} | json | level="error" | line_format "{{.msg}}"
sum by (service) (count_over_time({env="dev"}[5m]))
sum by (level) (count_over_time({service="api"} | json [5m]))
rate({service="api"} |= "failed" [5m])
```

## Related materials

- [Quiz](quiz.en.md)
- [04 · Grafana](../04-grafana/expert.en.md)

## Sources

- [Loki: Architecture](https://grafana.com/docs/loki/latest/get-started/architecture/)
- [LogQL: Log queries](https://grafana.com/docs/loki/latest/query/log_queries/)
- [Loki: HTTP API](https://grafana.com/docs/loki/latest/reference/loki-http-api/)
- [Loki: Structured metadata](https://grafana.com/docs/loki/latest/get-started/labels/structured-metadata/)
