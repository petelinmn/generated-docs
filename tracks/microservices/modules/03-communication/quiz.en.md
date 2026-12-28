---
title: "Quiz: Service communication"
lang: en
track: microservices
kind: module
doc: quiz
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Service communication

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens to order placement if the mail service is unavailable and the e-mail is sent synchronously inside the request?

- A) The order is placed, the e-mail goes later
- B) The order is not placed
- C) The order is placed, the e-mail is lost
- D) The broker retries the call

<details><summary>Answer</summary>

**B.** A synchronous call inside the request makes the order availability no higher than the availability of mail. In the asynchronous variant the order would be placed and the e-mail would go later.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does asynchronous exchange pay?

- A) Nothing, it is strictly better
- B) Delay, duplicates and eventual consistency
- C) Only more expensive hardware
- D) Inability to scale

<details><summary>Answer</summary>

**B.** Decoupling in time is bought with delay and the need to handle duplicates and incomplete consistency.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which delivery guarantee leads to duplicates?

- A) At most once
- B) At least once
- C) None
- D) Any

<details><summary>Answer</summary>

**B.** Retries until acknowledgement give duplicates; "at most once" loses messages.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which of these are events rather than commands?

- [ ] A) `OrderPlaced`
- [ ] B) `ReserveStock`
- [ ] C) `PaymentReceived`
- [ ] D) `SendEmail`

<details><summary>Answer</summary>

**A, C.** Events describe a fact in the past tense; B and D are commands.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a partition key in an event log for?

- A) For encryption
- B) So events of one entity go to one partition and keep their order
- C) To speed up the network
- D) To remove duplicates

<details><summary>Answer</summary>

**B.** Order is guaranteed within a partition; the key directs an entity's events into one partition.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When is request-response over a queue worse than a plain HTTP call?

- A) Never
- B) When the answer is needed at once
- C) When there are many messages
- D) When the broker is fast

<details><summary>Answer</summary>

**B.** A queue adds delay and complexity, and coupling in time stays anyway.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select all true statements about an event with state transfer

- [ ] A) It removes the consumer's calls back
- [ ] B) It makes events bigger
- [ ] C) It requires the consumer to keep copies of data
- [ ] D) It guarantees order

<details><summary>Answer</summary>

**A, B, C.** An event with state does not guarantee order by itself.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do with a message that always fails in processing?

- A) Retry endlessly
- B) Move it to a dead letter queue after a retry limit
- C) Delete it silently
- D) Increase the timeout

<details><summary>Answer</summary>

**B.** Otherwise the "poison" message blocks processing, and silent deletion loses data.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why must processed message ids not be kept only in the consumer's memory?

- A) It is slow
- B) After a restart the list is lost and duplicates pass
- C) Memory cannot be read
- D) The broker forbids it

<details><summary>Answer</summary>

**B.** Ids are stored in the database in the same transaction as the result.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is acknowledging before processing dangerous, and acknowledging after processing not?

<details><summary>Answer</summary>

If a consumer acknowledged and crashed before finishing, the message is lost. If it acknowledges after and crashes before acknowledging, the broker redelivers: a duplicate appears, which idempotency removes. A duplicate is safer than a loss.

→ [Expert](expert.en.md)

</details>
