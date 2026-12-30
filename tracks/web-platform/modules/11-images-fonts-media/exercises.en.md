---
title: "Exercises: Images, fonts and media"
lang: en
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

# Exercises: Images, fonts and media

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An image without a jump

**Task:** a fluid 4 : 3 image that does not jump while loading.

**Expected result:** a layout shift of 0.

<details><summary>Hint</summary>

Attributes and `height: auto`.

</details>

<details><summary>Solution</summary>

```html
<img src="tea.jpg" width="800" height="600" alt="Green tea" style="max-width:100%;height:auto">
```

</details>

## 2. 🟡 What the browser chose

**Task:** print the chosen file and displayed width for all images.

**Expected result:** a line per image.

<details><summary>Hint</summary>

`currentSrc`.

</details>

<details><summary>Solution</summary>

```js
for (const img of document.images) console.log(img.currentSrc, img.width);
```

</details>

## 3. 🔴 A card grid

**Task:** an image in a grid takes the full width below 600px, half below 900px and a third beyond. Write `sizes`.

**Expected result:** the chosen file fits the column.

<details><summary>Hint</summary>

Conditions go in order, the last value has no condition.

</details>

<details><summary>Solution</summary>

```html
<img srcset="t-400.jpg 400w, t-800.jpg 800w, t-1200.jpg 1200w"
     sizes="(width < 600px) 100vw, (width < 900px) 50vw, 33vw"
     src="t-400.jpg" width="400" height="300" alt="Tea">
```

</details>
