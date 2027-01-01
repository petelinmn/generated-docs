---
title: "Exercises: 13 · Rendering and performance"
lang: en
track: vue
kind: module
doc: exercises
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Exercises: 13 · Rendering and performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. An extra update

**Task:** two identical rows, and on typing into a neighbouring field only the first is updated. Why?

`src/ProductRow.vue`:

```vue
<script setup lang="ts">
import { onUpdated } from 'vue'

const { name, options } = defineProps<{ name: string; options: { currency: string } }>()
onUpdated(() => console.log('updated', name))
</script>

<template><p>{{ name }} {{ options.currency }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductRow from './ProductRow.vue'

const text = ref('')
const options = { currency: '€' }
</script>

<template>
  <input v-model="text"><output>{{ text.length }}</output>
  <ProductRow name="Inline" :options="{ currency: text ? '€' : '€' }" />
  <ProductRow name="Constant" :options="options" />
</template>
```

```text
> type tea
updated Inline
```

<details>
<summary>Hint</summary>


Compare how `options` is created.


</details>

<details>
<summary>Solution</summary>


In the first row the object is written right in the template and depends on `text`, so a new one is created on every render: the props changed. A fully constant object would be moved out by the compiler itself. A constant in `setup` or a `computed` solves the task.


</details>

## 2. One sort

**Task:** typing into a field must not sort a thousand rows again. Prove it with a counter.

<details>
<summary>Hint</summary>


A `computed` and a counter inside it.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const rows = Array.from({ length: 1000 }, (_, id) => ({ id, price: (id * 7) % 100 }))
const text = ref('')
let sorts = 0
const sorted = computed(() => { sorts++; return [...rows].sort((a, b) => a.price - b.price) })
const first = computed(() => sorted.value.slice(0, 3))
const log = () => console.log('sorts:', sorts)
</script>

<template>
  <input v-model="text">
  <p>{{ text }} {{ first.map((row) => row.price).join(', ') }}</p>
  <button @click="log">Log</button>
</template>
```

```text
> type t
> type te
> type tea
tea 0, 0, 0
> click Log
sorts: 1
```


</details>

## 3. Load when visible

**Task:** the reviews at the bottom of a page are loaded when the page is scrolled to them.

<details>
<summary>Hint</summary>


`IntersectionObserver` and `defineAsyncComponent`.


</details>

<details>
<summary>Solution</summary>


`src/useVisible.ts`:

```ts
import { onMounted, onUnmounted, ref, type Ref } from 'vue'

export function useVisible(target: Readonly<Ref<Element | null>>) {
  const visible = ref(false)
  let observer: IntersectionObserver | undefined
  onMounted(() => {
    if (!target.value) return
    observer = new IntersectionObserver(([entry]) => {
      if (!entry?.isIntersecting) return
      visible.value = true
      observer?.disconnect()
    })
    observer.observe(target.value)
  })
  onUnmounted(() => observer?.disconnect())
  return visible
}
```

`src/ReviewList.vue`:

```vue
<template><p>Good tea</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { defineAsyncComponent, useTemplateRef } from 'vue'
import { useVisible } from './useVisible'

const ReviewList = defineAsyncComponent(() => import('./ReviewList.vue'))
const box = useTemplateRef('box')
const visible = useVisible(box)
</script>

<template><section ref="box"><ReviewList v-if="visible" /><p v-else>Reviews…</p></section></template>
```

The output was obtained with a substitute `IntersectionObserver`: jsdom does not have one.


</details>

## 4. Who is not to be moved

**Task:** by the former and the new order of keys find which elements to leave in place.

<details>
<summary>Hint</summary>


The longest increasing subsequence of the former numbers.


</details>

<details>
<summary>Solution</summary>


`ex4.ts`:

```ts
function longestIncreasing(list: number[]): number[] {
  const tails: number[] = []
  const previous: number[] = []
  list.forEach((value, index) => {
    let low = 0
    let high = tails.length
    while (low < high) {
      const middle = (low + high) >> 1
      if (list[tails[middle]!]! < value) low = middle + 1
      else high = middle
    }
    previous[index] = low > 0 ? tails[low - 1]! : -1
    tails[low] = index
  })
  const result: number[] = []
  for (let index = tails.at(-1) ?? -1; index >= 0; index = previous[index]!) result.unshift(list[index]!)
  return result
}

const before = ['a', 'b', 'c', 'd', 'e']
const after = ['c', 'a', 'b', 'e', 'd']
const stay = longestIncreasing(after.map((key) => before.indexOf(key))).map((index) => before[index])
console.log('stay:', stay, 'move:', after.filter((key) => !stay.includes(key)))
```

```text
stay: [ 'a', 'b', 'd' ] move: [ 'c', 'e' ]
```


</details>
