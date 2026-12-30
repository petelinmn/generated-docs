---
title: "Квиз: Изображения, шрифты и медиа"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Изображения, шрифты и медиа

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой формат для логотипа из простых фигур?

- A) JPEG
- B) SVG
- C) GIF
- D) BMP

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что резервирует место под картинку?

<details><summary>Ответ</summary>

`width` и `height` (или `aspect-ratio`).

</details>

## 3. 🟢 Что показывает `font-display: swap`?

<details><summary>Ответ</summary>

Сразу запасной шрифт, потом замену.

</details>

## 4. 🟢 Нужны ли субтитры видео?

<details><summary>Ответ</summary>

Да, для тех, кто не слышит или смотрит без звука.

</details>

## 5. 🟡 Окно 360px, DPR 3, `sizes="100vw"`, файлы 400/800/1600. Что выберет Edge?

<details><summary>Ответ</summary>

1600.

</details>

## 6. 🟡 Какой `source` возьмёт `picture`?

<details><summary>Ответ</summary>

Первый подходящий по `media` и `type`.

</details>

## 7. 🟡 Найдите ошибку: `srcset="a.jpg 400px, b.jpg 800px"`

<details><summary>Ответ</summary>

Дескрипторы пишут `400w` и `800w`.

</details>

## 8. 🟡 Для чего `unicode-range`?

<details><summary>Ответ</summary>

Загружать поднабор только при необходимости.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Обязан ли браузер скачать меньший файл после сужения окна?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как уменьшить прыжок при замене шрифта?

<details><summary>Ключевые пункты ответа</summary>

- подобрать запасной шрифт с `size-adjust` и переопределениями метрик;
- или `font-display: optional`;
- ранняя загрузка шрифта.

</details>
