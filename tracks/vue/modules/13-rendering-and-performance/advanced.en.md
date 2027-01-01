---
title: "13 · Rendering and performance: advanced"
lang: en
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

# 13 · Rendering and performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Stable props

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

On a change of the selected number all four "bad" rows were updated: `activeId` changed in each. Of the "good" ones, two: one stopped being selected, another became selected. Pass a ready answer to a row and not the data for computing it.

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

On the display the function was called a thousand times, after a click twice: the other rows were skipped, their dependency array did not change. A forgotten dependency is a row that is not updated. So `v-memo` is taken for lists of a thousand rows and more and after a measurement. `v-once` is stricter still: render once forever.

## A long list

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

Ten thousand products and five elements on the page: a tall empty area creates the scroll bar, only the visible part is drawn inside. For rows of different heights, the keyboard and searching on the page ready tools are taken: TanStack Virtual, `vue-virtual-scroller`. Often it is simpler to split a list into pages, which is more convenient for people too.

## Loading later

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

`import()` moves a component to a separate file; it is loaded at the first display. This is done with pages, editors, charts, dialogs. `defineAsyncComponent` has `loadingComponent`, `errorComponent`, `delay` and `timeout`. What is visible at once is not loaded lazily: it becomes slower.

What is in the build is shown by `rollup-plugin-visualizer` or `vite-bundle-analyzer`. The usual finding is a date library with all languages or a set of all icons.

## Input and heavy work

- A search in a large list: an input delay and `computed`.
- A long calculation: a Web Worker, otherwise the page does not respond.
- Data of 100,000 rows: `shallowRef` ([module 12](../12-reactivity-internals/advanced.en.md)).
- An animation: `transform` and `opacity` and not sizes ([animations](../../../web-platform/modules/12-animations/overview.en.md)).

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| an object right in the template `:options="{…}"` with a changing value | new props on every render | a constant or `computed` |
| a filter function in a template | a recomputation on any edit | `computed` |
| `v-memo` without a measurement | frozen rows | measure first |
| a random `key` | everything is created anew | a permanent `id` |
| `v-if` on a heavy tab that is opened often | recreation | `v-show` or `KeepAlive` |

## Related materials

- [12 · Reactivity internals](../12-reactivity-internals/overview.en.md)
- [React: performance](../../../react/modules/11-performance/overview.en.md)
- [Web platform: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)

## Sources

- [Performance: Update Optimizations](https://vuejs.org/guide/best-practices/performance.html#update-optimizations)
- [v-memo](https://vuejs.org/api/built-in-directives.html#v-memo)
- [Async Components](https://vuejs.org/guide/components/async.html)
