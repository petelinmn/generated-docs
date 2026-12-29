---
title: "Квиз: Графика и анимация"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Графика и анимация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что описывает `Path.Data`?

<details><summary>Ответ</summary>

Геометрию контура. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает анимация после конца по умолчанию?

<details><summary>Ответ</summary>

Удерживает значение. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как снять анимацию?

<details><summary>Ответ</summary>

`BeginAnimation(property, null)`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что анимировать для перемещения?

- A) `Margin`
- B) `TranslateTransform`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что такое easing?

<details><summary>Ответ</summary>

Функция неравномерности во времени. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Изменили элемент массива `Values`. Перерисуется ли график?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что включает перерисовку при смене свойства?

<details><summary>Ответ</summary>

`AffectsRender`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сколько визуальных потомков у элемента, рисующего в `OnRender`?

<details><summary>Ответ</summary>

Ноль, если своих нет. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как сделать картинку из элемента?

<details><summary>Ответ</summary>

`RenderTargetBitmap`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Заморожена кисть. Можно ли анимировать её цвет?

<details><summary>Ответ</summary>

Нет, только копию. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как нарисовать 10 000 точек с выбором мышью?

<details><summary>Ключевые пункты ответа</summary>

- `DrawingVisual` в своём хосте;
- проверка попадания `VisualTreeHelper.HitTest`.

</details>
