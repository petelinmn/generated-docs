---
title: "Quiz: testing legacy code"
lang: en
track: testing
kind: module
doc: quiz
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
status: draft
updated: 2026-12-16
---

# Quiz: testing legacy code

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a characterization test pin?

- A) Style
- B) The current behaviour
- C) The desired behaviour
- D) Performance

<details><summary>Answer</summary>

**B.** It insures changes.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a seam?

- A) A comment
- B) A git branch
- C) A place to replace behaviour
- D) A bug

<details><summary>Answer</summary>

**C.** Without editing the place itself.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the first golden master run do?

- A) Deletes code
- B) Always fails
- C) Skips the test
- D) Records the reference

<details><summary>Answer</summary>

**D.** Later it compares.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why was `date` replaced?

- A) The output must repeat
- B) To speed up
- C) To fix a bug
- D) For the locale

<details><summary>Answer</summary>

**A.** Otherwise the reference is stale tomorrow.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What did reordering the rules break?

- A) Nothing
- B) The result for vip near the threshold
- C) An import
- D) Types

<details><summary>Answer</summary>

**B.** The order of discounts matters.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What to do with a found bug?

- A) Delete the test
- B) Leave it forever
- C) A separate change updating the reference
- D) Fix it quietly

<details><summary>Answer</summary>

**C.** A visible decision.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is a sprout method?

- A) A copy of a method
- B) Deleting a method
- C) Renaming
- D) New code in a new tested function

<details><summary>Answer</summary>

**D.** Without touching the old.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why are inputs at thresholds needed?

- A) Behaviour changes there
- B) It is faster
- C) pytest requires it
- D) For type coverage

<details><summary>Answer</summary>

**A.** Boundary values.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is auto-updating the reference dangerous?

- A) It is not
- B) Any change becomes "correct"
- C) It takes memory
- D) It breaks imports

<details><summary>Answer</summary>

**B.** The diff must be read.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to check that the reference protects?

- A) Raise the timeout
- B) Switch off assert
- C) Introduce a deliberate bug and see a failure
- D) Run twice

<details><summary>Answer</summary>

**C.** A mutation check.
→ [Expert](expert.en.md)

</details>
