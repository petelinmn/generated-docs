---
title: "Quiz: build and CI"
lang: en
track: unity
kind: module
doc: quiz
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
status: draft
updated: 2026-12-16
---

# Quiz: build and CI

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `-batchmode` do?

- A) Runs without an interface
- B) Always builds faster
- C) Tests only
- D) Deletes the cache

<details><summary>Answer</summary>

**A.** For automation.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What must the `-executeMethod` method be?

- A) Private in a scene `MonoBehaviour`
- B) Static
- C) A constructor
- D) A coroutine

<details><summary>Answer</summary>

**B.** By the documentation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What code does the Switch build have in the model?

- A) 2
- B) No code
- C) 1
- D) 0

<details><summary>Answer</summary>

**C.** No output and an unsupported target.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where to keep the build script?

- A) In a scene
- B) In `Resources`
- C) In `Library`
- D) In an `Editor` folder

<details><summary>Answer</summary>

**D.** Editor API.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How to report a failure?

- A) A non-zero exit code
- B) Only `Debug.Log`
- C) A popup
- D) No way

<details><summary>Answer</summary>

**A.** CI reads the code.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What shortens CI time?

- A) More scenes
- B) A `Library/` cache
- C) Deleting `.meta`
- D) No tests

<details><summary>Answer</summary>

**B.** No repeated import.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does IL2CPP do?

- A) Encrypts assets
- B) Draws
- C) Translates IL to C++
- D) Interprets

<details><summary>Answer</summary>

**C.** AOT.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to pass a version to a build?

- A) Impossible
- B) Through a tag
- C) Through the camera
- D) With your own argument

<details><summary>Answer</summary>

**D.** Argument parsing.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why did a method vanish in a release?

- A) Stripping removed what only reflection calls
- B) GC
- C) Git
- D) A shader

<details><summary>Answer</summary>

**A.** Keep it explicitly.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why are tests and `-quit` incompatible?

- A) They are compatible
- B) It exits before the tests end
- C) Syntax
- D) The license

<details><summary>Answer</summary>

**B.** The documentation.
→ [Expert](expert.en.md)

</details>
