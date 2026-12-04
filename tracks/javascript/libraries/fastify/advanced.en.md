---
title: "Fastify: advanced"
lang: en
track: javascript
kind: library
doc: advanced
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Fastify: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15, Fastify 5.12.8.

## Schemas

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();

app.post(
  "/users",
  {
    schema: {
      body: {
        type: "object",
        required: ["name", "age"],
        additionalProperties: false,
        properties: { name: { type: "string", minLength: 2 }, age: { type: "integer", minimum: 0 } },
      },
      response: {
        201: { type: "object", properties: { id: { type: "integer" }, name: { type: "string" } } },
      },
    },
  },
  async (req, reply) => reply.code(201).send({ id: 1, name: req.body.name, secret: "not serialized" }),
);

await show(app, { method: "POST", url: "/users", payload: { name: "Ann", age: 30 } });
await show(app, { method: "POST", url: "/users", payload: { name: "A", age: -1 } });
```

```text
201 application/json; charset=utf-8 {"id":1,"name":"Ann"}
400 application/json; charset=utf-8 {"statusCode":400,"code":"FST_ERR_VALIDATION","error":"Bad Request","message":"body/name must NOT have fewer than 2 characters"}
```

- A `body` schema validates the input: an invalid body gives `400` and the handler is not called.
- A `response` schema serializes the response by status code and **drops** extra fields (`secret` did not leave).
- Schemas are standard JSON Schema; Ajv does the validation.

## Hooks

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
const trace = [];
app.addHook("onRequest", async () => trace.push("onRequest"));
app.addHook("preHandler", async () => trace.push("preHandler"));
app.addHook("onSend", async (_req, _reply, payload) => (trace.push("onSend"), payload));
app.addHook("onResponse", async () => trace.push("onResponse"));
app.get("/", async () => (trace.push("handler"), { ok: true }));

await show(app, { method: "GET", url: "/" });
await new Promise((r) => setTimeout(r, 5));      // onResponse runs after the response is sent
console.log(trace.join(" > "));
```

```text
200 application/json; charset=utf-8 {"ok":true}
onRequest > preHandler > handler > onSend > onResponse
```

The order: `onRequest` → (`preParsing`, `preValidation`) → `preHandler` → handler → `onSend` → `onResponse`. A hook can answer by itself:

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.addHook("onRequest", async (req, reply) => {
  if (req.headers.authorization !== "Bearer secret") return reply.code(401).send({ error: "unauthorized" });
});
app.get("/private", async () => ({ data: 1 }));

await show(app, { method: "GET", url: "/private" });
await show(app, { method: "GET", url: "/private", headers: { authorization: "Bearer secret" } });
```

```text
401 application/json; charset=utf-8 {"error":"unauthorized"}
200 application/json; charset=utf-8 {"data":1}
```

## Plugins and encapsulation

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.decorate("appName", "demo");

await app.register(async function usersPlugin(instance) {
  instance.decorateRequest("tag", null);                                   // declared only inside this plugin
  instance.addHook("onRequest", async (req) => { req.tag = "users"; });
  instance.get("/list", async (req) => ({ tag: req.tag, app: instance.appName }));
}, { prefix: "/users" });

app.get("/plain", async (req) => ({ tag: req.tag ?? null }));

await show(app, { method: "GET", url: "/users/list" });
await show(app, { method: "GET", url: "/plain" });
```

```text
200 application/json; charset=utf-8 {"tag":"users","app":"demo"}
200 application/json; charset=utf-8 {"tag":null}
```

`register(plugin, { prefix })` creates a **child context**: the plugin's hooks and routes apply only in it, while a `decorate` on the parent is visible to descendants. That is why the `users` tag did not reach the sibling route `/plain`.

## Errors

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
class NotFound extends Error { statusCode = 404; }

app.get("/boom", async () => { throw new NotFound("missing"); });
app.get("/crash", async () => { throw new Error("db password leaked"); });
app.setErrorHandler((err, _req, reply) => {
  const status = err.statusCode ?? 500;
  reply.code(status).send({ error: status === 500 ? "internal error" : err.message });
});

await show(app, { method: "GET", url: "/boom" });
await show(app, { method: "GET", url: "/crash" });
```

```text
404 application/json; charset=utf-8 {"error":"missing"}
500 application/json; charset=utf-8 {"error":"internal error"}
```

`setErrorHandler` intercepts errors. The error's `statusCode` field sets the status. Without your own handler Fastify answers `500` with the error message:

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.get("/boom", async () => { throw new Error("db password leaked"); });
await show(app, { method: "GET", url: "/boom" });
```

```text
500 application/json; charset=utf-8 {"statusCode":500,"error":"Internal Server Error","message":"db password leaked"}
```

So in production install a handler that hides internals.

## Application lifecycle

```js
import Fastify from "fastify";

// call the app without a network: inject() simulates an HTTP request
const show = async (app, opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.headers["content-type"], r.body);
};
const app = Fastify();
app.addHook("onReady", async () => console.log("ready"));
app.addHook("onClose", async () => console.log("closed"));
app.get("/", async () => "ok");

await app.ready();
await show(app, { method: "GET", url: "/" });
await app.close();
```

```text
ready
200 text/plain; charset=utf-8 ok
closed
```

`ready` waits for plugins and `onReady` hooks, `close` calls `onClose`. These hooks suit connecting and closing databases and queues.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [Project: a Node.js REST service](../../projects/rest-service/overview.en.md)

## Sources

- [Fastify: Validation and Serialization](https://fastify.dev/docs/latest/Reference/Validation-and-Serialization/)
- [Fastify: Hooks](https://fastify.dev/docs/latest/Reference/Hooks/)
- [Fastify: Plugins](https://fastify.dev/docs/latest/Reference/Plugins/)
- [Fastify: Errors](https://fastify.dev/docs/latest/Reference/Errors/)
