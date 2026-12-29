---
title: "Квиз: Компоновка"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Компоновка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кнопка должна ехать за правым нижним углом. Какой `Anchor`?

<details><summary>Ответ</summary>

`Bottom | Right`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `Anchor = Left | Right`?

<details><summary>Ответ</summary>

Растягивает по ширине. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Когда добавлять элемент с `Dock = Fill`?

- A) первым
- B) последним

<details><summary>Ответ</summary>

**A.** → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что выбрать для формы «подпись — поле»?

<details><summary>Ответ</summary>

`TableLayoutPanel`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Сколько DPI при 100%?

<details><summary>Ответ</summary>

96. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Сколько проходов компоновки даст добавление 100 элементов без `SuspendLayout`?

<details><summary>Ответ</summary>

100 в примере. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как задать минимальный размер окна?

<details><summary>Ответ</summary>

`MinimumSize`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что значит `SystemAware`?

<details><summary>Ответ</summary>

Чётко при DPI главного экрана, на других Windows растягивает. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 `Anchor` и `Dock` заданы оба. Что действует?

<details><summary>Ответ</summary>

Заданное последним. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Какой метод отдаёт предпочтительный размер элемента?

<details><summary>Ответ</summary>

`GetPreferredSize`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Форма, собранная кодом, не масштабируется. Что проверить?

<details><summary>Ключевые пункты ответа</summary>

- `AutoScaleDimensions` и `AutoScaleMode`;
- порядок `SuspendLayout` — настройка — `ResumeLayout`.

</details>
