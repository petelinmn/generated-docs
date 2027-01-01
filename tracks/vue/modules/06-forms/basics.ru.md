---
title: "06 · Формы: базовая теория"
lang: ru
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

# 06 · Формы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [реактивность](../02-reactivity/overview.ru.md), [шаблоны](../03-templates/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оформление заказа — место, где магазин теряет покупателей: непонятная ошибка, стёртые данные, двойная отправка. После модуля читатель умеет:

- связать поля любого вида с данными;
- проверить ввод и вовремя показать ошибку;
- отправить форму.

## Модель: анкета и её копия

Форма — анкета, которую заполняет покупатель, а рядом лежит копия в данных. `v-model` держит их одинаковыми: исправили анкету — изменилась копия, изменили копию — переписалась анкета. Проверяют и отправляют всегда копию.

```mermaid
flowchart LR
  F["поле"] <-->|v-model| D["данные формы"]
  D --> E["computed: ошибки"]
  E --> V{"ошибок нет?"}
  V -->|да| S["отправить"]
  V -->|нет| M["показать у полей"]
```

## Поля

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

- Текст, выбор и флажок используют одну запись `v-model`.
- Несколько флажков с одним массивом собирают в него значения `value`; одиночный даёт `true` или `false`.
- `.trim` убирает пробелы по краям, `.number` превращает ввод в число.

## Проверка и отправка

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

Три части:

1. `form` — что ввёл пользователь.
2. `errors` — `computed`: пустая строка означает «всё верно». Обновлять ошибки вручную не нужно.
3. `touched` — какие поля уже трогали. Ругать за пустое имя до того, как его начали вводить, невежливо: ошибка видна после ухода с поля (`blur`) или после нажатия «Order».

`novalidate` отключает всплывающие сообщения браузера, чтобы не было двух видов ошибок. Кнопка остаётся доступной: нажатие объясняет, чего не хватает. Недоступная кнопка без пояснения ставит в тупик.

Обработчик висит на `submit` формы, а не на нажатии кнопки: так работает и Enter.

## Когда использовать

**Подходит:** вход, заказ, профиль, фильтры, настройки.

**Не подходит, лучше взять другое:**

- простая форма на статической странице → обычный `<form>` с `required`;
- десятки форм с повторяющимися полями и правилами → библиотека форм ([экспертная теория](expert.ru.md)).

| | Свой код | Схема (Zod) | Библиотека форм |
|---|---|---|---|
| Поля | до пяти | десятки | десятки, много форм |
| Связанные правила | вручную | в схеме | в схеме |
| Типы данных | вручную | из схемы | из схемы |
| Размер | 0 | средний | больше |

В [React](../../../react/modules/05-forms/overview.ru.md) значение и обработчик пишут отдельно; `v-model` объединяет их.

## Попробуйте сами

<details>
<summary>Поставьте `v-model.lazy` у имени. Что изменится?</summary>


Данные обновятся при уходе с поля, а не при каждом нажатии.


</details>

<details>
<summary>Что будет в данных, если стереть число из поля с `.number`?</summary>


Пустая строка: превратить её в число нельзя. Проверка должна это учитывать.


</details>

<details>
<summary>Напишите у поля и `value="Ann"`, и `v-model`. Что победит?</summary>


`v-model`: начальное значение берётся только из данных, компилятор предупредит о лишнем `value`.


</details>

## Ошибки новичка

- ❌ Обработчик на кнопке → ✅ `@submit.prevent` на форме.
- ❌ Ошибки сразу при открытии → ✅ после ухода с поля или отправки.
- ❌ Очищать форму при ошибке → ✅ сохранять введённое.
- ❌ Проверять только в браузере → ✅ сервер проверяет всё заново.

## Итоги

- `v-model` работает с текстом, числом, выбором, флажками.
- Ошибки вычисляются, показываются вовремя.
- Отправка — через событие `submit`.

**Дальше:** после заказа нужна страница «Спасибо» со своим адресом — [модуль 07](../07-routing/overview.ru.md).

## Связанные материалы

- [04 · Компоненты](../04-components/overview.ru.md)
- [React: формы](../../../react/modules/05-forms/overview.ru.md)

## Источники

- [Form Input Bindings](https://vuejs.org/guide/essentials/forms.html)
- [MDN: Client-side form validation](https://developer.mozilla.org/en-US/docs/Learn_web_development/Extensions/Forms/Form_validation)
