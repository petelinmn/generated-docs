---
title: "Quiz: testing strategy"
lang: en
track: testing
kind: module
doc: quiz
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
status: draft
updated: 2026-12-16
---

# Quiz: testing strategy

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `Missing` show?

- A) Skipped tests
- B) Type errors
- C) Unexecuted lines and branches
- D) Deleted files

<details><summary>Answer</summary>

**C.** The place to look at.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What to test most thoroughly?

- A) Indentation
- B) Comments
- C) Third-party libraries
- D) Money and data

<details><summary>Answer</summary>

**D.** High damage.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 When to run unit tests?

- A) On every commit
- B) Once a quarter
- C) After a release
- D) Only locally

<details><summary>Answer</summary>

**A.** They are fast.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is risk-based testing?

- A) Only E2E
- B) Spreading effort by risk
- C) Random tests
- D) Tests without code

<details><summary>Answer</summary>

**B.** Likelihood × impact.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is `--cov-branch` better than lines?

- A) pytest is not needed
- B) It checks types
- C) It sees an untested branch of a condition
- D) It is faster

<details><summary>Answer</summary>

**C.** A line can execute partly.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens with `--cov-fail-under=90`?

- A) Tests are added
- B) Code is formatted
- C) Nothing
- D) The run fails below 90%

<details><summary>Answer</summary>

**D.** A gate in CI.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a threshold as a goal harmful?

- A) It encourages tests without checks
- B) It slows Python
- C) It breaks git
- D) It forbids mocks

<details><summary>Answer</summary>

**A.** A number for its own sake.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where does mutation testing belong?

- A) Only in production
- B) On a schedule or on changes
- C) On every save
- D) Never

<details><summary>Answer</summary>

**B.** It is slow.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where is the "trophy" suitable?

- A) In compilers
- B) Nowhere
- C) Where bugs are in glue, not calculations
- D) Only in embedded

<details><summary>Answer</summary>

**C.** The centre is integration.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Which metric best shows strategy gaps?

- A) The number of tests
- B) Lines of code
- C) Commits per day
- D) Bugs that reached production

<details><summary>Answer</summary>

**D.** The final signal.
→ [Expert](expert.en.md)

</details>
