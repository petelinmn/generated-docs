---
title: "05 · Lifecycle and composables: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 05 · Lifecycle and composables: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [components](../04-components/overview.en.md) · **Time:** ~1 h

## What this module is about

A sale timer starts when the block appears and must stop when it is removed. Otherwise it ticks forever, and in an hour there are a hundred of them. And the timer is needed on three pages. After the module the reader can:

- run code when a component appears and is removed;
- access an element of the page;
- extract logic into a composable.

## The model: a shift in a shop

A component lives like a working shift:

1. **setup**: the seller has come and prepares things, the door is still closed, there are no customers (page elements);
2. **mounted**: the doors are open, the light and the cash register can be turned on;
3. **updated**: the situation changes during the day;
4. **unmounted**: the end of the shift, everything turned on has to be turned off.

```mermaid
flowchart LR
  S["setup"] --> M["onMounted<br/>elements exist"] --> U["onUpdated<br/>data changed"]
  U --> U
  U --> X["onUnmounted<br/>clean up"]
  M --> X
```

The functions `onMounted` and the like are called **lifecycle hooks**.

## Appearance and removal

`src/components/SaleTimer.vue`:

```vue
<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'

const left = ref(3)
let timer: ReturnType<typeof setInterval>

console.log('setup: the element is', document.querySelector('.timer'))
onMounted(() => {
  console.log('mounted: the element is', document.querySelector('.timer')?.textContent)
  timer = setInterval(() => left.value--, 1000)
})
onUnmounted(() => {
  clearInterval(timer)
  console.log('unmounted: the timer is stopped')
})
</script>

<template>
  <p class="timer">The sale ends in {{ left }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import SaleTimer from './components/SaleTimer.vue'

const sale = ref(true)
</script>

<template>
  <SaleTimer v-if="sale" />
  <button @click="sale = false">Hide</button>
</template>
```

```text
setup: the element is null
mounted: the element is The sale ends in 3
> click Hide
unmounted: the timer is stopped
```

- In `setup` there is no element yet: `null`. In `onMounted` it is on the page.
- `v-if` removed the component, and `onUnmounted` stopped the timer. Without this `setInterval` would go on changing `left` of a removed component.

The rule: **everything that was turned on is turned off**: timers, `addEventListener`, subscriptions, connections. Handlers from the template (`@click`), `watch` and `computed` are removed by Vue itself.

## A reference to an element

Usually the page is changed through data. But focus, sizes or someone else's library need the element itself:

```vue
<script setup lang="ts">
import { nextTick, ref, useTemplateRef } from 'vue'

const open = ref(false)
const input = useTemplateRef('search')

async function show() {
  open.value = true
  console.log('at once:', input.value)
  await nextTick()
  input.value?.focus()
  console.log('after nextTick:', document.activeElement === input.value)
}
</script>

<template>
  <button @click="show">Search</button>
  <input v-if="open" ref="search">
</template>
```

```text
> click Search
at once: null
after nextTick: true
```

The name in `useTemplateRef` matches the `ref` attribute in the template. Right after `open.value = true` there is no field yet: the page is updated a little later, and `nextTick` waits for it.

## A composable: logic on its own

A **composable** is an ordinary function with a name starting with `use`, which uses `ref`, `computed`, hooks inside.

`src/composables/useCounter.ts`:

```ts
import { computed, ref } from 'vue'

export function useCounter(min: number, max: number) {
  const count = ref(min)
  const canAdd = computed(() => count.value < max)
  const canRemove = computed(() => count.value > min)

  function add() {
    if (canAdd.value) count.value++
  }
  function remove() {
    if (canRemove.value) count.value--
  }
  return { count, canAdd, canRemove, add, remove }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useCounter } from './composables/useCounter'

const tea = useCounter(1, 3)
const { count: cups, add: addCup } = useCounter(0, 10)
</script>

<template>
  <p>Tea: {{ tea.count }} <button :disabled="!tea.canAdd.value" @click="tea.add">+</button></p>
  <p>Cups: {{ cups }} <button @click="addCup">+</button></p>
</template>
```

```text
> click +
> click +
> click +
Tea: 3 (+, disabled)
Cups: 1 (+)
```

- Every call has its own `count` and checks: the tea and the cups are independent.
- An ordinary object with refs is returned, so it can be destructured without losing the link.
- In a template a top-level ref (`cups`) is unwrapped by itself. The nested `tea.canAdd` in an expression with `!` needs `.value`; this is why destructuring is more convenient.

Hooks move inside too, together with the cleanup:

`src/composables/useEventListener.ts`:

```ts
import { onMounted, onUnmounted } from 'vue'

export function useEventListener<K extends keyof WindowEventMap>(
  name: K,
  handler: (event: WindowEventMap[K]) => void,
) {
  onMounted(() => window.addEventListener(name, handler))
  onUnmounted(() => window.removeEventListener(name, handler))
}
```

`src/composables/useOnline.ts`:

```ts
import { ref } from 'vue'
import { useEventListener } from './useEventListener'

export function useOnline() {
  const online = ref(navigator.onLine)
  useEventListener('online', () => (online.value = true))
  useEventListener('offline', () => (online.value = false))
  return online
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useOnline } from './composables/useOnline'

const online = useOnline()
</script>

<template>
  <p>{{ online ? 'You are online' : 'No connection' }}</p>
</template>
```

```text
You are online
> the connection is lost
No connection
```

The component does not know about browser events: it received a ready flag. Composables call each other.

## When to use it

**Suitable:** timers, window events, requests, storage, forms: logic with state in several places. Or one large component that is easier to read in parts.

**Not suitable, take something else:**

- a function without state (a price format) → an ordinary function;
- the markup is repeated too → a component;
- a reaction to a change of data → `watch`, not `onUpdated`.

| | Composable | Component | Ordinary function |
|---|---|---|---|
| State | yes | yes | no |
| Markup | no | yes | no |
| Hooks | yes | yes | no |

In [React](../../../react/modules/09-custom-hooks/overview.en.md) the nearest counterpart is a custom hook. But a composable runs once and not at every rendering, so there are no lists of dependencies.

## Try it yourself

<details>
<summary>Remove `onUnmounted` from the timer and call `console.log` in the interval. What happens after "Hide"?</summary>


The messages go on: there is no component, and the timer works.


</details>

<details>
<summary>Swap `await nextTick()` and `focus()`.</summary>


`input.value` is still `null`, and `?.` silently does nothing.


</details>

<details>
<summary>Call `useCounter` inside a click handler. Is it possible?</summary>


For `ref` and `computed` yes, but a new state is created every time. Hooks inside a handler do not work: there is no current component any more.


</details>

## Beginner mistakes

- ❌ Accessing an element right in `setup` → ✅ `onMounted`.
- ❌ `addEventListener` without `removeEventListener` → ✅ a pair of hooks.
- ❌ Changing data in `onUpdated` → ✅ `watch` or `computed`; otherwise an endless loop is possible.
- ❌ Returning `count.value` from a composable → ✅ `count` itself.

## Summary

- `setup` → `mounted` → `updated` → `unmounted`.
- What is turned on in `onMounted` is turned off in `onUnmounted`.
- A composable gathers state and hooks in a `use…` function.

**Next:** part 2 starts with forms, in [module 06](../06-forms/overview.en.md).

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [04 · Components](../04-components/overview.en.md)
- [React: custom hooks](../../../react/modules/09-custom-hooks/overview.en.md)

## Sources

- [Lifecycle Hooks](https://vuejs.org/guide/essentials/lifecycle.html)
- [Template Refs](https://vuejs.org/guide/essentials/template-refs.html)
- [Composables](https://vuejs.org/guide/reusability/composables.html)
