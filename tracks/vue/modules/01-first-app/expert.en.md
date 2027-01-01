---
title: "01 · The first application: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · The first application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What a component turns into

The browser does not know `.vue` files. The plugin `@vitejs/plugin-vue` passes them to the compiler. It can be called by hand in the project folder: `node compile.ts`.

`compile.ts`:

```ts
import { compileScript, parse } from 'vue/compiler-sfc'

const source = `<script setup>
import { ref } from 'vue'
const count = ref(0)
</script>
<template><button @click="count++">In the cart: {{ count }}</button></template>`

const { descriptor } = parse(source, { filename: 'App.vue' })
const result = compileScript(descriptor, { id: 'app', inlineTemplate: true })
console.log(result.content)
```

```text
import { toDisplayString as _toDisplayString, openBlock as _openBlock, createElementBlock as _createElementBlock } from "vue"

import { ref } from 'vue'

export default {
  __name: 'App',
  setup(__props) {

const count = ref(0)

return (_ctx, _cache) => {
  return (_openBlock(), _createElementBlock("button", {
    onClick: _cache[0] || (_cache[0] = $event => (count.value++))
  }, "In the cart: " + _toDisplayString(count.value), 1 /* TEXT */))
}
}

}
```

- `<script setup>` became the function `setup`, which Vue calls once per instance.
- The template became a function that returns a description of elements (the virtual DOM). Vue calls it at every update.
- `count` in the template turned into `count.value`: this is why `.value` is not written there.
- The number `1` at the end is a hint of the compiler: "only the text changes", the rest is not compared at an update. More in [module 13](../13-rendering-and-performance/overview.en.md).
- The handler is saved in `_cache` so that it is not created again.

## How `scoped` works

`scoped.ts`:

```ts
import { compileStyle } from 'vue/compiler-sfc'

const style = (source: string) =>
  compileStyle({ source, filename: 'App.vue', id: 'data-v-7ba5bd90', scoped: true }).code

console.log(style('h1 { color: green }'))
console.log(style('.card :deep(p) { margin: 0 }'))
console.log(style(':slotted(a) { color: red }'))
```

```text
h1[data-v-7ba5bd90] { color: green
}
.card[data-v-7ba5bd90] p { margin: 0
}
a[data-v-7ba5bd90-s] { color: red
}
```

Every element of the component gets an attribute `data-v-…`, and the same attribute is added to the selector. The style does not go outside, but the root element of a child component is available to the parent. `:deep()` penetrates deeper, `:slotted()` goes into the content of a slot. There are other options too: `<style module>` with the `$style` object, `v-bind(color)` right in CSS.

## Builds of Vue

| File | Where it is used |
|---|---|
| `vue.runtime.esm-bundler.js` | by default in a project with Vite: without the template compiler |
| `vue.esm-bundler.js` | if templates come as a string `template: '…'` |
| `vue.esm-browser.prod.js` | a page without a build, modules |
| `vue.global.prod.js` | a page without a build, a `<script>` tag |
| `vue.cjs.js` | Node.js, server rendering |

A string template with the ordinary build gives an empty page and the warning `runtime compilation is not supported`.

The flags `__VUE_OPTIONS_API__`, `__VUE_PROD_DEVTOOLS__`, `__VUE_PROD_HYDRATION_MISMATCH_DETAILS__` are set in `define` of the bundler. The first with the value `false` removes the Options API code, if libraries do not use it either.

## The Options API

The same component in the earlier style, which is often met in existing projects:

```vue
<script>
export default {
  data() {
    return { count: 0 }
  },
  computed: {
    label() {
      return `In the cart: ${this.count}`
    },
  },
  methods: {
    add() {
      this.count++
    },
  },
}
</script>

<template>
  <button @click="add">{{ label }}</button>
</template>
```

```text
(In the cart: 0)
> click In the cart: 0
(In the cart: 1)
```

| | Composition API | Options API |
|---|---|---|
| Organization | code by tasks | code by kinds: `data`, `methods` |
| Access | variables | `this` |
| Reuse | functions (composables) | mixins, with name conflicts |
| TypeScript | type inference without effort | `defineComponent` is needed |

The Options API is not deprecated and works on top of the same mechanism. For new projects the documentation recommends the Composition API with `<script setup>`.

## Versions

Vue 3 was released in 2020, Vue 2 has not been supported since December 31, 2023. Vue 3.6 prepares a new reactivity system and the **Vapor** mode, a compilation without the virtual DOM; at the end of 2026 it is a release candidate.

> ⚠️ Check: the state of Vue 3.6 changes; look at the list of releases before using it.

## Gotchas

```vue
<script setup lang="ts">
const price = undefined
const cart = { tea: 2 }
const html = '<b>bold</b>'
</script>

<template>
  <p>price: "{{ price }}"</p>
  <p>{{ cart }}</p>
  <p>{{ html }}</p>
  <p>{{ typeof window }}</p>
</template>
```

```text
[Vue warn]: Property "window" was accessed during render but is not defined on instance.  at <App>
price: ""
{ "tea": 2 }
<b>bold</b>
undefined
```

- `undefined` and `null` are shown as an empty string, so a typo in the data is not noticeable.
- An object is shown as JSON.
- Markup from a string is not executed; for it there is `v-html` with an [XSS risk](../../overview.en.md).
- A template does not see all global objects: `Math`, `Date`, `JSON` are available, `window` is not.

## Interview questions

<details>
<summary>What is an SFC?</summary>


A single-file component: logic, a template and styles in one `.vue`. It is compiled to an ordinary JavaScript module.


</details>

<details>
<summary>How does `<script setup>` differ from `setup()`?</summary>


It is a shortened form: `return` and the registration of components are not needed, `defineProps` and `defineEmits` work, the template is compiled inside `setup`. The instance is closed from outside by default.


</details>

<details>
<summary>How many times is the code in `<script setup>` executed?</summary>


Once for every component instance. Code needed once per module is put into an ordinary `<script>` next to it.


</details>

<details>
<summary>Why is `.value` not needed in a template?</summary>


The compiler and the context proxy unwrap top-level refs.


</details>

<details>
<summary>Why does Vite start so fast?</summary>


In development it gives source modules at the request of the browser, and the dependencies are bundled in advance. The whole application does not have to be built before the start.


</details>

<details>
<summary>How does `scoped` work?</summary>


The attribute `data-v-…` on elements and in selectors. It is isolation at build time, not Shadow DOM.


</details>

<details>
<summary>What happens to `{{ userInput }}` if there is a `<script>` in it?</summary>


The text is shown: the value is inserted as a text node.


</details>

<details>
<summary>Where to catch all the errors of an application?</summary>


`app.config.errorHandler` for errors inside Vue, `error` and `unhandledrejection` of `window` for the others.


</details>

<details>
<summary>The Composition API or the Options API?</summary>


For new code the Composition API: logic by tasks, composables, types. They can be mixed in one project.


</details>

<details>
<summary>Why is an environment variable not visible in the code?</summary>


There is no `VITE_` prefix, or the server was not restarted after changing `.env`.


</details>

## Code review checklist

- The page is changed through data, not through `document`.
- The styles of a component are `scoped` or modules.
- There are no secrets in `VITE_…`.
- CI runs `vue-tsc`, not only the build.
- An error handler is connected.
- The Options API and the Composition API are not mixed in one component without a reason.

## Related materials

- [React: components and JSX](../../../react/modules/01-components-and-jsx/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)

## Sources

- [script setup](https://vuejs.org/api/sfc-script-setup.html)
- [SFC CSS Features](https://vuejs.org/api/sfc-css-features.html)
- [Compile-Time Flags](https://vuejs.org/api/compile-time-flags.html)
- [Vue releases](https://github.com/vuejs/core/releases)
