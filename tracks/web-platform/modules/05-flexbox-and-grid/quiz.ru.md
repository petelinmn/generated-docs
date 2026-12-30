---
title: "Квиз: Flexbox и Grid"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Flexbox и Grid

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что нужно для равной высоты карточек в ряду?

- A) `height: 100%`
- B) ничего сверх `display: flex`
- C) `position: absolute`
- D) `float: left`

<details><summary>Ответ</summary>

**B.** `align-items: stretch` действует по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Ширины двух элементов с `flex: 1` и `flex: 2` в контейнере 620px с `gap: 20px`?

<details><summary>Ответ</summary>

200 и 400.

</details>

## 3. 🟢 Куда пишут `gap`?

<details><summary>Ответ</summary>

Контейнеру.

</details>

## 4. 🟢 Что делает `grid-column: 1 / -1`?

<details><summary>Ответ</summary>

Растягивает элемент на все явные колонки.

</details>

## 5. 🟡 Два элемента по 400px в контейнере 600px без `gap`, `flex-shrink` 1 и 1. Ширины?

<details><summary>Ответ</summary>

По 300px.

</details>

## 6. 🟡 Найдите ошибку: длинный URL ломает ряд

```css
.item { flex: 1; }
```

<details><summary>Ответ</summary>

Нужно `min-width: 0` (и правило переноса или обрезки).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верное

- [ ] A) `auto-fill` оставляет пустые колонки.
- [ ] B) `order` меняет порядок Tab.
- [ ] C) Отступы flex-элементов не схлопываются.
- [ ] D) `z-index` у grid-элемента требует `position`.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 8. 🟡 Что значит `minmax(min(200px, 100%), 1fr)`?

<details><summary>Ответ</summary>

Колонка не уже 200px, но не шире контейнера, когда он меньше.

</details>

## 9. 🔴 Чему равно `flex: auto`?

<details><summary>Ответ</summary>

`1 1 auto`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему элементы разной базы сжимаются неодинаково при равном `flex-shrink`?

<details><summary>Ключевые пункты ответа</summary>

- нехватка делится пропорционально `shrink × basis`;
- затем учитываются минимальные размеры.

</details>
