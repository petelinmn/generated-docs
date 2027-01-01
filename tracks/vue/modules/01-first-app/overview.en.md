---
title: "01 · The first application"
lang: en
track: vue
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4]
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · The first application

🌐 [Русский](overview.ru.md) · **English**

> A Vue component is a file with three parts: data and logic, markup, styles. When the data changes, Vue updates the page itself.

## In brief

The module is about creating a project, what a single-file component consists of and how to link data with markup.

## Key ideas

- A project is created by the command `npm create vue@latest`, the pages are built by Vite.
- A single-file component is a `.vue` file: `<script setup>`, `<template>`, `<style scoped>`.
- `{{ }}` shows a value, `:attribute` binds an attribute, `@event` runs code.
- For the page to update, data is kept in a `ref`.
- A large page is assembled from small components.

## Minimal example

```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(0)
</script>

<template>
  <button @click="count++">In the cart: {{ count }}</button>
</template>
```

```text
(In the cart: 0)
> click In the cart: 0
(In the cart: 1)
```

## When to use it and when not

| Task | Choice |
|---|---|
| an interactive application: a shop, an account, an editor | Vue |
| a little interactivity on a ready page | Vue without a build, Alpine.js |
| a static site of texts | VitePress, Astro |
| pages for search engines are needed | Nuxt |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a project, a single-file component, showing data, an event |
| [2. Advanced](advanced.en.md) | the structure of a project, settings, environment variables, Vue without a build |
| [3. Expert](expert.en.md) | what a component compiles to, builds of Vue, the Options API, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 01-first-app level 5` |
| 6. Tests | not created yet — `/learn vue 01-first-app level 6` |

## Related materials

- [React: components and JSX](../../../react/modules/01-components-and-jsx/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
