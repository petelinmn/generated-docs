---
title: "04 · Components: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Components: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## A reference of macros

| Macro | Purpose |
|---|---|
| `defineProps`, `withDefaults` | parameters; the second sets defaults without destructuring |
| `defineEmits` | events and their data |
| `defineModel` | `v-model`: a parameter and the event `update:name` |
| `defineSlots` | types of slots |
| `defineExpose` | what is available to the parent through a `ref` |
| `defineOptions` | the name, `inheritAttrs` |
| `useAttrs`, `useSlots` | the same as `$attrs`, `$slots`, in code (ordinary functions) |

`v-model="x"` on a component is `:modelValue="x" @update:modelValue="v => x = v"`.

## `KeepAlive`: not to lose the state

`src/components/NoteTab.vue`:

```vue
<script setup lang="ts">
import { onActivated, onDeactivated, onUnmounted, ref } from 'vue'

const note = ref('')
onActivated(() => console.log('activated'))
onDeactivated(() => console.log('deactivated'))
onUnmounted(() => console.log('removed'))
</script>

<template>
  <input v-model="note" placeholder="Note">
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import NoteTab from './components/NoteTab.vue'

const open = ref(true)
</script>

<template>
  <button @click="open = !open">Switch</button>
  <KeepAlive><NoteTab v-if="open" /></KeepAlive>
</template>
```

```text
activated
> type call Ann
> click Switch
deactivated
> click Switch
activated
(Switch) [call Ann]
```

The component was removed from the page but not destroyed: the text is kept. The parameters `include`, `exclude`, `max` limit the cache. The activation also works at the first show.

## `Teleport` and an async component

`src/components/ConfirmDialog.vue`:

```vue
<script setup lang="ts">
const open = defineModel<boolean>('open', { default: false })
const emit = defineEmits<{ confirm: [] }>()

function confirm() {
  emit('confirm')
  open.value = false
}
</script>

<template>
  <Teleport to="body">
    <div v-if="open" role="dialog" aria-modal="true">
      <p><slot /></p>
      <button @click="confirm">Yes</button>
      <button @click="open = false">No</button>
    </div>
  </Teleport>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { defineAsyncComponent, ref } from 'vue'

const ConfirmDialog = defineAsyncComponent(() => import('./components/ConfirmDialog.vue'))
const open = ref(false)
const cleared = ref(false)
</script>

<template>
  <button @click="open = true">Clear the cart</button>
  <ConfirmDialog v-if="open" v-model:open="open" @confirm="cleared = true">Remove everything?</ConfirmDialog>
  <p>{{ cleared ? 'empty' : '2 products' }}</p>
</template>
```

```text
> click Clear the cart
(Clear the cart)
2 products
Remove everything?
(Yes) (No)
inside #app: false
> click Yes
(Clear the cart)
empty
```

- `Teleport` puts the markup into `body`: the window is not cut by `overflow` or covered by `z-index` of an ancestor. Logically the component stays in place, props and events work.
- `defineAsyncComponent` loads the code of the window at the first show. `loadingComponent`, `errorComponent`, `delay`, `timeout` can be set.
- A real window also needs focus trapping and closing by Esc; the `<dialog>` element with `showModal()` gives them itself.

`Transition` and `TransitionGroup` add classes for appearance animation, `Suspense` waits for an async `setup` (experimental).

## Gotchas

`src/components/GoodsItem.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'

const props = defineProps<{ initial: number; sale?: boolean }>()
const count = ref(props.initial)
const secret = ref(42)
defineExpose({ reset: () => (count.value = 0) })
</script>

<template>
  <p>{{ count }}, sale: {{ sale }}, secret: {{ secret }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref, useTemplateRef } from 'vue'
import GoodsItem from './components/GoodsItem.vue'

const start = ref(5)
const item = useTemplateRef('item')
</script>

<template>
  <GoodsItem ref="item" :initial="start" @click="console.log('a native click')" />
  <button @click="start = 10">Change the prop</button>
  <button @click="item?.reset()">Reset</button>
  <button @click="console.log(Object.keys(item!).join())">Keys</button>
</template>
```

```text
5, sale: false, secret: 42
> click Change the prop
5, sale: false, secret: 42
> click Reset
0, sale: false, secret: 42
> click the text
a native click
```

- `ref(props.initial)` copies the value once: a change of the parameter is not seen. If a link is needed, use `computed` or `watch`.
- A component with `<script setup>` is closed: only what is in `defineExpose` is available from outside.
- `@click` on a component without the event `click` in `defineEmits` is attached to the root element.

## Interview questions

<details>
<summary>Why is the data flow one-way?</summary>


So that a change has one owner and is easy to find.


</details>

<details>
<summary>How does `v-model` work on a component?</summary>


The parameter `modelValue` and the event `update:modelValue`; `defineModel` creates both.


</details>

<details>
<summary>Can an object that came in props be changed?</summary>


Technically nested fields change, and there is no warning. It should not be done: the parent does not know about the change.


</details>

<details>
<summary>What is a scoped slot?</summary>


A slot to which the child component passes data for the markup of the parent.


</details>

<details>
<summary>What happens to unknown attributes?</summary>


They are transferred to the only root element unless `inheritAttrs` is turned off.


</details>

<details>
<summary>How to call a method of a child component?</summary>


`useTemplateRef` and `defineExpose`. First it is worth checking whether props are enough.


</details>

<details>
<summary>Why `Teleport`?</summary>


To show a window or a hint outside a container with clipping and its own order of layers.


</details>

<details>
<summary>How does `KeepAlive` differ from `v-show`?</summary>


It removes the DOM from the page but keeps the instance; it works with components and has the hooks `onActivated` and `onDeactivated`.


</details>

<details>
<summary>When should an event be declared in `defineEmits`?</summary>


Always: it is documentation, a type check, and the listener does not get to the root element a second time.


</details>

<details>
<summary>How to pass data through many levels?</summary>


`provide` and `inject` for a subtree, Pinia for the whole application, slots to remove intermediate levels.


</details>

## Code review checklist

- Props are not changed, including nested fields.
- Events are declared and named after what happened.
- Optional parameters have defaults.
- Base components let attributes through to the field.
- `defineExpose` is minimal.
- A local copy of props is made on purpose.
- Heavy and rare parts are loaded asynchronously.

## Related materials

- [03 · Templates](../03-templates/overview.en.md)
- [React: props and composition](../../../react/modules/02-props-and-composition/overview.en.md)

## Sources

- [script setup: macros](https://vuejs.org/api/sfc-script-setup.html)
- [KeepAlive](https://vuejs.org/guide/built-ins/keep-alive.html)
- [Teleport](https://vuejs.org/guide/built-ins/teleport.html)
- [Async Components](https://vuejs.org/guide/components/async.html)
