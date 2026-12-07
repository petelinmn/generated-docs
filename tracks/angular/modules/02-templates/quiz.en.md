---
title: "Quiz: 02 · Templates"
lang: en
track: angular
kind: module
doc: quiz
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 02 · Templates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `{{ null }}` print?

- A) An error
- B) An empty string
- C) `null`
- D) `undefined`

<details><summary>Answer</summary>

**B.** Nullish values print nothing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 An `@for` without `track`:

- A) Tracks by reference
- B) Re-renders everything
- C) Does not compile
- D) Tracks by index

<details><summary>Answer</summary>

**C.** It is mandatory.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The current item's position:

- A) `$i`
- B) `index()`
- C) `$position`
- D) `$index`

<details><summary>Answer</summary>

**D.** A contextual variable.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A list is reordered and edited. The `track` key:

- A) A unique `id`
- B) `$index`
- C) `$count`
- D) A random number

<details><summary>Answer</summary>

**A.** A stable identity.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `@let x = 1;` and `(click)="x = 2"`:

- A) A runtime error
- B) A compile error
- C) The value changes
- D) It changes in the block only

<details><summary>Answer</summary>

**B.** `@let` cannot be reassigned.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `#box` on a component gives:

- A) A string
- B) `TemplateRef`
- C) The component instance
- D) The DOM element

<details><summary>Answer</summary>

**C.** For a component, the instance.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 What is allowed in interpolation?

- A) `new Date()`
- B) `a = b`
- C) `1 | 2` as bitwise OR
- D) `items.filter((i) => i > 0)`

<details><summary>Answer</summary>

**D.** Expression arrows are allowed.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `user.address?.city` give without an address in v22?

- A) `undefined`
- B) `null`
- C) An empty string value
- D) An error

<details><summary>Answer</summary>

**A.** As in JavaScript; it renders empty.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `[class]="list"`, then `list.push('x')`:

- A) All classes vanish
- B) The DOM does not update
- C) The class is added
- D) An error

<details><summary>Answer</summary>

**B.** Reference comparison.
→ [Expert theory](expert.en.md)

</details>
