---
title: "Quiz: Web components"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Web components

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which name is allowed?

- A) `card`
- B) `tea-card`
- C) `TeaCard`
- D) `tea_card`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Does `document.querySelector` find an element inside a shadow root?

<details><summary>Answer</summary>

No.

</details>

## 3. 🟢 Why a slot?

<details><summary>Answer</summary>

To accept the user's content.

</details>

## 4. 🟢 How to pass a colour inside?

<details><summary>Answer</summary>

With a CSS variable.

</details>

## 5. 🟡 What colour is a paragraph inside under an outer `p { color: red }`?

<details><summary>Answer</summary>

The one inherited from the host, not red.

</details>

## 6. 🟡 When is `attributeChangedCallback` called?

<details><summary>Answer</summary>

For attributes in `observedAttributes`, including initial ones.

</details>

## 7. 🟡 What does a `document` handler see as `target`?

<details><summary>Answer</summary>

The `tea-card` host.

</details>

## 8. 🟡 Find the mistake: a custom event `{ bubbles: true }` is not heard outside

<details><summary>Answer</summary>

`composed: true` is needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens to a property set before registration?

<details><summary>Answer</summary>

The own property shadows the class setter.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A design system for three stacks: web components?

<details><summary>Key points of a good answer</summary>

- plus: one code for all;
- minuses: forms, SSR, theming, accessibility across boundaries;
- check with a prototype.

</details>
