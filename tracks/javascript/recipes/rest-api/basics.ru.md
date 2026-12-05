---
title: "REST API: минимальное решение"
lang: ru
track: javascript
kind: recipe
doc: basics
slug: rest-api
part: 2
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-04
---

# REST API: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Версия: Node.js 24.15, Fastify 5.12.8 (ESM). Запросы выполняются через `app.inject()` без сети; вспомогательная `call` печатает метод, адрес, статус, тело и `Location`.

## Ресурсы и статусы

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

- `POST /tasks` → `201` и заголовок `Location` с адресом нового ресурса.
- `GET /tasks`, `GET /tasks/:id` → `200`; отсутствующий ресурс → `404`.
- `PUT` заменяет ресурс, `DELETE` → `204` без тела.

Минимальная версия ничего не проверяет:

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

const app = buildApp();
const r = await app.inject({ method: "POST", url: "/tasks", payload: "{oops", headers: { "content-type": "application/json" } });
console.log(r.statusCode, JSON.parse(r.body).code);
const r2 = await app.inject({ method: "POST", url: "/tasks", payload: { wrong: 1 } });
console.log(r2.statusCode, r2.body);                  // the title is undefined: junk is stored
await app.close();
```

```text
400 FST_ERR_CTP_INVALID_JSON_BODY
201 {"id":1,"done":false}
```

Неверный JSON Fastify отклоняет сам (`400`), но тело без `title` сохраняется с `title` равным `undefined`. Это исправляют схемы на [продвинутом уровне](advanced.ru.md).

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)
- [21 · HTTP-сервис на Node.js](../../modules/21-http-service/overview.ru.md)

## Источники

- [Fastify: Routes](https://fastify.dev/docs/latest/Reference/Routes/)
- [Fastify: Testing — inject](https://fastify.dev/docs/latest/Guides/Testing/)
- [MDN: HTTP-методы](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Methods)
