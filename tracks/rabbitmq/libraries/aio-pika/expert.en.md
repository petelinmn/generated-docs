---
title: "aio-pika: expert"
lang: en
track: rabbitmq
kind: library
doc: expert
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# aio-pika: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

| Call | Defaults and behaviour |
|---|---|
| `connect_robust(url)` | a recovering connection |
| `connect(url)` | no recovery |
| `connection.channel()` | `publisher_confirms=True`, `on_return_raises=False` |
| `channel.set_qos(prefetch_count=n)` | limits unacknowledged messages |
| `exchange.publish(message, routing_key)` | `mandatory=True`; returns an `Ack` confirmation |
| `message.process()` | `requeue=False`, `reject_on_redelivered=False`, `ignore_processed=False` |
| `queue.get()` | `QueueEmpty` when empty; `fail=False` → `None` |
| `queue.iterator(timeout=…)` | `TimeoutError` when it passes |
| `queue.consume(callback)` | returns a tag; cancel with `queue.cancel(tag)` |

## Pitfalls

1. **An unroutable publish raises nothing** with `on_return_raises=False`: instead of `Ack` you get a `DeliveredMessage` with `reply_text` `NO_ROUTE`. Check the result or open the channel with `on_return_raises=True`.
2. **`process()` without dead-lettering loses the message** on an exception.
3. **`process(requeue=True)` with a poison message** loops (in a quorum queue `delivery-limit`, 20 by default, stops it).
4. **Without `set_qos`** the broker hands over everything and concurrency is unlimited.
5. **Blocking code in a handler** stalls the whole event loop including heartbeats; use `asyncio.to_thread`.
6. **`default_exchange`** needs no declaration or binding.
7. **Redeclaring with different arguments** raises `ChannelPreconditionFailed`.
8. **Reconnection does not guarantee delivery** of an interrupted publish.

## Interview questions

<details><summary>1. How does `connect_robust` differ from `connect`?</summary>

It restores the connection and declared objects after a break.

</details>
<details><summary>2. Are confirms on?</summary>

Yes, `publisher_confirms=True`.

</details>
<details><summary>3. How do you limit concurrency?</summary>

`set_qos(prefetch_count=…)`.

</details>
<details><summary>4. What does `process()` do?</summary>

Acks on a normal exit from the block, rejects on an exception.

</details>
<details><summary>5. How do you notice an unroutable message?</summary>

Check the result of `publish` or use `on_return_raises=True`.

</details>
<details><summary>6. Why is a blocking call dangerous?</summary>

It stalls the event loop.

</details>
<details><summary>7. How do you stop a consumer?</summary>

`await queue.cancel(tag)`, wait for handlers, close the connection.

</details>
<details><summary>8. What happens to unacknowledged messages on a break?</summary>

They return to the queue.

</details>
<details><summary>9. Do you need idempotency with reconnection?</summary>

Yes: redelivery is possible.

</details>
<details><summary>10. Trick question: `await publish(...)` raised nothing — is the message in a queue?</summary>

Not necessarily: with no route you get the returned message instead of `Ack`.

</details>

## Related materials

- [Task queue with retries](../../recipes/task-queue-with-retries/overview.en.md)

## Sources

- [aio-pika API](https://docs.aio-pika.com/apidoc.html)
