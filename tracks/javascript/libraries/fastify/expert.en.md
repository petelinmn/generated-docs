---
title: "Fastify: expert"
lang: en
track: javascript
kind: library
doc: expert
slug: fastify
part: 2
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-04
---

# Fastify: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15, Fastify 5.12.8.

## Reference

| Area | Features |
|---|---|
| Creation | `Fastify(options)` (`logger`, `ajv`, `bodyLimit`, `trustProxy`, `caseSensitive` and others), `listen`, `ready`, `close`, `inject` |
| Routes | `get/post/put/patch/delete/head/options`, `route({ method, url, schema, handler, ... })`, prefixes, `:id` parameters, `*` wildcards |
| Request | `req.params`, `req.query`, `req.body`, `req.headers`, `req.id`, `req.log` |
| Reply | `reply.code`, `reply.header`, `reply.type`, `reply.send`, `reply.redirect`, `reply.hijack` |
| Schemas | `body`, `querystring`, `params`, `headers`, `response`; shared schemas through `addSchema` |
| Hooks | `onRequest`, `preParsing`, `preValidation`, `preHandler`, `preSerialization`, `onSend`, `onResponse`, `onError`, `onTimeout`; application: `onReady`, `onClose`, `onRoute`, `onRegister` |
| Plugins and decorators | `register`, `decorate`, `decorateRequest`, `decorateReply`, `fastify-plugin` |
| Errors | `setErrorHandler`, `setNotFoundHandler`, `error.statusCode`, `error.validation` |
| Other | `addContentTypeParser`, `setValidatorCompiler`, `setSerializerCompiler`, `printRoutes` |

> ⚠️ Check: the table gives an overview by group; the `Fastify(options)` parameters and the hook list depend on version 5.x — check the Server and Hooks sections of the documentation.

## Internals

Routes are stored in a router on a prefix tree. The application is assembled from plugins (`avvio`) in registration order; each `register` creates a new child context with a copy of the parent's decorators and hooks — that is encapsulation. Schemas are compiled (Ajv and `fast-json-stringify`) once when the route is registered, so validation and serialization at request time are fast.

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

## Gotchas

- **`return reply` in `async`.** If you called `reply.send` in an `async` handler, return `reply`, otherwise a double-send error is possible.
- **A `response` schema hides fields**: you added a field to the data but not to the schema — the client will not see it.
- **A plugin's hooks are not visible outside**: for an action to cover the whole app, register it on the root instance or through `fastify-plugin`.
- **An error in a handler exposes its text by default** — set `setErrorHandler`.
- **The shape of a validation message** is an Ajv message; transform it for the client.
- **`inject` does not pass through the network stack** — it does not replace checks with a real server for proxy headers and TLS.
- **Body loading**: `bodyLimit` limits the body size by default; a bigger body only by configuration.

## Trade-offs and alternatives

- **Express** — the biggest ecosystem, but no built-in schemas and a slower core.
- **Hono**, **Koa** — minimalist alternatives; **NestJS** — a "big" framework that uses Fastify as a transport.
- **Built-in `node:http`** — for learning and very simple cases.
- **Zod instead of JSON Schema** — can be connected through a validator compiler if schemas are already written in [Zod](../zod/overview.en.md).

## Interview questions

<details><summary>1. How do you test Fastify routes without a network?</summary>

`app.inject({ method, url, payload })` simulates an HTTP request and returns the response; no port needs opening.

→ [basics](basics.en.md#testing-with-inject)

</details>

<details><summary>2. What does a response schema (`response`) give?</summary>

Serialization by the schema: extra fields are dropped (`secret` did not leave in the example) and writing is faster than plain `JSON.stringify`.

→ [advanced](advanced.en.md#schemas)

</details>

<details><summary>3. What happens on an invalid body?</summary>

Fastify answers `400` with an error description; the handler is not called.

→ [advanced](advanced.en.md#schemas)

</details>

<details><summary>4. Does Fastify coerce types in `querystring`?</summary>

Yes: by the schema `"?n=5"` becomes a number; a `default` is also applied.

→ [advanced](advanced.en.md#schemas)

</details>

<details><summary>5. What is the order of request lifecycle hooks?</summary>

`onRequest` → `preValidation` → `preHandler` → handler → `onSend` → `onResponse` (and `onError` on an error).

→ [advanced](advanced.en.md#hooks)

</details>

<details><summary>6. What is plugin encapsulation?</summary>

Hooks and decorators added inside a plugin apply only there and in its children; sibling and parent contexts do not see them.

→ [advanced](advanced.en.md#plugins-and-encapsulation)

</details>

<details><summary>7. What does the server return on an unhandled error?</summary>

By default `500` with the error message — so you set your own `setErrorHandler` to avoid exposing internals.

→ [advanced](advanced.en.md#errors)

</details>

<details><summary>8. Why `await app.ready()` and `app.close()`?</summary>

`ready` waits for all plugins and `onReady` hooks to register; `close` calls `onClose` and releases resources.

→ [advanced](advanced.en.md#application-lifecycle)

</details>

<details><summary>9. What must an `async` handler return if it called `reply.send`?</summary>

The `reply` itself (or `await reply`): otherwise Fastify will treat the returned value as the answer and a conflict arises.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. How does `decorate` differ from a global variable?</summary>

A decorator belongs to the instance and obeys encapsulation; it is visible in the right context and easy to replace in tests.

→ [expert](expert.en.md#internals)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Zod](../zod/overview.en.md)
- Analogues: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.en.md), [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [Fastify: Reference](https://fastify.dev/docs/latest/Reference/)
- [Fastify: Server](https://fastify.dev/docs/latest/Reference/Server/)
- [Fastify: Lifecycle](https://fastify.dev/docs/latest/Reference/Lifecycle/)
- [Fastify: Hooks](https://fastify.dev/docs/latest/Reference/Hooks/)
