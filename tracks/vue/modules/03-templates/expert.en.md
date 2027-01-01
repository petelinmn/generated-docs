---
title: "03 · Templates: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Templates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## A reference of directives

| Directive | Purpose |
|---|---|
| `v-text`, `v-html` | text or HTML as a whole instead of the content |
| `v-show` | visibility through `display` |
| `v-if`, `v-else-if`, `v-else` | creation and removal |
| `v-for` | an array, an object, a number, a string, any iterable |
| `v-on` (`@`) | an event; an object `v-on="{ click: f }"` |
| `v-bind` (`:`) | an attribute; the modifiers `.prop`, `.attr`, `.camel`; the short form `:id` for `:id="id"` |
| `v-model` | a two-way link, [module 06](../06-forms/overview.en.md) |
| `v-slot` (`#`) | the content of a slot |
| `v-pre` | do not compile the content |
| `v-once` | show once |
| `v-memo` | do not update while the list of values is the same |
| `v-cloak` | hide until compiled; needed without a build |

If `v-if` and `v-for` stand on one element, `v-if` has priority and does not see the loop variable.

## What `key` does

On updating a list Vue compares the keys: it moves matching elements, removes those that disappeared, creates new ones. Without a key elements are updated in place. A key is useful outside a list too, to force an element to be created again:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const client = ref(1)
</script>

<template>
  <button @click="client++">Next client</button>
  <p>same element: <input class="a"></p>
  <p>new element: <input :key="client" class="b"></p>
</template>
```

```text
> type Ann
> type Ann
(Next client)
same element: [Ann]
new element: [Ann]
> click Next client
(Next client)
same element: [Ann]
new element: []
```

The field with a key was cleared: a change of the key means "this is another element". This is how a form is reset on moving to another client.

## `v-memo`

```vue
<script setup lang="ts">
import { ref } from 'vue'

const rows = ref(Array.from({ length: 3 }, (_, i) => ({ id: i, name: `Product ${i}` })))
const selected = ref(0)
const draws: Record<string, number> = { plain: 0, memo: 0 }
function label(kind: string, name: string) {
  draws[kind]!++
  return name
}
</script>

<template>
  <p v-for="row in rows" :key="row.id" @click="selected = row.id">
    {{ label('plain', row.name) }} {{ row.id === selected }}
  </p>
  <p v-for="row in rows" :key="row.id" v-memo="[row.id === selected, row.name]">
    {{ label('memo', row.name) }} {{ row.id === selected }}
  </p>
  <button @click="console.log(JSON.stringify(draws))">Count</button>
</template>
```

```text
> select row 1
> click Count
{"plain":6,"memo":5}
```

When the selected row changed, the ordinary list was redrawn as a whole (3 + 3 calls), and in the list with `v-memo` only the two changed rows were. It makes sense with hundreds and thousands of rows; with a forgotten dependency a row stops updating.

## Attributes and values

```vue
<script setup lang="ts">
const count = 0
const matrix = [[1, 2], [3]]
</script>

<template>
  <p v-if="count">never shown for zero</p>
  <p :title="undefined" :hidden="false" :data-count="0">attributes</p>
  <p v-for="n in 3" :key="n">{{ n }}</p>
  <template v-for="(row, i) in matrix" :key="i">
    <span v-for="cell in row" :key="cell">[{{ cell }}]</span>
  </template>
  <p v-for="(value, name) in { tea: 250, cup: 90 }" :key="name">{{ name }}={{ value }}</p>
</template>
```

```text
<!--v-if--><p data-count="0">attributes</p><p>1</p><p>2</p><p>3</p><span>[1]</span><span>[2]</span><span>[3]</span><p>tea=250</p><p>cup=90</p>
```

- `0` is false: `v-if="count"` hides zero.
- `undefined` and `null` remove an attribute. `false` removes boolean attributes (`hidden`, `disabled`), but for `data-*` and `aria-*` the string `"false"` is shown.
- `v-for="n in 3"` counts from one.
- A nested list: the key is on `<template v-for>`.
- For an object the order of the parameters is the value, the name, the number.

## The scope of expressions

An expression sees the variables of `<script setup>` and a list of allowed global names (`Math`, `Date`, `JSON`, `Intl`, `console` and others). It can be extended through `app.config.globalProperties`. `$event` is the event in a handler, `$el`, `$refs`, `$slots`, `$attrs` are built-in fields.

An inline handler with the call `add(1)` is compiled to an arrow function; the name `add` is passed as is and receives the event.

## Interview questions

<details>
<summary>Why `key` and why not the number?</summary>


To match elements with records. On an insertion, a removal and sorting the numbers change their owner, and the state of elements goes to other records.


</details>

<details>
<summary>`v-if` or `v-show`?</summary>


`v-if` for rare changes and heavy content; `v-show` for frequent switching.


</details>

<details>
<summary>Why is `v-if` with `v-for` on one element a mistake?</summary>


`v-if` has priority, and the loop variable is not available to it. Filter in `computed` or wrap in `<template v-for>`.


</details>

<details>
<summary>How does `@click="f"` differ from `@click="f()"`?</summary>


The first passes the event, the second calls without arguments; the event is available as `$event`.


</details>

<details>
<summary>How to reset the state of a child component?</summary>


Change its `key`.


</details>

<details>
<summary>When is a custom directive needed?</summary>


For repeated low-level work with an element. For markup there is a component, for logic a composable.


</details>

<details>
<summary>Is `v-html` safe with text from your own database?</summary>


Only if the text got there from trusted authors or is sanitized. Otherwise it is stored XSS.


</details>

<details>
<summary>What is `<template>` inside a template?</summary>


An invisible group for `v-if`, `v-for` and slots. An exception: without directives it is an ordinary HTML element `<template>`.


</details>

<details>
<summary>How to set a class by a condition together with a constant one?</summary>


`class="card"` and `:class="{ active: isActive }"` are combined.


</details>

<details>
<summary>Why is a heavy function in a template harmful?</summary>


It runs at every update of the component even if its data has not changed.


</details>

## Code review checklist

- Keys are stable and unique.
- Filtering and sorting are in `computed`.
- An empty list and loading are shown.
- Clickable elements are buttons and links.
- `v-html` is justified, the source is named.
- Directives clean up after themselves in `unmounted`.
- Forms are sent through `@submit.prevent`.

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [React: lists and keys](../../../react/modules/04-lists-and-keys/overview.en.md)

## Sources

- [Built-in Directives](https://vuejs.org/api/built-in-directives.html)
- [Built-in Special Attributes: key](https://vuejs.org/api/built-in-special-attributes.html)
- [v-memo](https://vuejs.org/api/built-in-directives.html#v-memo)
