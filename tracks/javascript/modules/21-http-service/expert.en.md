---
title: "An HTTP service on Node.js: expert"
lang: en
track: javascript
kind: module
doc: expert
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# An HTTP service on Node.js: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15.

## Reference

| Area | Features |
|---|---|
| Server | `http.createServer(options, handler)`, `listen`, `close`, `closeIdleConnections`, `closeAllConnections`, `address()` |
| Server parameters | `headersTimeout`, `requestTimeout`, `keepAliveTimeout`, `timeout`, `maxHeadersCount`, `maxRequestsPerSocket` |
| Request (`IncomingMessage`) | `method`, `url`, `headers`, `httpVersion`, `socket`, the body stream, `req.on("close")` |
| Response (`ServerResponse`) | `writeHead`, `setHeader`, `getHeader`, `statusCode`, `write`, `end`, `headersSent`, `flushHeaders` |
| Client | `fetch` (undici), `http.request`, `http.get`, `http.Agent` |
| Utilities | `http.STATUS_CODES`, `http.METHODS`, `URL`, `URLPattern`, `stream/promises.pipeline` |
| Security | body size limits, timeouts, security headers — see [20 · Security](../20-security/overview.en.md) |
| Protocols | `node:https`, `node:http2` (need certificates; not run in this material) |

> ⚠️ Check: `https` and `http2` were not run in this material — check the parameters in the documentation.

## Internals

The server uses an HTTP parser (`llhttp`) over `net` sockets. For each request an `IncomingMessage` (a readable stream) and a `ServerResponse` (a writable stream) are created; a response body without `Content-Length` is sent with chunked encoding. Persistent (keep-alive) connections are reused for the next requests until `keepAliveTimeout` expires. Handlers run on a single thread: long synchronous computations block **all** requests (see [13 · The event loop](../13-event-loop-and-concurrency/overview.en.md)).

## Gotchas

- **Sending the response twice.** After `res.end` any `writeHead`/`write` is an error:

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

- **An unhandled rejected promise in a handler** leaves the request unanswered: the client waits until a timeout; wrap async handlers.
- **An unbounded body** lets a client exhaust memory — always count the size.
- **The client closing.** If the client left, `req` gets `close`; continuing heavy work is pointless.
- **`server.close()` without `closeIdleConnections()`** may wait for idle keep-alive connections until `keepAliveTimeout`.
- **A hard-coded port** breaks parallel tests: use port `0`.
- **HEAD requests:** no body is sent even if the handler writes it:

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

## Trade-offs and alternatives

- **Built-in `node:http`** — minimum dependencies, but routing, validation and errors have to be written by yourself.
- **Fastify, Express, Koa, Hono** — ready routing and an ecosystem; Fastify adds schemas and speed.
- **Serverless platforms** — functions instead of a long-lived process; `node:http` is not needed there.

## Interview questions

<details><summary>1. Why is `req.url` in `node:http` only the path and query?</summary>

The server sees the request line `GET /path?x=1 HTTP/1.1`; you build the full address yourself: `new URL(req.url, "http://localhost")`.

→ [basics](basics.en.md#parsing-the-request-address)

</details>

<details><summary>2. How do you read the request body?</summary>

`req` is a readable stream: collect the chunks (`for await (const chunk of req)`), limit the size and parse the JSON, turning errors into 400/413.

→ [basics](basics.en.md#reading-the-body)

</details>

<details><summary>3. How do 404 and 405 differ in a router?</summary>

404 — there is no such path at all; 405 — the path exists but the method is unsupported (and you should return `Allow`).

→ [basics](basics.en.md#routing)

</details>

<details><summary>4. What is middleware?</summary>

A function `(req, res, next)` that handles the request or passes control to the next one; the chain is built by composition.

→ [advanced](advanced.en.md#middleware)

</details>

<details><summary>5. Why not send `e.message` to the client for any error?</summary>

Internal messages (passwords in connection strings, paths) reveal internals; give the client a generic answer and put details in the log.

→ [advanced](advanced.en.md#error-handling)

</details>

<details><summary>6. What timeouts does `http.Server` have by default?</summary>

`headersTimeout` 60 s, `requestTimeout` 300 s, `keepAliveTimeout` 5 s, `timeout` 0 (off).

→ [advanced](advanced.en.md#timeouts)

</details>

<details><summary>7. How do you stop a server gracefully?</summary>

`server.close()` stops accepting new connections; `closeIdleConnections()` closes idle ones; then wait for active requests and close resources.

→ [advanced](advanced.en.md#graceful-shutdown)

</details>

<details><summary>8. Why port `0` in tests?</summary>

The OS gives a free port: tests do not conflict with each other or with other programs; read the port from `server.address().port`.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>9. What is a chunked response?</summary>

A body without `Content-Length` is sent in parts (`Transfer-Encoding: chunked`) — this is how streams of unknown size are sent.

→ [expert](expert.en.md#internals)

</details>

<details><summary>10. Why does a second `res.writeHead` after `res.end` fail?</summary>

The headers were already sent: the code is `ERR_HTTP_HEADERS_SENT`; each branch must answer exactly once.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Fastify](../../libraries/fastify/overview.en.md)
- [20 · Security](../20-security/overview.en.md)

## Sources

- [Node.js: HTTP](https://nodejs.org/api/http.html)
- [Node.js: Stream](https://nodejs.org/api/stream.html)
- [llhttp](https://github.com/nodejs/llhttp)
