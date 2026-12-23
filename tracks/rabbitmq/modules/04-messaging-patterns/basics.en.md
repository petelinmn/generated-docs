---
title: "Messaging patterns: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 04-messaging-patterns
part: 1
tags: [rabbitmq, work-queue, publish-subscribe, routing, rpc, correlation-id, reply-to]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Messaging patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md), [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md) · **Time:** ~2 h

## What this module is about

Exchanges ([module 02](../02-exchanges-and-routing/basics.en.md)) and queues with acknowledgements ([module 03](../03-queues-and-delivery/basics.en.md)) combine into standard schemes. An online shop meets them constantly: heavy tasks (building an invoice) must be spread over several workers; the "order created" event must reach every subscribed service; one service reads the error log while another reads the whole log; and the pricing service sometimes has to answer the question "how much is this cart".

The module covers four patterns:

1. **Work queue** — distributing tasks to a group of workers.
2. **Publish/subscribe** — broadcasting to all subscribers.
3. **Routing** — selective subscription by keys.
4. **RPC** — request and reply over queues.

After the module you will be able to choose a pattern from a task description and build it from exchanges and queues. The next step is [reliability](../05-reliability/basics.en.md): how not to lose a message at publishing.

## How the patterns are built

All four patterns are made of the same bricks (exchange, queue, binding). They differ in **who shares the messages and who copies them**. An analogy: a newspaper office. One stack of assignments can lie on a desk and reporters take from it in turn (work queue); every reporter can get a copy of the issue (publish/subscribe); only the relevant sections can be sent out (routing); or a request can go to the archive and the answer arrives on a separate form (RPC).

```mermaid
flowchart LR
    subgraph WQ[Work queue]
        P1[Publisher] --> Q1[(tasks)]
        Q1 --> W1[Worker 1]
        Q1 --> W2[Worker 2]
    end
    subgraph PS[Publish/subscribe]
        P2[Publisher] --> X2{{fanout}}
        X2 --> Q2[(queue A)] --> S1[Subscriber A]
        X2 --> Q3[(queue B)] --> S2[Subscriber B]
    end
```

| Pattern | Exchange | Queues | Meaning |
|---|---|---|---|
| Work queue | default | one shared | each message goes to one worker |
| Publish/subscribe | fanout | one per subscriber | every message goes to all |
| Routing | direct (or topic) | one per interest | the subscriber chooses keys |
| RPC | default | request queue + reply queue | request and reply linked by `correlation_id` |

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared `rabbit_utils.py` for all the examples:

```python
import pika


def connect():
    """Open a new connection and return it; each worker or subscriber uses its own."""
    return pika.Connection(pika.ConnectionParameters("localhost"))


connection = connect()
channel = connection.channel()  # the main channel used by the publisher side


def fib(n):
    a, b = 0, 1
    for _ in range(n):
        a, b = b, a + b
    return a
```

- `connect()` opens a new connection: every worker and subscriber has its own, like separate processes.
- `channel` is the publisher's channel; `fib` is a "heavy" function for the RPC example.
- A `basic_consume` handler runs on the `pika` worker thread, so `time.sleep` is enough in the examples to wait for the result.

## Work queue

Task: build invoices for ten orders. The work is heavy, so it is spread over several workers. One queue, several consumers: the broker hands out messages in turn, and `prefetch_count=1` ([module 03](../03-queues-and-delivery/basics.en.md#prefetch-and-fairness)) stops a slow worker from hoarding tasks.

`work_queue.py`: worker `w1` spends 0.5 s per task, `w2` spends 0.05 s.

```python
import time

import pika

from rabbit_utils import channel, connect

channel.queue_declare("tasks", durable=True)
channel.queue_purge("tasks")
done = {"w1": [], "w2": []}


def start_worker(name, delay):
    conn = connect()
    ch = conn.channel()
    ch.basic_qos(prefetch_count=1)  # one unacknowledged task at a time

    def on_task(ch, method, properties, body):
        time.sleep(delay)  # pretend to work
        done[name].append(body.decode())
        ch.basic_ack(method.delivery_tag)  # acknowledge after the work

    ch.basic_consume("tasks", on_task)
    return conn


slow = start_worker("w1", 0.5)
fast = start_worker("w2", 0.05)
for i in range(10):
    channel.basic_publish("", "tasks", f"job{i}".encode(),
                          pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
time.sleep(2)
counts = {name: len(jobs) for name, jobs in done.items()}
print("work queue:", counts, "total", sum(counts.values()))
slow.close()
fast.close()
channel.queue_delete("tasks")
```

```text
work queue: {'w1': 2, 'w2': 8} total 10
```

Walk-through:

- All ten tasks are done (`total 10`), each by exactly one worker.
- The fast worker took eight tasks and the slow one two: the broker hands out the next task to whoever acknowledged the previous one. Distribution goes "by readiness", not equally; the exact numbers vary slightly between runs, but the fast worker always takes the majority.
- The acknowledgement comes **after** the work: if a worker crashes, the task returns to the queue ([module 03](../03-queues-and-delivery/basics.en.md#ack-nack-reject)). The tasks are persistent and the queue is durable so as to survive a broker restart.

## Publish/subscribe

Task: every subscribed service must receive a log event: storage, monitoring, notifications. A fanout exchange copies each message to all bound queues. Each subscriber has its own **temporary queue**: `queue_declare("", exclusive=True)` asks the broker to invent the name, and the queue disappears with the connection.

`pubsub.py`:

```python
import time

from rabbit_utils import channel, connect

channel.exchange_declare("logs", "fanout")
received = {"A": [], "B": [], "C": []}


def subscribe(name):
    conn = connect()
    ch = conn.channel()
    queue_name = ch.queue_declare("", exclusive=True).method.queue  # the broker picks the name
    ch.queue_bind(queue_name, "logs")
    ch.basic_consume(queue_name, lambda ch, m, p, body: received[name].append(body.decode()),
                     auto_ack=True)
    return conn, queue_name


conn_a, queue_a = subscribe("A")
conn_b, _ = subscribe("B")
print("server-named queue:", queue_a.startswith("amq.gen-"))
for i in range(3):
    channel.basic_publish("logs", "", f"log{i}".encode())
time.sleep(0.5)
print("pub/sub:", {name: received[name] for name in ("A", "B")})

conn_c, _ = subscribe("C")  # joins after the first three messages
channel.basic_publish("logs", "", b"log3")
time.sleep(0.5)
print("late subscriber:", received["C"])
for conn in (conn_a, conn_b, conn_c):
    conn.close()
channel.exchange_delete("logs")
```

```text
server-named queue: True
pub/sub: {'A': ['log0', 'log1', 'log2'], 'B': ['log0', 'log1', 'log2']}
late subscriber: ['log3']
```

Walk-through:

- The temporary queue name starts with `amq.gen-` — the broker issued it.
- A and B each received a **full copy** of the three messages.
- Subscriber C joined later and saw only `log3`: fanout stores nothing, and a message published when **zero** queues are bound is lost.

## Routing by key

Task: the alerting service needs only errors, and the archive needs all levels. A direct exchange delivers a message to the queues whose binding key equals the routing key. One queue may have several bindings.

`routing.py`:

```python
import time

from rabbit_utils import channel, connect

channel.exchange_declare("severity", "direct")
received = {"errors": [], "all": []}


def subscribe(name, keys):
    conn = connect()
    ch = conn.channel()
    queue_name = ch.queue_declare("", exclusive=True).method.queue
    for key in keys:
        ch.queue_bind(queue_name, "severity", routing_key=key)  # one binding per key
    ch.basic_consume(queue_name,
                     lambda ch, m, p, body: received[name].append((m.routing_key, body.decode())),
                     auto_ack=True)
    return conn


errors_only = subscribe("errors", ["error"])
everything = subscribe("all", ["info", "warning", "error"])
for key in ("info", "warning", "error"):
    channel.basic_publish("severity", key, f"{key}-msg".encode())
time.sleep(0.5)
print("routing:", received)
errors_only.close()
everything.close()
channel.exchange_delete("severity")
```

```text
routing: {'errors': [('error', 'error-msg')], 'all': [('info', 'info-msg'), ('warning', 'warning-msg'), ('error', 'error-msg')]}
```

The `errors` subscriber received only `error`, and `all` received all three messages. The message with the key `error` landed in **both** queues: it matches both bindings. For hierarchical keys (`orders.eu.created`) use a topic exchange instead of direct ([module 02](../02-exchanges-and-routing/basics.en.md#topic)).

## RPC

Task: the cart service needs a value computed by another service and must wait for the answer. Request-reply over queues: the client sends a request to the queue `rpc` and states in the properties **where** to reply (`reply_to`) and **how to recognize** the reply (`correlation_id`). The server replies to the queue from `reply_to` and copies `correlation_id`. Here the function `fib` plays the "server" and the client sends three requests at once.

`rpc.py`:

```python
import time
import uuid

import pika

from rabbit_utils import channel, connect, fib

channel.queue_declare("rpc", durable=True)
channel.queue_purge("rpc")


def on_request(ch, method, properties, body):  # the server side
    result = str(fib(int(body))).encode()
    ch.basic_publish("", properties.reply_to, result,
                     pika.BasicProperties(correlation_id=properties.correlation_id))
    ch.basic_ack(method.delivery_tag)


server = connect()
server.channel().basic_consume("rpc", on_request)

client = connect()  # the client side
client_channel = client.channel()
replies = {}
reply_queue = client_channel.queue_declare("", exclusive=True).method.queue
client_channel.basic_consume(
    reply_queue, lambda ch, m, p, body: replies.__setitem__(p.correlation_id, body.decode()),
    auto_ack=True)

sent = []
for n in (10, 20, 5):
    correlation_id = str(uuid.uuid4())
    sent.append((n, correlation_id))
    client_channel.basic_publish("", "rpc", str(n).encode(),
                                 pika.BasicProperties(reply_to=reply_queue,
                                                      correlation_id=correlation_id))
time.sleep(0.5)
print("rpc:", [(n, replies.get(cid)) for n, cid in sent])
server.close()
client.close()
channel.queue_delete("rpc")
```

```text
rpc: [(10, '55'), (20, '6765'), (5, '5')]
```

Walk-through:

- For each request the client created a `correlation_id` and remembered the mapping "argument → identifier".
- The replies arrived in one queue `reply_queue`, and each found its request by `correlation_id`: `fib(10)=55`, `fib(20)=6765`, `fib(5)=5`.
- One reply queue serves many requests; there is no need for a queue per request.

If the server is not running, the request waits in the queue and no reply comes. `rpc_no_server.py`:

```python
import time

import pika

from rabbit_utils import channel, connect

channel.queue_declare("rpc", durable=True)
channel.queue_purge("rpc")

client = connect()
client_channel = client.channel()
replies = []
reply_queue = client_channel.queue_declare("", exclusive=True).method.queue
client_channel.basic_consume(reply_queue, lambda ch, m, p, body: replies.append(body), auto_ack=True)
client_channel.basic_publish("", "rpc", b"1",
                             pika.BasicProperties(reply_to=reply_queue, correlation_id="x"))
time.sleep(0.5)
print("reply received:", bool(replies), "| requests waiting:",
      channel.queue_declare("rpc", passive=True).method.message_count)
client.close()
channel.queue_delete("rpc")
```

```text
reply received: False | requests waiting: 1
```

The client received no reply, and the request stayed in the queue: the broker does not report that the server is absent. That is why in RPC the client sets its own **timeout** and decides what to do next. More in the [advanced theory](advanced.en.md).

## When to use

| Task | Pattern |
|---|---|
| Heavy background tasks, spread over several workers | work queue |
| An event must reach all services | publish/subscribe |
| Different services need different event categories | routing (direct or topic) |
| A computation result is needed from another service | RPC |
| The answer is needed immediately and with a guarantee | a plain HTTP call, not a queue |

| Criterion | RabbitMQ patterns | [Kafka](../../../kafka/modules/03-consumers-and-groups/basics.en.md) | HTTP call between services |
|---|---|---|---|
| Spreading tasks over a group | work queue, the broker picks the worker | a consumer group shares partitions | a load balancer |
| Broadcasting to all | fanout, a queue per subscriber | each group has its own offset | the publisher knows everyone |
| Subscription by pattern | direct, topic | no, the consumer filters | no |
| Request-reply | RPC via `reply_to` | not intended for it | the natural way |
| If the recipient is unavailable | the message waits in the queue | the message waits in the log | an error at the client |

## Try it yourself

<details>
<summary>1. Remove <code>basic_qos</code> from <code>work_queue.py</code>. How does the result change after 2 seconds?</summary>

The broker immediately hands out messages equally: five tasks to each worker. The slow worker cannot finish its share, and in two seconds fewer than ten tasks are done: in a verification run `{'w1': 3, 'w2': 5} total 8`, with the remaining two still held by `w1`. The fast worker idles while the slow one struggles with its share.

</details>

<details>
<summary>2. In <code>pubsub.py</code> bind both subscribers to one named queue instead of temporary ones. What does each receive?</summary>

The subscribers become competing consumers of one queue: messages are shared between them instead of copied. In a verification run with four messages A received `log0` and `log2`, B received `log1` and `log3`. For each to get a copy, each subscriber needs its own queue.

</details>

<details>
<summary>3. The RPC server does not copy <code>correlation_id</code> into the reply. What happens?</summary>

The reply reaches the client, but with an empty `correlation_id`, and the client cannot link it to a request: all three replies land in the dictionary under the same key `None` (in a verification run: `{None: '5'}`, each next one overwrites the previous), and a lookup by the request identifier returns `None`.

</details>

## Beginner mistakes

- ❌ One consumer on a shared queue in pub/sub → ✅ a queue per subscriber (otherwise messages are shared, not copied).
- ❌ Publishing to a fanout before the subscribers exist → ✅ queues and bindings first, then publish.
- ❌ Not copying `correlation_id` into the reply → ✅ the client cannot link the reply to the request.
- ❌ A work queue without prefetch and without a manual ack → ✅ `basic_qos(1)` and `basic_ack` after the work.
- ❌ A named queue for a temporary subscriber → ✅ `queue_declare("", exclusive=True)`.
- ❌ RPC without a timeout → ✅ the client limits the wait itself.

## Summary

- A work queue splits tasks among workers; with `prefetch_count=1` the fast one takes more.
- Publish/subscribe copies the message to every subscriber: each has its own queue; a latecomer does not get old messages.
- Routing selects messages by key: a queue may have several bindings, and a message lands in every matching queue.
- RPC is built on `reply_to` and `correlation_id`; with no server the request just waits in the queue.
- The patterns differ in who shares the messages and who copies them.

**Next:** when publishing, the publisher does not know whether the message reached the broker and the queue. What happens on a network failure, and how to learn that a message went nowhere? See [module 05 · Reliability](../05-reliability/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — direct reply-to, RPC timeouts, choosing a pattern
- Before: [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md)
- Next module: [05 · Reliability](../05-reliability/basics.en.md)
- Analogue in another track: [background jobs in C#](../../../csharp/recipes/background-jobs/overview.en.md)

## Sources

- [RabbitMQ tutorials](https://www.rabbitmq.com/tutorials)
- [Direct Reply-to](https://www.rabbitmq.com/docs/direct-reply-to)
- [Exchanges](https://www.rabbitmq.com/docs/exchanges)
