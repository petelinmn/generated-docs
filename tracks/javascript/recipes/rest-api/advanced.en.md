---
title: "A REST API: production-ready"
lang: en
track: javascript
kind: recipe
doc: advanced
slug: rest-api
part: 2
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-04
---

# A REST API: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md). Version: Node.js 24.15, Fastify 5.12.8.

## Schemas and validation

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

export function buildApp({ logger = false } = {}) {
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
```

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

const call = async (app, method, url, payload) => {
  const r = await app.inject({ method, url, payload });
  const body = r.body ? JSON.parse(r.body) : undefined;
  console.log(method, url, r.statusCode, body ?? "", r.headers.location ?? "");
  return body;
};

const app = buildApp();
for (let i = 1; i <= 3; i++) await call(app, "POST", "/tasks", { title: `task ${i}` });
await call(app, "POST", "/tasks", { title: "" });
await call(app, "POST", "/tasks", { title: "x", extra: 1 });
await call(app, "PATCH", "/tasks/2", { done: true });
await call(app, "GET", "/tasks?limit=2&offset=1");
await call(app, "GET", "/tasks?done=true");
await call(app, "GET", "/tasks?limit=500");
await call(app, "GET", "/tasks/abc");
await call(app, "GET", "/tasks/99");
await call(app, "GET", "/nope");
await app.close();
```

```text
POST /tasks 201 { id: 1, title: 'task 1', done: false } /tasks/1
POST /tasks 201 { id: 2, title: 'task 2', done: false } /tasks/2
POST /tasks 201 { id: 3, title: 'task 3', done: false } /tasks/3
POST /tasks 400 {
  error: {
    code: 'validation_failed',
    message: 'body/title must NOT have fewer than 1 characters'
  }
} 
POST /tasks 201 { id: 4, title: 'x', done: false } /tasks/4
PATCH /tasks/2 200 { id: 2, title: 'task 2', done: true } 
GET /tasks?limit=2&offset=1 200 {
  items: [
    { id: 2, title: 'task 2', done: true },
    { id: 3, title: 'task 3', done: false }
  ],
  total: 4,
  limit: 2,
  offset: 1
} 
GET /tasks?done=true 200 {
  items: [ { id: 2, title: 'task 2', done: true } ],
  total: 1,
  limit: 10,
  offset: 0
} 
GET /tasks?limit=500 400 {
  error: {
    code: 'validation_failed',
    message: 'querystring/limit must be <= 50'
  }
} 
GET /tasks/abc 400 {
  error: { code: 'validation_failed', message: 'params/id must be integer' }
} 
GET /tasks/99 404 { error: { code: 'not_found', message: 'task not found' } } 
GET /nope 404 { error: { code: 'not_found', message: 'route not found' } } 
```

What the runs show:

- An empty `title` → `400`. An extra field `extra` causes no error: Fastify removes it by default (`removeAdditional`) and the task is created without it.
- `limit=500` above the maximum → `400`.
- `/tasks/abc` → `400`: the `id` parameter is declared an integer.
- An unknown route `/nope` → `404` in the common format.

## A unified error format

`setErrorHandler` turns any error into `{ error: { code, message } }`. For 5xx errors the client gets the generic `internal error` while the details go to the log (`req.log.error`).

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
const created = await app.inject({ method: "POST", url: "/tasks", payload: { title: "t" } });
console.log(created.statusCode, created.headers["content-type"], created.headers.location);
const del = await app.inject({ method: "DELETE", url: "/tasks/1" });
console.log(del.statusCode, JSON.stringify(del.body));
await app.close();
```

```text
201 application/json; charset=utf-8 /tasks/1
204 ""
```

## Pagination

The list takes `limit` (1–50, default 10), `offset` and a `done` filter; the response holds `items`, `total`, `limit`, `offset`. The upper bound of `limit` protects the server from a request for "all" records.

## PATCH and PUT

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
await app.inject({ method: "POST", url: "/tasks", payload: { title: "a" } });
const put = () => app.inject({ method: "PUT", url: "/tasks/1", payload: { title: "b", done: true } });
console.log((await put()).body === (await put()).body);          // PUT is idempotent
const post = () => app.inject({ method: "POST", url: "/tasks", payload: { title: "c" } });
console.log((await post()).json().id, (await post()).json().id); // POST is not
await app.close();
```

```text
true
2 3
```

`PUT` replaces the whole resource and is idempotent: a repeat gives the same result. `POST` creates a new resource on every call. `PATCH` changes only the given fields (`minProperties: 1` forbids an empty body).

## Tests

```js
import { test } from "node:test";
import assert from "node:assert/strict";
import { buildApp } from "./app.mjs";

test("create, read, delete", async (t) => {
  const app = buildApp();
  t.after(() => app.close());

  const created = await app.inject({ method: "POST", url: "/tasks", payload: { title: "a" } });
  assert.equal(created.statusCode, 201);
  assert.equal(created.headers.location, "/tasks/1");

  assert.deepEqual((await app.inject("/tasks/1")).json(), { id: 1, title: "a", done: false });
  assert.equal((await app.inject({ method: "DELETE", url: "/tasks/1" })).statusCode, 204);
  assert.equal((await app.inject("/tasks/1")).statusCode, 404);
});

test("validation errors use the unified format", async (t) => {
  const app = buildApp();
  t.after(() => app.close());
  const r = await app.inject({ method: "POST", url: "/tasks", payload: { title: "" } });
  assert.equal(r.statusCode, 400);
  assert.equal(r.json().error.code, "validation_failed");
});

test("pagination", async (t) => {
  const app = buildApp();
  t.after(() => app.close());
  for (let i = 0; i < 5; i++) await app.inject({ method: "POST", url: "/tasks", payload: { title: `t${i}` } });
  const page = (await app.inject("/tasks?limit=2&offset=3")).json();
  assert.deepEqual(page.items.map((x) => x.id), [4, 5]);
  assert.equal(page.total, 5);
});
```

```console
$ node --test app.test.mjs
✔ create, read, delete
✔ validation errors use the unified format
✔ pagination
ℹ tests 3
ℹ pass 3
ℹ fail 0
```

## Related materials

- [Basics](basics.en.md) · [Scale and edge cases](expert.en.md)
- [Fastify](../../libraries/fastify/overview.en.md)
- [Recipe: configuration from the environment](../config-from-env/overview.en.md)

## Sources

- [Fastify: Validation and Serialization](https://fastify.dev/docs/latest/Reference/Validation-and-Serialization/)
- [Fastify: Errors](https://fastify.dev/docs/latest/Reference/Errors/)
- [RFC 9110: HTTP semantics](https://www.rfc-editor.org/rfc/rfc9110)
