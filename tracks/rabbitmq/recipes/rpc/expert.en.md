---
title: "RPC: choices and pitfalls"
lang: en
track: rabbitmq
kind: recipe
doc: expert
slug: rpc
part: 2
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# RPC: choices and pitfalls

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Where the reply queue comes from

| Option | Pros | Cons |
|---|---|---|
| Direct reply-to | no queue declaration | the reply is lost if the client disconnects |
| An exclusive queue per client | an ordinary queue | declared on every connect |
| A durable reply queue | a reply survives a client restart | names and garbage to manage |
| HTTP or gRPC | simpler for synchronous calls | no broker buffering |

## Pitfalls

1. **A reply consumer after publishing** — a direct reply-to request is refused: `basic_consume` first.
2. **Without a timeout the client hangs forever** if the server dies.
3. **Without `correlation_id` a late reply is taken for a new one.**
4. **A server exception with no reply** becomes a client timeout and a redelivery or loss.
5. **A synchronous RPC chain** through a broker adds up the delays and failures of every link.
6. **`prefetch_count=1`** spreads long requests more evenly.
7. **A growing request queue** — clients stopped waiting while the server keeps working: use `expiration`.

## Interview questions

<details><summary>1. Why `correlation_id`?</summary>

To match a reply with a request.

</details>
<details><summary>2. What is direct reply-to?</summary>

A built-in pseudo-queue for replies with no declaration.

</details>
<details><summary>3. When is RPC through a broker a poor fit?</summary>

When you need a fast synchronous answer and buffering adds nothing.

</details>
<details><summary>4. How do you return an error?</summary>

As a reply marked as an error in a header.

</details>
<details><summary>5. What does a timeout mean?</summary>

The outcome is unknown.

</details>
<details><summary>6. How do you scale the server?</summary>

Several consumers on one queue.

</details>
<details><summary>7. What do you do with late replies?</summary>

Discard by id and clean the state.

</details>
<details><summary>8. Is a reply guaranteed with direct reply-to?</summary>

No, delivery is at most once.

</details>
<details><summary>9. Does it work with AMQP 1.0?</summary>

Yes, per the docs through a volatile queue.

</details>
<details><summary>10. Trick question: does acking a request mean the client got the reply?</summary>

No, it only acknowledges the delivery to the server.

</details>

## Related materials

- [Reliability](../../modules/05-reliability/overview.en.md)

## Sources

- [Direct Reply-To](https://www.rabbitmq.com/docs/direct-reply-to)
- [RPC tutorial](https://www.rabbitmq.com/tutorials/tutorial-six-python)
