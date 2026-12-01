---
title: "Internals: expert"
lang: en
track: rabbitmq
kind: module
doc: expert
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Node diagnostics

| Command | What it shows |
|---|---|
| `rabbitmq-diagnostics status` | versions, memory, disks, listeners |
| `rabbitmq-diagnostics memory_breakdown` | memory by category |
| `rabbitmq-diagnostics runtime_thread_stats` | virtual machine thread load |
| `rabbitmq-diagnostics observer` | an interactive process view |
| `rabbitmq-diagnostics environment` | effective application settings |
| `rabbitmq-diagnostics consume_event_stream` | a stream of internal events |
| `rabbitmq-diagnostics log_tail` | the end of the log |
| `rabbitmq-diagnostics metadata_store_status` | the Raft state of Khepri |
| `rabbitmq-diagnostics erlang_cookie_sources` | where the cookie comes from |
| `rabbitmq-queues quorum_status <queue>` | members and Raft indexes of a quorum queue |
| `rabbitmqctl eval '<Erlang expression>'` | the result of arbitrary code on the node |

> `eval` runs code inside the broker and can damage it. Use it for reading only, and only when you understand the expression.

## Pitfalls

1. **Changing the host name "loses" queues** (verified, see [advanced theory](advanced.en.md#node-name-and-data)).
2. **A cookie with wrong permissions stops the node from starting.** If you run a CLI command with `docker exec` as root before the node has created the cookie, the file may end up owned by root. This happened while checking this module: the node exited with `Error when reading /var/lib/rabbitmq/.erlang.cookie: eacces`. Wait for `Server startup complete` in `docker logs`.
3. **Transient non-exclusive queues are refused by default.** In 4.4.1 a declaration with `durable=False` and no `exclusive` closed the whole connection with code 541: ``Feature `transient_nonexcl_queues` is deprecated``.
4. **Extra queues cost processes**: 100 classic queues meant 200 processes in the measurement.
5. **The `mnesia` directory does not mean Mnesia is used.**
6. **A large `reserved_unallocated` share** in `memory_breakdown` is memory reserved by the virtual machine but not used by objects (58% on a nearly idle node).

## Interview questions

<details><summary>1. What is RabbitMQ written in and what does that give?</summary>

Erlang: lightweight isolated processes, message passing, supervisors and built-in distribution between nodes.

</details>
<details><summary>2. What is Khepri?</summary>

A Raft-based metadata store; the only one since 4.3.

</details>
<details><summary>3. What is in the metadata and what is not?</summary>

Object definitions are; the messages are not, they are in queue storage.

</details>
<details><summary>4. Why odd cluster sizes?</summary>

Raft needs a majority; an even extra node adds no failure tolerance.

</details>
<details><summary>5. Does a transient message in a durable queue survive a restart?</summary>

In the check with a classic queue it did not; only the persistent one remained.

</details>
<details><summary>6. Where do large classic queue messages live?</summary>

In the vhost's shared store; small ones (below 4096 bytes) in the queue's store.

</details>
<details><summary>7. Why did queues vanish after recreating a container on the same volume?</summary>

The host name changed, hence the node name and data directory.

</details>
<details><summary>8. What is the Erlang cookie for?</summary>

A shared secret for nodes and CLI tools; without a match they do not connect.

</details>
<details><summary>9. How do you find what uses memory?</summary>

`rabbitmq-diagnostics memory_breakdown`.

</details>
<details><summary>10. Trick question: does a durable queue make messages durable?</summary>

No. Queue durability and message persistence are set separately.

</details>

## Related materials

- [Metadata store and clustering](../08-clustering/expert.en.md)

## Sources

- [Metadata store](https://www.rabbitmq.com/docs/metadata-store)
- [Persistence configuration](https://www.rabbitmq.com/docs/persistence-conf)
- [Clustering: node names](https://www.rabbitmq.com/docs/clustering)
