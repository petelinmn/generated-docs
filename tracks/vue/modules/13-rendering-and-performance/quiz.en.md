---
title: "Quiz: 13 · Rendering and performance"
lang: en
track: vue
kind: module
doc: quiz
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Quiz: 13 · Rendering and performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a template turn into during the build?

- A) HTML
- B) a function returning a description
- C) a string
- D) CSS

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The data read only in a child component changed. What runs again?

- A) the whole tree
- B) this child component
- C) the parent and all its children
- D) the page is reloaded

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why must speed not be measured with `npm run dev`?

- A) there is no data
- B) the development mode contains checks and is not bundled
- C) it is faster
- D) it may be

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What to start speeding up with?

- A) `v-memo`
- B) a measurement
- C) rewriting to `h()`
- D) removing components

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Where to compute a sorted list?

<details>
<summary>Answer</summary>


In `computed`: in a template it would be sorted on every update of the component. → [Basics](basics.en.md)


</details>

## 6. 🟡 `selectedId` is passed to each of 500 rows. Another one was selected. How many rows are updated?

- A) 1
- B) 2
- C) 500
- D) 0

<details>
<summary>Answer</summary>


**C.** Pass `:selected="id === selectedId"`, and two are updated. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is dangerous in `v-memo`?

- A) nothing
- B) a forgotten dependency leaves an outdated row
- C) it does not work in lists
- D) it removes the `key`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What to load lazily?

- A) the header of the site
- B) an editor that is opened rarely
- C) the home page
- D) everything

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A list of 10,000 rows scrolls jerkily. Two solutions?

<details>
<summary>Answer</summary>


A virtual list or splitting into pages. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The list `a b c d` became `d a b c`. How many elements does Vue move with keys?

- A) four
- B) three
- C) one
- D) zero

<details>
<summary>Answer</summary>


**C.** `a b c` keep their order. → [Expert](expert.en.md)


</details>

## 11. 🔴 What does `1 /* TEXT */` mean in a compiled template?

<details>
<summary>Answer</summary>


When comparing the node it is enough to check the text; the attributes and children are constant. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is a hand-written `h()` function usually slower than a template?

<details>
<summary>Answer</summary>


There are no compiler hints: nodes are compared as a whole, constants are created anew. → [Expert](expert.en.md)


</details>
