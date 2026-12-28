---
title: "Performance: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 10-performance
part: 2
tags: [kafka, performance, batching, linger, throughput, latency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Producers](../02-producers/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md) · **Time:** ~1.5 h

## What this module is about

A sale starts in the shop and the flow of orders grows tenfold. Kafka generally copes, but with unlucky settings the producer sends records one by one, the network is busy with tiny requests and the broker is nearly idle. On the other hand, settings "for speed" can turn sending a single order into a half-second wait. You need to understand what **throughput** (records per second) and **latency** (how long one record waits) depend on, and how to measure them without fooling yourself.

The module answers:

1. **Why is Kafka fast**, and what does the producer do to be fast?
2. **What is a batch**, and how do `linger.ms` and the batch size change speed and latency?
3. **How do you measure** speed so that the conclusions can be trusted?

After this module you can explain why batching gives an order of magnitude more records per second, measure your own load and choose a trade-off between latency and throughput. [Metrics](../09-monitoring/basics.en.md) are needed to see the bottleneck first and tune it second.

## Why Kafka is fast

Kafka is built to do nothing superfluous (per the Kafka documentation, section Design):

- **Sequential writes.** Records are appended to the end of the log ([module 01](../01-kafka-basics/basics.en.md)), and sequential disk writes are an order of magnitude faster than random ones.
- **The operating system page cache.** The broker keeps no cache of its own: recently written data sits in OS memory, and readers following the end of the log get it from memory without touching the disk.
- **Batches.** Records are collected into batches, and whole batches travel over the network, to disk and between brokers, not individual records.
- **Copying without extra steps** (zero-copy): data goes from a file to the network, bypassing a copy into program memory.

An analogy: a truck and couriers. Sending a thousand parcels with a thousand couriers is expensive: each one travels separately. Sending them in one truck (a batch) is cheap. But the truck has to be loaded: the longer you wait for parcels, the higher the dispatch delay. This deal "batch against waiting" is the center of the module.

```mermaid
flowchart LR
    A[produce<br/>record] --> Q[Client queue<br/>per partition]
    Q -->|batch closed:<br/>size reached<br/>or linger.ms passed| R[One request<br/>to the broker]
    R --> B[Broker:<br/>log + page cache]
    B --> D[Delivery report]
    D --> A2[on_delivery]
```

## Preparation

A broker from [module 01](../01-kafka-basics/basics.en.md#preparation) and `confluent-kafka` are needed. The shared file `perf_utils.py`:

```python
import json
import random
import time

from confluent_kafka import Producer
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"


def fresh_topic(name, partitions=3):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, partitions, 1)])[name].result()
            break
        except Exception as e:
            if "ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


random.seed(7)


def record(i):
    """An order-event record of exactly 1000 bytes."""
    body = {"id": i, "user": f"user-{random.randint(1, 5000)}",
            "event": random.choice(["view", "click", "buy"]),
            "path": f"/shop/item/{random.randint(1, 900)}",
            "session": "%032x" % random.getrandbits(128),
            "trace": "%0400x" % random.getrandbits(1600),
            "note": "customer viewed the product page and added it to the basket " * 6}
    return json.dumps(body).encode()[:1000].ljust(1000, b" ")


PAYLOAD = [record(i) for i in range(2000)]  # built once, so generating records costs nothing in the tests


def send(topic, count, **config):
    """Produce `count` records, wait for every delivery report, return (seconds, errors)."""
    errors = []
    producer = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    start = time.perf_counter()
    for i in range(count):
        while True:
            try:
                producer.produce(topic, PAYLOAD[i % len(PAYLOAD)],
                                 on_delivery=lambda err, msg: errors.append(err) if err else None)
                break
            except BufferError:  # local queue is full: let the client send something first
                producer.poll(0.01)
        if i % 1000 == 0:
            producer.poll(0)
    producer.flush()
    return time.perf_counter() - start, len(errors)


def compare(measure, configs, repeats=5):
    """Run every configuration `repeats` times in turn and keep the best run of each.

    One run on a laptop is too noisy to compare; interleaving cancels slow drift."""
    best = {label: float("inf") for label in configs}
    for _ in range(repeats):
        for label, config in configs.items():
            best[label] = min(best[label], measure(config))
    return best


def rate(count, seconds):
    return f"{count / seconds:,.0f} msg/s = {count * 1000 / seconds / 1e6:.0f} MB/s"
```

- `record` builds an order-event record of exactly 1000 bytes; `PAYLOAD` is a ready set so creating records is not part of the measurement.
- `send` sends `count` records and waits for delivery reports; when the local queue overflows (`BufferError`), the client lets it drain.
- `compare` runs all settings **in turn** several times and keeps each one's best result: a single run on a laptop is too noisy, and interleaving removes drift (background load, warm-up).
- `rate` converts time into records and megabytes per second.

**Absolute numbers in this module do not transfer to other hardware:** the broker and the client run on one machine, the client is one Python process. Ratios matter. The results below were obtained on a laptop with background containers running; in other runs the numbers differed severalfold.

## Batching

The `produce` method does not send a record at once: it puts it into the client's queue, and a background thread collects the records of one partition into a **batch** and sends it as one request. A batch closes when it reaches the required size (`batch.size`, `batch.num.messages`) or the waiting time `linger.ms` expires. A batch is the unit of everything: compression, writing to the log, replication and reading.

| Setting | Effect |
|---|---|
| `linger.ms` | how long to wait for a batch to fill: more means larger batches and higher latency |
| `batch.size`, `batch.num.messages` | the batch size limit |
| `compression.type` | batch compression: less network and disk, more CPU ([advanced theory](advanced.en.md)) |
| `acks` | how many replicas confirm a write ([module 07](../07-replication-and-availability/basics.en.md)) |
| number of partitions | write and read parallelism |

The experiment: 50,000 records of 1 KB each, four settings in turn, the best of five measurements.

`batching.py`:

```python
from perf_utils import compare, fresh_topic, rate, send

COUNT = 50_000
fresh_topic("perf")
send("perf", 20_000)  # warm-up: connections, page cache
configs = {
    "defaults": {},
    "linger.ms=0": {"linger.ms": 0},
    "linger.ms=50": {"linger.ms": 50},
    "no batching (1 record per batch)": {"batch.num.messages": 1, "linger.ms": 0},
}
for label, seconds in compare(lambda config: send("perf", COUNT, **config)[0], configs).items():
    print(f"{label:<32} {rate(COUNT, seconds)}")
```

```text
defaults                         45,551 msg/s = 46 MB/s
linger.ms=0                      48,315 msg/s = 48 MB/s
linger.ms=50                     43,473 msg/s = 43 MB/s
no batching (1 record per batch) 3,487 msg/s = 3 MB/s
```

Walkthrough:

- **Without batching** (one record per batch, the last line) speed fell about 13 times: each record pays for a separate request.
- The difference between `linger.ms` 0, 5 (default) and 50 is **within noise**: the Python client does not send records so fast that waiting for a batch changes anything. Batches fill on their own while the client is busy. On a faster client the effect of `linger.ms` is more visible.
- Do not make decisions from such numbers: measure on your own load first.

The growth of speed with batch size is visible when the number of records per batch (`batch.num.messages`) is limited, 30,000 records, three measurements:

```text
batch.num.messages=1         3,318 msg/s = 3 MB/s
batch.num.messages=10        10,415 msg/s = 10 MB/s
batch.num.messages=100       25,365 msg/s = 25 MB/s
batch.num.messages=10000     36,436 msg/s = 36 MB/s
```

Speed grows with the number of records in a batch, but slows down: from 1 to 100 the gain is 8 times, from 100 to 10,000 only 1.4 times. The first records of a batch pay off the request overhead; after that the gain is small.

## Defaults differ between clients

The default settings of the Java client and of librdkafka (which `confluent-kafka` is built on) **differ**:

| Setting | Java client 4.3 | librdkafka (confluent-kafka) |
|---|---|---|
| `linger.ms` | 5 (was 0, changed in 4.0) | 5 |
| batch size | `batch.size` 16384 bytes | `batch.size` 1000000 bytes and `batch.num.messages` 10000 |
| `acks` | `all` | `-1` (same as `all`) |
| `enable.idempotence` | `true` | `false` |
| `compression.type` | `none` | `none` |

So the advice "increase `batch.size` from 16 KB" makes no sense for librdkafka: it is already 1 MB there. Idempotence in librdkafka must be enabled explicitly ([module 05](../05-delivery-semantics/basics.en.md)).

## Latency against throughput

`linger.ms` is the direct price of batches: the producer waits to see whether another record arrives. If records come rarely, the waiting is pure lost time. The experiment: one record at a time with a pause, waiting for each delivery report.

`latency.py`:

```python
import time

from confluent_kafka import Producer

from perf_utils import BOOTSTRAP, PAYLOAD


def latencies(count, **config):
    """Per-record latency in ms (produce call to delivery report) for a slow trickle of records."""
    done = []
    producer = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    for i in range(count):
        before, started = len(done), time.perf_counter()
        producer.produce("perf", PAYLOAD[i],
                         on_delivery=lambda err, msg: done.append((time.perf_counter() - started) * 1000))
        while len(done) == before:  # wait for this record's delivery report
            producer.poll(0.0005)
        time.sleep(0.02)
    producer.flush()
    done.sort()
    return done[len(done) // 2], done[int(len(done) * 0.95)]


for linger in (0, 500):
    median, p95 = latencies(20, **{"linger.ms": linger})
    print(f"linger.ms={linger:<4} median {median:6.1f} ms   p95 {p95:6.1f} ms")
```

```text
linger.ms=0    median    2.5 ms   p95   47.0 ms
linger.ms=500  median  507.6 ms   p95  517.2 ms
```

- With `linger.ms=500` each single record waits half a second (median 507.6 ms) for the batch to "mature". That is the price of batching.
- The median is the typical value, p95 is the value that 95% of records do not exceed. For latency, look at percentiles, not the average: rare slow records get lost in an average.
- Small values (2.5 ms at `linger.ms=0`) are unreliable: Windows timers and background load add scatter (in another run the median was higher), while a difference of hundreds of milliseconds is stable.

## How to measure

- **Several runs in turn**, best or median — as in `compare`.
- **Warm-up:** the first records include connection setup and a cold cache.
- **Measure the bottleneck, not the whole rig.** The Python client, the network and the broker have different limits: if the client is 100% busy, you are not loading the broker.
- **Metrics first.** Without [monitoring](../09-monitoring/basics.en.md) (lag, broker load) tuning turns into guessing.

## When to use

The two tuning goals are opposed:

| Goal | What to change | Price |
|---|---|---|
| Maximum records per second | larger `linger.ms`, big batches, compression | higher send latency |
| Minimum latency | `linger.ms=0`, small batches | more write requests, lower throughput |
| Durability | `acks=all`, idempotence ([module 05](../05-delivery-semantics/basics.en.md)) | longer acknowledgements |

Batch exports and analytics events lean towards throughput. Payment confirmations and interactive requests lean towards latency.

| Criterion | Kafka | [RabbitMQ](../../../rabbitmq/modules/10-performance/basics.en.md) | A database as a queue |
|---|---|---|---|
| Main win | batches and sequential writes: hundreds of thousands of records per second per broker | low latency for individual messages | simplicity, transactions |
| Price of batching | latency of `linger.ms` | publisher confirms per message or per batch | locks and table load |
| Scale | partitions and brokers | queues and nodes | vertical growth |

The comparison numbers depend on hardware, data format and settings; they are guidelines, not measurements.

## Try it yourself

<details>
<summary>1. Why is speed an order of magnitude lower at <code>batch.num.messages=1</code>?</summary>

Each record goes in a separate request and carries all the overhead: the request header, broker processing, the delivery report. In the experiment speed was about 3 thousand records per second against tens of thousands with ordinary batching.

</details>

<details>
<summary>2. Set <code>linger.ms=500</code> and send one record with <code>flush()</code>. How long does sending take?</summary>

With `flush()` sending took about 14 ms: `flush()` makes the client send what has accumulated without waiting for `linger.ms`. If you only wait for the delivery report (a `poll` loop, as in `latency.py`), the record waits about 505 ms.

</details>

<details>
<summary>3. Why is p95 used to judge latency, not the average?</summary>

The average hides rare slow records: 5% of records with a large delay barely change the average, yet users notice them. A percentile shows the latency that a given share of records does not exceed.

</details>

## Common beginner mistakes

- ❌ Measuring with one run and one number → ✅ several runs in turn, best or median.
- ❌ Turning batching off "for latency" → ✅ lower `linger.ms` deliberately, understanding the price in requests.
- ❌ Transferring Java client settings to librdkafka → ✅ check the defaults of your own client.
- ❌ Measuring client speed and calling it broker speed → ✅ watch client, broker and network load separately.
- ❌ Optimizing without metrics → ✅ [monitoring](../09-monitoring/basics.en.md) first.
- ❌ Judging latency by the average → ✅ look at the median and p95/p99.

## Summary

- Kafka is fast thanks to sequential writes, the OS page cache, batches and copying without extra steps.
- The producer collects records into batches; a batch closes by size or by `linger.ms`.
- Batching gives an order of magnitude more records per second; without it each record pays for a separate request.
- `linger.ms` is a trade-off: more throughput, but higher latency of a single record.
- The defaults of the Java client and librdkafka differ; check your own.
- Measure in turn, look at percentiles and set up monitoring first.

**Next:** speed is there, but anyone can connect and read orders. How do you protect the cluster: encryption, authentication, access rights? The answer is in [module 11 · Security](../11-security/overview.en.md). Compression, the number of partitions and consumer fetch parameters are in the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — compression, partitions, consumer fetch
- Earlier: [02 · Producers](../02-producers/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md)
- Next module: [11 · Security](../11-security/overview.en.md)
- Analog in RabbitMQ: [Performance](../../../rabbitmq/modules/10-performance/basics.en.md)

## Sources

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Design (efficiency)](https://kafka.apache.org/43/design/design/)
- [librdkafka: Configuration](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
