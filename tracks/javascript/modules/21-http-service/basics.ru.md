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
updated: 2026-12-04
---

# HTTP-сервис на Node.js: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)

## Источники

- [Node.js: HTTP](https://nodejs.org/api/http.html)
- [Node.js: URLPattern](https://nodejs.org/api/url.html#class-urlpattern)
- [MDN: HTTP status codes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status)
