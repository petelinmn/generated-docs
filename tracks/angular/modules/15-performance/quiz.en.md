---
title: "Quiz: 15 · Performance"
lang: en
track: angular
kind: module
doc: quiz
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# Quiz: 15 · Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to move a page out of the initial bundle?

- A) `track $index`
- B) `loadComponent` in the route
- C) `component` in the route
- D) `ChangeDetectionStrategy.Eager`

<details><summary>Answer</summary>

**B.** A dynamic import creates a chunk.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `maximumError` in budgets:

- A) Compresses the bundle
- B) Enables lazy loading
- C) Stops the build
- D) Only logs

<details><summary>Answer</summary>

**C.** The warning is another field.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The `@defer` trigger when none is given:

- A) `on viewport`
- B) `on immediate`
- C) `on interaction`
- D) `on idle`

<details><summary>Answer</summary>

**D.** When the browser is idle.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `when ready()` turns `false` after showing. What happens?

- A) The content stays
- B) The placeholder returns
- C) The block disappears
- D) An error

<details><summary>Answer</summary>

**A.** The trigger is one-way.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A list is reloaded with new objects and the same ids. Which `track` keeps the DOM?

- A) None
- B) `track u.id`
- C) `track u`
- D) `track Math.random()`

<details><summary>Answer</summary>

**B.** The key did not change.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A method with heavy work in a template:

- A) Is cached by Angular
- B) Does not compile
- C) Runs on every check
- D) Runs once

<details><summary>Answer</summary>

**C.** Use `computed`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is a component still in the bundle although it is inside `@defer`?

- A) It is standalone
- B) The block has a placeholder
- C) OnPush is on
- D) It is also used outside `@defer` in the same file

<details><summary>Answer</summary>

**D.** A direct reference makes the import static.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `priority` of `NgOptimizedImage` belongs on:

- A) The main large image on screen
- B) Every image
- C) Images at the very bottom
- D) Icons only

<details><summary>Answer</summary>

**A.** That is the LCP element.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `ng.enableProfiling()` is for:

- A) Disabling change detection
- B) Seeing an Angular track in the Performance panel
- C) Speeding up the app
- D) Shrinking the bundle

<details><summary>Answer</summary>

**B.** A measuring tool.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The cost of `PreloadAllModules`:

- A) A slower first paint due to synchronous loading
- B) Nothing
- C) Traffic for code that may never be needed
- D) A bigger initial bundle

<details><summary>Answer</summary>

**C.** Loading happens after navigation.
→ [Expert theory](expert.en.md)

</details>
