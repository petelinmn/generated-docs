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

## 1. 🟢 `this.title = 'x'` inside `setTimeout` in a zoneless app:

- A) It updates after a second
- B) The screen does not update
- C) It updates at once
- D) There is an error

<details><summary>Answer</summary>

**B.** No notification.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which of these notifies Angular?

- A) `list.push(x)`
- B) A manual `addEventListener`
- C) `count.set(1)` on a signal in the template
- D) `this.n++` in a promise

<details><summary>Answer</summary>

**C.** Signals are tracked.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The default component strategy in Angular 22:

- A) Eager
- B) Manual
- C) Always
- D) OnPush

<details><summary>Answer</summary>

**D.** Changed in this version.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `user().name = 'B'` where `user` feeds a child input. Result:

- A) The child is not updated
- B) It updates
- C) A compile error
- D) It is recreated

<details><summary>Answer</summary>

**A.** Same reference.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Only one of two siblings reads a signal. After `set` the template that runs:

- A) None
- B) Only the reader's
- C) Both
- D) The whole tree's

<details><summary>Answer</summary>

**B.** Readers are refreshed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Right after `items.set(...)` the number of `li` in the DOM:

- A) Zero
- B) Undefined
- C) The old one
- D) The new one

<details><summary>Answer</summary>

**C.** The DOM changes at the check.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why `markForCheck`?

- A) To redraw immediately
- B) To reset a cache
- C) To enable zone.js
- D) To report a plain field change

<details><summary>Answer</summary>

**D.** It marks; the check comes later.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A signal changes in a component after `cdr.detach()`:

- A) No update until a manual check
- B) It updates as usual
- C) An error
- D) The component is destroyed

<details><summary>Answer</summary>

**A.** The view is out of the tree.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A getter returns a new number each time in an `Eager` component. In dev mode:

- A) NG0950
- B) NG0100
- C) Endless rendering without an error
- D) Nothing

<details><summary>Answer</summary>

**B.** The second pass found a difference.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens to `NgZone.onStable` without zone.js?

- A) Throws
- B) Works as before
- C) It never emits
- D) Emits after each check

<details><summary>Answer</summary>

**C.** Use `afterNextRender`.
→ [Expert theory](expert.en.md)

</details>
