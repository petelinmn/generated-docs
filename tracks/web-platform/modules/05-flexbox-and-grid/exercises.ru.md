---
title: "Упражнения: Flexbox и Grid"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Flexbox и Grid

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Шапка

**Задача:** название слева, меню справа, по центру по высоте.

**Ожидаемый результат:** при любой ширине меню прижато к правому краю.

<details><summary>Подсказка</summary>

`justify-content` или `margin-inline-start: auto`.

</details>

<details><summary>Решение</summary>

```css
header { display: flex; align-items: center; gap: 16px; }
header nav { margin-inline-start: auto; }
```

</details>

## 2. 🟡 Каталог без медиазапросов

**Задача:** карточки не уже 220px, промежуток 16px, колонок сколько помещается, без переполнения на экране 200px.

**Ожидаемый результат:** при 900px — 3 колонки, при 200px — одна без горизонтальной прокрутки.

<details><summary>Подсказка</summary>

`min()` внутри `minmax()`.

</details>

<details><summary>Решение</summary>

```css
.catalog { display: grid; gap: 16px; grid-template-columns: repeat(auto-fill, minmax(min(220px, 100%), 1fr)); }
```

</details>

## 3. 🔴 Кнопки на одном уровне

**Задача:** в карточках с описаниями разной длины кнопки «В корзину» стоят по низу ряда.

**Ожидаемый результат:** у кнопок одного ряда одинаковая координата `y`.

<details><summary>Подсказка</summary>

Карточка сама — flex-колонка.

</details>

<details><summary>Решение</summary>

```css
.card { display: flex; flex-direction: column; }
.card button { margin-top: auto; align-self: start; }
```

</details>
