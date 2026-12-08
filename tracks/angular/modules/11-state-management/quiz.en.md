---
title: "Quiz: 11 · State management"
lang: en
track: angular
kind: module
doc: quiz
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 11 · State management

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A cart `total` should be:

- A) Requested from the server every time
- B) Derived with `computed`
- C) Stored and updated by hand
- D) Computed in an `effect`

<details><summary>Answer</summary>

**B.** A derivation cannot drift.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `patchState(store, { filter: 'a' })` changes:

- A) Nothing without a subscription
- B) Only computed values
- C) Only `filter`
- D) The whole state

<details><summary>Answer</summary>

**C.** A partial update.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `patchState` in a component on a protected store:

- A) Works
- B) Is silently ignored
- C) An error in tests only
- D) A compile error

<details><summary>Answer</summary>

**D.** `protectedState` by default.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 A store in component `providers`: two component copies get:

- A) Two stores
- B) One shared
- C) An error
- D) The root one

<details><summary>Answer</summary>

**A.** An instance per element.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `addEntities` with an existing `id`:

- A) An error
- B) The old record stays
- C) It is replaced
- D) It is duplicated

<details><summary>Answer</summary>

**B.** Use `setEntity` to replace.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `const x = s(); await f(); s.set(x - 1)` with two parallel calls:

- A) An error
- B) The second call waits
- C) One subtraction is lost
- D) Both apply

<details><summary>Answer</summary>

**C.** Use `update`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A request error without `catchError` inside `switchMap` in `rxMethod`:

- A) Later calls work
- B) The request is retried
- C) State rolls back
- D) The method's stream ends

<details><summary>Answer</summary>

**D.** An error is terminal.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `unprotected` give?

- A) Writing state from a test
- B) Turns off types
- C) A copy of the store
- D) Access to private methods

<details><summary>Answer</summary>

**A.** From the `testing` package.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A list filter must survive in a link. Where?

- A) In a cookie
- B) In query parameters
- C) In a component signal
- D) In a root store

<details><summary>Answer</summary>

**B.** The URL is state too.
→ [Expert theory](expert.en.md)

</details>
