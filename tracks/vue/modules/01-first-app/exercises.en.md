---
title: "Exercises: 01 · The first application"
lang: en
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

# Exercises: 01 · The first application

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A receipt line

**Task:** show the name of a product and the line "3 × 90 = 270" from the data.

<details>
<summary>Hint</summary>


You can multiply inside `{{ }}`.


</details>

<details>
<summary>Solution</summary>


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

## 2. Choosing a quantity

**Task:** make the buttons "−" and "+" for a quantity from 1 to 10; at the bound the button is not available.

<details>
<summary>Hint</summary>


`:disabled="count === 1"`.


</details>

<details>
<summary>Solution</summary>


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

## 3. The header of the shop

**Task:** move the header with the name and a link to the phone into a separate component.

<details>
<summary>Hint</summary>


The address of the link is the string `tel:` and the number: a template string inside `:href`.


</details>

<details>
<summary>Solution</summary>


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

This is the HTML of the page.


</details>

## 4. An error message

**Task:** show the user a message if an error happened in any handler of the application.

<details>
<summary>Hint</summary>


`app.config.errorHandler` in `main.ts`.


</details>

<details>
<summary>Solution</summary>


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

The place for the message is created outside the application: it remains even if the root component breaks.


</details>
