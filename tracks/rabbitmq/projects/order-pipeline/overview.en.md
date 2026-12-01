---
title: "Project: order pipeline"
lang: en
track: rabbitmq
kind: project
doc: overview
slug: order-pipeline
part: 3
tags: [rabbitmq,topic-exchange,outbox,retry,idempotent-consumer]
versions: "RabbitMQ 4.4.1; Python"
status: draft
updated: 2026-12-01
---

# Project: order pipeline

🌐 [Русский](overview.ru.md) · **English**

> Several services exchange order events through a topic exchange and survive failures without losses or double charges.

**Uses:** [routing](../../modules/02-exchanges-and-routing/overview.en.md), [reliability](../../modules/05-reliability/overview.en.md), [queue types](../../modules/07-queue-types/overview.en.md), [outbox](../../recipes/outbox/overview.en.md), [retries](../../recipes/task-queue-with-retries/overview.en.md), [monitoring](../../modules/09-monitoring/overview.en.md)
**Time:** ~10 h

## Requirements

### Mandatory

- The order service writes an order and an `order.created` event through an outbox.
- Payments and stock receive the event from their own quorum queues.
- Payments are idempotent by `message_id`.
- Failures are retried with a delay, then go to a parking queue.
- Notifications subscribe to `order.*`.

### Extra

- Prometheus metrics and an alert on parking queue growth.
- Separate users with minimal permissions.
- A three-node cluster and stopping one under load.

## Architecture

```mermaid
flowchart LR
  O[orders + outbox] --> X{{orders topic}}
  X --> P[payments]
  X --> S[stock]
  X --> N[notifications]
  P --> X
```

## Stages

1. Topology and permissions.
2. Outbox and relay.
3. Idempotent consumers.
4. Retries and parking.
5. Failures: broker restart, consumer crash.

## Definition of done

- After `docker restart` under load no order is lost.
- A forced redelivery does not create a second charge.
- A poison message lands in parking and does not block others.
- A README explains how to run it and what is guaranteed.

## Hints

<details><summary>Stuck on stage 3</summary>

A unique constraint on `message_id` and writing the effect in one transaction.

</details>

<details><summary>Stuck on stage 5</summary>

Publisher confirms on every publish and a manual ack after commit.

</details>

## Related materials

- [Payment system](../../../system-design/recipes/payment-system/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
