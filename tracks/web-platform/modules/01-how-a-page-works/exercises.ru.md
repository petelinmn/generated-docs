---
title: "Упражнения: Как работает страница"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Как работает страница

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Счётчик элементов

**Задача:** вывести в консоль число элементов на странице «Лавки чая» внутри `body`.

**Ожидаемый результат:** число для вашей разметки (для исходной — 4).

<details><summary>Подсказка</summary>

`querySelectorAll('*')`.

</details>

<details><summary>Решение</summary>

```js
console.log(document.body.querySelectorAll('*').length);
```

Четыре элемента: `h1`, `p`, `strong`, `script`.

</details>

## 2. 🟡 Безопасное приветствие

**Задача:** показать имя из параметра `?name=` так, чтобы разметка в имени не выполнялась.

**Ожидаемый результат:** для `?name=<b>x</b>` на странице виден текст `<b>x</b>`.

<details><summary>Подсказка</summary>

`URLSearchParams` и `textContent`.

</details>

<details><summary>Решение</summary>

```js
const name = new URLSearchParams(location.search).get('name') ?? 'guest';
document.querySelector('h1').textContent = `Hello, ${name}`;
```

</details>

## 3. 🔴 Хронология загрузки

**Задача:** вывести время наступления `DOMContentLoaded` и `load` от начала навигации.

**Ожидаемый результат:** две строки, вторая не меньше первой.

<details><summary>Подсказка</summary>

`performance.getEntriesByType('navigation')`; значения заполняются после `load`.

</details>

<details><summary>Решение</summary>

```js
addEventListener('load', () => setTimeout(() => {
  const [nav] = performance.getEntriesByType('navigation');
  console.log('DOMContentLoaded', Math.round(nav.domContentLoadedEventEnd));
  console.log('load', Math.round(nav.loadEventEnd));
}));
```

`setTimeout` нужен, чтобы обработчик `load` уже завершился.

</details>
