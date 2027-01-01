---
title: "14 · SSR and Nuxt: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# 14 · SSR and Nuxt: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [routing](../07-routing/overview.en.md), [server data](../09-data-and-async/overview.en.md) · **Time:** ~1 h

## What this module is about

A customer opened the shop on a phone and looks at a white screen for several seconds: first the JavaScript is loaded, then the data. After the module the reader can:

- explain what the server sends and what the browser does;
- make a product page with Nuxt;
- choose a way of rendering for their own site.

## The model: assembled furniture

An ordinary application is a box of parts with an instruction: until it is assembled, there is nothing to sit on. SSR brings a ready chair: one can sit at once, and only the heating has to be connected. This connection is hydration.

```mermaid
sequenceDiagram
  participant B as Browser
  participant S as Server
  B->>S: GET /products/1
  S->>S: data and renderToString
  S-->>B: ready HTML
  Note over B: the content is visible
  B->>S: JavaScript
  Note over B: hydration: the buttons work
```

## Rendering and hydration

In these examples a template is written as a string so that everything fits into one file; in a project these are ordinary `.vue` files.

`src/app.ts`:

```ts
import { createSSRApp, onMounted, ref } from 'vue'

export const createShop = () =>
  createSSRApp({
    setup() {
      const count = ref(1)
      onMounted(() => console.log('mounted in the browser'))
      console.log('setup')
      return { count }
    },
    template: '<button @click="count++">In the cart: {{ count }}</button>',
  })
```

`src/main.ts`:

```ts
import { renderToString } from 'vue/server-renderer'
import { createShop } from './app'

const box = document.querySelector('#app')!
box.innerHTML = await renderToString(createShop())
const button = box.querySelector('button')
console.log('from the server:', box.innerHTML)

createShop().mount(box)
console.log('the same element:', box.querySelector('button') === button)
```

```text
setup
from the server: <button>In the cart: 1</button>
setup
mounted in the browser
the same element: true
> click the button
(In the cart: 2)
```

- `setup` ran twice: on the server and in the browser.
- `onMounted` ran only in the browser: there is no page on the server.
- The button stayed the same one, Vue only added a handler.

## A product page with Nuxt

Assembling everything by hand takes long: routes, data, state, building two versions. Nuxt does this (`npm create nuxt@latest`).

`app/app.vue`:

```vue
<template>
  <NuxtPage />
</template>
```

`app/pages/index.vue`:

```vue
<template>
  <h1>Catalog</h1>
  <NuxtLink to="/products/1">Tea</NuxtLink>
</template>
```

`server/api/products/[id].get.ts`:

```ts
const products = [
  { id: 1, name: 'Tea', price: 5 },
  { id: 2, name: 'Cup', price: 12 },
]

export default defineEventHandler((event) => {
  const id = Number(getRouterParam(event, 'id'))
  const product = products.find((item) => item.id === id)
  if (!product) throw createError({ statusCode: 404, statusMessage: 'No such product' })
  return product
})
```

`app/pages/products/[id].vue`:

```vue
<script setup lang="ts">
const route = useRoute('products-id')
const { data: product, error } = await useFetch(() => `/api/products/${route.params.id}`)
if (error.value) throw createError({ statusCode: 404, statusMessage: 'No such product', fatal: true })
useSeoMeta({ title: () => product.value?.name ?? '' })
</script>

<template>
  <h1>{{ product?.name }}, {{ product?.price }} €</h1>
</template>
```

- The file `pages/products/[id].vue` is the route `/products/:id`. No table has to be written.
- The file `server/api/products/[id].get.ts` is a handler on the server.
- `ref`, `useRoute`, `useFetch` are imported by themselves.
- `useFetch` on the server calls the handler directly and puts the result into the page. The browser takes it from there and does not request it a second time.

The build and the start:

```bash
npx nuxt build
node .output/server/index.mjs
```

The answer to `GET /products/1` (shortened):

```html
<title>Tea</title>
<div id="__nuxt"><h1>Tea, 5 €</h1></div>
<script type="application/json" id="__NUXT_DATA__">[… "Tea", 5 …]</script>
```

The name and the price are in the HTML itself: both the customer before the JavaScript is loaded and a search engine see them. For `/products/9` the server answers with a real 404 code.

## When to use it

**Suitable:** a shop, news, pages from search and social networks, slow phones.

**Not suitable, take something else:**

- an account area behind a sign-in → an application in the browser;
- the content changes once a week → ready files.

| | In the browser (SPA) | SSR | Ready files (SSG) |
|---|---|---|---|
| The HTML is created | in the browser | on every request | at build time |
| The first display | late | early | the earliest |
| Freshness | always | always | until the next build |
| A Node.js server is needed | no | yes | no |
| Search engines | worse | well | well |

The analogue in React is [Next.js and server components](../../../react/modules/14-server-rendering/overview.en.md).

## Try it yourself

<details>
<summary>Write `window.innerWidth` in the `setup` of a page. What happens?</summary>


An error on the server: `window` does not exist. Such code belongs in `onMounted`.


</details>

<details>
<summary>Turn JavaScript off in the browser and open `/products/1`.</summary>


The name and the price are visible, links work as ordinary ones. Buttons with `@click` do not.


</details>

<details>
<summary>Replace `useFetch` with `await $fetch(…)` right in `setup`. How many requests are there?</summary>


Two: on the server and once more during hydration, since the result is not passed to the page.


</details>

## Beginner mistakes

- ❌ `window`, `localStorage` in `setup` → ✅ `onMounted`.
- ❌ `$fetch` in `setup` → ✅ `useFetch` or `useAsyncData`.
- ❌ SSR for an administration panel → ✅ an ordinary application.
- ❌ "SSR speeds everything up" → ✅ it speeds up the display; buttons still wait for JavaScript.

## Summary

- The server sends HTML, the browser brings it to life.
- `setup` works in two places, `onMounted` in one.
- Nuxt takes upon itself routes, data and the build.

**Next:** the application grows, several people write it; how to lay the code out and keep foreign code out is in [module 15](../15-architecture-and-security/overview.en.md).

## Related materials

- [07 · Routing](../07-routing/overview.en.md)
- [09 · Server data](../09-data-and-async/overview.en.md)
- [React: server rendering](../../../react/modules/14-server-rendering/overview.en.md)

## Sources

- [Vue: Server-Side Rendering](https://vuejs.org/guide/scaling-up/ssr.html)
- [Nuxt: Data Fetching](https://nuxt.com/docs/4.x/getting-started/data-fetching)
- [Nuxt: Rendering Modes](https://nuxt.com/docs/4.x/guide/concepts/rendering)
