---
title: "Quiz: testing in production"
lang: en
track: testing
kind: module
doc: quiz
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
status: draft
updated: 2026-12-16
---

# Quiz: testing in production

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a canary release?

- A) A release at night
- B) A test without a server
- C) A copy of the database
- D) A new version on part of the traffic

<details><summary>Answer</summary>

**D.** It limits the damage.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why a flag kill switch?

- A) To switch a feature off fast
- B) To speed up the build
- C) To delete data
- D) To raise coverage

<details><summary>Answer</summary>

**A.** Without a new deployment.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the user get during a shadow run?

- A) An error
- B) The old result
- C) The new result
- D) Both

<details><summary>Answer</summary>

**B.** The new one is only compared.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a synthetic check do?

- A) Compiles
- B) Counts mutants
- C) Runs a scenario on a schedule
- D) Mocks services

<details><summary>Answer</summary>

**C.** It finds a failure before customers.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is `hash()` unfit for buckets in Python?

- A) It is slow
- B) Always negative
- C) It does not work with strings
- D) It differs between processes

<details><summary>Answer</summary>

**D.** Stability is needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why "wait" at 100 requests?

- A) Too little data for a verdict
- B) A network error
- C) The canary is broken
- D) A rollback is needed

<details><summary>Answer</summary>

**A.** One error gives 1%.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What did the shadow run find in the example?

- A) A race
- B) A difference at the boundary and rounding
- C) A memory leak
- D) SQL injection

<details><summary>Answer</summary>

**B.** Inputs 100 and 105.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is needed before a chaos experiment?

- A) Switching monitoring off
- B) Deleting backups
- C) A hypothesis and a way to stop
- D) A team holiday

<details><summary>Answer</summary>

**C.** Risk control.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why are long-lived flags dangerous?

- A) They slow DNS
- B) They break git
- C) They are not
- D) The number of code combinations grows

<details><summary>Answer</summary>

**D.** They must be removed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What complements the technical canary metrics?

- A) Business indicators
- B) The number of lines
- C) The OS version
- D) A button colour

<details><summary>Answer</summary>

**A.** The bug may not be technical.
→ [Expert](expert.en.md)

</details>
