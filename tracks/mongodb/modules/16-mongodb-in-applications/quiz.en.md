---
title: "Quiz: mongoDB in applications"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
status: draft
updated: 2026-12-16
---

# Quiz: mongoDB in applications

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many clients to create?

- A) One per document
- B) One per process
- C) One per request
- D) One per collection

<details><summary>Answer</summary>

**B.** The pool is inside the client.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did the second payment insert print?

- A) The program crashed
- B) Nothing
- C) already processed
- D) inserted

<details><summary>Answer</summary>

**C.** The unique index.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to set a field name in C#?

- A) `JsonIgnore`
- B) `Key`
- C) `Column`
- D) `BsonElement`

<details><summary>Answer</summary>

**D.** A driver attribute.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which type to store money in?

- A) `Decimal128`
- B) `double`
- C) A string
- D) `int32` in whole units

<details><summary>Answer</summary>

**A.** Exact decimals.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did the second writer modify `0` documents?

- A) A transaction is open
- B) The version is already different
- C) No rights
- D) No index

<details><summary>Answer</summary>

**B.** The condition did not match.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Where does a wrong address show up?

- A) On import
- B) On `close`
- C) On the first operation
- D) In the constructor

<details><summary>Answer</summary>

**C.** The connection is lazy.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens without `session=`?

- A) Always an error
- B) An automatic rollback
- C) Nothing changes
- D) The operation is outside the transaction

<details><summary>Answer</summary>

**D.** The session ties operations together.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What must not be done inside `with_transaction`?

- A) Sending emails
- B) Reading
- C) Updating
- D) Raising exceptions

<details><summary>Answer</summary>

**A.** The function may repeat.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The default `maxPoolSize`?

- A) No limit
- B) 100
- C) 1
- D) 10

<details><summary>Answer</summary>

**B.** A pool per server.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What do retryable writes do?

- A) Protect from double clicks of a user
- B) Roll transactions back
- C) Repeat a write once after a network error or a primary change
- D) Repeat forever

<details><summary>Answer</summary>

**C.** It guards delivery failures, not a repeated request.
→ [Expert](expert.en.md)

</details>
