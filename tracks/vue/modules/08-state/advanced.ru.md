---
title: "08 · Общее состояние: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# 08 · Общее состояние: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Сохранить корзину

`src/main.ts`:

```ts
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'

createApp(App).use(createPinia()).mount('#app')
```

```text
(lines: 0)
> click add
[{"id":1,"count":1}]
> another tab cleared the cart
(lines: 0)
```

`src/stores/cart.ts`:

```ts
import { ref, watch } from 'vue'
import { defineStore } from 'pinia'

type Line = { id: number; count: number }
const KEY = 'cart:v1'

function read(): Line[] {
  try {
    const saved: unknown = JSON.parse(localStorage.getItem(KEY) ?? '[]')
    return Array.isArray(saved) ? saved.filter((line) => Number.isInteger(line?.id) && line.count > 0) : []
  } catch {
    return []
  }
}

export const useCartStore = defineStore('cart', () => {
  const lines = ref(read())
  watch(lines, (value) => localStorage.setItem(KEY, JSON.stringify(value)), { deep: true })
  window.addEventListener('storage', (event) => {
    if (event.key === KEY) lines.value = read()
  })
  return { lines }
})
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useCartStore } from './stores/cart'

const cart = useCartStore()
</script>

<template><button @click="cart.lines.push({ id: 1, count: 1 })">lines: {{ cart.lines.length }}</button></template>
```

- Прочитанному не доверяют: содержимое `localStorage` может быть старым или испорченным. Номер версии в ключе помогает при смене формата.
- `deep: true` нужен, потому что меняется содержимое массива.
- Событие `storage` приходит в другие вкладки: корзина совпадает везде.
- Цены не сохраняют: за время отсутствия они могли измениться. Достаточно `id` и количества.
- Токены и личные данные в `localStorage` не кладут: их прочитает любой скрипт на странице.

## Действие с сервером и откат

«В избранное» должно отзываться сразу, не ожидая сервера.

`optimistic.ts`:

```ts
import { ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const server = { save: async (id: number) => { if (id === 2) throw new Error('503') } }

const useFavorites = defineStore('favorites', () => {
  const ids = ref(new Set<number>())
  const error = ref('')

  async function toggle(id: number) {
    const had = ids.value.has(id)
    const set = (on: boolean) => { if (on) ids.value.add(id); else ids.value.delete(id) }
    error.value = ''
    set(!had)
    try {
      await server.save(id)
    } catch {
      set(had)
      error.value = 'Could not save'
    }
  }
  return { ids, error, toggle }
})

setActivePinia(createPinia())
const favorites = useFavorites()
await favorites.toggle(1)
const saving = favorites.toggle(2)
console.log('at once: ', [...favorites.ids])
await saving
console.log('later:   ', [...favorites.ids], favorites.error)
```

```text
at once:  [ 1, 2 ]
later:    [ 1 ] Could not save
```

Состояние меняется до ответа (оптимистичное обновление), а при сбое возвращается прежнее. Отменяется только своё изменение, а не весь список: за это время могли добавить другое. Для оплаты такой приём не подходит — там ждут ответа.

## Одно хранилище использует другое

`two.ts`:

```ts
import { computed, ref } from 'vue'
import { createPinia, defineStore, setActivePinia } from 'pinia'

const useUser = defineStore('user', () => {
  const level = ref<'basic' | 'gold'>('basic')
  return { level }
})
const useCart = defineStore('cart', () => {
  const user = useUser()
  const sum = ref(100)
  const total = computed(() => (user.level === 'gold' ? sum.value * 0.9 : sum.value))
  return { sum, total }
})

setActivePinia(createPinia())
const cart = useCart()
console.log(cart.total)
useUser().level = 'gold'
console.log(cart.total)
```

```text
100
90
```

Зависимость должна идти в одну сторону. Если две области нужны друг другу, общую часть выносят в третье хранилище или в компонент.

## Когда хранилище создаётся

Экземпляр появляется при первом вызове `useCartStore()`, а не при импорте. Поэтому вне компонентов — например, в охраннике маршрутов — его вызывают внутри функции, когда `createPinia()` уже подключена:

```ts
router.beforeEach((to) => {
  const session = useSessionStore()
  if (to.meta.auth && !session.user) return '/login'
})
```

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| ответ сервера копируют в хранилище | устаревшие копии | запрос с кешем |
| `watch` пишет одно состояние из другого | лишние шаги, рассинхронизация | `computed` |
| бизнес-правила в компонентах | дублирование | действие хранилища |
| `useStore()` на верхнем уровне модуля | «no active Pinia» | вызов внутри функции |
| данные прежнего пользователя после выхода | утечка на общем компьютере | сброс хранилищ при выходе |

## Связанные материалы

- [05 · Жизненный цикл и composables](../05-lifecycle-and-composables/overview.ru.md)
- [React: контекст и редьюсеры](../../../react/modules/08-context-and-reducers/overview.ru.md)
- [React: Zustand](../../../react/libraries/zustand/overview.ru.md)

## Источники

- [Pinia: Actions](https://pinia.vuejs.org/core-concepts/actions.html)
- [Using a store outside of a component](https://pinia.vuejs.org/core-concepts/outside-component-usage.html)
- [MDN: storage event](https://developer.mozilla.org/en-US/docs/Web/API/Window/storage_event)
