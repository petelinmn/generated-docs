---
title: "pika: expert"
lang: en
track: rabbitmq
kind: library
doc: expert
slug: pika
part: 2
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# pika: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## `ConnectionParameters` defaults (1.5.0)

| Parameter | Value |
|---|---|
| `host`, `port` | `localhost`, `5672` |
| `virtual_host` | `/` |
| `heartbeat` | `None` — the broker's proposal is accepted |
| `blocked_connection_timeout` | `None` — wait forever |
| `connection_attempts`, `retry_delay` | `1`, `2.0` |
| `socket_timeout`, `stack_timeout` | `10.0`, `15.0` |
| `channel_max`, `frame_max` | `65535`, `131072` |

## Exceptions

| Exception | When |
|---|---|
| `AMQPConnectionError` | could not connect |
| `ProbableAuthenticationError` | login refused (403 `ACCESS_REFUSED`) |
| `ChannelClosedByBroker` | a channel error, for example 406 |
| `ChannelWrongStateError` | using a closed channel |
| `ConnectionClosedByBroker` | the broker closed the connection, for example 541 |
| `StreamLostError` | the stream broke |
| `UnroutableError` | `mandatory=True` and no queue (with confirms) |
| `NackError` | the broker rejected a publish, for example `x-overflow: reject-publish` |

## Pitfalls

1. **`basic_publish` returns `None`** in `BlockingConnection`: only an exception reports a failure.
2. **Without `confirm_delivery` a lost publish is invisible.**
3. **A second `basic_ack`** of the same tag closes the channel: 406 `unknown delivery tag`.
4. **A caught channel error may come back.** In 1.5.0, after a handled `ChannelClosedByBroker` the next `process_data_events` raised that same exception again, and the one after passed. It is safer to create a new connection after such an error, or to handle the exception in the consume loop too.
5. **`BlockingConnection` is not thread safe**: only `add_callback_threadsafe` is allowed from another thread.
6. **A slow handler** drops the connection (see [advanced theory](advanced.en.md#a-slow-handler)).
7. **A transient non-exclusive queue** closes the connection with code 541 on RabbitMQ 4.4.1.
8. **There is no automatic reconnection** — it is your loop with a delay.

## Interview questions

<details><summary>1. How does a channel differ from a connection?</summary>

A connection is TCP; channels are logical streams inside it.

</details>
<details><summary>2. How do you know the broker accepted a message?</summary>

Publisher confirms: `confirm_delivery()`.

</details>
<details><summary>3. What does `mandatory` give?</summary>

The return of a message that reached no queue.

</details>
<details><summary>4. Why does the connection drop during a long task?</summary>

Heartbeats are not serviced.

</details>
<details><summary>5. Can threads share a connection?</summary>

`BlockingConnection` no; the thread-safe `Connection` yes.

</details>
<details><summary>6. What happens to an unacknowledged message when the connection breaks?</summary>

It returns to the queue and arrives with `redelivered=True`.

</details>
<details><summary>7. How do you limit a consumer's load?</summary>

`basic_qos(prefetch_count=…)`.

</details>
<details><summary>8. What do you do after `ChannelClosedByBroker`?</summary>

Fix the cause and open a new channel.

</details>
<details><summary>9. Do confirms prevent duplicates?</summary>

No: republishing after a break with no answer can duplicate.

</details>
<details><summary>10. Trick question: is `auto_ack=True` a free speed-up?</summary>

No: the message counts as delivered before processing and is lost on a crash.

</details>

## Related materials

- [Flow control](../../modules/10-performance/overview.en.md)

## Sources

- [pika](https://pika.readthedocs.io/en/stable/)
- [Publisher confirms](https://www.rabbitmq.com/docs/confirms)
