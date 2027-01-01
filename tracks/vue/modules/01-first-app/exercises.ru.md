---
title: "Упражнения: 01 · Первое приложение"
lang: ru
track: vue
kind: module
doc: exercises
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Первое приложение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Строка чека

**Задача:** выведите название товара и строку «3 × 90 = 270» из данных.

<details>
<summary>Подсказка</summary>


Внутри `{{ }}` можно умножать.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
const product = { name: 'Cup', price: 90, count: 3 }
</script>

<template>
  <h1>{{ product.name }}</h1>
  <p>{{ product.count }} × {{ product.price }} = {{ product.count * product.price }}</p>
</template>
```

```text
Cup
3 × 90 = 270
```


</details>

## 2. Выбор количества

**Задача:** сделайте кнопки «−» и «+» для количества от 1 до 10; на границе кнопка недоступна.

<details>
<summary>Подсказка</summary>


`:disabled="count === 1"`.


</details>

<details>
<summary>Решение</summary>


```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(1)
</script>

<template>
  <button :disabled="count === 1" @click="count--">−</button>
  {{ count }}
  <button :disabled="count === 10" @click="count++">+</button>
</template>
```

```text
(−, disabled) 1 (+)
> click +
(−) 2 (+)
> click −
(−, disabled) 1 (+)
```


</details>

## 3. Шапка магазина

**Задача:** вынесите шапку с названием и ссылкой на телефон в отдельный компонент.

<details>
<summary>Подсказка</summary>


Адрес ссылки — строка `tel:` и номер: шаблонная строка внутри `:href`.


</details>

<details>
<summary>Решение</summary>


`src/components/ShopHeader.vue`:

```vue
<script setup lang="ts">
defineProps<{ title: string; phone: string }>()
</script>

<template>
  <header>
    <h1>{{ title }}</h1>
    <a :href="`tel:${phone}`">{{ phone }}</a>
  </header>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import ShopHeader from './components/ShopHeader.vue'
</script>

<template>
  <ShopHeader title="Tea & Cups" phone="+15550100" />
</template>
```

```text
<header><h1>Tea &amp; Cups</h1><a href="tel:+15550100">+15550100</a></header>
```

Это HTML страницы.


</details>

## 4. Сообщение об ошибке

**Задача:** покажите пользователю сообщение, если в любом обработчике приложения произошла ошибка.

<details>
<summary>Подсказка</summary>


`app.config.errorHandler` в `main.ts`.


</details>

<details>
<summary>Решение</summary>


`src/main.ts`:

```ts
import { createApp } from 'vue'
import App from './App.vue'

const app = createApp(App)
app.config.errorHandler = (error) => {
  document.querySelector('#error')!.textContent = `Something went wrong: ${(error as Error).message}`
}
document.body.insertAdjacentHTML('beforeend', '<p id="error"></p>')
app.mount('#app')
```

`src/App.vue`:

```vue
<script setup lang="ts">
function load() {
  throw new Error('the catalog is unavailable')
}
</script>

<template>
  <button @click="load">Load</button>
</template>
```

```text
(Load)
> click Load
(Load)
Something went wrong: the catalog is unavailable
```

Место для сообщения создано вне приложения: оно останется, даже если сломается корневой компонент.


</details>
