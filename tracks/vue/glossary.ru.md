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

## Vue Router

<!-- match: Vue Router, ~маршрутизатор, ~маршрутизатора -->

Официальная библиотека, которая сопоставляет адрес страницы и компонент. [Подробнее](modules/07-routing/basics.ru.md)

## SPA

<!-- match: SPA, одностраничным -->

Приложение, которое меняет экраны без загрузки новой страницы с сервера. [Подробнее](modules/07-routing/basics.ru.md)

## RouterView

<!-- match: `RouterView` -->

Место в шаблоне, куда выводится компонент текущего маршрута. [Подробнее](modules/07-routing/basics.ru.md)

## RouterLink

<!-- match: `RouterLink` -->

Ссылка, которая меняет адрес без перезагрузки страницы. [Подробнее](modules/07-routing/basics.ru.md)

## Охранник навигации

<!-- match: охранник, охранника, охраннике, охранником, охранники -->

Функция, которая перед переходом решает: пустить, остановить или перенаправить. [Подробнее](modules/07-routing/advanced.ru.md)

## Pinia

<!-- match: Pinia -->

Официальная библиотека общих хранилищ состояния для Vue. [Подробнее](modules/08-state/basics.ru.md)

## provide и inject

<!-- match: `provide`, `inject`, `InjectionKey` -->

Передача значения от предка любому потомку без props. [Подробнее](modules/08-state/basics.ru.md)

## storeToRefs

<!-- match: `storeToRefs` -->

Достаёт из хранилища состояние как `ref`, сохраняя связь. [Подробнее](modules/08-state/basics.ru.md)

## Оптимистичное обновление

<!-- match: оптимистичное обновление, оптимистичного обновления -->

Показ результата до ответа сервера с возвратом при сбое. [Подробнее](modules/08-state/advanced.ru.md)

## TanStack Query

<!-- match: TanStack Query, `useQuery`, `useMutation` -->

Библиотека кеша запросов: объединяет одинаковые, следит за свежестью, повторяет при сбое. [Подробнее](modules/09-data-and-async/advanced.ru.md)

## AbortController

<!-- match: `AbortController` -->

Объект браузера для отмены запроса. [Подробнее](modules/09-data-and-async/advanced.ru.md)

## Suspense

<!-- match: `Suspense` -->

Компонент, который показывает запасное содержимое, пока не готовы асинхронные потомки. [Подробнее](modules/09-data-and-async/expert.ru.md)

## staleTime

<!-- match: `staleTime` -->

Сколько времени данные в кеше считаются свежими. [Подробнее](modules/09-data-and-async/advanced.ru.md)

## Гонка ответов

<!-- match: гонка ответов, гонки ответов -->

Поздний ответ на старый запрос затирает результат нового. [Подробнее](modules/09-data-and-async/advanced.ru.md)

## vue-tsc

<!-- match: `vue-tsc` -->

Проверка типов в файлах `.vue`, включая шаблоны; обёртка над `tsc`. [Подробнее](modules/10-typescript/basics.ru.md)

## Обобщённый компонент

<!-- match: обобщённый компонент, обобщённого компонента, обобщённые компоненты -->

Компонент с параметром типа, который выводится из props. [Подробнее](modules/10-typescript/advanced.ru.md)

## defineSlots

<!-- match: `defineSlots` -->

Описывает типы данных, которые компонент передаёт в слоты. [Подробнее](modules/10-typescript/advanced.ru.md)

## MaybeRefOrGetter

<!-- match: `MaybeRefOrGetter` -->

Тип параметра: значение, `ref` или функция; читается через `toValue`. [Подробнее](modules/10-typescript/advanced.ru.md)

## Vue Test Utils

<!-- match: Vue Test Utils -->

Официальная библиотека для тестов компонентов Vue. [Подробнее](modules/11-testing/basics.ru.md)

## jsdom

<!-- match: jsdom -->

Страница без браузера: DOM и события в Node.js, без раскладки. [Подробнее](modules/11-testing/basics.ru.md)

## flushPromises

<!-- match: `flushPromises` -->

Ждёт завершения готовых промисов и обновления DOM в тесте. [Подробнее](modules/11-testing/advanced.ru.md)

## Заглушка компонента

<!-- match: заглушка, заглушкой, заглушки, заглушками -->

Пустая замена дочернего компонента в тесте. [Подробнее](modules/11-testing/expert.ru.md)

## effectScope

<!-- match: `effectScope` -->

Группа реактивных эффектов, которую можно остановить разом. [Подробнее](modules/11-testing/advanced.ru.md)

## Эффект

<!-- match: ~эффект, ~эффекта, ~эффекты, ~эффектов -->

Функция, которую Vue повторяет при изменении прочитанных ею данных. [Подробнее](modules/12-reactivity-internals/basics.ru.md)

## Proxy

<!-- match: `Proxy`, ~proxy -->

Объект-обёртка, перехватывающий чтение и запись свойств. [Подробнее](modules/12-reactivity-internals/basics.ru.md)

## markRaw

<!-- match: `markRaw` -->

Запрещает Vue оборачивать объект. [Подробнее](modules/12-reactivity-internals/expert.ru.md)

## customRef

<!-- match: `customRef` -->

`ref` со своими правилами подписки и оповещения. [Подробнее](modules/12-reactivity-internals/expert.ru.md)

## Очередь обновлений

<!-- match: очередь обновлений, очереди обновлений -->

Список отложенной работы, который выполняется раз в микрозадаче. [Подробнее](modules/12-reactivity-internals/advanced.ru.md)

## Виртуальный DOM

<!-- match: виртуальный DOM, виртуального DOM -->

Дерево лёгких объектов, описывающее страницу; сравнивается с прежним. [Подробнее](modules/13-rendering-and-performance/basics.ru.md)

## defineAsyncComponent

<!-- match: `defineAsyncComponent` -->

Компонент, код которого загружается при первом показе. [Подробнее](modules/13-rendering-and-performance/advanced.ru.md)

## Виртуальный список

<!-- match: виртуальный список -->

Длинный список, в котором созданы только видимые строки. [Подробнее](modules/13-rendering-and-performance/advanced.ru.md)

## Vapor Mode

<!-- match: Vapor Mode -->

Компиляция шаблонов Vue без виртуального DOM. [Подробнее](modules/13-rendering-and-performance/expert.ru.md)

## XSS

<!-- match: XSS -->

Выполнение чужого скрипта на странице от имени посетителя. [Подробнее](modules/15-architecture-and-security/basics.ru.md)

## v-html

<!-- match: `v-html` -->

Вставляет строку как HTML без очистки; опасно для данных пользователя. [Подробнее](modules/15-architecture-and-security/basics.ru.md)

## DOMPurify

<!-- match: DOMPurify, `DOMPurify` -->

Библиотека, которая удаляет из HTML опасное. [Подробнее](modules/15-architecture-and-security/advanced.ru.md)

## CSP

<!-- match: CSP -->

Заголовок, который перечисляет разрешённые источники скриптов и ресурсов. [Подробнее](modules/15-architecture-and-security/expert.ru.md)

## Граница ошибок

<!-- match: граница ошибок, `onErrorCaptured` -->

Компонент, который перехватывает сбой внутри и показывает замену. [Подробнее](modules/15-architecture-and-security/advanced.ru.md)

## SSR

<!-- match: SSR -->

Серверный рендеринг: HTML страницы создаётся на сервере по запросу. [Подробнее](modules/14-ssr-and-nuxt/basics.ru.md)

## SSG

<!-- match: SSG -->

HTML всех страниц создаётся заранее, при сборке. [Подробнее](modules/14-ssr-and-nuxt/basics.ru.md)

## Гидратация

<!-- match: гидратация, гидратации, гидратацию -->

Подключение приложения к HTML, который прислал сервер. [Подробнее](modules/14-ssr-and-nuxt/basics.ru.md)

## Nuxt

<!-- match: Nuxt -->

Фреймворк на основе Vue: маршруты из файлов, серверный рендеринг, обработчики API. [Подробнее](modules/14-ssr-and-nuxt/basics.ru.md)

## Расхождение гидратации

<!-- match: расхождение при гидратации, расхождения при гидратации -->

Первая отрисовка в браузере отличается от HTML сервера. [Подробнее](modules/14-ssr-and-nuxt/advanced.ru.md)
