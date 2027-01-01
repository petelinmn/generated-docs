---
title: "09 · Server data"
lang: en
track: vue
kind: module
doc: overview
slug: 09-data-and-async
part: 2
levels: [1, 2, 3, 4]
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Server data

🌐 [Русский](overview.ru.md) · **English**

> A request has four outcomes: loading, an error, empty, data. Show each of them.

## In brief

The module is about getting data: the states of a request, cancelling outdated answers, a cache and changing data on the server.

## Key ideas

- `fetch` does not treat a 500 answer as an error: check `response.ok`.
- Answers come in a different order than requests were sent: the former one is cancelled.
- Server data in a browser is a copy with a limited lifetime.
- After a change the copy is updated.
- Independent requests are started at the same time.

## Minimal example

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'

const names = ref<string[]>()
onMounted(async () => {
  const response = await fetch('/api/names')
  names.value = await response.json()
})
</script>

<template><p>{{ names ? names.join(', ') : 'Loading…' }}</p></template>
```

```text
Loading…
> the answer came
Tea, Cup
```

## When to use it and when not

| Task | Tool |
|---|---|
| one or two requests on a page | `fetch` and your own composable |
| many screens with shared data | TanStack Query, Pinia Colada |
| ready HTML with data | Nuxt: `useFetch` |
| a constant stream of events | `EventSource`, WebSocket |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a request, loading, an error, empty |
| [2. Advanced](advanced.en.md) | races and cancellation, a composable, the TanStack Query cache, changing data |
| [3. Expert](expert.en.md) | `Suspense`, loading strategies, retries, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 09-data-and-async level 5` |
| 6. Tests | not created yet — `/learn vue 09-data-and-async level 6` |

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.en.md)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md)
