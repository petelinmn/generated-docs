---
title: "Internals: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Where messages live

Classic queues use two places: small messages are written to the queue's own store, large ones to a store shared by the virtual host. The threshold is `queue_index_embed_msgs_below`, 4096 bytes by default including properties and headers.

Directory sizes (KiB):

| Published | `queues` | `msg_store_persistent` | `quorum` |
|---|---|---|---|
| before publishing | 68 | 8 | 172 |
| 2000 × 1 KB into classic | 2412 | 8 | 172 |
| plus 100 × 100 KB into classic | 2416 | 9788 | 172 |
| plus 2000 × 1 KB into quorum | 2416 | 9788 | 2612 |

Small messages grew `queues`, large ones the shared store, and the quorum queue wrote to its own log.

## Restarts

Two messages were published to a durable queue: a transient one (`delivery_mode=1`) and a persistent one (`delivery_mode=2`). After `docker restart` only the persistent one remained:
```text
b'persistent' False
```

`False` is `redelivered`: the message had not been delivered before the restart.

## Node name and data

The default node name is `rabbit@<host name>`, and the data directory has the same name. A check with a Docker volume:

1. a node with `--hostname one`, queue `keep` declared;
2. a new container on the same volume with `--hostname two` — the queue list is **empty**;
3. `--hostname one` again — `keep` is back.

Nothing was deleted: the node with a new name created a new empty directory. So keep `--hostname` constant.

## Memory

`rabbitmq-diagnostics memory_breakdown` splits memory by category: `queue_procs`, `quorum_queue_procs`, `connection_channels`, `binary`, `metadata_store` and others. Default alarm thresholds in 4.4.1:
```bash
docker exec rabbit rabbitmqctl eval 'application:get_env(rabbit, vm_memory_high_watermark).'   # {ok,0.6}
docker exec rabbit rabbitmqctl eval 'application:get_env(rabbit, disk_free_limit).'            # {ok,50000000}
```

What happens on alarms is covered in [module 10](../10-performance/advanced.en.md).
