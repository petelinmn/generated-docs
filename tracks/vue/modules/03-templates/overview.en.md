---
title: "03 · Templates"
lang: en
track: vue
kind: module
doc: overview
slug: 03-templates
part: 1
levels: [1, 2, 3, 4]
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Templates

🌐 [Русский](overview.ru.md) · **English**

> Directives are attributes with the prefix `v-`: show by a condition, repeat for a list, bind to data, handle an event.

## In brief

The module is about the template language: conditions, lists, events, classes and styles, everything a product catalog is assembled from.

## Key ideas

- `v-if` creates and removes an element, `v-show` only hides it.
- `v-for` repeats an element; `:key` is a stable identifier of a record, not its number.
- `@event.modifier` replaces `preventDefault` and key checks.
- `:class` and `:style` accept objects.
- Complex logic is moved from the template to `computed`.

## Minimal example

```vue
<script setup lang="ts">
const products = [
  { id: 1, name: 'Green tea', stock: 7 },
  { id: 2, name: 'Cup', stock: 0 },
]
</script>

<template>
  <ul>
    <li v-for="product in products" :key="product.id">
      {{ product.name }}
      <strong v-if="product.stock === 0">sold out</strong>
    </li>
  </ul>
</template>
```

```text
• Green tea
• Cup sold out
```

## When to use it and when not

| Task | Tool |
|---|---|
| show or remove a part of the page | `v-if` |
| switch visibility often | `v-show` |
| a list | `v-for` with `:key` |
| show ready HTML from your own system | `v-html` |
| filter and sort | `computed`, not the template |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `v-if`, `v-for` and `key`, events, classes and styles |
| [2. Advanced](advanced.en.md) | modifiers, `v-show`, `v-html`, custom directives, dynamic names |
| [3. Expert](expert.en.md) | a reference of directives, what `key` does, `v-memo`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 03-templates level 5` |
| 6. Tests | not created yet — `/learn vue 03-templates level 6` |

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [React: lists and keys](../../../react/modules/04-lists-and-keys/overview.en.md)
