---
title: "Quiz: 04 · Components"
lang: en
track: vue
kind: module
doc: quiz
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Components

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How should a card report a purchase?

- A) change `props.stock`
- B) send the event `buy`
- C) find the cart through `document`
- D) change a global variable

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `<PriceTag amount="250" />` with `amount: number`. What arrives?

- A) the number 250
- B) the string `"250"`
- C) `undefined`
- D) an error on the page

<details>
<summary>Answer</summary>


**B.** `:amount` is needed. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where does `<p>Hi</p>` inside `<BasePanel>…</BasePanel>` go?

- A) before the panel
- B) to the place of `<slot />`
- C) to `props.children`
- D) nowhere

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `defineModel` do?

- A) describes a database table
- B) links a value to the `v-model` of the parent
- C) creates global state
- D) validates a form

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A "Buy" button occurs once and takes five lines. Should it be extracted?

<details>
<summary>Answer</summary>


Not necessarily: there is neither repetition nor independent logic. → [Basics](basics.en.md)


</details>

## 6. 🟡 The boolean parameter `large` is not passed. What is its value?

- A) `undefined`
- B) `null`
- C) `false`
- D) `true`

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `maxlength` got to the `label` but the field needs it. What to do?

- A) declare `maxlength` in `data`
- B) `inheritAttrs: false` and `v-bind="$attrs"` on the field
- C) `v-html`
- D) `defineExpose`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A table must let the page draw cells in its own way. With what?

- A) an HTML string in props
- B) a slot that receives a data row
- C) `watch`
- D) an event

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why is `props.user.name = 'Ann'` dangerous if there is no warning?

<details>
<summary>Answer</summary>


The object of the parent is changed bypassing the owner: the source of the change is hard to find. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `const count = ref(props.initial)`; `initial` has changed. What about `count`?

- A) it changes
- B) it stays the same
- C) it becomes `undefined`
- D) an error

<details>
<summary>Answer</summary>


**B.** The value was copied once. → [Expert](expert.en.md)


</details>

## 11. 🔴 The parent calls `child.value.load()` but there is no such method. Why?

<details>
<summary>Answer</summary>


`<script setup>` is closed; the method has to be listed in `defineExpose`. → [Expert](expert.en.md)


</details>

## 12. 🔴 Tabs lose the input on switching. Which built-in component helps?

<details>
<summary>Answer</summary>


`<KeepAlive>`: it keeps the instances of hidden tabs. → [Expert](expert.en.md)


</details>
