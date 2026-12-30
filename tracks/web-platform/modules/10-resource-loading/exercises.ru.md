---
title: "Упражнения: Загрузка ресурсов"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Загрузка ресурсов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Список блокирующих ресурсов

**Задача:** вывести ресурсы, задержавшие отрисовку.

**Ожидаемый результат:** адреса с `renderBlockingStatus === 'blocking'`.

<details><summary>Подсказка</summary>

Resource Timing.

</details>

<details><summary>Решение</summary>

```js
performance.getEntriesByType('resource')
  .filter(e => e.renderBlockingStatus === 'blocking')
  .forEach(e => console.log(e.name));
```

Свойство есть в Chromium; в других браузерах его может не быть.

</details>

## 2. 🟡 Карта по требованию

**Задача:** загрузить `map.js` только после нажатия, не загружая повторно.

**Ожидаемый результат:** в Network один запрос при двух нажатиях.

<details><summary>Подсказка</summary>

Модуль кэшируется сам.

</details>

<details><summary>Решение</summary>

```js
document.querySelector('#map').addEventListener('click', async () => {
  const { openMap } = await import('./map.js');
  openMap();
});
```

</details>

## 3. 🔴 Исправьте страницу

**Задача:** у `head` синхронный чужой скрипт, шрифт из CSS приходит поздно, главная картинка ленивая. Переписать разметку.

**Ожидаемый результат:** скрипт не блокирует, шрифт запрошен рано, картинка не отложена.

<details><summary>Подсказка</summary>

`async`, `preload`, `fetchpriority`.

</details>

<details><summary>Решение</summary>

```html
<head>
  <link rel="preload" href="tea.woff2" as="font" type="font/woff2" crossorigin>
  <link rel="stylesheet" href="styles.css">
  <script src="https://example.com/analytics.js" async></script>
</head>
<body>
  <img src="hero.jpg" width="800" height="400" fetchpriority="high" alt="Green tea">
</body>
```

</details>
