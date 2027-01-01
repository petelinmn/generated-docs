---
title: "Упражнения: 04 · Компоненты"
lang: ru
track: vue
kind: module
doc: exercises
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Компоненты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Оценка звёздами

**Задача:** компонент `StarRating` с `v-model` и параметром `max` (по умолчанию 5).

<details>
<summary>Подсказка</summary>


`defineModel` и деструктуризация `defineProps` со значением.


</details>

<details>
<summary>Решение</summary>


`src/components/StarRating.vue`:

```vue
<script setup lang="ts">
const { max = 5 } = defineProps<{ max?: number }>()
const rating = defineModel<number>({ required: true })
</script>

<template>
  <button v-for="n in max" :key="n" @click="rating = n">{{ n <= rating ? '★' : '☆' }}</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import StarRating from './components/StarRating.vue'

const quality = ref(2)
</script>

<template>
  <StarRating v-model="quality" :max="4" />
  <p>{{ quality }} of 4</p>
</template>
```

```text
> click the fourth star
(★) (★) (★) (★)
4 of 4
```


</details>

## 2. Сообщения

**Задача:** компонент сообщения двух видов с закрытием. Список сообщений хранит родитель.

<details>
<summary>Подсказка</summary>


Текст — через слот, закрытие — событием `close`.


</details>

<details>
<summary>Решение</summary>


`src/components/AlertBox.vue`:

```vue
<script setup lang="ts">
const { kind = 'info' } = defineProps<{ kind?: 'info' | 'error' }>()
const emit = defineEmits<{ close: [] }>()
</script>

<template>
  <div :class="['alert', kind]" :role="kind === 'error' ? 'alert' : 'status'">
    <slot />
    <button aria-label="Close" @click="emit('close')">×</button>
  </div>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import AlertBox from './components/AlertBox.vue'

const messages = ref([{ id: 1, text: 'Saved' }, { id: 2, text: 'No connection' }])
</script>

<template>
  <AlertBox
    v-for="message in messages"
    :key="message.id"
    :kind="message.id === 2 ? 'error' : 'info'"
    @close="messages = messages.filter((m) => m.id !== message.id)"
  >
    {{ message.text }}
  </AlertBox>
</template>
```

```text
Saved (×)
No connection (×)
> click ×
<div class="alert error" role="alert">No connection<button aria-label="Close">×</button></div>
```


</details>

## 3. Вкладки

**Задача:** компонент вкладок: имена приходят списком, содержимое каждой — именованный слот.

<details>
<summary>Подсказка</summary>


`<slot :name="active" />`.


</details>

<details>
<summary>Решение</summary>


`src/components/TabView.vue`:

```vue
<script setup lang="ts" generic="Name extends string">
defineProps<{ tabs: readonly Name[] }>()
const active = defineModel<Name>({ required: true })
defineSlots<{ [K in Name]?: () => unknown }>()
</script>

<template>
  <div role="tablist">
    <button v-for="tab in tabs" :key="tab" role="tab" :aria-selected="tab === active" @click="active = tab">
      {{ tab }}
    </button>
  </div>
  <div role="tabpanel"><slot :name="active" /></div>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import TabView from './components/TabView.vue'

const tabs = ['about', 'reviews'] as const
const active = ref<(typeof tabs)[number]>('about')
</script>

<template>
  <TabView v-model="active" :tabs="tabs">
    <template #about>Green tea from Uji</template>
    <template #reviews>12 reviews</template>
  </TabView>
</template>
```

```text
(about) (reviews)
Green tea from Uji
> click reviews
(about) (reviews)
12 reviews
```


</details>

## 4. Поле телефона

**Задача:** поле отдаёт родителю только цифры, не больше 11.

<details>
<summary>Подсказка</summary>


`defineModel` принимает функцию `set`.


</details>

<details>
<summary>Решение</summary>


`src/components/PhoneField.vue`:

```vue
<script setup lang="ts">
const phone = defineModel<string>({
  default: '',
  set: (value) => value.replace(/\D/g, '').slice(0, 11),
})
</script>

<template>
  <input v-model="phone" inputmode="tel">
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import PhoneField from './components/PhoneField.vue'

const phone = ref('')
</script>

<template>
  <PhoneField v-model="phone" />
  <p>{{ phone }}</p>
</template>
```

```text
> type +1 (555) 01-00
15550100
```


</details>
