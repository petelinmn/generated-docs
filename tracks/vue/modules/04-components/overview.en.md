---
title: "04 · Components"
lang: en
track: vue
kind: module
doc: overview
slug: 04-components
part: 1
levels: [1, 2, 3, 4]
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Components

🌐 [Русский](overview.ru.md) · **English**

> Data goes down through props, messages go up through events, markup goes inside through slots.

## In brief

The module is about dividing a page into components and linking them: parameters, events, content, a two-way link.

## Key ideas

- Props are read-only: the data is changed by its owner.
- A child component reports what happened with an event.
- A slot is a place where the parent inserts its markup.
- `defineModel` gives a component `v-model`.
- A component is extracted for repetition or clarity, not because of size.

## Minimal example

`src/components/QuantityStepper.vue`:

```vue
<script setup lang="ts">
const count = defineModel<number>({ required: true })
</script>

<template>
  <button :disabled="count <= 1" @click="count--">−</button>
  {{ count }}
  <button @click="count++">+</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import QuantityStepper from './components/QuantityStepper.vue'

const tea = ref(1)
</script>

<template>
  <QuantityStepper v-model="tea" />
  <p>To pay: {{ tea * 250 }}</p>
</template>
```

```text
(−, disabled) 1 (+)
To pay: 250
> click +
> click +
(−) 3 (+)
To pay: 750
```

## When to use it and when not

| Task | Tool |
|---|---|
| pass data down | props |
| report an action | an event |
| a field or a switch | `v-model` |
| a frame around any content | a slot |
| data is needed five levels below | `provide` or Pinia |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | props, events, slots, `v-model` on a component |
| [2. Advanced](advanced.en.md) | checks and defaults, attributes, slots with data, `defineModel` |
| [3. Expert](expert.en.md) | reference, `KeepAlive`, `Teleport`, async components, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn vue 04-components level 5` |
| 6. Tests | not created yet — `/learn vue 04-components level 6` |

## Related materials

- [03 · Templates](../03-templates/overview.en.md)
- [React: props and composition](../../../react/modules/02-props-and-composition/overview.en.md)
