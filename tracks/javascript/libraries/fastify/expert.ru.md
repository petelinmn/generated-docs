---
title: "Fastify: экспертная теория"
lang: ru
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

# Fastify: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15, Fastify 5.12.8.

## Справочник

| Область | Возможности |
|---|---|
| Создание | `Fastify(options)` (`logger`, `ajv`, `bodyLimit`, `trustProxy`, `caseSensitive` и др.), `listen`, `ready`, `close`, `inject` |
| Маршруты | `get/post/put/patch/delete/head/options`, `route({ method, url, schema, handler, ... })`, префиксы, параметры `:id`, подстановки `*` |
| Запрос | `req.params`, `req.query`, `req.body`, `req.headers`, `req.id`, `req.log` |
| Ответ | `reply.code`, `reply.header`, `reply.type`, `reply.send`, `reply.redirect`, `reply.hijack` |
| Схемы | `body`, `querystring`, `params`, `headers`, `response`; общие схемы `addSchema` |
| Хуки | `onRequest`, `preParsing`, `preValidation`, `preHandler`, `preSerialization`, `onSend`, `onResponse`, `onError`, `onTimeout`; приложения: `onReady`, `onClose`, `onRoute`, `onRegister` |
| Плагины и декораторы | `register`, `decorate`, `decorateRequest`, `decorateReply`, `fastify-plugin` |
| Ошибки | `setErrorHandler`, `setNotFoundHandler`, `error.statusCode`, `error.validation` |
| Прочее | `addContentTypeParser`, `setValidatorCompiler`, `setSerializerCompiler`, `printRoutes` |

> ⚠️ Проверить: таблица даёт обзор по группам; параметры `Fastify(options)` и перечень хуков зависят от версии 5.x — сверьте с разделами Server и Hooks документации.

## Внутреннее устройство

Маршруты хранятся в роутере на префиксном дереве. Приложение собирается из плагинов (`avvio`) в порядке регистрации; каждый `register` создаёт новый контекст-потомок с копией декораторов и хуков родителя — это и есть инкапсуляция. Схемы компилируются (Ajv и `fast-json-stringify`) один раз при регистрации маршрута, поэтому валидация и сериализация на запросе быстрые.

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

## Подвохи

- **`return reply` в `async`.** Если вызвали `reply.send` в `async`-обработчике, верните `reply`, иначе возможна ошибка о повторной отправке.
- **Схема `response` скрывает поля**: добавили поле в данные, но не в схему — клиент его не увидит.
- **Хуки плагина не видны снаружи**: чтобы действие распространялось на всё приложение, регистрируйте его на корневом экземпляре или через `fastify-plugin`.
- **Ошибка в обработчике по умолчанию раскрывает текст** — ставьте `setErrorHandler`.
- **Форма сообщения валидации** — это сообщение Ajv; для клиента лучше преобразовать.
- **`inject` не проходит сетевой стек** — не заменяет проверки с реальным сервером для заголовков прокси и TLS.
- **Загрузка тела**: `bodyLimit` по умолчанию ограничивает размер тела; больше — только по настройке.

## Компромиссы и альтернативы

- **Express** — самая большая экосистема, но без встроенных схем и с более медленным ядром.
- **Hono**, **Koa** — минималистичные альтернативы; **NestJS** — «большой» фреймворк, использующий Fastify как транспорт.
- **Встроенный `node:http`** — для учебных и очень простых случаев.
- **Zod вместо JSON Schema** — можно подключить через компилятор валидации, если схемы уже написаны на [Zod](../zod/overview.ru.md).

## Вопросы с собеседований

<details><summary>1. Как тестировать маршруты Fastify без сети?</summary>

`app.inject({ method, url, payload })` имитирует HTTP-запрос и возвращает ответ; порт открывать не нужно.

→ [basics](basics.ru.md#тестирование-через-inject)

</details>

<details><summary>2. Что даёт схема ответа (`response`)?</summary>

Сериализацию по схеме: лишние поля отбрасываются (в примере `secret` не вышел наружу), а запись быстрее обычного `JSON.stringify`.

→ [advanced](advanced.ru.md#схемы)

</details>

<details><summary>3. Что происходит при невалидном теле?</summary>

Fastify отвечает `400` с описанием ошибки, обработчик не вызывается.

→ [advanced](advanced.ru.md#схемы)

</details>

<details><summary>4. Приводит ли Fastify типы в `querystring`?</summary>

Да: по схеме `"?n=5"` превращается в число; подстановка `default` тоже выполняется.

→ [advanced](advanced.ru.md#схемы)

</details>

<details><summary>5. Каков порядок хуков жизненного цикла запроса?</summary>

`onRequest` → `preValidation` → `preHandler` → обработчик → `onSend` → `onResponse` (и `onError` при ошибке).

→ [advanced](advanced.ru.md#хуки)

</details>

<details><summary>6. Что такое инкапсуляция плагинов?</summary>

Хуки и декораторы, добавленные внутри плагина, действуют только в нём и в дочерних; соседние и родительский контексты их не видят.

→ [advanced](advanced.ru.md#плагины-и-инкапсуляция)

</details>

<details><summary>7. Что вернёт сервер при необработанной ошибке?</summary>

`500` с сообщением ошибки по умолчанию — поэтому ставят свой `setErrorHandler`, чтобы не раскрывать внутренности.

→ [advanced](advanced.ru.md#ошибки)

</details>

<details><summary>8. Зачем `await app.ready()` и `app.close()`?</summary>

`ready` дожидается регистрации всех плагинов и хуков `onReady`; `close` вызывает `onClose` и освобождает ресурсы.

→ [advanced](advanced.ru.md#жизненный-цикл-приложения)

</details>

<details><summary>9. Что нужно вернуть из `async`-обработчика, если вызвали `reply.send`?</summary>

Сам `reply` (или `await reply`): иначе Fastify решит, что ответ — возвращаемое значение, и возникнет конфликт.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Чем `decorate` отличается от глобальной переменной?</summary>

Декоратор принадлежит экземпляру и подчиняется инкапсуляции; он виден в нужном контексте и легко подменяется в тестах.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Zod](../zod/overview.ru.md)
- Аналоги: [Python: FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md), [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [Fastify: Reference](https://fastify.dev/docs/latest/Reference/)
- [Fastify: Server](https://fastify.dev/docs/latest/Reference/Server/)
- [Fastify: Lifecycle](https://fastify.dev/docs/latest/Reference/Lifecycle/)
- [Fastify: Hooks](https://fastify.dev/docs/latest/Reference/Hooks/)
