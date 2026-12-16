---
title: "Exercises: OpenTelemetry Collector"
lang: en
track: observability
kind: module
doc: exercises
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
status: draft
updated: 2026-12-16
---

# Exercises: OpenTelemetry Collector

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A filter

Drop spans of `/metrics` paths.

<details><summary>Hint</summary>

One more condition.

</details>

<details><summary>Solution</summary>

```yaml
- attributes["url.path"] == "/metrics"
```

</details>

## 2. Environment

Add `deployment.environment.name` to all data.

<details><summary>Hint</summary>

The `resource` processor.

</details>

<details><summary>Solution</summary>

```yaml
resource/env:
  attributes:
    - key: deployment.environment.name
      value: prod
      action: upsert
```

</details>

## 3. Metrics

Add a metrics pipeline.

<details><summary>Hint</summary>

Its own `pipelines` section.

</details>

<details><summary>Solution</summary>

```yaml
metrics:
  receivers: [otlp]
  processors: [memory_limiter]
  exporters: [debug]
```

</details>
