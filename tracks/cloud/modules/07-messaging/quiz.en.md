---
title: "Quiz: 07 · Messaging"
lang: en
track: cloud
kind: module
doc: quiz
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 07 · Messaging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A payment instruction with guarantees goes to:

- A) CDN
- B) Service Bus
- C) Event Grid
- D) Event Hubs

<details><summary>Answer</summary>

**B.** It needs settlement and a DLQ.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Millions of sensor readings per second:

- A) Event Grid
- B) Table Storage
- C) Event Hubs
- D) Service Bus queue

<details><summary>Answer</summary>

**C.** This is a stream.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 An event read from Event Hubs:

- A) Is removed
- B) Moves to a DLQ
- C) Is copied to Service Bus
- D) Stays until retention ends

<details><summary>Answer</summary>

**D.** It is a log.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which Service Bus tier lacks sessions?

- A) Basic
- B) Standard
- C) Premium
- D) All support them

<details><summary>Answer</summary>

**A.** Duplicate detection too.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The maximum lock duration:

- A) Unlimited
- B) 5 minutes
- C) 1 minute
- D) 1 hour

<details><summary>Answer</summary>

**B.** Beyond that, renew.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A handler did the work and crashed before Complete:

- A) It goes straight to the DLQ
- B) It counts as done
- C) The message comes again
- D) The message is lost

<details><summary>Answer</summary>

**C.** Idempotency is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The default duplicate detection window:

- A) 20 seconds
- B) 7 days
- C) One day
- D) 10 minutes

<details><summary>Answer</summary>

**D.** It is configurable.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A webhook answers `400` to an Event Grid event:

- A) No retries
- B) Retries for 24 hours
- C) The event returns to the sender
- D) The subscription is deleted

<details><summary>Answer</summary>

**A.** Such errors are treated as permanent.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 8 partitions and 12 instances in one consumer group:

- A) A startup error
- B) Four instances idle
- C) Partitions split
- D) Everyone reads each event

<details><summary>Answer</summary>

**B.** One active reader per partition.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Increasing partitions in Standard Event Hubs:

- A) Is possible at night
- B) Happens automatically
- C) Is impossible
- D) Is possible any time

<details><summary>Answer</summary>

**C.** Choose in advance.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 The outbox sent a message twice. This is:

- A) A flaw in the pattern
- B) Impossible
- C) A reason to disable retries
- D) Expected: the receiver is idempotent

<details><summary>Answer</summary>

**D.** The guarantee is at least once.
→ [Expert theory](expert.en.md)

</details>
