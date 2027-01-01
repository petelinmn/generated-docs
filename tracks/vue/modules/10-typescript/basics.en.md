---
title: "10 · TypeScript: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [components](../04-components/overview.en.md), [the basics of types](../../../typescript/modules/02-basic-types/overview.en.md) · **Time:** ~50 min

## What this module is about

A product card was given the price as a string, an event was renamed but the listener stayed the same. Without types a customer finds this. After the module the reader can:

- describe props and events with types;
- set the type of data where it is not inferred;
- run the check and understand its messages.

## The model: a socket

The type of props is the shape of a socket. A plug of another shape does not fit, and this is visible during the build and not after switching on. But a socket checks the shape and not the voltage: it does not know what exactly comes along the wire from the server.

```mermaid
flowchart LR
  P["the parent: :product, @buy"] --> T{"vue-tsc compares with defineProps and defineEmits"}
  T -->|matches| OK["the build"]
  T -->|no| E["an error with a line number"]
```

## A card with types

`src/product.ts`:

```ts
export type Product = {
  id: number
  name: string
  price: number
  tag?: 'new' | 'sale'
}
```

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
import type { Product } from './product'

const { product, currency = '€' } = defineProps<{ product: Product; currency?: string }>()
const emit = defineEmits<{ buy: [id: number, count: number] }>()
</script>

<template>
  <p>
    {{ product.name }}, {{ product.price }} {{ currency }}
    <b v-if="product.tag">{{ product.tag }}</b>
    <button @click="emit('buy', product.id, 1)">Buy</button>
  </p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'
import type { Product } from './product'
import ProductCard from './ProductCard.vue'

const products: Product[] = [
  { id: 1, name: 'Tea', price: 5, tag: 'new' },
  { id: 2, name: 'Cup', price: 12 },
]
const cart = ref<Product[]>([])
const total = computed(() => cart.value.reduce((sum, item) => sum + item.price, 0))

function add(id: number, count: number) {
  const product = products.find((item) => item.id === id)
  if (product) cart.value.push(...Array<Product>(count).fill(product))
}
</script>

<template>
  <ProductCard v-for="item in products" :key="item.id" :product="item" @buy="add" />
  <p>Total: {{ total }} €</p>
</template>
```

```text
Tea, 5 € new (Buy)
Cup, 12 € (Buy)
Total: 0 €
> click Buy
Tea, 5 € new (Buy)
Cup, 12 € (Buy)
Total: 12 €
```

- `Product` is described once and used everywhere. `import type` disappears in the build.
- `tag?: 'new' | 'sale'` is an optional field with two allowed values.
- `currency = '€'` is a default value; inside, `currency` is definitely a string.
- `buy: [id: number, count: number]` is the name of the event and its data.
- `ref<Product[]>([])`: the type is given because it cannot be inferred from an empty array. For `total` it is inferred by itself.
- `find` may find nothing, so without `if (product)` the code does not pass the check.

## What the check finds

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number }>()
defineEmits<{ buy: [count: number] }>()
</script>

<template><p>{{ name.toUpperCase() }}: {{ price.toUpperCase() }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './ProductCard.vue'

const count = ref(1)
count.value = 'two'
const add = (text: string) => console.log(text)
</script>

<template>
  <ProductCard name="Tea" price="5" @buy="add" />
  <ProductCard name="Cup" />
</template>
```

```text
src/App.vue(6,1): error TS2322: Type 'string' is not assignable to type 'number'.
src/App.vue(11,27): error TS2322: Type 'string' is not assignable to type 'number'.
src/App.vue(11,38): error TS2322: Type '(text: string) => void' is not assignable to type '(count: number) => any'.
  Types of parameters 'text' and 'count' are incompatible.
    Type 'number' is not assignable to type 'string'.
src/App.vue(12,4): error TS2345: Argument of type '{ name: string; }' is not assignable to parameter of type '{ readonly name: string; readonly price: number; readonly onBuy?: ((count: number) => any) | undefined; } & VNodeProps & AllowedComponentProps & ComponentCustomProps & Record<...>'.
  Property 'price' is missing in type '{ name: string; }' but required in type '{ readonly name: string; readonly price: number; readonly onBuy?: ((count: number) => any) | undefined; }'.
src/ProductCard.vue(6,49): error TS2339: Property 'toUpperCase' does not exist on type 'number'.
```

Five errors, and four of them are in the templates:

- in the code a string was assigned to a number;
- the handler waits for a text, and the event passes a number;
- `price="5"` is a string: a number needs `:price="5"`;
- the second card has no required price;
- a number has no `toUpperCase`.

The browser and Vite would show such a page without objections: the bundler just removes the types. The check is run separately: `npm run type-check` (`vue-tsc` inside), on the build server too. The editor needs the extension Vue (Official).

## Elements and browser events

```vue
<script setup lang="ts">
import { nextTick, ref, useTemplateRef } from 'vue'

const text = ref('')
const input = useTemplateRef('field')

function onInput(event: Event) {
  text.value = (event.target as HTMLInputElement).value
}
async function reset() {
  text.value = ''
  await nextTick()
  input.value?.focus()
}
</script>

<template>
  <input ref="field" :value="text" @input="onInput">
  <button @click="reset">Clear</button>
</template>
```

```text
> type tea
[tea] (Clear)
> click Clear
[] (Clear)
focused: input
```

- `useTemplateRef('field')` knows by itself that this is an `<input>`. Before it appears on the page there is `null`, hence `?.`.
- `event.target` has a general type: the value of a field needs the clarification `as HTMLInputElement`. More often `v-model` is enough.

## When to use it

**Suitable:** any application that lives longer than a month; a library; work in a team.

**Not suitable, take something else:** a page without a build → JavaScript with JSDoc hints.

| | TypeScript | JavaScript and JSDoc | Checking props at run time |
|---|---|---|---|
| When it finds | during the build | in the editor | in the browser during development |
| Templates | yes, `vue-tsc` | partly | only props |
| Server data | no | no | yes, but only a warning |

## Try it yourself

<details>
<summary>Add a required field `stock` to `Product`. What does the check show?</summary>


Errors at both products in the array: the field is not set. This is how types find all the places to edit.


</details>

<details>
<summary>Write `emit('bought', 1)`. What happens?</summary>


An error: there is no such event in `defineEmits`.


</details>

<details>
<summary>Run `npm run dev` with a type error. Does the page open?</summary>


Yes: Vite does not check types.


</details>

## Beginner mistakes

- ❌ `any` to silence it → ✅ an exact type or `unknown` with a check.
- ❌ `price="5"` for a number → ✅ `:price="5"`.
- ❌ `ref([])` without a type → ✅ `ref<Product[]>([])`.
- ❌ A check only in the editor → ✅ `vue-tsc` in the build.

## Summary

- Props and events are a typed contract.
- Empty values need an explicit type.
- `vue-tsc` checks, not Vite.

**Next:** types do not tell whether a total is right. Tests check this, in [module 11](../11-testing/overview.en.md).

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [TypeScript: generics](../../../typescript/modules/06-generics/overview.en.md)
- [TypeScript: errors and validation](../../../typescript/modules/13-errors-and-validation/overview.en.md)

## Sources

- [TypeScript with Composition API](https://vuejs.org/guide/typescript/composition-api.html)
- [Using Vue with TypeScript](https://vuejs.org/guide/typescript/overview.html)
