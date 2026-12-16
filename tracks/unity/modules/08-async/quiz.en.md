---
title: "Quiz: asynchrony"
lang: en
track: unity
kind: module
doc: quiz
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
status: draft
updated: 2026-12-16
---

# Quiz: asynchrony

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 On which thread does a coroutine work?

- A) Any
- B) The main one
- C) A separate one
- D) The GC thread

<details><summary>Answer</summary>

**B.** It is not a thread.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `yield return null` do?

- A) Throws
- B) Waits a second
- C) Waits for the next frame
- D) Finishes

<details><summary>Answer</summary>

**C.** One frame.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happened to careless in the model?

- A) It was cancelled
- B) It crashed
- C) It did not start
- D) It ran after destruction

<details><summary>Answer</summary>

**D.** No token.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to return to the main thread?

- A) `Awaitable.MainThreadAsync()`
- B) `Task.Run`
- C) `Thread.Sleep`
- D) `Update`

<details><summary>Answer</summary>

**A.** An explicit switch.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How to cancel an object’s wait?

- A) With a tag
- B) `destroyCancellationToken`
- C) `Destroy(null)`
- D) `timeScale`

<details><summary>Answer</summary>

**B.** A token.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why not await twice?

- A) The license
- B) It is always possible
- C) Instances are pooled
- D) A C# restriction

<details><summary>Answer</summary>

**C.** They are reused.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What must not be called from a background thread?

- A) Math
- B) Your classes
- C) A local `List<T>`
- D) Unity object APIs

<details><summary>Answer</summary>

**D.** The main thread.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the coroutine model print on the first frame?

- A) `light on (1)` and `door on (1)`
- B) Only light
- C) Both off
- D) Nothing

<details><summary>Answer</summary>

**A.** One step of each.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How is `Task.Delay` different for a game?

- A) Works only in a coroutine
- B) It does not follow game time
- C) Always faster
- D) It does not compile

<details><summary>Answer</summary>

**B.** A pause has no effect.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where do ordinary `Task`s resume?

- A) In the background forever
- B) In `Awake`
- C) In the `Update` phase
- D) Always in `LateUpdate`

<details><summary>Answer</summary>

**C.** By the execution order docs.
→ [Expert](expert.en.md)

</details>
