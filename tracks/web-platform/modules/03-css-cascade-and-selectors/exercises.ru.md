---
title: "Упражнения: Каскад и селекторы"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Каскад и селекторы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Без !important

**Задача:** есть `#sidebar .link { color: gray; }` и ссылка с классами `link active` внутри `#sidebar`. Сделать активную ссылку чёрной.

**Ожидаемый результат:** активная — чёрная, остальные — серые.

<details><summary>Подсказка</summary>

Нужна специфичность выше 1-1-0.

</details>

<details><summary>Решение</summary>

```css
#sidebar .link.active { color: black; }
```

Лучше — убрать ID из исходного правила: `.sidebar .link` и `.link.active` после него.

</details>

## 2. 🟡 Тема на переменных

**Задача:** цвет акцента задаётся один раз, блок `.promo` меняет его только внутри себя.

**Ожидаемый результат:** ссылки вне `.promo` зелёные, внутри — красные, правило для ссылок одно.

<details><summary>Подсказка</summary>

Переменные наследуются.

</details>

<details><summary>Решение</summary>

```css
:root { --accent: darkgreen; }
.promo { --accent: firebrick; }
a { color: var(--accent); }
```

</details>

## 3. 🔴 Библиотека ниже своих стилей

**Задача:** библиотека задаёт `#app .btn { background: gray; }`. Переопределить одним классом `.buy`, не трогая код библиотеки.

**Ожидаемый результат:** кнопка с `class="btn buy"` зелёная.

<details><summary>Подсказка</summary>

Подключите библиотеку внутрь слоя.

</details>

<details><summary>Решение</summary>

```css
@layer library, app;
@layer library { #app .btn { background: gray; } }
@layer app { .buy { background: darkgreen; } }
```

С файлом: `@import url("library.css") layer(library);`.

</details>
