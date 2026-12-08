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
updated: 2026-12-08
---

# Quiz: 09 · Forms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The user typed into a `[formField]`. What changed?

- A) Nothing until submit
- B) The model signal
- C) Only the DOM
- D) `FormControl`

<details><summary>Answer</summary>

**B.** Two-way sync.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `formControlName` need?

- A) `FormField`
- B) Nothing
- C) `ReactiveFormsModule` and `[formGroup]`
- D) `FormsModule`

<details><summary>Answer</summary>

**C.** Reactive form directives.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A disabled field in `form.value`:

- A) Is present
- B) Is `null`
- C) Causes an error
- D) Is absent

<details><summary>Answer</summary>

**D.** It is in `getRawValue`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Async validation is running. `valid()` and `invalid()`:

- A) Both `false`
- B) `true` and `false`
- C) `false` and `true`
- D) Both `true`

<details><summary>Answer</summary>

**A.** A pending state.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `reset()` on `new FormControl('a')` gives:

- A) `undefined`
- B) `null`
- C) `'a'`
- D) `''`

<details><summary>Answer</summary>

**B.** Without `nonNullable`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A required field hidden via `hidden`:

- A) Is removed from the model
- B) Gets a default
- C) Does not make the form invalid
- D) Blocks submission

<details><summary>Answer</summary>

**C.** It is not validated.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `submit` on an invalid form:

- A) Calls the action
- B) Throws
- C) Clears the form
- D) Does not call the action

<details><summary>Answer</summary>

**D.** It returns `false`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `patchValue` with an extra key:

- A) Silently ignores it
- B) Throws
- C) Adds a control
- D) Resets the form

<details><summary>Answer</summary>

**A.** A partial update.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Signal Forms `required` for the value `0`:

- A) Depends on the field type
- B) Treats it as present
- C) Treats it as empty
- D) Throws

<details><summary>Answer</summary>

**B.** Zero is a value.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Is form validation enough?

- A) Yes if typed
- B) Yes with `validateHttp`
- C) No, the server checks too
- D) Yes

<details><summary>Answer</summary>

**C.** The client can be bypassed.
→ [Expert theory](expert.en.md)

</details>
