---
title: "Quiz: DOTS"
lang: en
track: unity
kind: module
doc: quiz
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
status: draft
updated: 2026-12-16
---

# Quiz: DOTS

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a component hold in ECS?

- A) Only methods
- B) A scene
- C) A shader
- D) Data

<details><summary>Answer</summary>

**D.** Logic is in systems.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why are dense arrays faster?

- A) Cache locality
- B) Fewer types
- C) They are on disk
- D) Always no GC

<details><summary>Answer</summary>

**A.** Cache lines.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does Burst do?

- A) Sends packets
- B) Compiles into fast code
- C) Draws
- D) Stores scenes

<details><summary>Answer</summary>

**B.** A compiler.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What about the result in the model?

- A) An error
- B) Random
- C) The same
- D) Different

<details><summary>Answer</summary>

**C.** Only the speed differs.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 When to call `Complete`?

- A) At once
- B) Never
- C) In `Awake`
- D) As late as possible

<details><summary>Answer</summary>

**D.** Let the threads work.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is not allowed in a Burst job?

- A) Managed objects
- B) Numbers
- C) `NativeArray`
- D) Structs

<details><summary>Answer</summary>

**A.** A limit.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Who frees `NativeArray`?

- A) No need
- B) The code through `Dispose`
- C) GC
- D) The editor

<details><summary>Answer</summary>

**B.** Native memory.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What unites the entities of an archetype?

- A) One layer
- B) One scene
- C) One component set
- D) One name

<details><summary>Answer</summary>

**C.** Chunks.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is adding a component expensive?

- A) Compilation
- B) Disk
- C) Network
- D) A move to another archetype

<details><summary>Answer</summary>

**D.** A structural change.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why `[ReadOnly]`?

- A) To allow parallel reading
- B) To speed up disk
- C) To protect from Git
- D) For UI

<details><summary>Answer</summary>

**A.** The safety system.
→ [Expert](expert.en.md)

</details>
