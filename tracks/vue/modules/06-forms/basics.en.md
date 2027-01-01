---
title: "06 · Forms: basics"
lang: en
track: vue
kind: module
doc: basics
slug: 06-forms
part: 2
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# 06 · Forms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [reactivity](../02-reactivity/overview.en.md), [templates](../03-templates/overview.en.md) · **Time:** ~1 h

## What this module is about

Checkout is the place where a shop loses customers: an unclear error, erased data, a double sending. After the module the reader can:

- link fields of any kind with data;
- check the input and show an error in time;
- send a form.

## The model: a questionnaire and its copy

A form is a questionnaire filled in by the customer, and a copy lies next to it in the data. `v-model` keeps them equal: the questionnaire was corrected and the copy changed, the copy was changed and the questionnaire was rewritten. The copy is always what is checked and sent.

```mermaid
flowchart LR
  F["a field"] <-->|v-model| D["the form data"]
  D --> E["computed: errors"]
  E --> V{"no errors?"}
  V -->|yes| S["send"]
  V -->|no| M["show at the fields"]
```

## Fields

```vue
<script setup lang="ts">
import { reactive } from 'vue'

const order = reactive({
  name: '',
  count: 1,
  delivery: 'courier',
  city: 'Riga',
  extras: [] as string[],
  agree: false,
})
</script>

<template>
  <input v-model.trim="order.name" name="name">
  <input v-model.number="order.count" type="number">

  <label><input v-model="order.delivery" type="radio" value="courier"> Courier</label>
  <label><input v-model="order.delivery" type="radio" value="pickup"> Pickup</label>

  <select v-model="order.city">
    <option>Riga</option>
    <option>Tartu</option>
  </select>

  <label><input v-model="order.extras" type="checkbox" value="gift"> Gift wrap</label>
  <label><input v-model="order.extras" type="checkbox" value="card"> Postcard</label>
  <label><input v-model="order.agree" type="checkbox"> I agree</label>

  <pre>{{ order }}</pre>
</template>
```

```text
> type   Ann 
> type 3
> click Pickup
> choose Tartu
> click Postcard
> click I agree
{ "name": "Ann", "count": 3, "delivery": "pickup", "city": "Tartu", "extras": [ "card" ], "agree": true }
```

- Text, a choice and a checkbox use the same `v-model`.
- Several checkboxes with one array collect their `value` in it; a single one gives `true` or `false`.
- `.trim` removes spaces at the edges, `.number` turns the input into a number.

## Checking and sending

```vue
<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

const form = reactive({ name: '', phone: '' })
const touched = reactive({ name: false, phone: false })
const sent = ref(false)

const errors = computed(() => ({
  name: form.name.trim() ? '' : 'Enter your name',
  phone: /^\+?\d{7,15}$/.test(form.phone) ? '' : 'Digits only, for example +15550100',
}))
const valid = computed(() => Object.values(errors.value).every((text) => !text))

function submit() {
  touched.name = touched.phone = true
  if (valid.value) sent.value = true
}
</script>

<template>
  <p v-if="sent">Thank you, {{ form.name }}!</p>
  <form v-else novalidate @submit.prevent="submit">
    <label>Name <input v-model="form.name" name="name" @blur="touched.name = true"></label>
    <p v-if="touched.name && errors.name">{{ errors.name }}</p>

    <label>Phone <input v-model="form.phone" name="phone" type="tel" @blur="touched.phone = true"></label>
    <p v-if="touched.phone && errors.phone">{{ errors.phone }}</p>

    <button>Order</button>
  </form>
</template>
```

```text
Name []
Phone []
(Order)
> submit
Name []
Enter your name
Phone []
Digits only, for example +15550100
(Order)
> type Ann
> type +15550100
> submit
Thank you, Ann!
```

Three parts:

1. `form` is what the user typed.
2. `errors` is a `computed`: an empty string means "everything is right". Errors do not have to be updated by hand.
3. `touched` is which fields were already touched. Blaming for an empty name before it was started is impolite: an error is visible after leaving the field (`blur`) or after clicking "Order".

`novalidate` turns off the pop-up messages of the browser so that there are no two kinds of errors. The button stays available: a click explains what is missing. An unavailable button without an explanation is confusing.

The handler is on the `submit` of the form, not on a click of the button: Enter works this way too.

## When to use it

**Suitable:** sign-in, an order, a profile, filters, settings.

**Not suitable, take something else:**

- a simple form on a static page → an ordinary `<form>` with `required`;
- dozens of forms with repeating fields and rules → a form library ([expert](expert.en.md)).

| | Your own code | A schema (Zod) | A form library |
|---|---|---|---|
| Fields | up to five | dozens | dozens, many forms |
| Related rules | by hand | in the schema | in the schema |
| Data types | by hand | from the schema | from the schema |
| Size | 0 | medium | larger |

In [React](../../../react/modules/05-forms/overview.en.md) the value and the handler are written separately; `v-model` joins them.

## Try it yourself

<details>
<summary>Set `v-model.lazy` on the name. What changes?</summary>


The data is updated on leaving the field and not on every key press.


</details>

<details>
<summary>What is in the data if the number is erased from a field with `.number`?</summary>


An empty string: it cannot be turned into a number. The check has to take this into account.


</details>

<details>
<summary>Write both `value="Ann"` and `v-model` on a field. Which wins?</summary>


`v-model`: the initial value is taken only from the data, and the compiler warns about the extra `value`.


</details>

## Beginner mistakes

- ❌ A handler on the button → ✅ `@submit.prevent` on the form.
- ❌ Errors right on opening → ✅ after leaving a field or sending.
- ❌ Clearing the form on an error → ✅ keep the input.
- ❌ Checking only in the browser → ✅ the server checks everything again.

## Summary

- `v-model` works with text, a number, a choice, checkboxes.
- Errors are derived and shown in time.
- Sending goes through the `submit` event.

**Next:** after an order a "Thank you" page with its own address is needed, in [module 07](../07-routing/overview.en.md).

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [React: forms](../../../react/modules/05-forms/overview.en.md)

## Sources

- [Form Input Bindings](https://vuejs.org/guide/essentials/forms.html)
- [MDN: Client-side form validation](https://developer.mozilla.org/en-US/docs/Learn_web_development/Extensions/Forms/Form_validation)
