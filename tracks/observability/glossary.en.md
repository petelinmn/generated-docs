---
title: "Glossary: Observability"
lang: en
track: observability
kind: track
doc: glossary
slug: observability
tags: [observability, glossary]
versions: "Prometheus 3.17, Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Glossary: Observability

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. The site highlights these words in the text, and a click opens the explanation. Highlighting can be turned off with the “Hints” switch in the header.

## Metric

<!-- match: metric, metrics -->

A number with labels that changes over time (for example, requests per second). [Details](modules/01-fundamentals/basics.en.md)

## Trace

<!-- match: trace, traces -->

The path of one request across services as a tree of operations (spans). [Details](modules/01-fundamentals/basics.en.md)

## Cardinality

<!-- match: cardinality -->

The number of unique label combinations; each creates a separate time series. [Details](modules/01-fundamentals/advanced.en.md)

## Pull and push

<!-- match: pull, push -->

Pull means the server polls the target; push means the application sends data. [Details](modules/01-fundamentals/advanced.en.md)

## RED and USE

<!-- match: RED, USE -->

RED (Rate, Errors, Duration) are service metrics; USE (Utilization, Saturation, Errors) are resource metrics. [Details](modules/01-fundamentals/advanced.en.md)

## Scrape

<!-- match: scrape, scraping -->

One poll of a target: Prometheus requests `/metrics` and stores the values. [Details](modules/02-prometheus/basics.en.md)

## Exporter

<!-- match: exporter, exporters -->

A process that translates a system's data into the Prometheus metrics format (for example node_exporter). [Details](modules/02-prometheus/basics.en.md)

## Relabeling

<!-- match: relabeling, relabel_configs, metric_relabel_configs -->

Transforming target labels before the scrape or metrics after it (choosing, renaming, dropping). [Details](modules/02-prometheus/advanced.en.md)

## Recording rule

<!-- match: recording rule, recording rules -->

A rule that precomputes a query and stores the result as a new series. [Details](modules/02-prometheus/advanced.en.md)

## Histogram

<!-- match: histogram, histograms -->

A metric type: cumulative counters per value bucket, a sum and a count; quantiles are computed from it. [Details](modules/02-prometheus/advanced.en.md)

## Pushgateway

<!-- match: pushgateway -->

An intermediate service for metrics of short jobs: it keeps the last pushed value for Prometheus. [Details](modules/02-prometheus/advanced.en.md)

## TSDB

<!-- match: TSDB -->

Prometheus's time-series database: fresh data in memory with a WAL, then blocks on disk. [Details](modules/02-prometheus/expert.en.md)

## PromQL

<!-- match: PromQL -->

The Prometheus query language for time series: selectors, rate, aggregations. [Details](modules/03-promql/basics.en.md)

## Vector (instant and range)

<!-- match: instant vector, range vector -->

An instant vector has one value per series; a range vector has all values over a window. [Details](modules/03-promql/basics.en.md)

## Quantile and percentile

<!-- match: quantile, percentile, histogram_quantile -->

The value below which a given share of observations lies (the 95th percentile covers 95%). [Details](modules/03-promql/advanced.en.md)

## Staleness

<!-- match: staleness -->

Marking a series as gone: an instant query no longer returns its old value. [Details](modules/03-promql/expert.en.md)

## Data source

<!-- match: data source, data sources, datasource -->

A Grafana connection to a store (Prometheus, Loki, Tempo, a database) from which panels take data. [Details](modules/04-grafana/basics.en.md)

## Dashboard

<!-- match: dashboard, dashboards -->

A page of panels with queries and variables, described by JSON. [Details](modules/04-grafana/basics.en.md)

## Provisioning

<!-- match: provisioning -->

Describing data sources and dashboards with files that Grafana reads itself (configuration as code). [Details](modules/04-grafana/advanced.en.md)

## Service account

<!-- match: service account, service accounts -->

A non-interactive account with a role and a token for automation through the API. [Details](modules/04-grafana/advanced.en.md)

## Loki

<!-- match: loki -->

Grafana's log store: it indexes only stream labels and keeps content in compressed chunks. [Details](modules/05-logging/basics.en.md)

## LogQL

<!-- match: LogQL -->

Loki's query language: a stream selector, a pipeline of filters and parsers, metrics from logs. [Details](modules/05-logging/advanced.en.md)

## Stream

<!-- match: log stream, stream, streams -->

A sequence of records with the same set of labels. [Details](modules/05-logging/basics.en.md)

## Structured log

<!-- match: structured logs, structured log -->

A log record with fields (usually JSON) that can be filtered and aggregated. [Details](modules/05-logging/basics.en.md)

## Alertmanager

<!-- match: Alertmanager -->

The service that groups, inhibits and sends Prometheus alerts. [Read more](modules/06-alerting/basics.en.md)

## Span

<!-- match: span, spans -->

One operation in a trace: a name, start, end, attributes and a parent. [Read more](modules/07-distributed-tracing/basics.en.md)

## Sampling

<!-- match: sampling -->

Deciding which traces to keep and which to drop. [Read more](modules/07-distributed-tracing/advanced.en.md)

## OpenTelemetry

<!-- match: OpenTelemetry -->

An open standard and libraries for traces, metrics and logs. [Read more](modules/08-opentelemetry/basics.en.md)

## OTLP

<!-- match: =OTLP -->

The OpenTelemetry protocol for sending telemetry over gRPC or HTTP. [Read more](modules/08-opentelemetry/expert.en.md)

## SLI, SLO and SLA

<!-- match: =SLI, =SLO, =SLA -->

A measured indicator, its target and a contract about it. [Read more](modules/10-slo/basics.en.md)

## Error budget

<!-- match: error budget, error budgets -->

The volume of failures a reliability target allows. [Read more](modules/10-slo/basics.en.md)

## Collector

<!-- match: =Collector -->

The OpenTelemetry service that receives, processes and sends telemetry. [Read more](modules/11-collector/basics.en.md)

## Flame graph

<!-- match: flame graph, flame graphs -->

A profile diagram: the width of a box is the share of samples with that function on the stack. [Read more](modules/14-profiling/expert.en.md)

## Postmortem

<!-- match: postmortem, postmortems -->

A written analysis of an incident: impact, timeline, causes and actions. [Read more](modules/15-incident-response/expert.en.md)
