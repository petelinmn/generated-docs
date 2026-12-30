---
title: "Quiz: CSS architecture"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: CSS architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `card__title` mean?

- A) a modifier
- B) an element of the `card` block
- C) an identifier
- D) a layer

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which is stronger: the `utilities` layer or `base` declared earlier?

<details><summary>Answer</summary>

`utilities`.

</details>

## 3. 🟢 Why tokens?

<details><summary>Answer</summary>

One place for a value and the basis of themes.

</details>

## 4. 🟢 Who sets the spacing between cards?

<details><summary>Answer</summary>

The parent (`gap`).

</details>

## 5. 🟡 What changes the theme in the example?

<details><summary>Answer</summary>

Overriding `--color-accent` under `[data-theme="dark"]`.

</details>

## 6. 🟡 Select the correct statements

- [ ] A) CSS Modules is a browser feature.
- [ ] B) An unlayered rule beats layers.
- [ ] C) `@scope … to` can exclude a nested area.
- [ ] D) BEM requires IDs.

<details><summary>Answer</summary>

**B, C.**

</details>

## 7. 🟡 How to include a foreign library below your styles?

<details><summary>Answer</summary>

`@import ... layer(vendor)` and a layer order.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a component with `margin: 40px 0 0 20px`

<details><summary>Answer</summary>

It sets its own position and is poorly reusable.

</details>

## 9. 🔴 What about `!important` in a lower layer?

<details><summary>Answer</summary>

It beats both `!important` and normal declarations of higher ones.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to choose an approach for a project?

<details><summary>Key points of a good answer</summary>

- number of teams and lifetime;
- whether there is a build and a framework;
- whether isolation from foreign pages is needed.

</details>
