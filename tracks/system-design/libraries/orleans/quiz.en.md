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
updated: 2026-12-07
---

# Quiz: Orleans

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `GetGrain` for a never-used key:

- A) Creates a database row
- B) Returns a reference; activation on call
- C) Throws
- D) Returns `null`

<details><summary>Answer</summary>

**B.** A virtual actor always exists.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The caller mutated the argument after the call. What does the grain hold?

- A) `null`
- B) An exception
- C) The old value: it got a copy
- D) The new value

<details><summary>Answer</summary>

**C.** Arguments are copied.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A plain grain field after deactivation:

- A) Is kept by the cluster
- B) Is saved automatically
- C) Is replicated
- D) Resets

<details><summary>Answer</summary>

**D.** Only `WriteStateAsync` makes state durable.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The effect of `[Reentrant]`:

- A) Requests interleave at `await`
- B) The grain runs on several threads at once
- C) Several activations per key
- D) Calls are retried

<details><summary>Answer</summary>

**A.** Execution is still single-threaded but interleaved.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Two non-reentrant grains call each other in a cycle:

- A) Both deactivate
- B) `TimeoutException`
- C) `StackOverflowException`
- D) An immediate result

<details><summary>Answer</summary>

**B.** The call waits for a busy grain.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A daily tick even for an inactive grain:

- A) `Task.Delay` in `OnActivateAsync`
- B) `[AlwaysInterleave]`
- C) Reminder
- D) Grain timer

<details><summary>Answer</summary>

**C.** Reminders are durable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `[StatelessWorker]` is for:

- A) Persisting state
- B) Guaranteeing one activation
- C) Subscribing to streams
- D) Parallel processing without state

<details><summary>Answer</summary>

**D.** There may be several activations.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The grain's silo stopped. What next?

- A) Activation on another silo without the fields
- B) The reference stops working
- C) Fields are migrated
- D) The cluster stops

<details><summary>Answer</summary>

**A.** Identity moves, memory does not.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why avoid `ConfigureAwait(false)` in a grain?

- A) It disables reminders
- B) The continuation leaves the grain scheduler
- C) It does not compile
- D) It slows serialization

<details><summary>Answer</summary>

**B.** Single-threadedness is lost.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A call timed out. The operation:

- A) Was cancelled automatically
- B) Will be retried by Orleans
- C) May have happened
- D) Certainly did not happen

<details><summary>Answer</summary>

**C.** Idempotency is needed.
→ [Expert theory](expert.en.md)

</details>
