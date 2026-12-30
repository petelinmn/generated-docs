---
title: "Alerting"
lang: en
track: observability
kind: module
doc: overview
slug: 06-alerting
part: 2
levels: [1, 2, 3, 4]
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Alerting

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An **alerting rule** is a PromQL expression with a `for` duration; **Alertmanager** groups firings, inhibits extra ones and sends them along routes. A good alert requires action from a person.

## Key ideas

- An alert is PromQL plus a duration
- Rules are tested
- Alertmanager groups and routes
- Wake people on symptoms
- Missing data is checked separately

## Minimal example

```bash
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus check rules rules.yml
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus test rules tests.yml
```

```text
Checking rules.yml
  SUCCESS: 2 rules found

Processing test file: tests.yml
  SUCCESS
```

## When you need this

- **An alert:** a person must react.
- **A dashboard or a ticket:** everything else.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | rules and their test |
| [2. Advanced](advanced.en.md) | a failed test, routes |
| [3. Expert](expert.en.md) | the path of an alert, missing data, HA |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: tracing](../07-distributed-tracing/overview.en.md)
- [SLI, SLO and error budgets](../10-slo/overview.en.md)
- [Incident response](../15-incident-response/overview.en.md)
- [Track glossary](../../glossary.en.md)
