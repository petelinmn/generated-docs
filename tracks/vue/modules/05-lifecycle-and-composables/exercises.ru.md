---
title: "Упражнения: 05 · Жизненный цикл и composables"
lang: ru
track: vue
kind: module
doc: exercises
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Жизненный цикл и composables

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Переключатель

**Задача:** `useToggle()` возвращает признак и функцию, которая переключает его или ставит заданное значение.

<details>
<summary>Подсказка</summary>


Значение параметра по умолчанию может зависеть от текущего состояния.


</details>

<details>
<summary>Решение</summary>


`src/composables/useToggle.ts`:

```ts
import { ref } from 'vue'

export function useToggle(initial = false) {
  const on = ref(initial)
  const toggle = (value = !on.value) => (on.value = value)
  return { on, toggle }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useToggle } from './composables/useToggle'

const { on: menu, toggle } = useToggle()
</script>

<template>
  <button @click="toggle()">Menu</button>
  <button @click="toggle(false)">Close</button>
  <p>{{ menu ? 'open' : 'closed' }}</p>
</template>
```

```text
> click Menu
open
> click Close
closed
```

`@click="toggle"` без скобок передал бы событие вместо признака.


</details>

## 2. Отложенное значение

**Задача:** `useDebounced(source, delay)` повторяет источник, но с задержкой после последнего изменения.

<details>
<summary>Подсказка</summary>


`watch`, `setTimeout` и уборка таймера.


</details>

<details>
<summary>Решение</summary>


`src/composables/useDebounced.ts`:

```ts
import { onUnmounted, ref, toValue, watch, type MaybeRefOrGetter } from 'vue'

export function useDebounced<T>(source: MaybeRefOrGetter<T>, delay: number) {
  const result = ref(toValue(source))
  let timer: ReturnType<typeof setTimeout> | undefined
  watch(() => toValue(source), (value) => {
    clearTimeout(timer)
    timer = setTimeout(() => (result.value = value as typeof result.value), delay)
  })
  onUnmounted(() => clearTimeout(timer))
  return result
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref, watch } from 'vue'
import { useDebounced } from './composables/useDebounced'

const text = ref('')
const query = useDebounced(text, 30)
watch(query, (value) => console.log('request:', value))
</script>

<template>
  <input v-model="text">
</template>
```

```text
> type te
> type tea
request: tea
```


</details>

## 3. Обратный отсчёт

**Задача:** `useCountdown(seconds)` возвращает оставшееся время в виде `1:01` и останавливается на нуле.

<details>
<summary>Подсказка</summary>


`padStart(2, '0')`; шаг таймера сделайте параметром, чтобы легче проверять.


</details>

<details>
<summary>Решение</summary>


`src/composables/useCountdown.ts`:

```ts
import { computed, onUnmounted, ref } from 'vue'

export function useCountdown(seconds: number, tick = 1000) {
  const left = ref(seconds)
  const timer = setInterval(() => {
    left.value--
    if (left.value === 0) clearInterval(timer)
  }, tick)
  onUnmounted(() => clearInterval(timer))
  const text = computed(() => {
    const minutes = Math.floor(left.value / 60)
    return `${minutes}:${String(left.value % 60).padStart(2, '0')}`
  })
  return { left, text }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useCountdown } from './composables/useCountdown'

const { text } = useCountdown(61, 20)
</script>

<template>
  <p>The price is held for {{ text }}</p>
</template>
```

```text
The price is held for 1:01
The price is held for 0:58
```

Вкладка в фоне тормозит таймеры, поэтому точный отсчёт ведут от `Date.now()`.


</details>

## 4. Горячая клавиша

**Задача:** клавиша `/` ставит курсор в поиск, но не мешает вводить этот знак в полях.

<details>
<summary>Подсказка</summary>


Проверьте `event.target.closest('input')`.


</details>

<details>
<summary>Решение</summary>


`src/composables/useHotkey.ts`:

```ts
import { onMounted, onUnmounted } from 'vue'

export function useHotkey(key: string, action: () => void) {
  function listener(event: KeyboardEvent) {
    const target = event.target as HTMLElement
    if (event.key !== key || target.closest?.('input, textarea, [contenteditable]')) return
    event.preventDefault()
    action()
  }
  onMounted(() => document.addEventListener('keydown', listener))
  onUnmounted(() => document.removeEventListener('keydown', listener))
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useTemplateRef } from 'vue'
import { useHotkey } from './composables/useHotkey'

const search = useTemplateRef('search')
useHotkey('/', () => {
  search.value?.focus()
  console.log('the search is focused')
})
</script>

<template>
  <input ref="search">
  <p>Press /</p>
</template>
```

```text
> press /
the search is focused
> press /
```

Второе нажатие было внутри поля и не вызвало действие.


</details>
