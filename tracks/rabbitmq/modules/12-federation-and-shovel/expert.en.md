---
title: "Federation and Shovel: expert"
lang: en
track: rabbitmq
kind: module
doc: expert
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, upstream, policy, shovel-status, multi-datacenter]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Federation and Shovel: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. "Verified" means observed on two independent RabbitMQ 4.4.1 brokers in Docker.

## Reference

### Shovel

| Element | Value | Tested |
|---|---|---|
| plugins | `rabbitmq_shovel`, `rabbitmq_shovel_management` | yes |
| creation | `rabbitmqctl set_parameter shovel <name> '<json>'` | yes |
| source | `src-uri`, `src-queue` or `src-exchange` (+ `src-exchange-key`), `src-prefetch-count` (1000), `src-delete-after`, `src-predeclared` | queue, exchange, `queue-length`, predeclared: yes |
| destination | `dest-uri`, `dest-queue` or `dest-exchange` (+ `dest-exchange-key`), `dest-publish-properties`, `dest-add-forward-headers`, `dest-add-timestamp-header` | queue, headers, properties: yes |
| protocols | `amqp091` (default), `amqp10` (`src-address`, `dest-address`), `local` (since 4.2, within a cluster) | `amqp091`, `amqp10` as destination: yes |
| `ack-mode` | `on-confirm` (default), `on-publish`, `no-ack` | all three move; the guarantees per the documentation |
| `reconnect-delay` | 1 s by default | yes |
| state | `rabbitmqctl shovel_status`: `starting`, `running`, `terminated` (with a reason) | yes |
| reasons | `"failed to connect to source"`, `"failed to set up topology"` | yes |
| management | `clear_parameter shovel <name>`, `restart_shovel <name>` | `clear_parameter`: yes |
| static shovel | in `advanced.config`, needs a node restart; creation and deletion need a restart | per the documentation |

### Federation

| Element | Value | Tested |
|---|---|---|
| plugins | `rabbitmq_federation`, `rabbitmq_federation_management` | yes |
| upstream | `set_parameter federation-upstream <name> '{"uri": "…"}'` | yes |
| upstream set | `set_parameter federation-upstream-set <name> '[{"upstream": "…"}]'`, implicit `all` | accepted |
| policy | `set_policy <name> "<pattern>" '{"federation-upstream-set":"all"}' --apply-to exchanges\|queues` | yes |
| upstream keys | `uri`, `prefetch-count` (1000), `reconnect-delay` (1), `ack-mode`, `trust-user-id`, `max-hops` (1; exchanges only), `expires`, `message-ttl`, `queue-type` | `uri`, `max-hops`: yes |
| state | `rabbitmqctl federation_status`: `status`, `type`, `exchange`/`queue`, `uri`, `upstream` | yes |
| exchanges | one-directional; a pair of two is bidirectional | yes |
| queues | a consumer on the downstream pulls messages | yes |
| cannot be federated | the default exchange and `internal` ones | per the documentation |

### What was verified on the rig

| Experiment | Result |
|---|---|
| shovel `A.q.src → B.q.dst`, 5 messages in the source | all 5 in the destination; `forwarded` 5 |
| 3 more messages | source 0, destination 8; order preserved |
| source stopped | `starting` or `terminated` (`failed to connect to source`); after the source starts the shovel is `running` again (≈1 s with a 1 s delay) |
| host broker restarted | the shovel is `running` again |
| federated exchange | the message from `rmqa` in the queues of both brokers; from `rmqb` only in its own |
| a pair of exchanges | one copy each, no loops |
| federated queue | a consumer on `rmqb` received 4 messages from `rmqa` |

## Internals

- **A shovel is an AMQP client.** It connects to the source and destination as an ordinary consumer and publisher and moves messages; so it works over any URI reachable from the host broker.
- **A shovel lives as a parameter** (a runtime parameter) on the host broker (in the experiment, on `rmqb`).
- **Federation is a link created by a policy:** a policy by name pattern starts links to the upstream brokers.
- **Both plugins use ordinary AMQP connections** and permissions ([module 11](../11-security/expert.en.md)).
- **Duplication is possible:** on a failure between delivery and acknowledgement a message may arrive again.

- **Acknowledgements and failures:** with `on-confirm` a shovel acknowledges the source only after the destination confirms; unfinished messages return to the queue when it stops (per the documentation).
- **Federation is links by policy:** one link per object and upstream pair; a link gives up when its source is not found or the policy no longer applies; exchanges are federated through an internal queue on the upstream broker (per the documentation).

## Gotchas

### 1. A shovel moves, it does not copy

After the transfer the message disappears from the source (verified: `q.src` is empty).

### 2. Topology is needed at both ends

A shovel declares missing queues at both ends by default (tested); with `src-predeclared`/`dest-predeclared` it stops with the reason `"failed to set up topology"`. Create the exchanges and bindings for federation in advance.

### 3. Credentials in a parameter

A URI with a password is stored in the broker's parameter; use a separate user with minimal permissions and TLS (the broker hides the password in its output).

### 4. The terminated state

The shovel recovered when the source returned (tested). The visible state during the outage is `starting` or `terminated` (it differed between runs). Without monitoring the time spent outside `running` you will not learn about downtime.

### 5. Federation is one-directional by default

Upstream → downstream: a publish on the downstream stays there (tested). The reverse direction needs an upstream and a policy on both brokers; a pair with `max-hops` of 1 delivered each message once to both queues (tested).

### 6. Duplicates

The destination must be idempotent ([module 05](../05-reliability/expert.en.md)).

### 7. `guest` for the link

It works in the teaching image but is unacceptable in production.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| Shovel | simple queue→queue transfer, any protocols | moves, no "shared" topology |
| Federation | a shared exchange between brokers | policy setup, one-directional by default |
| A cluster | one system | not for a WAN |
| Application-level data replication | full control | more code |

## Interview questions

<details><summary>1. How does a Shovel differ from Federation?</summary>

A Shovel moves messages from a source to a destination; Federation propagates messages published to upstream exchanges to downstream ones.

→ [Basics](basics.en.md#why-link-brokers)

</details>

<details><summary>2. Trick: does a shovel copy or move?</summary>

It moves: messages are removed from the source.

→ [Gotcha 1](#1-a-shovel-moves-it-does-not-copy)

</details>

<details><summary>3. Why not stretch a cluster across data centres?</summary>

A cluster is designed for a fast reliable network; for a WAN use independent brokers and Shovel/Federation.

→ [Basics](basics.en.md#why-link-brokers)

</details>

<details><summary>4. How do you create a dynamic shovel?</summary>

`rabbitmqctl set_parameter shovel <name> '{"src-protocol":…,"src-uri":…,"src-queue":…,"dest-protocol":…,"dest-uri":…,"dest-queue":…}'`.

→ [Basics](basics.en.md#shovel-queue-to-queue)

</details>

<details><summary>5. What happens to a shovel when the source fails?</summary>

The state `terminated` with the reason `failed to connect to source` or `starting`; after the source returned the shovel recovered.

→ [Advanced theory](advanced.en.md#a-source-failure)

</details>

<details><summary>6. How do you set up an exchange federation?</summary>

A `federation-upstream` parameter with a URI and a policy with `federation-upstream-set` by a pattern of exchange names.

→ [Basics](basics.en.md#federation-a-shared-exchange)

</details>

<details><summary>7. Trick: will a message published on the downstream broker reach the upstream one?</summary>

No: by default federation goes from the upstream to the downstream (tested); the reverse direction needs an upstream and a policy on the other broker.

→ [Gotcha 5](#5-federation-is-one-directional-by-default)

</details>

<details><summary>8. How do you check the state of the links?</summary>

`rabbitmqctl shovel_status` and `rabbitmqctl federation_status`.

→ [Advanced theory](advanced.en.md#managing-a-shovel)

</details>

<details><summary>9. What delivery guarantees does a shovel have?</summary>

At least once: duplicates are possible, an idempotent destination is needed.

→ [Gotcha 6](#6-duplicates)

</details>

<details><summary>10. Trick: can you use `guest` in the link URI?</summary>

It works in the teaching image but not in production: a separate user and TLS.

→ [Gotcha 7](#7-guest-for-the-link)

</details>

<details><summary>11. What must be created in advance?</summary>

Queues/exchanges and bindings on both brokers.

→ [Gotcha 2](#2-topology-is-needed-at-both-ends)

</details>

<details><summary>12. When do you choose Federation and when a Shovel?</summary>

Federation for a shared exchange and propagating publishes; a Shovel for moving queues and integrating different systems.

→ [Basics](basics.en.md#shovel-or-federation)

</details>

## Cheat sheet

```text
shovel     : set_parameter shovel NAME '{src-uri,src-queue,dest-uri,dest-queue,...}' ; shovel_status ; clear_parameter shovel NAME
federation : set_parameter federation-upstream UP '{"uri":"amqp://..."}' ; set_policy P "^pat" '{"federation-upstream-set":"all"}' --apply-to exchanges ; federation_status
moves vs copies : shovel MOVES a queue's messages ; federation propagates exchange publishes downstream
```

- Independent brokers, a separate user, TLS, an idempotent destination.
- Watch the link state.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [11 · Security](../11-security/expert.en.md)
- Next: [13 · Internals](../13-internals/overview.en.md)

## Sources

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Dynamic Shovels](https://www.rabbitmq.com/docs/shovel-dynamic)
