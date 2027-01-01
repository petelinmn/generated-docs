---
title: "04 · Components: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Components: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [templates](../03-templates/overview.en.md) · **Time:** ~1 h

## What this module is about

A product card is needed in the catalog, in the favorites and in the recommendations. Copies of the markup in three places will diverge at the first edit. After the module the reader can:

- move a part of the page to a component and pass data to it;
- report an action to the parent;
- insert markup inside a component;
- make a field with `v-model`.

## The model: a manager and a worker

The parent is a manager: it keeps the data and gives the worker a card with a task (**props**). The worker does not rewrite the card but reports: "the customer clicked Buy" (an **event**). The decision and the change of the data belong to the manager.

```mermaid
flowchart TB
  P["App: products, inCart"] -->|"props: name, price, stock"| C["ProductCard"]
  C -->|"the event buy"| P
```

This is why it is always clear where to look for the cause of a change: at the owner of the data.

## Props and events

`src/components/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number; stock: number }>()
const emit = defineEmits<{ buy: [count: number] }>()
</script>

<template>
  <article>
    <h2>{{ name }}</h2>
    <p>{{ price }}</p>
    <button :disabled="stock === 0" @click="emit('buy', 1)">Buy</button>
  </article>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './components/ProductCard.vue'

const products = ref([
  { id: 1, name: 'Green tea', price: 250, stock: 2 },
  { id: 2, name: 'Cup', price: 90, stock: 0 },
])
const inCart = ref(0)

function buy(product: { stock: number }, count: number) {
  product.stock -= count
  inCart.value += count
}
</script>

<template>
  <p>In the cart: {{ inCart }}</p>
  <ProductCard
    v-for="product in products"
    :key="product.id"
    :name="product.name"
    :price="product.price"
    :stock="product.stock"
    @buy="(count) => buy(product, count)"
  />
</template>
```

```text
In the cart: 0
Green tea
250
(Buy)
Cup
90
(Buy, disabled)
> click Buy
> click Buy
In the cart: 2
Green tea
250
(Buy, disabled)
Cup
90
(Buy, disabled)
```

- `defineProps<{…}>()` lists the parameters with types. The function does not have to be imported: it is a hint for the compiler.
- `defineEmits` declares events and their data: `buy` comes with a number.
- The card knows nothing about the cart, so it suits the favorites too.
- After the second purchase the parent reduced `stock` to zero, and the button in the card became unavailable: the new props came by themselves.

The name of a component is written in PascalCase to tell it from HTML tags.

### Props must not be changed

`src/components/BadStepper.vue`:

```vue
<script setup lang="ts">
const props = defineProps<{ count: number }>()

function add() {
  // @ts-expect-error a prop is read-only
  props.count++
}
</script>

<template>
  <button @click="add">{{ count }}</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BadStepper from './components/BadStepper.vue'
</script>

<template>
  <BadStepper :count="1" />
</template>
```

```text
> click 1
[Vue warn] Set operation on key "count" failed: target is readonly. { count: 1 }
(1)
```

Vue warned and left the value as it was. TypeScript reports this already in the editor; here its error is suppressed on purpose. The wish to change has to be reported, with an event or through `v-model`.

## `v-model` on your own component

The pair "receive a value and report a new one" is found in every field. There is `defineModel` for it:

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

`count` inside the component is read and changed like a `ref`. On a write Vue sends an event, and `tea` of the parent changes.

## Slots

`src/components/BasePanel.vue`:

```vue
<script setup lang="ts">
defineProps<{ title: string }>()
</script>

<template>
  <section>
    <h2>{{ title }}</h2>
    <slot>Nothing here yet</slot>
    <footer v-if="$slots.footer"><slot name="footer" /></footer>
  </section>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import BasePanel from './components/BasePanel.vue'
</script>

<template>
  <BasePanel title="Cart">
    <p>Green tea × 2</p>
    <template #footer>
      <button>Checkout</button>
    </template>
  </BasePanel>
  <BasePanel title="Favorites" />
</template>
```

```text
Cart
Green tea × 2
(Checkout)
Favorites
Nothing here yet
```

- The markup between the tags gets to the place of `<slot>`. The text inside `<slot>` is a fallback.
- A named slot has a `name`; the parent writes `<template #footer>`.
- The content of a slot belongs to the parent and sees its variables.

## When to use it

**Suitable:** a repeating part of the interface; an independent part of a large page; a common frame: a window, a panel, a field.

**Not suitable, take something else:**

- logic is repeated without markup → a [composable](../../overview.en.md);
- data passes through many levels → `provide` and `inject` or [shared state](../../overview.en.md);
- a piece occurs once and is small → leave it in place.

| Way of linking | Direction | Example |
|---|---|---|
| props | down | the price to a card |
| an event | up | "Buy" was clicked |
| `v-model` | both ways | a field, a counter |
| a slot | markup down | the content of a window |

In [React](../../../react/modules/02-props-and-composition/overview.en.md) a function in props corresponds to an event, and `children` to a slot.

## Try it yourself

<details>
<summary>Forget to pass `price`. What happens?</summary>


The editor and `vue-tsc` show an error, there is a warning `Missing required prop` in the console and an empty place on the page.


</details>

<details>
<summary>Write `@Buy` or `@buy-now` for the event `buyNow`. Will it work?</summary>


`@buy-now` works: kebab-case corresponds to camelCase. `@Buy` for the event `buy` does not.


</details>

<details>
<summary>Insert content into the panel without `<template>` and a button with `#footer`. Is it possible?</summary>


Yes: everything without a name goes to the default slot. The example does this.


</details>

## Beginner mistakes

- ❌ `props.count++` → ✅ an event or `defineModel`.
- ❌ `count="5"` for a number → ✅ `:count="5"`.
- ❌ Passing a handler function through props → ✅ `defineEmits`.
- ❌ A component with twenty parameters → ✅ slots or a division.

## Summary

- Down go props, up go events, inside go slots.
- Only the owner changes the data.
- `defineModel` links a value both ways.

**Next:** how to run code when a component appears and how to extract common logic, in [module 05](../05-lifecycle-and-composables/overview.en.md).

## Related materials

- [03 · Templates](../03-templates/overview.en.md)
- [React: props and composition](../../../react/modules/02-props-and-composition/overview.en.md)

## Sources

- [Props](https://vuejs.org/guide/components/props.html)
- [Component Events](https://vuejs.org/guide/components/events.html)
- [Component v-model](https://vuejs.org/guide/components/v-model.html)
- [Slots](https://vuejs.org/guide/components/slots.html)
