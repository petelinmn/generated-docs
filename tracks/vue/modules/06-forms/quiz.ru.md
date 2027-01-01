---
title: "Квиз: 06 · Формы"
lang: ru
track: vue
kind: module
doc: quiz
slug: 06-forms
part: 2
tags: [vue, forms, validation, v-model]
versions: "Vue 3.5; Zod 4"
status: draft
updated: 2027-01-01
---

# Квиз: 06 · Формы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Три флажка связаны с одним массивом. Что в нём?

- A) `true` и `false` по порядку
- B) `value` отмеченных
- C) номера отмеченных
- D) последний отмеченный

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как лучше хранить ошибки?

- A) отдельный `ref`, обновлять в каждом обработчике
- B) `computed` от данных формы
- C) в DOM
- D) в `localStorage`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему обработчик вешают на `submit`, а не на кнопку?

- A) так короче
- B) форму отправляют и клавишей Enter
- C) у кнопки нет события
- D) иначе не работает `v-model`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем признак `touched`?

- A) чтобы не показывать ошибку до ввода
- B) чтобы ускорить форму
- C) чтобы сохранить данные
- D) для сервера

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 В браузере возраст проверен. Нужна ли проверка на сервере?

<details>
<summary>Ответ</summary>


Да: запрос можно послать без страницы. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Логин занят — об этом знает только сервер. Как показать?

- A) перезагрузить страницу
- B) вернуть 422 с ошибкой поля и вывести её у поля
- C) вывести в консоль
- D) хранить список логинов в браузере

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что возвращает `schema.safeParse(form)`?

- A) исключение при ошибке
- B) объект с `success` и `data` или `error`
- C) `true` или `false`
- D) строку

<details>
<summary>Ответ</summary>


**B.** Исключение бросает `parse`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему «Отмена» в форме профиля не возвращает прежнее имя?

- A) нет `.lazy`
- B) форма меняла исходный объект, а не копию
- C) нужен `key`
- D) нужен `watch`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Какое поле выбрать для номера карты?

<details>
<summary>Ответ</summary>


Текстовое с `inputmode="numeric"` и `autocomplete="cc-number"`: это не число, ведущие нули важны. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Поле с `v-model.number` очистили. Что в данных?

- A) `0`
- B) `null`
- C) `NaN`
- D) `''`

<details>
<summary>Ответ</summary>


**D.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Как программа чтения с экрана узнает об ошибке у поля?

<details>
<summary>Ответ</summary>


`aria-invalid="true"` и `aria-describedby` с `id` текста ошибки. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Во что компилируется `v-model="x"` на своём компоненте?

<details>
<summary>Ответ</summary>


`modelValue` со значением и обработчик `onUpdate:modelValue`, который записывает новое. → [Экспертная теория](expert.ru.md)


</details>
