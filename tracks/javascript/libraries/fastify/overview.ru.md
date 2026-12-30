---
title: "Fastify"
lang: ru
track: javascript
kind: library
doc: overview
slug: fastify
part: 2
levels: [1, 2, 3, 4, 5]
tags: [fastify,rest-api,web-framework,json-schema,nodejs]
versions: "Fastify 5.12.8, Node.js 24"
status: draft
updated: 2026-12-17
---

# Fastify

🌐 **Русский** · [English](overview.en.md)

> Fastify — быстрый веб-фреймворк для Node.js со схемами JSON Schema, хуками и плагинами.

## Коротко

Fastify описывает HTTP-сервис через маршруты, схемы запросов и ответов и плагины. Схема проверяет вход и ускоряет сериализацию выхода, хуки задают сквозное поведение, плагины изолируют части приложения. Для тестов не нужна сеть: `inject` вызывает приложение напрямую.

## Ключевые идеи

- Маршрут: `app.get("/path", async (req, reply) => ...)`; возвращаемое значение — ответ.
- Схемы `body`, `querystring`, `params`, `response` на JSON Schema.
- Хуки жизненного цикла: `onRequest`, `preHandler`, `onSend`, `onResponse`.
- Плагины (`register`) изолируют хуки и декораторы.
- `setErrorHandler` — единая обработка ошибок.
- `inject` — тесты без сети.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Производительный JSON API со схемами | Fastify |
| Нужна огромная экосистема промежуточных слоёв Express | Express |
| Нужен полный фреймворк с DI и модулями | NestJS (поверх Fastify или Express) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маршруты, запросы и ответы, параметры, тело, тестирование через `inject` |
| [2. Продвинутая теория](advanced.ru.md) | схемы JSON Schema, хуки, плагины и инкапсуляция, декораторы, обработка ошибок |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript fastify level 6` |

## Связанные материалы

- [12 · Промисы и async/await](../../modules/12-promises-and-async-await/overview.ru.md)
- [15 · Тестирование](../../modules/15-testing/overview.ru.md)
- [Проект: REST-сервис на Node.js](../../projects/rest-service/overview.ru.md)
- Аналоги: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md), [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [21 · HTTP-сервис на Node.js](../../modules/21-http-service/overview.ru.md)
- [Рецепт: REST API](../../recipes/rest-api/overview.ru.md)
