---
title: "03 · Templates: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 03 · Templates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## `v-show` and `v-if` from the inside

```vue
<script setup lang="ts">
import { ref } from 'vue'

const open = ref(false)
</script>

<template>
  <button @click="open = !open">Details</button>
  <p v-show="open">v-show</p>
  <p v-if="open">v-if</p>
</template>
```

```text
<button>Details</button><p style="display: none;">v-show</p><!--v-if-->
> click Details
<button>Details</button><p style="">v-show</p><p>v-if</p>
```

`v-show` left the element with a style, `v-if` put a comment mark in its place. For heavy content that is rarely needed `v-if` is better, for tabs and menus that click back and forth `v-show`.

## Event modifiers

```vue
<script setup lang="ts">
import { ref } from 'vue'

const log = ref<string[]>([])
</script>

<template>
  <div @click.self="log.push('background')" @click="log.push('card')">
    <button @click.stop="log.push('button, stop')">Buy</button>
    <a href="/tea" @click.prevent="log.push('link, prevent')">About</a>
    <button @click.once="log.push('once')">Once</button>
  </div>
  <input @keydown.ctrl.enter="log.push('ctrl+enter')" @keydown.exact.enter="log.push('enter')">
  <p>{{ log }}</p>
</template>
```

```text
> click Buy
> click About
> click Once
> click Once
> press Enter
> press Enter
[ "button, stop", "link, prevent", "card", "once", "card", "card", "enter", "ctrl+enter" ]
```

The click on "Buy" did not reach the card: `stop`. The link did not open but the event bubbled. `once` worked one time although the card received both clicks. `exact` does not let combinations with Ctrl through.

| Modifier | Action |
|---|---|
| `.stop`, `.prevent` | `stopPropagation`, `preventDefault` |
| `.self` | only if the element itself is clicked |
| `.once` | one time |
| `.capture`, `.passive` | the capture phase; a promise not to cancel scrolling |
| `.enter`, `.esc`, `.tab`, `.space`, `.up` … | a key; any name of `key` in kebab-case suits |
| `.ctrl`, `.alt`, `.shift`, `.meta`, `.exact` | combinations |
| `.left`, `.right`, `.middle` | a mouse button |

The order matters: `@click.prevent.self` cancels the action on any click, `@click.self.prevent` only on a click on the element itself.

## Ready HTML: `v-html`

```vue
<script setup lang="ts">
const fromEditor = '<b>Fresh</b> tea'
const fromVisitor = '<img src=x onerror="steal()">'
</script>

<template>
  <p v-html="fromEditor"></p>
  <p>{{ fromVisitor }}</p>
</template>
```

```text
<p><b>Fresh</b> tea</p><p>&lt;img src=x onerror="steal()"&gt;</p>
```

`{{ }}` escapes, `v-html` inserts as is. A visitor's text through `v-html` is a direct way to [XSS](../../overview.en.md). It suits only trusted or sanitized (DOMPurify) content. `scoped` styles do not act on the inserted content.

## Your own directive

```vue
<script setup lang="ts">
import { ref, type Directive } from 'vue'

const vFocus: Directive<HTMLInputElement> = {
  mounted: (element) => element.focus(),
}
const vMoney: Directive<HTMLElement, number> = (element, { value, modifiers }) => {
  element.textContent = value.toFixed(modifiers.round ? 0 : 2) + ' RUB'
}
const price = ref(249.5)
</script>

<template>
  <input v-focus class="search">
  <p v-money="price"></p>
  <p v-money.round="price"></p>
  <button @click="price *= 2">Double</button>
</template>
```

```text
focused: search
[]
249.50 RUB
250 RUB
(Double)
> click Double
[]
499.00 RUB
499 RUB
(Double)
```

A directive is needed when direct work with an element is required: focus, a measurement, connecting a library. The variable `vFocus` in `<script setup>` becomes the directive `v-focus`. A function instead of an object is called at creation and at every update. If a component or a composable solves the task, they are taken.

The hooks of a directive: `created`, `beforeMount`, `mounted`, `beforeUpdate`, `updated`, `beforeUnmount`, `unmounted`.

## Dynamic names

```vue
<script setup lang="ts">
import { ref } from 'vue'

const attribute = 'title'
const event = 'click'
const all = { id: 'buy', type: 'button', 'data-product': 5 } as const
const level = ref(2)
</script>

<template>
  <button v-bind="all" :[attribute]="'Add to the cart'" @[event]="level++">Buy</button>
  <component :is="`h${level}`">Heading</component>
</template>
```

```text
<button id="buy" type="button" data-product="5" title="Add to the cart">Buy</button><h2>Heading</h2>
> click Buy
<button id="buy" type="button" data-product="5" title="Add to the cart">Buy</button><h3>Heading</h3>
```

`v-bind="object"` spreads all the fields into attributes. In square brackets there is a name from a variable. `<component :is>` chooses a tag or a component.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `:key="Math.random()"` | elements are created again at every update | a stable `id` |
| a function with a heavy calculation in `{{ }}` | it runs at every rendering | `computed` |
| `<div @click>` instead of a button | not available from the keyboard | `<button type="button">` |
| `v-html` with user data | someone else's code is executed | `{{ }}` or sanitizing |

## Related materials

- [02 · Reactivity](../02-reactivity/overview.en.md)
- [React: lists and keys](../../../react/modules/04-lists-and-keys/overview.en.md)

## Sources

- [Event Modifiers](https://vuejs.org/guide/essentials/event-handling.html#event-modifiers)
- [Custom Directives](https://vuejs.org/guide/reusability/custom-directives.html)
- [Built-in Directives](https://vuejs.org/api/built-in-directives.html)
