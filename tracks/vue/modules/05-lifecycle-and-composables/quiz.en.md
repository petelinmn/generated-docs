---
title: "Quiz: 05 · Lifecycle and composables"
lang: en
track: vue
kind: module
doc: quiz
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Lifecycle and composables

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where can an element of the template be accessed first?

- A) at the start of `<script setup>`
- B) in `onMounted`
- C) in `onUnmounted`
- D) in `computed`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What has to be cleaned up by hand?

- A) a `@click` handler from the template
- B) `computed`
- C) `setInterval`
- D) a `watch` from `setup`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Two components called `useCounter()`. Do they share a counter?

- A) yes
- B) no, if the `ref` is created inside the function
- C) only in development
- D) depends on the name

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A function formats a price: `250` → `250 ₽`. What should it be?

- A) a composable
- B) an ordinary function
- C) a component
- D) a hook

<details>
<summary>Answer</summary>


**B.** There is no state. → [Basics](basics.en.md)


</details>

## 5. 🟢 `open.value = true; input.value.focus()` fails with an error. Why?

<details>
<summary>Answer</summary>


The field appears only after the page is updated. `await nextTick()` is needed before `focus`. → [Basics](basics.en.md)


</details>

## 6. 🟡 How does `useX(id.value)` differ from `useX(id)`?

- A) in nothing
- B) the first passes a snapshot of the value, the second a source that can be watched
- C) the second is slower
- D) the first is an error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A `ref` is declared in a module outside the function `useCart`. What does it give?

- A) a state for every component
- B) one state for the application
- C) an error
- D) saving in the browser

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The order of `mounted`:

- A) the parent, then the child
- B) the child, then the parent
- C) random
- D) at the same time

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why `readonly(items)` in the returned object?

<details>
<summary>Answer</summary>


So that the state changes only through the functions of the composable: changes are easier to trace. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `onMounted` is called after an `await` inside an ordinary function. What happens?

- A) it works later
- B) a warning, the hook is not registered
- C) it works twice
- D) a compilation error

<details>
<summary>Answer</summary>


**B.** The current instance is no longer known. → [Expert](expert.en.md)


</details>

## 11. 🔴 How to keep a failure of one block from breaking the page?

<details>
<summary>Answer</summary>


Wrap it in a component with `onErrorCaptured`, return `false` and show fallback content. → [Expert](expert.en.md)


</details>

## 12. 🔴 Which hooks are not called on a server?

<details>
<summary>Answer</summary>


`onMounted`, `onUpdated`, `onUnmounted` and their "before" pairs: there is no DOM there. This is why timers are started exactly in `onMounted`. → [Expert](expert.en.md)


</details>
