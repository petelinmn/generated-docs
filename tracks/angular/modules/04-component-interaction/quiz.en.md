---
title: "Quiz: 04 · Component interaction"
lang: en
track: angular
kind: module
doc: quiz
slug: 04-component-interaction
part: 1
tags: [angular, components, inputs-outputs, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 04 · Component interaction

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to pass the number 5 to `amount`?

- A) `{{amount=5}}`
- B) `[amount]="5"`
- C) `amount="5"`
- D) `(amount)="5"`

<details><summary>Answer</summary>

**B.** Brackets give an expression.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How is an `input()` read?

- A) `value.get()`
- B) `value.value`
- C) By calling `value()`
- D) As a field `value`

<details><summary>Answer</summary>

**C.** It is a signal.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does a child notify the parent?

- A) By changing an input
- B) `viewChild`
- C) `ng-content`
- D) `output().emit()`

<details><summary>Answer</summary>

**D.** An output.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `<ng-content select="[title]">` do?

- A) Takes elements with a `title` attribute
- B) Looks for a `title` tag
- C) Sets the title
- D) Hides the attribute

<details><summary>Answer</summary>

**A.** A CSS-like selector.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `<app-x disabled />` with `input(false, {transform: booleanAttribute})` gives:

- A) An error
- B) `true`
- C) `false`
- D) `''`

<details><summary>Answer</summary>

**B.** Attribute presence.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `[(stars)]="value"` works if the child has:

- A) `stars = output()`
- B) `stars = signal(0)`
- C) `stars = model(0)`
- D) `stars = input(0)`

<details><summary>Answer</summary>

**C.** `model` provides both halves.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The type of `viewChild('x')` without `required`:

- A) Always an element
- B) An array
- C) A promise
- D) A signal that may be `undefined`

<details><summary>Answer</summary>

**D.** The element may be absent.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A panel with `@if` around `ng-content` is closed. The heavy child:

- A) Is still created
- B) Is not created
- C) Is created on open
- D) Causes an error

<details><summary>Answer</summary>

**A.** It belongs to the parent.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `(saved)` on a `div` wrapping the child:

- A) A compile error
- B) Never fires
- C) Fires by bubbling
- D) Fires twice

<details><summary>Answer</summary>

**B.** Outputs do not bubble.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Where is it safe to read `input.required`?

- A) In a field initialiser
- B) In the decorator
- C) In `ngOnInit`, `computed`, the template
- D) In the constructor

<details><summary>Answer</summary>

**C.** It is not set earlier.
→ [Expert theory](expert.en.md)

</details>
