---
title: "Рецепт: REST API"
lang: ru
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

# Рецепт: REST API

🌐 **Русский** · [English](overview.en.md)

> Рецепт: REST API на Node.js — ресурсы, методы и коды статусов, валидация, пагинация, единый формат ошибок и тесты.

## Коротко

REST API описывает ресурсы адресами (`/tasks/1`) и действия над ними — методами HTTP. Рецепт строит API задач на [Fastify](../../libraries/fastify/overview.ru.md): сначала CRUD в памяти, затем схемы валидации, пагинация, единый формат ошибок и тесты без сети.

## Ключевые идеи

- Ресурс — существительное в URL; действие — метод (GET, POST, PUT, PATCH, DELETE).
- Статусы несут смысл: 201 + `Location`, 204, 400, 404.
- Вход проверяют по схеме, а не вручную.
- Формат ошибок единый; детали 500 не уходят клиенту.
- Списки постраничные, с верхней границей `limit`.
- PUT идемпотентен, POST — нет.
- Тесты через `inject`: быстро и без порта.

## Минимальное решение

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

## Когда применять и когда нет

| Ситуация | Решение |
|---|---|
| CRUD над ресурсами, публичный или внутренний API | REST |
| Гибкие выборки на стороне клиента | GraphQL |
| Вызовы между сервисами со строгим контрактом | gRPC |
| События в реальном времени | WebSocket / SSE |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное решение: CRUD в памяти на Fastify, коды статусов |
| [2. Продвинутая теория](advanced.ru.md) | готовое к продакшену: схемы валидации, пагинация, единый формат ошибок, тесты через `inject` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript recipes/rest-api level 6` |

## Связанные материалы

- [Fastify](../../libraries/fastify/overview.ru.md)
- [21 · HTTP-сервис на Node.js](../../modules/21-http-service/overview.ru.md)
- [Проект: REST-сервис на Node.js](../../projects/rest-service/overview.ru.md)
- [Рецепт: конфигурация из окружения](../config-from-env/overview.ru.md)
- Аналоги: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md), [C#: пагинация и фильтрация](../../../csharp/recipes/pagination-filtering/overview.ru.md)
