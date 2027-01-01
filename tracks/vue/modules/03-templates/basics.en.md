---
title: "03 · Templates: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Templates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [reactivity](../02-reactivity/overview.en.md) · **Time:** ~1 h

## What this module is about

A catalog is a list of cards. Some have a "Buy" button, others say "Sold out", the chosen one is highlighted, a click does something. After the module the reader can:

- show a part of the page by a condition;
- show a list and set `key` correctly;
- handle events and change the appearance by data.

## The model: a stamp with instructions

Ordinary HTML describes a finished print. A template is a stamp with instructions on it: "repeat for every product", "skip if out of stock". Such instructions are called **directives**: they are attributes with the prefix `v-`.

```mermaid
flowchart LR
  D["3 products"] --> F["v-for: repeat"]
  F --> I{"v-if: in stock?"}
  I -->|yes| B["a Buy button"]
  I -->|no| S["a text"]
```

Two directives are met so often that they got short forms: `:` instead of `v-bind:` and `@` instead of `v-on:`.

## A condition

```vue
<script setup lang="ts">
import { ref } from 'vue'

const stock = ref(7)
</script>

<template>
  <p v-if="stock === 0">Sold out</p>
  <p v-else-if="stock < 5">Only {{ stock }} left</p>
  <p v-else>In stock</p>

  <template v-if="stock > 0">
    <label>Quantity <input type="number" value="1"></label>
    <button @click="stock -= 4">Buy 4</button>
  </template>
</template>
```

```text
In stock
Quantity [1]
(Buy 4)
> click Buy 4
Only 3 left
Quantity [1]
(Buy 4)
```

- The first suitable branch works. `v-else-if` and `v-else` stand right after the element with `v-if`.
- `<template v-if>` joins several elements without an extra wrapper: the tag itself is not on the page.
- An element that did not pass the condition is not on the page at all.

## A list

```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const products = ref([
  { id: 1, name: 'Green tea', price: 250 },
  { id: 2, name: 'Black tea', price: 200 },
  { id: 3, name: 'Cup', price: 90 },
])
const onlyCheap = ref(false)
const shown = computed(() => products.value.filter((p) => !onlyCheap.value || p.price < 220))

function remove(id: number) {
  products.value = products.value.filter((product) => product.id !== id)
}
</script>

<template>
  <label><input v-model="onlyCheap" type="checkbox"> cheaper than 220</label>
  <ol>
    <li v-for="(product, index) in shown" :key="product.id">
      {{ index + 1 }}. {{ product.name }}, {{ product.price }}
      <button @click="remove(product.id)">Remove</button>
    </li>
  </ol>
  <p v-if="shown.length === 0">Nothing found</p>
</template>
```

```text
[ ] cheaper than 220
• 1. Green tea, 250 (Remove)
• 2. Black tea, 200 (Remove)
• 3. Cup, 90 (Remove)
> click cheaper than 220
• 1. Black tea, 200 (Remove)
• 2. Cup, 90 (Remove)
> click Remove
> click Remove
[x] cheaper than 220
Nothing found
```

- `v-for="(product, index) in shown"` gives a record and its number.
- The filter is moved to `computed`: the template only shows the ready result.
- `remove(product.id)` passes an argument to the handler.
- An empty list is a separate case, and it is worth telling the user about it.

### Why `key` is needed

`key` is the name of a record by which Vue recognizes it after the list has changed. If the row number is given, the names "slide":

```vue
<script setup lang="ts">
import { ref } from 'vue'

const products = ref(['Green tea', 'Cup'])
</script>

<template>
  <button @click="products.unshift('Teapot')">Add to the start</button>
  <p v-for="(product, index) in products" :key="index">
    {{ product }}: <input placeholder="note">
  </p>
</template>
```

```text
> type a gift
(Add to the start)
Green tea: [a gift]
Cup: […note]
> click Add to the start
(Add to the start)
Teapot: [a gift]
Green tea: […note]
Cup: […note]
```

The note "a gift" belonged to the tea and ended up at the teapot. On adding to the start the numbers shifted: Vue decided that the first paragraph remained the first and only its text changed. With `:key="product.id"` the field would move together with the product. So a key is an **identifier from the data**, always the same for a record.

## Classes and styles

```vue
<script setup lang="ts">
import { ref } from 'vue'

const selected = ref(false)
const discount = 30
</script>

<template>
  <button
    class="card"
    :class="{ selected, sale: discount > 20 }"
    :style="{ width: discount + '%' }"
    @click="selected = !selected"
  >
    Green tea
  </button>
</template>
```

```text
<button class="card sale" style="width: 30%;"> Green tea </button>
> click Green tea
<button class="card selected sale" style="width: 30%;"> Green tea </button>
```

In the object the key is the name of a class, the value is whether it is on. The ordinary `class` remains. The names of style properties are written in camelCase: `fontSize`.

## Events

```vue
<script setup lang="ts">
import { ref } from 'vue'

const log = ref<string[]>([])

function search(event: Event) {
  const input = event.target as HTMLInputElement
  log.value.push(`input: ${input.value}`)
}
</script>

<template>
  <form @submit.prevent="log.push('submitted')">
    <input @input="search" @keydown.esc="log.push('escape')">
    <button>Find</button>
  </form>
  <p>{{ log.join(', ') }}</p>
</template>
```

```text
> type tea
> press Escape
> submit
input: tea, escape, submitted
```

- `@input="search"`: the name of a function is passed, and it receives the event.
- `@submit.prevent`: with the modifier `prevent` the browser does not reload the page.
- `@keydown.esc` works only for the needed key.

## When to use it

**Suitable:** simple conditions, lists, binding events right in the markup.

**Not suitable, take something else:**

- a long expression in the template → a `computed` with a clear name;
- `v-for` together with `v-if` on one element → filter in advance in `computed`;
- a repeating piece of markup → a [component](../../overview.en.md).

| | `v-if` | `v-show` |
|---|---|---|
| When hidden | there is no element | `display: none` |
| The first show | cheaper if hidden | always created |
| Switching | more expensive | cheap |
| The state inside | is lost | is kept |

## Try it yourself

<details>
<summary>In the example with the list and notes set `:key="product"`. What changes?</summary>


The note stays with the tea: every product has its own name string. But equal names would give equal keys, so `id` is more reliable.


</details>

<details>
<summary>Write `@click="remove"` instead of `@click="remove(product.id)"`. What does the function receive?</summary>


The event object. No product is removed, and the type check reports an error.


</details>

<details>
<summary>Remove `.prevent` from the form. What happens?</summary>


The browser sends the form and reloads the page: all the state is lost.


</details>

## Beginner mistakes

- ❌ `:key="index"` → ✅ `:key="item.id"`.
- ❌ `v-if` and `v-for` on one element → ✅ a filter in `computed`.
- ❌ `@click="add()"` to pass the event → ✅ `@click="add"` or `add($event)`.
- ❌ Assembling a string of classes by hand → ✅ an object in `:class`.

## Summary

- `v-if` is a condition, `v-for` is a list, `@` is an event, `:` is a binding.
- `key` links an element to a record, not to a place.
- The simple things are in the template, the rest is in `computed`.

**Next:** a card is repeated on three pages, and how to make a part of it is in [module 04](../04-components/overview.en.md).

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [React: lists and keys](../../../react/modules/04-lists-and-keys/overview.en.md)

## Sources

- [Conditional Rendering](https://vuejs.org/guide/essentials/conditional.html)
- [List Rendering](https://vuejs.org/guide/essentials/list.html)
- [Event Handling](https://vuejs.org/guide/essentials/event-handling.html)
- [Class and Style Bindings](https://vuejs.org/guide/essentials/class-and-style.html)
