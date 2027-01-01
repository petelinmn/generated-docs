---
title: "10 · TypeScript: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## What the compiler makes of the type of props

`compiled.ts`:

```ts
import { compileScript, parse } from 'vue/compiler-sfc'

const source = `<script setup lang="ts">
type Kind = 'new' | 'sale'
const { price = 5 } = defineProps<{ name: string; price?: number; kind?: Kind | null; open?: boolean }>()
console.log(price)
</script>`
const { descriptor } = parse(source, { filename: 'Card.vue' })
const { content } = compileScript(descriptor, { id: 'card' })
console.log(content.match(/ {2}props: \{[\s\S]*?\n {2}\},/)?.[0])
console.log(content.match(/console.log\(.*\)/)?.[0])
```

```text
  props: {
    name: { type: String, required: true },
    price: { type: Number, required: false, default: 5 },
    kind: { type: [String, null], required: false },
    open: { type: Boolean, required: false }
  },
console.log(__props.price)
```

The Vue compiler reads the type as text and builds a run-time description from it: `String`, `Number`, whether it is required, the default value. The consequences:

- the destructured `price` turns into `__props.price` and stays reactive;
- unions of strings become just `String`: the allowed values are not checked at run time;
- `Boolean` gets a special rule: an absent prop is `false` and not `undefined`;
- types from other files of the project are supported, complex conditional types for the whole props object are not.

## Type tools

`src/PriceTag.vue`:

```vue
<script setup lang="ts">
defineProps<{ value: number; currency: '€' | '$' }>()
defineEmits<{ change: [value: number] }>()
defineExpose({ blink: () => console.log('blink') })
</script>

<template><b>{{ value }} {{ currency }}</b></template>
```

`src/types.ts`:

```ts
import type { ComponentProps, ComponentEmit, ComponentExposed } from 'vue-component-type-helpers'
import PriceTag from './PriceTag.vue'

type Props = ComponentProps<typeof PriceTag>
type Exposed = ComponentExposed<typeof PriceTag>

export const props: Props = { value: 5, currency: '€' }
export const blink: Exposed['blink'] = () => console.log('blink')
export type Emit = ComponentEmit<typeof PriceTag>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { useTemplateRef } from 'vue'
import PriceTag from './PriceTag.vue'
import { props } from './types'

const tag = useTemplateRef('tag')
</script>

<template>
  <PriceTag ref="tag" v-bind="props" />
  <button @click="tag?.blink()">Blink</button>
</template>
```

```text
5 € (Blink)
> click Blink
blink
```

| Type | What it gives |
|---|---|
| `ComponentProps<typeof C>` | the props of a component (the package `vue-component-type-helpers`) |
| `ComponentExposed<typeof C>` | what is given out through `defineExpose`, for generic ones too |
| `InstanceType<typeof C>` | an instance of an ordinary component |
| `InjectionKey<T>` | the type for `provide` and `inject` |
| `PropType<T>` | the type of a prop in the form with an object |
| `MaybeRef`, `MaybeRefOrGetter` | parameters of composables |
| `HTMLAttributes` and others | the attributes of elements for wrappers |
| `GlobalComponents` (an extension) | components registered globally |

## Project configuration

| Parameter | Why |
|---|---|
| `strict: true` | without it `null` is not checked |
| `noUncheckedIndexedAccess` | `list[0]` may be `undefined` |
| `isolatedModules`, `verbatimModuleSyntax` | files are built one by one, `import type` is required |
| `moduleResolution: "bundler"` | imports are resolved as in Vite |
| `vueCompilerOptions.strictTemplates` | an error for unknown components and attributes |

`vue-tsc` is a wrapper over `tsc`: it turns every `.vue` into a virtual TypeScript file where the template becomes expressions, and translates line numbers back.

## Gotchas

- **`reactive<T>()` with a generic argument** is not recommended: the type of the result with unwrapped `ref` values differs. Write `const form: Form = reactive(…)`.
- **`withDefaults` and destructuring** are two ways to set defaults; since Vue 3.5 the second is simpler.
- **`defineEmits` with `any`** turns off the check of listeners.
- **`ref(null)`** is inferred as `Ref<null>`: `ref<User | null>(null)` is needed.
- **A generic component and `InstanceType`** do not get along: take `ComponentExposed`.
- **A type declared in `<script setup>`** can be exported, a value cannot: an ordinary `<script>` is needed for it.

## Interview questions

<details>
<summary>Does Vite check types?</summary>


No, it only removes them. `vue-tsc` checks.


</details>

<details>
<summary>How does `defineProps<T>()` differ from an object with `type`?</summary>


The run-time description is built from the type; there is no duplication, but no custom `validator` checks either.


</details>

<details>
<summary>How to make a generic component?</summary>


`<script setup lang="ts" generic="T">`; the parameter is inferred from the props.


</details>

<details>
<summary>How to describe props that depend on each other?</summary>


With a discriminated union with a common field.


</details>

<details>
<summary>Why can a product not be added to `ref([])`?</summary>


The type is inferred as `never[]`. An explicit parameter is needed.


</details>

<details>
<summary>How to type an event?</summary>


`defineEmits<{ buy: [id: number] }>()`: the name and a tuple of data.


</details>

<details>
<summary>Does a type guarantee that the server sent the right data?</summary>


No. A check with a schema at the boundary is needed.


</details>

<details>
<summary>Why is `unknown` better than `any`?</summary>


A value cannot be used without a check, and `any` turns the check off further along the code.


</details>

<details>
<summary>How to type `inject`?</summary>


With a key `InjectionKey<T>`; the result is `T | undefined` while there is no default value.


</details>

<details>
<summary>Why does a boolean prop without a value equal `false`?</summary>


This is how Vue casts boolean props: absence is `false`, an attribute without a value is `true`.


</details>

## Code review checklist

- There is no `any` and no needless `as`.
- Props and events are described with types.
- Variants are expressed with a union.
- Data from outside passes a schema.
- `vue-tsc` runs in the build.
- The types of the server are generated.
- `strict` and `noUncheckedIndexedAccess` are on.

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [TypeScript: generics](../../../typescript/modules/06-generics/overview.en.md)
- [TypeScript: errors and validation](../../../typescript/modules/13-errors-and-validation/overview.en.md)

## Sources

- [`script setup`: type-only props](https://vuejs.org/api/sfc-script-setup.html#type-only-props-emit-declarations)
- [Utility Types](https://vuejs.org/api/utility-types.html)
- [Vue language tools](https://github.com/vuejs/language-tools)
