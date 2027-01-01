---
title: "Квиз: 04 · Компоненты"
lang: ru
track: vue
kind: module
doc: quiz
slug: 04-components
part: 1
tags: [vue, components, props, slots, component-events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Квиз: 04 · Компоненты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как карточка должна сообщить о покупке?

- A) изменить `props.stock`
- B) отправить событие `buy`
- C) найти корзину через `document`
- D) изменить глобальную переменную

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `<PriceTag amount="250" />` при `amount: number`. Что придёт?

- A) число 250
- B) строка `"250"`
- C) `undefined`
- D) ошибка на странице

<details>
<summary>Ответ</summary>


**B.** Нужно `:amount`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Куда попадёт `<p>Hi</p>` внутри `<BasePanel>…</BasePanel>`?

- A) перед панелью
- B) на место `<slot />`
- C) в `props.children`
- D) никуда

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делает `defineModel`?

- A) описывает таблицу базы
- B) связывает значение с `v-model` родителя
- C) создаёт глобальное состояние
- D) проверяет форму

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Кнопка «Купить» встречается один раз, пять строк. Выносить ли?

<details>
<summary>Ответ</summary>


Не обязательно: нет ни повторения, ни самостоятельной логики. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Логический параметр `large` не передан. Чему он равен?

- A) `undefined`
- B) `null`
- C) `false`
- D) `true`

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `maxlength` попал на `label`, а нужен полю. Что сделать?

- A) объявить `maxlength` в `data`
- B) `inheritAttrs: false` и `v-bind="$attrs"` на поле
- C) `v-html`
- D) `defineExpose`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Таблица должна позволять странице рисовать ячейки по-своему. Чем?

- A) строкой HTML в props
- B) слотом, получающим строку данных
- C) `watch`
- D) событием

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Чем опасно `props.user.name = 'Ann'`, если предупреждения нет?

<details>
<summary>Ответ</summary>


Меняется объект родителя в обход владельца: источник изменения трудно найти. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `const count = ref(props.initial)`; `initial` изменился. Что с `count`?

- A) изменится
- B) останется прежним
- C) станет `undefined`
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** Значение скопировано один раз. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Родитель вызывает `child.value.load()`, но метода нет. Почему?

<details>
<summary>Ответ</summary>


`<script setup>` закрыт; метод нужно указать в `defineExpose`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Вкладки теряют введённое при переключении. Какой встроенный компонент поможет?

<details>
<summary>Ответ</summary>


`<KeepAlive>`: хранит экземпляры скрытых вкладок. → [Экспертная теория](expert.ru.md)


</details>
