---
title: "Веб-платформа"
lang: ru
track: web-platform
kind: track
doc: overview
slug: web-platform
tags: [web-platform, html, css, browser, accessibility, web-vitals]
versions: "HTML Living Standard; Microsoft Edge 159 (Chromium)"
default_level: 4
status: draft
updated: 2026-12-30
---

# Веб-платформа

🌐 **Русский** · [English](overview.en.md)

## Коротко

Веб-платформа — это то, что браузер умеет сам, без фреймворков: разметка HTML, стили CSS, программные интерфейсы и правила, по которым страница загружается и рисуется. React, Angular и Blazor в итоге создают те же элементы и те же стили. Трек объясняет, как устроена страница, как сделать её понятной для людей и программ и почему она бывает медленной. Язык JavaScript разбирается в [отдельном треке](../javascript/overview.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Браузер | Edge или Chrome с инструментами разработчика (DevTools, клавиша F12); Firefox тоже подходит |
| Редактор | любой; в VS Code HTML и CSS поддерживаются без расширений |
| Локальный сервер | `python -m http.server 8000` (в Windows — `py -m http.server 8000`) |
| Тесты | Playwright Test (с уровня 6) |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | сохранить файлы в одну папку и открыть `index.html` в браузере |

## Как читать трек

Модули идут по порядку: каждый `basics` опирается на предыдущие. Сквозной пример — **«Лавка чая»**, маленький интернет-магазин: страница товара, каталог, корзина и оформление заказа.

Перед началом программировать уметь не обязательно. Для коротких проверок в консоли DevTools пригодятся основы [JavaScript](../javascript/modules/02-types-and-values/overview.ru.md): переменные, функции, вызов методов. Выводы в модулях получены в Microsoft Edge 159; в других браузерах формат вывода и стили по умолчанию могут немного отличаться.

Понятия трека собраны в [словаре](glossary.ru.md).

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Как работает страница](modules/01-how-a-page-works/overview.ru.md) — запрос, разбор HTML, DOM, скрипты, DevTools
- [02 · Семантика HTML](modules/02-html-semantics/overview.ru.md) — смысловые элементы, заголовки, ссылки и кнопки, дерево доступности
- [03 · Каскад и селекторы CSS](modules/03-css-cascade-and-selectors/overview.ru.md) — селекторы, специфичность, слои, наследование, пользовательские свойства
- [04 · Блочная модель и поток](modules/04-box-model-and-flow/overview.ru.md) — размеры блоков, отступы, позиционирование, контексты наложения
- [05 · Flexbox и Grid](modules/05-flexbox-and-grid/overview.ru.md) — раскладка в одном и двух измерениях
- [06 · Адаптивная вёрстка](modules/06-responsive-design/overview.ru.md) — viewport, медиазапросы, контейнерные запросы, гибкие размеры
- [07 · Формы](modules/07-forms/overview.ru.md) — поля, отправка, встроенная проверка ввода

### Часть 2. Продвинутые темы

- [08 · Доступность](modules/08-accessibility/overview.ru.md) — WCAG, клавиатура, фокус, ARIA, экранные дикторы
- [09 · Рендеринг в браузере](modules/09-browser-rendering/overview.ru.md) — стили, раскладка, отрисовка, композиция, цикл кадра
- [10 · Загрузка ресурсов](modules/10-resource-loading/overview.ru.md) — приоритеты, `preload`, `preconnect`, ленивая загрузка
- [11 · Изображения, шрифты и медиа](modules/11-images-fonts-media/overview.ru.md) — форматы, `srcset`, веб-шрифты, видео
- [12 · Анимации и переходы](modules/12-animations/overview.ru.md) — `transition`, `@keyframes`, переходы между видами
- [13 · Архитектура CSS](modules/13-css-architecture/overview.ru.md) — дизайн-токены, BEM, CSS Modules, utility-подход, темы

### Часть 3. Темы для опытных

- [14 · Core Web Vitals](modules/14-web-vitals/overview.ru.md) — LCP, INP, CLS, полевые и лабораторные измерения
- [15 · Диагностика производительности](modules/15-performance-diagnostics/overview.ru.md) — панели Performance и Memory, длинные задачи
- [16 · HTTP-кэш и service worker](modules/16-caching-and-service-workers/overview.ru.md) — заголовки кэша, офлайн-режим, PWA
- [17 · Безопасность в браузере](modules/17-browser-security/overview.ru.md) — Same-Origin Policy, CSP, cookie, изоляция
- [18 · Web Components](modules/18-web-components/overview.ru.md) — свои элементы, Shadow DOM, слоты

## Связанные треки

- [JavaScript](../javascript/overview.ru.md) — язык, которым управляют страницей
- [React](../react/overview.ru.md), [Angular](../angular/overview.ru.md), [Blazor](../blazor/overview.ru.md) — фреймворки поверх веб-платформы
- [Сети](../networks/overview.ru.md) — HTTP, TLS, DNS
- [Безопасность приложений](../application-security/overview.ru.md) — XSS, CSRF и защита от них
- [Rust и WebAssembly](../rust-wasm/overview.ru.md)

## Источники

- [HTML Living Standard](https://html.spec.whatwg.org/multipage/)
- [MDN: Learn web development](https://developer.mozilla.org/en-US/docs/Learn_web_development)
- [CSS Snapshot (W3C)](https://www.w3.org/TR/css/)
