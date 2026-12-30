---
title: "Quiz: Cascade and selectors"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Cascade and selectors

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the specificity of `#cart .item a`?

- A) 0-0-3
- B) 1-1-1
- C) 1-2-0
- D) 0-3-0

<details><summary>Answer</summary>

**B.** One ID, one class, one element.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What colour is `<p class="a b">`?

```css
.a.b { color: green; }
.b { color: red; }
```

<details><summary>Answer</summary>

Green: 0-2-0 beats 0-1-0.

</details>

## 3. 🟢 Select the inherited properties

- [ ] A) `color`
- [ ] B) `border`
- [ ] C) `font-size`
- [ ] D) `padding`

<details><summary>Answer</summary>

**A, C.**

</details>

## 4. 🟢 Why does a button not take the `body` font?

<details><summary>Answer</summary>

It has a browser style; `font: inherit` is needed.

</details>

## 5. 🟡 What wins: `#x` in layer `components` or `.y` in the later `utilities`?

<details><summary>Answer</summary>

`.y`: the layer is compared before specificity.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 And if both declarations are `!important`?

<details><summary>Answer</summary>

The earlier layer wins, that is `components`.

</details>

## 7. 🟡 What colour is a paragraph inside a black `body`?

```css
:root { --gap: 8px; }
p { color: blue; }
p { color: var(--gap); }
```

<details><summary>Answer</summary>

Black: the value is invalid after substitution, the inherited one is taken.

</details>

## 8. 🟡 What is the specificity of `:where(#a, .b) span`?

<details><summary>Answer</summary>

0-0-1.

</details>

## 9. 🔴 A child has `font-size: 40px`, the parent `font-size: 20px; line-height: 1.5em`. The child's line height?

<details><summary>Answer</summary>

30px: the computed value is inherited.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does `.a, .b::nonexistent { … }` not apply even to `.a`?

<details><summary>Key points of a good answer</summary>

- an unknown selector invalidates the whole list;
- `:is()` forgives such arguments, a plain list does not.

</details>
