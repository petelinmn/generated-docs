---
title: "REST API: масштаб и граничные случаи"
lang: ru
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

# REST API: масштаб и граничные случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимальное](basics.ru.md) и [продакшен-решение](advanced.ru.md). Версия: Node.js 24.15, Fastify 5.12.8.

## Справочник

| Метод | Назначение | Идемпотентен | Успешный статус |
|---|---|---|---|
| GET | чтение | да | 200 |
| POST | создание | нет | 201 + `Location` |
| PUT | замена целиком | да | 200 |
| PATCH | частичное изменение | зависит от реализации | 200 |
| DELETE | удаление | да | 204 |

| Статус | Когда |
|---|---|
| 400 | неверный ввод |
| 401 / 403 | нет аутентификации / нет прав |
| 404 | нет ресурса |
| 409 | конфликт состояния (дубликат, устаревшая версия) |
| 422 | синтаксис верен, смысл нет (по соглашению API) |
| 429 | слишком много запросов |
| 500 | сбой сервера |

## Масштаб и ограничения

- **Курсорная пагинация** (`?after=<id>`) стабильна при изменениях и дешевле `offset` на больших наборах.
- **Версионирование** (`/v1/tasks` или заголовок) позволяет менять контракт без поломки клиентов.
- **Условные запросы** (`ETag`, `If-Match`) защищают от потерянных обновлений.
- **Лимиты запросов** и аутентификация ставятся плагинами Fastify (см. [20 · Безопасность](../../modules/20-security/overview.ru.md)).
- **Контракт**: схемы маршрутов можно превратить в OpenAPI-описание плагином.

> ⚠️ Проверить: генерация OpenAPI (`@fastify/swagger`) в этом материале не запускалась.

## Подвохи

- **Приведение типов в схемах:**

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

Строка `"true"` стала `true`, число `123` — строкой `"123"`: валидатор Ajv по умолчанию приводит типы. Строгий режим включают опцией `ajv.customOptions.coerceTypes`.

- **Хранилище в памяти** теряется при перезапуске и не работает в нескольких экземплярах: для реальной работы нужна БД.
- **`DELETE` повторный** возвращает 404: это нормально, но клиенты часто считают удаление идемпотентным и повторяют его.
- **Нумерация `nextId`** в памяти не потокобезопасна для нескольких процессов.
- **Большие списки без `limit`** — частый источник проблем с памятью.

## Компромиссы и альтернативы

- **REST** — простота и кэшируемость; **GraphQL** — гибкость выборок; **gRPC** — строгий контракт и скорость.
- **Zod вместо JSON Schema** — удобные типы TypeScript, см. [zod](../../libraries/zod/overview.ru.md).

## Вопросы с собеседований

<details><summary>1. Какие статусы возвращает CRUD-API?</summary>

201 при создании (с `Location`), 200 при чтении и обновлении, 204 при удалении без тела, 404 для отсутствующего ресурса, 400 для неверного ввода.

→ [basics](basics.ru.md#ресурсы-и-статусы)

</details>

<details><summary>2. Чем PUT отличается от PATCH?</summary>

PUT заменяет ресурс целиком и идемпотентен; PATCH меняет только переданные поля.

→ [advanced](advanced.ru.md#patch-и-put)

</details>

<details><summary>3. Зачем заголовок `Location` в ответе 201?</summary>

Он сообщает адрес созданного ресурса.

→ [basics](basics.ru.md#ресурсы-и-статусы)

</details>

<details><summary>4. Почему нужна валидация входа?</summary>

Без неё в хранилище попадают неполные и мусорные данные (в примере `title` стал `undefined`).

→ [basics](basics.ru.md#ресурсы-и-статусы)

</details>

<details><summary>5. Как Fastify проверяет тело и параметры?</summary>

По схеме JSON Schema в `schema: { body, querystring, params }`; при нарушении запрос получает 400 и попадает в обработчик ошибок.

→ [advanced](advanced.ru.md#схемы-и-валидация)

</details>

<details><summary>6. Что такое единый формат ошибок?</summary>

Все ответы-ошибки имеют одну форму (`{ error: { code, message } }`), клиент обрабатывает их одинаково; внутренние детали 500 наружу не уходят.

→ [advanced](advanced.ru.md#единый-формат-ошибок)

</details>

<details><summary>7. Как устроена пагинация?</summary>

Параметры `limit` и `offset` с верхней границей; ответ содержит `items` и `total`.

→ [advanced](advanced.ru.md#пагинация)

</details>

<details><summary>8. Как тестировать API без сети?</summary>

`app.inject()` имитирует запрос внутри процесса, порт не нужен.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>9. Какой подвох у приведения типов в Fastify?</summary>

Ajv по умолчанию приводит типы: строка `"true"` становится `true`, число — строкой; строгость задают настройкой.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда offset-пагинация плоха?</summary>

На больших и меняющихся наборах: пропуск строк дорог, элементы сдвигаются; лучше курсорная пагинация.

→ [expert](expert.ru.md#масштаб-и-ограничения)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [Fastify](../../libraries/fastify/overview.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)

## Источники

- [Fastify: Validation — Ajv](https://fastify.dev/docs/latest/Reference/Validation-and-Serialization/#validation)
- [RFC 9110: методы](https://www.rfc-editor.org/rfc/rfc9110#name-methods)
- [RFC 9110: коды статуса](https://www.rfc-editor.org/rfc/rfc9110#name-status-codes)
