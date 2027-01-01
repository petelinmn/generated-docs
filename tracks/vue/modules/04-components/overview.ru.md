---
title: "04 · Компоненты"
lang: ru
track: vue
kind: module
doc: overview
slug: 04-components
part: 1
levels: [1, 2, 3, 4]
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 04 · Компоненты

🌐 **Русский** · [English](overview.en.md)

> Данные идут вниз через props, сообщения — вверх через события, разметка — внутрь через слоты.

## Коротко

Модуль о том, как разделить страницу на компоненты и связать их: параметры, события, содержимое, двусторонняя связь.

## Ключевые идеи

- Props доступны только для чтения: данные меняет тот, кто ими владеет.
- Дочерний компонент сообщает о случившемся событием.
- Слот — место, куда родитель вставляет свою разметку.
- `defineModel` даёт компоненту `v-model`.
- Компонент выделяют ради повторения или ясности, а не ради размера.

## Минимальный пример

`src/components/QuantityStepper.vue`:

```vue
<script setup lang="ts">
const count = defineModel<number>({ required: true })
</script>

<template>
  <button :disabled="count <= 1" @click="count--">−</button>
  {{ count }}
  <button @click="count++">+</button>
</template>
```

`src/App.vue`:

```vue
<script setup lang="ts">
import { ref } from 'vue'
import QuantityStepper from './components/QuantityStepper.vue'

const tea = ref(1)
</script>

<template>
  <QuantityStepper v-model="tea" />
  <p>To pay: {{ tea * 250 }}</p>
</template>
```

```text
(−, disabled) 1 (+)
To pay: 250
> click +
> click +
(−) 3 (+)
To pay: 750
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| передать данные вниз | props |
| сообщить о действии | событие |
| поле или переключатель | `v-model` |
| рамка вокруг любого содержимого | слот |
| данные нужны через пять уровней | `provide` или Pinia |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | props, события, слоты, `v-model` у компонента |
| [2. Продвинутая теория](advanced.ru.md) | проверки и значения по умолчанию, атрибуты, слоты с данными, `defineModel` |
| [3. Экспертная теория](expert.ru.md) | справочник, `KeepAlive`, `Teleport`, асинхронные компоненты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 04-components level 5` |
| 6. Тесты | пока не создан — `/learn vue 04-components level 6` |

## Связанные материалы

- [03 · Шаблоны](../03-templates/overview.ru.md)
- [React: props и композиция](../../../react/modules/02-props-and-composition/overview.ru.md)
