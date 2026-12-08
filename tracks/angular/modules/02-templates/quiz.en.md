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
updated: 2026-12-08
---

# Quiz: 02 · Templates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does `[disabled]="x"` differ from `disabled="x"`?

- A) It adds a handler
- B) It evaluates the expression `x`
- C) No difference
- D) It sets a string attribute

<details><summary>Answer</summary>

**B.** Brackets mean binding.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `{{ null }}` print?

- A) `undefined`
- B) An error
- C) An empty string
- D) `null`

<details><summary>Answer</summary>

**C.** Nullish values print nothing.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 An `@for` without `track`:

- A) Tracks by index
- B) Tracks by reference
- C) Re-renders everything
- D) Does not compile

<details><summary>Answer</summary>

**D.** It is mandatory.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The current item's position:

- A) `$index`
- B) `$i`
- C) `index()`
- D) `$position`

<details><summary>Answer</summary>

**A.** A contextual variable.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A list is reordered and edited. The `track` key:

- A) A random number
- B) A unique `id`
- C) `$index`
- D) `$count`

<details><summary>Answer</summary>

**B.** A stable identity.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `@let x = 1;` and `(click)="x = 2"`:

- A) It changes in the block only
- B) A runtime error
- C) A compile error
- D) The value changes

<details><summary>Answer</summary>

**C.** `@let` cannot be reassigned.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `#box` on a component gives:

- A) The DOM element
- B) A string
- C) `TemplateRef`
- D) The component instance

<details><summary>Answer</summary>

**D.** For a component, the instance.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What is allowed in interpolation?

- A) `items.filter((i) => i > 0)`
- B) `new Date()`
- C) `a = b`
- D) `1 | 2` as bitwise OR

<details><summary>Answer</summary>

**A.** Expression arrows are allowed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `user.address?.city` give without an address in v22?

- A) An error
- B) `undefined`
- C) `null`
- D) An empty string value

<details><summary>Answer</summary>

**B.** As in JavaScript; it renders empty.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `[class]="list"`, then `list.push('x')`:

- A) An error
- B) All classes vanish
- C) The DOM does not update
- D) The class is added

<details><summary>Answer</summary>

**C.** Reference comparison.
→ [Expert theory](expert.en.md)

</details>
