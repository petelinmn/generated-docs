---
title: "Federation and Shovel: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, reconnect, shovel-status, federation-status, policy]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Federation and Shovel: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md) (the same two-broker rig). The code was run on RabbitMQ 4.4.1 with pika 1.5.0.

## A source failure

What does a shovel do when its source is unavailable? The broker `rmqa` is stopped and started again, the first time with the default setting, the second with a `reconnect-delay` of 20 seconds:

```python
def shovel_line():
    return [l.replace("\t", " | ")[:140] for l in run("rmqb", "rabbitmqctl", "shovel_status").splitlines() if l.startswith("s1")]

def wait_until_running(limit=90):
    start = time.time()
    while time.time() - start < limit and not any(" | running | " in l for l in shovel_line()):
        time.sleep(1)
    return time.time() - start

def outage(label):
    subprocess.run(["docker", "stop", "rmqa"], capture_output=True)
    time.sleep(3)
    print(label, "source down:", shovel_line())
    subprocess.run(["docker", "start", "rmqa"], capture_output=True)
    time.sleep(8)                                      # wait for the broker to boot
    print("   seconds until running again: %.0f" % wait_until_running())

outage("default reconnect-delay (1 s):")
shovel = {**shovel, "reconnect-delay": 20}             # the shovel from the basics, now with a long pause
run("rmqb", "rabbitmqctl", "set_parameter", "shovel", "s1", json.dumps(shovel))
time.sleep(3)
outage("reconnect-delay 20 s:")
```

```text
default reconnect-delay (1 s): source down: ['s1 | dynamic | terminated |  |  | / | 2026-12-02 12:08:34 | "failed to connect to source"']
   seconds until running again: 1
reconnect-delay 20 s: source down: ['s1 | dynamic | terminated |  |  | / | 2026-12-02 12:08:51 | "failed to connect to source"']
   seconds until running again: 8
```

The shovel restores the link by itself. During the outage the state is `terminated` with the reason `"failed to connect to source"` or `starting` (we saw both in different runs with the same setting), so the word `terminated` alone does not tell an outage from a final stop. It is more reliable to watch how long the shovel stays out of `running`: it came back about a second after the source started with the default `reconnect-delay` (1 s), and within the configured 20 seconds with the long pause.

The acknowledgement modes (`ack-mode`) decide what happens to messages on a failure (per the documentation): `on-confirm` (the default) acknowledges the source only after the destination confirms, so nothing is lost but duplicates are possible; `on-publish` acknowledges right after publishing and messages may be lost on a failure; `no-ack` loses messages on failures. If the destination rejects a message, an AMQP 0-9-1 shovel requeues it and an AMQP 1.0 shovel drops it. The destination must tolerate duplicates ([module 05](../05-reliability/advanced.en.md#idempotent-consumer)).

## More shovel settings

What was tested by running on two brokers:

```python
base = {"src-protocol": "amqp091", "src-uri": "amqp://guest:guest@rmqa",
        "dest-protocol": "amqp091", "dest-uri": "amqp://guest:guest@rmqb"}

def parameter(name, **extra):
    run("rmqb", "rabbitmqctl", "set_parameter", "shovel", name, json.dumps({**base, **extra}))

# a source that is an exchange; the shovel adds headers and sets publish properties
c = conn(A); c.channel().exchange_declare("x.src", "direct", durable=True); c.close()
c = conn(B); c.channel().queue_declare("q.x", durable=True); c.close()
parameter("s2", **{"src-exchange": "x.src", "src-exchange-key": "k", "dest-queue": "q.x",
                   "dest-add-forward-headers": True, "dest-add-timestamp-header": True,
                   "dest-publish-properties": {"delivery_mode": 2}})
time.sleep(4)
publish(A, "x.src", "k", "via-exchange")
time.sleep(2)
c = conn(B); m, p, b = c.channel().basic_get("q.x", auto_ack=True); c.close()
print("exchange source:", b, "| headers:", sorted(p.headers), "| delivery_mode:", p.delivery_mode)
run("rmqb", "rabbitmqctl", "clear_parameter", "shovel", "s2")

# the three acknowledgement modes
for mode in ("on-confirm", "on-publish", "no-ack"):
    for port in (A, B):
        c = conn(port); c.channel().queue_declare("q.m" if port == A else "q.mdst", durable=True); c.close()
    parameter("sm", **{"src-queue": "q.m", "dest-queue": "q.mdst", "ack-mode": mode})
    time.sleep(3)
    publish(A, "", "q.m", "x")
    time.sleep(1.5)
    print("ack-mode", mode, "-> moved:", depth(B, "q.mdst") >= 1)
    drain(B, "q.mdst")
    run("rmqb", "rabbitmqctl", "clear_parameter", "shovel", "sm")
```

```text
exchange source: b'via-exchange' | headers: ['x-shovelled', 'x-shovelled-timestamp'] | delivery_mode: 2
ack-mode on-confirm -> moved: True
ack-mode on-publish -> moved: True
ack-mode no-ack -> moved: True
```

- A source can be an exchange (`src-exchange` and `src-exchange-key`): the shovel declares a queue of its own for it.
- `dest-add-forward-headers` and `dest-add-timestamp-header` add the headers `x-shovelled` and `x-shovelled-timestamp`; `dest-publish-properties` sets publish properties.
- All three `ack-mode` values move the message.
- Other keys per the documentation: `src-prefetch-count` (1000 by default), `src-delete-after` (`never`, `queue-length` or a number; with `queue-length` the shovel removes itself after moving the backlog — tested), `dest-exchange`, `dest-exchange-key`, `reconnect-delay`.
- A shovel also works across protocols: moving from AMQP 0-9-1 to AMQP 1.0 (`dest-protocol: amqp10`, `dest-address: /queues/…`) worked (tested, the shovel in the state `flow`, the message arrived).

### What a shovel does with missing queues

```python
def shovel_state(name):
    return [l.replace("\t", " | ")[:150] for l in run("rmqb", "rabbitmqctl", "shovel_status").splitlines() if l.startswith(name)]

# the destination queue does not exist
c = conn(A); c.channel().queue_declare("q.nodst", durable=True); c.close()
parameter("sn", **{"src-queue": "q.nodst", "dest-queue": "q.ghost"})
time.sleep(4)
print("missing destination queue ->", "q.ghost" in run("rmqb", "rabbitmqctl", "-q", "list_queues", "name"), "(created by the shovel)")

# the source queue does not exist
parameter("so", **{"src-queue": "q.nosrc2", "dest-queue": "q.x"})
time.sleep(4)
print("missing source queue ->", "q.nosrc2" in run("rmqa", "rabbitmqctl", "-q", "list_queues", "name"), "(created on the source broker)")

# the same, but the topology must exist already
parameter("sp", **{"src-queue": "q.nosrc3", "dest-queue": "q.x", "src-predeclared": True})
time.sleep(4)
print(shovel_state("sp"))
```

```text
missing destination queue -> True (created by the shovel)
missing source queue -> True (created on the source broker)
['sp | dynamic | terminated |  |  | / | 2026-12-02 12:03:01 | "failed to set up topology"']
```

By default a shovel declares missing queues at both ends itself; with `src-predeclared` or `dest-predeclared` it needs the topology in place and stops with the reason `"failed to set up topology"`.

## Managing a shovel

| Action | Command |
|---|---|
| create | `rabbitmqctl set_parameter shovel <name> '<json>'` |
| state | `rabbitmqctl shovel_status` |
| delete | `rabbitmqctl clear_parameter shovel <name>` |

After `clear_parameter` the shovel is stopped and removed:

```text
Clearing runtime parameter "s1" for component "shovel" on vhost "/" ...
```

A shovel is stored as a parameter on the host broker and survives its restart (tested: after `docker restart rmqb` it was `running` again and moved a new message). A stuck shovel can be restarted with `rabbitmqctl restart_shovel <name>` (per the documentation). A dynamic shovel runs on one node of the host cluster and starts on another after that node fails (per the documentation).

## Federation: the link and its state

The state of links is shown by `federation_status` (the output above): a link is created for an exchange that matches the policy pattern (`^fed\.`) and shows `status => running`; the URI in the output has no credentials. Federation is one-directional by default: from the upstream broker to the downstream one.

```python
for port in (A, B):                              # an exchange and a queue bound to it on both brokers
    c = conn(port); ch = c.channel()
    ch.exchange_declare("fed.one", "fanout", durable=True)
    ch.queue_declare(f"fed.one.q{port}", durable=True); ch.queue_bind(f"fed.one.q{port}", "fed.one")
    c.close()

publish(B, "fed.one", "", "from-b")              # B is the downstream broker
time.sleep(2)
print("publish on B -> A queue:", depth(A, f"fed.one.q{A}"), "B queue:", depth(B, f"fed.one.q{B}"))
publish(A, "fed.one", "", "from-a")
time.sleep(2)
print("publish on A -> A queue:", depth(A, f"fed.one.q{A}"), "B queue:", depth(B, f"fed.one.q{B}"))
```

```text
publish on B -> A queue: 0 B queue: 1
publish on A -> A queue: 1 B queue: 2
```

A message published on the downstream broker (`rmqb`) stayed only in its own queue; a message from `rmqa` reached both (tested).

## Bidirectional federation

For messages to flow both ways, upstreams and policies are defined on both brokers, each pointing to the other, with `max-hops` of 1 (also the default):

```python
up_b = {"uri": "amqp://guest:guest@rmqb", "max-hops": 1}
up_a = {"uri": "amqp://guest:guest@rmqa", "max-hops": 1}
run("rmqa", "rabbitmqctl", "set_parameter", "federation-upstream", "up-b", json.dumps(up_b))
run("rmqb", "rabbitmqctl", "set_parameter", "federation-upstream", "up-a", json.dumps(up_a))
run("rmqa", "rabbitmqctl", "set_policy", "fed", r"^fed\.", json.dumps({"federation-upstream-set": "all"}), "--apply-to", "exchanges")
time.sleep(6)
for port in (A, B):
    c = conn(port); c.channel().queue_purge(f"fed.one.q{port}"); c.close()
publish(A, "fed.one", "", "pair-a")
publish(B, "fed.one", "", "pair-b")
time.sleep(3)
print("A queue:", sorted(drain(A, f"fed.one.q{A}")), "B queue:", sorted(drain(B, f"fed.one.q{B}")))
```

```text
A queue: ['pair-a', 'pair-b'] B queue: ['pair-a', 'pair-b']
```

Each queue received exactly one copy of each message: there is no loop and no duplicate (tested). Per the documentation a message never passes the same node twice, but duplicates are possible when there are several paths to the destination.

## Federated queues

Queue federation moves messages to where the consumers are: a queue pulls from its upstream only when it is empty itself, local consumers are waiting, and the upstream has something to give:

```python
for port in (A, B):
    c = conn(port); c.channel().queue_declare("fedq.work", durable=True); c.close()
publish(A, "", "fedq.work", *[f"w{i}" for i in range(4)])     # work waits on A
run("rmqb", "rabbitmqctl", "set_policy", "fedq", r"^fedq\.", json.dumps({"federation-upstream-set": "all"}), "--apply-to", "queues")
time.sleep(3)
print("before a consumer: A", depth(A, "fedq.work"), "B", depth(B, "fedq.work"))

c = conn(B); ch = c.channel(); got = []
ch.basic_consume("fedq.work", lambda chn, m, p, body: (got.append(body.decode()), chn.basic_ack(m.delivery_tag)))
time.sleep(5)
print("consumer on B got:", sorted(got), "| A depth", depth(A, "fedq.work"))
c.close()
```

```text
before a consumer: A 4 B 0
consumer on B got: ['w0', 'w1', 'w2', 'w3'] | A depth 0
```

Specifics (per the documentation): messages can move in both directions between equal peer queues, but queues have no `max-hops` limit; message order can be disturbed; `basic_get` does not pull from the upstream queue when the local one is empty (tested: it returned `None`); bindings are not propagated.

## Upstream sets

`federation-upstream-set` lists several upstreams (`[{"upstream": "up-a"}, {"upstream": "up-self"}]`, accepted and visible in `list_parameters`); the implicit set `all` includes every upstream of the virtual host. A policy names either `federation-upstream` or `federation-upstream-set`, not both. Upstream settings per the documentation: `prefetch-count` (1000), `reconnect-delay` (1), `ack-mode` (`on-confirm`), `trust-user-id`, `max-hops` (1), `expires`, `message-ttl`, `queue-type`.

## What to choose across data centres

| Scenario | Approach |
|---|---|
| Move an accumulated queue to another broker | Shovel (then delete) |
| Continuous delivery from one data centre to another | Shovel queue to queue or Federation |
| Events that several data centres need | An exchange federation |
| One data centre | a cluster |

## Best practices

- A separate user with minimal permissions for the link; TLS between brokers.
- The destination is idempotent: duplicates are possible.
- Monitor `shovel_status` and `federation_status` and queue depth at both ends ([module 09](../09-monitoring/advanced.en.md)).
- The topology (exchanges, queues, bindings) is created in advance at both ends.
- Do not stretch a cluster across data centres.

## Common mistakes

- ❌ `guest` in the link URI → ✅ a separate user.
- ❌ Treating a shovel as "replication" → ✅ it moves messages.
- ❌ Ignoring the `terminated` state → ✅ alert on `shovel_status`.
- ❌ Expecting a single federation link to be bidirectional → ✅ an upstream and a policy on both brokers (tested).
- ❌ Forgetting duplicates → ✅ an idempotent destination.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [05 · Reliability](../05-reliability/advanced.en.md), [09 · Monitoring](../09-monitoring/advanced.en.md)
- Next module: [13 · Internals](../13-internals/overview.en.md)

## Sources

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Federated Exchanges](https://www.rabbitmq.com/docs/federated-exchanges)
