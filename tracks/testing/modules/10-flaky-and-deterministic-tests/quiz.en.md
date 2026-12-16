---
title: "Quiz: flaky and deterministic tests"
lang: en
track: testing
kind: module
doc: quiz
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
status: draft
updated: 2026-12-16
---

# Quiz: flaky and deterministic tests

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a flaky test?

- A) It always fails
- B) It always passes
- C) It has no `assert`
- D) It changes result without a code change

<details><summary>Answer</summary>

**D.** Hence distrust of the suite.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to test "morning/afternoon"?

- A) Inject a clock
- B) Run it in the morning
- C) Change the OS clock
- D) Add `sleep`

<details><summary>Answer</summary>

**A.** Time is under the test control.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why a fixed seed?

- A) Coverage
- B) Repeatability
- C) Speed
- D) Security

<details><summary>Answer</summary>

**B.** The same sequence.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the lock in the example do?

- A) Removes threads
- B) Switches off the GIL
- C) Makes read and write one operation
- D) Speeds up

<details><summary>Answer</summary>

**C.** Updates are not lost.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is `wait_until` better than `sleep`?

- A) It never fails
- B) It is always faster
- C) No timeout is needed
- D) It waits exactly until the condition holds

<details><summary>Answer</summary>

**D.** And it fails with a clear message.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `FakeTimeProvider.Advance` move?

- A) Virtual time
- B) The system clock
- C) The CPU timer
- D) The CI queue

<details><summary>Answer</summary>

**A.** Only in objects that use the provider.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a `set` risky in a comparison with lists?

- A) It is not
- B) The order is undefined
- C) Sets are forbidden
- D) It loses types

<details><summary>Answer</summary>

**B.** Compare consistently.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is quarantine?

- A) Repeating 100 times
- B) Switching CI off
- C) A separate optional set with an owner
- D) Deleting the test

<details><summary>Answer</summary>

**C.** With a deadline.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a race rarely seen locally?

- A) Threads always run in turn
- B) There is no `assert`
- C) Python cancels races
- D) The switching window is narrow

<details><summary>Answer</summary>

**D.** Load raises the chance.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does Coyote check?

- A) Exploring execution schedules
- B) CSS coverage
- C) Database load
- D) Code format

<details><summary>Answer</summary>

**A.** A reproducible search for races.
→ [Expert](expert.en.md)

</details>
