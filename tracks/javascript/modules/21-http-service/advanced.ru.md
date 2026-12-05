---
title: "HTTP-сервис на Node.js: продвинутый уровень"
lang: ru
track: javascript
kind: module
doc: advanced
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# HTTP-сервис на Node.js: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15 (`withServer` — как в основах).

## Middleware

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
// middleware: (req, res, next) => ...; compose runs them in order
const compose = (...fns) => (req, res) => {
  let i = 0;
  const next = () => (i < fns.length ? fns[i++](req, res, next) : undefined);
  next();
};

const logger = (req, res, next) => { console.log("->", req.method, req.url); next(); };
const auth = (req, res, next) => {
  if (req.headers.authorization !== "Bearer secret") return res.writeHead(401).end("unauthorized");
  next();
};
const hello = (req, res) => res.end("hello");

await withServer(compose(logger, auth, hello), async (base) => {
  for (const headers of [{}, { authorization: "Bearer secret" }]) {
    const r = await fetch(base + "/x", { headers });
    console.log(r.status, await r.text());
  }
});
```

```text
-> GET /x
401 unauthorized
-> GET /x
200 hello
```

Middleware — функция `(req, res, next)`: она отвечает сама (как `auth` при 401) либо вызывает `next()`. `compose` выстраивает цепочку по порядку. Так устроены Express и Connect; в [Fastify](../../libraries/fastify/overview.ru.md) эту роль играют хуки.

## Обработка ошибок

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
const wrap = (fn) => async (req, res) => {
  try {
    await fn(req, res);
  } catch (e) {
    const status = e.status ?? 500;
    console.log("logged:", e.message);                                   // details go to the log
    res.writeHead(status, { "content-type": "application/json" });
    res.end(JSON.stringify({ error: status === 500 ? "internal error" : e.message }));   // not to the client
  }
};

const handler = wrap(async (req) => {
  if (req.url === "/missing") throw Object.assign(new Error("no such item"), { status: 404 });
  throw new Error("db password is hunter2");
});

await withServer(handler, async (base) => {
  for (const path of ["/missing", "/crash"]) {
    const r = await fetch(base + path);
    console.log(r.status, await r.text());
  }
});
```

```text
logged: no such item
404 {"error":"no such item"}
logged: db password is hunter2
500 {"error":"internal error"}
```

Единая обёртка ловит исключения: статус берётся из `e.status`, подробности пишутся в журнал, а для неожиданных ошибок клиент получает общий ответ `500 internal error`. Это же соображение безопасности — см. [20 · Безопасность](../20-security/overview.ru.md).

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
    res.end("first");
    try {
      res.writeHead(500);                       // too late: the headers were already sent
    } catch (e) {
      console.log(e.code);
    }
  },
  async (base) => console.log(await (await fetch(base)).text()),
);
```

```text
ERR_HTTP_HEADERS_SENT
first
```

Ответить нужно ровно один раз: повторная установка заголовков после отправки даёт `ERR_HTTP_HEADERS_SENT`.

## Потоковые ответы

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
import { Readable } from "node:stream";
import { pipeline } from "node:stream/promises";

await withServer(
  async (req, res) => {
    res.writeHead(200, { "content-type": "text/plain" });
    const parts = Readable.from(["one\n", "two\n", "three\n"]);        // no content-length: the body is chunked
    await pipeline(parts, res);
  },
  async (base) => {
    const r = await fetch(base);
    console.log(r.headers.get("transfer-encoding"), r.headers.get("content-length"));
    console.log(JSON.stringify(await r.text()));
  },
);
```

```text
chunked null
"one\ntwo\nthree\n"
```

Без `Content-Length` ответ уходит частями (`Transfer-Encoding: chunked`). `pipeline` соединяет поток данных и `res` и корректно завершает обоих при ошибке.

## Таймауты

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
const s = http.createServer();
console.log({
  headersTimeout: s.headersTimeout,
  requestTimeout: s.requestTimeout,
  keepAliveTimeout: s.keepAliveTimeout,
  timeout: s.timeout,
  maxRequestsPerSocket: s.maxRequestsPerSocket,
});
```

```text
{
  headersTimeout: 60000,
  requestTimeout: 300000,
  keepAliveTimeout: 5000,
  timeout: 0,
  maxRequestsPerSocket: 0
}
```

`headersTimeout` ограничивает чтение заголовков, `requestTimeout` — весь запрос, `keepAliveTimeout` — простой постоянного соединения, `timeout` (0 — выключен) — неактивность сокета. Для клиентов задавайте таймаут отдельно, например `AbortSignal.timeout(ms)`:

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
    req.on("close", () => console.log("client went away, aborted:", req.aborted ?? res.destroyed));
    // never answers: the client gives up
  },
  async (base) => {
    try {
      await fetch(base, { signal: AbortSignal.timeout(50) });
    } catch (e) {
      console.log(e.name);
    }
    await new Promise((r) => setTimeout(r, 50));
  },
);
```

```text
TimeoutError
client went away, aborted: true
```

## Корректная остановка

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
const server = http.createServer((req, res) => res.end("ok"));
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const base = `http://127.0.0.1:${server.address().port}`;

console.log((await (await fetch(base)).text()), "- served; the keep-alive connection stays open");

function shutdown() {
  return new Promise((resolve) => {
    server.close(() => resolve("closed"));         // stop accepting new connections
    server.closeIdleConnections();                 // drop idle keep-alive connections right away
  });
}
console.log(await shutdown());
try {
  await fetch(base);
} catch (e) {
  console.log("after shutdown:", e.cause?.code ?? e.message);
}
```

```text
ok - served; the keep-alive connection stays open
closed
after shutdown: ECONNREFUSED
```

`server.close()` перестаёт принимать новые соединения и ждёт активные; `closeIdleConnections()` закрывает простаивающие постоянные соединения, `closeAllConnections()` — все. В реальном сервисе остановку вызывают по сигналу `SIGTERM`:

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
process.once("SIGTERM", () => console.log("would call shutdown() here"));
process.emit("SIGTERM");                         // a stand-in for a real signal from the OS
```

```text
would call shutdown() here
```

## Тесты

```js
import { test } from "node:test";
import assert from "node:assert/strict";
import http from "node:http";

const app = (req, res) => {
  res.writeHead(req.url === "/health" ? 200 : 404, { "content-type": "application/json" });
  res.end(JSON.stringify({ ok: req.url === "/health" }));
};

test("service answers on a free port", async (t) => {
  const server = http.createServer(app);
  await new Promise((r) => server.listen(0, "127.0.0.1", r));
  t.after(() => new Promise((r) => (server.closeAllConnections(), server.close(r))));
  const base = `http://127.0.0.1:${server.address().port}`;

  const ok = await fetch(`${base}/health`);
  assert.equal(ok.status, 200);
  assert.deepEqual(await ok.json(), { ok: true });
  assert.equal((await fetch(`${base}/nope`)).status, 404);
});
```

```console
$ node --test app.test.mjs
✔ service answers on a free port
ℹ tests 1
ℹ pass 1
ℹ fail 0
```

Порт `0` и loopback делают тесты изолированными и детерминированными.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [15 · Тестирование](../15-testing/overview.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)
- [Проект: REST-сервис на Node.js](../../projects/rest-service/overview.ru.md)

## Источники

- [Node.js: http.Server](https://nodejs.org/api/http.html#class-httpserver)
- [Node.js: server.close и closeIdleConnections](https://nodejs.org/api/http.html#serverclosecallback)
- [Node.js: test runner](https://nodejs.org/api/test.html)
