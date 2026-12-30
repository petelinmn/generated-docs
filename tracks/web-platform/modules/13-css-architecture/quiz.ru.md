---
title: "Квиз: Архитектура CSS"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Архитектура CSS

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что значит `card__title`?

- A) модификатор
- B) элемент блока `card`
- C) идентификатор
- D) слой

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что сильнее: слой `utilities` или `base`, объявленный раньше?

<details><summary>Ответ</summary>

`utilities`.

</details>

## 3. 🟢 Зачем токены?

<details><summary>Ответ</summary>

Одно место для значения и основа тем.

</details>

## 4. 🟢 Кто задаёт расстояние между карточками?

<details><summary>Ответ</summary>

Родитель (`gap`).

</details>

## 5. 🟡 Что меняет тему в примере?

<details><summary>Ответ</summary>

Переопределение `--color-accent` под `[data-theme="dark"]`.

</details>

## 6. 🟡 Выберите верное

- [ ] A) CSS Modules — возможность браузера.
- [ ] B) Правило вне слоёв сильнее слоёв.
- [ ] C) `@scope … to` может исключить вложенную область.
- [ ] D) BEM требует ID.

<details><summary>Ответ</summary>

**B, C.**

</details>

## 7. 🟡 Как подключить чужую библиотеку ниже своих стилей?

<details><summary>Ответ</summary>

`@import ... layer(vendor)` и порядок слоёв.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: компонент с `margin: 40px 0 0 20px`

<details><summary>Ответ</summary>

Он задаёт своё положение и плохо переиспользуется.

</details>

## 9. 🔴 Что с `!important` в нижнем слое?

<details><summary>Ответ</summary>

Победит `!important` и обычные объявления верхних.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как выбрать подход для проекта?

<details><summary>Ключевые пункты ответа</summary>

- число команд и срок жизни;
- наличие сборки и фреймворка;
- нужна ли изоляция от чужих страниц.

</details>
