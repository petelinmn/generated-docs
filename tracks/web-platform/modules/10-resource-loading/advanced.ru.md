---
title: "Загрузка ресурсов: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Загрузка ресурсов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Стили без блокировки

```html
<link rel="stylesheet" href="print.css" media="print">
<link rel="stylesheet" href="wide.css" media="(width >= 900px)">
```

Стиль с неподходящим `media` загружается с низким приоритетом и отрисовку не задерживает. Критические стили первого экрана иногда встраивают в `<style>`: меньше запросов, но они не кэшируются отдельно.

`@import` внутри CSS находят только после загрузки файла — лишний шаг в цепочке.

## Разбиение кода

```js
button.addEventListener('click', async () => {
  const { openMap } = await import('./map.js');
  openMap();
});
```

Модуль запрашивается при первом нажатии. `<link rel="modulepreload">` загружает модуль и его зависимости заранее, когда скорое использование вероятно.

## Шрифты

```html
<link rel="preload" href="tea.woff2" as="font" type="font/woff2" crossorigin>
```

Без `crossorigin` шрифт загрузится дважды: запросы шрифтов идут в режиме CORS.

## Resource Timing

```js
for (const e of performance.getEntriesByType('resource'))
  console.log(e.name, Math.round(e.duration), e.transferSize, e.nextHopProtocol);
```

`transferSize` равен 0 для ответа из кэша; для чужого источника подробности доступны только с заголовком `Timing-Allow-Origin`.

## Соединения

HTTP/2 и HTTP/3 передают много файлов по одному соединению, поэтому приёмы эпохи HTTP/1.1 (склейка всего в один файл, домены-зеркала) теперь часто вредят.

## Следующая страница

`prefetch` загружает документ или файл впрок с низким приоритетом. Speculation Rules (`<script type="speculationrules">`) в Chromium позволяют заранее загрузить или отрисовать следующую страницу.

## Лучшие практики

- Цепочку критических запросов держать короткой.
- Один-два `preload`, проверенных замером.
- Чужие скрипты подключать `async` или по действию пользователя.

## Частые ошибки

- ❌ `preload` с неверным `as` — двойная загрузка.
- ❌ `preconnect` к десятку доменов.

## Связанные материалы

- [Core Web Vitals](../14-web-vitals/overview.ru.md)

## Источники

- [MDN: Speculation Rules API](https://developer.mozilla.org/en-US/docs/Web/API/Speculation_Rules_API)
- [MDN: PerformanceResourceTiming](https://developer.mozilla.org/en-US/docs/Web/API/PerformanceResourceTiming)
