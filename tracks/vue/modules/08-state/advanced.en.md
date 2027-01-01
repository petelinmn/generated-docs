---
title: "08 · Shared state: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Shared state: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Saving the cart

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'

createApp(App).use(createPinia()).mount('#app')
```

```text
(lines: 0)
> click add
[{"id":1,"count":1}]
> another tab cleared the cart
(lines: 0)
```

`src/stores/cart.ts`:

```ts
import { ref, watch } from 'vue'
import { defineStore } from 'pinia'

type Line = { id: number; count: number }
const KEY = 'cart:v1'

function read(): Line[] {
  try {
    const saved: unknown = JSON.parse(localStorage.getItem(KEY) ?? '[]')
    return Array.isArray(saved) ? saved.filter((line) => Number.isInteger(line?.id) && line.count > 0) : []
  } catch {
    return []
  }
}

export const useCartStore = defineStore('cart', () => {
  const lines = ref(read())
  watch(lines, (value) => localStorage.setItem(KEY, JSON.stringify(value)), { deep: true })
  window.addEventListener('storage', (event) => {
    if (event.key === KEY) lines.value = read()
  })
  return { lines }
})
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useCartStore } from './stores/cart'

const cart = useCartStore()
</script>

<template><button @click="cart.lines.push({ id: 1, count: 1 })">lines: {{ cart.lines.length }}</button></template>
```

- What was read is not trusted: the content of `localStorage` may be old or damaged. A version number in the key helps when the format changes.
- `deep: true` is needed because the content of the array changes.
- The `storage` event comes to other tabs: the cart is the same everywhere.
- Prices are not saved: they could change during the absence. The `id` and the count are enough.
- Tokens and personal data are not put into `localStorage`: any script on the page can read them.

## An action with the server and a rollback

"To favourites" has to respond at once, without waiting for the server.

`optimistic.ts`:

```ts
import { ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const server = { save: async (id: number) => { if (id === 2) throw new Error('503') } }

const useFavorites = defineStore('favorites', () => {
  const ids = ref(new Set<number>())
  const error = ref('')

  async function toggle(id: number) {
    const had = ids.value.has(id)
    const set = (on: boolean) => { if (on) ids.value.add(id); else ids.value.delete(id) }
    error.value = ''
    set(!had)
    try {
      await server.save(id)
    } catch {
      set(had)
      error.value = 'Could not save'
    }
  }
  return { ids, error, toggle }
})

setActivePinia(createPinia())
const favorites = useFavorites()
await favorites.toggle(1)
const saving = favorites.toggle(2)
console.log('at once: ', [...favorites.ids])
await saving
console.log('later:   ', [...favorites.ids], favorites.error)
```

```text
at once:  [ 1, 2 ]
later:    [ 1 ] Could not save
```

The state changes before the answer (an optimistic update), and on a failure the former one returns. Only its own change is undone and not the whole list: something else could have been added in the meantime. This technique does not suit a payment: there the answer is waited for.

## One store uses another

`two.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useUser = defineStore('user', () => {
  const level = ref<'basic' | 'gold'>('basic')
  return { level }
})
const useCart = defineStore('cart', () => {
  const user = useUser()
  const sum = ref(100)
  const total = computed(() => (user.level === 'gold' ? sum.value * 0.9 : sum.value))
  return { sum, total }
})

setActivePinia(createPinia())
const cart = useCart()
console.log(cart.total)
useUser().level = 'gold'
console.log(cart.total)
```

```text
100
90
```

The dependency has to go one way. If two areas need each other, the common part is moved to a third store or to a component.

## When a store is created

The instance appears at the first call of `useCartStore()` and not on import. So outside components, for example in a route guard, it is called inside a function, when `createPinia()` is already connected:

```ts
router.beforeEach((to) => {
  const session = useSessionStore()
  if (to.meta.auth && !session.user) return '/login'
})
```

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a server answer is copied to a store | stale copies | a request with a cache |
| a `watch` writes one state from another | extra steps, a mismatch | `computed` |
| business rules in components | duplication | a store action |
| `useStore()` at the top level of a module | "no active Pinia" | a call inside a function |
| the data of the former user after signing out | a leak on a shared computer | reset the stores on signing out |

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React: context and reducers](../../../react/modules/08-context-and-reducers/overview.en.md)
- [React: Zustand](../../../react/libraries/zustand/overview.en.md)

## Sources

- [Pinia: Actions](https://pinia.vuejs.org/core-concepts/actions.html)
- [Using a store outside of a component](https://pinia.vuejs.org/core-concepts/outside-component-usage.html)
- [MDN: storage event](https://developer.mozilla.org/en-US/docs/Web/API/Window/storage_event)
