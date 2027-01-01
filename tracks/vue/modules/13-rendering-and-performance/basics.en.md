---
title: "13 · Rendering and performance: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Rendering and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [reactivity internals](../12-reactivity-internals/overview.en.md) · **Time:** ~50 min

## What this module is about

Reactivity reported that the data changed. What is next? After the module the reader can:

- name the steps from a template to the page;
- predict which components are updated;
- find a slow place before fixing it.

## The model: a plan of a flat

Workers are not told "redo everything". A designer draws a new plan, compares it with the old one and gives a list of differences: "move the lamp". A plan is cheap, it is ordinary JavaScript objects; the work in the flat is expensive, it is the DOM.

```mermaid
flowchart LR
  T["a template"] -->|during the build| R["the render function"]
  R -->|at run time| V["a description: the virtual DOM"]
  V --> P{"compare with the former one"}
  P --> D["change only the differences in the DOM"]
  S["reactive data"] -->|changed| R
```

The virtual DOM is a tree of light objects "which element, which attributes, which children".

## A description and the DOM

`mini.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

const source = '<p>Price: <b>{{ price }}</b></p>'
const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
console.log(code.slice(code.indexOf('return (')).replace(/\n}\s*$/, ''))
```

```text
return (_openBlock(), _createElementBlock("p", null, [
    _cache[0] || (_cache[0] = _createTextVNode("Price: ", -1 /* CACHED */)),
    _createElementVNode("b", null, _toDisplayString(_ctx.price), 1 /* TEXT */)
  ]))
```

This is what the compiler did with `<p>Price: <b>{{ price }}</b></p>`. It is a function that creates a description. The comment `/* TEXT */` is a hint: only the text can change here.

The same can be written by hand to see the comparison:

`src/main.ts`:

```ts
import { h, render } from 'vue'

const box = document.querySelector('#app')!
const view = (price: number) => h('p', { class: 'price' }, ['Price: ', h('b', price)])

render(view(5), box)
const before = box.querySelector('b')
render(view(6), box)
console.log(box.innerHTML, box.querySelector('b') === before)
```

```text
<p class="price">Price: <b>6</b></p> true
```

There were two descriptions, and the `<b>` element stayed the same: only the text inside was changed.

## Who is updated

`src/CartRow.vue`:

```vue
<script setup lang="ts">
import { onUpdated } from 'vue'

const props = defineProps<{ name: string; count: number }>()
onUpdated(() => console.log('updated row', props.name))
</script>

<template><p>{{ name }} × {{ count }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { onUpdated, ref } from 'vue'
import CartRow from './CartRow.vue'

const rows = ref([{ name: 'Tea', count: 1 }, { name: 'Cup', count: 1 }])
const note = ref('')
onUpdated(() => console.log('updated App'))
</script>

<template>
  <input v-model="note">
  <CartRow v-for="row in rows" :key="row.name" v-bind="row" />
  <button @click="rows[0]!.count++">More tea</button>
</template>
```

```text
> click More tea
updated row Tea
updated App
> type call me
updated App
```

- On buying tea `App`, where `rows` is read, and the row "Tea" were updated. The row "Cup" received the former props and was not touched.
- On typing a note only `App` was updated.

The order "a child, then the parent" is how the `updated` hooks are called. Two conclusions follow: a component is a boundary of an update, and a frequent change is better kept in a small component.

## Measure first

1. **Opening a page**: Lighthouse and the Network tab: how much is loaded and what delays the display ([Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)).
2. **Response**: the Performance tab: a recording during an action. `app.config.performance = true` adds the names of components there.
3. **Extra updates**: Vue DevTools: which components are updated.

The production build is measured (`npm run build`, `npm run preview`): in development Vue is slower because of checks.

## When to use it

Speeding up **is worthwhile** if a measurement showed a delay that a person notices: more than 200 ms after a click, more than 2.5 s before the main content is shown.

**Not worthwhile, take something else:** wrapping everything in `v-memo` "just in case"; clear code is better more often.

| | Vue | React | Svelte, Solid, Vapor Mode |
|---|---|---|---|
| What runs on a change | the component that read | the component and its descendants | a separate node |
| A virtual DOM | yes, with compiler hints | yes | no |
| Manual optimization | rarely | `memo` or React Compiler | rarely |

## Try it yourself

<details>
<summary>Pass `:total="rows.length"` to every `CartRow` too. Who is updated on buying tea?</summary>


Still only "Tea": the length did not change.


</details>

<details>
<summary>And if `:note="note"` is passed?</summary>


Every letter updates both rows: their props changed.


</details>

<details>
<summary>Remove `:key`. Does the output change?</summary>


Not here: the order is the same. But when rows are rearranged, Vue starts rewriting the content instead of moving.


</details>

## Beginner mistakes

- ❌ Speeding up without a measurement → ✅ first a recording in Performance.
- ❌ Measuring the development mode → ✅ the production build.
- ❌ Computing `rows.filter(…).sort(…)` in a template → ✅ `computed`.

## Summary

- A template → a function → a description → differences → the DOM.
- The one who read is updated.
- A component is a boundary of an update.

**Next:** the page is still empty until the JavaScript is loaded. Ready HTML from a server is in [module 14](../14-ssr-and-nuxt/overview.en.md).

## Related materials

- [12 · Reactivity internals](../12-reactivity-internals/overview.en.md)
- [React: performance](../../../react/modules/11-performance/overview.en.md)
- [Web platform: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)

## Sources

- [Rendering Mechanism](https://vuejs.org/guide/extras/rendering-mechanism.html)
- [Performance](https://vuejs.org/guide/best-practices/performance.html)
