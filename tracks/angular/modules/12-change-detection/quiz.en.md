---
title: "Quiz: 12 · Change detection"
lang: en
track: angular
kind: module
doc: quiz
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 12 · Change detection

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these notifies Angular?

- A) A manual `addEventListener`
- B) `count.set(1)` on a signal in the template
- C) `this.n++` in a promise
- D) `list.push(x)`

<details><summary>Answer</summary>

**B.** Signals are tracked.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The default component strategy in Angular 22:

- A) Manual
- B) Always
- C) OnPush
- D) Eager

<details><summary>Answer</summary>

**C.** Changed in this version.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `user().name = 'B'` where `user` feeds a child input. Result:

- A) It updates
- B) A compile error
- C) It is recreated
- D) The child is not updated

<details><summary>Answer</summary>

**D.** Same reference.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Only one of two siblings reads a signal. After `set` the template that runs:

- A) Only the reader's
- B) Both
- C) The whole tree's
- D) None

<details><summary>Answer</summary>

**A.** Readers are refreshed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Right after `items.set(...)` the number of `li` in the DOM:

- A) Undefined
- B) The old one
- C) The new one
- D) Zero

<details><summary>Answer</summary>

**B.** The DOM changes at the check.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why `markForCheck`?

- A) To reset a cache
- B) To enable zone.js
- C) To report a plain field change
- D) To redraw immediately

<details><summary>Answer</summary>

**C.** It marks; the check comes later.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A signal changes in a component after `cdr.detach()`:

- A) It updates as usual
- B) An error
- C) The component is destroyed
- D) No update until a manual check

<details><summary>Answer</summary>

**D.** The view is out of the tree.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 A getter returns a new number each time in an `Eager` component. In dev mode:

- A) NG0100
- B) Endless rendering without an error
- C) Nothing
- D) NG0950

<details><summary>Answer</summary>

**A.** The second pass found a difference.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What happens to `NgZone.onStable` without zone.js?

- A) Works as before
- B) It never emits
- C) Emits after each check
- D) Throws

<details><summary>Answer</summary>

**B.** Use `afterNextRender`.
→ [Expert theory](expert.en.md)

</details>
