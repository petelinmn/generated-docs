---
title: "Загрузка ресурсов: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Загрузка ресурсов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-how-a-page-works/overview.ru.md), [модуль 09](../09-browser-rendering/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Покупатель открывает «Лавку чая» с телефона и две секунды смотрит на белый экран, а потом ещё ждёт фотографию товара. Скрипты тут быстрые — медленно приходят файлы, причём не в том порядке. Браузер расставляет приоритеты сам, но не знает, что вот эта картинка главная, а вон те двадцать никто не увидит.

К концу модуля читатель может объяснить, какие файлы задерживают первый показ, прочитать порядок запросов и подсказать браузеру приоритеты.

## Модель: очередь на кухне

Повар (браузер) получает заказы по мере чтения меню (HTML). Без одних блюд стол не накрыть (стили), другие можно принести потом (картинки внизу). Подсказки — это пометки «срочно» и «позже».

```mermaid
sequenceDiagram
  participant B as browser
  participant S as server
  B->>S: GET /page
  S->>B: HTML
  B->>S: CSS, scripts, images in view
  Note over B: first render waits for CSS
  B->>S: lazy images, when the user scrolls near
```

## Что блокирует отрисовку

| Ресурс | Блокирует отрисовку | Блокирует разбор |
|---|---|---|
| CSS в `head` | да | нет |
| `script` без атрибутов в `head` | да | да |
| `defer`, модуль, `async` | нет (обычно) | нет |
| картинки | нет | нет |
| шрифты | задерживают текст, не страницу | нет |

Почему CSS блокирует: иначе страница мелькнула бы без оформления и перестроилась.

## Порядок запросов на деле

```html
<!doctype html><meta charset="utf-8">
<link rel="preload" href="/late.png" as="image">
<link rel="stylesheet" href="/s.css">
<script src="/a.js" defer></script>
<body>
<img src="/hero.png" fetchpriority="high">
<img src="/normal.png">
<div style="height:5000px"></div>
<img src="/lazy.png" loading="lazy" width="100" height="100">
```

Локальный сервер записывает запросы; окно 800×600. Сначала — при загрузке, затем после прокрутки вниз:

```text
requests: /load /late.png /s.css /hero.png /a.js /normal.png
after scroll: /lazy.png
```

А браузер сам сообщает, что блокировало отрисовку:

```js
console.log(performance.getEntriesByType('resource')
  .map(e => `${new URL(e.name).pathname} ${e.initiatorType} ${e.renderBlockingStatus}`).join('\n'));
```

```text
/late.png link non-blocking
/s.css link blocking
/a.js script non-blocking
/hero.png img non-blocking
/normal.png img non-blocking
/favicon.ico other non-blocking
/lazy.png img non-blocking
```

Разбор:

- `preload` поставил `late.png` в очередь первым, хотя в разметке картинки нет.
- `hero.png` с высоким приоритетом запрошен раньше отложенного скрипта.
- `lazy.png` не запрашивался, пока пользователь не приблизился.
- Из всех ресурсов отрисовку задерживает только таблица стилей.

Порядок отправки — не то же самое, что порядок получения: быстрый файл может обогнать.

## Подсказки

| Разметка | Что значит |
|---|---|
| `<link rel="preload" as="…">` | нужно этой странице, запроси сейчас |
| `<link rel="preconnect">` | скоро пойдут запросы на этот сервер: DNS, TCP, TLS заранее |
| `<link rel="dns-prefetch">` | только разрешить имя |
| `<link rel="prefetch">` | пригодится на следующей странице |
| `fetchpriority="high/low"` | поправка к приоритету |
| `loading="lazy"` | отложить картинку или `iframe` |

`preload` полезен для того, что браузер находит поздно: шрифт из CSS, картинка из фона.

## Ленивая загрузка и прыжки

Картинке задают `width` и `height`, чтобы место было занято до прихода файла. Главную картинку первого экрана **не** делают ленивой: так она придёт позже.

## Вес и кэш

Подсказки меняют порядок, но не объём. Сначала убирают лишнее, затем сжимают (gzip, Brotli на сервере), затем кэшируют — о кэше [модуль 16](../16-caching-and-service-workers/overview.ru.md).

## Как смотреть

Вкладка Network: столбцы Priority и Initiator, водопад (waterfall), замедление сети. Галочка Disable cache имитирует первый визит.

## Когда что использовать

| Ситуация | Решение |
|---|---|
| шрифт появляется поздно | `preload` с `crossorigin` |
| картинки с отдельного домена | `preconnect` |
| длинная лента | `loading="lazy"` |
| главная картинка | обычная, `fetchpriority="high"` |
| большой скрипт редкой функции | `import()` по требованию |

## Попробуйте сами

<details>
<summary>Уберите <code>preload</code>.</summary>

`late.png` не запросится вовсе: в этой странице её никто не использует. Ненужный `preload` — это лишний трафик и предупреждение в консоли.

</details>

<details>
<summary>Добавьте <code>loading="lazy"</code> главной картинке.</summary>

Запрос начнётся позже: браузер сначала дождётся раскладки, чтобы узнать, видна ли картинка.

</details>

<details>
<summary>Уберите <code>defer</code> у скрипта.</summary>

Скрипт начнёт блокировать разбор и отрисовку.

</details>

## Ошибки новичка

- ❌ `preload` всего: всё срочное — ничего не срочно.
- ❌ Ленивая главная картинка.
- ❌ Картинки без размеров.
- ❌ Измерения только на быстрой сети с прогретым кэшем.

## Итоги

- Первый показ ждёт стилей и блокирующих скриптов.
- `preload`, `preconnect`, `fetchpriority` меняют очередь.
- `lazy` экономит трафик на невидимом.
- Network показывает правду о порядке.

**Дальше:** самые тяжёлые файлы — картинки и шрифты: [модуль 11](../11-images-fonts-media/overview.ru.md). Разбиение кода и замеры из скрипта — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Семантика HTML](../02-html-semantics/overview.ru.md)

## Источники

- [web.dev: Understand the critical path](https://web.dev/learn/performance/understanding-the-critical-path)
- [web.dev: Fetch Priority](https://web.dev/articles/fetch-priority)
- [MDN: rel=preload](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/rel/preload)
