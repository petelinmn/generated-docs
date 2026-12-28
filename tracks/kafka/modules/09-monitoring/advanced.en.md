---
title: "Monitoring: advanced"
lang: en
track: kafka
kind: module
doc: advanced
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Monitoring: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md) (the same setup and topic `mon`). The code was run on Apache Kafka 4.3.1 with `confluent-kafka` 2.16.2.

## Offsets from the command line

`kafka-get-offsets.sh` prints the end (`--time -1`) and the start (`--time -2`) of the log per partition:
```python
print(kafka("kafka-get-offsets.sh", "--topic", "mon", "--time", "-1"))     # latest
print(kafka("kafka-get-offsets.sh", "--topic", "mon", "--time", "-2"))     # earliest
```

```text
mon:0:714
mon:1:243
mon:2:243
mon:0:0
mon:1:0
mon:2:0
```

The format is `topic:partition:offset`. The end minus the start is the number of records currently stored in a partition (subject to retention, [module 04](../04-topics-and-retention/basics.en.md)).

## The controller quorum

In KRaft mode the cluster metadata is managed by a quorum of controllers. Its state is shown by `kafka-metadata-quorum.sh`:
```python
print(kafka("kafka-metadata-quorum.sh", "describe", "--status"))
```

```text
ClusterId:              5L6g3nShT-eMCtK--X86sw
LeaderId:               1
LeaderEpoch:            1
HighWatermark:          470
MaxFollowerLag:         0
MaxFollowerLagTimeMs:   0
CurrentVoters:          [{"id": 1, "endpoints": ["CONTROLLER://localhost:9093"]}]
CurrentObservers:       []
```

Here there is one node, and it is the leader. In a cluster look at `LeaderId` (a leader exists and does not change), `LeaderEpoch` (frequent epoch changes mean re-elections), `MaxFollowerLag` and `MaxFollowerLagTimeMs` (a follower catches up with the leader) and the set of `CurrentVoters`.

## Partition sizes on disk

`kafka-log-dirs.sh --describe` shows the size of each partition in the log directory and replica lag:
```python
print(kafka("kafka-log-dirs.sh", "--describe", "--topic-list", "mon")[:400])
```

```text
Querying brokers for log directories information
Received log directory information from brokers 1
{"brokers":[{"broker":1,"logDirs":[{"partitions":[{"partition":"mon-2","size":2844,"offsetLag":0,"isFuture":false},{"partition":"mon-0","size":8483,"offsetLag":0,"isFuture":false},{"partition":"mon-1","size":2835,"offsetLag":0,"isFuture":false}],"error":null,"logDir":"/tmp/kraft-combined-logs"}]}],"v
```

Sizes are in bytes; `offsetLag` is the replica lag. A partition growing in size without growth in consumption hints that retention cannot keep the log clean (see [module 04](../04-topics-and-retention/advanced.en.md)).

## Broker metrics over JMX

Broker and controller metrics are published as JMX objects. **Remote JMX is disabled in Kafka by default** (documentation). For the experiment the broker was started with the `JMX_PORT` variable:

```bash
docker run -d --name kafkaj -e JMX_PORT=9999 apache/kafka:4.3.1
```

The `kafka-jmx.sh` tool from the image's `bin` directory reads the metrics. Every client tool in the same container has to be run with **`JMX_PORT` removed** (`env -u JMX_PORT …`): otherwise it tries to open the same port and fails.

```bash
docker exec kafkaj env -u JMX_PORT /opt/kafka/bin/kafka-jmx.sh \
  --jmx-url service:jmx:rmi:///jndi/rmi://localhost:9999/jmxrmi --one-time true \
  --object-name 'kafka.server:type=ReplicaManager,name=UnderReplicatedPartitions' \
  --object-name 'kafka.controller:type=KafkaController,name=ActiveControllerCount' \
  --object-name 'kafka.server:type=ReplicaManager,name=LeaderCount'
```

```text
"time","kafka.controller:type=KafkaController,name=ActiveControllerCount:Value","kafka.server:type=ReplicaManager,name=LeaderCount:Value","kafka.server:type=ReplicaManager,name=UnderReplicatedPartitions:Value"
1796214409865,1,0,0
```

A healthy single broker: one active controller, zero under-replicated partitions. After a load of 50,000 records of 200 bytes (the `kafka-producer-perf-test.sh` tool):

| Metric (MBean) | Value |
|---|---|
| `kafka.server:type=BrokerTopicMetrics,name=MessagesInPerSec` (`Count`) | 50000 |
| `kafka.server:type=BrokerTopicMetrics,name=BytesInPerSec` (`Count`) | 10498123 |
| `kafka.network:type=RequestMetrics,name=TotalTimeMs,request=Produce` (`Mean`, `99thPercentile`) | 0.98 ms and 3.57 ms |
| `kafka.server:type=KafkaRequestHandlerPool,name=RequestHandlerAvgIdlePercent` (`OneMinuteRate`) | 0.97 |
| `kafka.network:type=SocketServer,name=NetworkProcessorAvgIdlePercent` (`Value`) | 0.40 |
| `kafka.server:type=raft-metrics` (`current-state`, `current-leader`) | `leader`, 1 |

The documentation considers values above 0.3 normal for `RequestHandlerAvgIdlePercent` and `NetworkProcessorAvgIdlePercent`: below that the threads are overloaded ([module 10](../10-performance/overview.en.md)).

## Client statistics

The `confluent-kafka` client computes metrics itself and hands them over as a JSON string to `stats_cb` every `statistics.interval.ms`. The callback is served from `poll`:
```python
stats = []
c = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "stats-group2", "auto.offset.reset": "earliest",
              "enable.auto.commit": False, "statistics.interval.ms": 1000,
              "stats_cb": lambda s: stats.append(json.loads(s))})
c.subscribe(["mon"])
n = 0
while n < 200:                                              # read 200 records and commit
    m = c.poll(1.0)
    if m is not None and not m.error():
        n += 1
c.commit(asynchronous=False)
c.pause(c.assignment())                                     # stop fetching, keep polling for stats
end = time.time() + 6
while time.time() < end:
    c.poll(0.5)
last = stats[-1]
parts = last["topics"]["mon"]["partitions"]
print({p: (v["committed_offset"], v["hi_offset"], v["consumer_lag"]) for p, v in sorted(parts.items()) if p != "-1"})
print("group state:", last["cgrp"]["state"], "| rebalances:", last["cgrp"]["rebalance_cnt"])
c.close()
```

```text
{'0': (-1001, 714, -1), '1': (-1001, 243, -1), '2': (200, 243, 43)}
group state: up | rebalances: 1
```

For partition 2 the client showed offset 200, end 243 and lag 43. For partitions without a committed offset `committed_offset` is −1001 and `consumer_lag` is −1: the client does not know where to count from. That is a useful signal too: the group has no committed offsets. `cgrp.rebalance_cnt` counts rebalances.

## What to alert on

| Signal | Reason to alert |
|---|---|
| lag grows for several minutes | consumers cannot keep up or are stuck |
| `UnderReplicatedPartitions` > 0 | a replica lags or a broker is unavailable |
| `ActiveControllerCount` ≠ 1 across the cluster | no controller or two of them |
| `RequestHandlerAvgIdlePercent` < ~0.3 | the request threads are overloaded |
| frequent group rebalances | consumers crash or do not call `poll` in time |
| the quorum `LeaderEpoch` grows | KRaft leader re-elections |

The thresholds are a guide (the documentation gives norms for thread idle time and the controller count); tune them to your load.

## Best practices

- Monitor lag per group and partition, alert on the trend.
- Collect broker metrics over JMX into a monitoring system; protect JMX with authentication and the network.
- Collect client metrics (`statistics.interval.ms`, JMX of Java clients) the same way as broker metrics.
- Check `kafka-metadata-quorum.sh` and the number of active controllers.
- Watch partition sizes and retention ([module 04](../04-topics-and-retention/basics.en.md)).
- An alert on under-replicated partitions is the earliest the cluster offers.

## Common mistakes

- ❌ Enabling `JMX_PORT` on the broker and running tools in the same container without `env -u JMX_PORT` → ✅ remove the variable for client tools.
- ❌ Reading the lag of a group without committed offsets as zero → ✅ −1 and −1001 mean there is no offset.
- ❌ Expecting `stats_cb` to fire by itself → ✅ the callback runs only inside `poll`.
- ❌ JMX without authentication in production → ✅ authentication, TLS, a closed port.
- ❌ An alert on a single lag value → ✅ the trend and the maximum over partitions.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [07 · Replication and availability](../07-replication-and-availability/advanced.en.md) — under-replicated partitions
- Next module: [10 · Performance](../10-performance/overview.en.md)

## Sources

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: KRaft](https://kafka.apache.org/43/operations/kraft/)
- [librdkafka statistics](https://github.com/confluentinc/librdkafka/blob/master/STATISTICS.md)
