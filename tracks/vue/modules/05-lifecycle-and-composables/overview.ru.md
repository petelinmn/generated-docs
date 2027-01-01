---
title: "05 · Жизненный цикл и composables"
lang: ru
track: vue
kind: module
doc: overview
slug: 05-lifecycle-and-composables
part: 1
levels: [1, 2, 3, 4]
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# 05 · Жизненный цикл и composables

🌐 **Русский** · [English](overview.en.md)

> Хуки выполняют код при появлении и удалении компонента. Composable — функция, которая объединяет состояние, вычисления и хуки для повторного использования.

## Коротко

Модуль о том, когда запускать таймеры и подписки, как за ними убирать, как получить элемент страницы и как вынести общую логику в функцию `use…`.

## Ключевые идеи

- Код `<script setup>` выполняется один раз, элементов страницы ещё нет.
- `onMounted` — элементы появились; `onUnmounted` — пора убрать за собой.
- `useTemplateRef` даёт доступ к элементу.
- Composable возвращает `ref`, `computed` и функции; у каждого вызова своё состояние.
- Большинство «хуков для реакции на изменения» — это `watch` и `computed`.

## Минимальный пример

```vue
<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'

const seconds = ref(0)
let timer: ReturnType<typeof setInterval>

onMounted(() => {
  timer = setInterval(() => seconds.value++, 1000)
})
onUnmounted(() => clearInterval(timer))
</script>

<template>
  <p>On the page for {{ seconds }} s</p>
</template>
```

```text
On the page for 0 s
> a second later
On the page for 1 s
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| таймер, подписка, чужая библиотека | `onMounted` и `onUnmounted` |
| фокус, размер, прокрутка | `useTemplateRef` |
| одна логика в нескольких компонентах | composable |
| общая разметка | компонент |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | хуки, уборка, ссылка на элемент, функция `use…` |
| [2. Продвинутая теория](advanced.ru.md) | аргументы composable, общее состояние, порядок хуков, библиотеки |
| [3. Экспертная теория](expert.ru.md) | справочник хуков, ошибки и `onErrorCaptured`, асинхронный `setup`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 05-lifecycle-and-composables level 5` |
| 6. Тесты | пока не создан — `/learn vue 05-lifecycle-and-composables level 6` |

## Связанные материалы

- [02 · Реактивность](../02-reactivity/overview.ru.md)
- [04 · Компоненты](../04-components/overview.ru.md)
- [React: свои хуки](../../../react/modules/09-custom-hooks/overview.ru.md)
