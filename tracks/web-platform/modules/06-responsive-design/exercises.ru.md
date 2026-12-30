---
title: "Упражнения: Адаптивная вёрстка"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Адаптивная вёрстка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Две колонки с планшета

**Задача:** каталог в одну колонку, от 700px — в две.

**Ожидаемый результат:** при 699px одна колонка, при 700px две.

<details><summary>Подсказка</summary>

`@media (width >= 700px)`.

</details>

<details><summary>Решение</summary>

```css
.catalog { display: grid; gap: 1rem; }
@media (width >= 700px) { .catalog { grid-template-columns: 1fr 1fr; } }
```

</details>

## 2. 🟡 Карточка по месту

**Задача:** карточка горизонтальна, если ей досталось не меньше 450px.

**Ожидаемый результат:** в боковой колонке — вертикальная.

<details><summary>Подсказка</summary>

Нужна обёртка-контейнер.

</details>

<details><summary>Решение</summary>

```css
.slot { container-type: inline-size; }
@container (width >= 450px) { .card { display: flex; gap: 1rem; } }
```

</details>

## 3. 🔴 Следить за точкой перелома

**Задача:** печатать `wide: true/false` при переходе через 900px.

**Ожидаемый результат:** сообщение только при пересечении границы, а не на каждое изменение размера.

<details><summary>Подсказка</summary>

`matchMedia` и событие `change`.

</details>

<details><summary>Решение</summary>

```js
const wide = matchMedia('(width >= 900px)');
wide.addEventListener('change', e => console.log('wide: ' + e.matches));
```

</details>
