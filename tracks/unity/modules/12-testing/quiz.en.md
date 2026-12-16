---
title: "Quiz: testing"
lang: en
track: unity
kind: module
doc: quiz
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
status: draft
updated: 2026-12-16
---

# Quiz: testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is a damage computation checked fastest?

- A) In a build
- B) EditMode
- C) PlayMode
- D) By hand

<details><summary>Answer</summary>

**B.** Without the loop.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `[UnityTest]` give?

- A) Disables a test
- B) Writes to Git
- C) Waiting for frames
- D) Speeds up

<details><summary>Answer</summary>

**C.** A coroutine.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the model check at 1.2 s?

- A) A shot
- B) A critical hit
- C) An error
- D) Refusal before the cooldown

<details><summary>Answer</summary>

**D.** 0.5 s has not passed.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why fix `roll`?

- A) A predictable result
- B) Faster
- C) Less memory
- D) For graphics

<details><summary>Answer</summary>

**A.** Determinism.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which flag not to add?

- A) `-testResults`
- B) `-quit`
- C) `-batchmode`
- D) `-testPlatform`

<details><summary>Answer</summary>

**B.** It closes earlier.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The result format?

- A) PNG
- B) Console only
- C) NUnit XML
- D) CSV

<details><summary>Answer</summary>

**C.** `-testResults`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where does test code live?

- A) In `Library`
- B) In a prefab
- C) In settings
- D) In a separate assembly

<details><summary>Answer</summary>

**D.** `.asmdef`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do with objects after a test?

- A) Destroy in `TearDown`
- B) Leave them
- C) Save into an asset
- D) Nothing

<details><summary>Answer</summary>

**A.** Isolation.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What replaces a fixed wait?

- A) Removing the check
- B) Waiting for a condition with a timeout
- C) Always a longer delay
- D) `Thread.Sleep`

<details><summary>Answer</summary>

**B.** More stable.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to pass time into a rule?

- A) Read `Time.time` inside
- B) No way
- C) As a parameter or interface
- D) Through statics

<details><summary>Answer</summary>

**C.** Testability.
→ [Expert](expert.en.md)

</details>
