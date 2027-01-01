---
title: "Упражнения: 13 · Рендеринг и производительность"
lang: ru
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

# Упражнения: 13 · Рендеринг и производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Лишнее обновление

**Задача:** две одинаковые строки, при вводе в соседнее поле обновляется только первая. Почему?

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
<summary>Подсказка</summary>


Сравните, как создан `options`.


</details>

<details>
<summary>Решение</summary>


В первой строке объект записан прямо в шаблоне и зависит от `text`, поэтому при каждой отрисовке создаётся новый: props изменились. Полностью неизменный объект компилятор вынес бы сам. Константа в `setup` или `computed` решает задачу.


</details>

## 2. Одна сортировка

**Задача:** ввод в поле не должен сортировать тысячу строк заново. Докажите это счётчиком.

<details>
<summary>Подсказка</summary>


`computed` и счётчик внутри него.


</details>

<details>
<summary>Решение</summary>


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

## 3. Загрузить, когда видно

**Задача:** отзывы внизу страницы загружаются, когда до них докрутили.

<details>
<summary>Подсказка</summary>


`IntersectionObserver` и `defineAsyncComponent`.


</details>

<details>
<summary>Решение</summary>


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

Вывод получен с подставным `IntersectionObserver`: в jsdom его нет.


</details>

## 4. Кого не двигать

**Задача:** по прежнему и новому порядку ключей найдите, какие элементы оставить на месте.

<details>
<summary>Подсказка</summary>


Самая длинная возрастающая подпоследовательность прежних номеров.


</details>

<details>
<summary>Решение</summary>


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
