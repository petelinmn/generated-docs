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
updated: 2026-12-07
---

# Quiz: 10 · RxJS in Angular

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who unsubscribes with `toSignal`?

- A) The stream
- B) Angular when the owner is destroyed
- C) You, manually
- D) Nobody

<details><summary>Answer</summary>

**B.** Tied to `DestroyRef`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `takeUntilDestroyed()` in a plain method:

- A) Does nothing
- B) Unsubscribes at once
- C) Throws
- D) Works

<details><summary>Answer</summary>

**C.** A `DestroyRef` is needed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `set('b'); set('c')` before a tick, `toObservable` emits:

- A) `b` and `c`
- B) Only `b`
- C) Nothing
- D) Only `c`

<details><summary>Answer</summary>

**D.** Asynchronous, latest only.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Debounced, cancellable search is easiest with:

- A) `toObservable` + `debounceTime` + `switchMap`
- B) `computed`
- C) An `effect` with an uncleared `setTimeout`
- D) `async`

<details><summary>Answer</summary>

**A.** RxJS handles time.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A resource's `params` returned `undefined`:

- A) The old value and `loading`
- B) No load, status `idle`
- C) A load with `undefined`
- D) An error

<details><summary>Answer</summary>

**B.** The way to request nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A resource parameter changes during a load:

- A) The new one waits
- B) An error
- C) `abortSignal` fires
- D) Both loads apply

<details><summary>Answer</summary>

**C.** The stale one is cancelled.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 The status after `user.set(x)`:

- A) `resolved`
- B) `reloading`
- C) `idle`
- D) `local`

<details><summary>Answer</summary>

**D.** A local edit.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 During `reload()` the value:

- A) Is kept
- B) Becomes `undefined`
- C) Becomes `defaultValue`
- D) Throws on read

<details><summary>Answer</summary>

**A.** The status is `reloading`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `toSignal` inside a method called from a template:

- A) Equivalent to `async`
- B) Wrong: errors and extra subscriptions
- C) Normal practice
- D) It caches itself

<details><summary>Answer</summary>

**B.** Create it once in a field.
→ [Expert theory](expert.en.md)

</details>
