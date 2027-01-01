---
title: "06 · Forms: advanced"
lang: en
track: vue
kind: module
doc: advanced
slug: 06-forms
part: 2
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# 06 · Forms: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A schema instead of manual checks

Zod describes the shape of the data and the rules in one place (`npm install zod`).

```vue
<script setup lang="ts">
import { computed, reactive, ref } from 'vue'
import { z } from 'zod'

const Order = z
  .object({
    email: z.email('This is not an email'),
    count: z.coerce.number().int().min(1, 'At least one').max(10, 'At most ten'),
    gift: z.boolean(),
    text: z.string(),
  })
  .refine((order) => !order.gift || order.text, { path: ['text'], error: 'Write the text of the card' })

const form = reactive({ email: '', count: 1, gift: false, text: '' })
const shown = ref(false)
const result = computed(() => Order.safeParse(form))
const errors = computed(() =>
  shown.value && !result.value.success ? z.flattenError(result.value.error).fieldErrors : {},
)

function submit() {
  shown.value = true
  if (result.value.success) console.log('send', JSON.stringify(result.value.data))
}
</script>

<template>
  <form novalidate @submit.prevent="submit">
    <input v-model="form.email" type="email">
    <p v-if="errors.email">{{ errors.email[0] }}</p>
    <input v-model="form.count" type="number">
    <p v-if="errors.count">{{ errors.count[0] }}</p>
    <label><input v-model="form.gift" type="checkbox"> a gift</label>
    <textarea v-if="form.gift" v-model="form.text" />
    <p v-if="errors.text">{{ errors.text[0] }}</p>
    <button>Order</button>
  </form>
</template>
```

```text
> type ann
> type 12
> click a gift
> submit
[ann]
This is not an email
[12]
At most ten
[x] a gift
[]
Write the text of the card
(Order)
> type ann@example.com
> type 2
> type Happy birthday
> submit
send {"email":"ann@example.com","count":2,"gift":true,"text":"Happy birthday"}
[ann@example.com] [2]
[x] a gift
[Happy birthday] (Order)
```

- `safeParse` returns either ready data or a list of errors; there are no exceptions.
- `z.coerce.number()` turns the string of the field into a number. The type of the result is inferred from the schema.
- `refine` links fields: the text of the card is needed only for a gift. `path` tells at which field to show the error.
- The same schema can be used on a Node.js server.

## Sending and server errors

```vue
<script setup lang="ts">
import { reactive, ref } from 'vue'

const form = reactive({ login: '' })
const errors = ref<Record<string, string>>({})
const sending = ref(false)

async function submit() {
  if (sending.value) return
  sending.value = true
  errors.value = {}
  try {
    const response = await fetch('/api/users', { method: 'POST', body: JSON.stringify(form) })
    if (response.status === 422) errors.value = await response.json()
    else if (!response.ok) errors.value = { form: 'Could not send. Try again later' }
    else console.log('created')
  } catch {
    errors.value = { form: 'No connection' }
  } finally {
    sending.value = false
  }
}
</script>

<template>
  <form @submit.prevent="submit">
    <p v-if="errors.form">{{ errors.form }}</p>
    <input v-model="form.login" @input="delete errors.login">
    <p v-if="errors.login">{{ errors.login }}</p>
    <button :disabled="sending">{{ sending ? 'Sending…' : 'Sign up' }}</button>
  </form>
</template>
```

```text
> type ann
> submit
[ann] (Sending…, disabled)
> the answer came
[ann]
This login is taken
(Sign up)
> type ann2
> submit
created
[ann2] (Sign up)
```

- `sending` prevents sending twice and changes the text.
- The answer 422 contains errors by fields: the browser cannot know that a login is taken.
- The error of a field disappears as soon as its correction starts.
- `finally` returns the button whatever the outcome.

Only the server reliably cuts off a double sending, with an idempotency key.

## A list of fields

```vue
<script setup lang="ts">
import { ref } from 'vue'

let id = 1
const phones = ref([{ id: 0, number: '' }])
const add = () => phones.value.push({ id: id++, number: '' })
const remove = (index: number) => phones.value.splice(index, 1)
</script>

<template>
  <p v-for="(phone, index) in phones" :key="phone.id">
    <input v-model="phone.number" :aria-label="`Phone ${index + 1}`">
    <button :disabled="phones.length === 1" @click="remove(index)">Remove</button>
  </p>
  <button @click="add">Add a phone</button>
</template>
```

```text
> type 111
> click Add a phone
> type 222
> click Remove
[222] (Remove, disabled)
(Add a phone)
```

Every row has its own `id`: with the number as the key, after removing the first row the input would stay with the wrong record.

## Files

```vue
<script setup lang="ts">
import { onUnmounted, ref } from 'vue'

const preview = ref('')
const error = ref('')

function choose(event: Event) {
  const file = (event.target as HTMLInputElement).files?.[0]
  URL.revokeObjectURL(preview.value)
  preview.value = error.value = ''
  if (!file) return
  if (!file.type.startsWith('image/')) error.value = 'A picture is needed'
  else if (file.size > 2 * 1024 * 1024) error.value = 'The file is larger than 2 MB'
  else preview.value = URL.createObjectURL(file)
}
onUnmounted(() => URL.revokeObjectURL(preview.value))
</script>

<template>
  <input type="file" accept="image/*" @change="choose">
  <p v-if="error">{{ error }}</p>
  <img v-if="preview" :src="preview" alt="Preview">
</template>
```

```text
> choose price.pdf
[]
A picture is needed
> choose tea.png
[] <img: Preview>
```

`<input type="file">` has no `v-model`: its value is read-only. A file is sent through `FormData`. `type` and the extension are given by the user's browser, so the server checks the content itself. `revokeObjectURL` frees the memory.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| editing an object from the store right in the form | "Cancel" does not cancel | a draft copy |
| a check by a request on every key press | hundreds of requests | a delay and a cancellation |
| `type="number"` for a phone or a card | zeros are lost, arrows appear | `type="tel"`, `inputmode="numeric"` |
| your own field without `v-bind="$attrs"` | no `autocomplete`, `name` | pass the attributes |

## Related materials

- [04 · Components](../04-components/overview.en.md)
- [React: forms](../../../react/modules/05-forms/overview.en.md)

## Sources

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Formatting errors](https://zod.dev/error-formatting)
- [MDN: FormData](https://developer.mozilla.org/en-US/docs/Web/API/FormData)
