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

## 1. 🟢 `p { color: red }` in a component colors:

- A) Nothing
- B) Only `p` in its template
- C) Every `p` on the page
- D) `p` in it and in child components

<details><summary>Answer</summary>

**B.** `Emulated` by default.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `[class.active]="false"`:

- A) An error
- B) The element is hidden
- C) The class is absent
- D) A class `false` appears

<details><summary>Answer</summary>

**C.** The binding toggles it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to style the component element from its own styles?

- A) `:root`
- B) `:self`
- C) `::part`
- D) `:host`

<details><summary>Answer</summary>

**D.** The Angular and Shadow DOM selector.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `::ng-deep em { color: blue }`:

- A) Applies to every `em` on the page
- B) Only to its own
- C) Only to children
- D) Is ignored

<details><summary>Answer</summary>

**A.** No attribute is added.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `style="color: red" [style.color]="undefined"` gives:

- A) An error
- B) Red
- C) No color
- D) Black

<details><summary>Answer</summary>

**B.** `undefined` yields.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `[style]="{color:'green'}" [style.color]="'blue'"`:

- A) black
- B) Depends on attribute order
- C) blue
- D) green

<details><summary>Answer</summary>

**C.** The specific binding wins.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which is NOT true of `ShadowDom` compared with `Emulated`?

- A) It creates a shadow root
- B) It isolates its styles
- C) It renders markup inside the root
- D) It leaves events and `slot` behaviour unchanged

<details><summary>Answer</summary>

**D.** That behaviour does change.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A `animate.leave` handler never calls `animationComplete`. What happens?

- A) The element is removed on timeout
- B) It stays forever
- C) An error
- D) It is removed at once

<details><summary>Answer</summary>

**A.** `MAX_ANIMATION_TIMEOUT`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `animate.enter` classes do not appear in a test. The first reason:

- A) `ShadowDom` is required
- B) `TestBed` disables animations
- C) `@angular/animations` is required
- D) zone.js is required

<details><summary>Answer</summary>

**B.** Set `animationsEnabled`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `@angular/animations` in Angular 22:

- A) Part of the core
- B) Required for CSS transitions
- C) A deprecated package
- D) The only way to animate

<details><summary>Answer</summary>

**C.** Replaced by `animate.enter` and `animate.leave`.
→ [Expert theory](expert.en.md)

</details>
