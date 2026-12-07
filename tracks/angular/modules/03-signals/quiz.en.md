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
updated: 2026-12-07
---

# Quiz: 03 · Signals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `items().push(x)`:

- A) Recomputes the `computed`
- B) Notifies nobody
- C) Updates the template
- D) Throws

<details><summary>Answer</summary>

**B.** The reference is unchanged.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Two `set`s before the effect runs. The effect runs:

- A) Three times
- B) Not at all
- C) Once with the latest value
- D) Twice

<details><summary>Answer</summary>

**C.** It runs later.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `computed(() => flag() ? a() : 0)` with `flag` false, `a` changes:

- A) It recomputes
- B) An error
- C) It returns `a`
- D) No recomputation

<details><summary>Answer</summary>

**D.** `a` was not read.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `effect` outside an injection context without `injector`:

- A) Throws
- B) Runs forever
- C) Is ignored
- D) Runs synchronously

<details><summary>Answer</summary>

**A.** An injector is required.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A default taken from a list that the user may change:

- A) `untracked`
- B) `linkedSignal`
- C) `computed`
- D) `effect` plus `signal`

<details><summary>Answer</summary>

**B.** A writable derivation.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `previous.value` in `computation` is:

- A) The initial value
- B) The run number
- C) The previous value of the `linkedSignal` itself
- D) The previous source value

<details><summary>Answer</summary>

**C.** `previous.source` is the source.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `effect(async () => { await x; read(s()); })`: changing `s`

- A) Reruns it
- B) Throws
- C) Cancels the `await`
- D) Does not rerun the effect

<details><summary>Answer</summary>

**D.** Tracking is synchronous only.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `equal` do?

- A) Decides whether the value changed
- B) Copies the object
- C) Compares two signals
- D) Freezes the value

<details><summary>Answer</summary>

**A.** Equal values are ignored.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Does `asReadonly()` protect the inner array from `push`?

- A) Only for primitives and arrays
- B) No
- C) Yes
- D) Only in dev mode

<details><summary>Answer</summary>

**B.** It only removes the write methods.
→ [Expert theory](expert.en.md)

</details>
