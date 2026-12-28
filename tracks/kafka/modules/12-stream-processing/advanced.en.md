---
title: "Stream processing: advanced"
lang: en
track: kafka
kind: module
doc: advanced
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Stream processing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Time, windows, joins and what is behind Kafka Streams.

## Windows and late events

```python
SECOND = 1000
produce("clicks", [("ann", {"n": 1}, 1_000 * SECOND), ("ann", {"n": 1}, 1_004 * SECOND),
                   ("ann", {"n": 1}, 1_012 * SECOND), ("ann", {"n": 1}, 1_007 * SECOND),   # arrives late
                   ("ann", {"n": 1}, 1_031 * SECOND), ("ann", {"n": 1}, 1_002 * SECOND)])  # arrives very late

size, grace = 10 * SECOND, 5 * SECOND
windows, stream_time, dropped = {}, 0, []
for key, _, ts in read_all("clicks"):
    stream_time = max(stream_time, ts)
    start = ts - ts % size
    if start + size + grace <= stream_time:
        dropped.append(ts // SECOND)
        continue
    windows[start // SECOND] = windows.get(start // SECOND, 0) + 1

print("tumbling windows:", dict(sorted(windows.items())))
print("dropped as too late:", dropped)
```

```text
tumbling windows: {1000: 3, 1010: 1, 1030: 1}
dropped as too late: [1002]
```

A window is defined by the event time in the record. Event 1007 arrived after 1012 yet fits within the grace period; 1002 arrived when stream time was already 1031 and was dropped. A longer grace means a more accurate result that becomes final later.

## Window types

```python
times = [1000, 1004, 1007, 1012, 1031]

hopping = {}                                    # size 10 s, advance 5 s
for t in times:
    for start in range(t - t % 5 - 5, t - t % 5 + 1, 5):
        hopping[start] = hopping.get(start, 0) + 1
print("hopping:", dict(sorted(hopping.items())))

sessions = []                                   # a gap of more than 6 s starts a new session
for t in times:
    if sessions and t - sessions[-1][1] <= 6:
        sessions[-1][1] = t
        sessions[-1][2] += 1
    else:
        sessions.append([t, t, 1])
print("sessions:", [tuple(s) for s in sessions])
```

```text
hopping: {995: 2, 1000: 3, 1005: 2, 1010: 1, 1025: 1, 1030: 1}
sessions: [(1000, 1012, 4), (1031, 1031, 1)]
```

| Window | Trait |
|---|---|
| Tumbling | fixed size, no overlap |
| Hopping | fixed size with an advance smaller than the size: an event falls into several windows |
| Sliding | defined by the time difference between the events themselves |
| Session | grows while pauses stay below a threshold |

## Stream and table

```python
produce("customers", [("ann", {"city": "Riga"}), ("bob", {"city": "Oslo"}), ("ann", {"city": "Bern"})])

table = {key: value for key, value, _ in read_all("customers")}   # the latest value per key
for key, order, _ in read_all("orders"):
    print(key, order["total"], table.get(key, {}).get("city"))
```

```text
ann 40 Bern
bob 900 Oslo
ann 700 Bern
```

A table is the latest value per key; a compacted topic keeps exactly that. The join takes the city at processing time: historical orders get the new address.

To join partitioned streams the topics need the same number of partitions and the same key-to-partition mapping. Otherwise Kafka Streams redistributes data through a repartition topic, while a `GlobalKTable` copies the whole table to every instance.

## Internal topics

After running WordCount the cluster has these topics:

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --list
streams-plaintext-input
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-repartition
streams-wordcount-output
```

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --describe --entity-type topics --entity-name streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog
cleanup.policy=compact
```

The `changelog` is the log of the local state store: after a failure another instance restores the counts from it. It is compacted so it does not grow forever. The `repartition` topic exists because `groupBy` changes the key. The group is named after `application.id`:

```console
$ kafka-groups.sh --bootstrap-server localhost:9092 --list
GROUP                  TYPE                   PROTOCOL              
streams-wordcount      Classic                consumer               
```

## Related materials

- [Expert theory](expert.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- module 13 of the roadmap (Internals)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)

## Sources

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
