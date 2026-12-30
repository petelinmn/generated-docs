---
title: "Quiz: HTML semantics"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: HTML semantics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What should "Add to cart" be?

- A) a `div` with `onclick`
- B) `a href="#"`
- C) `button type="button"`
- D) `span role="link"`

<details><summary>Answer</summary>

**C.** A button gets focus and keyboard support without a script.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many visible `main` elements should a page have?

<details><summary>Answer</summary>

One.

</details>

## 3. 🟢 What are heading levels for?

<details><summary>Answer</summary>

The page outline and navigation by it.

</details>

## 4. 🟢 What goes into `alt` of a decorative image?

<details><summary>Answer</summary>

An empty string: `alt=""`.

</details>

## 5. 🟡 What is in `returnValue` if a modal dialog is closed with Esc (no button closed it before)?

<details><summary>Answer</summary>

An empty string.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Where does focus return after a dialog closes?

<details><summary>Answer</summary>

To the element that opened it.

</details>

## 7. 🟡 Select what is true about popover

- [ ] A) Opened by a button with `popovertarget` without a script.
- [ ] B) Blocks the rest of the page.
- [ ] C) Closes on Esc.
- [ ] D) Requires `showModal()`.

<details><summary>Answer</summary>

**A, C.**

</details>

## 8. 🟡 Find the mistake

```html
<form><button id="filter">Show filters</button></form>
```

<details><summary>Answer</summary>

No `type="button"`: a click submits the form.

</details>

## 9. 🔴 What DOM does `<p>a<div>b</div></p>` give?

<details><summary>Answer</summary>

`<p>a</p><div>b</div><p></p>`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 When does a `section` become a `region` landmark?

<details><summary>Key points of a good answer</summary>

- it has an accessible name;
- for example `aria-label` or `aria-labelledby`.

</details>
