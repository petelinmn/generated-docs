---
title: "Безопасность в браузере: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Безопасность в браузере: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## CSRF

Чужой сайт заставляет браузер отправить запрос с вашими cookie. Защита: `SameSite`, токен в запросе, проверка `Origin` или `Sec-Fetch-Site`. `GET` не должен менять данные.

## iframe и postMessage

```js
window.addEventListener('message', event => {
  if (event.origin !== 'https://pay.example') return;
  handle(event.data);
});
frame.contentWindow.postMessage({ type: 'start' }, 'https://pay.example');
```

Всегда проверяют `origin` и указывают адресата. Чужое содержимое — в `<iframe sandbox>`.

## Заголовки

| Заголовок | Зачем |
|---|---|
| `Strict-Transport-Security` | только HTTPS |
| `Content-Security-Policy: frame-ancestors` | против clickjacking |
| `X-Content-Type-Options: nosniff` | не угадывать тип |
| `Referrer-Policy` | что уходит в `Referer` |
| `Permissions-Policy` | камера, геолокация и прочее |

## Чужие сценарии

Сценарий с CDN имеет все права страницы. `integrity="sha384-…" crossorigin="anonymous"` проверяет, что файл не подменён.

## Trusted Types

`require-trusted-types-for 'script'` в CSP запрещает передавать строки в опасные приёмники (`innerHTML`) без проверки.

## Лучшие практики

- Сначала `Content-Security-Policy-Report-Only` и сбор нарушений.
- Список разрешённых источников CORS, а не отражение любого `Origin`.

## Частые ошибки

- ❌ Отражать `Origin` вместе с `Allow-Credentials`.
- ❌ `href` из пользовательских данных без проверки схемы (`javascript:`).

## Связанные материалы

- [Аутентификация и сессии](../../../identity/overview.ru.md)

## Источники

- [OWASP: CSRF Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [MDN: postMessage](https://developer.mozilla.org/en-US/docs/Web/API/Window/postMessage)
