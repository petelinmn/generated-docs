---
title: "Упражнения: 02 · Реактивность"
lang: ru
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

# Упражнения: 02 · Реактивность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поиск по каталогу

**Задача:** отфильтруйте товары по введённому тексту без учёта регистра и пробелов по краям; покажите количество.

<details>
<summary>Подсказка</summary>


Отфильтрованный список — `computed`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Корзина, которая не пропадает

**Задача:** корзина из строк сохраняется в `localStorage` и восстанавливается при загрузке.

<details>
<summary>Подсказка</summary>


`push` не заменяет массив: нужен `deep`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Два поля валют

**Задача:** поля рублей и долларов связаны: изменение любого пересчитывает другое. Источник правды — один.

<details>
<summary>Подсказка</summary>


`computed` с `get` и `set`.


</details>

<details>
<summary>Решение</summary>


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

## 4. Отмена действия

**Задача:** напишите `useHistory(source)`, который запоминает прежние значения `ref` и умеет `undo()`.

<details>
<summary>Подсказка</summary>


Наблюдатель с `flush: 'sync'` видит каждое изменение; при отмене запоминать не нужно.


</details>

<details>
<summary>Решение</summary>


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

С обычным `flush` два изменения подряд слились бы в одно, и шаг 120 потерялся бы. Для объектов понадобилась бы копия.


</details>
