---
title: "13 · Рендеринг и производительность: продвинутая теория"
lang: ru
track: vue
kind: module
doc: advanced
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Рендеринг и производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Стабильные props

`src/BadItem.vue`:

```vue
<script setup lang="ts">
import { onUpdated } from 'vue'

const { id, activeId } = defineProps<{ id: number; activeId: number }>()
onUpdated(() => console.log('updated bad', id))
</script>

<template><li :class="{ active: id === activeId }">{{ id }}</li></template>
```

`src/ListItem.vue`:

```vue
<script setup lang="ts">
import { onUpdated } from 'vue'

const { id, active } = defineProps<{ id: number; active: boolean }>()
onUpdated(() => console.log('updated', id))
</script>

<template><li :class="{ active }">{{ id }}</li></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import BadItem from './BadItem.vue'
import ListItem from './ListItem.vue'

const ids = [1, 2, 3, 4]
const active = ref(1)
</script>

<template>
  <ul><BadItem v-for="id in ids" :key="id" :id :active-id="active" /></ul>
  <ul><ListItem v-for="id in ids" :key="id" :id :active="id === active" /></ul>
  <button @click="active = 2">Next</button>
</template>
```

```text
> click Next
updated bad 1
updated bad 2
updated bad 3
updated bad 4
updated 1
updated 2
```

При смене выбранного номера все четыре «плохих» строки обновились: у каждой изменился `activeId`. У «хороших» — две: одна перестала быть выбранной, другая стала. Передавайте в строку готовый ответ, а не данные для его вычисления.

## `v-memo`

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const rows = ref(Array.from({ length: 1000 }, (_, id) => ({ id, name: `Product ${id}` })))
const selected = ref(0)
let calls = 0
const format = (name: string) => { calls++; return name.toUpperCase() }
const select = (id: number) => { calls = 0; selected.value = id }
defineExpose({ calls: () => calls })
</script>

<template>
  <ul>
    <li v-for="row in rows" :key="row.id" v-memo="[row.id === selected, row.name]" :class="{ on: row.id === selected }" @click="select(row.id)">
      {{ format(row.name) }}
    </li>
  </ul>
</template>
```

При показе функция вызвана тысячу раз, после нажатия — два: остальные строки пропущены, их массив зависимостей не изменился. Забытая зависимость — строка, которая не обновится. Поэтому `v-memo` берут для списков от тысячи строк и после замера. `v-once` — ещё строже: отрисовать один раз навсегда.

## Длинный список

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const ROW = 30
const HEIGHT = 120
const rows = Array.from({ length: 10_000 }, (_, id) => ({ id, name: `Product ${id}` }))
const top = ref(0)
const start = computed(() => Math.floor(top.value / ROW))
const visible = computed(() => rows.slice(start.value, start.value + Math.ceil(HEIGHT / ROW) + 1))
</script>

<template>
  <div class="list" :style="{ height: `${HEIGHT}px`, overflow: 'auto' }" @scroll="top = ($event.target as HTMLElement).scrollTop">
    <div :style="{ height: `${rows.length * ROW}px`, paddingTop: `${start * ROW}px`, boxSizing: 'border-box' }">
      <p v-for="row in visible" :key="row.id" :style="{ height: `${ROW}px`, margin: 0 }">{{ row.name }}</p>
    </div>
  </div>
</template>
```

```text
elements: 5 first: Product 0
> scroll to 150000
elements: 5 first: Product 5000
```

Десять тысяч товаров, а на странице пять элементов: высокая пустая область создаёт полосу прокрутки, внутри рисуется только видимое. Для строк разной высоты, клавиатуры и поиска по странице берут готовое: TanStack Virtual, `vue-virtual-scroller`. Часто проще разбить список на страницы — это удобнее и людям.

## Загрузить позже

`src/SalesChart.vue`:

```vue
<template><p>the chart</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { defineAsyncComponent, ref } from 'vue'

const SalesChart = defineAsyncComponent(() => import('./SalesChart.vue'))
const open = ref(false)
</script>

<template>
  <button @click="open = true">Show the chart</button>
  <SalesChart v-if="open" />
</template>
```

```text
(Show the chart)
> click Show the chart
(Show the chart)
the chart
```

`import()` выносит компонент в отдельный файл; он загружается при первом показе. Так поступают со страницами, редакторами, графиками, окнами. У `defineAsyncComponent` есть `loadingComponent`, `errorComponent`, `delay` и `timeout`. То, что видно сразу, лениво не загружают: станет медленнее.

Что лежит в сборке, показывает `rollup-plugin-visualizer` или `vite-bundle-analyzer`. Обычно находка — библиотека дат со всеми языками или набор всех значков.

## Вход и тяжёлая работа

- Поиск по большому списку: задержка ввода и `computed`.
- Долгий расчёт: Web Worker — иначе страница не отвечает.
- Данные на 100 000 строк: `shallowRef` ([модуль 12](../12-reactivity-internals/advanced.ru.md)).
- Анимация: `transform` и `opacity`, а не размеры ([анимации](../../../web-platform/modules/12-animations/overview.ru.md)).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| объект прямо в шаблоне `:options="{…}"` с изменяемым значением | новый props при каждой отрисовке | константа или `computed` |
| функция-фильтр в шаблоне | пересчёт при любой правке | `computed` |
| `v-memo` без замера | застывшие строки | сначала измерить |
| случайный `key` | всё создаётся заново | постоянный `id` |
| `v-if` на тяжёлой вкладке, которую часто открывают | пересоздание | `v-show` или `KeepAlive` |

## Связанные материалы

- [12 · Устройство реактивности](../12-reactivity-internals/overview.ru.md)
- [React: производительность](../../../react/modules/11-performance/overview.ru.md)
- [Веб-платформа: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)

## Источники

- [Performance: Update Optimizations](https://vuejs.org/guide/best-practices/performance.html#update-optimizations)
- [v-memo](https://vuejs.org/api/built-in-directives.html#v-memo)
- [Async Components](https://vuejs.org/guide/components/async.html)
