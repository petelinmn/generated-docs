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
