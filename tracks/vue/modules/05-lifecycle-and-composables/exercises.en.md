---
title: "Exercises: 05 · Lifecycle and composables"
lang: en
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

# Exercises: 05 · Lifecycle and composables

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A toggle

**Task:** `useToggle()` returns a flag and a function that switches it or sets a given value.

<details>
<summary>Hint</summary>


The default of a parameter may depend on the current state.


</details>

<details>
<summary>Solution</summary>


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

`@click="toggle"` without parentheses would pass the event instead of the flag.


</details>

## 2. A delayed value

**Task:** `useDebounced(source, delay)` repeats the source but with a delay after the last change.

<details>
<summary>Hint</summary>


`watch`, `setTimeout` and cleaning the timer.


</details>

<details>
<summary>Solution</summary>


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

## 3. A countdown

**Task:** `useCountdown(seconds)` returns the time left in the form `1:01` and stops at zero.

<details>
<summary>Hint</summary>


`padStart(2, '0')`; make the step of the timer a parameter so that it is easier to check.


</details>

<details>
<summary>Solution</summary>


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

A background tab slows timers down, so an exact countdown is made from `Date.now()`.


</details>

## 4. A hotkey

**Task:** the `/` key puts the cursor into the search but does not interfere with typing this sign in fields.

<details>
<summary>Hint</summary>


Check `event.target.closest('input')`.


</details>

<details>
<summary>Solution</summary>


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

The second press was inside the field and did not call the action.


</details>
