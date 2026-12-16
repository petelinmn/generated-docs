---
title: "Упражнения: OpenTelemetry Collector"
lang: ru
track: observability
kind: module
doc: exercises
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
status: draft
updated: 2026-12-16
---

# Упражнения: OpenTelemetry Collector

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Фильтр

Отбрасывайте span путей `/metrics`.

<details><summary>Подсказка</summary>

Ещё одно условие.

</details>

<details><summary>Решение</summary>

```yaml
- attributes["url.path"] == "/metrics"
```

</details>

## 2. Окружение

Добавьте ко всем данным `deployment.environment.name`.

<details><summary>Подсказка</summary>

Процессор `resource`.

</details>

<details><summary>Решение</summary>

```yaml
resource/env:
  attributes:
    - key: deployment.environment.name
      value: prod
      action: upsert
```

</details>

## 3. Метрики

Добавьте конвейер метрик.

<details><summary>Подсказка</summary>

Свой раздел `pipelines`.

</details>

<details><summary>Решение</summary>

```yaml
metrics:
  receivers: [otlp]
  processors: [memory_limiter]
  exporters: [debug]
```

</details>
