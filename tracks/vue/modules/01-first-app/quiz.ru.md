---
title: "Квиз: 01 · Первое приложение"
lang: ru
track: vue
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [vue, sfc, vite, components]
versions: "Vue 3.5; Vite 8; create-vue (December 2026)"
status: draft
updated: 2027-01-01
---

# Квиз: 01 · Первое приложение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кнопка меняет `let count = 0`, а страница не обновляется. Почему?

- A) нужно вызвать `render()`
- B) Vue не следит за обычной переменной
- C) `@click` работает только с функциями
- D) нужен `scoped`

<details>
<summary>Ответ</summary>


**B.** Нужен `ref`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как связать адрес картинки с переменной `image`?

- A) `src="{{ image }}"`
- B) `src="image"`
- C) `:src="image"`
- D) `@src="image"`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что нельзя написать внутри `{{ }}`?

- A) `price * 2`
- B) `ok ? 'yes' : 'no'`
- C) `const x = 1`
- D) `name.trim()`

<details>
<summary>Ответ</summary>


**C.** Допустимы только выражения. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где пишут `count.value`?

- A) везде
- B) только в шаблоне
- C) только в `<script>`
- D) нигде

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем `price="250"` отличается от `:price="250"`?

<details>
<summary>Ответ</summary>


Первое передаёт строку `"250"`, второе — результат выражения, число 250. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `npm run dev` работает, хотя в коде ошибка типа. Почему?

- A) TypeScript отключён
- B) Vite убирает типы, не проверяя их
- C) ошибки типов не важны
- D) нужен другой браузер

<details>
<summary>Ответ</summary>


**B.** Проверяют редактор и `vue-tsc`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Какая переменная из `.env` попадёт в код страницы?

- A) `API_KEY`
- B) `VITE_API_URL`
- C) обе
- D) ни одна

<details>
<summary>Ответ</summary>


**B.** Поэтому секреты с таким префиксом хранить нельзя. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что ловит `app.config.errorHandler`?

- A) только сетевые ошибки
- B) ошибки из рендеринга, обработчиков, хуков и наблюдателей Vue
- C) ошибки сборки
- D) ошибки на сервере

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Когда уместен Vue без сборки?

<details>
<summary>Ответ</summary>


Когда нужно оживить часть готовой страницы без Node.js. Для приложения лучше Vite: компоненты, типы, меньший размер. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Сколько раз выполняется код `<script setup>` и функция рендеринга?

- A) оба один раз
- B) код — один раз на экземпляр, рендеринг — при каждом обновлении
- C) оба при каждом обновлении
- D) код — при каждом обновлении

<details>
<summary>Ответ</summary>


**B.** В React при каждом обновлении выполняется всё тело компонента, во Vue — нет. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Родитель с `scoped` хочет изменить `p` внутри дочернего компонента. Как?

<details>
<summary>Ответ</summary>


`.card :deep(p) { … }`. Лучше дать дочернему компоненту параметр или переменную CSS. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `createApp({ template: '<p>Hi</p>' })` в проекте Vite даёт пустую страницу. Почему?

<details>
<summary>Ответ</summary>


Подключена сборка без компилятора шаблонов. Нужен `.vue`-файл или псевдоним на `vue/dist/vue.esm-bundler.js`. → [Экспертная теория](expert.ru.md)


</details>
