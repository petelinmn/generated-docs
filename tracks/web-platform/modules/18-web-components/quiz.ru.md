---
title: "Квиз: Веб-компоненты"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Веб-компоненты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какое имя допустимо?

- A) `card`
- B) `tea-card`
- C) `TeaCard`
- D) `tea_card`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Найдёт ли `document.querySelector` элемент внутри shadow root?

<details><summary>Ответ</summary>

Нет.

</details>

## 3. 🟢 Зачем слот?

<details><summary>Ответ</summary>

Принять содержимое пользователя.

</details>

## 4. 🟢 Как передать цвет внутрь?

<details><summary>Ответ</summary>

Переменной CSS.

</details>

## 5. 🟡 Каким будет цвет абзаца внутри при внешнем `p { color: red }`?

<details><summary>Ответ</summary>

Унаследованный от хоста, не красный.

</details>

## 6. 🟡 Когда вызывается `attributeChangedCallback`?

<details><summary>Ответ</summary>

Для атрибутов из `observedAttributes`, включая начальные.

</details>

## 7. 🟡 Что увидит обработчик на `document` как `target`?

<details><summary>Ответ</summary>

Хост `tea-card`.

</details>

## 8. 🟡 Найдите ошибку: собственное событие `{ bubbles: true }` не слышно снаружи

<details><summary>Ответ</summary>

Нужен `composed: true`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что случится со свойством, заданным до регистрации?

<details><summary>Ответ</summary>

Собственное свойство перекроет сеттер класса.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Дизайн-система для трёх стеков: веб-компоненты?

<details><summary>Ключевые пункты ответа</summary>

- плюс: один код для всех;
- минусы: формы, SSR, темизация, доступность через границы;
- проверить на прототипе.

</details>
