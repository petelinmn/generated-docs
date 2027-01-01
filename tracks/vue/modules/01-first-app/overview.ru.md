---
title: "01 · Первое приложение"
lang: ru
track: vue
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4]
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# 01 · Первое приложение

🌐 **Русский** · [English](overview.en.md)

> Компонент Vue — файл с тремя частями: данные и логика, разметка, стили. Меняются данные — Vue сам обновляет страницу.

## Коротко

Модуль о том, как создать проект, из чего состоит однофайловый компонент и как связать данные с разметкой.

## Ключевые идеи

- Проект создаёт команда `npm create vue@latest`, страницы собирает Vite.
- Однофайловый компонент — файл `.vue`: `<script setup>`, `<template>`, `<style scoped>`.
- `{{ }}` выводит значение, `:атрибут` связывает атрибут, `@событие` запускает код.
- Чтобы страница обновлялась, данные хранят в `ref`.
- Большая страница собирается из маленьких компонентов.

## Минимальный пример

```vue
<script setup lang="ts">
import { ref } from 'vue'

const count = ref(0)
</script>

<template>
  <button @click="count++">In the cart: {{ count }}</button>
</template>
```

```text
(In the cart: 0)
> click In the cart: 0
(In the cart: 1)
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| интерактивное приложение: магазин, кабинет, редактор | Vue |
| немного интерактивности на готовой странице | Vue без сборки, Alpine.js |
| статический сайт из текстов | VitePress, Astro |
| нужны страницы для поисковиков | Nuxt |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проект, однофайловый компонент, вывод данных, событие |
| [2. Продвинутая теория](advanced.ru.md) | устройство проекта, настройки, переменные окружения, Vue без сборки |
| [3. Экспертная теория](expert.ru.md) | во что компилируется компонент, варианты Vue, Options API, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 01-first-app level 5` |
| 6. Тесты | пока не создан — `/learn vue 01-first-app level 6` |

## Связанные материалы

- [React: компоненты и JSX](../../../react/modules/01-components-and-jsx/overview.ru.md)
- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
