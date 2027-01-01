---
title: "05 · Жизненный цикл и composables: базовая теория"
lang: ru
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

# 05 · Жизненный цикл и composables: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компоненты](../04-components/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Таймер распродажи запускается, когда блок появился, и обязан остановиться, когда его убрали. Иначе он тикает вечно, а через час их уже сто. А ещё таймер нужен на трёх страницах. После модуля читатель умеет:

- выполнять код при появлении и удалении компонента;
- обращаться к элементу страницы;
- выносить логику в composable.

## Модель: смена в магазине

Компонент живёт как рабочая смена:

1. **setup** — продавец пришёл и готовит вещи: дверь ещё закрыта, покупателей (элементов страницы) нет;
2. **mounted** — двери открыты: можно включить свет и кассу;
3. **updated** — в течение дня обстановка меняется;
4. **unmounted** — конец смены: всё включённое нужно выключить.

```mermaid
flowchart LR
  S["setup"] --> M["onMounted<br/>элементы есть"] --> U["onUpdated<br/>данные изменились"]
  U --> U
  U --> X["onUnmounted<br/>убрать за собой"]
  M --> X
```

Функции `onMounted` и подобные называются **хуками жизненного цикла**.

## Появление и удаление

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

- В `setup` элемента ещё нет: `null`. В `onMounted` он на странице.
- `v-if` убрал компонент, и `onUnmounted` остановил таймер. Без этого `setInterval` продолжал бы менять `left` удалённого компонента.

Правило: **всё, что включили, выключаем** — таймеры, `addEventListener`, подписки, соединения. Обработчики из шаблона (`@click`), `watch` и `computed` Vue убирает сам.

## Ссылка на элемент

Обычно страницу меняют через данные. Но фокус, размеры или чужая библиотека требуют самого элемента:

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

Имя в `useTemplateRef` совпадает с атрибутом `ref` в шаблоне. Сразу после `open.value = true` поля ещё нет: страница обновится чуть позже, её дожидаются через `nextTick`.

## Composable: логика отдельно

**Composable** — обычная функция с именем на `use`, внутри которой используются `ref`, `computed`, хуки.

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

- У каждого вызова свои `count` и проверки: чай и чашки независимы.
- Возвращён обычный объект с `ref`, поэтому его можно деструктурировать без потери связи.
- В шаблоне `ref` верхнего уровня (`cups`) разворачивается сам. У вложенного `tea.canAdd` в выражении `!` нужен `.value`; поэтому деструктуризация удобнее.

Внутрь переезжают и хуки — вместе с уборкой:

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

Компонент не знает о событиях браузера: он получил готовый признак. Composables вызывают друг друга.

## Когда использовать

**Подходит:** таймеры, события окна, запросы, хранилище, формы — логика с состоянием в нескольких местах. Или один большой компонент, который удобнее читать по частям.

**Не подходит, лучше взять другое:**

- функция без состояния (формат цены) → обычная функция;
- повторяется и разметка → компонент;
- реакция на изменение данных → `watch`, а не `onUpdated`.

| | Composable | Компонент | Обычная функция |
|---|---|---|---|
| Состояние | да | да | нет |
| Разметка | нет | да | нет |
| Хуки | да | да | нет |

В [React](../../../react/modules/09-custom-hooks/overview.ru.md) ближайший аналог — свой хук. Но composable выполняется один раз, а не при каждом рендеринге, поэтому списков зависимостей нет.

## Попробуйте сами

<details>
<summary>Уберите `onUnmounted` из таймера и вызовите `console.log` в интервале. Что будет после «Hide»?</summary>


Сообщения продолжатся: компонента нет, а таймер работает.


</details>

<details>
<summary>Поменяйте `await nextTick()` и `focus()` местами.</summary>


`input.value` ещё `null`, и `?.` молча ничего не сделает.


</details>

<details>
<summary>Вызовите `useCounter` внутри обработчика нажатия. Можно ли?</summary>


Для `ref` и `computed` — да, но каждый раз создаётся новое состояние. А хуки внутри обработчика не сработают: текущего компонента уже нет.


</details>

## Ошибки новичка

- ❌ Обращаться к элементу прямо в `setup` → ✅ `onMounted`.
- ❌ `addEventListener` без `removeEventListener` → ✅ пара хуков.
- ❌ Менять данные в `onUpdated` → ✅ `watch` или `computed`; иначе возможен бесконечный цикл.
- ❌ Возвращать `count.value` из composable → ✅ сам `count`.

## Итоги

- `setup` → `mounted` → `updated` → `unmounted`.
- Включённое в `onMounted` выключают в `onUnmounted`.
- Composable собирает состояние и хуки в функцию `use…`.

**Дальше:** часть 2 начинается с форм — [модуль 06](../06-forms/overview.ru.md).

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [04 · Компоненты](../04-components/overview.ru.md)
- [React: свои хуки](../../../react/modules/09-custom-hooks/overview.ru.md)

## Источники

- [Lifecycle Hooks](https://vuejs.org/guide/essentials/lifecycle.html)
- [Template Refs](https://vuejs.org/guide/essentials/template-refs.html)
- [Composables](https://vuejs.org/guide/reusability/composables.html)
