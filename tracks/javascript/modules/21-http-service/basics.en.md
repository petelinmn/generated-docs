---
title: "An HTTP service on Node.js: basics"
lang: en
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

# An HTTP service on Node.js: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

HTTP is the language of clients and servers: a client sends a request (method, address, headers, body), a server returns a response (a status code, headers, a body). The module assembles from previous modules a small orders service on the built-in `node:http`: routing, reading JSON, validating data, response codes and a proper shutdown. The service relies on asynchrony ([module 12](../12-promises-and-async-await/basics.en.md)), streams and reading the body in parts ([module 16](../16-nodejs-files-streams-processes/basics.en.md)), custom errors with a status ([module 14](../14-errors-and-debugging/basics.en.md)), input validation ([module 20](../20-security/basics.en.md)) and tests that can be written against a running server ([module 15](../15-testing/basics.en.md)).

By the end of the module the reader can:

- create an HTTP server and parse the request address (path, query parameters);
- read the request body with a size limit and parse JSON;
- choose response codes: 200, 201, 204, 400, 404, 405, 413, 422, 500;
- stop a server properly and check the service with `fetch` calls.

The examples were run on Node.js 24.15. The helper `withServer` (it is in every example and is shown once here) starts a server on a free loopback port, performs the requests and closes the server.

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

## A server, a request and a response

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

- `http.createServer((req, res) => ...)` — the handler is called for each request.
- `res.writeHead(status, headers)` and `res.end(body)` form the response; `res.statusCode` and `res.setHeader` are the step-by-step variant.
- `fetch` in Node.js 24 is a ready client for checking.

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

## Parsing the request address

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

`req.url` holds only the path and the query string. Build the full address with `new URL(req.url, "http://localhost")` — then `pathname` and `searchParams` are available.

## Routing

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

The global `URLPattern` suits routes (the template `/users/:id` and `groups`). The rules: no path — `404`; the path exists but not the method — `405` and an `Allow` header.

## Reading the body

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

`req` is a readable stream. Read the body by chunks, counting the size, and only then parse the JSON: invalid JSON — `400`, a body that is too big — `413`.

## An analogy: a request counter window

The service is a counter window in an office. A visitor arrives with a request: it says what to do (the method), which section to approach (the path), which parameters (the query string) and which documents are attached (the body). The clerk checks completeness and format (validation), carries it out and returns an answer with a result number: "accepted" (201), "no such thing" (404), "filled in wrongly" (422), "too many papers" (413). The clerk never tells the visitor that a cabinet broke: the details of errors stay in the log (500 without details).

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

## A scenario: an orders service with data validation

The service keeps orders in a `Map` and supports `GET /health`, `GET /orders?minQty=`, `POST /orders`, `GET`/`DELETE /orders/{id}`. All errors are returned as JSON with a suitable code. After starting on a free port the file `service.js` itself calls the service through `fetch` and prints the answers, and then stops the server:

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

### Walkthrough

- `http.createServer(handler)` calls the handler for every request and `server.listen(0, '127.0.0.1')` picks a free port (so the example does not conflict with other programs) and listens only on the local address. The request address is parsed through `new URL(req.url, base)`: `url.pathname` is the path and `url.searchParams.get('minQty')` the parameter (a string, hence `Number(...)`).
- Response codes carry meaning: `200` — success, `201` — created (with a `Location` header to the new resource), `204` — success without a body (deletion), `400` — the request could not be parsed (`invalid JSON`), `404` — no such resource or route, `405` — method not allowed (with an `Allow` header), `413` — the body is too large, `422` — the request is understood but the data failed validation, `500` — an internal error. Clients and monitoring rely on these numbers, not on the text.
- `readJson` reads the body in parts through `for await` and counts the size: while it does not exceed the 1 KB limit the parts accumulate and on exceeding it an error with `status: 413` is thrown. Without a limit one client could send gigabytes and exhaust memory. Invalid JSON gives `400` and not a process crash: `JSON.parse` is wrapped in `try/catch`.
- Validation collects all errors at once (`errors` has two messages) so that the client fixes the request in one go. The type and range of each field are checked; the body is not trusted ([module 20](../20-security/basics.en.md)). The identifier `nextId++` is assigned by the server, not the client.
- All errors are handled by a single `try/catch` around routing: errors with a `status` are turned into the proper response and the rest into `500` without details (the stack and text go to the log through `console.error` but not to the client, which must not learn the server's structure). An exception not caught in an `async` handler would otherwise become an unhandled rejection and could stop the process.
- `server.close()` stops accepting new connections and finishes when current requests end; this is how a service is stopped properly on the `SIGTERM` signal (for example on a restart in Kubernetes, [Kubernetes: lifecycle](../../../kubernetes/modules/11-probes-and-resources/basics.en.md)). State here is kept in the process memory and vanishes on restart: a real service needs a database.

## Headers, content types and security

A response without a `content-type` header is interpreted by the browser at its own discretion, so JSON is sent with `application/json`. For requests from a browser from another site CORS headers (`access-control-allow-origin`) are needed: without them the browser blocks the response even if the server sent it. The address to listen on is chosen deliberately: `127.0.0.1` is reachable only from this machine, `0.0.0.0` from the network ([Linux: networking](../../../linux/modules/10-networking/basics.en.md)). Service endpoints (`/health`) are needed by an orchestrator for liveness checks, and authentication and rate limits are added as a separate layer.

## From a training service to a working one

A working service gets storage instead of a `Map`, a request log with an identifier for end-to-end tracing, metrics and configuration validation at startup. State is kept outside the process so that several instances can run, and the service is packaged into a container and deployed by an orchestrator.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a small service, a training example | `node:http` | no dependencies |
| routes, middleware, schema validation | Express, Fastify, Hono | less hand-written code |
| a JSON body | reading with a limit and `JSON.parse` in `try` | protection from large and invalid |
| data validation | a schema (Zod, Ajv) or your own function | clear errors |
| an error response | a code + JSON, details to the log | the client does not see internals |
| shutdown | `server.close()` on `SIGTERM` | finish current requests |
| testing the service | start on port `0` and `fetch` | fast and isolated |
| a TypeScript service | types over the same APIs | ([TypeScript](../../../typescript/overview.en.md)) |

Comparison: ready frameworks (Express, Fastify) hide address parsing, routing and body reading but use the same `http` under the hood, so knowing the basics is needed for debugging. The C# analogue is [ASP.NET Core](../../../aspnet-core/overview.en.md), in Python [FastAPI](../../../python/modules/19-web-fastapi/basics.en.md) where the validation schema is derived from types. For high load a service is scaled with several processes behind a balancer; state is then moved out of the process memory.

## Try it yourself

1. Which code should `POST /orders` return for correct data but on an already existing resource (a duplicate)? What would change in the scenario for `409`?
2. What happens if the `size > limit` check is removed and a 10 MB body is sent?
3. What will `GET /orders?minQty=abc` return and how to fix it?

<details>
<summary>Answers</summary>

1. `409 Conflict` is used for a conflict: uniqueness is checked before creation (for example by `sku`) and `send(res, 409, { error: 'duplicate' })` is returned.
2. The server reads the whole body into memory (10 MB) and with thousands of such requests exhausts it; the limit and closing the connection protect against this.
3. `Number('abc')` is `NaN` and `o.qty >= NaN` is false for all so the filter drops all orders (an empty array is returned); if `minQty` is not set the value is `0`. The parameter must be validated: `Number.isFinite(min)`, otherwise `400`.

</details>

## Summary

- A server on `node:http` calls the handler for every request; the address is parsed through `URL`.
- The body is read in parts with a size limit; invalid JSON and a too-large body give `400` and `413`.
- Response codes carry meaning: `201`+`Location`, `204`, `404`, `405`, `422`; the details of internal errors are not given to the client.
- Data validation is returned as one response with a list of errors.
- `server.close()` ends the service without cutting off current requests; the service is checked by `fetch` on a free port.

**Next:** this is the last module of the JavaScript basics: types, functions, asynchrony, modules, tests, security and a service are brought together. The next step is static types over the same language in the [TypeScript](../../../typescript/overview.en.md) track, and deepening each topic is in the `advanced` and `expert` files of the modules.

## Related materials

- [Advanced theory](advanced.en.md)
- [16 · Node.js: files, streams, processes](../16-nodejs-files-streams-processes/overview.en.md)
- [Fastify](../../libraries/fastify/overview.en.md)

## Sources

- [Node.js: HTTP](https://nodejs.org/api/http.html)
- [Node.js: URLPattern](https://nodejs.org/api/url.html#class-urlpattern)
- [MDN: HTTP status codes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status)
