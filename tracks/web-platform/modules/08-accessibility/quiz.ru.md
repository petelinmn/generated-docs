---
title: "Квиз: Доступность"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Доступность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что объявит программа чтения для кнопки с одной иконкой `aria-hidden`?

- A) имя файла
- B) только роль «кнопка»
- C) ничего
- D) `title` страницы

<details><summary>Ответ</summary>

**B.** Имени нет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что задаёт порядок обхода `Tab`?

<details><summary>Ответ</summary>

Порядок в DOM (и `tabindex`).

</details>

## 3. 🟢 Достаточен ли контраст 2,85 : 1 для обычного текста?

<details><summary>Ответ</summary>

Нет, нужно 4,5 : 1.

</details>

## 4. 🟢 Выберите верное

- [ ] A) `div role="button"` получает фокус сам.
- [ ] B) `disabled` кнопка исключена из обхода.
- [ ] C) `aria-hidden` убирает элемент из обхода `Tab`.
- [ ] D) `inert` убирает поддерево из обхода.

<details><summary>Ответ</summary>

**B, D.**

</details>

## 5. 🟡 Какое имя у `<a href="#x" aria-label="Green tea details">More</a>`?

<details><summary>Ответ</summary>

«Green tea details».

</details>

## 6. 🟡 Как объявить «добавлено в корзину», не уводя фокус?

<details><summary>Ответ</summary>

Живая область `role="status"`, существующая заранее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Будет ли рамка `:focus-visible` после щелчка по кнопке?

<details><summary>Ответ</summary>

Нет; у поля ввода — да.

</details>

## 8. 🟡 Найдите ошибку: `<button style="order:-1">` для «поставить кнопку первой»

<details><summary>Ответ</summary>

Меняется только вид; обход идёт по DOM.

</details>

## 9. 🔴 Что сильнее: `aria-label` или `aria-labelledby`?

<details><summary>Ответ</summary>

`aria-labelledby`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как строить клавиатуру для вкладок?

<details><summary>Ключевые пункты ответа</summary>

- один вход по `Tab`;
- стрелки внутри группы, roving tabindex;
- `aria-selected` у активной.

</details>
