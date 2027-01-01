---
title: "08 · Shared state: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Shared state: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [composables](../05-lifecycle-and-composables/overview.en.md), [routing](../07-routing/overview.en.md) · **Time:** ~1 h

## What this module is about

The cart is needed by a badge in the menu, by the catalog and by the checkout page. Passing it through props across all the components is tedious. After the module the reader can:

- choose a place for data;
- pass a value deep into the tree without props;
- make a shared store.

## The model: a pocket, a shelf, a warehouse

Personal things lie in a pocket: this is a `ref` of a component. Things common for a family are on a shelf in the hallway: everyone living below sees it (`provide`). What the whole building needs is in a warehouse with records of what was taken and by whom (a store). Carrying everything to the warehouse is inconvenient: one would have to walk far for every trifle.

```mermaid
flowchart TD
  Q{"who needs the data?"}
  Q -->|one component| A["a ref inside"]
  Q -->|neighbours| B["a common ancestor: props and events"]
  Q -->|a branch of the tree| C["provide and inject"]
  Q -->|the whole application| D["a Pinia store"]
```

## `provide` and `inject`

`src/theme.ts`:

```ts
import { inject, readonly, ref, provide, type InjectionKey, type Ref } from 'vue'

type Theme = { name: Readonly<Ref<string>>; toggle: () => void }
const key: InjectionKey<Theme> = Symbol('theme')

export function provideTheme() {
  const name = ref('light')
  const toggle = () => { name.value = name.value === 'light' ? 'dark' : 'light' }
  provide(key, { name: readonly(name), toggle })
}

export function useTheme() {
  const theme = inject(key)
  if (!theme) throw new Error('provideTheme() was not called above')
  return theme
}
```

`src/ThemeButton.vue`:

```vue
<script setup lang="ts">
import { useTheme } from './theme'

const { name, toggle } = useTheme()
</script>

<template><button @click="toggle">theme: {{ name }}</button></template>
```

`src/PageHeader.vue`:

```vue
<script setup lang="ts">
import ThemeButton from './ThemeButton.vue'
</script>

<template><header>Shop <ThemeButton /></header></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import PageHeader from './PageHeader.vue'
import { provideTheme } from './theme'

provideTheme()
</script>

<template><PageHeader /></template>
```

```text
Shop (theme: light)
> click theme
Shop (theme: dark)
```

`PageHeader` knows nothing about the theme, yet the button inside received it. Three techniques:

- the key is a `Symbol` with the type `InjectionKey`: names do not clash, the type is known;
- `readonly` and a changing function are given out, and the theme can be changed only this way;
- if there is no ancestor with `provide`, there is a clear error at once and not `undefined` later.

## A cart store

Pinia is the official store of Vue (`npm install pinia`).

`src/stores/cart.ts`:

```ts
import { computed, ref } from 'vue'
import { defineStore } from 'pinia'

export type Product = { id: number; name: string; price: number }
type Line = Product & { count: number }

export const useCartStore = defineStore('cart', () => {
  const lines = ref<Line[]>([])
  const count = computed(() => lines.value.reduce((sum, line) => sum + line.count, 0))
  const total = computed(() => lines.value.reduce((sum, line) => sum + line.price * line.count, 0))

  function add(product: Product) {
    const line = lines.value.find((item) => item.id === product.id)
    if (line) line.count++
    else lines.value.push({ ...product, count: 1 })
  }
  function remove(id: number) {
    lines.value = lines.value.filter((line) => line.id !== id)
  }

  return { lines, count, total, add, remove }
})
```

Everything inside is familiar: `ref` is the state, `computed` is the derived values, functions are the actions. `defineStore` makes one shared instance named `cart` out of this.

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'

createApp(App).use(createPinia()).mount('#app')
```

`src/CartBadge.vue`:

```vue
<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useCartStore } from './stores/cart'

const { count, total } = storeToRefs(useCartStore())
</script>

<template><p>In the cart: {{ count }}, {{ total }} €</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import CartBadge from './CartBadge.vue'
import { useCartStore } from './stores/cart'

const cart = useCartStore()
const products = [
  { id: 1, name: 'Tea', price: 5 },
  { id: 2, name: 'Cup', price: 12 },
]
</script>

<template>
  <CartBadge />
  <p v-for="product in products" :key="product.id">
    {{ product.name }} <button @click="cart.add(product)">Buy</button>
  </p>
  <ul>
    <li v-for="line in cart.lines" :key="line.id">
      {{ line.name }} × {{ line.count }} <button @click="cart.remove(line.id)">Remove</button>
    </li>
  </ul>
</template>
```

```text
In the cart: 0, 0 €
Tea (Buy)
Cup (Buy)
> click Buy
> click Buy
> click Buy
In the cart: 3, 22 €
Tea (Buy)
Cup (Buy)
• Tea × 2 (Remove)
• Cup × 1 (Remove)
> click Remove
In the cart: 1, 12 €
```

The badge and the list take data from one store, so they are updated together. In `CartBadge` the values were taken out through `storeToRefs`: ordinary destructuring would copy the numbers, and they would stop changing. Actions may be taken out directly.

## When to use it

**Suitable for a store:** a cart, the signed-in user, settings, notifications.

**Not suitable, take something else:**

- an open tab, the text of a field → `ref`;
- catalog filters → the address ([module 07](../07-routing/overview.en.md));
- a list of products from the server → a request with a cache ([module 09](../09-data-and-async/overview.en.md)).

| | `ref` and props | `provide` | a `ref` in a module | Pinia |
|---|---|---|---|---|
| Scope | a component and its children | a branch of the tree | the whole application | the whole application |
| Developer tools | yes | yes | no | yes, with a history |
| Server rendering | yes | yes | dangerous: one for everybody | yes |
| Tests | simple | an ancestor is needed | a manual reset | a new instance |

Analogues: in React these are [context](../../../react/modules/08-context-and-reducers/overview.en.md), [Redux](../../../react/libraries/redux/overview.en.md) and [Zustand](../../../react/libraries/zustand/overview.en.md). The former store of Vue, Vuex, is no longer developed.

## Try it yourself

<details>
<summary>Replace `storeToRefs(useCartStore())` with `useCartStore()` and the same destructuring. What does the badge show?</summary>


0 forever: the numbers were copied at the moment of creation.


</details>

<details>
<summary>Call `useCartStore()` in three components. How many carts are there?</summary>


One: the function returns the same instance.


</details>

<details>
<summary>Refresh the page. What about the cart?</summary>


It is empty: the memory was cleared. Saving is in the [advanced theory](advanced.en.md).


</details>

## Beginner mistakes

- ❌ Everything in the store → ✅ only the shared things.
- ❌ `const { count } = useCartStore()` → ✅ `storeToRefs`.
- ❌ A total in a `ref` updated by hand → ✅ `computed`.
- ❌ One store for everything → ✅ one per area: the cart, the user.

## Summary

- The place of data depends on who needs it.
- `provide` passes deep into a branch, Pinia to the whole application.
- A store is the state, derived values, actions.

**Next:** the products are still written in the code. How to get them from a server and show loading and an error is in [module 09](../09-data-and-async/overview.en.md).

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React: context and reducers](../../../react/modules/08-context-and-reducers/overview.en.md)
- [React: Zustand](../../../react/libraries/zustand/overview.en.md)

## Sources

- [Provide / Inject](https://vuejs.org/guide/components/provide-inject.html)
- [State Management](https://vuejs.org/guide/scaling-up/state-management.html)
- [Pinia: Defining a Store](https://pinia.vuejs.org/core-concepts/)
