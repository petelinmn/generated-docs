---
title: "HTTP-сервис на Node.js: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-24
---

# HTTP-сервис на Node.js: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

HTTP — язык общения клиентов и серверов: клиент отправляет запрос (метод, адрес, заголовки, тело), сервер возвращает ответ (код состояния, заголовки, тело). Модуль собирает из прошлых модулей небольшой сервис заказов на встроенном `node:http`: маршрутизация, чтение JSON, проверка данных, коды ответов и корректная остановка. Сервис опирается на асинхронность ([модуль 12](../12-promises-and-async-await/basics.ru.md)), потоки и чтение тела по частям ([модуль 16](../16-nodejs-files-streams-processes/basics.ru.md)), собственные ошибки со статусом ([модуль 14](../14-errors-and-debugging/basics.ru.md)), проверку входных данных ([модуль 20](../20-security/basics.ru.md)) и тесты, которые можно писать против запущенного сервера ([модуль 15](../15-testing/basics.ru.md)).

К концу модуля читатель умеет:

- создать HTTP-сервер и разобрать адрес запроса (путь, параметры запроса);
- прочитать тело запроса с ограничением размера и разобрать JSON;
- выбирать коды ответа: 200, 201, 204, 400, 404, 405, 413, 422, 500;
- остановить сервер корректно и проверить сервис вызовами `fetch`.

Примеры запускались на Node.js 24.15. Вспомогательная функция `withServer` (она есть в каждом примере, здесь показана один раз) поднимает сервер на свободном порту loopback, выполняет запросы и закрывает сервер.

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
```

## Сервер, запрос и ответ

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
await withServer(
  (req, res) => {
    res.writeHead(200, { "content-type": "application/json; charset=utf-8" });
    res.end(JSON.stringify({ method: req.method, url: req.url }));
  },
  async (base) => {
    const r = await fetch(`${base}/hello?x=1`);
    console.log(r.status, r.headers.get("content-type"), await r.text());
  },
);
```

```text
200 application/json; charset=utf-8 {"method":"GET","url":"/hello?x=1"}
```

- `http.createServer((req, res) => ...)` — обработчик вызывается на каждый запрос.
- `res.writeHead(status, headers)` и `res.end(body)` формируют ответ; `res.statusCode` и `res.setHeader` — построчный вариант.
- `fetch` в Node.js 24 — готовый клиент для проверки.

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
await withServer(
  (req, res) => {
    res.setHeader("x-trace", "abc");
    res.statusCode = 202;
    res.write("part 1, ");
    res.end("part 2");
  },
  async (base) => {
    const r = await fetch(base);
    console.log(r.status, r.headers.get("x-trace"), await r.text());
    const h = await fetch(base, { method: "HEAD" });
    console.log(h.status, JSON.stringify(await h.text()));
  },
);
```

```text
202 abc part 1, part 2
202 ""
```

## Разбор адреса запроса

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
await withServer(
  (req, res) => {
    const url = new URL(req.url, "http://localhost");     // req.url is only the path and query
    res.end(JSON.stringify({ path: url.pathname, query: Object.fromEntries(url.searchParams) }));
  },
  async (base) => console.log(await (await fetch(`${base}/a/b?x=1&y=two`)).text()),
);
```

```text
{"path":"/a/b","query":{"x":"1","y":"two"}}
```

`req.url` содержит только путь и строку запроса. Полный адрес собирают через `new URL(req.url, "http://localhost")` — тогда доступны `pathname` и `searchParams`.

## Маршрутизация

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
const routes = [
  ["GET", new URLPattern({ pathname: "/users/:id" }), (m) => ({ id: m.pathname.groups.id })],
  ["GET", new URLPattern({ pathname: "/health" }), () => ({ ok: true })],
];

function router(req, res) {
  const url = new URL(req.url, "http://localhost");
  const send = (status, body) => (res.writeHead(status, { "content-type": "application/json" }), res.end(JSON.stringify(body)));
  const matched = routes.filter(([, pattern]) => pattern.test(url));
  if (matched.length === 0) return send(404, { error: "not found" });
  const route = matched.find(([method]) => method === req.method);
  if (!route) return send(405, { error: "method not allowed", allow: [...new Set(matched.map(([m]) => m))] });
  const [, pattern, handler] = route;
  send(200, handler(pattern.exec(url)));
}

await withServer(router, async (base) => {
  for (const [method, path] of [["GET", "/users/42"], ["GET", "/health"], ["POST", "/health"], ["GET", "/nope"]]) {
    const r = await fetch(base + path, { method });
    console.log(method, path, r.status, await r.text());
  }
});
```

```text
GET /users/42 200 {"id":"42"}
GET /health 200 {"ok":true}
POST /health 405 {"error":"method not allowed","allow":["GET"]}
GET /nope 404 {"error":"not found"}
```

Для маршрутов подходит глобальный `URLPattern` (шаблон `/users/:id` и `groups`). Правила: нет пути — `404`; путь есть, метода нет — `405` и заголовок `Allow`.

## Чтение тела

```js
import http from "node:http";

async function withServer(handler, run) {
  const server = http.createServer(handler);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));       // port 0: the OS picks a free port
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    return await run(base, server);
  } finally {
    server.closeAllConnections();
    await new Promise((r) => server.close(r));
  }
}
async function readJson(req, limit = 1024) {
  let size = 0;
  const chunks = [];
  for await (const chunk of req) {
    size += chunk.length;
    if (size > limit) throw Object.assign(new Error("payload too large"), { status: 413 });
    chunks.push(chunk);
  }
  try {
    return JSON.parse(Buffer.concat(chunks).toString("utf8"));
  } catch {
    throw Object.assign(new Error("invalid JSON"), { status: 400 });
  }
}

const handler = async (req, res) => {
  try {
    const body = await readJson(req);
    res.writeHead(201, { "content-type": "application/json" }).end(JSON.stringify({ got: body }));
  } catch (e) {
    res.writeHead(e.status ?? 500, { "content-type": "application/json" }).end(JSON.stringify({ error: e.message }));
  }
};

await withServer(handler, async (base) => {
  const post = (body) => fetch(base, { method: "POST", body });
  for (const body of ['{"a":1}', "{oops", JSON.stringify({ big: "x".repeat(2000) })]) {
    const r = await post(body);
    console.log(r.status, await r.text());
  }
});
```

```text
201 {"got":{"a":1}}
400 {"error":"invalid JSON"}
413 {"error":"payload too large"}
```

`req` — читаемый поток. Тело читают по чанкам, считая размер, и только потом разбирают JSON: неверный JSON — `400`, слишком большое тело — `413`.

## Аналогия: окно приёма заявок

Сервис — окно в учреждении. Посетитель приходит с заявкой (запрос): в ней сказано, что сделать (метод), к какому разделу обратиться (путь), какие параметры (строка запроса) и какие документы приложены (тело). Служащий проверяет полноту и формат (валидация), выполняет и возвращает ответ с номером результата: «принято» (201), «нет такого» (404), «заполнено неверно» (422), «слишком много бумаг» (413). Служащий никогда не рассказывает посетителю, что у него сломался шкаф: подробности ошибок остаются в журнале (500 без деталей).

```mermaid
sequenceDiagram
    participant C as client (fetch)
    participant S as server (node:http)
    C->>S: POST /orders {"sku":"B-2","qty":3}
    S->>S: readJson (limit 1 KB)
    S->>S: validate
    S-->>C: 201 + Location: /orders/2
    C->>S: POST /orders {"sku":"","qty":0}
    S-->>C: 422 {"errors":[...]}
```

## Сценарий: сервис заказов с проверкой данных

Сервис хранит заказы в `Map` и умеет: `GET /health`, `GET /orders?minQty=`, `POST /orders`, `GET`/`DELETE /orders/{id}`. Все ошибки возвращаются JSON с подходящим кодом. После запуска на свободном порту файл `service.js` сам вызывает сервис через `fetch` и печатает ответы, а затем останавливает сервер:

```js
// A small HTTP service: routing, JSON bodies, validation, status codes and graceful shutdown.
import http from 'node:http';

const orders = new Map([[1, { id: 1, sku: 'A-1', qty: 2 }]]);
let nextId = 2;

function send(res, status, body, headers = {}) {
  const payload = body === undefined ? '' : JSON.stringify(body);
  res.writeHead(status, { 'content-type': 'application/json', ...headers });
  res.end(payload);
}

async function readJson(req, limit = 1024) {
  let size = 0; const chunks = [];
  for await (const chunk of req) {
    size += chunk.length;
    if (size > limit) throw Object.assign(new Error('payload too large'), { status: 413 });
    chunks.push(chunk);
  }
  try { return JSON.parse(Buffer.concat(chunks).toString('utf8')); }
  catch { throw Object.assign(new Error('invalid JSON'), { status: 400 }); }
}

function validate(o) {
  const errors = [];
  if (typeof o?.sku !== 'string' || !o.sku) errors.push('sku must be a non-empty string');
  if (!Number.isInteger(o?.qty) || o.qty < 1) errors.push('qty must be a positive integer');
  return errors;
}

const server = http.createServer(async (req, res) => {
  const url = new URL(req.url, 'http://localhost');
  try {
    if (url.pathname === '/health') return send(res, 200, { status: 'ok' });
    if (url.pathname === '/orders' && req.method === 'GET') {
      const min = Number(url.searchParams.get('minQty') ?? 0);
      return send(res, 200, [...orders.values()].filter((o) => o.qty >= min));
    }
    if (url.pathname === '/orders' && req.method === 'POST') {
      const body = await readJson(req);
      const errors = validate(body);
      if (errors.length) return send(res, 422, { errors });
      const order = { id: nextId++, sku: body.sku, qty: body.qty };
      orders.set(order.id, order);
      return send(res, 201, order, { location: `/orders/${order.id}` });
    }
    const m = url.pathname.match(/^\/orders\/(\d+)$/);
    if (m) {
      const order = orders.get(Number(m[1]));
      if (!order) return send(res, 404, { error: 'order not found' });
      if (req.method === 'GET') return send(res, 200, order);
      if (req.method === 'DELETE') { orders.delete(order.id); return send(res, 204); }
      return send(res, 405, { error: 'method not allowed' }, { allow: 'GET, DELETE' });
    }
    return send(res, 404, { error: 'no such route' });
  } catch (e) {
    if (e.status) return send(res, e.status, { error: e.message });
    console.error(e);
    return send(res, 500, { error: 'internal error' }); // never leak internals to the client
  }
});

await new Promise((r) => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;
const call = async (method, path, body, raw) => {
  const res = await fetch(base + path, { method, body: raw ?? (body && JSON.stringify(body)), headers: body || raw ? { 'content-type': 'application/json' } : {} });
  const text = await res.text();
  return `${method} ${path} -> ${res.status} ${text}${res.headers.get('location') ? ` [location: ${res.headers.get('location')}]` : ''}`;
};

console.log(await call('GET', '/health'));
console.log(await call('POST', '/orders', { sku: 'B-2', qty: 3 }));
console.log(await call('GET', '/orders?minQty=3'));
console.log(await call('POST', '/orders', { sku: '', qty: 0 }));
console.log(await call('POST', '/orders', undefined, '{broken'));
console.log(await call('POST', '/orders', { sku: 'x'.repeat(2000), qty: 1 }));
console.log(await call('GET', '/orders/99'));
console.log(await call('PUT', '/orders/1'));
console.log(await call('DELETE', '/orders/1'));
console.log(await call('GET', '/nowhere'));

// graceful shutdown: stop accepting connections, let running requests finish
await new Promise((r) => server.close(r));
console.log('server closed:', !server.listening);
```

```text
GET /health -> 200 {"status":"ok"}
POST /orders -> 201 {"id":2,"sku":"B-2","qty":3} [location: /orders/2]
GET /orders?minQty=3 -> 200 [{"id":2,"sku":"B-2","qty":3}]
POST /orders -> 422 {"errors":["sku must be a non-empty string","qty must be a positive integer"]}
POST /orders -> 400 {"error":"invalid JSON"}
POST /orders -> 413 {"error":"payload too large"}
GET /orders/99 -> 404 {"error":"order not found"}
PUT /orders/1 -> 405 {"error":"method not allowed"}
DELETE /orders/1 -> 204 
GET /nowhere -> 404 {"error":"no such route"}
server closed: true
```

### Разбор

- `http.createServer(handler)` вызывает обработчик для каждого запроса, а `server.listen(0, '127.0.0.1')` выбирает свободный порт (поэтому пример не конфликтует с другими программами) и слушает только локальный адрес. Адрес запроса разбирается через `new URL(req.url, base)`: `url.pathname` — путь, `url.searchParams.get('minQty')` — параметр (строка, поэтому `Number(...)`).
- Коды ответов несут смысл: `200` — успех, `201` — создано (с заголовком `Location` на новый ресурс), `204` — успех без тела (удаление), `400` — запрос не разобран (`invalid JSON`), `404` — нет такого ресурса или маршрута, `405` — метод не разрешён (с заголовком `Allow`), `413` — тело слишком большое, `422` — запрос понятен, но данные не прошли проверку, `500` — внутренняя ошибка. Клиенты и мониторинг опираются на эти числа, а не на текст.
- `readJson` читает тело по частям через `for await` и считает размер: пока он не превысил лимит в 1 КБ, части копятся, а при превышении выбрасывается ошибка с `status: 413`. Без лимита один клиент мог бы прислать гигабайты и исчерпать память. Некорректный JSON даёт `400`, а не падение процесса: `JSON.parse` обёрнут в `try/catch`.
- Валидация собирает все ошибки сразу (`errors` содержит два сообщения), чтобы клиент исправил запрос за один раз. Проверяются тип и диапазон каждого поля; тело не доверяется ([модуль 20](../20-security/basics.ru.md)). Идентификатор `nextId++` присваивает сервер, а не клиент.
- Все ошибки обрабатывает единый `try/catch` вокруг маршрутизации: ошибки с `status` превращаются в нужный ответ, остальные — в `500` без подробностей (стек и текст уходят в журнал через `console.error`, но не клиенту, который не должен узнавать устройство сервера). Исключение, не пойманное в обработчике `async`, иначе стало бы необработанным отклонением и могло остановить процесс.
- `server.close()` перестаёт принимать новые соединения и завершается, когда закончатся текущие запросы; именно так сервис корректно останавливают по сигналу `SIGTERM` (например, при перезапуске в Kubernetes, [Kubernetes: жизненный цикл](../../../kubernetes/modules/11-probes-and-resources/basics.ru.md)). Состояние здесь хранится в памяти процесса и пропадает при перезапуске: для настоящего сервиса нужна база данных.

## Заголовки, типы содержимого и безопасность

Ответ без заголовка `content-type` браузер трактует по своему усмотрению, поэтому JSON отдаётся с `application/json`. Для запросов из браузера с другого сайта нужны заголовки CORS (`access-control-allow-origin`): без них браузер заблокирует ответ, даже если сервер его отправил. Адрес для прослушивания выбирают осознанно: `127.0.0.1` доступен только с этой машины, `0.0.0.0` — из сети ([Linux: сеть](../../../linux/modules/10-networking/basics.ru.md)). Служебные конечные точки (`/health`) нужны оркестратору для проверки живости, а аутентификацию и лимиты запросов добавляют отдельным слоем.

## Что дальше от учебного сервиса к рабочему

Рабочему сервису добавляют хранилище вместо `Map`, журнал запросов с идентификатором для сквозной трассировки, метрики и проверку конфигурации при старте. Состояние держат вне процесса, чтобы можно было запустить несколько экземпляров, а упаковывают сервис в контейнер и разворачивают оркестратором.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| маленький сервис, учебный пример | `node:http` | без зависимостей |
| маршруты, middleware, валидация схем | Express, Fastify, Hono | меньше ручного кода |
| JSON-тело | чтение с лимитом и `JSON.parse` в `try` | защита от большого и некорректного |
| проверка данных | схема (Zod, Ajv) или своя функция | понятные ошибки |
| ответ об ошибке | код + JSON, детали в журнал | клиент не видит внутренности |
| остановка | `server.close()` по `SIGTERM` | завершить текущие запросы |
| тест сервиса | запуск на порту `0` и `fetch` | быстро и изолированно |
| TypeScript-сервис | типы поверх тех же API | ([TypeScript](../../../typescript/overview.ru.md)) |

Сравнение: готовые фреймворки (Express, Fastify) прячут разбор адреса, маршрутизацию и чтение тела, но под капотом используют тот же `http`, поэтому знание основ нужно для отладки. В C# аналог — [ASP.NET Core](../../../aspnet-core/overview.ru.md), в Python — [FastAPI](../../../python/modules/19-web-fastapi/basics.ru.md), где схема валидации выводится из типов. Для высокой нагрузки сервис масштабируют несколькими процессами за балансировщиком; состояние при этом выносят из памяти процесса.

## Попробуйте сами

1. Какой код нужно вернуть для `POST /orders` с корректными данными, но на уже существующий ресурс (дубликат)? Что изменится в сценарии для `409`?
2. Что произойдёт, если убрать проверку `size > limit` и отправить тело в 10 МБ?
3. Что вернёт `GET /orders?minQty=abc` и как это исправить?

<details>
<summary>Ответы</summary>

1. Для конфликта используют `409 Conflict`: перед созданием проверяют уникальность (например, по `sku`) и возвращают `send(res, 409, { error: 'duplicate' })`.
2. Сервер прочитает всё тело в память (10 МБ), а при тысячах таких запросов исчерпает её; лимит и закрытие соединения защищают от этого.
3. `Number('abc')` равно `NaN`, а `o.qty >= NaN` ложно для всех, поэтому фильтр отбрасывает все заказы (вернётся пустой массив); а когда `minQty` не задан, берётся `0`. Параметр нужно проверять: `Number.isFinite(min)`, иначе `400`.

</details>

## Итоги

- Сервер на `node:http` вызывает обработчик для каждого запроса; адрес разбирается через `URL`.
- Тело читают по частям с лимитом размера; некорректный JSON и слишком большое тело дают `400` и `413`.
- Коды ответа несут смысл: `201`+`Location`, `204`, `404`, `405`, `422`; детали внутренних ошибок клиенту не отдаются.
- Валидацию данных возвращают одним ответом со списком ошибок.
- `server.close()` завершает сервис без обрыва текущих запросов; сервис проверяют `fetch` на свободном порту.

**Дальше:** это последний модуль основ JavaScript: типы, функции, асинхронность, модули, тесты, безопасность и сервис собраны вместе. Следующий шаг — статические типы поверх этого же языка в треке [TypeScript](../../../typescript/overview.ru.md), а углубление каждой темы — файлы `advanced` и `expert` модулей.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)

## Источники

- [Node.js: HTTP](https://nodejs.org/api/http.html)
- [Node.js: URLPattern](https://nodejs.org/api/url.html#class-urlpattern)
- [MDN: HTTP status codes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status)
