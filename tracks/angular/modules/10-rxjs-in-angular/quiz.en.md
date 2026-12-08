---
title: "Quiz: 10 · RxJS in Angular"
lang: en
track: angular
kind: module
doc: quiz
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# Quiz: 10 · RxJS in Angular

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `toSignal(subject)` without options returns at once:

- A) The first future value
- B) `undefined`
- C) `null`
- D) An error

<details><summary>Answer</summary>

**B.** The stream is silent.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Who unsubscribes with `toSignal`?

- A) Nobody
- B) The stream
- C) Angular when the owner is destroyed
- D) You, manually

<details><summary>Answer</summary>

**C.** Tied to `DestroyRef`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `takeUntilDestroyed()` in a plain method:

- A) Works
- B) Does nothing
- C) Unsubscribes at once
- D) Throws

<details><summary>Answer</summary>

**D.** A `DestroyRef` is needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `set('b'); set('c')` before a tick, `toObservable` emits:

- A) Only `c`
- B) `b` and `c`
- C) Only `b`
- D) Nothing

<details><summary>Answer</summary>

**A.** Asynchronous, latest only.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Debounced, cancellable search is easiest with:

- A) `async`
- B) `toObservable` + `debounceTime` + `switchMap`
- C) `computed`
- D) An `effect` with an uncleared `setTimeout`

<details><summary>Answer</summary>

**B.** RxJS handles time.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A resource's `params` returned `undefined`:

- A) An error
- B) The old value and `loading`
- C) No load, status `idle`
- D) A load with `undefined`

<details><summary>Answer</summary>

**C.** The way to request nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A resource parameter changes during a load:

- A) Both loads apply
- B) The new one waits
- C) An error
- D) `abortSignal` fires

<details><summary>Answer</summary>

**D.** The stale one is cancelled.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The status after `user.set(x)`:

- A) `local`
- B) `resolved`
- C) `reloading`
- D) `idle`

<details><summary>Answer</summary>

**A.** A local edit.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 During `reload()` the value:

- A) Throws on read
- B) Is kept
- C) Becomes `undefined`
- D) Becomes `defaultValue`

<details><summary>Answer</summary>

**B.** The status is `reloading`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `toSignal` inside a method called from a template:

- A) It caches itself
- B) Equivalent to `async`
- C) Wrong: errors and extra subscriptions
- D) Normal practice

<details><summary>Answer</summary>

**C.** Create it once in a field.
→ [Expert theory](expert.en.md)

</details>
