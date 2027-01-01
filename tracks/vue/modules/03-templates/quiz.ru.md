---
title: "Квиз: 03 · Шаблоны"
lang: ru
track: vue
kind: module
doc: quiz
slug: 03-templates
part: 1
tags: [vue, templates, directives, lists, events]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Квиз: 03 · Шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой ключ выбрать для списка товаров?

- A) номер строки
- B) `product.id`
- C) `Math.random()`
- D) ключ не нужен

<details>
<summary>Ответ</summary>


**B.** Идентификатор не меняется при сортировке и вставке. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что останется на странице при `v-if="false"`?

- A) скрытый элемент
- B) элемента не будет
- C) пустой элемент
- D) элемент с `hidden`

<details>
<summary>Ответ</summary>


**B.** A — про `v-show`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем `@submit.prevent`?

- A) чтобы форма не отправилась дважды
- B) чтобы браузер не перезагрузил страницу
- C) чтобы проверить поля
- D) чтобы очистить форму

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой класс получит `<p class="a" :class="{ b: 1 > 2, c: true }">`?

- A) `a b c`
- B) `c`
- C) `a c`
- D) `a`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужно показать только товары в наличии. Где фильтр?

<details>
<summary>Ответ</summary>


В `computed`; `v-for` проходит по готовому списку. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Панель открывают и закрывают десятки раз, внутри форма с вводом. Что взять?

- A) `v-if`
- B) `v-show`
- C) `v-once`
- D) `v-html`

<details>
<summary>Ответ</summary>


**B.** Переключение дешёвое, введённое сохраняется. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Кнопка внутри карточки не должна вызывать обработчик карточки:

- A) `@click.prevent`
- B) `@click.stop`
- C) `@click.once`
- D) `@click.exact`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Отзыв посетителя выводят через `v-html`. В чём опасность?

- A) стили не применятся
- B) в отзыве может быть код, который выполнится у других
- C) это медленно
- D) опасности нет

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Когда писать свою директиву, а не компонент?

<details>
<summary>Ответ</summary>


Когда нужна работа с самим элементом (фокус, измерение, чужая библиотека) на разных тегах, без своей разметки. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Форма клиента не очищается при переходе к другому клиенту. Простое решение?

- A) `v-show`
- B) `:key="client.id"` на форме
- C) `v-memo`
- D) перезагрузка страницы

<details>
<summary>Ответ</summary>


**B.** Новый ключ — новый элемент. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `<p v-if="count">{{ count }} items</p>` не показывает ноль. Почему?

<details>
<summary>Ответ</summary>


`0` ложно. Нужно `v-if="count !== undefined"` или другое явное условие. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Строка с `v-memo="[row.id === selected]"` не показывает новую цену. Почему?

<details>
<summary>Ответ</summary>


Цены нет в списке зависимостей, и Vue считает строку неизменной. → [Экспертная теория](expert.ru.md)


</details>
