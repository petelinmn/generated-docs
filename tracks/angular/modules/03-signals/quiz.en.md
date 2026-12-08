---
title: "Quiz: 03 · Signals"
lang: en
track: angular
kind: module
doc: quiz
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 03 · Signals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `quantity.set(5)` with `total` a `computed`. When is it recomputed?

- A) On a timer
- B) On the next read
- C) Immediately inside `set`
- D) Never

<details><summary>Answer</summary>

**B.** It is lazy.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `items().push(x)`:

- A) Throws
- B) Recomputes the `computed`
- C) Notifies nobody
- D) Updates the template

<details><summary>Answer</summary>

**C.** The reference is unchanged.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Two `set`s before the effect runs. The effect runs:

- A) Twice
- B) Three times
- C) Not at all
- D) Once with the latest value

<details><summary>Answer</summary>

**D.** It runs later.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `computed(() => flag() ? a() : 0)` with `flag` false, `a` changes:

- A) No recomputation
- B) It recomputes
- C) An error
- D) It returns `a`

<details><summary>Answer</summary>

**A.** `a` was not read.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `effect` outside an injection context without `injector`:

- A) Runs synchronously
- B) Throws
- C) Runs forever
- D) Is ignored

<details><summary>Answer</summary>

**B.** An injector is required.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A default taken from a list that the user may change:

- A) `effect` plus `signal`
- B) `untracked`
- C) `linkedSignal`
- D) `computed`

<details><summary>Answer</summary>

**C.** A writable derivation.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `previous.value` in `computation` is:

- A) The previous source value
- B) The initial value
- C) The run number
- D) The previous value of the `linkedSignal` itself

<details><summary>Answer</summary>

**D.** `previous.source` is the source.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `effect(async () => { await x; read(s()); })`: changing `s`

- A) Does not rerun the effect
- B) Reruns it
- C) Throws
- D) Cancels the `await`

<details><summary>Answer</summary>

**A.** Tracking is synchronous only.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `equal` do?

- A) Freezes the value
- B) Decides whether the value changed
- C) Copies the object
- D) Compares two signals

<details><summary>Answer</summary>

**B.** Equal values are ignored.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Does `asReadonly()` protect the inner array from `push`?

- A) Only in dev mode
- B) Only for primitives and arrays
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** It only removes the write methods.
→ [Expert theory](expert.en.md)

</details>
