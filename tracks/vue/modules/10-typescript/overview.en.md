---
title: "10 · TypeScript"
lang: en
track: vue
kind: module
doc: overview
slug: 10-typescript
part: 2
levels: [1, 2, 3, 4]
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript

🌐 [Русский](overview.ru.md) · **English**

> The types of props and events are the contract of a component. `vue-tsc` checks it in templates too.

## In brief

The module is about types in Vue: props, events, references to elements, generic components and the limits of what types guarantee.

## Key ideas

- `defineProps<…>()` and `defineEmits<…>()` describe a component with one type.
- `ref` and `computed` usually infer the type themselves; an explicit one is needed for empty and compound values.
- `generic` makes a list or a table suitable for any data.
- Vite does not check types, `vue-tsc` does.
- Types do not check data from outside: a schema is needed.

## Minimal example

`src/App.vue`:

```vue
<script setup lang="ts">
const { name, price = 0 } = defineProps<{ name: string; price?: number }>()
const emit = defineEmits<{ buy: [count: number] }>()
</script>

<template><button @click="emit('buy', 1)">{{ name }}, {{ price }} €</button></template>
```

## When to use it and when not

| Case | Advice |
|---|---|
| an application that will be maintained | TypeScript from the start |
| a component library | required: types are a part of the documentation |
| a widget for one page | possible without it |
| an old JavaScript project | convert file by file |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | types of props, events, data and elements |
| [2. Advanced](advanced.en.md) | generic components, variants of props, slots, types of composables |
| [3. Expert](expert.en.md) | how templates are checked, configuration, type tools, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 10-typescript level 5` |
| 6. Tests | not created yet — `/learn vue 10-typescript level 6` |

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [TypeScript: generics](../../../typescript/modules/06-generics/overview.en.md)
- [TypeScript: errors and validation](../../../typescript/modules/13-errors-and-validation/overview.en.md)
