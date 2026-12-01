---
title: "Clustering and high availability: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 08-clustering
part: 2
tags: [rabbitmq, cluster, maintenance-mode, rolling-upgrade, quorum, network-partition]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Clustering and high availability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md) (the same three-node Docker rig). Everything below was obtained by running on RabbitMQ 4.4.1 unless stated otherwise.

## How many nodes you need

A quorum queue keeps working while a majority of replicas is reachable: more than half of the replica count.

| Nodes | Majority | Failures survived |
|---|---|---|
| 1 | 1 | 0 |
| 2 | 2 | 0 |
| 3 | 2 | 1 |
| 5 | 3 | 2 |

A two-node cluster is no better than one: the failure of either node removes the majority. An even number of nodes adds nothing over the previous odd one. In the three-node test stopping one node did not hinder publishing (`ack`), and stopping two stopped writes (`timeout`) until the nodes returned.

## Maintenance mode

Before an upgrade or reboot a node is put into maintenance mode: it stops accepting clients and hands off leadership.

```text
$ rabbitmq-upgrade drain
Will put node rabbit@rmq3 into maintenance mode. The node will no longer serve any client traffic!

Node: rabbit@rmq3, status: marked for maintenance

$ rabbitmq-upgrade revive
Will put node rabbit@rmq3 back into regular operating mode. The node will again serve client traffic and host primary queue replicas.

Node: rabbit@rmq3, status: not under maintenance
```

The status is visible in `cluster_status` under `Maintenance status`.

The rolling upgrade order per the documentation (only `drain`/`revive` was reproduced here): check that the path between the versions is supported and enable all stable feature flags; on each node check criticality, `drain`, stop, upgrade RabbitMQ and Erlang, start; after all nodes enable the new feature flags and rebalance leaders (`rabbitmq-queues rebalance all`). Downgrades are not supported.

## Quorum criticality of a node

Before stopping a node check that it will not deprive some queue of its majority:

```text
$ rabbitmq-diagnostics check_if_node_is_quorum_critical
Checking if node rabbit@rmq3 is critical for quorum of any queues/streams ...
Node rabbit@rmq3 reported no queues/streams with minimum quorum
```

If queues are at their `minimum quorum`, stopping the node would take away their majority: first bring back the other nodes or move replicas.

## Replica state

`rabbitmq-queues quorum_status <queue>` prints a table: node, Raft state (`leader`/`follower`), membership type (`voter`), log indexes (`Last Log Index`, `Commit Index` …) and `Term`:

```text
Node Name     Raft State  Membership  Last Log Index  Last Written  Last Applied  Commit Index  Snapshot Index  Term  Machine Version
rabbit@rmq1   leader      voter       2               2             2             2             -1              1     9
rabbit@rmq2   follower    voter       2               2             2             2             -1              1     9
```

(The third node's row is omitted.) Matching indexes mean the replicas are in sync.

## Clients and a node failure

When a node stops, connections to it are closed: in the test `pika.Connection` got `is_open == False` and the next publish raised `ConnectionClosedByBroker (320, CONNECTION_FORCED … 'shutdown')`. It does not reconnect by itself. The client has to connect to another node (a list of nodes or a load balancer), reopen channels, restore `prefetch` and confirms, topology and consumers, and repeat unconfirmed operations ([module 05](../05-reliability/advanced.en.md)).

## Network partitions

A network partition splits a cluster into groups of nodes that cannot see each other. Since RabbitMQ 4.3 metadata lives only in Khepri (Raft based), and the old `cluster_partition_handling` strategies have no effect: the setting is accepted but ignored and should be removed.

Test: `docker network disconnect rmqnet rmq1`, then a 40 s wait.

| What was checked | Result |
|---|---|
| publishing to a quorum queue on the majority side (its leader there) | `ack` |
| a passive declare of the classic queue left on the cut-off node | a 10 s timeout |
| `cluster_status` on the cut-off node | only itself in `Running Nodes` |
| declaring a queue on the cut-off node | a request error, yet the queue appeared after the network healed |

The last row matters: an error on the minority side does not prove the change will not be applied. If a quorum queue's leader ends up in the minority, the majority elects a new one; unacknowledged messages are redelivered and pending publishes may get a `nack` (per the documentation).

## Best practices

- Three or five nodes (an odd number), on different hosts or zones.
- Important queues are quorum, durable messages persistent.
- Before maintenance — `check_if_node_is_quorum_critical`, then `drain`.
- Clients know all nodes and can reconnect.
- Upgrade one node at a time, watching replica sync.

## Common mistakes

- ❌ Two nodes → ✅ three or more.
- ❌ Stopping a node without checking criticality → ✅ `check_if_node_is_quorum_critical`.
- ❌ All nodes on one host/zone → ✅ separate failure domains.
- ❌ A classic queue as "highly available" → ✅ quorum.
- ❌ Expecting the client to "heal" itself → ✅ reconnect and retry.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [07 · Queue types](../07-queue-types/advanced.en.md)
- [05 · Reliability](../05-reliability/advanced.en.md) — republishing the unconfirmed
- Next module: [09 · Monitoring and operations](../09-monitoring/overview.en.md)

## Sources

- [Clustering Guide](https://www.rabbitmq.com/docs/clustering)
- [Upgrading RabbitMQ](https://www.rabbitmq.com/docs/upgrade)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
