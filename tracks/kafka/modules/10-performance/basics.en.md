---
title: "Performance: basics"
lang: en
track: kafka
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [kafka,performance,batching,compression,throughput,latency,tuning]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Producers](../02-producers/basics.en.md), [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

One Apache Kafka 4.3.1 broker in Docker (`apache/kafka:4.3.1`, container `kafka`) and `confluent-kafka` 2.16.2 (librdkafka 2.16.0) on the same machine (Docker Desktop on Windows); the outputs are copied from the runs. **Absolute numbers do not carry over to your hardware:** the broker and the client share the machine, the client is a single Python process that itself hits a limit of about 300–400k records per second. The **ratios** are useful, and not all of them: the speed of one and the same setting varied twofold between runs while foreign containers were running on the machine. So the comparisons below work like this: the settings run in turn, and the best of five runs is kept. The common setup:
```python
import json, random, subprocess, threading, time
from confluent_kafka import Consumer, Producer
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"
admin = AdminClient({"bootstrap.servers": BOOTSTRAP})

def kafka(tool, *args):
    """Run a Kafka CLI tool inside the container and return its output."""
    cmd = ["docker", "exec", "kafka", f"/opt/kafka/bin/{tool}", "--bootstrap-server", "localhost:9092", *args]
    r = subprocess.run(cmd, capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def fresh(topic, partitions=3, **config):
    if topic in admin.list_topics().topics:
        admin.delete_topics([topic])[topic].result()
        time.sleep(1)
    admin.create_topics([NewTopic(topic, partitions, 1, config=config)])[topic].result()
    time.sleep(1)

random.seed(7)
def record(i):
    """A JSON-like record of about 1 KB: realistic, compressible text."""
    body = {"id": i, "user": f"user-{random.randint(1, 5000)}", "event": random.choice(["view", "click", "buy"]),
            "path": f"/shop/item/{random.randint(1, 900)}", "ua": "Mozilla/5.0 (X11; Linux x86_64)",
            "session": "%032x" % random.getrandbits(128), "trace": "%0400x" % random.getrandbits(1600),
            "note": "customer viewed the product page and added it to the basket " * 6}
    return json.dumps(body).encode()[:1000].ljust(1000, b" ")

PAYLOAD = [record(i) for i in range(2000)]               # reused, so generation costs nothing

def topic_bytes(topic):
    """Bytes the broker stored for a topic (kafka-log-dirs)."""
    out = kafka("kafka-log-dirs.sh", "--describe", "--topic-list", topic)
    data = json.loads(out[out.index("{"):])
    return sum(p["size"] for d in data["brokers"][0]["logDirs"] for p in d["partitions"])

def send(topic, n, **config):
    """Produce n records, wait for every delivery report, return (seconds, errors)."""
    errors = []
    p = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    start = time.perf_counter()
    for i in range(n):
        while True:
            try:
                p.produce(topic, PAYLOAD[i % len(PAYLOAD)], on_delivery=lambda err, msg: errors.append(err) if err else None)
                break
            except BufferError:
                p.poll(0.01)
        if i % 1000 == 0:
            p.poll(0)
    p.flush()
    return time.perf_counter() - start, len(errors)

def compare(measure, configs, reps=5):
    """Run every configuration `reps` times in turn and keep the best run of each.

    One run on a laptop is too noisy to compare; interleaving cancels slow drift."""
    best = {label: float("inf") for label in configs}
    for _ in range(reps):
        for label, cfg in configs.items():
            best[label] = min(best[label], measure(cfg))
    return best

def rate(n, seconds):
    return f"{n / seconds:,.0f} msg/s = {n * 1000 / seconds / 1e6:.0f} MB/s"
```

## What write speed is made of

A producer does not send records one by one. The `produce` method puts a record into a queue, and a background thread gathers the records of one partition into a **batch** and sends it in one request. A batch closes when it reaches the needed size (`batch.size`, `batch.num.messages`) or the waiting time `linger.ms` runs out. A batch is the unit of everything: compression, writing to the log, replication and reading.

| What | Effect |
|---|---|
| `linger.ms` | how long to wait for a batch to fill: more means bigger batches and higher latency |
| `batch.size`, `batch.num.messages` | the batch size limit |
| `compression.type` | batch compression: less network and disk, more CPU |
| `acks` | how many replicas confirm a write ([module 07](../07-replication-and-availability/basics.en.md)) |
| the number of partitions | write and read parallelism |

## Batching

Experiment: 50,000 records of 1 KB, four settings in turn:
```python
N = 50_000
fresh("perf")
send("perf", 20_000)                                        # warm-up
configs = {"defaults": {}, "linger.ms=0": {"linger.ms": 0}, "linger.ms=50": {"linger.ms": 50},
           "no batching (1 record per batch)": {"batch.num.messages": 1, "linger.ms": 0}}
for label, seconds in compare(lambda cfg: send("perf", N, **cfg)[0], configs).items():
    print(f"{label:<32} {rate(N, seconds)}")
```

```text
defaults                         295,400 msg/s = 295 MB/s
linger.ms=0                      231,353 msg/s = 231 MB/s
linger.ms=50                     297,363 msg/s = 297 MB/s
no batching (1 record per batch) 8,217 msg/s = 8 MB/s
```

- **Without batching** (one record per batch) speed fell 35 times: every record pays for a request of its own.
- The difference between `linger.ms` 0, 5 (the default) and 50 on this rig is **within noise**: the Python client cannot generate the load at which waiting for a batch matters. With a faster client and network the effect appears earlier.
- Do not decide on such numbers: measure your own load first.

## Defaults differ between clients

The defaults in the Java client and in librdkafka (which `confluent-kafka` is built on) **differ**:

| Setting | Java client 4.3 | librdkafka (confluent-kafka) |
|---|---|---|
| `linger.ms` | 5 (was 0, changed in 4.0) | 5 |
| batch size | `batch.size` 16384 bytes | `batch.size` 1000000 bytes and `batch.num.messages` 10000 |
| `acks` | `all` | `-1` (the same as `all`) |
| `enable.idempotence` | `true` | `false` |
| `compression.type` | `none` | `none` |

So the advice "raise `batch.size` from 16 KB" makes no sense for librdkafka: it is already 1 MB there. Idempotence in librdkafka has to be switched on explicitly ([module 05](../05-delivery-semantics/basics.en.md)).

## Latency against throughput

`linger.ms` is the direct price of batches. Experiment: one record at a time with a pause, waiting for the delivery report:
```python
def latencies(n, **config):
    """Per-record latency in ms (produce call to delivery report) for a slow trickle of records."""
    done = []
    p = Producer({"bootstrap.servers": BOOTSTRAP, **config})
    for i in range(n):
        before, t0 = len(done), time.perf_counter()
        p.produce("perf", PAYLOAD[i], on_delivery=lambda err, msg: done.append((time.perf_counter() - t0) * 1000))
        while len(done) == before:                          # wait for this record's delivery report
            p.poll(0.0005)
        time.sleep(0.02)
    p.flush()
    done.sort()
    return done[len(done) // 2], done[int(len(done) * 0.95)]

for linger in (0, 500):
    median, p95 = latencies(20, **{"linger.ms": linger})
    print(f"linger.ms={linger:<4} median {median:6.1f} ms   p95 {p95:6.1f} ms")
```

```text
linger.ms=0    median   43.8 ms   p95   48.6 ms
linger.ms=500  median  511.1 ms   p95  516.9 ms
```

At `linger.ms=500` every single record waits half a second for the batch to "ripen". The 43.8 ms at `linger.ms=0` is an overestimate: other runs on this very machine gave 1.2 ms (Windows timers and background load), so for small latencies the numbers are unreliable, while a difference of hundreds of milliseconds is reliable.

## Common beginner mistakes

- ❌ Measuring with one run and one number → ✅ several runs in turn, the best or the median.
- ❌ Switching batching off "for latency" → ✅ lower `linger.ms` deliberately, knowing the price in requests.
- ❌ Carrying Java client settings over to librdkafka → ✅ check the defaults of your own client.
- ❌ Measuring the client's speed and taking it for the broker's → ✅ watch the load of the client, broker and network separately.
- ❌ Optimising without metrics → ✅ [monitoring](../09-monitoring/basics.en.md) first.

## Related materials

- Next: [advanced theory](advanced.en.md) — compression, partitions, consumer fetching
- Before: [02 · Producers](../02-producers/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md)
- Next module: [11 · Security](../11-security/overview.en.md)
- RabbitMQ analogue: [Performance](../../../rabbitmq/modules/10-performance/basics.en.md)

## Sources

- [Apache Kafka: Producer configs](https://kafka.apache.org/43/configuration/producer-configs/)
- [Apache Kafka: Design (efficiency)](https://kafka.apache.org/43/design/design/)
- [librdkafka: Configuration](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
