---
title: "09 · Server data: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Server data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [lifecycle and composables](../05-lifecycle-and-composables/overview.en.md), [promises](../../../javascript/modules/12-promises-and-async-await/overview.en.md) · **Time:** ~50 min

## What this module is about

The products are on a server. The network may be slow, the server unavailable, the list empty. After the module the reader can:

- get data and show it;
- show loading, an error and an empty list;
- let the user try again.

## The model: an order by mail

A letter is sent, there is no answer yet, life goes on. Then a parcel comes, or a letter "out of stock", or nothing at all. The page has to know what to show in every case.

```mermaid
stateDiagram-v2
  [*] --> loading
  loading --> ready: the data came
  loading --> failed: an error
  failed --> loading: once more
  ready --> [*]
```

## The catalog from a server

The request function is separate from the component:

`src/api.ts`:

```ts
export type Product = { id: number; name: string; price: number }

export async function getProducts(): Promise<Product[]> {
  const response = await fetch('/api/products')
  if (!response.ok) throw new Error(`Server answered ${response.status}`)
  return response.json()
}
```

`fetch` rejects the promise only if there is no connection. An answer 404 or 503 is a successful delivery for it, so `response.ok` is checked explicitly.

`src/App.vue`:

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { getProducts, type Product } from './api'

const products = ref<Product[]>([])
const status = ref<'loading' | 'ready' | 'failed'>('loading')

async function load() {
  status.value = 'loading'
  try {
    products.value = await getProducts()
    status.value = 'ready'
  } catch (error) {
    console.log('log:', (error as Error).message)
    status.value = 'failed'
  }
}
onMounted(load)
</script>

<template>
  <p v-if="status === 'loading'">Loading…</p>
  <p v-else-if="status === 'failed'">Could not load. <button @click="load">Try again</button></p>
  <p v-else-if="!products.length">No products yet</p>
  <ul v-else>
    <li v-for="product in products" :key="product.id">{{ product.name }}, {{ product.price }} €</li>
  </ul>
</template>
```

```text
Loading…
log: Server answered 503
Could not load. (Try again)
> click Try again
Loading…
No products yet
```

- Before the answer there is "Loading…" and not an empty page.
- The first answer is 503: a text and a button are shown. The detail went to the log, the user does not need it.
- The second answer is an empty list: this is not an error, and the text is different.
- `status` is one value of three. Separate `loading` and `error` could turn out to be on at the same time.

The type `Product[]` is a promise and not a check: if the server sends something else, TypeScript does not know. Important answers are checked with a [schema](../06-forms/advanced.en.md).

## When to use it

**Suitable:** a catalog, a profile, a report: everything that changes without a new build.

**Not suitable, take something else:**

- a list of countries that does not change → a file in the project;
- the same data on many screens → a request cache ([advanced](advanced.en.md)).

| | `fetch` in a component | Your own `useFetch` | TanStack Query | Nuxt `useFetch` |
|---|---|---|---|---|
| Cancellation | by hand | once | yes | yes |
| A cache and retries | no | to be written | yes | partly |
| Server rendering | no | no | with a setup | yes |
| Size | 0 | small | medium | a part of Nuxt |

## Try it yourself

<details>
<summary>Remove the check of `response.ok`. What happens on a 503 answer?</summary>


Parsing an empty body as JSON fails with an unclear error; and if the server sends JSON describing the failure, it gets into the list of products.


</details>

<details>
<summary>Remove the branch with an empty list. What does the customer see?</summary>


An empty `ul`, that is, nothing. It is unclear whether something broke or there are no products.


</details>

<details>
<summary>Call `load()` right in `setup`, without `onMounted`. Does it work?</summary>


Yes, in a browser there is almost no difference. With server rendering `onMounted` is not run on the server, and a call in `setup` is.


</details>

## Beginner mistakes

- ❌ No `response.ok` → ✅ throw the error yourself.
- ❌ Only the successful case → ✅ four outcomes.
- ❌ Showing `error.message` to the customer → ✅ a clear text and a button.
- ❌ `fetch` in `computed` → ✅ `watch` or a handler.

## Summary

- A request is a state and not only data.
- `fetch` treats only the absence of a connection as an error.
- "Empty" and "failed" are different screens.

**Next:** types have already helped more than once; how to describe props, events and generic components with them is in [module 10](../10-typescript/overview.en.md).

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.en.md)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [MDN: Using the Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [Vue: Watchers](https://vuejs.org/guide/essentials/watchers.html)
