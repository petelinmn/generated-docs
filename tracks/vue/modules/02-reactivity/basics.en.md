---
title: "02 · Reactivity: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Reactivity: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the first application](../01-first-app/overview.en.md) · **Time:** ~1 h

## What this module is about

The quantity in the cart changes, and after it the sum, the delivery, the total and the saved copy in the browser. Calling all this by hand after every change is a sure way to forget something. After the module the reader can:

- keep the state in `ref` and `reactive`;
- derive values with `computed`;
- perform actions on a change with `watch`.

## The model: a spreadsheet with formulas

In a spreadsheet the cell `C1 = A1 * B1` is recomputed by itself as soon as `A1` changes. Reactivity of Vue is the same for variables:

- `ref` is a cell with a value;
- `computed` is a cell with a formula;
- the template is a sheet that shows the cells;
- `watch` is an assistant told to do something when a cell has changed.

```mermaid
flowchart LR
  A["ref: count"] --> C["computed: total"]
  B["ref: cart"] --> C
  C --> T["the template"]
  A --> W["watch: save"]
```

The links do not have to be created: Vue remembers which cells the formula has read.

## `ref`: the state

```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(1)
const cart = ref([{ name: 'Green tea', count: 1 }])
const client = ref({ name: 'Ann', address: { city: 'Riga' } })

function change() {
  count.value = 5
  cart.value.push({ name: 'Cup', count: 2 })
  client.value.address.city = 'Tartu'
}
</script>

<template>
  <p>count: {{ count }}</p>
  <p>cart: {{ cart.map((item) => item.name).join(', ') }}</p>
  <p>{{ client.name }}, {{ client.address.city }}</p>
  <button @click="change">Change</button>
</template>
```

```text
count: 1
cart: Green tea
Ann, Riga
(Change)
> click Change
count: 5
cart: Green tea, Cup
Ann, Tartu
(Change)
```

- `ref` accepts a number, a string, an array, an object.
- In the code it is always `.value`, in the template without it.
- Adding to an array and changing a nested field are noticed: reactivity goes inside.

## `computed`: a derived value

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const cart = ref([
  { name: 'Green tea', price: 250, count: 2 },
  { name: 'Cup', price: 90, count: 1 },
])

const total = computed(() => {
  console.log('computing the total')
  return cart.value.reduce((sum, item) => sum + item.price * item.count, 0)
})
const delivery = computed(() => (total.value >= 1000 ? 0 : 150))
</script>

<template>
  <p>Goods: {{ total }}</p>
  <p>Delivery: {{ delivery }}</p>
  <p>To pay: {{ total + delivery }}</p>
  <button @click="cart[0]!.count++">One more tea</button>
</template>
```

```text
computing the total
Goods: 590
Delivery: 150
To pay: 740
(One more tea)
> click One more tea
computing the total
> click One more tea
computing the total
Goods: 1090
Delivery: 0
To pay: 1090
(One more tea)
```

- The sum is read in three places but computed once: the message from the function appeared once per change.
- `delivery` depends on `total`, the chain is built by itself.
- The function inside `computed` changes nothing, it only returns a value.

Keeping `total` in a separate `ref` and updating it by hand is a mistake: sooner or later the number will differ from the cart. **Keep the minimum, derive the rest.**

## `reactive`: a whole object

```vue
<script setup lang="ts">
import { reactive } from 'vue'

const filter = reactive({ text: '', onlyInStock: false })

function reset() {
  filter.text = ''
  filter.onlyInStock = false
}
</script>

<template>
  <input v-model="filter.text" placeholder="Search">
  <label><input v-model="filter.onlyInStock" type="checkbox"> in stock</label>
  <p>{{ filter }}</p>
  <button @click="reset">Reset</button>
</template>
```

```text
> type tea
> click in stock
[tea]
[x] in stock
{ "text": "tea", "onlyInStock": true }
(Reset)
> click Reset
{ "text": "", "onlyInStock": false }
```

`reactive` makes the object itself reactive, `.value` is not needed. It is convenient for a group of related fields. The limits: only objects, and it cannot be replaced as a whole (`filter = {…}`), because the link to the page breaks. This is why the documentation recommends `ref` as the main way.

## `watch`: an action

```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

const count = ref(Number(localStorage.getItem('count') ?? 0))

watch(count, (value, previous) => {
  localStorage.setItem('count', String(value))
  console.log(`saved: ${previous} -> ${value}`)
})
</script>

<template>
  <button @click="count++">In the cart: {{ count }}</button>
</template>
```

```text
> click In the cart: 0
saved: 0 -> 1
> click In the cart: 1
saved: 1 -> 2
localStorage: 2
```

The handler receives the new and the previous value. It runs after a change, not at creation.

## When to use it

**Suitable:** `computed` for a filter, a sum, the flag "the button is available"; `watch` for writing to storage, a request, analytics, work with a library outside Vue.

**Not suitable, take something else:**

- a `watch` that writes the result to another `ref` → `computed`;
- a reaction to a click → code in the event handler, not `watch`;
- the value never changes → an ordinary constant.

| | `ref` | `reactive` | `computed` | `watch` |
|---|---|---|---|---|
| Purpose | a value | an object | a formula | an action |
| In the code | `.value` | fields directly | `.value` | — |
| What is inside | anything | only objects | the result of a function | a side effect |
| In React | `useState` | `useState` with an object | `useMemo` | `useEffect` |

## Try it yourself

<details>
<summary>Can a `computed` be written to? Make a price with tax that can be changed.</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const price = ref(100)
const withTax = computed({
  get: () => price.value * 1.2,
  set: (value) => { price.value = value / 1.2 },
})
</script>

<template>
  <p>{{ price }} / {{ withTax }}</p>
  <button @click="withTax = 240">Set 240 with tax</button>
</template>
```

```text
100 / 120
(Set 240 with tax)
> click Set 240 with tax
200 / 240
(Set 240 with tax)
```

An ordinary `computed` is read-only. With a pair of `get`/`set` a write changes the source, and the formula is recomputed.


</details>

<details>
<summary>Add a call to `Date.now()` into `total`. Will the time run?</summary>


No. A recomputation happens only when reactive sources change, and time is not one of them.


</details>

<details>
<summary>Remove `.value` in the line `count.value = 5`. What will the editor say?</summary>


`count` is a constant and cannot be assigned. With `let` the code would run, but the variable would stop being a `ref`, and the page would not be updated.


</details>

## Beginner mistakes

- ❌ Forgetting `.value` in the code → ✅ `if (open.value)`: the `ref` itself is an object and is always "true".
- ❌ A sum in a separate `ref` updated by hand → ✅ `computed`.
- ❌ Changing data inside `computed` → ✅ only compute.
- ❌ Reading the DOM right after a change → ✅ first `await nextTick()`.

## Summary

- `ref` is the state, `computed` is derived, `watch` is an action.
- Vue finds the links itself, by reading.
- `computed` keeps the result until the sources change.

**Next:** how to show lists, conditions and handle events, in [module 03](../03-templates/overview.en.md).

## Related materials

- [01 · The first application](../01-first-app/overview.en.md)
- [React: state and events](../../../react/modules/03-state-and-events/overview.en.md)
- [RxJS](../../../rxjs/overview.en.md)

## Sources

- [Reactivity Fundamentals](https://vuejs.org/guide/essentials/reactivity-fundamentals.html)
- [Computed Properties](https://vuejs.org/guide/essentials/computed.html)
- [Watchers](https://vuejs.org/guide/essentials/watchers.html)
