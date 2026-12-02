---
title: "Flow control and performance: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [rabbitmq, performance, flow-control, credit-flow, disk-alarm, multiple-ack, queue-types]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Flow control and performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md) (the same caveats about measurements). The code was run on a single RabbitMQ 4.4.1 node with pika 1.5.0.

## Multiple acks

`basic_ack(tag, multiple=True)` acknowledges every message up to and including the tag in one frame. Experiment: prefetch 1000, an ack every hundred:

```python
ch.queue_purge("bench")
publish_confirmed_pipeline(conn.channel(), "bench", N)
print(f"consume prefetch 1000, multiple ack/100: {rate(N, consume(1000, ack_every=100))}")
```

```text
consume prefetch 1000, ack each: 31,525 msg/s
consume prefetch 1000, multiple ack/100: 65,555 msg/s
```

Multiple acks more than doubled the reading speed. The price is reprocessing of up to 100 messages if the consumer crashes between acks (all unacknowledged ones return to the queue), so the handler must be idempotent ([module 05](../05-reliability/advanced.en.md#idempotent-consumer)).

## Queue type and speed

5000 persistent messages with pipelined confirms, a durable queue of each type:

```python
N = 5000
persistent = pika.BasicProperties(delivery_mode=2)
for kind in ("classic", "quorum", "stream"):
    fresh("bench-" + kind, **{"x-queue-type": kind})
    seconds = publish_confirmed_pipeline(conn.channel(), "bench-" + kind, N, persistent)
    print(f"{kind:<7} {N} persistent pipelined confirms: {rate(N, seconds)}")
```

```text
classic 5000 persistent pipelined confirms: 24,506 msg/s
quorum  5000 persistent pipelined confirms: 19,579 msg/s
stream  5000 persistent pipelined confirms: 26,740 msg/s
```

A quorum queue is slower than classic (by about a fifth in this test): the write is replicated and confirmed by a majority. Pay for durability deliberately ([module 07](../07-queue-types/basics.en.md)). The sample is small and on one node; for a three-node cluster the documentation says quorum queue throughput falls as replicas are added and tails off noticeably beyond five nodes.

## Flow control

The broker does not let a publisher outrun consumers indefinitely. The mechanisms:

1. **Credit flow** — inside the broker processes pass messages to one another while the receiver has "credit"; if a queue cannot keep up, the pressure propagates back as far as the publisher's connection, which enters the `flow` state and is slowed.
2. **Alarms** for memory and disk — block publishers completely ([module 09](../09-monitoring/advanced.en.md#memory-and-disk-alarms)).
3. **Confirms and prefetch** — limit the client from its side.

Defaults read with `rabbitmqctl environment`:

```python
for line in sh("rabbitmqctl", "environment").splitlines():
    if any(k in line for k in ("credit_flow_default_credit", "disk_free_limit,", "vm_memory_high_watermark,", "heartbeat,", "frame_max", "channel_max")):
        print(line.strip())
```

```text
{credit_flow_default_credit,{400,200}},
{disk_free_limit,50000000},
{vm_memory_high_watermark,0.6},
```

An experiment with 300,000 persistent publishes with pipelined confirms, polling `/api/connections` every 0.2 s:

```python
import base64, json, urllib.request

def states():
    req = urllib.request.Request("http://localhost:15672/api/connections",
                                 headers={"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()})
    return {c["state"] for c in json.load(urllib.request.urlopen(req))}

fresh("bench")
seen, stop = set(), threading.Event()
def watch():
    while not stop.is_set():
        seen.update(states())
        time.sleep(0.2)
threading.Thread(target=watch, daemon=True).start()
seconds = publish_confirmed_pipeline(conn.channel(), "bench", 300_000, pika.BasicProperties(delivery_mode=2))
stop.set()
print(f"published 300k in {seconds:.2f} s")
print("connection states seen:", sorted(seen))
print("queued:", ch.queue_declare("bench", passive=True).method.message_count)
```

```text
published 300k in 12.42 s
connection states seen: ['running']
queued: 300000
```

The `flow` state could not be caught: neither with one publisher nor with six parallel ones (60,000 messages each into a quorum queue). Per the documentation an overloaded connection shows the state `flow` in `rabbitmqctl`, the management UI and the API; the client sees nothing but a slowdown.

The documentation describes credit flow as back pressure: the broker slows down connections that publish faster than queues can accept; no configuration is needed. The meaning of the pair `{400,200}` in `credit_flow_default_credit` is not explained there.

## The disk alarm

If free space is below `disk_free_limit` the broker blocks publishers. Experiment: the limit set above the available space (`rabbitmqctl set_disk_free_limit 2000GB`).

```python
def sh(*cmd):
    r = subprocess.run(["docker", "exec", "learn-rmq", *cmd], capture_output=True, text=True)
    return r.stdout.strip()

reasons = []
pub = pika.Connection(pika.ConnectionParameters("localhost"))
pub.add_on_connection_blocked_callback(lambda c, frame: reasons.append(frame.method.reason))
pch = pub.channel()
sh("rabbitmqctl", "set_disk_free_limit", "2000GB")
try:
    time.sleep(12)                                       # the disk check runs periodically
    pch.basic_publish("", "bench", b"x")
    time.sleep(3)
    print("blocked reasons:", reasons)
    print([l for l in sh("rabbitmq-diagnostics", "alarms").splitlines() if "alarm on" in l.lower()][:1])
finally:
    sh("rabbitmqctl", "set_disk_free_limit", "50000000")
time.sleep(12)
print(sh("rabbitmq-diagnostics", "alarms").splitlines()[-1])
pub.close()
```

```text
blocked reasons: ['low on disk']
['Free disk space alarm on node rabbit@9bbe5d6d6805']
Node rabbit@9bbe5d6d6805 reported no alarms, local or clusterwide
```

The client got `Connection.Blocked` with the reason `low on disk`; `rabbitmq-diagnostics alarms` showed the alarm. After the limit was restored (`50000000`) the alarm cleared: `reported no alarms, local or clusterwide`. The limit fires only when free space is below it: at the default (50 MB) there is no alarm.

## Best practices

- Pipelined publisher confirms, multiple consumer acks.
- Prefetch per task: tens to hundreds for fast tasks, 1 to a few for long ones.
- Large data goes to storage, a reference in the message.
- Watch queue depth and alarms; keep headroom on disk and memory.
- Quorum for important data, classic for fast simple queues.
- Load-test on the target hardware before launch.

## Common mistakes

- ❌ A multiple ack without idempotency → ✅ an idempotent handler.
- ❌ Comparing queue types from one run on a laptop → ✅ measure in the target environment.
- ❌ Expecting the disk alarm to fire at any limit → ✅ it fires when free space is below the limit.
- ❌ Not reacting to `Connection.Blocked` → ✅ pause publishing.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [07 · Queue types](../07-queue-types/advanced.en.md), [09 · Monitoring](../09-monitoring/advanced.en.md)
- Next module: [11 · Security](../11-security/overview.en.md)

## Sources

- [Flow Control](https://www.rabbitmq.com/docs/flow-control)
- [Alarms](https://www.rabbitmq.com/docs/alarms)
- [Disk Alarms](https://www.rabbitmq.com/docs/disk-alarms)
- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
