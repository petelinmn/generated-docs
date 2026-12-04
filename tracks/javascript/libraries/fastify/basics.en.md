---
title: "Fastify: basics"
lang: en
track: javascript
kind: library
doc: basics
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Fastify: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Node.js 24.15, Fastify 5.12.8 (ESM).

## Installation

```console
npm install fastify
```

## Routes, requests and replies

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

- An `async` handler returns a value — that is the response (an object is serialized to JSON).
- `req.params`, `req.query`, `req.body`, `req.headers` — the input data.
- `reply.code(201).send(...)` — an explicit status and body.
- Fastify handles an unknown path itself: `404`.

## Testing with inject

In the examples `show` uses `app.inject(...)`: the request is simulated inside the process, no port is opened, and the response holds `statusCode`, `headers` and `body`.

```js
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
```

In a regular program the application is started with `await app.listen({ port: 3000 })`.

## Request parameters

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.get("/page", { schema: { querystring: { type: "object", properties: { n: { type: "integer", default: 1 } } } } },
  async (req) => ({ n: req.query.n, type: typeof req.query.n }));

await show(app, { method: "GET", url: "/page?n=5" });
await show(app, { method: "GET", url: "/page" });
await show(app, { method: "GET", url: "/page?n=abc" });
```

```text
200 application/json; charset=utf-8 {"n":5,"type":"number"}
200 application/json; charset=utf-8 {"n":1,"type":"number"}
400 application/json; charset=utf-8 {"statusCode":400,"code":"FST_ERR_VALIDATION","error":"Bad Request","message":"querystring/n must be integer"}
```

A `querystring` schema coerces `"5"` to a number, applies the `default` and answers `400` on a value that cannot be coerced.

## Async and plain handlers

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.get("/a", async (req, reply) => { reply.send("via send"); return reply; });   // async: return reply when you call send
app.get("/b", (req, reply) => { reply.send({ cb: true }); });                     // callback style: no return
app.get("/c", async () => "string result");

await show(app, { method: "GET", url: "/a" });
await show(app, { method: "GET", url: "/b" });
await show(app, { method: "GET", url: "/c" });
```

```text
200 text/plain; charset=utf-8 via send
200 application/json; charset=utf-8 {"cb":true}
200 text/plain; charset=utf-8 string result
```

In an `async` handler either return a value or call `reply.send` and return `reply`. In a plain (non-`async`) handler `reply.send` is enough.

## Related materials

- [Advanced theory](advanced.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)
- [Project: a Node.js REST service](../../projects/rest-service/overview.en.md)

## Sources

- [Fastify: Getting Started](https://fastify.dev/docs/latest/Guides/Getting-Started/)
- [Fastify: Routes](https://fastify.dev/docs/latest/Reference/Routes/)
- [Fastify: Testing (inject)](https://fastify.dev/docs/latest/Guides/Testing/)
