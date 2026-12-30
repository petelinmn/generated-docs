---
title: "Кэш и service worker: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Кэш и service worker: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 10](../10-resource-loading/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Покупатель возвращается в «Лавку чая» и снова качает тот же логотип и те же стили. А в метро каталог не открывается вовсе. Первое решают заголовки кэширования, второе — service worker. Ошибка в обоих случаях неприятна одинаково: пользователь видит старую цену.

К концу модуля читатель может выбрать заголовки для разных ресурсов, объяснить ревалидацию и написать простой service worker с офлайн-ответом.

## Модель: кладовая

`max-age` — «годен до»: до этой даты берём не спрашивая. `no-cache` — «перед употреблением уточнить»: ответ лежит, но сервер подтверждает, что он не изменился. `no-store` — «не хранить».

```mermaid
flowchart LR
  P["page: fetch"] --> SW["service worker (if any)"]
  SW --> HC["HTTP cache"]
  HC --> S["server"]
```

## Основные понятия

**Кэш** — сохранённая копия ответа. Выигрыш двойной: страница не ждёт сеть, а сервер не делает ту же работу снова. Цена — копия может отстать от оригинала, и всё кэширование сводится к вопросу, когда ей ещё можно верить.

**Свежий ответ** (fresh) браузер использует без обращения к серверу. Когда срок истёк, ответ становится **устаревшим** (stale): он ещё лежит, но перед использованием его проверяют.

**`ETag`** — метка версии, которую сервер прикладывает к ответу. При проверке браузер возвращает её в заголовке `If-None-Match`; если метка прежняя, сервер отвечает `304 Not Modified` без тела. Запрос по сети всё равно идёт, но качать нечего.

**Cache API** — хранилище пар «запрос — ответ», которым управляет код: сам положил, сам удалил. Оно не зависит от заголовков свежести, поэтому за устаревание отвечает автор.

**Область действия** (scope) service worker определяется путём его файла: `/sw.js` видит весь сайт, `/shop/sw.js` — только страницы под `/shop/`.

**`waitUntil` и `respondWith`** продлевают событие: первый просит не останавливать worker, пока не выполнен промис, второй передаёт браузеру ответ вместо обычного похода в сеть.

## HTTP-кэш в действии

Сервер отдаёт `v1`, а между двумя запросами меняет содержимое на `v2`:

```js
// server.mjs
import http from 'node:http';
let version = 1;
let log = [];
const server = http.createServer((req, res) => {
  log.push(req.url + (req.headers['if-none-match'] ? ' (If-None-Match)' : ''));
  if (req.url === '/') return res.end('<!doctype html><title>cache</title>');
  const headers = req.url === '/fresh' ? { 'Cache-Control': 'max-age=60' }
    : req.url === '/nostore' ? { 'Cache-Control': 'no-store' }
    : { 'Cache-Control': 'no-cache', ETag: `"v${version}"` };
  if (headers.ETag && req.headers['if-none-match'] === headers.ETag) return res.writeHead(304, headers).end();
  res.writeHead(200, headers).end('v' + version);
});
server.listen(3000);
```

В консоли открытой страницы выполняются два `fetch` одного адреса; между ними `version` становится 2:

```text
/fresh (Cache-Control max-age=60): 200 v1 | then 200 v1 | server saw: /fresh
/nostore: 200 v1 | then 200 v2 | server saw: /nostore, /nostore
/etag (no-cache + ETag): 200 v1 | then 200 v2 | server saw: /etag, /etag (If-None-Match)
/etag unchanged: 200 v1 | server saw: /etag (If-None-Match)
```

Разбор:

- `max-age`: второй запрос не дошёл до сервера, страница получила старое `v1`.
- `no-store`: два полных запроса.
- `ETag`: браузер спрашивает «не изменилось ли то, что у меня под меткой `"v1"`?». Изменилось — пришло `200` с новым телом.
- Не изменилось — сервер ответил `304` без тела, а `fetch` показывает `200`: статус 304 скрыт от страницы.

## Что чем кэшировать

| Ресурс | Заголовок |
|---|---|
| `app.3f9a1c.js`, картинки с хешем | `max-age=31536000, immutable` |
| HTML | `no-cache` |
| данные пользователя | `private, no-cache` или `no-store` |
| цены, остатки | короткий `max-age` или `no-cache` |

Имя с хешем меняется вместе с содержимым, поэтому «вечный» срок безопасен.

## Service worker

Это сценарий, который браузер запускает отдельно от страницы. Он видит запросы и решает, чем ответить. Работает только по HTTPS и на `localhost`.

```js
// sw.js
self.addEventListener('install', e => e.waitUntil(caches.open('tea-v1').then(c => c.add('/price'))));
self.addEventListener('activate', e => e.waitUntil(clients.claim()));
self.addEventListener('fetch', e => {
  if (new URL(e.request.url).pathname === '/price')
    e.respondWith(caches.match(e.request).then(hit => hit ?? fetch(e.request)));
});
```

```js
// in the page
await navigator.serviceWorker.register('/sw.js');
```

Сервер на `/price` отвечает `price 1`. Запросы после регистрации, затем без сети:

```text
controlled: true, /price = 200 price 1 | server saw: nothing
offline /price = 200 price 1
offline /nostore = ... TypeError: Failed to fetch
```

Разбор:

- `install` заранее положил `/price` в кэш `tea-v1`.
- `clients.claim()` передал уже открытую страницу под управление.
- Сервер не увидел запроса — ответил worker.
- Без сети работает только то, что положено в кэш.

## Когда что использовать

| Нужно | Решение |
|---|---|
| не качать неизменные файлы | HTTP-заголовки |
| работа без сети | service worker |
| хранить данные приложения | IndexedDB |
| мелкие настройки | `localStorage` |

Сначала настраивают заголовки: они проще и безопаснее.

## Попробуйте сами

<details>
<summary>Измените цену на сервере и перезагрузите страницу с worker.</summary>

Видна старая цена: стратегия «сначала кэш» не обращается к сети.

</details>

<details>
<summary>Поменяйте в <code>fetch</code> порядок: сначала сеть, при ошибке кэш.</summary>

Цена свежая при сети и последняя известная без неё.

</details>

<details>
<summary>Уберите <code>clients.claim()</code>.</summary>

Страница окажется под управлением только после перезагрузки.

</details>

## Ошибки новичка

- ❌ Долгий `max-age` для файла без хеша в имени.
- ❌ Путать `no-cache` и `no-store`.
- ❌ «Сначала кэш» для часто меняющихся данных.
- ❌ Кэшировать личные ответы общим кэшем.

## Итоги

- Свежесть задаёт `Cache-Control`, проверку — `ETag`.
- Хеш в имени позволяет кэшировать надолго.
- Service worker даёт офлайн и ответственность за обновление.

**Дальше:** пока речь шла о скорости. Что может навредить пользователю — [модуль 17](../17-browser-security/overview.ru.md). Стратегии и обновление worker — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Redis как кэш](../../../redis/overview.ru.md)

## Источники

- [MDN: HTTP caching](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching)
- [MDN: Using Service Workers](https://developer.mozilla.org/en-US/docs/Web/API/Service_Worker_API/Using_Service_Workers)
- [RFC 9111](https://www.rfc-editor.org/rfc/rfc9111)
