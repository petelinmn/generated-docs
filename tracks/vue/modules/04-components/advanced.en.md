---
title: "04 · Components: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Components: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Defaults and checks

`src/components/PriceTag.vue`:

```vue
<script setup lang="ts">
const { currency = 'RUB', tags = [] } = defineProps<{
  amount: number
  currency?: string
  tags?: string[]
  large?: boolean
}>()
</script>

<template>
  <p>{{ amount }} {{ currency }}, tags: {{ tags.length }}, large: {{ large }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import PriceTag from './components/PriceTag.vue'

const fromServer: any = { amount: '250' }
</script>

<template>
  <PriceTag :amount="250" />
  <PriceTag :amount="90" currency="USD" large />
  <PriceTag :amount="fromServer.amount" />
</template>
```

```text
[Vue warn]: Invalid prop: type check failed for prop "amount". Expected Number with value 250, got String with value "250".  at <PriceTag amount="250" >  at <App>
250 RUB, tags: 0, large: false
90 USD, tags: 0, large: true
250 RUB, tags: 0, large: false
```

- Since Vue 3.5 destructuring of `defineProps` stays reactive, and `=` sets a default.
- A boolean parameter without a value is `false`, not `undefined`.
- The third case: a string came from the server. TypeScript was deceived through `any`, but Vue checked the value in development and warned.

A destructured name is wrapped in `watch` and when passed to a function: `watch(() => currency, …)`.

Rules more complex than a type are written as an object: `defineProps({ size: { type: Number, validator: (v) => v > 0 } })`.

## Attributes absent from props

`src/components/BaseField.vue`:

```vue
<script setup lang="ts">
defineOptions({ inheritAttrs: false })
defineProps<{ label: string }>()
const text = defineModel<string>()
</script>

<template>
  <label>
    {{ label }}
    <input v-model="text" v-bind="$attrs">
  </label>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import BaseField from './components/BaseField.vue'

const phone = ref('')
</script>

<template>
  <BaseField v-model="phone" label="Phone" type="tel" maxlength="12" class="wide" />
</template>
```

```text
<label>Phone <input type="tel" maxlength="12" class="wide"></label>
```

Everything not declared in props and events (`class`, `type`, `maxlength`, `@click`) goes to the root element. If a field is wrapped in a `label`, the field needs the attributes: `inheritAttrs: false` turns the transfer off, `v-bind="$attrs"` puts them in place.

## Slots with data

`src/components/DataList.vue`:

```vue
<script setup lang="ts" generic="T extends { id: number }">
defineProps<{ items: T[] }>()
defineSlots<{
  default(props: { item: T; index: number }): unknown
  empty(): unknown
}>()
</script>

<template>
  <slot v-if="items.length === 0" name="empty" />
  <ul v-else>
    <li v-for="(item, index) in items" :key="item.id">
      <slot :item="item" :index="index" />
    </li>
  </ul>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import DataList from './components/DataList.vue'

const products = [{ id: 1, name: 'Green tea' }, { id: 2, name: 'Cup' }]
</script>

<template>
  <DataList :items="products" v-slot="{ item, index }">
    {{ index + 1 }}) {{ item.name }}
  </DataList>
  <DataList :items="[]">
    <template #empty>No orders</template>
  </DataList>
</template>
```

```text
• 1) Green tea
• 2) Cup
No orders
```

The component gives `item` and `index` to the slot, the parent decides how to show them. `generic` keeps the type: the editor knows that `item` has a `name`. Tables, lists and drop-down menus are built this way.

## Several `v-model` and a conversion

`src/components/PriceRange.vue`:

```vue
<script setup lang="ts">
const from = defineModel<number>('from', { default: 0 })
const [to, modifiers] = defineModel<number, 'round'>('to', {
  default: 1000,
  set: (value) => (modifiers.round ? Math.round(value / 100) * 100 : value),
})
</script>

<template>
  <input v-model.number="from">
  <input v-model.number="to">
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import PriceRange from './components/PriceRange.vue'

const from = ref(100)
const to = ref(500)
</script>

<template>
  <PriceRange v-model:from="from" v-model:to.round="to" />
  <p>{{ from }} to {{ to }}</p>
</template>
```

```text
> type 150
> type 680
150 to 700
```

The name after the colon tells the models apart, `set` converts what is written, the modifier `.round` turns rounding on.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| changing a field of an object from props | the parent changes unnoticed | an event |
| `default: []` in the object form | a compilation error | `default: () => []` |
| `defineModel({ default: 1 })` and `undefined` at the parent | the values diverge | set the value at the parent |
| `class` on a component with two roots | the class is lost with a warning | `v-bind="$attrs"` |

## Related materials

- [03 · Templates](../03-templates/overview.en.md)
- [React: props and composition](../../../react/modules/02-props-and-composition/overview.en.md)

## Sources

- [Props: Validation](https://vuejs.org/guide/components/props.html#prop-validation)
- [Fallthrough Attributes](https://vuejs.org/guide/components/attrs.html)
- [Scoped Slots](https://vuejs.org/guide/components/slots.html#scoped-slots)
