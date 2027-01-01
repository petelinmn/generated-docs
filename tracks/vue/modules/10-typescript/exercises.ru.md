---
title: "Упражнения: 10 · TypeScript"
lang: ru
track: vue
kind: module
doc: exercises
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · TypeScript

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Состояние заказа

**Задача:** компонент показывает текст по коду состояния; неизвестный код — ошибка проверки.

<details>
<summary>Подсказка</summary>


`keyof typeof` от объекта с текстами.


</details>

<details>
<summary>Решение</summary>


`src/StatusBadge.vue`:

```vue
<script setup lang="ts">
const texts = { new: 'Accepted', sent: 'On the way', done: 'Delivered' } as const
export type Status = keyof typeof texts
defineProps<{ status: Status }>()
</script>

<template><b>{{ texts[status] }}</b></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import StatusBadge from './StatusBadge.vue'
</script>

<template>
  <StatusBadge status="sent" />
  <StatusBadge status="lost" />
</template>
```

```text
src/App.vue(7,16): error TS2322: Type '"lost"' is not assignable to type '"new" | "done" | "sent"'.
```


</details>

## 2. Выбор строк

**Задача:** composable для выбора элементов любого типа по указанному полю-ключу.

<details>
<summary>Подсказка</summary>


Второй параметр типа: `K extends keyof T`.


</details>

<details>
<summary>Решение</summary>


`src/useSelection.ts`:

```ts
import { computed, ref, type ComputedRef } from 'vue'

export function useSelection<T, K extends keyof T>(items: () => T[], key: K) {
  const keys = ref(new Set()) as { value: Set<T[K]> }
  const selected: ComputedRef<T[]> = computed(() => items().filter((item) => keys.value.has(item[key])))
  function toggle(item: T) {
    if (!keys.value.delete(item[key])) keys.value.add(item[key])
  }
  return { selected, toggle }
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useSelection } from './useSelection'

const orders = [{ number: 'A1', sum: 5 }, { number: 'B2', sum: 12 }]
const { selected, toggle } = useSelection(() => orders, 'number')
</script>

<template>
  <button v-for="order in orders" :key="order.number" @click="toggle(order)">{{ order.number }}</button>
  <p>{{ selected.map((order) => order.sum).join(' + ') || 'nothing' }}</p>
</template>
```

```text
(A1) (B2)
nothing
> click A1
> click B2
5 + 12
> click A1
12
```


</details>

## 3. Шина событий

**Задача:** `createBus<Events>()`, где имена и данные событий проверяются.

<details>
<summary>Подсказка</summary>


Данные — кортеж, как в `defineEmits`.


</details>

<details>
<summary>Решение</summary>


`ex3.ts`:

```ts
type Events = { added: [id: number]; cleared: [] }
type Handler<A extends unknown[]> = (...args: A) => void

function createBus<E extends { [K in keyof E]: unknown[] }>() {
  const handlers: { [K in keyof E]?: Set<Handler<E[K]>> } = {}
  return {
    on<K extends keyof E>(name: K, handler: Handler<E[K]>) {
      const set = (handlers[name] ??= new Set())
      set.add(handler)
      return () => { set.delete(handler) }
    },
    emit<K extends keyof E>(name: K, ...args: E[K]) {
      handlers[name]?.forEach((handler) => handler(...args))
    },
  }
}

const bus = createBus<Events>()
const off = bus.on('added', (id) => console.log('added', id.toFixed(0)))
bus.emit('added', 7)
off()
bus.emit('added', 8)
bus.emit('cleared')
```

```text
added 7
```


</details>

## 4. Проверенный ответ

**Задача:** тип товара выводится из схемы, неверный ответ сервера отклоняется с понятным текстом.

<details>
<summary>Подсказка</summary>


`z.infer` и `parse`.


</details>

<details>
<summary>Решение</summary>


`ex4.ts`:

```ts
import { z } from 'zod'

const Product = z.object({ id: z.number(), name: z.string(), price: z.number() })
type Product = z.infer<typeof Product>

async function readProducts(response: Response): Promise<Product[]> {
  return z.array(Product).parse(await response.json())
}

console.log((await readProducts(new Response('[{"id":1,"name":"Tea","price":5,"extra":true}]')))[0])
try {
  await readProducts(new Response('[{"id":1,"name":"Tea","price":null}]'))
} catch (error) {
  if (error instanceof z.ZodError) console.log(z.prettifyError(error))
}
```

```text
{ id: 1, name: 'Tea', price: 5 }
✖ Invalid input: expected number, received null
  → at [0].price
```


</details>
