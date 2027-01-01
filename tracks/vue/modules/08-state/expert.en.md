---
title: "08 · Shared state: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Shared state: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Writing with an object and service methods

`api.ts`:

```ts
import { nextTick } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useCart = defineStore('cart', {
  state: () => ({ count: 0, coupon: '' }),
  getters: { double: (state) => state.count * 2 },
  actions: {
    add(by = 1) { this.count += by },
  },
})

setActivePinia(createPinia())
const cart = useCart()
cart.$subscribe((mutation, state) => console.log('changed by', mutation.type, JSON.stringify(state)))
cart.$onAction(({ name, args, after }) => after(() => console.log('action', name, args)))

cart.add(2)
await nextTick()
cart.$patch({ count: 5, coupon: 'NY' })
await nextTick()
cart.$reset()
await nextTick()
console.log(cart.double, cart.$id)
```

```text
action add [ 2 ]
changed by direct {"count":2,"coupon":""}
changed by patch object {"count":5,"coupon":"NY"}
changed by patch function {"count":0,"coupon":""}
0 cart
```

A store has a second form: `state`, `getters`, `actions`. The features are close; the form with a function is more flexible (`watch` and composables work inside), the form with an object is familiar after Vuex and has `$reset` right away.

| Tool | Purpose |
|---|---|
| `$patch(obj \| fn)` | several changes in one record |
| `$subscribe(cb, { detached })` | watch the state |
| `$onAction(cb)` | watch the actions: `after`, `onError` |
| `$reset()` | the initial state (the form with an object) |
| `$state` | the whole state, for a replacement too |
| `$dispose()` | stop the watchers of the store |
| `storeToRefs(store)` | `ref` values for the state and derived values |
| `skipHydrate(ref)` | do not replace with the value from the server |
| `acceptHMRUpdate` | updating without losing the state during development |

## A plugin

`plugin.ts`:

```ts
import { createApp, ref } from 'vue'
import { createPinia, defineStore, type PiniaPluginContext } from 'pinia'

function resettable({ store }: PiniaPluginContext) {
  const initial = JSON.stringify(store.$state)
  store.$reset = () => store.$patch(JSON.parse(initial))
}

const pinia = createPinia().use(resettable)
createApp({}).use(pinia)
const useCart = defineStore('cart', () => ({ count: ref(0) }))
const cart = useCart(pinia)
cart.count = 7
cart.$reset()
console.log(cart.count)
```

```text
0
```

A plugin is called for every store. A reset, saving, a journal are added this way. In the form with a function `$reset` throws an error by default, and the plugin replaces it; the state here has to be convertible to JSON.

## Gotchas

`gotcha.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia, storeToRefs } from 'pinia'

const useCart = defineStore('cart', () => {
  const count = ref(0)
  const hidden = ref('forgotten')
  const show = () => hidden.value
  return { count, show }
})

try { useCart() } catch (error) { console.log((error as Error).message.split('\n')[0]) }

setActivePinia(createPinia())
const cart = useCart()
const { count } = cart
const { count: live } = storeToRefs(cart)
const double = computed(() => cart.count * 2)
cart.count = 3
console.log(count, live.value, double.value)
console.log(JSON.stringify(cart.$state))
```

```text
[🍍]: "getActivePinia()" was called but there was no active Pinia. Are you trying to use a store before calling "app.use(pinia)"?
0 3 6
{"count":3}
```

- Without a connected Pinia calling a store is an error.
- Destructuring copies the number, `storeToRefs` keeps the link.
- `hidden` is not returned from the store, so it is not in `$state`: the developer tools, saving and server rendering do not see it. Return the whole state.

More about `provide`: the value is seen only by descendants and not by the component itself; with `app.provide`, by everybody; if `count.value` is passed, the link is lost, so the `ref` itself is passed.

## Server rendering

On a server one process serves everybody. `export const cart = ref([])` in a module would become a common cart of all visitors. Pinia is created anew for every request, its state is sent to the browser and restored there.

## Interview questions

<details>
<summary>When is a store needed?</summary>


When distant parts of the application change and read the state. For the rest a component and `provide` are enough.


</details>

<details>
<summary>How does Pinia differ from Vuex?</summary>


There are no mutations and nested modules, types are inferred by themselves, stores are independent. Vuex is only maintained.


</details>

<details>
<summary>What is `storeToRefs` for?</summary>


It turns the state and derived values into `ref` values keeping the link; it skips actions.


</details>

<details>
<summary>How does `provide` differ from a store?</summary>


It works in a branch of the tree, and different branches may get different values; a store is one per application.


</details>

<details>
<summary>Why not keep a common `ref` in a module?</summary>


It works in a browser, but on a server it is shared by all requests; there is no history and no reset in tests.


</details>

<details>
<summary>Should server answers be kept in Pinia?</summary>


Simple ones may be, but the lifetime, repeats and cancellation have to be written by hand. TanStack Query and Pinia Colada exist for this.


</details>

<details>
<summary>What is an optimistic update?</summary>


Showing the result before the server answers, with a rollback on a failure.


</details>

<details>
<summary>May the state of a store be changed right from a component?</summary>


Yes, but an action gives the change a name, one place for the rules and a record in the developer tools.


</details>

<details>
<summary>How to reset the data on signing out?</summary>


`$reset` or your own actions of all the stores; the most reliable way is a full reload of the page.


</details>

<details>
<summary>How to test a store?</summary>


A new `createPinia()` with `setActivePinia` before every test, then calling actions and checking the state.


</details>

## Code review checklist

- Only shared state is in the store.
- Derived values are `computed`.
- There is no destructuring without `storeToRefs`.
- The whole state is returned.
- The dependencies of stores do not form a circle.
- What is read from `localStorage` is checked, there are no secrets there.
- The data is cleared on signing out.

## Related materials

- [05 · Lifecycle and composables](../05-lifecycle-and-composables/overview.en.md)
- [React: context and reducers](../../../react/modules/08-context-and-reducers/overview.en.md)
- [React: Zustand](../../../react/libraries/zustand/overview.en.md)

## Sources

- [Pinia: State](https://pinia.vuejs.org/core-concepts/state.html)
- [Pinia: Plugins](https://pinia.vuejs.org/core-concepts/plugins.html)
- [Pinia: Server Side Rendering](https://pinia.vuejs.org/ssr/)
- [Vue: SSR, Cross-Request State Pollution](https://vuejs.org/guide/scaling-up/ssr.html)
