---
title: "Project: a clickstream pipeline"
lang: en
track: kafka
kind: project
doc: overview
slug: clickstream-pipeline
part: 2
tags: [kafka, stream-processing, consumer-groups, aggregation]
status: draft
updated: 2026-12-04
---

# Project: a clickstream pipeline

🌐 [Русский](overview.ru.md) · **English**

> We build a pipeline: a click-event generator → the `clicks` topic → a processor that filters and computes aggregates → the `clicks.per-minute` topic. It reinforces producers, consumer groups, delivery semantics and monitoring.

**Uses modules:** [02 · Producers](../../modules/02-producers/overview.en.md), [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md), [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md), [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md), [09 · Monitoring](../../modules/09-monitoring/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- The broker is a disposable container with the `learn-` prefix on a free port.
- The generator sends `{user_id, page, ts}` events to the `clicks` topic; the key is `user_id`, so a user's events go to one partition.
- A processor in a consumer group filters service events and counts clicks per page per minute; the result goes to the `clicks.per-minute` topic.
- Offsets are committed only after processing (at-least-once); reprocessing does not break aggregates (idempotency).
- Running two processor instances shows partition rebalancing; the group lag is measured.

### Extra

- Handling late events by event time rather than arrival time.
- A topic for messages that failed processing (dead-letter).
- An event schema (Avro or JSON Schema).

## Architecture

```mermaid
flowchart LR
    G[Generator] -->|key=user_id| T1[(clicks)]
    T1 --> P[Processor group]
    P --> T2[(clicks.per-minute)]
    P -.failed.-> D[(clicks.dlq)]
```

The aggregate by the key "page + minute" is updated idempotently: replaying the same event does not change the total if events are distinguishable by an identifier.

## Stages

1. Г
2. е
3. н
4. е
5. р
6. а
7. т
8. о
9. р
10.  
11. с
12.  
13. к
14. л
15. ю
16. ч
17. о
18. м
19. .

## Definition of done

- П
- е
- р
- е
- з
- а
- п
- у
- с
- к
-  
- о
- б
- р
- а
- б
- о
- т
- ч
- и
- к
- а
-  
- н
- е
-  
- т
- е
- р
- я
- е
- т
-  
- и
-  
- н
- е
-  
- у
- д
- в
- а
- и
- в
- а
- е
- т
-  
- д
- а
- н
- н
- ы
- е
- .

## Hints

<details><summary>Stuck on idempotency</summary>

Store the identifiers of already counted window events together with the aggregate, or write the result under a deterministic key: a repeat overwrites the same value ([05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
