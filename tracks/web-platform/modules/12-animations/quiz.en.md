---
title: "Quiz: Animations and transitions"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Animations and transitions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What makes a transition work?

- A) `@keyframes`
- B) a change of a property value
- C) `setTimeout`
- D) `position: absolute`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What to move a panel with?

<details><summary>Answer</summary>

`transform`.

</details>

## 3. 🟢 What does `alternate` mean?

<details><summary>Answer</summary>

Even iterations go backwards.

</details>

## 4. 🟢 What is `prefers-reduced-motion` for?

<details><summary>Answer</summary>

To remove or soften motion at the user's wish.

</details>

## 5. 🟡 The width at the middle of a linear transition 100 → 300?

<details><summary>Answer</summary>

200.

</details>

## 6. 🟡 What does `getAnimations()` return during a transition?

<details><summary>Answer</summary>

A `CSSTransition` object.

</details>

## 7. 🟡 Find the mistake: `el.style.display='none'; el.style.display='';` "to restart an animation"

<details><summary>Answer</summary>

Without computing style between the lines the browser sees no change.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why `@starting-style`?

<details><summary>Answer</summary>

A starting state for an appearing element.

</details>

## 9. 🔴 What happens to the `finished` promise after `cancel()`?

<details><summary>Answer</summary>

It is rejected.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does an animation on `requestAnimationFrame` freeze under a heavy script while CSS `transform` does not?

<details><summary>Key points of a good answer</summary>

- the first runs on the main thread;
- the second may run on the compositor.

</details>
