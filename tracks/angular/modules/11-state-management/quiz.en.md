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

## 1. 🟢 One component needs the open tab number. Where to keep it?

- A) A root service
- B) A signal in the component
- C) A global store
- D) `localStorage`

<details><summary>Answer</summary>

**B.** Close to its use.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A cart `total` should be:

- A) Computed in an `effect`
- B) Requested from the server every time
- C) Derived with `computed`
- D) Stored and updated by hand

<details><summary>Answer</summary>

**C.** A derivation cannot drift.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `patchState(store, { filter: 'a' })` changes:

- A) The whole state
- B) Nothing without a subscription
- C) Only computed values
- D) Only `filter`

<details><summary>Answer</summary>

**D.** A partial update.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `patchState` in a component on a protected store:

- A) A compile error
- B) Works
- C) Is silently ignored
- D) An error in tests only

<details><summary>Answer</summary>

**A.** `protectedState` by default.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A store in component `providers`: two component copies get:

- A) The root one
- B) Two stores
- C) One shared
- D) An error

<details><summary>Answer</summary>

**B.** An instance per element.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `addEntities` with an existing `id`:

- A) It is duplicated
- B) An error
- C) The old record stays
- D) It is replaced

<details><summary>Answer</summary>

**C.** Use `setEntity` to replace.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `const x = s(); await f(); s.set(x - 1)` with two parallel calls:

- A) Both apply
- B) An error
- C) The second call waits
- D) One subtraction is lost

<details><summary>Answer</summary>

**D.** Use `update`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A request error without `catchError` inside `switchMap` in `rxMethod`:

- A) The method's stream ends
- B) Later calls work
- C) The request is retried
- D) State rolls back

<details><summary>Answer</summary>

**A.** An error is terminal.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `unprotected` give?

- A) Access to private methods
- B) Writing state from a test
- C) Turns off types
- D) A copy of the store

<details><summary>Answer</summary>

**B.** From the `testing` package.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A list filter must survive in a link. Where?

- A) In a root store
- B) In a cookie
- C) In query parameters
- D) In a component signal

<details><summary>Answer</summary>

**C.** The URL is state too.
→ [Expert theory](expert.en.md)

</details>
