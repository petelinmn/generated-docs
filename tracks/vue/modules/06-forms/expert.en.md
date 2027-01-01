---
title: "06 · Forms: expert"
lang: en
track: vue
kind: module
doc: expert
slug: 06-forms
part: 2
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# 06 · Forms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## What `v-model` turns into

`compile.ts`:

```ts
import { compileTemplate } from 'vue/compiler-sfc'

for (const source of ['<input v-model.trim="name">', '<PhoneField v-model="name" />']) {
  const { code } = compileTemplate({ source, filename: 'App.vue', id: 'app' })
  console.log(code.slice(code.indexOf('return ')).replace(/\n}\s*$/, ''), '\n')
}
```

```text
return _withDirectives((_openBlock(), _createElementBlock("input", {
    "onUpdate:modelValue": _cache[0] || (_cache[0] = $event => ((_ctx.name) = $event))
  }, null, 512 /* NEED_PATCH */)), [
    [
      _vModelText,
      _ctx.name,
      void 0,
      { trim: true }
    ]
  ]) 

return (_openBlock(), _createBlock(_component_PhoneField, {
    modelValue: _ctx.name,
    "onUpdate:modelValue": _cache[0] || (_cache[0] = $event => ((_ctx.name) = $event))
  }, null, 8 /* PROPS */, ["modelValue"]))
```

An ordinary field has the directive `vModelText`, which listens to `input`, and a writing function. A component has the parameter `modelValue`, an event and modifiers.

| Element | Property | Event |
|---|---|---|
| a text `input`, `textarea` | `value` | `input` (`change` with `.lazy`) |
| `checkbox`, `radio` | `checked` | `change` |
| `select` | `value` | `change` |

For languages typed with composition keys (Chinese, Japanese, Korean) `v-model` waits for the end of a character. If intermediate values are needed too, use `:value` and `@input`.

`true-value` and `false-value` of a checkbox set your own values, `:value` of an option may be an object.

## Gotchas

```vue
<script setup lang="ts">
import { ref } from 'vue'

const price = ref<number | string>(5)
const city = ref('')
const lazy = ref('')
const size = ref({ id: 2, name: 'M' })
const sizes = [{ id: 1, name: 'S' }, { id: 2, name: 'M' }]
</script>

<template>
  <input v-model.number="price">
  <input v-model.lazy="lazy" class="lazy">
  <select v-model="city">
    <option value="" disabled>Choose a city</option>
    <option>Riga</option>
  </select>
  <select v-model="size"><option v-for="s in sizes" :key="s.id" :value="s">{{ s.name }}</option></select>
  <p>price: {{ typeof price }}, lazy: "{{ lazy }}"</p>
</template>
```

```text
price: number, lazy: ""
> type 
> type tea
price: string, lazy: ""
> type 7
price: number, lazy: "tea"
selected size index: 1
```

- `.number` with an empty field gives a string, not `0` or `null`.
- `.lazy` updates the data on the `change` event.
- An empty option with `disabled` is needed so that the first one is not silently chosen at the start.
- The object in `size` is another instance, yet the option is selected: Vue compares objects in a `select` by content. Without the field `name` there would be no match. It is more reliable to keep the `id`.

## An accessible field

`src/components/TextField.vue`:

```vue
<script setup lang="ts">
import { useId } from 'vue'

defineOptions({ inheritAttrs: false })
defineProps<{ label: string; error?: string }>()
const text = defineModel<string>()
const id = useId()
</script>

<template>
  <label :for="id">{{ label }}</label>
  <input
    :id="id"
    v-model="text"
    v-bind="$attrs"
    :aria-invalid="!!error"
    :aria-describedby="error ? `${id}-error` : undefined"
  >
  <p v-if="error" :id="`${id}-error`">{{ error }}</p>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import TextField from './components/TextField.vue'

const email = ref('ann')
</script>

<template>
  <TextField v-model="email" label="Email" type="email" error="This is not an email" />
</template>
```

```text
<label for="v-0">Email</label><input id="v-0" type="email" aria-invalid="true" aria-describedby="v-0-error"><p id="v-0-error">This is not an email</p>
```

- The `label` is linked to the field by `id`; `useId` (Vue 3.5) gives a unique one that is the same on the server and in the browser.
- `aria-invalid` and `aria-describedby` tell a screen reader about the error.
- After a failed sending the focus is moved to the first field with an error.
- The attributes `autocomplete="email"`, `"tel"`, `"new-password"` help the browser to fill the form in.

## Libraries

| Library | Approach |
|---|---|
| VeeValidate | the composables `useForm`, `useField`, the schemas Zod, Yup, Valibot |
| FormKit | ready fields and a description of a form by data |
| Regle, Vuelidate | rules next to the data |
| TanStack Form | a common engine for different frameworks |

A library pays off when there are many forms: "dirty" fields, nested lists, asynchronous checks, a reset, showing errors are already solved.

## Interview questions

<details>
<summary>What does `v-model` do?</summary>


It links a property of an element with data and subscribes to an event; on a component these are `modelValue` and `update:modelValue`.


</details>

<details>
<summary>Why a check on the server if there is one in the browser?</summary>


A request can be sent bypassing the page. The check in the browser is for convenience.


</details>

<details>
<summary>When to show an error?</summary>


After leaving a field or trying to send; a corrected field is freed from the error at once.


</details>

<details>
<summary>How to prevent a double sending?</summary>


Disable the button during the request and use an idempotency key on the server.


</details>

<details>
<summary>Why is there no `v-model` for a file?</summary>


A page cannot change the value of a file field for security reasons.


</details>

<details>
<summary>How to implement "Cancel"?</summary>


Edit a copy, replace the original on saving.


</details>

<details>
<summary>How does `.lazy` differ from a delay?</summary>


`.lazy` waits for the `change` event, that is, leaving the field; a delay waits for a pause in typing.


</details>

<details>
<summary>How to link two fields with a rule?</summary>


`refine` on the schema of the whole object with `path`, or a common `computed`.


</details>

<details>
<summary>Should the button be disabled when there are errors?</summary>


It is better to leave it available and explain the errors on a click; disable it only during sending.


</details>

<details>
<summary>How to make a form convenient for the keyboard?</summary>


A real `<form>` and `<button>`, linked `label` elements, a visible focus, moving the focus to the error.


</details>

## Code review checklist

- Sending is on `submit`, Enter works.
- Errors are derived and not kept by hand.
- The server checks the same rules.
- There are the states "sending" and "failed", the data is kept.
- Every field has a `label` and `autocomplete`.
- The keys of rows are identifiers.
- Passwords and cards do not get into logs and storage.

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [React: forms](../../../react/modules/05-forms/overview.en.md)

## Sources

- [Form Input Bindings](https://vuejs.org/guide/essentials/forms.html)
- [useId](https://vuejs.org/api/composition-api-helpers.html#useid)
- [Accessibility: Forms](https://vuejs.org/guide/best-practices/accessibility.html)
- [VeeValidate: Composition API](https://vee-validate.logaretm.com/v4/guide/composition-api/getting-started/)
