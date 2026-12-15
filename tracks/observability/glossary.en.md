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
