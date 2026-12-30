---
title: "Fastify"
lang: en
track: javascript
kind: library
doc: overview
slug: fastify
part: 2
levels: [1, 2, 3, 4, 5]
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-17
---

# Fastify

🌐 [Русский](overview.ru.md) · **English**

> Fastify is a fast Node.js web framework with JSON Schema, hooks and plugins.

## In short

Fastify describes an HTTP service through routes, request and response schemas and plugins. A schema validates the input and speeds up output serialization, hooks set cross-cutting behavior, plugins isolate parts of the app. Tests need no network: `inject` calls the application directly.

## Key ideas

- A route: `app.get("/path", async (req, reply) => ...)`; the return value is the response.
- `body`, `querystring`, `params`, `response` schemas in JSON Schema.
- Lifecycle hooks: `onRequest`, `preHandler`, `onSend`, `onResponse`.
- Plugins (`register`) isolate hooks and decorators.
- `setErrorHandler` — unified error handling.
- `inject` — tests without a network.

## Minimal example

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();

app.get("/hello", async () => ({ hello: "world" }));
app.get("/users/:id", async (req) => ({ id: req.params.id, verbose: req.query.verbose ?? "no" }));
app.post("/echo", async (req, reply) => reply.code(201).send({ got: req.body }));

await show(app, { method: "GET", url: "/hello" });
await show(app, { method: "GET", url: "/users/42?verbose=1" });
await show(app, { method: "POST", url: "/echo", payload: { a: 1 } });
await show(app, { method: "GET", url: "/nope" });
```

```text
200 application/json; charset=utf-8 {"hello":"world"}
200 application/json; charset=utf-8 {"id":"42","verbose":"1"}
201 application/json; charset=utf-8 {"got":{"a":1}}
404 application/json; charset=utf-8 {"message":"Route GET:/nope not found","error":"Not Found","statusCode":404}
```

## When to use and when not

| Task | Choice |
|---|---|
| A high-performance JSON API with schemas | Fastify |
| You need Express's huge ecosystem of middleware | Express |
| You need a full framework with DI and modules | NestJS (on top of Fastify or Express) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | routes, requests and replies, parameters, body, testing through `inject` |
| [2. Advanced theory](advanced.en.md) | JSON Schema, hooks, plugins and encapsulation, decorators, error handling |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript fastify level 6` |

## Related materials

- [12 · Promises and async/await](../../modules/12-promises-and-async-await/overview.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)
- [Project: a Node.js REST service](../../projects/rest-service/overview.en.md)
- Analogues: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.en.md), [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [21 · An HTTP service on Node.js](../../modules/21-http-service/overview.en.md)
- [Recipe: a REST API](../../recipes/rest-api/overview.en.md)
