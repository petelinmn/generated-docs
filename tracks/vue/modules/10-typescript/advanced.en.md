---
title: "10 · TypeScript: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [generics](../../../typescript/modules/06-generics/overview.en.md) · **Time:** ~1 h

## A generic component

A selection list for cities, products, people:

`src/SelectList.vue`:

```vue
<script setup lang="ts" generic="T extends { id: number }">
defineProps<{ items: T[]; label: (item: T) => string }>()
const selected = defineModel<T>()
</script>

<template>
  <ul>
    <li v-for="item in items" :key="item.id">
      <button :disabled="item.id === selected?.id" @click="selected = item">{{ label(item) }}</button>
    </li>
  </ul>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import SelectList from './SelectList.vue'

const cities = [
  { id: 1, name: 'Riga', zip: 'LV-1001' },
  { id: 2, name: 'Tartu', zip: '50050' },
]
const city = ref(cities[0])
</script>

<template>
  <SelectList v-model="city" :items="cities" :label="(item) => item.name" />
  <p>Zip: {{ city?.zip }}</p>
</template>
```

```text
• (Riga, disabled)
• (Tartu)
Zip: LV-1001
> click Tartu
• (Riga)
• (Tartu, disabled)
Zip: 50050
```

`generic="T extends { id: number }"` declares a type parameter. Vue infers it from `items`: in `label` the item is already a city, and a product cannot be passed to `v-model`. Without generics `any` would have to be written and the hints lost.

## Props that depend on each other

`src/AppLink.vue`:

```vue
<script setup lang="ts">
type Props = { text: string } & (
  | { kind: 'link'; href: string }
  | { kind: 'button'; disabled?: boolean }
)
const props = defineProps<Props>()
</script>

<template>
  <a v-if="props.kind === 'link'" :href="props.href">{{ text }}</a>
  <button v-else :disabled="props.disabled">{{ text }}</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import AppLink from './AppLink.vue'
</script>

<template>
  <AppLink kind="link" text="Catalog" href="/" />
  <AppLink kind="link" text="Cart" />
</template>
```

```text
src/App.vue(7,4): error TS2345: Argument of type '{ kind: "link"; text: string; }' is not assignable to parameter of type '((({ readonly text: string; readonly kind: "link"; readonly href: string; } | { readonly text: string; readonly kind: "button"; readonly disabled?: boolean | undefined; }) & VNodeProps) & AllowedComponentProps & ComponentCustomProps) & Record<...>'.
  Type '{ kind: "link"; text: string; }' is not assignable to type '{ readonly text: string; readonly kind: "link"; readonly href: string; } & VNodeProps & AllowedComponentProps & ComponentCustomProps & Record<...>'.
    Property 'href' is missing in type '{ kind: "link"; text: string; }' but required in type '{ readonly text: string; readonly kind: "link"; readonly href: string; }'.
```

A link requires `href`, a button has none. A discriminated union expresses this exactly, and a set of optional fields would allow senseless combinations. The template uses `props.kind`: this way TypeScript narrows the whole object.

## Slots

`src/DataTable.vue`:

```vue
<script setup lang="ts" generic="Row extends Record<string, unknown>">
defineProps<{ rows: Row[] }>()
defineSlots<{
  row(props: { row: Row; index: number }): unknown
  empty?(): unknown
}>()
</script>

<template>
  <slot v-if="!rows.length" name="empty">Nothing here</slot>
  <p v-for="(row, index) in rows" :key="index"><slot name="row" :row :index /></p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import DataTable from './DataTable.vue'

const orders = [{ number: 7, sum: 17 }, { number: 8, sum: 5 }]
</script>

<template>
  <DataTable :rows="orders">
    <template #row="{ row, index }">{{ index + 1 }}. Order {{ row.number }}: {{ row.sum.toFixed(2) }} €</template>
  </DataTable>
  <DataTable :rows="[]" />
</template>
```

```text
1. Order 7: 17.00 €
2. Order 8: 5.00 €
Nothing here
```

`defineSlots` describes what the content of a slot receives: in the template of the parent `row` has `number` and `sum`. At run time `defineSlots` does nothing.

## Types of a composable

`src/useStorage.ts`:

```ts
import { ref, toValue, watch, type MaybeRefOrGetter, type Ref } from 'vue'

export function useStorage<T>(key: MaybeRefOrGetter<string>, initial: T, check: (value: unknown) => value is T): Ref<T> {
  const read = (): T => {
    try {
      const value: unknown = JSON.parse(localStorage.getItem(toValue(key)) ?? 'null')
      return check(value) ? value : initial
    } catch {
      return initial
    }
  }
  const state = ref(read()) as Ref<T>
  watch(state, (value) => localStorage.setItem(toValue(key), JSON.stringify(value)), { deep: true })
  return state
}
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useStorage } from './useStorage'

const size = useStorage('size', 20, (value) => typeof value === 'number')
</script>

<template><button @click="size += 10">{{ size }} per page</button></template>
```

```text
(20 per page)
> click size
(30 per page)
30
```

- `MaybeRefOrGetter<string>` accepts a value, a `ref` or a function.
- What was read is `unknown`, and the caller gives the check: `value is T`. Since version 5.5 TypeScript infers such a predicate from `typeof value === 'number'` itself.
- `as Ref<T>` is needed because `ref` of a generic type returns `Ref<UnwrapRef<T>>`.

## Where types do not help

`src/ProductCard.vue`:

```vue
<script setup lang="ts">
defineProps<{ name: string; price: number }>()
</script>

<template><p>{{ name }}: {{ price.toFixed(2) }}</p></template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import ProductCard from './ProductCard.vue'

type Product = { name: string; price: number }
const product = ref<Product>()
fetch('/api/product')
  .then((response) => response.json())
  .then((data: Product) => { product.value = data })
  .catch(() => {})
</script>

<template><ProductCard v-if="product" v-bind="product" /></template>
```

```text
[Vue warn]: Invalid prop: type check failed for prop "price". Expected Number with value 0, got Null  at <ProductCard key=0 name="Tea" price=null >  at <App>
[Vue warn]: Unhandled error during execution of render function  at <ProductCard key=0 name="Tea" price=null >  at <App>
[Vue warn]: Unhandled error during execution of component update  at <App>
Cannot read properties of null (reading 'toFixed')
page: ""
```

The type promised a number, the server sent `null`: first a Vue warning about the props, then an error during rendering, and the page is empty. `(data: Product)` is not a check but the word of the developer. A schema is put at the boundary, see exercise 4.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `as` instead of checking data | a failure far from the cause | a schema at the boundary |
| a dozen optional props | impossible combinations | a union of variants |
| types copied from the server by hand | a mismatch | generation from OpenAPI |
| `!` after `find` | a crash on a missing item | an explicit branch |

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [TypeScript: generics](../../../typescript/modules/06-generics/overview.en.md)
- [TypeScript: errors and validation](../../../typescript/modules/13-errors-and-validation/overview.en.md)

## Sources

- [Generics](https://vuejs.org/api/sfc-script-setup.html#generics)
- [defineSlots](https://vuejs.org/api/sfc-script-setup.html#defineslots)
- [MaybeRefOrGetter](https://vuejs.org/api/utility-types.html#maybereforgetter)
