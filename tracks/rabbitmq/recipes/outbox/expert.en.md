---
title: "Outbox: choices and pitfalls"
lang: en
track: rabbitmq
kind: recipe
doc: expert
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Outbox: choices and pitfalls

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Alternatives

| Approach | Idea | Problem |
|---|---|---|
| Publish after commit | simple | a crash in between loses the event |
| Publish before commit | simple | an event about something that does not exist |
| AMQP transactions | atomic within the broker | they do not join database and broker |
| Outbox with polling | reliable | polling delay and load |
| CDC from the database log | no polling | separate infrastructure |

## Pitfalls

1. **Marking as sent before the confirm** loses events.
2. **Without `mandatory`** an event with no matching queue vanishes, and the broker still confirms.
3. **A new `message_id` per attempt** breaks deduplication: create the id when writing to the outbox.
4. **In-memory deduplication** does not survive a restart.
5. **A subscriber that appears later** gets no past events.
6. **Several relays without locks** multiply duplicates.
7. **A temporary receiver queue** loses events while disconnected.

## Interview questions

<details><summary>1. What problem does the outbox solve?</summary>

The dual write to a database and a broker with no shared transaction.

</details>
<details><summary>2. Does it guarantee exactly-once?</summary>

No: at least once plus idempotency.

</details>
<details><summary>3. What is an inbox?</summary>

A table of processed messages on the receiver side.

</details>
<details><summary>4. When do you mark a row?</summary>

After the broker confirms.

</details>
<details><summary>5. Why can there be duplicates?</summary>

A crash between the confirm and marking.

</details>
<details><summary>6. What does `mandatory` give?</summary>

An error when a message reached nowhere.

</details>
<details><summary>7. How do you speed up the relay?</summary>

Batches, asynchronous confirms, several instances with locks.

</details>
<details><summary>8. How does CDC differ from polling?</summary>

It reads the change log instead of the table.

</details>
<details><summary>9. How do you watch its health?</summary>

By the age of the oldest unsent row.

</details>
<details><summary>10. Trick question: does a broker confirm mean the receiver processed the event?</summary>

No, only that the broker accepted the message.

</details>

## Related materials

- [Task queue with retries](../task-queue-with-retries/overview.en.md)

## Sources

- [Consumer acknowledgements and publisher confirms](https://www.rabbitmq.com/docs/confirms)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
