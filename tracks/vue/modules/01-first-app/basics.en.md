---
title: "01 · The first application: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · The first application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** functions, objects and [JavaScript modules](../../../javascript/modules/09-modules/overview.en.md), the basics of HTML · **Time:** ~1 h

## What this module is about

A customer clicks "Add to cart", and the number in the header, the total and the text on the button must change together. Without a framework every place on the page is found and edited by hand, and one day one of them is forgotten. Vue takes this work over. After the module the reader can:

- create a project and run it;
- write a component: data, markup, styles;
- show a value and handle a click.

## The model: a form with windows

A **template** is a form in which windows are left: "In the cart: ▢". The **data** lies next to it. Vue writes the data into the windows and watches it: the number has changed, and the window is updated. The code changes only the data and never touches the page directly.

```mermaid
flowchart LR
  D["data<br/>count = 1"] -->|Vue writes in| P["the page<br/>In the cart: 1"]
  P -->|a click| F["the function add"]
  F -->|changes| D
```

A **component** is a form together with its data and appearance. A page is assembled from components as from parts.

## Creating a project

Node.js 22.18+ or 24.12+ is needed.

```bash
npm create vue@latest shop -- --ts   # the project with TypeScript in the shop folder
cd shop
npm install                          # download the libraries
npm run dev                          # start: http://localhost:5173
```

Without flags the command asks which features to add. Three files inside matter:

| File | Role |
|---|---|
| `index.html` | a page with an empty `<div id="app">` |
| `src/main.ts` | creates the application and puts it into this block |
| `src/App.vue` | the main component |

The development server watches the files: after saving, the page updates itself. The examples of the track are the contents of `src/App.vue`: it is replaced as a whole.

## The first component

```vue
<script setup lang="ts">
const shop = 'Tea & Cups'
const product = { name: 'Green tea', price: 250 }
const today = new Date(2027, 0, 15)
</script>

<template>
  <h1>{{ shop }}</h1>
  <p>{{ product.name }} costs {{ product.price }}</p>
  <p>Two packs: {{ product.price * 2 }}</p>
  <p>{{ product.name.toUpperCase() }}, {{ today.getFullYear() }}</p>
</template>
```

```text
Tea & Cups
Green tea costs 250
Two packs: 500
GREEN TEA, 2027
```

The text of the page is shown under the example. The file has two parts:

- `<script setup>` is ordinary JavaScript or TypeScript code. All top-level variables are visible in the template.
- `<template>` is HTML with `{{ }}` windows. Any expression goes inside: a multiplication, a method call. An `if` statement or a variable declaration cannot be put there.

The `&` sign in the name is shown as is: Vue escapes text, so a string from the data does not turn into markup.

## A click and the state

```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(0)

function add() {
  count.value++
}
</script>

<template>
  <h1>Green tea</h1>
  <p>In the cart: {{ count }}</p>
  <button @click="add">Add</button>
  <button @click="count = 0">Clear</button>
</template>

<style scoped>
h1 {
  color: seagreen;
}
</style>
```

```text
Green tea
In the cart: 0
(Add) (Clear)
> click Add
> click Add
Green tea
In the cart: 2
(Add) (Clear)
> click Clear
Green tea
In the cart: 0
(Add) (Clear)
```

The lines with `>` are actions of the user, the parentheses are buttons.

- `ref(0)` creates a **reactive** variable: Vue watches it.
- In the code the value lies in `count.value`, in the template `.value` is not written.
- `@click="add"` calls the function on a click; a short action can be written in place: `count = 0`.
- The buttons change only `count`, the line "In the cart" updates itself.
- `<style scoped>` acts only on this component: other `h1` headings do not turn green.

What happens without `ref`:

```vue
<script setup lang="ts">
let count = 0

function add() {
  count++
  console.log('count is', count)
}
</script>

<template>
  <p>In the cart: {{ count }}</p>
  <button @click="add">Add</button>
</template>
```

```text
In the cart: 0
(Add)
> click Add
count is 1
In the cart: 0
(Add)
```

The variable changed, as the console shows, and the page did not: nobody watches an ordinary variable. Why this is so is the subject of [module 02](../02-reactivity/overview.en.md).

## Attributes

Curly braces work only in text. To bind an attribute, a colon is put before it:

```vue
<script setup lang="ts">
const image = '/tea.png'
const name = 'Green tea'
const soldOut = true
</script>

<template>
  <img :src="image" :alt="name">
  <button :disabled="soldOut">Buy {{ name }}</button>
</template>
```

```text
<img src="/tea.png" alt="Green tea"><button disabled="">Buy Green tea</button>
```

This is the HTML of the page. `:disabled="true"` turned into an attribute, with `false` it disappears. Without the colon `src="image"` would be just the string "image".

## A component of components

`src/components/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number }>()
</script>

<template>
  <section>
    <h2>{{ name }}</h2>
    <p>{{ price }}</p>
  </section>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import ProductCard from './components/ProductCard.vue'
</script>

<template>
  <h1>Shop</h1>
  <ProductCard name="Green tea" :price="250" />
  <ProductCard name="Cup" :price="90" />
</template>
```

```text
Shop
Green tea
250
Cup
90
```

The card is described once and used twice. The data comes from outside through **props**, the parameters of a component. `:price` has a colon: it is a number, not a string. The details are in [module 04](../04-components/overview.en.md).

## When to use it

**Suitable:** applications with much related state: a cart, filters, forms, an account.

**Not suitable, take something else:**

- a page of text without interaction → plain HTML or a site generator;
- one drop-down list on a ready site → a few lines of JavaScript;
- search engines and a fast first screen matter → Nuxt.

| | Vue | [React](../../../react/overview.en.md) | [Angular](../../../angular/overview.en.md) |
|---|---|---|---|
| Markup | an HTML template | JSX inside JavaScript | an HTML template |
| Updating data | change the value | call a `set…` function | signals |
| Routes, shared state | official libraries | chosen by you | built in |
| Entry threshold | low | medium | high |

## Try it yourself

<details>
<summary>Write `{{ if (count) 'yes' }}` in the template. What happens?</summary>


A compilation error: `if` is a statement, not an expression. `{{ count ? 'yes' : 'no' }}` works.


</details>

<details>
<summary>Replace `:price="250"` with `price="250"`. Will the page change?</summary>


The text is the same, but a string arrives: the editor and `npm run type-check` report a type error, and a warning appears in the browser console.


</details>

<details>
<summary>Remove `scoped` from the styles of `App.vue`. What changes?</summary>


The rule for `h1` starts acting on the whole page, including other components.


</details>

## Beginner mistakes

- ❌ Changing `count` instead of `count.value` in the code → ✅ `.value` in `<script>`, without it in the template.
- ❌ `src="{{ image }}"` → ✅ `:src="image"`.
- ❌ Finding an element with `document.querySelector` and editing its text → ✅ change the data.
- ❌ Opening `index.html` with a double click → ✅ run `npm run dev`.

## Summary

- A component is a `.vue` file with logic, a template and styles.
- `{{ }}` is text, `:` is an attribute, `@` is an event.
- The page is updated after the reactive data.
- Components are nested in each other and get data through props.

**Next:** what reactivity is and which tools it has, in [module 02](../02-reactivity/overview.en.md).

## Related materials

- [React: components and JSX](../../../react/modules/01-components-and-jsx/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

## Sources

- [Vue: Quick Start](https://vuejs.org/guide/quick-start.html)
- [Template Syntax](https://vuejs.org/guide/essentials/template-syntax.html)
- [Single-File Components](https://vuejs.org/guide/scaling-up/sfc.html)
