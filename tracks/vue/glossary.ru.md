---
title: "Словарь терминов: Vue"
lang: ru
track: vue
kind: track
doc: glossary
slug: vue
tags: [vue, glossary]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# Словарь терминов: Vue

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Однофайловый компонент

<!-- match: однофайловый компонент, однофайловые компоненты, однофайловых компонентов, однофайлового компонента, SFC -->

Файл `.vue`, где рядом лежат логика, шаблон и стили компонента. [Подробнее](modules/01-first-app/basics.ru.md)

## Шаблон

<!-- match: `<template>` -->

HTML с привязками к данным; Vue компилирует его в функцию. [Подробнее](modules/01-first-app/basics.ru.md)

## Vite

<!-- match: Vite -->

Инструмент, который запускает сервер разработки и собирает проект. [Подробнее](modules/01-first-app/basics.ru.md)

## Composition API

<!-- match: Composition API, `<script setup>` -->

Способ писать компоненты функциями и переменными, сгруппированными по задачам. [Подробнее](modules/01-first-app/expert.ru.md)

## Options API

<!-- match: Options API -->

Прежний способ описания компонента объектом с полями `data`, `methods`, `computed`. [Подробнее](modules/01-first-app/expert.ru.md)

## HMR

<!-- match: HMR -->

Замена изменённого модуля на открытой странице без перезагрузки. [Подробнее](modules/01-first-app/advanced.ru.md)

## Реактивность

<!-- match: реактивность, реактивности, реактивная, реактивные, реактивную -->

Свойство данных сообщать об изменении тем, кто их прочитал. [Подробнее](modules/02-reactivity/basics.ru.md)

## ref

<!-- match: `ref` -->

Реактивная ячейка для любого значения; в коде доступна через `.value`. [Подробнее](modules/02-reactivity/basics.ru.md)

## computed

<!-- match: `computed` -->

Формула: пересчитывается при изменении источников и хранит результат. [Подробнее](modules/02-reactivity/basics.ru.md)

## watch

<!-- match: `watch`, `watchEffect` -->

Наблюдатель: выполняет действие, когда изменились данные. [Подробнее](modules/02-reactivity/basics.ru.md)

## nextTick

<!-- match: `nextTick` -->

Ожидание ближайшего обновления страницы. [Подробнее](modules/02-reactivity/advanced.ru.md)

## shallowRef

<!-- match: `shallowRef` -->

`ref`, который следит только за заменой значения, но не за его содержимым. [Подробнее](modules/02-reactivity/expert.ru.md)

## Директива

<!-- match: директива, директивы, директиву, директив, директивой -->

Атрибут с приставкой `v-`, который управляет элементом по данным. [Подробнее](modules/03-templates/basics.ru.md)

## key

<!-- match: `key`, `:key` -->

Устойчивое имя элемента списка, по которому Vue узнаёт его после изменений. [Подробнее](modules/03-templates/basics.ru.md)

## Модификатор события

<!-- match: модификатор, модификаторы, модификатором -->

Суффикс вроде `.prevent` или `.enter`, который уточняет обработку события. [Подробнее](modules/03-templates/basics.ru.md)

## v-memo

<!-- match: `v-memo` -->

Пропуск обновления части шаблона, пока указанные значения прежние. [Подробнее](modules/03-templates/expert.ru.md)

## Props

<!-- match: props, `defineProps` -->

Параметры компонента, которые передаёт родитель; доступны только для чтения. [Подробнее](modules/04-components/basics.ru.md)

## Событие компонента

<!-- match: `defineEmits`, `emit` -->

Сообщение дочернего компонента родителю о случившемся. [Подробнее](modules/04-components/basics.ru.md)

## Слот

<!-- match: слот, слоты, слота, слоте, слотом, слотов, `<slot>` -->

Место в компоненте, куда родитель вставляет свою разметку. [Подробнее](modules/04-components/basics.ru.md)

## v-model

<!-- match: `v-model`, `defineModel` -->

Двусторонняя связь значения родителя с полем или компонентом. [Подробнее](modules/04-components/basics.ru.md)

## KeepAlive

<!-- match: `KeepAlive`, `<KeepAlive>` -->

Встроенный компонент, который хранит состояние скрытых компонентов. [Подробнее](modules/04-components/expert.ru.md)

## Teleport

<!-- match: `Teleport`, `<Teleport>` -->

Встроенный компонент, который выводит разметку в другом месте страницы. [Подробнее](modules/04-components/expert.ru.md)

## Жизненный цикл

<!-- match: жизненный цикл, жизненного цикла -->

Стадии компонента от создания до удаления. [Подробнее](modules/05-lifecycle-and-composables/basics.ru.md)

## onMounted

<!-- match: `onMounted`, `onUnmounted` -->

Хуки: код после появления компонента на странице и после его удаления. [Подробнее](modules/05-lifecycle-and-composables/basics.ru.md)

## Composable

<!-- match: composable, composables -->

Функция `use…`, которая объединяет состояние и хуки для повторного использования. [Подробнее](modules/05-lifecycle-and-composables/basics.ru.md)

## useTemplateRef

<!-- match: `useTemplateRef` -->

Доступ к элементу или компоненту из шаблона. [Подробнее](modules/05-lifecycle-and-composables/basics.ru.md)

## onErrorCaptured

<!-- match: `onErrorCaptured` -->

Хук, который получает ошибки потомков; основа границы ошибок. [Подробнее](modules/05-lifecycle-and-composables/expert.ru.md)

## Zod

<!-- match: Zod -->

Библиотека схем: описывает форму данных, проверяет их и выводит тип TypeScript. [Подробнее](modules/06-forms/advanced.ru.md)

## Валидация

<!-- match: проверка ввода, проверку ввода, валидация, валидации -->

Проверка, что введённые данные соответствуют правилам; на сервере обязательна. [Подробнее](modules/06-forms/basics.ru.md)

## useId

<!-- match: `useId` -->

Уникальный идентификатор для связи элементов, одинаковый на сервере и в браузере. [Подробнее](modules/06-forms/expert.ru.md)
