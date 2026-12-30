---
title: "Упражнения: Семантика HTML"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Семантика HTML

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Почините меню

**Задача:** переписать `<div class="menu"><div onclick="location.hash='catalog'">Catalog</div></div>` по смыслу.

**Ожидаемый результат:** ссылка доступна клавишей Tab, блок виден как навигация.

<details><summary>Подсказка</summary>

`nav`, список и `a href`.

</details>

<details><summary>Решение</summary>

```html
<nav aria-label="Main">
  <ul>
    <li><a href="#catalog">Catalog</a></li>
  </ul>
</nav>
```

</details>

## 2. 🟡 Оглавление страницы

**Задача:** напечатать заголовки страницы с отступом по уровню.

**Ожидаемый результат:** для страницы товара — `Green tea`, под ним с отступом `Brewing`.

<details><summary>Подсказка</summary>

Номер уровня — второй символ `localName`.

</details>

<details><summary>Решение</summary>

```js
document.querySelectorAll('h1, h2, h3, h4, h5, h6').forEach(h => {
  console.log('  '.repeat(Number(h.localName[1]) - 1) + h.textContent);
});
```

```text
Green tea
  Brewing
```

</details>

## 3. 🔴 Найдите картинки без alt

**Задача:** вывести `src` всех картинок без атрибута `alt`, отличая их от декоративных с `alt=""`.

**Ожидаемый результат:** для `<img src="a.png" alt=""><img src="b.png">` — только `b.png`.

<details><summary>Подсказка</summary>

Селектор `:not([alt])`.

</details>

<details><summary>Решение</summary>

```js
document.querySelectorAll('img:not([alt])').forEach(img => console.log(img.getAttribute('src')));
```

</details>
