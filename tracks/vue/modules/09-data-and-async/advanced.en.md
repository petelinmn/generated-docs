---
title: "09 · Server data: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# 09 · Server data: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A race of answers

```vue
<script setup lang="ts">
import { ref, watch } from 'vue'

const search = ref('')
const found = ref('')
watch(search, async (text) => {
  const response = await fetch(`/api/search?q=${encodeURIComponent(text)}`)
  found.value = await response.text()
})
</script>

<template><input v-model="search"><p>{{ found }}</p></template>
```

```text
> type t
> type tea
[tea]
results for tea
> later
[tea]
results for t
```

The field contains "tea", but the results for "t" are shown: the first request answered later than the second and overwrote the right answer. The cure is to cancel the former request when a new one starts.

## Your own `useFetch` with cancellation

`src/useFetch.ts`:

```ts
import { ref, shallowRef, toValue, watchEffect, type MaybeRefOrGetter } from 'vue'

export function useFetch<T>(url: MaybeRefOrGetter<string>) {
  const data = shallowRef<T>()
  const error = ref('')
  const loading = ref(false)

  watchEffect(async (onCleanup) => {
    const abort = new AbortController()
    onCleanup(() => abort.abort())
    const address = toValue(url)
    loading.value = true
    error.value = ''
    try {
      const response = await fetch(address, { signal: abort.signal })
      if (!response.ok) throw new Error(`Server answered ${response.status}`)
      data.value = (await response.json()) as T
    } catch (reason) {
      if (abort.signal.aborted) return
      error.value = (reason as Error).message
    }
    if (!abort.signal.aborted) loading.value = false
  })
  return { data, error, loading }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import { useFetch } from './useFetch'

const search = ref('')
const { data, loading } = useFetch<string[]>(() => `/api/search?q=${encodeURIComponent(search.value)}`)
</script>

<template><input v-model="search"><p>{{ loading ? 'Searching…' : data?.join(', ') }}</p></template>
```

```text
> type t
> type tea
Searching…
server answered ?q=tea
results for tea
```

- The server answered only the last request: the previous one was cancelled in `onCleanup`. The request is cancelled the same way on leaving the page.
- `toValue(url)` is read before the first `await`: otherwise `watchEffect` does not notice the dependency.
- A cancellation comes as an exception but is not an error for the user.
- `shallowRef` is enough: the answer is replaced as a whole.

## A cache: TanStack Query

When the same data is needed on several screens, your own composable starts growing a cache, retries and lifetimes. This is already written (`npm install @tanstack/vue-query`).

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { QueryClient, VueQueryPlugin } from '@tanstack/vue-query'
import App from './App.vue'

const queryClient = new QueryClient({ defaultOptions: { queries: { staleTime: 30_000 } } })
createApp(App).use(VueQueryPlugin, { queryClient }).mount('#app')
```

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
import { useQuery } from '@tanstack/vue-query'

const props = defineProps<{ id: number }>()
const { data, isPending, isError } = useQuery({
  queryKey: ['product', () => props.id],
  queryFn: async ({ signal }): Promise<{ name: string }> => {
    const response = await fetch(`/api/products/${props.id}`, { signal })
    if (!response.ok) throw new Error(`Server answered ${response.status}`)
    return response.json()
  },
})
</script>

<template>
  <p v-if="isPending">Loading…</p>
  <p v-else-if="isError">Could not load</p>
  <p v-else>{{ data?.name }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './ProductCard.vue'

const id = ref(1)
</script>

<template>
  <button @click="id = 1">one</button> <button @click="id = 2">two</button>
  <ProductCard :id="id" />
  <ProductCard :id="id" />
</template>
```

```text
request /api/products/1
(one) (two)
Tea
Tea
> click two
Loading…
request /api/products/2
Cup
> click one
Tea
```

- Two cards, one request: the same key joins them.
- Returning to product 1 showed the data at once, without "Loading…" and without a new request: for 30 seconds (`staleTime`) it is considered fresh.
- The key contains everything the answer depends on. A forgotten parameter means someone else's data on the screen.
- On a failure the library repeats the request itself, three times by default.

Freshness is a trade-off: the stock of a product gets outdated in seconds, a description lives for hours.

## Changing and refreshing

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { VueQueryPlugin } from '@tanstack/vue-query'
import App from './App.vue'

createApp(App).use(VueQueryPlugin).mount('#app')
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import { useMutation, useQuery, useQueryClient } from '@tanstack/vue-query'

const text = ref('')
const client = useQueryClient()
const reviews = useQuery({
  queryKey: ['reviews'],
  queryFn: async (): Promise<string[]> => (await fetch('/api/reviews')).json(),
})
const send = useMutation({
  mutationFn: async (review: string) => {
    const response = await fetch('/api/reviews', { method: 'POST', body: JSON.stringify(review) })
    if (!response.ok) throw new Error('Not sent')
  },
  onSuccess: () => {
    text.value = ''
    return client.invalidateQueries({ queryKey: ['reviews'] })
  },
})
</script>

<template>
  <ul><li v-for="review in reviews.data.value" :key="review">{{ review }}</li></ul>
  <form @submit.prevent="send.mutate(text)">
    <input v-model="text"> <button :disabled="send.isPending.value">Send</button>
  </form>
  <p v-if="send.isError.value">Could not send, the text is kept</p>
</template>
```

```text
GET /api/reviews
• Good tea
[] (Send)
> type Fast delivery
> submit
[Fast delivery] (Send, disabled)
POST /api/reviews
GET /api/reviews
• Good tea
• Fast delivery
[] (Send)
```

After sending, `invalidateQueries` marks the list as outdated, and it is loaded again. On a failure the typed text stays in the field. The promise returned from `onSuccess` keeps the button unavailable until the list is refreshed.

## Do not build a waterfall

`waterfall.ts`:

```ts
const wait = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms))
const timed = async (name: string, work: () => Promise<unknown>) => {
  const start = performance.now()
  await work()
  console.log(name, Math.round((performance.now() - start) / 100) * 100, 'ms')
}

await timed('one after another:', async () => { await wait(200); await wait(200); await wait(200) })
await timed('together:', () => Promise.all([wait(200), wait(200), wait(200)]))
```

```text
one after another: 600 ms
together: 200 ms
```

If the second request does not need the answer of the first, they are started together. A waterfall often appears unnoticed: a parent waits for data, then shows a child, and the child starts its own request.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| the former request is not cancelled | a wrong result | `AbortController` |
| the answer is copied to Pinia | two versions of the data | a request cache |
| a key without a parameter | the data of another product | all the parameters in the key |
| hiding the old data during a refresh | flickering | show it with a mark |
| a request for every letter | load | an input delay |

## Related materials

- [08 · Shared state](../08-state/overview.en.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.en.md)
- [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md)

## Sources

- [TanStack Query: Vue overview](https://tanstack.com/query/latest/docs/framework/vue/overview)
- [Important Defaults](https://tanstack.com/query/latest/docs/framework/vue/guides/important-defaults)
- [MDN: AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController)
