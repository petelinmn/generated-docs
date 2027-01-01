---
title: "15 · Architecture and security: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Architecture and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [shared state](../08-state/overview.en.md), [server data](../09-data-and-async/overview.en.md) · **Time:** ~1 h

## What this module is about

The shop has a hundred components, and to change a discount six folders are edited. And someone left not a text but a script in the reviews. After the module the reader can:

- lay an application out by areas;
- separate rules from pages;
- name the places where Vue does not protect from foreign code.

## The model: a shopping centre

In a shopping centre the shops stand apart: each has its own storeroom, a cash desk and one door for customers. Nobody goes to a neighbour through the back room. The storeroom moved, the door is the same. The areas of an application are arranged the same way: anything inside, one door outside.

```mermaid
flowchart TD
  P["pages"] --> C["features/cart"]
  P --> K["features/catalog"]
  C --> S["shared: buttons, requests, formats"]
  K --> S
```

The arrows go only down: the shared part does not know about areas, areas do not know about each other, a page puts them together.

## The folder of an area

```text
src/
├── pages/            route pages
├── features/
│   ├── cart/         CartPanel.vue, useCart.ts, price.ts, index.ts, tests
│   └── catalog/
├── shared/           ui, http, format
└── main.ts
```

`src/features/cart/price.ts`:

```ts
export type Line = { id: number; name: string; price: number; count: number }

export function total(lines: Line[], coupon = ''): number {
  const sum = lines.reduce((all, line) => all + line.price * line.count, 0)
  return coupon === 'TEA10' ? Math.round(sum * 90) / 100 : sum
}
```

`src/features/cart/useCart.ts`:

```ts
import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { total, type Line } from './price'

export const useCart = defineStore('cart', () => {
  const lines = ref<Line[]>([])
  const coupon = ref('')
  const sum = computed(() => total(lines.value, coupon.value))
  function add(product: Omit<Line, 'count'>) {
    const line = lines.value.find((item) => item.id === product.id)
    if (line) line.count++
    else lines.value.push({ ...product, count: 1 })
  }
  return { lines, coupon, sum, add }
})
```

`src/features/cart/CartPanel.vue`:

```vue
<script setup lang="ts">
import { useCart } from './useCart'

const cart = useCart()
</script>

<template>
  <p v-for="line in cart.lines" :key="line.id">{{ line.name }} × {{ line.count }}</p>
  <input v-model="cart.coupon" placeholder="Coupon">
  <p>Total: {{ cart.sum }} €</p>
</template>
```

`src/features/cart/index.ts`:

```ts
export { default as CartPanel } from './CartPanel.vue'
export { useCart } from './useCart'
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { CartPanel, useCart } from './features/cart'

const cart = useCart()
</script>

<template>
  <button @click="cart.add({ id: 1, name: 'Tea', price: 5 })">Buy tea</button>
  <CartPanel />
</template>
```

- `price.ts` knows nothing about Vue: the discount rule is checked with a simple test.
- `useCart.ts` keeps the state and calls the rule.
- `CartPanel.vue` only shows.
- The page imports from `features/cart` and not from the files inside.

Changing a discount means opening one file. The final price is computed by the server anyway: a customer can change the code in the browser.

## What Vue protects and what it does not

If a foreign script got onto a page, it acts on behalf of the customer: reads data, sends orders. This is cross-site scripting (XSS).

```vue
<script setup lang="ts">
const review = '<b>Good tea</b><img src="x" onerror="alert(1)">'
const site = 'javascript:alert(1)'
</script>

<template>
  <p>{{ review }}</p>
  <p v-html="review"></p>
  <a :href="site" :title="review">author</a>
</template>
```

```text
<p>&lt;b&gt;Good tea&lt;/b&gt;&lt;img src="x" onerror="alert(1)"&gt;</p><p><b>Good tea</b><img src="x" onerror="alert(1)"></p><a href="javascript:alert(1)" title="&lt;b&gt;Good tea&lt;/b&gt;&lt;img src=&quot;x&quot; onerror=&quot;alert(1)&quot;&gt;">author</a>
```

- `{{ review }}` is safe: the tags turned into text.
- `v-html` inserted everything as is, together with `onerror`, which will run.
- `:title` is safe: the value of an attribute is escaped.
- `:href` accepted `javascript:`, which works on a click.

The rule: user data goes through `{{ }}`. If markup or a link is needed, clean and check it ([advanced](advanced.en.md)).

## When to use it

Folders by area are **suitable** when several people edit the application or it lives longer than half a year.

**Not suitable, take something else:** a small application has ordinary `components` and `pages`; the division starts when the inconvenience is noticeable.

| | By kinds of files | By areas | Micro frontends |
|---|---|---|---|
| Editing one function | many folders | one folder | one project |
| Starting | simple | simple | expensive |
| A release | together | together | separately |
| Duplication | little | little | much, common versions |

## Try it yourself

<details>
<summary>Make a cart that shows products from the catalog. Where to join them?</summary>


On the page: it takes a product from the catalog and passes it to `cart.add`. The areas stay independent.


</details>

<details>
<summary>Put the line `VITE_API_KEY=secret` into `.env` and build the project. Find it in `dist`.</summary>


It is in a build file as plain text. Everything with the prefix `VITE_` is visible to any visitor.


</details>

<details>
<summary>Insert a `review` with `<script>` through `v-html`. Does it run?</summary>


No: a browser does not run a `<script>` inserted this way. But `onerror` of an image does, so this cannot be considered protection.


</details>

## Beginner mistakes

- ❌ Discount rules in a template → ✅ a function in the area.
- ❌ `v-html` for reviews → ✅ `{{ }}`.
- ❌ An API key in the code → ✅ a request through your own server.
- ❌ A hidden button as protection → ✅ a check of rights on the server.

## Summary

- An area is a folder with one door.
- Rules, state and display are separated.
- `{{ }}` is safe, `v-html` and addresses are not.

This is the last module of the track. Next are [React](../../../react/overview.en.md) for comparing the approaches and [application security](../../../application-security/overview.en.md).

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: architecture](../../../react/modules/16-architecture/overview.en.md)
- [React: security](../../../react/modules/15-security/overview.en.md)
- [Web platform: browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Vue: Security](https://vuejs.org/guide/best-practices/security.html)
- [Vue: Style Guide](https://vuejs.org/style-guide/)
- [Vite: Env Variables](https://vite.dev/guide/env-and-mode)
