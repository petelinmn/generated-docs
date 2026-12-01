---
title: "Monitoring and operations: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 09-monitoring
part: 2
tags: [rabbitmq, prometheus, alarms, memory-alarm, connection-blocked, health-check, alerting]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Monitoring and operations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The code was run on a single RabbitMQ 4.4.1 node with pika 1.5.0.

## Prometheus

The `rabbitmq_prometheus` plugin serves metrics in the Prometheus text format on port 15692. In the `rabbitmq:4-management` image it is already enabled (`rabbitmq-plugins enable rabbitmq_prometheus` answered "Plugin configuration unchanged").

```python
wanted = ("rabbitmq_queue_messages_ready", "rabbitmq_queue_messages_unacked",
          "rabbitmq_queue_consumers", "rabbitmq_connections", "rabbitmq_channels")
for path in ("/metrics", "/metrics/per-object"):
    lines = get("http://localhost:15692" + path)[1].splitlines()
    print(path)
    for name in wanted[:5 if path == "/metrics" else 1]:
        print(" ", next(l for l in lines if l.startswith((name + " ", name + "{"))))
```

```text
/metrics
  rabbitmq_queue_messages_ready 7
  rabbitmq_queue_messages_unacked 3
  rabbitmq_queue_consumers 1
  rabbitmq_connections 1
  rabbitmq_channels 2
/metrics/per-object
  rabbitmq_queue_messages_ready{vhost="/",queue="mon"} 7
```

- The default address `/metrics` returns **aggregated** values per node (sums over queues): `rabbitmq_queue_messages_ready 7`.
- The address `/metrics/per-object` returns values **per queue** with labels: `rabbitmq_queue_messages_ready{vhost="/",queue="mon"} 7`. There are more series, so on large installations use it deliberately.
- The labels `rabbitmq_node` and `rabbitmq_cluster` in `rabbitmq_identity_info` tell nodes and clusters apart.
- `/metrics/detailed` returns nothing by default: groups are chosen with the `family` parameter (for example `queue_coarse_metrics`), and the metric prefix is `rabbitmq_detailed_`. With many queues it is cheaper than per-object.

Prometheus scrapes metrics on a schedule and keeps history, and alerts and graphs are built in Alertmanager and Grafana.

The RabbitMQ team publishes ready Grafana dashboards, the main one being [RabbitMQ-Overview](https://grafana.com/grafana/dashboards/10991). For production the documentation advises a scrape interval of at least 15 s. Prometheus and Alertmanager configuration is not covered here.

## Memory and disk alarms

The broker protects itself: when memory or disk space runs low it raises an **alarm** and blocks publishing connections. Experiment: the memory threshold was lowered to 10 MB (`rabbitmqctl set_vm_memory_high_watermark absolute 10MB`) and a message was published.

```python
reasons, unblocked = [], []
pub = pika.Connection(pika.ConnectionParameters("localhost", client_properties={"connection_name": "publisher"}))
pub.add_on_connection_blocked_callback(lambda c, frame: reasons.append(frame.method.reason))
pub.add_on_connection_unblocked_callback(lambda c, frame: unblocked.append(type(frame.method).__name__))
pch = pub.channel()

def state():
    return [c["state"] for c in api("/connections") if c["client_properties"].get("connection_name") == "publisher"]

sh("rabbitmqctl", "set_vm_memory_high_watermark", "absolute", "10MB")
try:
    time.sleep(3)
    pch.basic_publish("", "mon", b"during-alarm")
    time.sleep(7)
    status, body = get("http://localhost:15672/api/health/checks/alarms")
    print("health alarms:", status, [a["resource"] for a in json.loads(body)["alarms"]])
    print("blocked reasons:", reasons)
    print("conn state:", state())
    print("alarms command:", [l for l in sh("rabbitmq-diagnostics", "alarms").splitlines() if "alarm on" in l.lower()][:1])
    print("check_local_alarms:", sh("rabbitmq-diagnostics", "check_local_alarms"))
finally:
    sh("rabbitmqctl", "set_vm_memory_high_watermark", "0.6")
time.sleep(7)
print("health alarms after:", get("http://localhost:15672/api/health/checks/alarms"))
print("unblocked callback:", unblocked, "conn state:", state())
pub.close()
```

```text
health alarms: 503 ['memory']
blocked reasons: ['low on memory']
conn state: ['blocked']
alarms command: ['Memory alarm on node rabbit@d6cbdc45c2da']
check_local_alarms: This command is DEPRECATED and is a no-op. It will be removed in a future version.
Node rabbit@d6cbdc45c2da reported no local alarms
```

- `GET /api/health/checks/alarms` answered `503` and listed the node and resource (`memory`).
- The client got `Connection.Blocked` with reason `low on memory` through `add_on_connection_blocked_callback`; the end of the alarm came through `add_on_connection_unblocked_callback`. Both callbacks receive `(connection, method_frame)`: a function with one argument will not work.
- The connection state in the API is `blocked` (a connection that has published is paused). `blocking` means the connection will be blocked but has not published yet.

After the threshold was restored (`set_vm_memory_high_watermark 0.6`):

```text
health alarms after: (200, '{"status":"ok"}')
unblocked callback: ['Unblocked'] conn state: ['running']
```

The client should react to `blocked`: not pile messages up in memory and republish after `unblocked`.

By default the memory threshold is 0.6 of the available RAM (in containers the documentation advises an absolute value), and the free disk threshold `disk_free_limit` is only 50 MB, too little for production. Alarms are cluster-wide: one node going over blocks publishers on all of them. Consume-only connections are not blocked (per the documentation).

> In 4.4.1 `rabbitmq-diagnostics check_local_alarms` prints "This command is DEPRECATED and is a no-op" and does not show an alarm even when one is active. During an active memory alarm (verified) the HTTP check answered `503` and `rabbitmq-diagnostics alarms` printed `Memory alarm on node …`. Use those.

## What to alert on

Practice (from the documentation and operating experience); each needs thresholds tuned to your load:

| Signal | Reason to alert |
|---|---|
| `messages_ready` grows | consumers cannot keep up |
| `messages_unacknowledged` is large and does not fall | a stuck consumer or too large a prefetch |
| `consumers = 0` on an important queue | nobody reads |
| memory/disk alarms | the broker blocks publishers |
| connections/channels keep growing | a leak in the application |
| the dead-letter queue is non-empty | problem messages ([module 06](../06-dead-lettering-and-retries/advanced.en.md)) |

The documentation sets no numeric alert thresholds: choose them for your own load.

## Best practices

- Monitor queues, nodes and applications together; name connections.
- Collect metrics in Prometheus; on large installations enable per-object deliberately.
- Check `/api/health/checks/alarms` in liveness and readiness probes.
- React to `Connection.Blocked` in the client.
- Alert on the trend (growing depth), not only on a threshold.

## Common mistakes

- ❌ Relying on `check_local_alarms` → ✅ the HTTP health check (verified: the command is a no-op).
- ❌ Reading per-object metrics with a huge number of queues needlessly → ✅ aggregated ones.
- ❌ Ignoring `Connection.Blocked` in the client → ✅ pause publishing.
- ❌ Alerting only on depth → ✅ also on `consumers`, unacked, DLQ.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [05 · Reliability](../05-reliability/advanced.en.md) — publisher behaviour when blocked
- Next module: [10 · Flow control and performance](../10-performance/overview.en.md)

## Sources

- [Monitoring with Prometheus and Grafana](https://www.rabbitmq.com/docs/prometheus)
- [Alarms](https://www.rabbitmq.com/docs/alarms)
- [Memory Alarms / Memory Use](https://www.rabbitmq.com/docs/memory)
- [Connection Blocked notifications](https://www.rabbitmq.com/docs/connection-blocked)
