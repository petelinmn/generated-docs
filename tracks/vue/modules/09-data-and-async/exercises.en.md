---
title: "Exercises: 09 · Server data"
lang: en
track: vue
kind: module
doc: exercises
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Server data

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A search with a delay

**Task:** the request goes 50 ms after the last letter, the former one is cancelled.

<details>
<summary>Hint</summary>


In `onCleanup` stop both the timer and the request.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

const text = ref('')
const found = ref<string[]>([])
watch(text, (value, _old, onCleanup) => {
  const abort = new AbortController()
  const timer = setTimeout(async () => {
    try {
      const response = await fetch(`/api/search?q=${encodeURIComponent(value)}`, { signal: abort.signal })
      if (response.ok) found.value = await response.json()
    } catch (error) {
      if (!abort.signal.aborted) console.error(error)
    }
  }, 50)
  onCleanup(() => { clearTimeout(timer); abort.abort() })
})
</script>

<template><input v-model="text"><p>{{ found.join(', ') }}</p></template>
```

```text
> type t
> type te
> type tea
request ?q=tea
Green tea, Black tea
```

One request for three letters.


</details>

## 2. "Show more"

**Task:** a list by pages; the server sends the number of the next one or `null`.

<details>
<summary>Hint</summary>


Protect against a repeated click during loading.


</details>

<details>
<summary>Solution</summary>


```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'

const items = ref<number[]>([])
const next = ref<number | null>(1)
const loading = ref(false)

async function more() {
  if (loading.value || next.value === null) return
  loading.value = true
  try {
    const response = await fetch(`/api/items?page=${next.value}`)
    const page: { items: number[]; next: number | null } = await response.json()
    items.value.push(...page.items)
    next.value = page.next
  } finally {
    loading.value = false
  }
}
onMounted(more)
</script>

<template>
  <p>{{ items.join(' ') }}</p>
  <button v-if="next !== null" :disabled="loading" @click="more">More</button>
</template>
```

```text
1 2
(More)
> click More
1 2 3 4
(More)
> click More
1 2 3 4 5 6
```


</details>

## 3. Polling a state

**Task:** a composable repeats a request while the component is on the page; a hidden tab does not poll.

<details>
<summary>Hint</summary>


A chain of `setTimeout` and not `setInterval`: the next request comes after the answer.


</details>

<details>
<summary>Solution</summary>


`src/usePolling.ts`:

```ts
import { onUnmounted } from 'vue'

export function usePolling(work: () => Promise<unknown>, pause: number) {
  let timer: ReturnType<typeof setTimeout> | undefined
  let stopped = false
  async function tick() {
    if (!document.hidden) await work().catch(() => {})
    if (!stopped) timer = setTimeout(tick, pause)
  }
  void tick()
  onUnmounted(() => { stopped = true; clearTimeout(timer) })
}
```

`src/OrderStatus.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import { usePolling } from './usePolling'

const status = ref('…')
usePolling(async () => { status.value = await (await fetch('/api/orders/7')).text() }, 30)
</script>

<template><p>Order: {{ status }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import OrderStatus from './OrderStatus.vue'

const open = ref(true)
</script>

<template><button @click="open = false">Close</button><OrderStatus v-if="open" /></template>
```

```text
Order: packed
Order: delivered
> click Close
requests after closing: 0
```


</details>

## 4. A state as one type

**Task:** describe the outcomes of a request with a type in which the data is available only on success.

<details>
<summary>Hint</summary>


A discriminated union with the field `name`.


</details>

<details>
<summary>Solution</summary>


`ex4.ts`:

```ts
type State<T> = { name: 'loading' } | { name: 'failed'; text: string } | { name: 'ready'; data: T }

function describe(state: State<string[]>): string {
  switch (state.name) {
    case 'loading': return 'Loading…'
    case 'failed': return `Error: ${state.text}`
    case 'ready': return state.data.length ? state.data.join(', ') : 'Nothing found'
  }
}

const states: State<string[]>[] = [
  { name: 'loading' },
  { name: 'failed', text: 'no connection' },
  { name: 'ready', data: [] },
  { name: 'ready', data: ['Tea'] },
]
for (const state of states) console.log(describe(state))
```

```text
Loading…
Error: no connection
Nothing found
Tea
```

If a fourth state is added and its branch is forgotten, `describe` stops passing the type check.


</details>
