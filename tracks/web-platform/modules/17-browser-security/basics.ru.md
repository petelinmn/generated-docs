---
title: "Безопасность в браузере: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Безопасность в браузере: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 07](../07-forms/overview.ru.md), [модуль 16](../16-caching-and-service-workers/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» показывает отзывы покупателей, а каталог берёт из отдельного API. Отзыв с тегом `img` и сценарием внутри может украсть сеанс у всех, кто его прочтёт, а запрос к API внезапно «блокируется CORS».

К концу модуля читатель может объяснить, что браузер запрещает и почему, настроить CORS, вывести чужой текст безопасно и ограничить сценарии политикой.

## Модель: квартиры в доме

У каждого источника (origin) своя квартира: свои cookie, хранилище и DOM. Сосед не может зайти. CORS — приглашение конкретному соседу. XSS — чужой, попавший внутрь вашей квартиры: стены от него уже не защищают.

```mermaid
flowchart LR
  A["https://shop.example"] -->|fetch| B["https://api.example"]
  B -->|response + Access-Control-Allow-Origin| A
```

Источник — тройка схема, хост, порт. `http://localhost:3000` и `http://localhost:4000` — разные.

## Основные понятия

**Политика одного источника** (same-origin policy) — базовое правило браузера: сценарий одной страницы не читает данные другого источника. Без неё любой открытый сайт мог бы прочитать вашу почту в соседней вкладке, пользуясь вашими же cookie.

**Cookie** — небольшое значение, которое сервер просит браузер сохранить и присылать с запросами к нему. Обычно в нём лежит идентификатор сеанса: кто его получил, тот и есть вы. Поэтому cookie защищают отдельными атрибутами.

**CORS** (Cross-Origin Resource Sharing) — способ сервера сказать браузеру: «странице с такого-то источника этот ответ читать можно». Решает сервер, исполняет браузер; запросы из консольной утилиты или другого сервера эти правила не затрагивают.

**XSS** (cross-site scripting) — выполнение на вашем сайте сценария, который написал не вы. Он работает с правами страницы: читает DOM, отправляет запросы от имени пользователя, подменяет формы.

**Экранирование** — превращение специальных символов в безобидные: `<` становится `&lt;`, и браузер показывает знак, а не начинает тег.

**CSP** (Content Security Policy) — список правил от сервера о том, откуда странице можно брать сценарии, стили и картинки. Она не чинит уязвимость, но не даёт внедрённому коду выполниться.

## CORS

Сервер API на порту 4000, страница — на 3000:

```js
// api.mjs
import http from 'node:http';
http.createServer((req, res) => {
  console.log(req.method, req.url);
  if (req.url === '/open' || req.url === '/put') res.setHeader('Access-Control-Allow-Origin', '*');
  if (req.method === 'OPTIONS') return res.writeHead(204, { 'Access-Control-Allow-Methods': 'PUT' }).end();
  res.end('ok data');
}).listen(4000);
```

```text
GET /closed: TypeError: Failed to fetch | api saw: GET /closed
GET /open (ACAO *): ok data | api saw: GET /open
PUT /put: ok data | api saw: OPTIONS /put, PUT /put
```

Разбор:

- Запрос `/closed` **дошёл до сервера** и был выполнен; браузер лишь не отдал ответ странице. CORS не защищает сервер от действий.
- Заголовок `Access-Control-Allow-Origin` разрешил чтение.
- Для `PUT` браузер сначала спросил разрешение запросом `OPTIONS` (preflight).

С cookie `*` не годится: нужен конкретный источник и `Access-Control-Allow-Credentials: true`.

## Cookie и хранилище

```js
// server sends: Set-Cookie: sid=1; HttpOnly; SameSite=Lax   and   Set-Cookie: theme=dark
console.log('document.cookie = ' + document.cookie);
```

```text
document.cookie = theme=dark
other origin sees localStorage token: null
```

`HttpOnly`-cookie не видна сценарию, а хранилище другого источника недоступно.

| Атрибут | Защищает от |
|---|---|
| `HttpOnly` | чтения сценарием |
| `Secure` | передачи без HTTPS |
| `SameSite=Lax` / `Strict` | отправки с чужих сайтов (CSRF) |

## XSS

```js
const review = '<img src="x" onerror="console.log(\'xss: onerror from innerHTML\')">';
box.innerHTML = review;          // runs the code
box.textContent = '<img src=x onerror=alert(1)>';  // shows text
console.log('textContent gives: ' + box.innerHTML);
```

```text
xss: onerror from innerHTML
textContent gives: &lt;img src=x onerror=alert(1)&gt;
```

`innerHTML` разбирает строку как разметку, и обработчик выполняется. `textContent` оставляет текст текстом.

## CSP: вторая линия

Политика в заголовке говорит, какие сценарии разрешены. Страница с `Content-Security-Policy: script-src 'self' 'nonce-abc'`:

```html
<body>
<script>window.a = 'no nonce';</script>
<script nonce="abc">
  console.log('inline with nonce ran');
  document.addEventListener('securitypolicyviolation', e => console.log('violation: ' + e.effectiveDirective));
  const s = document.createElement('script'); s.textContent = 'window.b = 1'; document.body.append(s);
  document.body.insertAdjacentHTML('beforeend', '<img src="/none" onerror="window.c = 1">');
</script>
```

```text
inline with nonce ran
violation: script-src-elem
violation: script-src-elem
violation: script-src-attr
```

Выполнился только сценарий с верным `nonce`. Первое нарушение `script-src-elem` — от сценария в разметке: событие доставляется асинхронно, и слушатель, добавленный позже, всё равно его получает; второе — от вставленного сценария. Вставленный сценарий без него и обработчик в атрибуте заблокированы. `nonce` — случайный и новый на каждый ответ.

## Когда что использовать

Вывод чужого текста — `textContent` или шаблоны фреймворка. Если нужна чужая разметка — проверенная библиотека очистки (DOMPurify). CSP добавляют всегда как второй слой, а не вместо экранирования.

## Попробуйте сами

<details>
<summary>Уберите <code>Access-Control-Allow-Origin</code> у <code>/put</code>.</summary>

`OPTIONS` не даст разрешения, и `PUT` не будет отправлен вовсе.

</details>

<details>
<summary>Уберите <code>HttpOnly</code> у <code>sid</code>.</summary>

`document.cookie` покажет и `sid`, а внедрённый сценарий сможет его украсть.

</details>

<details>
<summary>Добавьте в политику <code>'unsafe-inline'</code> вместо nonce.</summary>

Выполнятся все встроенные сценарии и обработчики: защита от XSS почти исчезнет.

</details>

## Ошибки новичка

- ❌ Чужие данные в `innerHTML`.
- ❌ «CORS защищает API».
- ❌ Токены в `localStorage` без оценки риска XSS.
- ❌ Секреты в коде страницы.

## Итоги

- Изоляция — по источникам.
- CORS ослабляет её для чтения ответов.
- Чужой текст выводят как текст; CSP страхует.
- Проверки прав — на сервере.

**Дальше:** последний модуль — как делать собственные изолированные элементы, [модуль 18](../18-web-components/overview.ru.md). CSRF, iframe и заголовки — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [MDN: Same-origin policy](https://developer.mozilla.org/en-US/docs/Web/Security/Defenses/Same-origin_policy)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
