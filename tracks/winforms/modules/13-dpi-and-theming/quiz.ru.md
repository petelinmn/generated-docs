---
title: "Квиз: DPI и темы оформления"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: DPI и темы оформления

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой масштаб у 120 DPI?

<details><summary>Ответ</summary>

125%. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Для какого DPI пишут размеры в коде с `AutoScaleDimensions = 96, 96`?

<details><summary>Ответ</summary>

96. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что включает тёмную тему?

<details><summary>Ответ</summary>

`Application.SetColorMode`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Следует ли теме `Color.White`?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Где задают режим DPI проекта?

<details><summary>Ответ</summary>

`ApplicationHighDpiMode`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Какой режим следит за переносом между мониторами?

<details><summary>Ответ</summary>

`PerMonitorV2`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что пересоздать вручную при `DpiChanged`?

<details><summary>Ответ</summary>

Кэшированные картинки, значки, шрифты. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как выбрать цвет по теме?

<details><summary>Ответ</summary>

`IsDarkModeEnabled`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что получает неосведомлённое о DPI приложение?

<details><summary>Ответ</summary>

Виртуальные 96 DPI и растяжение. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем масштабирует `AutoScaleMode.Font`?

<details><summary>Ответ</summary>

Размером шрифта. → [Экспертная](expert.ru.md)

</details>
