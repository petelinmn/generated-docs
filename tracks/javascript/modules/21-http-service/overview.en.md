---
title: "An HTTP service on Node.js"
lang: en
track: javascript
kind: module
doc: overview
slug: 21-http-service
part: 3
levels: [1, 2, 3, 4, 5]
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-17
---

# An HTTP service on Node.js

🌐 [Русский](overview.ru.md) · **English**

> An HTTP service on Node.js: how the built-in `node:http` module works, how routing, middleware and error handling are built, and when to take a framework.

## In short

Every Node.js web framework is a layer over `http.createServer`. Knowing what is underneath (the request stream, headers, timeouts, stopping the server) is needed to write correct services and to understand [Fastify](../../libraries/fastify/overview.en.md). The module builds a service from scratch: routes, body, middleware, errors, streams, tests on a free port.

## Key ideas

- A server is a function `(req, res)`; `req` and `res` are streams.
- `req.url` is only the path and query: build the address with `new URL`.
- Read the body as a stream, with a size limit.
- Middleware is a composition of `(req, res, next)` functions.
- Errors: details to the log, a generic answer to the client.
- Timeouts and graceful shutdown are part of a service, not an option.
- Tests start the server on port `0` and go over loopback.

## Minimal example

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

## When to use and when not

| Situation | Solution |
|---|---|
| A learning example, a proxy, a simple service | `node:http` |
| Schemas, validation, plugins, performance | [Fastify](../../libraries/fastify/overview.en.md) |
| A large project with modules and dependency injection | NestJS and the like |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a `node:http` server, request and response, JSON, reading the body, routing |
| [2. Advanced theory](advanced.en.md) | middleware, error handling, timeouts, streamed responses, graceful shutdown, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript 21-http-service level 6` |

## Related materials

- [12 · Promises and async/await](../12-promises-and-async-await/overview.en.md)
- [16 · Node.js: files, streams, processes](../16-nodejs-files-streams-processes/overview.en.md)
- [20 · Security](../20-security/overview.en.md)
- [Fastify](../../libraries/fastify/overview.en.md)
- [Project: a Node.js REST service](../../projects/rest-service/overview.en.md)
- Analogues: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.en.md), [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Recipe: a REST API](../../recipes/rest-api/overview.en.md)
