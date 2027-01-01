---
title: "07 · Routing: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# 07 · Routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [components](../04-components/overview.en.md) · **Time:** ~1 h

## What this module is about

So far the shop is one page: a link to a cup cannot be sent to a friend, the "Back" button leaves the site. After the module the reader can:

- give every screen its own address;
- pass a parameter from the address to a page;
- show a "not found" page.

## The model: a reception desk

A visitor names an address, the reception looks into the table and sends them to the right office. The building is not rebuilt: only the content of one place on the page changes.

```mermaid
flowchart LR
  A["the address /products/2"] --> R["the table of routes"]
  R --> C["ProductPage, id = 2"]
  C --> V["the place RouterView"]
  L["RouterLink"] -->|changes without a reload| A
```

An application that changes screens without loading a new page is called a single-page application (SPA).

## A shop with addresses

Installation: `npm install vue-router` (or choosing Router when creating the project).

`src/products.ts`:

```ts
export const products = [
  { id: '1', name: 'Tea', price: 5 },
  { id: '2', name: 'Cup', price: 12 },
]
```

The table of routes:

`src/router.ts`:

```ts
import { createRouter, createWebHistory } from 'vue-router'
import CatalogPage from './pages/CatalogPage.vue'
import ProductPage from './pages/ProductPage.vue'
import NotFound from './pages/NotFound.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'catalog', component: CatalogPage },
    { path: '/products/:id', name: 'product', component: ProductPage, props: true },
    { path: '/:rest(.*)*', component: NotFound },
  ],
})
```

The pages:

`src/pages/CatalogPage.vue`:

```vue
<script setup lang="ts">
import { products } from '../products'
</script>

<template>
  <h1>Catalog</h1>
  <p v-for="product in products" :key="product.id">
    <RouterLink :to="{ name: 'product', params: { id: product.id } }">{{ product.name }}</RouterLink>
  </p>
</template>
```

`src/pages/ProductPage.vue`:

```vue
<script setup lang="ts">
import { computed } from 'vue'
import { products } from '../products'

const props = defineProps<{ id: string }>()
const product = computed(() => products.find((item) => item.id === props.id))
</script>

<template>
  <h1>{{ product ? `${product.name}, ${product.price} €` : 'No such product' }}</h1>
</template>
```

`src/pages/NotFound.vue`:

```vue
<template><h1>Page not found</h1></template>
```

The connection and the common frame:

`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'
import { router } from './router'

createApp(App).use(router).mount('#app')
```

`src/App.vue`:

```vue
<template>
  <nav><RouterLink to="/">Shop</RouterLink></nav>
  <main><RouterView /></main>
</template>
```

```text
address: /
Shop
Catalog
Tea
Cup
> click Cup
address: /products/2
Shop
Cup, 12 €
> back
address: /
Shop
Catalog
Tea
Cup
```

- `:id` is a parameter: any text may be in its place. `props: true` passes it to the component.
- `RouterLink` creates an ordinary `<a>` link but intercepts the click: the page is not reloaded. It can be opened in a new tab as usual.
- `RouterView` is the place for the page found; everything around it (the menu) stays.
- "Back" works: every navigation is written to the browser history.
- `/:rest(.*)*` matches any address and works when the others did not match.

A link by name (`name: 'product'`) does not break if the path changes some day.

## What an address contains

`mini.ts`:

```ts
import { createMemoryHistory, createRouter } from 'vue-router'

const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ path: '/products/:id', name: 'product', component: {} }],
})
await router.push('/products/2?size=m#reviews')
const { name, params, query, hash } = router.currentRoute.value
console.log(name, params, query, hash)
```

```text
product { id: '2' } { size: 'm' } #reviews
```

- `params` are parts of the path: which object is open.
- `query` is what follows `?`: filters, sorting, the page.
- `hash` is what follows `#`: a place on the page.

All the values are strings. In a component they are given by `useRoute()`, and navigation from code is done by `useRouter().push('/')`.

## When to use it

**Suitable:** an account area, a shop, a control panel.

**Not suitable, take something else:**

- one page with a widget → no router is needed;
- a blog, documentation → Nuxt or VitePress with ready HTML ([module 14](../14-ssr-and-nuxt/overview.en.md)).

| | Vue Router | Nuxt | Ordinary server pages |
|---|---|---|---|
| Navigation | without a reload | without a reload | with a reload |
| Routes | a table or files | files | on the server |
| First display | after the JS is loaded | ready HTML | ready HTML |
| Search engines | worse | well | well |

In React the same role is played by [React Router](../../../react/libraries/react-router/overview.en.md).

## Try it yourself

<details>
<summary>Replace `RouterLink` with `<a href="/products/2">`. What changes?</summary>


The page is loaded anew: navigation becomes slower and the application state is lost.


</details>

<details>
<summary>Open `/products/99`. Which page is shown?</summary>


`ProductPage` with the text "No such product": the address matched the route, but there is no product. These are different cases of "not found".


</details>

<details>
<summary>Open `/cart`.</summary>


"Page not found": the catch-all route worked.


</details>

## Beginner mistakes

- ❌ `<a href>` inside the application → ✅ `RouterLink`.
- ❌ Comparing `route.params.id === 2` → ✅ a parameter is a string.
- ❌ No "not found" route → ✅ `/:rest(.*)*`.
- ❌ The site gives 404 on refreshing `/products/2` → ✅ set the server up to return `index.html` ([advanced](advanced.en.md)).

## Summary

- The table of routes links an address and a page.
- `RouterLink` navigates, `RouterView` shows.
- A parameter comes through props.

**Next:** the cart is needed in the menu, on the product page and at checkout; where to keep it is in [module 08](../08-state/overview.en.md).

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React Router](../../../react/libraries/react-router/overview.en.md)

## Sources

- [Vue Router: Getting Started](https://router.vuejs.org/guide/)
- [Dynamic Route Matching](https://router.vuejs.org/guide/essentials/dynamic-matching.html)
- [Passing Props](https://router.vuejs.org/guide/essentials/passing-props.html)
