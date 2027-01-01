---
title: "10 · TypeScript"
lang: ru
track: vue
kind: module
doc: overview
slug: 10-typescript
part: 2
levels: [1, 2, 3, 4]
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# 10 · TypeScript

🌐 **Русский** · [English](overview.en.md)

> Типы props и событий — договор компонента. `vue-tsc` проверяет его и в шаблонах.

## Коротко

Модуль о типах во Vue: props, события, ссылки на элементы, обобщённые компоненты и границы того, что типы гарантируют.

## Ключевые идеи

- `defineProps<…>()` и `defineEmits<…>()` описывают компонент одним типом.
- `ref` и `computed` обычно выводят тип сами; явный нужен для пустых и составных значений.
- `generic` делает список или таблицу пригодными для любых данных.
- Vite типы не проверяет — это делает `vue-tsc`.
- Данные снаружи типы не проверяют: нужна схема.

## Минимальный пример

`src/App.vue`:

```vue
<script setup lang="ts">
const { name, price = 0 } = defineProps<{ name: string; price?: number }>()
const emit = defineEmits<{ buy: [count: number] }>()
</script>

<template><button @click="emit('buy', 1)">{{ name }}, {{ price }} €</button></template>
```

## Когда использовать и когда нет

| Случай | Совет |
|---|---|
| приложение, которое будут поддерживать | TypeScript с начала |
| библиотека компонентов | обязательно: типы — часть документации |
| виджет на одну страницу | можно без него |
| старый проект на JavaScript | переводить по файлу |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | типы props, событий, данных и элементов |
| [2. Продвинутая теория](advanced.ru.md) | обобщённые компоненты, варианты props, слоты, типы composables |
| [3. Экспертная теория](expert.ru.md) | как проверяются шаблоны, настройка, инструменты типов, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 10-typescript level 5` |
| 6. Тесты | пока не создан — `/learn vue 10-typescript level 6` |

## Связанные материалы

- [04 · Компоненты](../04-components/overview.ru.md)
- [TypeScript: обобщения](../../../typescript/modules/06-generics/overview.ru.md)
- [TypeScript: ошибки и проверка данных](../../../typescript/modules/13-errors-and-validation/overview.ru.md)
