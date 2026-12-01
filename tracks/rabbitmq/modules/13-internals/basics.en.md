---
title: "Internals: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The output comes from a single `rabbitmq:4-management` node (RabbitMQ 4.4.1) in Docker.

## Erlang processes

RabbitMQ runs in the Erlang virtual machine. Its processes are not OS processes: they are lightweight, share no memory and exchange messages. This gives isolation: a failure while serving one channel does not touch the others.

Declaring 100 classic queues raised the node's process count by 200:
```bash
docker exec rabbit rabbitmqctl -q eval 'erlang:system_info(process_count).'
```

So a queue costs memory and processes even when empty.

## The metadata store

Definitions of virtual hosts, users, exchanges, queues, bindings and policies are stored in **Khepri**, a tree-like store replicated with Raft. Since 4.3 it is the only metadata store; Mnesia was used before. Changing metadata in a cluster requires a majority of nodes.
```bash
docker exec rabbit rabbitmq-diagnostics metadata_store_status
```

On a single node the command shows the `leader` state, `voter` membership and Raft log indexes.

## The data directory

In the Docker image the data lives in `/var/lib/rabbitmq/mnesia/rabbit@<host>/` (the `mnesia` directory name is historical):

| Directory | Content |
|---|---|
| `coordination` | Raft logs of internal systems |
| `rabbitmq_metadata` | Khepri data |
| `msg_stores/vhosts/<id>` | classic queue messages, separately per vhost |
| `quorum` | quorum queue logs |

## Related materials

- [Clustering](../08-clustering/basics.en.md)
