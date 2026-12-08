---
title: "Quiz: Orleans"
lang: en
track: system-design
kind: library
doc: quiz
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: Orleans

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you obtain a grain?

- A) From DI as a singleton
- B) `GetGrain<T>(key)`
- C) `new Counter()`
- D) Via `CreateGrainAsync`

<details><summary>Answer</summary>

**B.** Grains are never created explicitly.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `GetGrain` for a never-used key:

- A) Returns `null`
- B) Creates a database row
- C) Returns a reference; activation on call
- D) Throws

<details><summary>Answer</summary>

**C.** A virtual actor always exists.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The caller mutated the argument after the call. What does the grain hold?

- A) The new value
- B) `null`
- C) An exception
- D) The old value: it got a copy

<details><summary>Answer</summary>

**D.** Arguments are copied.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A plain grain field after deactivation:

- A) Resets
- B) Is kept by the cluster
- C) Is saved automatically
- D) Is replicated

<details><summary>Answer</summary>

**A.** Only `WriteStateAsync` makes state durable.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The effect of `[Reentrant]`:

- A) Calls are retried
- B) Requests interleave at `await`
- C) The grain runs on several threads at once
- D) Several activations per key

<details><summary>Answer</summary>

**B.** Execution is still single-threaded but interleaved.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Two non-reentrant grains call each other in a cycle:

- A) An immediate result
- B) Both deactivate
- C) `TimeoutException`
- D) `StackOverflowException`

<details><summary>Answer</summary>

**C.** The call waits for a busy grain.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A daily tick even for an inactive grain:

- A) Grain timer
- B) `Task.Delay` in `OnActivateAsync`
- C) `[AlwaysInterleave]`
- D) Reminder

<details><summary>Answer</summary>

**D.** Reminders are durable.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `[StatelessWorker]` is for:

- A) Parallel processing without state
- B) Persisting state
- C) Guaranteeing one activation
- D) Subscribing to streams

<details><summary>Answer</summary>

**A.** There may be several activations.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The grain's silo stopped. What next?

- A) The cluster stops
- B) Activation on another silo without the fields
- C) The reference stops working
- D) Fields are migrated

<details><summary>Answer</summary>

**B.** Identity moves, memory does not.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why avoid `ConfigureAwait(false)` in a grain?

- A) It slows serialization
- B) It disables reminders
- C) The continuation leaves the grain scheduler
- D) It does not compile

<details><summary>Answer</summary>

**C.** Single-threadedness is lost.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A call timed out. The operation:

- A) Certainly did not happen
- B) Was cancelled automatically
- C) Will be retried by Orleans
- D) May have happened

<details><summary>Answer</summary>

**D.** Idempotency is needed.
→ [Expert theory](expert.en.md)

</details>
