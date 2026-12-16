---
title: "Quiz: querying"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
status: draft
updated: 2026-12-16
---

# Quiz: querying

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to express "between 50 and 100"?

- A) `{$between: [50,100]}`
- B) `{total: 50..100}`
- C) `{total: {$gt: 50, $lt: 100}}`
- D) `{total: [50,100]}`

<details><summary>Answer</summary>

**C.** Two operators in one document.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `$in` mean?

- A) Inside an array of documents
- B) An index
- C) An insert
- D) A value from a list

<details><summary>Answer</summary>

**D.** Like SQL IN.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Does `{tags: "a"}` find the array `["a","b"]`?

- A) Yes
- B) No
- C) Only with `$all`
- D) Only with an index

<details><summary>Answer</summary>

**A.** It compares with elements.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why `_id` in the sort?

- A) A projection
- B) An unambiguous order
- C) Always speed
- D) A syntax requirement

<details><summary>Answer</summary>

**B.** Equal values are ordered.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why was document 5 found?

- A) No index
- B) A regex
- C) Different elements satisfied the conditions
- D) A server bug

<details><summary>Answer</summary>

**C.** `$elemMatch` is needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `{items: {$size: 0}}` look for?

- A) A missing field
- B) Null
- C) Zeros
- D) Empty arrays

<details><summary>Answer</summary>

**D.** Exactly zero elements.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is keyset better than `skip`?

- A) It does not read the skipped
- B) Always less client memory
- C) No sort needed
- D) It runs in the client

<details><summary>Answer</summary>

**A.** It uses an index.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `batchSize(2)` do?

- A) Pages
- B) Sets the cursor batch size
- C) A result limit
- D) Threads

<details><summary>Answer</summary>

**B.** It does not cut the result.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Is reading with a cursor a snapshot?

- A) Only with sort
- B) Only with limit
- C) Not by default
- D) Always

<details><summary>Answer</summary>

**C.** Changes are possible between batches.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is substituting an object from a user request dangerous?

- A) SQL injection
- B) It is not
- C) Only slow
- D) Operator injection

<details><summary>Answer</summary>

**D.** `{$ne: null}` bypasses a check.
→ [Expert](expert.en.md)

</details>
