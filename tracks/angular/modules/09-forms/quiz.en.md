---
title: "Quiz: 09 · Forms"
lang: en
track: angular
kind: module
doc: quiz
slug: 09-forms
part: 2
tags: [angular, forms, validation, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 09 · Forms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `formControlName` need?

- A) Nothing
- B) `ReactiveFormsModule` and `[formGroup]`
- C) `FormsModule`
- D) `FormField`

<details><summary>Answer</summary>

**B.** Reactive form directives.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A disabled field in `form.value`:

- A) Is `null`
- B) Causes an error
- C) Is absent
- D) Is present

<details><summary>Answer</summary>

**C.** It is in `getRawValue`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Async validation is running. `valid()` and `invalid()`:

- A) `true` and `false`
- B) `false` and `true`
- C) Both `true`
- D) Both `false`

<details><summary>Answer</summary>

**D.** A pending state.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `reset()` on `new FormControl('a')` gives:

- A) `null`
- B) `'a'`
- C) `''`
- D) `undefined`

<details><summary>Answer</summary>

**A.** Without `nonNullable`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A required field hidden via `hidden`:

- A) Gets a default
- B) Does not make the form invalid
- C) Blocks submission
- D) Is removed from the model

<details><summary>Answer</summary>

**B.** It is not validated.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `submit` on an invalid form:

- A) Throws
- B) Clears the form
- C) Does not call the action
- D) Calls the action

<details><summary>Answer</summary>

**C.** It returns `false`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `patchValue` with an extra key:

- A) Throws
- B) Adds a control
- C) Resets the form
- D) Silently ignores it

<details><summary>Answer</summary>

**D.** A partial update.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Signal Forms `required` for the value `0`:

- A) Treats it as present
- B) Treats it as empty
- C) Throws
- D) Depends on the field type

<details><summary>Answer</summary>

**A.** Zero is a value.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Is form validation enough?

- A) Yes with `validateHttp`
- B) No, the server checks too
- C) Yes
- D) Yes if typed

<details><summary>Answer</summary>

**B.** The client can be bypassed.
→ [Expert theory](expert.en.md)

</details>
