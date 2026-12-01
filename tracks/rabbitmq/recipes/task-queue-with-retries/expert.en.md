---
title: "Task queue with retries: choices and pitfalls"
lang: en
track: rabbitmq
kind: recipe
doc: expert
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Task queue with retries: choices and pitfalls

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Options

| Approach | Pros | Cons |
|---|---|---|
| Retry queues with TTL | any version, you control the attempt number | many objects, a copy is published |
| Quorum delayed retry | no extra queues | 4.3+, quorum only |
| `nack` with `requeue=True`, no delay | simple | a hot loop |
| Delayed message plugin | arbitrary delays | third-party plugin, not covered |
| A scheduler in a database | long and precise delays | a separate component |

## Pitfalls

1. **No DLX — an exhausted message is removed.**
2. **`basic.nack` requeues do not count toward the limit since 4.3** (per the docs); `basic.reject` did count in the experiment.
3. **Different TTLs in one queue** block each other.
4. **A permanent error** (bad data) is not cured by retrying: send it to parking at once.
5. **Nobody watches the parking queue** — add a metric and an alert.
6. **A copy without `mandatory` and confirms** can vanish silently.
7. **Retries reorder tasks.**

## Interview questions

<details><summary>1. How do you delay without plugins?</summary>

A queue with a TTL that dead-letters back to the work queue.

</details>
<details><summary>2. What is a poison message?</summary>

One that always fails and loops forever unless limited.

</details>
<details><summary>3. Where do you keep the attempt count?</summary>

In a header of the copy, or use the quorum queue's delivery count.

</details>
<details><summary>4. Why can there be a duplicate?</summary>

A crash between publishing the copy and acking.

</details>
<details><summary>5. What about ordering?</summary>

It is not preserved.

</details>
<details><summary>6. What is exponential backoff?</summary>

A pause that grows between attempts.

</details>
<details><summary>7. Why jitter?</summary>

So retries do not arrive as one wave.

</details>
<details><summary>8. How do you return parked messages?</summary>

After fixing the cause republish them, for example with a shovel.

</details>
<details><summary>9. What is the quorum queue's default limit?</summary>

20 deliveries since 4.0.

</details>
<details><summary>10. Trick question: is `nack(requeue=True)` a delayed retry?</summary>

No, without delayed retry configured the message is available at once.

</details>

## Related materials

- [Federation and Shovel](../../modules/12-federation-and-shovel/overview.en.md)

## Sources

- [Quorum queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Dead letter exchanges](https://www.rabbitmq.com/docs/dlx)
- [TTL](https://www.rabbitmq.com/docs/ttl)
