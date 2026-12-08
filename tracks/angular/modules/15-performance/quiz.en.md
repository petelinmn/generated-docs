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

## 1. 🟢 `maximumError` in budgets:

- A) Enables lazy loading
- B) Stops the build
- C) Only logs
- D) Compresses the bundle

<details><summary>Answer</summary>

**B.** The warning is another field.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The `@defer` trigger when none is given:

- A) `on immediate`
- B) `on interaction`
- C) `on idle`
- D) `on viewport`

<details><summary>Answer</summary>

**C.** When the browser is idle.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `when ready()` turns `false` after showing. What happens?

- A) The placeholder returns
- B) The block disappears
- C) An error
- D) The content stays

<details><summary>Answer</summary>

**D.** The trigger is one-way.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 A list is reloaded with new objects and the same ids. Which `track` keeps the DOM?

- A) `track u.id`
- B) `track u`
- C) `track Math.random()`
- D) None

<details><summary>Answer</summary>

**A.** The key did not change.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A method with heavy work in a template:

- A) Does not compile
- B) Runs on every check
- C) Runs once
- D) Is cached by Angular

<details><summary>Answer</summary>

**B.** Use `computed`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is a component still in the bundle although it is inside `@defer`?

- A) The block has a placeholder
- B) OnPush is on
- C) It is also used outside `@defer` in the same file
- D) It is standalone

<details><summary>Answer</summary>

**C.** A direct reference makes the import static.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `priority` of `NgOptimizedImage` belongs on:

- A) Every image
- B) Images at the very bottom
- C) Icons only
- D) The main large image on screen

<details><summary>Answer</summary>

**D.** That is the LCP element.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `ng.enableProfiling()` is for:

- A) Seeing an Angular track in the Performance panel
- B) Speeding up the app
- C) Shrinking the bundle
- D) Disabling change detection

<details><summary>Answer</summary>

**A.** A measuring tool.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The cost of `PreloadAllModules`:

- A) Nothing
- B) Traffic for code that may never be needed
- C) A bigger initial bundle
- D) A slower first paint due to synchronous loading

<details><summary>Answer</summary>

**B.** Loading happens after navigation.
→ [Expert theory](expert.en.md)

</details>
