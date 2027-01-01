---
title: "08 · Shared state"
lang: en
track: vue
kind: module
doc: overview
slug: 08-state
part: 2
levels: [1, 2, 3, 4]
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Shared state

🌐 [Русский](overview.ru.md) · **English**

> Keep the state as close as possible to the place where it is needed. A store is only for what distant parts of the application need.

## In brief

The module is about where to keep data: in a component, in a common ancestor, through `provide` and `inject` or in a Pinia store.

## Key ideas

- First a `ref` in a component, then a common ancestor, then `provide`, and only then a store.
- A store is a composable with one instance per application: the state, derived values, actions.
- The state is changed through actions: it is visible what happened and why.
- A store is destructured only through `storeToRefs`.
- Server answers are a cache and not a state: there are separate tools for them.

## Minimal example

`mini.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useCart = defineStore('cart', () => {
  const count = ref(0)
  const empty = computed(() => count.value === 0)
  const add = () => { count.value++ }
  return { count, empty, add }
})

setActivePinia(createPinia())
const cart = useCart()
cart.add()
console.log(cart.count, cart.empty, useCart() === cart)
```

```text
1 false true
```

## When to use it and when not

| Data | Place |
|---|---|
| whether a list is open | a `ref` in the component |
| a form of several fields | the form component |
| a theme, a language | `provide` or a store |
| a cart, a user | Pinia |
| a search, the page of a list | the address |
| products from the server | a request with a cache |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | where to keep data, `provide` and `inject`, a Pinia store |
| [2. Advanced](advanced.en.md) | saving, actions with the server, a rollback, links between stores |
| [3. Expert](expert.en.md) | a Pinia reference, plugins, SSR, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 08-state level 5` |
| 6. Tests | not created yet — `/learn vue 08-state level 6` |

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React: context and reducers](../../../react/modules/08-context-and-reducers/overview.en.md)
- [React: Zustand](../../../react/libraries/zustand/overview.en.md)
