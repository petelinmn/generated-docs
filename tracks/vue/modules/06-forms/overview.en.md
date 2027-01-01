---
title: "06 · Forms"
lang: en
track: vue
kind: module
doc: overview
slug: 06-forms
part: 2
levels: [1, 2, 3, 4]
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# 06 · Forms

🌐 [Русский](overview.ru.md) · **English**

> `v-model` links a field with data. Errors are a `computed` of the data, and a check on the server is always required.

## In brief

The module is about forms: fields of different kinds, checking input, sending, server errors and convenience for the user.

## Key ideas

- The data of a form lies in one object, errors are derived from it.
- An error is shown after leaving a field or trying to send, not at once.
- Complex rules are convenient to describe with a schema.
- During sending the button is unavailable, the input is not lost.
- A check in the browser is convenience, on the server it is protection.

## Minimal example

```vue
<script setup lang="ts">
import { ref } from 'vue'

const name = ref('')
</script>

<template>
  <input v-model="name" placeholder="Name">
  <p>Hello, {{ name || 'guest' }}!</p>
</template>
```

```text
[…Name]
Hello, guest!
> type Ann
[Ann]
Hello, Ann!
```

## When to use it and when not

| Task | Tool |
|---|---|
| one or two fields | `v-model` and `computed` |
| a dozen fields with related rules | a Zod schema |
| many large forms, your own components | VeeValidate, FormKit |
| simple rules without state | HTML attributes: `required`, `type` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `v-model` on fields, checking input, sending |
| [2. Advanced](advanced.en.md) | a Zod schema, server errors, lists of fields, files |
| [3. Expert](expert.en.md) | how `v-model` works, accessibility, libraries, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 06-forms level 5` |
| 6. Tests | not created yet — `/learn vue 06-forms level 6` |

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [React: forms](../../../react/modules/05-forms/overview.en.md)
