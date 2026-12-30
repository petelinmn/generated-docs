---
title: "Упражнения: Изображения, шрифты и медиа"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Изображения, шрифты и медиа

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Картинка без прыжка

**Задача:** гибкая картинка 4 : 3, не прыгающая при загрузке.

**Ожидаемый результат:** сдвиг раскладки 0.

<details><summary>Подсказка</summary>

Атрибуты и `height: auto`.

</details>

<details><summary>Решение</summary>

```html
<img src="tea.jpg" width="800" height="600" alt="Green tea" style="max-width:100%;height:auto">
```

</details>

## 2. 🟡 Что выбрал браузер

**Задача:** вывести для всех картинок выбранный файл и отображаемую ширину.

**Ожидаемый результат:** строка на картинку.

<details><summary>Подсказка</summary>

`currentSrc`.

</details>

<details><summary>Решение</summary>

```js
for (const img of document.images) console.log(img.currentSrc, img.width);
```

</details>

## 3. 🔴 Сетка карточек

**Задача:** картинка в сетке занимает всю ширину до 600px, половину до 900px и треть дальше. Написать `sizes`.

**Ожидаемый результат:** выбранный файл соответствует колонке.

<details><summary>Подсказка</summary>

Условия идут по порядку, последнее значение — без условия.

</details>

<details><summary>Решение</summary>

```html
<img srcset="t-400.jpg 400w, t-800.jpg 800w, t-1200.jpg 1200w"
     sizes="(width < 600px) 100vw, (width < 900px) 50vw, 33vw"
     src="t-400.jpg" width="400" height="300" alt="Tea">
```

</details>
