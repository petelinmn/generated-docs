---
title: "Quiz: test organisation"
lang: en
track: testing
kind: module
doc: quiz
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
status: draft
updated: 2026-12-16
---

# Quiz: test organisation

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a builder give?

- A) It replaces mocks
- B) It makes a report
- C) Only what matters is seen in a test
- D) It speeds up the database

<details><summary>Answer</summary>

**C.** The rest is defaulted.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to exclude slow tests?

- A) `-k slow`
- B) `-x`
- C) `--lf`
- D) `-m "not slow"`

<details><summary>Answer</summary>

**D.** Selection by mark.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where are shared fixtures?

- A) `conftest.py`
- B) `setup.py`
- C) `__main__.py`
- D) `README`

<details><summary>Answer</summary>

**A.** pytest finds it itself.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `--durations` show?

- A) Mutants
- B) The slowest tests
- C) Coverage
- D) Memory

<details><summary>Answer</summary>

**B.** For optimisation.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why `--strict-markers`?

- A) It forbids skip
- B) It enables parallelism
- C) A typo in a mark becomes an error
- D) It speeds up

<details><summary>Answer</summary>

**C.** Otherwise a test is silently not selected.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `-n 4` do?

- A) 4 repeats
- B) 4 tests
- C) 4 marks
- D) Starts 4 processes

<details><summary>Answer</summary>

**D.** xdist is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What changes with a new `Order` field?

- A) Only the builder
- B) All tests
- C) The CI configuration
- D) Marks

<details><summary>Answer</summary>

**A.** Tests do not depend on the full constructor.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does a test fail only in parallel?

- A) A mark error
- B) A shared resource
- C) A slow CPU
- D) Always less memory

<details><summary>Answer</summary>

**B.** A file, port or database.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where are `session` fixtures with xdist?

- A) In the controller
- B) They do not work
- C) Each process has its own
- D) One for all

<details><summary>Answer</summary>

**C.** Processes do not share memory.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What goes to the PR stage?

- A) Only load tests
- B) Nothing
- C) Only E2E
- D) Fast and integration tests

<details><summary>Answer</summary>

**D.** A balance of time and signal.
→ [Expert](expert.en.md)

</details>
