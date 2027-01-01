---
title: "Упражнения: 03 · Шаблоны"
lang: ru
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

# Упражнения: 03 · Шаблоны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Список дел

**Задача:** форма добавляет дело, флажок отмечает выполненное, внизу — сколько осталось. Пустое дело не добавляется.

<details>
<summary>Подсказка</summary>


`@submit.prevent`, `v-model` на поле и на флажке, номер дела из счётчика.


</details>

<details>
<summary>Решение</summary>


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

## 2. Сортировка таблицы

**Задача:** нажатие на заголовок сортирует по столбцу, повторное — в обратном порядке. Рядом с заголовком — стрелка.

<details>
<summary>Подсказка</summary>


Храните столбец и направление, сортируйте копию в `computed`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Закрытие по нажатию снаружи

**Задача:** напишите директиву `v-click-outside`, закрывающую меню при нажатии вне его. Не забудьте снять обработчик.

<details>
<summary>Подсказка</summary>


`element.contains(event.target)`; снимайте обработчик в `unmounted`.


</details>

<details>
<summary>Решение</summary>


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

## 4. Звёзды

**Задача:** оценка из пяти звёзд: закрашены все до выбранной. Должно работать с клавиатуры и быть понятно программе чтения с экрана.

<details>
<summary>Подсказка</summary>


`v-for="n in 5"`, кнопки, `role="radio"` и `aria-checked`.


</details>

<details>
<summary>Решение</summary>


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
