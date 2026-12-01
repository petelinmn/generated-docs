---
title: "Quiz: outbox"
lang: en
track: rabbitmq
kind: recipe
doc: quiz
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Quiz: outbox

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is written in one transaction with the order?

- A) A queue
- B) An outbox row
- C) A broker message
- D) The receiver's ack

<details><summary>Answer</summary>

**B.** The broker takes no part in the database transaction.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Who publishes the event?

- A) The receiver
- B) The database over AMQP
- C) A relay reading the outbox table
- D) A broker trigger

<details><summary>Answer</summary>

**C.** It is a separate application process.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 When is a row marked sent?

- A) Before publishing
- B) After the receiver processes it
- C) Right on insert
- D) After the broker confirms

<details><summary>Answer</summary>

**D.** Marking before the confirm risks loss.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happened when there was no queue?

- A) `UnroutableError`, the row stayed unsent
- B) The event was silently lost
- C) The broker created a queue
- D) The order transaction rolled back

<details><summary>Answer</summary>

**A.** That is `mandatory` at work; the order is already committed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Where did the duplicate come from?

- A) A `basic_get` bug
- B) The relay crashed after publishing, before marking
- C) The broker always delivers twice
- D) Two orders with one id

<details><summary>Answer</summary>

**B.** After the restart the row is still unsent.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where to keep processed `message_id` values in production?

- A) In the broker
- B) In logs
- C) In the receiver's database, in one transaction with the effect
- D) In process memory

<details><summary>Answer</summary>

**C.** Only then are the check and the effect atomic.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does locking with skipping busy rows give?

- A) Exactly-once
- B) Strict ordering
- C) No need for idempotency
- D) Several relays do not take the same rows at once

<details><summary>Answer</summary>

**D.** A crash can still cause a repeat.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which metric matters most?

- A) The age of the oldest unsent row
- B) Database size
- C) Number of exchanges
- D) Number of channels

<details><summary>Answer</summary>

**A.** It shows the relay is lagging or stopped.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why do AMQP transactions not replace the outbox?

- A) They delete the queue
- B) They do not cover the database
- C) RabbitMQ has none
- D) They are for consumers only

<details><summary>Answer</summary>

**B.** A channel transaction is atomic only within the broker.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A new subscriber appears a week later. Does it get old events?

- A) Yes, from the outbox automatically
- B) Only the last one
- C) No, if it had no queue then
- D) Yes, the broker keeps everything

<details><summary>Answer</summary>

**C.** An exchange stores nothing; history needs streams or a re-export.
→ [Expert theory](expert.en.md)

</details>
