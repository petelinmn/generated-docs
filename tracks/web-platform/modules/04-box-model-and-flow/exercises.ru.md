---
title: "Упражнения: Блочная модель и поток"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Блочная модель и поток

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Квадратная плитка

**Задача:** плитка ровно 200×200 с внутренним отступом 16px и рамкой 2px.

**Ожидаемый результат:** `getBoundingClientRect()` даёт 200 и 200.

<details><summary>Подсказка</summary>

`box-sizing`.

</details>

<details><summary>Решение</summary>

```css
.tile { box-sizing: border-box; width: 200px; height: 200px; padding: 16px; border: 2px solid; }
```

</details>

## 2. 🟡 Значок на карточке

**Задача:** «new» в правом верхнем углу карточки с отступом 8px.

**Ожидаемый результат:** значок движется вместе с карточкой.

<details><summary>Подсказка</summary>

Нужен позиционированный родитель.

</details>

<details><summary>Решение</summary>

```css
.card { position: relative; }
.badge { position: absolute; inset-block-start: 8px; inset-inline-end: 8px; }
```

</details>

## 3. 🔴 Меню под окном

**Задача:** меню внутри шапки (`z-index: 1`) должно быть выше блока с `z-index: 2`.

**Ожидаемый результат:** `elementFromPoint` возвращает меню.

<details><summary>Подсказка</summary>

Менять нужно шапку, а не меню.

</details>

<details><summary>Решение</summary>

Поднять саму шапку или убрать у неё контекст:

```css
#header { z-index: 3; }
```

Увеличение `z-index` у меню не поможет.

</details>
