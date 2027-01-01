---
title: "Quiz: 10 · TypeScript"
lang: en
track: vue
kind: module
doc: quiz
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · TypeScript

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What finds the error `price="5"` of a numeric prop?

- A) Vite
- B) `vue-tsc`
- C) the browser
- D) nobody

<details>
<summary>Answer</summary>


**B.** Vue also warns in the console during development, but only when the page is opened. → [Basics](basics.en.md)


</details>

## 2. 🟢 How to describe an event `buy` with a product number?

- A) `defineEmits(['buy: number'])`
- B) `defineEmits<{ buy: [id: number] }>()`
- C) `defineProps<{ buy: number }>()`
- D) `emit<number>('buy')`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Where is an explicit type needed?

- A) `ref(0)`
- B) `ref('tea')`
- C) `ref([])`
- D) `computed(() => 5)`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is there a question mark in `input.value?.focus()`?

- A) it is faster
- B) before the element appears there is `null`
- C) `focus` is asynchronous
- D) a requirement of Vite

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Does the page open in development mode with a type error?

<details>
<summary>Answer</summary>


Yes: the bundler removes types without checking. → [Basics](basics.en.md)


</details>

## 6. 🟡 A table has to know the type of its rows. What to use?

- A) `any[]`
- B) `generic="Row"` on `<script setup>`
- C) a separate component for every type
- D) `unknown[]`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A link requires `href`, a button must not have it. How to express this?

- A) both fields are optional
- B) a discriminated union
- C) two `defineProps`
- D) a comment

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `const data = (await response.json()) as Product`. What is guaranteed?

- A) the fields are checked
- B) nothing: it is an assertion of the developer
- C) extra fields are removed
- D) there is an exception on a mismatch

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is the type of a composable parameter accepting a string, a `ref` or a function?

<details>
<summary>Answer</summary>


`MaybeRefOrGetter<string>`; it is read through `toValue`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `defineProps<{ kind: 'new' | 'sale' }>()`. Does Vue check the value `'old'` at run time?

- A) yes, it throws an error
- B) no: only `String` is left
- C) yes, it warns
- D) only in the production build

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `open?: boolean` was not passed. What does `open` equal?

<details>
<summary>Answer</summary>


`false`: Vue casts boolean props itself. → [Expert](expert.en.md)


</details>

## 12. 🔴 How to get the type of the exposed methods of a generic component?

<details>
<summary>Answer</summary>


`ComponentExposed<typeof C>`: `InstanceType` does not work with generic ones. → [Expert](expert.en.md)


</details>
