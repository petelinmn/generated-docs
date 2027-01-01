---
title: "06 · Формы: экспертная теория"
lang: ru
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

# 06 · Формы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Во что превращается `v-model`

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

У обычного поля — директива `vModelText`, которая слушает `input`, и функция записи. У компонента — параметр `modelValue`, событие и модификаторы.

| Элемент | Свойство | Событие |
|---|---|---|
| `input` текстовый, `textarea` | `value` | `input` (`change` при `.lazy`) |
| `checkbox`, `radio` | `checked` | `change` |
| `select` | `value` | `change` |

Для языков с набором через составные клавиши (китайский, японский, корейский) `v-model` ждёт окончания набора символа. Если нужны и промежуточные значения — `:value` и `@input`.

`true-value` и `false-value` у флажка задают свои значения, `:value` у варианта выбора может быть объектом.

## Подвохи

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

- `.number` с пустым полем даёт строку, а не `0` или `null`.
- `.lazy` обновляет данные по событию `change`.
- Пустой вариант с `disabled` нужен, чтобы в начале не был молча выбран первый.
- Объект в `size` — другой экземпляр, но вариант выбран: Vue сравнивает объекты в `select` по содержимому. Без поля `name` совпадения уже не будет. Надёжнее хранить `id`.

## Доступное поле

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

- `label` связан с полем через `id`; `useId` (Vue 3.5) выдаёт уникальный и одинаковый на сервере и в браузере.
- `aria-invalid` и `aria-describedby` сообщают об ошибке программе чтения с экрана.
- При неудачной отправке фокус переводят на первое поле с ошибкой.
- Атрибуты `autocomplete="email"`, `"tel"`, `"new-password"` помогают браузеру заполнить форму.

## Библиотеки

| Библиотека | Подход |
|---|---|
| VeeValidate | composables `useForm`, `useField`, схемы Zod, Yup, Valibot |
| FormKit | готовые поля и описание формы данными |
| Regle, Vuelidate | правила рядом с данными |
| TanStack Form | общий движок для разных фреймворков |

Библиотека окупается, когда форм много: «грязные» поля, вложенные списки, асинхронные проверки, сброс, показ ошибок уже решены.

## Вопросы с собеседований

<details>
<summary>Что делает `v-model`?</summary>


Связывает свойство элемента с данными и подписывается на событие; у компонента — `modelValue` и `update:modelValue`.


</details>

<details>
<summary>Зачем проверка на сервере, если есть в браузере?</summary>


Запрос можно отправить в обход страницы. Проверка в браузере — для удобства.


</details>

<details>
<summary>Когда показывать ошибку?</summary>


После ухода с поля или попытки отправки; исправленное поле освобождать от ошибки сразу.


</details>

<details>
<summary>Как не допустить двойную отправку?</summary>


Отключить кнопку на время запроса и использовать ключ идемпотентности на сервере.


</details>

<details>
<summary>Почему нет `v-model` у файла?</summary>


Значение поля файла страница изменить не может из соображений безопасности.


</details>

<details>
<summary>Как реализовать «Отмену»?</summary>


Редактировать копию, при сохранении заменять исходное.


</details>

<details>
<summary>Чем `.lazy` отличается от задержки?</summary>


`.lazy` ждёт события `change`, то есть ухода с поля; задержка — паузы в наборе.


</details>

<details>
<summary>Как связать два поля правилом?</summary>


`refine` у схемы всего объекта с `path` или общий `computed`.


</details>

<details>
<summary>Делать ли кнопку недоступной при ошибках?</summary>


Лучше оставить доступной и объяснить ошибки по нажатию; недоступной — только во время отправки.


</details>

<details>
<summary>Как сделать форму удобной для клавиатуры?</summary>


Настоящий `<form>` и `<button>`, связанные `label`, видимый фокус, перевод фокуса к ошибке.


</details>

## Чек-лист code review

- Отправка — на `submit`, Enter работает.
- Ошибки вычисляются, а не хранятся вручную.
- Сервер проверяет те же правила.
- Есть состояния «отправляется» и «не удалось», данные сохраняются.
- У каждого поля есть `label` и `autocomplete`.
- Ключи строк — идентификаторы.
- Пароли и карты не попадают в журналы и хранилище.

## Связанные материалы

- [04 · Компоненты](../04-components/overview.ru.md)
- [React: формы](../../../react/modules/05-forms/overview.ru.md)

## Источники

- [Form Input Bindings](https://vuejs.org/guide/essentials/forms.html)
- [useId](https://vuejs.org/api/composition-api-helpers.html#useid)
- [Accessibility: Forms](https://vuejs.org/guide/best-practices/accessibility.html)
- [VeeValidate: Composition API](https://vee-validate.logaretm.com/v4/guide/composition-api/getting-started/)
