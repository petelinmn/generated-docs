---
title: "02 · Reactivity"
lang: en
track: vue
kind: module
doc: overview
slug: 02-reactivity
part: 1
levels: [1, 2, 3, 4]
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 02 · Reactivity

🌐 [Русский](overview.ru.md) · **English**

> Reactive data remembers who read it and reports a change to them. This is why the page, totals and side actions update themselves.

## In brief

The module is about four tools: `ref` and `reactive` keep the state, `computed` derives a value, `watch` performs an action in response to a change.

## Key ideas

- `ref` suits any value; in the code it is `.value`.
- `computed` is recomputed only when its sources have changed, and it keeps the result.
- Nested changes are tracked too.
- `watch` is for actions: save, request, log. For calculations there is `computed`.
- The page is updated not at once but in one batch after all changes.

## Minimal example

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const count = ref(2)
const price = 250
const total = computed(() => count.value * price)
</script>

<template>
  <p>{{ count }} × {{ price }} = {{ total }}</p>
  <button @click="count++">Add</button>
</template>
```

```text
2 × 250 = 500
(Add)
> click Add
3 × 250 = 750
(Add)
```

## When to use it and when not

| Task | Tool |
|---|---|
| a value that changes and is visible on the page | `ref` |
| a value derived from others | `computed` |
| an action on a change | `watch` |
| a constant | an ordinary variable |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `ref`, `reactive`, `computed`, `watch` |
| [2. Advanced](advanced.en.md) | `watchEffect`, sources and options of `watch`, cancellation, the moment of an update |
| [3. Expert](expert.en.md) | reference, `shallowRef`, `customRef`, effect scopes, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 02-reactivity level 5` |
| 6. Tests | not created yet — `/learn vue 02-reactivity level 6` |

## Related materials

- [01 · The first application](../01-first-app/overview.en.md)
- [React: state and events](../../../react/modules/03-state-and-events/overview.en.md)
- [RxJS](../../../rxjs/overview.en.md)
