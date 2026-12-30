---
title: "RabbitMQ internals"
lang: en
track: rabbitmq
kind: module
doc: overview
slug: 13-internals
part: 3
levels: [1, 2, 3, 4]
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-30
---

# RabbitMQ internals

🌐 [Русский](overview.ru.md) · **English**

> What a node is made of: Erlang processes, the Khepri metadata store, message storage on disk and memory.

## Key ideas

- The broker is an Erlang application; connections, channels and queues are served by separate lightweight processes.
- Metadata (exchanges, queues, users, policies) lives in Khepri, replicated with Raft.
- Classic and quorum queues store messages on disk differently.
- The data directory is tied to the node name, and the node name to the host name.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | processes, Khepri, the data directory |
| [2. Advanced theory](advanced.en.md) | message storage, restarts, memory |
| [3. Expert theory](expert.en.md) | diagnostic commands, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq 13-internals level 5` |
| 6. Tests | not created yet — `/learn rabbitmq 13-internals level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [07 · Queue types](../07-queue-types/overview.en.md), [08 · Clustering](../08-clustering/overview.en.md)
- Next: [14 · RabbitMQ on Kubernetes](../14-kubernetes/overview.en.md)
- [10 · Performance](../10-performance/overview.en.md)
- [rabbitmqctl](../../tools/rabbitmqctl/overview.en.md)
