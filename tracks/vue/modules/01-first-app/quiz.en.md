---
title: "Quiz: 01 · The first application"
lang: en
track: vue
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The first application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A button changes `let count = 0`, and the page is not updated. Why?

- A) `render()` must be called
- B) Vue does not watch an ordinary variable
- C) `@click` works only with functions
- D) `scoped` is needed

<details>
<summary>Answer</summary>


**B.** A `ref` is needed. → [Basics](basics.en.md)


</details>

## 2. 🟢 How to bind the address of a picture to the variable `image`?

- A) `src="{{ image }}"`
- B) `src="image"`
- C) `:src="image"`
- D) `@src="image"`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What cannot be written inside `{{ }}`?

- A) `price * 2`
- B) `ok ? 'yes' : 'no'`
- C) `const x = 1`
- D) `name.trim()`

<details>
<summary>Answer</summary>


**C.** Only expressions are allowed. → [Basics](basics.en.md)


</details>

## 4. 🟢 Where is `count.value` written?

- A) everywhere
- B) only in the template
- C) only in `<script>`
- D) nowhere

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 5. 🟢 How does `price="250"` differ from `:price="250"`?

<details>
<summary>Answer</summary>


The first passes the string `"250"`, the second the result of the expression, the number 250. → [Basics](basics.en.md)


</details>

## 6. 🟡 `npm run dev` works although there is a type error in the code. Why?

- A) TypeScript is turned off
- B) Vite removes types without checking them
- C) type errors do not matter
- D) another browser is needed

<details>
<summary>Answer</summary>


**B.** The editor and `vue-tsc` check them. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which variable from `.env` gets into the code of the page?

- A) `API_KEY`
- B) `VITE_API_URL`
- C) both
- D) neither

<details>
<summary>Answer</summary>


**B.** This is why secrets must not be kept with this prefix. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `app.config.errorHandler` catch?

- A) only network errors
- B) errors from rendering, handlers, hooks and watchers of Vue
- C) build errors
- D) errors on the server

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When is Vue without a build appropriate?

<details>
<summary>Answer</summary>


When a part of a ready page has to be brought to life without Node.js. For an application Vite is better: components, types, a smaller size. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How many times are the code of `<script setup>` and the render function executed?

- A) both once
- B) the code once per instance, the rendering at every update
- C) both at every update
- D) the code at every update

<details>
<summary>Answer</summary>


**B.** In React the whole body of a component runs at every update, in Vue it does not. → [Expert](expert.en.md)


</details>

## 11. 🔴 A parent with `scoped` wants to change `p` inside a child component. How?

<details>
<summary>Answer</summary>


`.card :deep(p) { … }`. It is better to give the child component a parameter or a CSS variable. → [Expert](expert.en.md)


</details>

## 12. 🔴 `createApp({ template: '<p>Hi</p>' })` in a Vite project gives an empty page. Why?

<details>
<summary>Answer</summary>


The build without the template compiler is connected. A `.vue` file or an alias to `vue/dist/vue.esm-bundler.js` is needed. → [Expert](expert.en.md)


</details>
