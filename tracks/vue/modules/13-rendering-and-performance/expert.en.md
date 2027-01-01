---
title: "13 · Rendering and performance: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 13-rendering-and-performance
part: 3
tags: [vue, performance, virtual-dom, compiler, lazy-loading, virtualization]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 13 · Rendering and performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~50 min

## Compiler hints

`flags.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

const source = `<section>
  <h1 class="big">Cart</h1><p>Free delivery</p>
  <p :class="kind">{{ total }}</p>
  <input :value="text">
  <i v-for="n in list" :key="n">{{ n }}</i>
</section>`
const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
console.log(code.slice(code.indexOf('return (')).replace(/\n}\s*$/, ''))
```

```text
return (_openBlock(), _createElementBlock("section", null, [
    _cache[0] || (_cache[0] = _createElementVNode("h1", { class: "big" }, "Cart", -1 /* CACHED */)),
    _cache[1] || (_cache[1] = _createElementVNode("p", null, "Free delivery", -1 /* CACHED */)),
    _createElementVNode("p", {
      class: _normalizeClass(_ctx.kind)
    }, _toDisplayString(_ctx.total), 3 /* TEXT, CLASS */),
    _createElementVNode("input", { value: _ctx.text }, null, 8 /* PROPS */, _hoisted_1),
    (_openBlock(true), _createElementBlock(_Fragment, null, _renderList(_ctx.list, (n) => {
      return (_openBlock(), _createElementBlock("i", { key: n }, _toDisplayString(n), 1 /* TEXT */))
    }), 128 /* KEYED_FRAGMENT */))
  ]))
```

| Technique | What it gives |
|---|---|
| a flag (`1 /* TEXT */`, `2 /* CLASS */`, `8 /* PROPS */`) | check only what is named |
| a block (`openBlock`, `createElementBlock`) | a flat list of changeable nodes: constant ones are not traversed |
| moving constants out (`_cache[0]`) | the description is created once |
| `KEYED_FRAGMENT` | the list is compared by keys |
| remembering handlers | `@click` does not create new props |

So the cost of an update depends on the number of changeable places and not on the size of the template. A hand-written function `h(…)` has no such hints and is compared as a whole.

`v-if` and `v-for` form their own blocks: the composition of nodes inside them may change.

## How lists are compared

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const names = ref(['a', 'b', 'c', 'd'])
</script>

<template><div id="list"><span v-for="name in names" :key="name">{{ name }}</span></div><button @click="names = ['d', 'a', 'b', 'c']">Move</button></template>
```

```text
> click Move
dabc moved: d
```

Only `d` was moved, although the positions of all changed. The order of actions:

1. skip the matching beginning and end;
2. remove the keys that no longer exist, create new ones;
3. among the rest find the longest increasing sequence of former positions, and do not touch these elements;
4. move the others.

Without keys Vue rewrites the content in order: fast for simple text and wrong for fields with input.

## Vapor Mode

A compilation mode without a virtual DOM: a template turns into direct operations with elements, and every expression into a separate effect. It is switched on for a component (`<script setup vapor>`) and works together with ordinary ones. The gain is memory and speed on pages with many components. The mode is a part of Vue 3.6.

> ⚠️ Verify: Vapor Mode is described by the notes to the preliminary releases of 3.6; the examples use Vue 3.5, which does not have it, so it was not run.

## Reference

| Tool | When |
|---|---|
| `v-once`, `v-memo` | constants; long lists |
| `KeepAlive` with `max` | keep the state of tabs |
| `shallowRef` | large data |
| `defineAsyncComponent`, `import()` | rare code |
| `hydrateOnVisible` and others (3.5) | postpone bringing server HTML to life |
| a functional component | many simple rows |
| `app.config.performance` | marks in Performance |
| `__VUE_OPTIONS_API__: false` | remove the Options API from the build |

## Gotchas

- **A key made of the number** forces updating the whole list on an insertion at the beginning.
- **`v-memo` inside `v-for`** has to be on the same element.
- **A slot without `:key`**: the content of a slot is rendered by the child component, but the data is read from the parent scope.
- **Reading sizes in a loop** (`offsetHeight` between writes) forces the browser to compute the layout every time.
- **`KeepAlive` without `max`** accumulates pages in memory.
- **Abstractions are not free:** a wrapper component for every row of a thousand is a thousand more instances.

## Interview questions

<details>
<summary>What is the virtual DOM?</summary>


A tree of descriptions in memory; the new one is compared with the former one, and only the differences get into the DOM.


</details>

<details>
<summary>How does rendering in Vue differ from React?</summary>


Only the component that read the data is updated; the template is compiled with hints about what can change.


</details>

<details>
<summary>What is `key` for?</summary>


To recognize an element between updates: to move it and not rewrite, and to keep its state.


</details>

<details>
<summary>When to use `v-memo`?</summary>


On large lists after a measurement, listing all the dependencies of a row.


</details>

<details>
<summary>How does `v-if` differ from `v-show` in speed?</summary>


`v-if` creates nothing extra but is expensive to switch; `v-show` creates at once and is cheap to switch.


</details>

<details>
<summary>How to show 100,000 rows?</summary>


A virtual list or splitting into pages, the data in a `shallowRef`.


</details>

<details>
<summary>How to reduce the first load?</summary>


Lazy routes and heavy components, checking the composition of the build, replacing large libraries.


</details>

<details>
<summary>What is Vapor Mode?</summary>


Compilation without a virtual DOM: the expressions of a template update their nodes directly.


</details>

<details>
<summary>Why do the constant parts of a template cost nothing on an update?</summary>


The compiler moves them out and does not include them in the list of changeable nodes of a block.


</details>

<details>
<summary>How to find the reason of a slow click?</summary>


A recording in Performance on the production build: computation, rendering or layout; then a targeted cure.


</details>

## Code review checklist

- A speed-up is confirmed by a measurement before and after.
- There are no heavy computations in the template.
- A ready flag is passed to a list row.
- Keys are permanent and unique.
- Long lists are limited.
- Rare screens are loaded lazily.
- A new library justifies its size.

## Related materials

- [12 · Reactivity internals](../12-reactivity-internals/overview.en.md)
- [React: performance](../../../react/modules/11-performance/overview.en.md)
- [Web platform: Web Vitals](../../../web-platform/modules/14-web-vitals/overview.en.md)

## Sources

- [Compiler-Informed Virtual DOM](https://vuejs.org/guide/extras/rendering-mechanism.html#compiler-informed-virtual-dom)
- [Vue Core releases](https://github.com/vuejs/core/releases)
- [patchFlags.ts](https://github.com/vuejs/core/blob/main/packages/shared/src/patchFlags.ts)
