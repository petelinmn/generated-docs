---
title: "09 · Server data: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Server data: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## `await` in `setup` and `Suspense`

`src/ReviewList.vue`:

```vue
<script setup lang="ts">
const response = await fetch('/api/reviews')
if (!response.ok) throw new Error(`Server answered ${response.status}`)
const reviews: string[] = await response.json()
</script>

<template><ul><li v-for="review in reviews" :key="review">{{ review }}</li></ul></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { onErrorCaptured, ref } from 'vue'
import ReviewList from './ReviewList.vue'

const failed = ref(false)
const attempt = ref(0)
onErrorCaptured(() => {
  failed.value = true
  return false
})
const retry = () => { failed.value = false; attempt.value++ }
</script>

<template>
  <p v-if="failed">Could not load <button @click="retry">Try again</button></p>
  <Suspense v-else :key="attempt">
    <ReviewList />
    <template #fallback>Loading reviews…</template>
  </Suspense>
</template>
```

```text
<Suspense> is an experimental feature and its API will likely change.
Loading reviews…
Could not load (Try again)
> click Try again
Loading reviews…
• Good tea
```

A component with a top-level `await` is asynchronous: the nearest `Suspense` shows it, and until it is ready, the fallback content. The error is caught by `onErrorCaptured` in an ancestor. First a warning is printed: `Suspense` is still marked as experimental and may change.

Limitations: `Suspense` waits for the first display; when props change, such a component does not reload by itself, and a `key` is needed. Outside Nuxt explicit states are taken more often.

## Where and when to load

| Strategy | Advantage | Drawback |
|---|---|---|
| in a component after it is shown | the screen changes at once | a risk of a waterfall |
| in a guard before the navigation | no intermediate screen | the navigation "hangs" |
| in advance, on hovering over a link | seems instant | extra requests |
| on the server | ready HTML | a server is needed |

## Retries

`retry.ts`:

```ts
async function withRetry<T>(work: () => Promise<T>, times = 3, pause = 20): Promise<T> {
  for (let attempt = 1; ; attempt++) {
    try {
      return await work()
    } catch (error) {
      if (attempt === times || (error as { status?: number }).status === 404) throw error
      await new Promise((resolve) => setTimeout(resolve, pause * 2 ** (attempt - 1)))
    }
  }
}

let calls = 0
console.log(await withRetry(async () => {
  if (++calls < 3) throw new Error('503')
  return `done after ${calls} calls`
}))
```

```text
done after 3 calls
```

- The pauses grow so as not to finish off an overloaded server; in real code a random part is added to them.
- Repeating 4xx errors is pointless.
- Only requests harmless when repeated may be repeated without caution: reading, replacing, deleting. Creating an order needs an idempotency key.

## TanStack Query: a reference

| Parameter | Default | Meaning |
|---|---|---|
| `staleTime` | 0 | how long the data is fresh |
| `gcTime` | 5 minutes | how long unused data is kept |
| `retry` | 3 | retries on a failure |
| `refetchOnWindowFocus` | yes | refresh outdated data on returning to the tab |
| `enabled` | yes | whether to start; convenient for dependent requests |
| `placeholderData: keepPreviousData` | — | the former page while the new one is loading |
| `select` | — | choose a part of the answer |

There are two states: `status` is whether there is data, `fetchStatus` is whether a request is running. During a background refresh there is data and a request is running.

## Gotchas

- **Dependencies after an `await`** in `watchEffect` are not tracked.
- **A hook or a composable after an `await`** in an ordinary `async setup()` loses the component; `<script setup>` restores it only after a top-level `await`.
- **The body of an answer is read once:** a second `response.json()` is an error.
- **A cancellation does not cancel the work of the server:** an order could have been created.
- **`AbortSignal.timeout(5000)`** sets a waiting limit: `fetch` has none of its own.
- **The cache contains someone else's data after signing out:** call `queryClient.clear()`.

## Interview questions

<details>
<summary>What states does a request have?</summary>


Loading, an error, empty, data; also a background refresh with data present.


</details>

<details>
<summary>How to avoid a race of answers?</summary>


Cancel the former request through `AbortController` or ignore an answer that is not the last one.


</details>

<details>
<summary>Why did `fetch` not fail on 500?</summary>


The promise is rejected only on a network failure or a cancellation. The code is checked through `response.ok`.


</details>

<details>
<summary>How does server data differ from interface state?</summary>


The server is the owner: the copy gets outdated, others change it. A lifetime and a refresh are needed.


</details>

<details>
<summary>What is `staleTime`?</summary>


The time during which the data is considered fresh and is not requested again.


</details>

<details>
<summary>What goes into the key of a request?</summary>


Everything the answer depends on: the name of the resource, `id`, filters, the page.


</details>

<details>
<summary>What is `invalidateQueries` for?</summary>


It marks the data as outdated after a change; the data in use is loaded again.


</details>

<details>
<summary>How does `Suspense` work?</summary>


It waits for asynchronous descendants and shows fallback content. The feature is experimental.


</details>

<details>
<summary>How to shorten the loading of a page with three requests?</summary>


Start the independent ones together, join them on the server, load in advance, render on the server.


</details>

<details>
<summary>When must a request not be repeated automatically?</summary>


When a repeat changes the result: creation, a payment, without an idempotency key.


</details>

## Code review checklist

- `response.ok` is checked.
- All four outcomes are shown, there is a "try again".
- The former request is cancelled.
- Independent requests run together.
- All the parameters are in the cache key.
- After a change the data is refreshed.
- An important answer is checked with a schema.

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.en.md)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [Suspense](https://vuejs.org/guide/built-ins/suspense.html)
- [TanStack Query: Queries](https://tanstack.com/query/latest/docs/framework/vue/guides/queries)
- [MDN: AbortSignal.timeout](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
