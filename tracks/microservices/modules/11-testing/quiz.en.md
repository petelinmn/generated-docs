---
title: "Quiz: Testing microservices"
lang: en
track: microservices
kind: module
doc: quiz
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Testing microservices

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which tests should there be most of, per the pyramid?

- A) End-to-end
- B) Unit
- C) Load
- D) Manual

<details><summary>Answer</summary>

**B.** They are fast and cheap.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why is a hand-written stub of a neighbour service dangerous?

- A) It is slow
- B) It ages: the provider changes while the stub and tests stay "green"
- C) It is expensive
- D) It cannot run

<details><summary>Answer</summary>

**B.** Hence contract tests are needed.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a consumer contract record?

- A) Everything the provider returns
- B) What the consumer needs
- C) Only service names
- D) The load

<details><summary>Answer</summary>

**B.** The minimum needed; extra provider fields do not violate the contract.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is true about end-to-end tests?

- [ ] A) Slow
- [ ] B) Brittle
- [ ] C) Needed for every detail
- [ ] D) Few, only for the main scenarios

<details><summary>Answer</summary>

**A, B, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a component test?

- A) A test of one function
- B) A test of one service as a whole with neighbours replaced
- C) A test of the whole system
- D) An interface test

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does a mock differ from a stub?

- A) It does not
- B) A mock verifies that a call happened
- C) A stub is slower
- D) A mock returns answers

<details><summary>Answer</summary>

**B.** A stub returns prepared answers.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What are synthetic checks for?

- A) To replace tests
- B) To detect problems on the live system with periodic scenarios
- C) For encryption
- D) For building

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to test an asynchronous chain of events?

- A) With a fixed pause
- B) By waiting for a condition with a timeout
- C) Without checking
- D) By restarting

<details><summary>Answer</summary>

**B.** Fixed pauses are unstable.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What violates a consumer contract?

- A) The provider adding a field
- B) Renaming a field the consumer needs
- C) A performance improvement
- D) A new library version

<details><summary>Answer</summary>

**B.**

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does a "copy of production for tests" not solve the integration problem?

<details><summary>Answer</summary>

It is expensive and diverges from the original (data, load, configuration), and tests in it are slow and brittle. Contract tests, a safe canary release and monitoring are more effective.

→ [Expert](expert.en.md)

</details>
