---
title: "Exercises: 03 · Templates"
lang: en
track: vue
kind: module
doc: exercises
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Templates

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A to-do list

**Task:** a form adds a task, a checkbox marks a done one, the number left is at the bottom. An empty task is not added.

<details>
<summary>Hint</summary>


`@submit.prevent`, `v-model` on the field and on the checkbox, the number of a task from a counter.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { ref } from 'vue'

const tasks = ref([{ id: 1, text: 'Order tea', done: false }])
const text = ref('')
let nextId = 2

function add() {
  const value = text.value.trim()
  if (!value) return
  tasks.value.push({ id: nextId++, text: value, done: false })
  text.value = ''
}
</script>

<template>
  <form @submit.prevent="add">
    <input v-model="text" placeholder="New task">
    <button>Add</button>
  </form>
  <ul>
    <li v-for="task in tasks" :key="task.id">
      <label><input v-model="task.done" type="checkbox"> {{ task.text }}</label>
    </li>
  </ul>
  <p>Left: {{ tasks.filter((task) => !task.done).length }}</p>
</template>
```

```text
> type Wash cups
> submit
> click Order tea
[…New task] (Add)
[x] Order tea
[ ] Wash cups
Left: 1
```


</details>

## 2. Sorting a table

**Task:** a click on a header sorts by the column, a second one in the reverse order. There is an arrow next to the header.

<details>
<summary>Hint</summary>


Keep the column and the direction, sort a copy in `computed`.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

type Column = 'name' | 'price'
const products = [
  { id: 1, name: 'Green tea', price: 250 },
  { id: 2, name: 'Cup', price: 90 },
  { id: 3, name: 'Black tea', price: 200 },
]
const column = ref<Column>('name')
const down = ref(false)

const sorted = computed(() =>
  [...products].sort((a, b) => {
    const order = a[column.value] < b[column.value] ? -1 : 1
    return down.value ? -order : order
  }),
)
function sortBy(next: Column) {
  down.value = column.value === next ? !down.value : false
  column.value = next
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th v-for="name in (['name', 'price'] as const)" :key="name">
          <button @click="sortBy(name)">{{ name }} {{ column === name ? (down ? '↓' : '↑') : '' }}</button>
        </th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="product in sorted" :key="product.id">
        <td>{{ product.name }}</td>
        <td>{{ product.price }}</td>
      </tr>
    </tbody>
  </table>
</template>
```

```text
| (name ↑) | (price)
| Black tea | 200
| Cup | 90
| Green tea | 250
> click price
> click price ↑
| (name) | (price ↓)
| Green tea | 250
| Black tea | 200
| Cup | 90
```


</details>

## 3. Closing by a click outside

**Task:** write a directive `v-click-outside` that closes a menu on a click outside it. Do not forget to remove the handler.

<details>
<summary>Hint</summary>


`element.contains(event.target)`; remove the handler in `unmounted`.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { ref, type Directive } from 'vue'

const vClickOutside: Directive<HTMLElement & { stop?: () => void }, () => void> = {
  mounted(element, { value }) {
    const listener = (event: Event) => {
      if (!element.contains(event.target as Node)) value()
    }
    document.addEventListener('click', listener)
    element.stop = () => document.removeEventListener('click', listener)
  },
  unmounted: (element) => element.stop?.(),
}
const open = ref(true)
</script>

<template>
  <div v-if="open" v-click-outside="() => (open = false)">
    <button>Inside</button>
  </div>
  <button>Outside</button>
  <p>{{ open ? 'open' : 'closed' }}</p>
</template>
```

```text
> click Inside
open
> click Outside
closed
```


</details>

## 4. Stars

**Task:** a rating of five stars: all up to the chosen one are filled. It must work from the keyboard and be clear to a screen reader.

<details>
<summary>Hint</summary>


`v-for="n in 5"`, buttons, `role="radio"` and `aria-checked`.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { ref } from 'vue'

const rating = ref(3)
</script>

<template>
  <div role="radiogroup" aria-label="Rating">
    <button
      v-for="n in 5"
      :key="n"
      role="radio"
      :aria-checked="n === rating"
      :class="{ on: n <= rating }"
      @click="rating = n"
    >
      {{ n <= rating ? '★' : '☆' }}
    </button>
  </div>
</template>
```

```text
(★) (★) (★) (☆) (☆)
> click the fifth star
(★) (★) (★) (★) (★)
```


</details>
