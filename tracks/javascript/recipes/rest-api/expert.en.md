---
title: "A REST API: scale and edge cases"
lang: en
track: javascript
kind: recipe
doc: expert
slug: rest-api
part: 2
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-04
---

# A REST API: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimal](basics.en.md) and [production solution](advanced.en.md). Version: Node.js 24.15, Fastify 5.12.8.

## Reference

| Method | Purpose | Idempotent | Success status |
|---|---|---|---|
| GET | read | yes | 200 |
| POST | create | no | 201 + `Location` |
| PUT | replace entirely | yes | 200 |
| PATCH | partial change | depends on the implementation | 200 |
| DELETE | delete | yes | 204 |

| Status | When |
|---|---|
| 400 | bad input |
| 401 / 403 | not authenticated / not allowed |
| 404 | no resource |
| 409 | a state conflict (a duplicate, a stale version) |
| 422 | syntax is right, meaning is not (by an API convention) |
| 429 | too many requests |
| 500 | a server failure |

## Scale and limits

- **Cursor pagination** (`?after=<id>`) is stable under changes and cheaper than `offset` on big sets.
- **Versioning** (`/v1/tasks` or a header) lets you change the contract without breaking clients.
- **Conditional requests** (`ETag`, `If-Match`) protect from lost updates.
- **Rate limits** and authentication are added by Fastify plugins (see [20 · Security](../../modules/20-security/overview.en.md)).
- **The contract**: route schemas can be turned into an OpenAPI description by a plugin.

> ⚠️ Check: OpenAPI generation (`@fastify/swagger`) was not run in this material.

## Gotchas

- **Type coercion in schemas:**

```js
import Fastify from "fastify";

const taskSchema = {
  type: "object",
  required: ["title"],
  additionalProperties: false,
  properties: {
    title: { type: "string", minLength: 1, maxLength: 100 },
    done: { type: "boolean", default: false },
  },
};

function buildApp({ logger = false } = {}) {
  const app = Fastify({ logger });
  const tasks = new Map();
  let nextId = 1;

  // one error format for everything: { error: { code, message } }
  app.setErrorHandler((err, req, reply) => {
    if (err.validation) {
      return reply.code(400).send({ error: { code: "validation_failed", message: err.message } });
    }
    const status = err.statusCode ?? 500;
    if (status >= 500) req.log.error(err);
    reply.code(status).send({ error: { code: status >= 500 ? "internal" : "bad_request", message: status >= 500 ? "internal error" : err.message } });
  });
  app.setNotFoundHandler((req, reply) => reply.code(404).send({ error: { code: "not_found", message: "route not found" } }));

  const notFound = (reply) => reply.code(404).send({ error: { code: "not_found", message: "task not found" } });

  app.get("/tasks", {
    schema: {
      querystring: {
        type: "object",
        properties: {
          limit: { type: "integer", minimum: 1, maximum: 50, default: 10 },
          offset: { type: "integer", minimum: 0, default: 0 },
          done: { type: "boolean" },
        },
      },
    },
  }, async (req) => {
    const { limit, offset, done } = req.query;
    const all = [...tasks.values()].filter((t) => done === undefined || t.done === done);
    return { items: all.slice(offset, offset + limit), total: all.length, limit, offset };
  });

  app.get("/tasks/:id", { schema: { params: { type: "object", properties: { id: { type: "integer" } } } } },
    async (req, reply) => tasks.get(req.params.id) ?? notFound(reply));

  app.post("/tasks", { schema: { body: taskSchema } }, async (req, reply) => {
    const task = { id: nextId++, ...req.body };
    tasks.set(task.id, task);
    return reply.code(201).header("location", `/tasks/${task.id}`).send(task);
  });

  app.put("/tasks/:id", { schema: { body: taskSchema, params: { type: "object", properties: { id: { type: "integer" } } } } },
    async (req, reply) => {
      if (!tasks.has(req.params.id)) return notFound(reply);
      const task = { id: req.params.id, ...req.body };
      tasks.set(task.id, task);
      return task;
    });

  app.patch("/tasks/:id", {
    schema: { body: { type: "object", additionalProperties: false, minProperties: 1, properties: taskSchema.properties }, params: { type: "object", properties: { id: { type: "integer" } } } },
  }, async (req, reply) => {
    const task = tasks.get(req.params.id);
    if (!task) return notFound(reply);
    Object.assign(task, req.body);                       // only the given fields change
    return task;
  });

  app.delete("/tasks/:id", { schema: { params: { type: "object", properties: { id: { type: "integer" } } } } },
    async (req, reply) => (tasks.delete(req.params.id) ? reply.code(204).send() : notFound(reply)));

  return app;
}

const app = buildApp();
const r = await app.inject({ method: "POST", url: "/tasks", payload: { title: "t", done: "true" } });
console.log(r.statusCode, r.body);                       // the string "true" was coerced to boolean true
const r2 = await app.inject({ method: "POST", url: "/tasks", payload: { title: 123 } });
console.log(r2.statusCode, r2.body);                     // a number is coerced into a string
await app.close();
```

```text
201 {"id":1,"title":"t","done":true}
201 {"id":2,"title":"123","done":false}
```

The string `"true"` became `true`, the number `123` became the string `"123"`: the Ajv validator coerces types by default. Strict mode is enabled with the `ajv.customOptions.coerceTypes` option.

- **In-memory storage** is lost on restart and does not work across several instances: real use needs a database.
- **A repeated `DELETE`** returns 404: that is normal, but clients often treat deletion as idempotent and repeat it.
- **The `nextId` numbering** in memory is not safe across several processes.
- **Big lists without `limit`** are a frequent source of memory problems.

## Trade-offs and alternatives

- **REST** — simplicity and cacheability; **GraphQL** — flexible selections; **gRPC** — a strict contract and speed.
- **Zod instead of JSON Schema** — convenient TypeScript types, see [zod](../../libraries/zod/overview.en.md).

## Interview questions

<details><summary>1. Which statuses does a CRUD API return?</summary>

201 on create (with `Location`), 200 on read and update, 204 on delete with no body, 404 for a missing resource, 400 for bad input.

→ [basics](basics.en.md#resources-and-statuses)

</details>

<details><summary>2. How does PUT differ from PATCH?</summary>

PUT replaces the whole resource and is idempotent; PATCH changes only the given fields.

→ [advanced](advanced.en.md#patch-and-put)

</details>

<details><summary>3. Why the `Location` header in a 201 response?</summary>

It tells the address of the created resource.

→ [basics](basics.en.md#resources-and-statuses)

</details>

<details><summary>4. Why is input validation needed?</summary>

Without it incomplete and junk data reach the storage (in the example `title` became `undefined`).

→ [basics](basics.en.md#resources-and-statuses)

</details>

<details><summary>5. How does Fastify check the body and parameters?</summary>

By a JSON Schema in `schema: { body, querystring, params }`; on a violation the request gets 400 and goes to the error handler.

→ [advanced](advanced.en.md#schemas-and-validation)

</details>

<details><summary>6. What is a unified error format?</summary>

All error responses have one shape (`{ error: { code, message } }`), the client handles them uniformly; internal details of a 500 do not leak.

→ [advanced](advanced.en.md#a-unified-error-format)

</details>

<details><summary>7. How does pagination work?</summary>

`limit` and `offset` parameters with an upper bound; the response holds `items` and `total`.

→ [advanced](advanced.en.md#pagination)

</details>

<details><summary>8. How do you test an API without a network?</summary>

`app.inject()` simulates a request inside the process, no port is needed.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>9. What is the catch of type coercion in Fastify?</summary>

Ajv coerces types by default: the string `"true"` becomes `true`, a number becomes a string; strictness is set by a setting.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. When is offset pagination bad?</summary>

On large and changing sets: skipping rows is expensive and items shift; cursor pagination is better.

→ [expert](expert.en.md#scale-and-limits)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [Fastify](../../libraries/fastify/overview.en.md)
- [Zod](../../libraries/zod/overview.en.md)

## Sources

- [Fastify: Validation — Ajv](https://fastify.dev/docs/latest/Reference/Validation-and-Serialization/#validation)
- [RFC 9110: methods](https://www.rfc-editor.org/rfc/rfc9110#name-methods)
- [RFC 9110: status codes](https://www.rfc-editor.org/rfc/rfc9110#name-status-codes)
