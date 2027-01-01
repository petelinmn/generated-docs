---
title: "09 · Данные с сервера: продвинутая теория"
lang: ru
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

# 09 · Данные с сервера: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Гонка ответов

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

В поле — «tea», а показаны результаты для «t»: первый запрос ответил позже второго и затёр верный ответ. Лечение — отменить прежний запрос, когда начался новый.

## Свой `useFetch` с отменой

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

- Сервер ответил только на последний запрос: предыдущий отменён в `onCleanup`. Так же отменяется запрос при уходе со страницы.
- `toValue(url)` читается до первого `await`: иначе `watchEffect` не заметит зависимость.
- Отмена приходит как исключение, но ошибкой для пользователя не является.
- `shallowRef` хватает: ответ заменяется целиком.

## Кеш: TanStack Query

Когда одни данные нужны на нескольких экранах, свой composable начинает обрастать кешем, повторами и сроками. Это уже написано (`npm install @tanstack/vue-query`).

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

- Две карточки — один запрос: одинаковый ключ объединяет их.
- Возврат к товару 1 показал данные сразу, без «Loading…» и без нового запроса: 30 секунд (`staleTime`) они считаются свежими.
- Ключ содержит всё, от чего зависит ответ. Забытый параметр — это чужие данные на экране.
- При сбое библиотека повторяет запрос сама, по умолчанию три раза.

Свежесть — это компромисс: остаток товара устаревает за секунды, описание живёт часами.

## Изменить и обновить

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

После отправки `invalidateQueries` помечает список устаревшим, и он загружается заново. При сбое введённый текст остаётся в поле. Возвращённый из `onSuccess` промис держит кнопку недоступной, пока список не обновится.

## Не стройте лесенку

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

Если второй запрос не нуждается в ответе первого, их запускают вместе. Лесенка часто возникает незаметно: родитель ждёт данные, потом показывает ребёнка, и тот начинает свой запрос.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет отмены прежнего запроса | чужой результат | `AbortController` |
| ответ копируется в Pinia | две версии данных | кеш запросов |
| ключ без параметра | данные другого товара | все параметры в ключе |
| скрыть старые данные при обновлении | мигание | показывать их с отметкой |
| запрос на каждую букву | нагрузка | задержка ввода |

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: TanStack Query](../../../react/libraries/tanstack-query/overview.ru.md)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [TanStack Query: Vue overview](https://tanstack.com/query/latest/docs/framework/vue/overview)
- [Important Defaults](https://tanstack.com/query/latest/docs/framework/vue/guides/important-defaults)
- [MDN: AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController)
