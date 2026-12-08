---
title: "Quiz: 14 · Styling and animations"
lang: en
track: angular
kind: module
doc: quiz
slug: 14-styling-and-animations
part: 2
tags: [angular, styling, view-encapsulation, animations]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 14 · Styling and animations

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `[class.active]="false"`:

- A) The element is hidden
- B) The class is absent
- C) A class `false` appears
- D) An error

<details><summary>Answer</summary>

**B.** The binding toggles it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to style the component element from its own styles?

- A) `:self`
- B) `::part`
- C) `:host`
- D) `:root`

<details><summary>Answer</summary>

**C.** The Angular and Shadow DOM selector.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `::ng-deep em { color: blue }`:

- A) Only to its own
- B) Only to children
- C) Is ignored
- D) Applies to every `em` on the page

<details><summary>Answer</summary>

**D.** No attribute is added.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `style="color: red" [style.color]="undefined"` gives:

- A) Red
- B) No color
- C) Black
- D) An error

<details><summary>Answer</summary>

**A.** `undefined` yields.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `[style]="{color:'green'}" [style.color]="'blue'"`:

- A) Depends on attribute order
- B) blue
- C) green
- D) black

<details><summary>Answer</summary>

**B.** The specific binding wins.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which is NOT true of `ShadowDom` compared with `Emulated`?

- A) It isolates its styles
- B) It renders markup inside the root
- C) It leaves events and `slot` behaviour unchanged
- D) It creates a shadow root

<details><summary>Answer</summary>

**C.** That behaviour does change.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A `animate.leave` handler never calls `animationComplete`. What happens?

- A) It stays forever
- B) An error
- C) It is removed at once
- D) The element is removed on timeout

<details><summary>Answer</summary>

**D.** `MAX_ANIMATION_TIMEOUT`.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `animate.enter` classes do not appear in a test. The first reason:

- A) `TestBed` disables animations
- B) `@angular/animations` is required
- C) zone.js is required
- D) `ShadowDom` is required

<details><summary>Answer</summary>

**A.** Set `animationsEnabled`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `@angular/animations` in Angular 22:

- A) Required for CSS transitions
- B) A deprecated package
- C) The only way to animate
- D) Part of the core

<details><summary>Answer</summary>

**B.** Replaced by `animate.enter` and `animate.leave`.
→ [Expert theory](expert.en.md)

</details>
