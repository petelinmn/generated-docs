---
title: "An HTTP service on Node.js: advanced"
lang: en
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

# An HTTP service on Node.js: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15 (`withServer` is as in the basics).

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

Middleware is a function `(req, res, next)`: it answers by itself (as `auth` does on 401) or calls `next()`. `compose` lines the chain up in order. This is how Express and Connect work; in [Fastify](../../libraries/fastify/overview.en.md) hooks play this role.

## Error handling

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

A single wrapper catches exceptions: the status comes from `e.status`, the details are written to the log, and for unexpected errors the client gets the generic answer `500 internal error`. This is also a security consideration — see [20 · Security](../20-security/overview.en.md).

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

Answer exactly once: setting headers again after sending gives `ERR_HTTP_HEADERS_SENT`.

## Streamed responses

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

Without `Content-Length` the response goes in parts (`Transfer-Encoding: chunked`). `pipeline` connects the data stream and `res` and finishes both correctly on an error.

## Timeouts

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

`headersTimeout` limits reading the headers, `requestTimeout` — the whole request, `keepAliveTimeout` — the idle time of a persistent connection, `timeout` (0 — off) — socket inactivity. Set a timeout for clients separately, for example `AbortSignal.timeout(ms)`:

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

## Graceful shutdown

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

`server.close()` stops accepting new connections and waits for active ones; `closeIdleConnections()` closes idle persistent connections, `closeAllConnections()` — all of them. In a real service shutdown is triggered by the `SIGTERM` signal:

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

## Tests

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

Port `0` and loopback make tests isolated and deterministic.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [15 · Testing](../15-testing/overview.en.md)
- [Fastify](../../libraries/fastify/overview.en.md)
- [Project: a Node.js REST service](../../projects/rest-service/overview.en.md)

## Sources

- [Node.js: http.Server](https://nodejs.org/api/http.html#class-httpserver)
- [Node.js: server.close and closeIdleConnections](https://nodejs.org/api/http.html#serverclosecallback)
- [Node.js: test runner](https://nodejs.org/api/test.html)
