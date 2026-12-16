---
title: "Quiz: query plans"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
status: draft
updated: 2026-12-16
---

# Quiz: query plans

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `IXSCAN` mean?

- A) A sort
- B) An insert
- C) An index walk
- D) A collection scan

<details><summary>Answer</summary>

**C.** An index is used.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 A good sign?

- A) docs 100 times more
- B) `COLLSCAN`
- C) there is a `SORT`
- D) keys ≈ docs ≈ returned

<details><summary>Answer</summary>

**D.** No extra work.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does level 2 record?

- A) All operations
- B) Only errors
- C) Nothing
- D) Only inserts

<details><summary>Answer</summary>

**A.** Use temporarily.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `$indexStats` show?

- A) Replicas
- B) Index usage
- C) Disk size
- D) Users

<details><summary>Answer</summary>

**B.** For cleanup.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why 100 documents with an index on `user`?

- A) No `_id`
- B) Because of sorting
- C) `city` is checked after reading
- D) The index is broken

<details><summary>Answer</summary>

**C.** A compound one is needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What speeds up a search by string prefix?

- A) the `i` flag
- B) `$where`
- C) a projection
- D) `^` in a regex

<details><summary>Answer</summary>

**D.** An index range.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where is the plan cache?

- A) On the server per query shape
- B) In the client
- C) On disk in the database
- D) There is none

<details><summary>Answer</summary>

**A.** Dropped on index changes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The default `slowms`?

- A) 0
- B) 100 ms
- C) 1 s
- D) 10 ms

<details><summary>Answer</summary>

**B.** It is configurable.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the optimizer do with several indexes?

- A) Always uses all at once
- B) Requires a hint
- C) Tries candidates and picks
- D) Takes the first alphabetically

<details><summary>Answer</summary>

**C.** And caches.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is a plan on test data dangerous?

- A) It is not
- B) It deletes indexes
- C) It breaks explain
- D) It differs from production

<details><summary>Answer</summary>

**D.** The distribution differs.
→ [Expert](expert.en.md)

</details>
