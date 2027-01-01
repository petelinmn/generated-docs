---
title: "Quiz: 02 · Reactivity"
lang: en
track: vue
kind: module
doc: quiz
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Reactivity

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The total of the cart depends on the products. How to keep it?

- A) a `ref` updated in every handler
- B) `computed`
- C) a `watch` that writes to a `ref`
- D) an ordinary variable

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `const open = ref(false); if (open) { … }`. What is wrong?

- A) everything is right
- B) the condition is always true: `open` is an object
- C) the condition is always false
- D) a compilation error

<details>
<summary>Answer</summary>


**B.** `open.value` is needed. → [Basics](basics.en.md)


</details>

## 3. 🟢 A `computed` is read five times in the template. How many times does the function run?

- A) five
- B) one
- C) never
- D) depends on the browser

<details>
<summary>Answer</summary>


**B.** The result is kept until the sources change. → [Basics](basics.en.md)


</details>

## 4. 🟢 The cart has to be saved in `localStorage`. With what?

- A) `computed`
- B) `watch`
- C) `reactive`
- D) `ref`

<details>
<summary>Answer</summary>


**B.** This is an action, not a value. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is excessive for a tax rate that does not change: a `ref` or an ordinary variable?

<details>
<summary>Answer</summary>


The `ref` is excessive: there is nothing to watch. → [Basics](basics.en.md)


</details>

## 6. 🟡 How to watch the field `filter.text` of a `reactive` object?

- A) `watch(filter.text, f)`
- B) `watch(() => filter.text, f)`
- C) `watch('filter.text', f)`
- D) impossible

<details>
<summary>Answer</summary>


**B.** A passes the current value. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `count.value++` was executed three times in a row. How many times is the page updated?

- A) three
- B) one
- C) zero before a click
- D) four

<details>
<summary>Answer</summary>


**B.** Changes are combined. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `const { text } = reactive({ text: 'tea' })`. What is `text`?

- A) a `ref`
- B) an ordinary string without a link to the object
- C) a proxy
- D) a `computed`

<details>
<summary>Answer</summary>


**B.** For a link there is `toRefs`. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A search shows results for an old word. What to fix?

<details>
<summary>Answer</summary>


The answers come out of order. Cancel the previous request in `onWatcherCleanup`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A table of 50,000 rows is replaced as a whole once a minute. What to choose?

- A) `reactive`
- B) `ref`
- C) `shallowRef`
- D) `watch` with `deep`

<details>
<summary>Answer</summary>


**C.** Deep tracking is not needed. → [Expert](expert.en.md)


</details>

## 11. 🔴 `computed(() => list.value.sort())`. What is the mistake?

<details>
<summary>Answer</summary>


`sort` changes the original array inside a computation. `toSorted` or a copy is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 A watcher is created inside `setTimeout`. What happens after the component is removed?

<details>
<summary>Answer</summary>


It goes on working: only those created synchronously in `setup` are bound to the component. It has to be stopped by hand. → [Expert](expert.en.md)


</details>
