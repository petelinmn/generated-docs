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
updated: 2026-12-07
---

# Quiz: 07 · Messaging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Millions of sensor readings per second:

- A) Table Storage
- B) Event Hubs
- C) Service Bus queue
- D) Event Grid

<details><summary>Answer</summary>

**B.** This is a stream.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 An event read from Event Hubs:

- A) Moves to a DLQ
- B) Is copied to Service Bus
- C) Stays until retention ends
- D) Is removed

<details><summary>Answer</summary>

**C.** It is a log.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which Service Bus tier lacks sessions?

- A) Standard
- B) Premium
- C) All support them
- D) Basic

<details><summary>Answer</summary>

**D.** Duplicate detection too.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The maximum lock duration:

- A) 5 minutes
- B) 1 minute
- C) 1 hour
- D) Unlimited

<details><summary>Answer</summary>

**A.** Beyond that, renew.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A handler did the work and crashed before Complete:

- A) It counts as done
- B) The message comes again
- C) The message is lost
- D) It goes straight to the DLQ

<details><summary>Answer</summary>

**B.** Idempotency is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The default duplicate detection window:

- A) 7 days
- B) One day
- C) 10 minutes
- D) 20 seconds

<details><summary>Answer</summary>

**C.** It is configurable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A webhook answers `400` to an Event Grid event:

- A) Retries for 24 hours
- B) The event returns to the sender
- C) The subscription is deleted
- D) No retries

<details><summary>Answer</summary>

**D.** Such errors are treated as permanent.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 8 partitions and 12 instances in one consumer group:

- A) Four instances idle
- B) Partitions split
- C) Everyone reads each event
- D) A startup error

<details><summary>Answer</summary>

**A.** One active reader per partition.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Increasing partitions in Standard Event Hubs:

- A) Happens automatically
- B) Is impossible
- C) Is possible any time
- D) Is possible at night

<details><summary>Answer</summary>

**B.** Choose in advance.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The outbox sent a message twice. This is:

- A) Impossible
- B) A reason to disable retries
- C) Expected: the receiver is idempotent
- D) A flaw in the pattern

<details><summary>Answer</summary>

**C.** The guarantee is at least once.
→ [Expert theory](expert.en.md)

</details>
