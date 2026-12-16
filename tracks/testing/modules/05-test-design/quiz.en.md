---
title: "Quiz: test design"
lang: en
track: testing
kind: module
doc: quiz
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
status: draft
updated: 2026-12-16
---

# Quiz: test design

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which values to take for the threshold `<= 1`?

- A) 1 and slightly more than 1
- B) Only 0.5
- C) 100 and 200
- D) Only -1

<details><summary>Answer</summary>

**A.** Both sides of the boundary.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What unites an equivalence class?

- A) The same length
- B) The same behaviour
- C) The same type
- D) One test file

<details><summary>Answer</summary>

**B.** A representative and the edges are enough.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a decision table list?

- A) Dependencies
- B) Run time
- C) Combinations of conditions
- D) Test files

<details><summary>Answer</summary>

**C.** And the expected result of each.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why `id` in `pytest.param`?

- A) Run order
- B) Skipping
- C) A timeout
- D) A readable case name

<details><summary>Answer</summary>

**D.** It is clear what failed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is bad about a loop over cases inside a test?

- A) The first failure hides the rest
- B) It does not work in pytest
- C) It is always slow
- D) PEP 8 forbids it

<details><summary>Answer</summary>

**A.** And there are no separate results.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is bad about computing the expected value in a test?

- A) It hampers mocking
- B) It copies a possible bug of the code
- C) It does not compile
- D) It raises coverage

<details><summary>Answer</summary>

**B.** Write values explicitly.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What to compare for a clear message?

- A) Only the first element
- B) The type string
- C) The whole object
- D) The length

<details><summary>Answer</summary>

**C.** pytest shows the difference.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is checked besides allowed state transitions?

- A) UI colours
- B) The OS version
- C) The class name
- D) Forbidden ones

<details><summary>Answer</summary>

**D.** That is where the bugs are.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is pairwise?

- A) Covering all pairs of values
- B) Pair programming
- C) Two tests per function
- D) Comparing two versions

<details><summary>Answer</summary>

**A.** It reduces the number of combinations.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What shows weak checks best?

- A) Run speed
- B) Mutation testing
- C) Line coverage
- D) The number of tests

<details><summary>Answer</summary>

**B.** Changes in code must make tests fail.
→ [Expert](expert.en.md)

</details>
