---
title: "Recipe: a REST API"
lang: en
track: javascript
kind: recipe
doc: overview
slug: rest-api
part: 2
levels: [1, 2, 3, 4, 5]
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-17
---

# Recipe: a REST API

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a REST API on Node.js — resources, methods and status codes, validation, pagination, a unified error format and tests.

## In short

A REST API describes resources by addresses (`/tasks/1`) and actions on them by HTTP methods. The recipe builds a task API on [Fastify](../../libraries/fastify/overview.en.md): first in-memory CRUD, then validation schemas, pagination, a unified error format and tests without a network.

## Key ideas

- A resource is a noun in the URL; an action is a method (GET, POST, PUT, PATCH, DELETE).
- Statuses carry meaning: 201 + `Location`, 204, 400, 404.
- Input is checked by a schema, not by hand.
- One error format; the details of a 500 do not go to the client.
- Lists are paged, with an upper bound on `limit`.
- PUT is idempotent, POST is not.
- Tests through `inject`: fast and without a port.

## Minimal solution

```js
import Fastify from "fastify";

export function buildApp() {
  const app = Fastify();
  const tasks = new Map();
  let nextId = 1;

  app.get("/tasks", async () => [...tasks.values()]);

  app.get("/tasks/:id", async (req, reply) => {
    const task = tasks.get(Number(req.params.id));
    return task ?? reply.code(404).send({ error: "not found" });
  });

  app.post("/tasks", async (req, reply) => {
    const task = { id: nextId++, title: req.body.title, done: false };
    tasks.set(task.id, task);
    return reply.code(201).header("location", `/tasks/${task.id}`).send(task);
  });

  app.put("/tasks/:id", async (req, reply) => {
    const id = Number(req.params.id);
    if (!tasks.has(id)) return reply.code(404).send({ error: "not found" });
    const task = { id, title: req.body.title, done: Boolean(req.body.done) };
    tasks.set(id, task);
    return task;
  });

  app.delete("/tasks/:id", async (req, reply) => {
    return tasks.delete(Number(req.params.id)) ? reply.code(204).send() : reply.code(404).send({ error: "not found" });
  });

  return app;
}
```

```js
import Fastify from "fastify";

function buildApp() {
  const app = Fastify();
  const tasks = new Map();
  let nextId = 1;

  app.get("/tasks", async () => [...tasks.values()]);

  app.get("/tasks/:id", async (req, reply) => {
    const task = tasks.get(Number(req.params.id));
    return task ?? reply.code(404).send({ error: "not found" });
  });

  app.post("/tasks", async (req, reply) => {
    const task = { id: nextId++, title: req.body.title, done: false };
    tasks.set(task.id, task);
    return reply.code(201).header("location", `/tasks/${task.id}`).send(task);
  });

  app.put("/tasks/:id", async (req, reply) => {
    const id = Number(req.params.id);
    if (!tasks.has(id)) return reply.code(404).send({ error: "not found" });
    const task = { id, title: req.body.title, done: Boolean(req.body.done) };
    tasks.set(id, task);
    return task;
  });

  app.delete("/tasks/:id", async (req, reply) => {
    return tasks.delete(Number(req.params.id)) ? reply.code(204).send() : reply.code(404).send({ error: "not found" });
  });

  return app;
}

const call = async (app, method, url, payload) => {
  const r = await app.inject({ method, url, payload });
  const body = r.body ? JSON.parse(r.body) : undefined;
  console.log(method, url, r.statusCode, body ?? "", r.headers.location ?? "");
  return body;
};

const app = buildApp();
await call(app, "POST", "/tasks", { title: "write docs" });
await call(app, "POST", "/tasks", { title: "run tests" });
await call(app, "GET", "/tasks");
await call(app, "PUT", "/tasks/1", { title: "write docs", done: true });
await call(app, "GET", "/tasks/1");
await call(app, "DELETE", "/tasks/2");
await call(app, "GET", "/tasks/2");
await app.close();
```

```text
POST /tasks 201 { id: 1, title: 'write docs', done: false } /tasks/1
POST /tasks 201 { id: 2, title: 'run tests', done: false } /tasks/2
GET /tasks 200 [
  { id: 1, title: 'write docs', done: false },
  { id: 2, title: 'run tests', done: false }
] 
PUT /tasks/1 200 { id: 1, title: 'write docs', done: true } 
GET /tasks/1 200 { id: 1, title: 'write docs', done: true } 
DELETE /tasks/2 204  
GET /tasks/2 404 { error: 'not found' } 
```

## When to use and when not

| Situation | Solution |
|---|---|
| CRUD over resources, a public or internal API | REST |
| Flexible client-side selections | GraphQL |
| Calls between services with a strict contract | gRPC |
| Real-time events | WebSocket / SSE |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal solution: in-memory CRUD on Fastify, status codes |
| [2. Advanced theory](advanced.en.md) | production-ready: validation schemas, pagination, a unified error format, tests through `inject` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript recipes/rest-api level 6` |

## Related materials

- [Fastify](../../libraries/fastify/overview.en.md)
- [21 · An HTTP service on Node.js](../../modules/21-http-service/overview.en.md)
- [Project: a Node.js REST service](../../projects/rest-service/overview.en.md)
- [Recipe: configuration from the environment](../config-from-env/overview.en.md)
- Analogues: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.en.md), [C#: pagination and filtering](../../../csharp/recipes/pagination-filtering/overview.en.md)
