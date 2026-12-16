---
title: "Quiz: mutation testing"
lang: en
track: testing
kind: module
doc: quiz
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
status: draft
updated: 2026-12-16
---

# Quiz: mutation testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a mutation tool do?

- A) Changes code and runs tests
- B) Writes tests
- C) Measures load
- D) Formats code

<details><summary>Answer</summary>

**A.** That is how tests are checked.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does "Killed" mean?

- A) A test was deleted
- B) Tests failed on the mutant
- C) The process was killed
- D) The mutant did not build

<details><summary>Answer</summary>

**B.** That is good.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the surviving `>` show?

- A) 0% coverage
- B) A mock is needed
- C) There is no test for 100
- D) The code is wrong

<details><summary>Answer</summary>

**C.** The boundary is not checked.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Line coverage in the example?

- A) 0%
- B) 50%
- C) 80%
- D) 100%

<details><summary>Answer</summary>

**D.** But one bug goes unnoticed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is an equivalent mutant?

- A) One that does not change behaviour
- B) Two equal copies
- C) A compile error
- D) A mutant in tests

<details><summary>Answer</summary>

**A.** It cannot be killed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why `--since`?

- A) To switch tests off
- B) To mutate only what changed
- C) To give the .NET version
- D) To set a threshold

<details><summary>Answer</summary>

**B.** It saves time.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the mutator do in `finally`?

- A) Commits
- B) Restarts
- C) Restores the source code
- D) Deletes tests

<details><summary>Answer</summary>

**C.** So as not to leave a mutant.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `NoCoverage` for?

- A) The mutant is killed
- B) There is no build
- C) There are no logs
- D) The mutant was not executed by tests at all

<details><summary>Answer</summary>

**D.** It is a coverage gap.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why do flaky tests distort the score?

- A) A random failure kills a mutant
- B) They add mutants
- C) They slow the compiler
- D) They distort nothing

<details><summary>Answer</summary>

**A.** The score is inflated.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How does Stryker avoid rebuilding per mutant?

- A) It does not
- B) It compiles all mutations at once and switches them
- C) It interprets the code
- D) It mutates DLLs in OS memory

<details><summary>Answer</summary>

**B.** Mutation switching.
→ [Expert](expert.en.md)

</details>
