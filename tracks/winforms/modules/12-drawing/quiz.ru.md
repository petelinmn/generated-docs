---
title: "Квиз: Рисование GDI+"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Рисование GDI+

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где рисуют элемент?

<details><summary>Ответ</summary>

`OnPaint` / `Paint`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как попросить перерисовку?

<details><summary>Ответ</summary>

`Invalidate()`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что убирает мерцание?

<details><summary>Ответ</summary>

`DoubleBuffered = true`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что рисует линии?

<details><summary>Ответ</summary>

`Pen`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Освобождать ли `Brushes.Red`?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Какой ресурс не освободит сборщик после `GetHbitmap`?

<details><summary>Ответ</summary>

Объект GDI `HBITMAP`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как вернуть преобразование координат?

<details><summary>Ответ</summary>

`Save` / `Restore`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем рисовать текст как у стандартных элементов?

<details><summary>Ответ</summary>

`TextRenderer`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что такое `WM_PAINT`?

<details><summary>Ответ</summary>

Сообщение с требованием перерисовать. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что делает `Refresh`?

<details><summary>Ответ</summary>

`Invalidate` + `Update`. → [Экспертная](expert.ru.md)

</details>
