---
title: "Quiz: change streams"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
status: draft
updated: 2026-12-16
---

# Quiz: change streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a subscriber get?

- A) Only inserts
- B) OS logs
- C) Change events
- D) Always a snapshot of the collection

<details><summary>Answer</summary>

**C.** insert, update, delete and others.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a resume token?

- A) A password
- B) A user transaction id
- C) An index
- D) A position in the stream

<details><summary>Answer</summary>

**D.** To continue.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What do change streams need?

- A) A replica set or shards
- B) Always a standalone node
- C) Atlas Search
- D) TTL

<details><summary>Answer</summary>

**A.** There is an oplog.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does an update event contain by default?

- A) SQL
- B) The changed fields
- C) Always the whole document
- D) Nothing

<details><summary>Answer</summary>

**B.** `updateDescription`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 When to save the token?

- A) Never
- B) Once a day
- C) After processing
- D) Before processing

<details><summary>Answer</summary>

**C.** Otherwise a loss.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `updateLookup` give?

- A) The document before the change
- B) An old version
- C) Deleted ones
- D) The current document at processing

<details><summary>Answer</summary>

**D.** It may be newer than the event.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What to do on `ChangeStreamHistoryLost`?

- A) A full resynchronization
- B) Ignore
- C) Restart the server
- D) Delete the oplog

<details><summary>Answer</summary>

**A.** History is pushed out.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to get the document before the change?

- A) `updateLookup`
- B) Enable pre-images
- C) Only from a backup
- D) Impossible

<details><summary>Answer</summary>

**B.** Per collection.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why do rolled back writes not arrive?

- A) A client limit
- B) They are encrypted
- C) Majority acknowledged ones are delivered
- D) They are not written

<details><summary>Answer</summary>

**C.** A guarantee of change streams.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why an idempotent handler?

- A) Events are always lost
- B) No order
- C) For indexes
- D) Redelivery is possible

<details><summary>Answer</summary>

**D.** At-least-once in practice.
→ [Expert](expert.en.md)

</details>
