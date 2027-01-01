---
title: "Exercises: 02 · Reactivity"
lang: en
track: vue
kind: module
doc: exercises
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · Reactivity

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A search in the catalog

**Task:** filter the products by the typed text ignoring case and spaces at the edges; show the number.

<details>
<summary>Hint</summary>


The filtered list is a `computed`.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const products = ref([
  { name: 'Green tea', price: 250 },
  { name: 'Black tea', price: 200 },
  { name: 'Cup', price: 90 },
])
const text = ref('')
const found = computed(() => {
  const query = text.value.trim().toLowerCase()
  return products.value.filter((product) => product.name.toLowerCase().includes(query))
})
</script>

<template>
  <input v-model="text" placeholder="Search">
  <p>Found: {{ found.length }}</p>
  <ul><li v-for="product in found" :key="product.name">{{ product.name }}</li></ul>
</template>
```

```text
[…Search]
Found: 3
• Green tea
• Black tea
• Cup
> type  TEA
[ TEA]
Found: 2
• Green tea
• Black tea
```


</details>

## 2. A cart that does not disappear

**Task:** a cart of strings is saved in `localStorage` and restored on loading.

<details>
<summary>Hint</summary>


`push` does not replace the array: `deep` is needed.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

const saved = localStorage.getItem('cart')
const cart = ref<string[]>(saved ? JSON.parse(saved) : ['Green tea'])

watch(cart, (value) => localStorage.setItem('cart', JSON.stringify(value)), { deep: true })
</script>

<template>
  <p>{{ cart.join(', ') }}</p>
  <button @click="cart.push('Cup')">Add a cup</button>
</template>
```

```text
Green tea
(Add a cup)
> click Add a cup
Green tea, Cup
["Green tea","Cup"]
```


</details>

## 3. Two currency fields

**Task:** the fields of roubles and dollars are linked: a change of either recomputes the other. There is one source of truth.

<details>
<summary>Hint</summary>


A `computed` with `get` and `set`.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const rub = ref(900)
const rate = 90
const usd = computed({
  get: () => rub.value / rate,
  set: (value: number) => { rub.value = value * rate },
})
</script>

<template>
  <input v-model.number="rub"> RUB
  <input v-model.number="usd"> USD
</template>
```

```text
[900] RUB [10] USD
> type 20
[1800] RUB [20] USD
> type 450
[450] RUB [5] USD
```


</details>

## 4. Undoing an action

**Task:** write `useHistory(source)`, which remembers the previous values of a `ref` and can `undo()`.

<details>
<summary>Hint</summary>


A watcher with `flush: 'sync'` sees every change; nothing has to be remembered on undo.


</details>

<details>
<summary>Solution</summary>


`history.ts`:

```ts
import { computed, nextTick, ref, watch, type Ref } from 'vue'

function useHistory<T>(source: Ref<T>) {
  const past: Ref<T[]> = ref([])
  let undoing = false
  watch(source, (_, previous) => {
    if (!undoing) past.value.push(previous)
    undoing = false
  }, { flush: 'sync' })
  const canUndo = computed(() => past.value.length > 0)
  function undo() {
    if (!canUndo.value) return
    undoing = true
    source.value = past.value.pop()!
  }
  return { canUndo, undo }
}

const price = ref(100)
const { canUndo, undo } = useHistory(price)
price.value = 120
price.value = 150
undo()
console.log(price.value, canUndo.value)
undo()
await nextTick()
console.log(price.value, canUndo.value)
```

```text
120 true
100 false
```

With the ordinary `flush` two changes in a row would merge into one, and the step 120 would be lost. For objects a copy would be needed.


</details>
