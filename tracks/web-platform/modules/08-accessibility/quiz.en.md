---
title: "Quiz: Accessibility"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Accessibility

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a screen reader announce for a button with only an `aria-hidden` icon?

- A) the file name
- B) only the role "button"
- C) nothing
- D) the page `title`

<details><summary>Answer</summary>

**B.** There is no name.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What sets the `Tab` order?

<details><summary>Answer</summary>

The DOM order (and `tabindex`).

</details>

## 3. 🟢 Is a 2.85 : 1 contrast enough for normal text?

<details><summary>Answer</summary>

No, 4.5 : 1 is needed.

</details>

## 4. 🟢 Select the correct statements

- [ ] A) `div role="button"` gets focus by itself.
- [ ] B) A `disabled` button is excluded from the order.
- [ ] C) `aria-hidden` removes an element from the `Tab` order.
- [ ] D) `inert` removes a subtree from the order.

<details><summary>Answer</summary>

**B, D.**

</details>

## 5. 🟡 What is the name of `<a href="#x" aria-label="Green tea details">More</a>`?

<details><summary>Answer</summary>

"Green tea details".

</details>

## 6. 🟡 How to announce "added to cart" without moving focus?

<details><summary>Answer</summary>

A `role="status"` live region that exists beforehand.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is there a `:focus-visible` outline after clicking a button?

<details><summary>Answer</summary>

No; a text field has one.

</details>

## 8. 🟡 Find the mistake: `<button style="order:-1">` to "put the button first"

<details><summary>Answer</summary>

Only the look changes; the order follows the DOM.

</details>

## 9. 🔴 Which is stronger: `aria-label` or `aria-labelledby`?

<details><summary>Answer</summary>

`aria-labelledby`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How should the keyboard work for tabs?

<details><summary>Key points of a good answer</summary>

- one entry with `Tab`;
- arrows inside the group, roving tabindex;
- `aria-selected` on the active one.

</details>
