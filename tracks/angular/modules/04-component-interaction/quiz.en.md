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
updated: 2026-12-07
---

# Quiz: 04 · Component interaction

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How is an `input()` read?

- A) `value.value`
- B) By calling `value()`
- C) As a field `value`
- D) `value.get()`

<details><summary>Answer</summary>

**B.** It is a signal.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How does a child notify the parent?

- A) `viewChild`
- B) `ng-content`
- C) `output().emit()`
- D) By changing an input

<details><summary>Answer</summary>

**C.** An output.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `<ng-content select="[title]">` do?

- A) Looks for a `title` tag
- B) Sets the title
- C) Hides the attribute
- D) Takes elements with a `title` attribute

<details><summary>Answer</summary>

**D.** A CSS-like selector.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `<app-x disabled />` with `input(false, {transform: booleanAttribute})` gives:

- A) `true`
- B) `false`
- C) `''`
- D) An error

<details><summary>Answer</summary>

**A.** Attribute presence.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `[(stars)]="value"` works if the child has:

- A) `stars = signal(0)`
- B) `stars = model(0)`
- C) `stars = input(0)`
- D) `stars = output()`

<details><summary>Answer</summary>

**B.** `model` provides both halves.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The type of `viewChild('x')` without `required`:

- A) An array
- B) A promise
- C) A signal that may be `undefined`
- D) Always an element

<details><summary>Answer</summary>

**C.** The element may be absent.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A panel with `@if` around `ng-content` is closed. The heavy child:

- A) Is not created
- B) Is created on open
- C) Causes an error
- D) Is still created

<details><summary>Answer</summary>

**D.** It belongs to the parent.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `(saved)` on a `div` wrapping the child:

- A) Never fires
- B) Fires by bubbling
- C) Fires twice
- D) A compile error

<details><summary>Answer</summary>

**A.** Outputs do not bubble.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Where is it safe to read `input.required`?

- A) In the decorator
- B) In `ngOnInit`, `computed`, the template
- C) In the constructor
- D) In a field initialiser

<details><summary>Answer</summary>

**B.** It is not set earlier.
→ [Expert theory](expert.en.md)

</details>
