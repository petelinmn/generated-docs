---
title: "Quiz: performance"
lang: en
track: unity
kind: module
doc: quiz
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
status: draft
updated: 2026-12-16
---

# Quiz: performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many ms per frame at 60 fps?

- A) About 16.7
- B) 60
- C) 1
- D) 100

<details><summary>Answer</summary>

**A.** 1000/60.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where to start optimizing?

- A) With the engine
- B) With measuring
- C) With micro-optimizations
- D) With rewriting

<details><summary>Answer</summary>

**B.** Otherwise the wrong thing.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many bullets were created for 1000 shots in the model?

- A) 5
- B) 1
- C) 6
- D) 1000

<details><summary>Answer</summary>

**C.** Reuse.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What gave less garbage?

- A) LINQ every frame
- B) The same
- C) Both are always zero
- D) The reused list

<details><summary>Answer</summary>

**D.** From the output.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Where to measure?

- A) In a build on the device
- B) Only in the editor
- C) By feel
- D) In Git

<details><summary>Answer</summary>

**A.** Editor overhead.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is forgotten with a pool?

- A) Deleting the scene
- B) Resetting state
- C) Creating objects
- D) Naming the class

<details><summary>Answer</summary>

**B.** Old values.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why `OverlapSphereNonAlloc`?

- A) Without physics
- B) For UI
- C) To write into a ready array
- D) To draw faster

<details><summary>Answer</summary>

**C.** No allocations.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 When is `GC.Collect` fitting?

- A) Every frame
- B) In a fight
- C) Never at all
- D) On a loading screen

<details><summary>Answer</summary>

**D.** The pause is unnoticed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why `sqrMagnitude`?

- A) Not to take a root
- B) More exact
- C) For 2D
- D) It is mandatory

<details><summary>Answer</summary>

**A.** The order is kept.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does CoreCLR change for GC?

- A) Nothing
- B) A different garbage collector
- C) GC disappears
- D) Only names

<details><summary>Answer</summary>

**B.** A new runtime.
→ [Expert](expert.en.md)

</details>
