---
title: "05 · Lifecycle and composables"
lang: en
track: vue
kind: module
doc: overview
slug: 05-lifecycle-and-composables
part: 1
levels: [1, 2, 3, 4]
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 05 · Lifecycle and composables

🌐 [Русский](overview.ru.md) · **English**

> Hooks run code when a component appears and is removed. A composable is a function that joins state, computations and hooks for reuse.

## In brief

The module is about when to start timers and subscriptions, how to clean up after them, how to get an element of the page and how to extract common logic into a `use…` function.

## Key ideas

- The code of `<script setup>` runs once, and there are no page elements yet.
- `onMounted`: the elements have appeared; `onUnmounted`: it is time to clean up.
- `useTemplateRef` gives access to an element.
- A composable returns refs, `computed` and functions; every call has its own state.
- Most "hooks for reacting to changes" are `watch` and `computed`.

## Minimal example

```vue
<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'

const seconds = ref(0)
let timer: ReturnType<typeof setInterval>

onMounted(() => {
  timer = setInterval(() => seconds.value++, 1000)
})
onUnmounted(() => clearInterval(timer))
</script>

<template>
  <p>On the page for {{ seconds }} s</p>
</template>
```

```text
On the page for 0 s
> a second later
On the page for 1 s
```

## When to use it and when not

| Task | Tool |
|---|---|
| a timer, a subscription, someone else's library | `onMounted` and `onUnmounted` |
| focus, size, scrolling | `useTemplateRef` |
| the same logic in several components | a composable |
| common markup | a component |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | hooks, cleanup, a reference to an element, a `use…` function |
| [2. Advanced](advanced.en.md) | arguments of a composable, shared state, the order of hooks, libraries |
| [3. Expert](expert.en.md) | a reference of hooks, errors and `onErrorCaptured`, async `setup`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 05-lifecycle-and-composables level 5` |
| 6. Tests | not created yet — `/learn vue 05-lifecycle-and-composables level 6` |

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [04 · Components](../04-components/overview.en.md)
- [React: custom hooks](../../../react/modules/09-custom-hooks/overview.en.md)
