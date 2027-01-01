---
title: "Упражнения: 06 · Формы"
lang: ru
track: vue
kind: module
doc: exercises
slug: 06-forms
part: 2
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Формы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Надёжность пароля

**Задача:** список требований к паролю с отметками, кнопка доступна, когда выполнены все.

<details>
<summary>Подсказка</summary>


Правила — массив в `computed`.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const password = ref('')
const rules = computed(() => [
  { text: '8 characters or more', ok: password.value.length >= 8 },
  { text: 'a digit', ok: /\d/.test(password.value) },
  { text: 'a letter', ok: /\pru/u.test(password.value) },
])
</script>

<template>
  <input v-model="password" type="password" autocomplete="new-password">
  <ul><li v-for="rule in rules" :key="rule.text">{{ rule.ok ? '✓' : '✗' }} {{ rule.text }}</li></ul>
  <button :disabled="!rules.every((rule) => rule.ok)">Save</button>
</template>
```

```text
> type tea2027
• ✗ 8 characters or more
• ✓ a digit
• ✓ a letter
> type teapot2027
• ✓ 8 characters or more
• ✓ a digit
• ✓ a letter
(Save)
```

Здесь недоступная кнопка уместна: причина видна в списке.


</details>

## 2. «Выбрать всё»

**Задача:** общий флажок отмечает и снимает все; если отмечена часть, он в промежуточном состоянии.

<details>
<summary>Подсказка</summary>


`computed` с `get` и `set`; свойство `indeterminate`.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
import { computed, ref } from 'vue'

const all = ['Tea', 'Cups', 'Gifts']
const chosen = ref<string[]>(['Tea'])
const everything = computed({
  get: () => chosen.value.length === all.length,
  set: (on) => { chosen.value = on ? [...all] : [] },
})
const some = computed(() => chosen.value.length > 0 && !everything.value)
</script>

<template>
  <label><input v-model="everything" type="checkbox" :indeterminate="some"> All</label>
  <label v-for="name in all" :key="name"><input v-model="chosen" type="checkbox" :value="name"> {{ name }}</label>
</template>
```

```text
[ ] All
[x] Tea
[ ] Cups
[ ] Gifts
indeterminate: true
> click All
[x] All
[x] Tea
[x] Cups
[x] Gifts
> click Cups
[ ] All
[x] Tea
[ ] Cups
[x] Gifts
```


</details>

## 3. Черновик

**Задача:** форма профиля с «Сохранить» и «Отменить»; кнопки доступны, только если что-то изменено.

<details>
<summary>Подсказка</summary>


Редактируйте копию и сравнивайте с сохранённым.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
import { computed, reactive, ref, toRaw } from 'vue'

const saved = ref({ name: 'Ann', city: 'Riga' })
const draft = reactive({ ...saved.value })
const changed = computed(() => JSON.stringify(draft) !== JSON.stringify(saved.value))

const save = () => { saved.value = { ...toRaw(draft) } }
const cancel = () => Object.assign(draft, saved.value)
</script>

<template>
  <input v-model="draft.name">
  <input v-model="draft.city">
  <button :disabled="!changed" @click="save">Save</button>
  <button :disabled="!changed" @click="cancel">Cancel</button>
</template>
```

```text
[Ann] [Riga] (Save, disabled) (Cancel, disabled)
> type Tartu
[Ann] [Tartu] (Save) (Cancel)
> click Cancel
[Ann] [Riga] (Save, disabled) (Cancel, disabled)
```


</details>

## 4. Мастер заказа

**Задача:** три шага: контакты, доставка, проверка. Дальше — только с заполненным полем, «Назад» ничего не теряет.

<details>
<summary>Подсказка</summary>


Одна форма, номер шага в `ref`. У двух `input` в ветках — разные `key`.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
import { computed, reactive, ref } from 'vue'

const steps = ['Contacts', 'Delivery', 'Check']
const step = ref(0)
const form = reactive({ name: '', address: '' })
const ready = computed(() => [form.name !== '', form.address !== '', true][step.value])

function next() {
  if (!ready.value) return
  if (step.value < steps.length - 1) step.value++
  else console.log('send', JSON.stringify(form))
}
</script>

<template>
  <form @submit.prevent="next">
    <h2>{{ step + 1 }}/{{ steps.length }} {{ steps[step] }}</h2>
    <input v-if="step === 0" key="name" v-model="form.name" placeholder="Name">
    <input v-else-if="step === 1" key="address" v-model="form.address" placeholder="Address">
    <p v-else>{{ form.name }}, {{ form.address }}</p>
    <button v-if="step > 0" type="button" @click="step--">Back</button>
    <button :disabled="!ready">{{ step === steps.length - 1 ? 'Order' : 'Next' }}</button>
  </form>
</template>
```

```text
1/3 Contacts
[…Name] (Next, disabled)
> type Ann
> submit
> type Brivibas 1
> submit
3/3 Check
Ann, Brivibas 1
(Back) (Order)
> submit
send {"name":"Ann","address":"Brivibas 1"}
```

У кнопки «Back» указан `type="button"`: иначе она отправила бы форму.


</details>
