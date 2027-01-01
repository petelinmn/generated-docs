---
title: "Безопасность в браузере"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 17-browser-security
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Безопасность в браузере

🌐 **Русский** · [English](overview.en.md)

## Коротко

Браузер держит рядом вкладки банка и случайного сайта, поэтому изолирует их по источникам. Разработчик ослабляет изоляцию там, где нужно (CORS), и усиливает защиту от внедрения кода (экранирование, CSP, атрибуты cookie).

## Ключевые идеи

- Источник — схема, хост и порт.
- CORS разрешает читать ответ чужого источника; это не защита сервера.
- XSS — чужой сценарий на вашем сайте.
- CSP ограничивает, что может выполниться.
- `HttpOnly`, `Secure`, `SameSite` защищают cookie.

## Минимальный пример

```js
element.textContent = userInput; // never element.innerHTML
```

## Когда это нужно

- ✅ Всегда, если есть пользователи и чужие данные.
- ❌ Полагаться только на проверки в браузере.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | same-origin, CORS, XSS, CSP, cookie |
| [2. Продвинутая теория](advanced.ru.md) | CSRF, заголовки, iframe и postMessage, Trusted Types |
| [3. Экспертная теория](expert.ru.md) | изоляция источников, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 17-browser-security level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 17-browser-security level 6` |

## Связанные материалы

- Раньше: [07 · Формы](../07-forms/overview.ru.md)
- Дальше: [18 · Веб-компоненты](../18-web-components/overview.ru.md)
- [15 · Архитектура и безопасность (Vue)](../../../vue/modules/15-architecture-and-security/overview.ru.md)
- [11 · Потоки и ограничения (Rust Wasm)](../../../rust-wasm/modules/11-threads-and-limits/overview.ru.md)
