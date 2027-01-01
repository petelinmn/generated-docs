---
title: "02 · Reactivity: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Reactivity: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## `watchEffect`: the sources are determined by themselves

```vue
<script setup lang="ts">
import { ref, watchEffect } from 'vue'

const product = ref('tea')
const city = ref('Riga')

watchEffect(() => {
  document.title = `${product.value} in ${city.value}`
  console.log('title:', document.title)
})
</script>

<template>
  <button @click="city = 'Tartu'">Change the city</button>
</template>
```

```text
title: tea in Riga
> click Change the city
title: tea in Tartu
```

The function runs at once and repeats when anything it has read changes. Only reading before the first `await` is tracked. `watch` is clearer when the previous value or an exact list of sources is needed; `watchEffect` is shorter.

## Related materials

- [01 · The first application](../01-first-app/overview.en.md)
- [React: state and events](../../../react/modules/03-state-and-events/overview.en.md)
- [RxJS](../../../rxjs/overview.en.md)

## Sources and options of `watch`

```vue
<script setup lang="ts">
import { reactive, ref, watch } from 'vue'

const filter = reactive({ text: '', page: 1 })
const cart = ref([{ name: 'tea', count: 1 }])

watch(() => filter.text, (text) => {
  filter.page = 1
  console.log('search:', text)
})
watch([() => filter.text, () => filter.page], ([text, page]) => {
  console.log('load:', text, page)
}, { immediate: true })
watch(cart, () => console.log('the cart changed'), { deep: true })
watch(cart, () => console.log('never: the array itself is the same'))
</script>

<template>
  <button @click="filter.page = 3">Page 3</button>
  <button @click="filter.text = 'cup'">Search for a cup</button>
  <button @click="cart[0]!.count++">Add</button>
</template>
```

```text
load:  1
> click Page 3
load:  3
> click Search for a cup
search: cup
load: cup 1
> click Add
the cart changed
```

The order of the output: `immediate` worked at creation; "Page 3" did not touch the first watcher; the search reset the page, and the second watcher worked once with the values `cup 1`.

| Source | How to write |
|---|---|
| `ref`, `computed` | `watch(count, …)` |
| a field of an object | `watch(() => filter.text, …)` |
| several | `watch([a, b], …)` |
| a whole `reactive` object | `watch(filter, …)`, deep by default |

| Option | Meaning |
|---|---|
| `immediate` | run at once |
| `deep` | watch nested data; a number limits the depth |
| `once` | only once |
| `flush` | `'pre'` (by default), `'post'`, `'sync'` |

A `ref` with an array without `deep` reports only a replacement of the array. With `deep` the new and the previous values are the same object.

## Cancelling outdated work

```vue
<script setup lang="ts">
import { onWatcherCleanup, ref, watch } from 'vue'

const text = ref('')
const found = ref('')

watch(text, async (value) => {
  const controller = new AbortController()
  onWatcherCleanup(() => controller.abort())
  try {
    const response = await fetch(`/search?q=${value}`, { signal: controller.signal })
    found.value = await response.text()
  } catch (error) {
    if (!controller.signal.aborted) throw error
    console.log('cancelled:', value)
  }
})
</script>

<template>
  <input v-model="text">
  <p>{{ found }}</p>
</template>
```

```text
> type t
> type tea
cancelled: t
[tea]
results for tea
```

While the request for "t" was going, the user finished the word. `onWatcherCleanup` (Vue 3.5) calls the function before the next run and when the component is removed. Without the cancellation a late answer would overwrite the fresh one. It has to be called before the first `await`.

## When the page is updated

```vue
<script setup lang="ts">
import { nextTick, ref, watch } from 'vue'

const messages = ref(['Hello'])

watch(messages, () => {
  console.log('before the update:', document.querySelectorAll('li').length)
}, { deep: true })
watch(messages, () => {
  console.log('after the update:', document.querySelectorAll('li').length)
}, { deep: true, flush: 'post' })

async function add() {
  messages.value.push('One')
  messages.value.push('Two')
  console.log('right after the change:', document.querySelectorAll('li').length)
  await nextTick()
  console.log('after nextTick:', document.querySelectorAll('li').length)
}
</script>

<template>
  <ul><li v-for="message in messages" :key="message">{{ message }}</li></ul>
  <button @click="add">Add two</button>
</template>
```

```text
> click Add two
right after the change: 1
before the update: 1
after the update: 3
after nextTick: 3
```

Two `push` calls gave one update. Vue puts changes into a queue and applies them in the nearest microtask. An ordinary watcher sees the old DOM, `flush: 'post'` the new one. After `await nextTick()` the DOM is updated too.

## Loss of reactivity

```vue
<script setup lang="ts">
import { reactive, ref, toRefs } from 'vue'

let filter = reactive({ text: 'tea' })
const { text } = filter                            // an ordinary string
const { text: linked } = toRefs(filter)            // stays connected
const numbers = reactive([ref(1)])

function change() {
  filter.text = 'cup'
  console.log(text, linked.value, filter.text, numbers[0]!.value)
}
function replace() {
  filter = reactive({ text: 'pot' })               // the template watches the old object
}
</script>

<template>
  <p>{{ filter.text }}</p>
  <button @click="change">Change</button>
  <button @click="replace">Replace</button>
</template>
```

```text
> click Change
tea cup cup 1
cup
> click Replace
cup
```

- Destructuring a `reactive` copies the value. `toRefs` keeps the link.
- Replacing the variable creates a new object that the template does not know about: `cup` remained on the page.
- A `ref` inside a reactive array is not unwrapped, `.value` is needed.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `watch(filter.text, …)` | a value is passed, not a source | `() => filter.text` |
| `deep: true` on large data | a walk over the whole structure at every change | watch the needed field |
| a `watch` changes its source | an endless loop | a condition or `computed` |
| an asynchronous watcher without cancellation | a race of answers | `onWatcherCleanup` |

## Sources

- [Watchers: Deep, Eager, Cleanup](https://vuejs.org/guide/essentials/watchers.html)
- [Reactivity API: Core](https://vuejs.org/api/reactivity-core.html)
- [nextTick](https://vuejs.org/api/general.html#nexttick)
