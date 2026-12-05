---
title: "Типизированный API-клиент: экспертная теория"
lang: ru
track: typescript
kind: recipe
doc: expert
slug: typed-api-client
part: 2
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типизированный API-клиент: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## Реестр эндпоинтов и повтор

При масштабировании пути и схемы описывают в одном объекте, а функция `call` принимает имя эндпоинта и типизированные аргументы его пути. Для идемпотентных запросов добавлен ограниченный повтор при статусах 5xx (сервер отвечает 503 дважды, затем успехом):

```ts
import { z } from "zod";
import { startServer } from "./server.js";

const User = z.object({ id: z.number(), name: z.string() });

// One place that describes every endpoint: path and response schema
const endpoints = {
  getUser: { path: (id: number) => `/users/${id}`, response: User },
  getFlaky: { path: () => "/flaky", response: User },
} as const;

type Endpoints = typeof endpoints;

async function call<K extends keyof Endpoints>(
  base: string,
  name: K,
  ...args: Parameters<Endpoints[K]["path"]>
): Promise<z.output<Endpoints[K]["response"]>> {
  const e = endpoints[name];
  const url = base + (e.path as (...a: unknown[]) => string)(...args);
  // Retry only idempotent GET requests, with a fixed small limit
  for (let attempt = 1; ; attempt++) {
    const res = await fetch(url);
    // The cast is confined to the generic implementation; callers see exact types
    if (res.ok) return e.response.parse(await res.json()) as z.output<Endpoints[K]["response"]>;
    if (res.status < 500 || attempt === 3) throw new Error(`HTTP ${res.status}`);
  }
}

const { baseUrl, server, hits } = await startServer();
const u = await call(baseUrl, "getUser", 1);
console.log(u.name);
const f = await call(baseUrl, "getFlaky");
console.log(f.name, "after", hits.get("/flaky"), "requests");
server.close();
```

```text
Ann
Bob after 3 requests
```

Тип аргументов выводится из пути: неверный аргумент или имя эндпоинта не компилируются:

```ts
import { z } from "zod";

const endpoints = {
  getUser: { path: (id: number) => `/users/${id}`, response: z.object({ id: z.number() }) },
} as const;

type Endpoints = typeof endpoints;
declare function call<K extends keyof Endpoints>(name: K, ...args: Parameters<Endpoints[K]["path"]>): Promise<void>;

call("getUser", "one");
call("getUsers", 1);
```

```text
snippet.ts(10,17): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
snippet.ts(11,6): error TS2345: Argument of type '"getUsers"' is not assignable to parameter of type '"getUser"'.
```

## Справочник

| Тема | Решение | Проверено |
|---|---|---|
| Тип ответа | `z.output<S>` | да |
| Проверка статуса | `res.ok` и класс ошибки | да |
| Форма ответа | `safeParse` и `ValidationError` | да |
| Таймаут | `AbortSignal.timeout` | да |
| Реестр эндпоинтов | объект с `path` и `response` | да |
| Повтор | только идемпотентные запросы, ограничение попыток | да (простой вариант) |
| Задержка между повторами, `Retry-After`, джиттер | не реализованы | не запускалось |
| Генерация из OpenAPI | отдельный инструмент | не запускалось |

> ⚠️ Проверить: стратегии повтора с задержкой (экспоненциальная пауза, `Retry-After`), отмена пользователем (`AbortController`) и генерация клиента из OpenAPI — по документации; здесь не запускались.

## Внутреннее устройство

`fetch` возвращает `Response`; `res.json()` читает тело и разбирает JSON, возвращая `any`. Схема `parse` проходит по значению и либо возвращает типизированный результат, либо выбрасывает `ZodError`. Тип `z.output` существует только при компиляции.

## Подвохи

- **`fetch` не бросает исключение на 4xx/5xx:** проверено на `/missing` (статус 404 проверяется вручную).
- **Тип `Parameters<Endpoints[K]["path"]>` для пути:** при необязательных или перегруженных путях выводится только последняя сигнатура.
- **Повтор без идемпотентности:** повторная отправка `POST` может создать дубликат.
- **Таймаут задаётся на запрос,** а не на всю цепочку: общий дедлайн нужно передавать отдельно.
- **Тело `res.json()` можно прочитать один раз.**

## Компромиссы и альтернативы

- **Свой клиент или библиотека (`ky`, `axios`, `ofetch`):** библиотеки дают повторы и перехватчики, свой клиент — минимум зависимостей.
- **Схемы вручную или из OpenAPI:** генерация исключает расхождения, но добавляет шаг сборки.
- **Проверка ответа или доверие серверу:** для своего API с общими типами проверку можно ослабить; для внешнего — нельзя.

> ⚠️ Проверить: возможности и API `ky`, `axios`, `ofetch` и генераторов OpenAPI — по их документации; не запускались.

## Вопросы с собеседований

<details><summary>1. Почему приведение `res.json() as User` небезопасно?</summary>

`json()` возвращает `any`, а `as` только обещает компилятору; изменение формата на сервере обнаружится далеко от места причины.

→ [основы](basics.ru.md#функция-getjson)

</details>

<details><summary>2. Как получить тип результата из схемы?</summary>

`z.output<typeof Schema>`; параметр функции `S extends z.ZodType`.

→ [основы](basics.ru.md#функция-getjson)

</details>

<details><summary>3. Бросает ли `fetch` исключение на 404?</summary>

Нет, только на сетевых ошибках; статус проверяют по `res.ok`.

→ [основы](basics.ru.md#функция-getjson)

</details>

<details><summary>4. Как реализовать таймаут?</summary>

`signal: AbortSignal.timeout(ms)`; по истечении `fetch` отклоняется с `TimeoutError`.

→ [продвинутый уровень](advanced.ru.md#версия-для-продакшена)

</details>

<details><summary>5. Зачем разные классы ошибок?</summary>

Чтобы вызывающий код различал статус, неверную форму и таймаут и принимал разные решения (повторить, сообщить, прервать).

→ [продвинутый уровень](advanced.ru.md#версия-для-продакшена)

</details>

<details><summary>6. Что будет, если не проверить `res.ok`?</summary>

Тело ошибки разберётся схемой успешного ответа и даст путаное сообщение о неверной форме.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>7. Для чего реестр эндпоинтов?</summary>

Путь и схема описаны в одном месте; вызов по имени типизирует аргументы и результат.

→ [экспертный уровень](expert.ru.md#реестр-эндпоинтов-и-повтор)

</details>

<details><summary>8. Какие запросы можно повторять?</summary>

Идемпотентные (например, `GET`), с ограниченным числом попыток; повтор `POST` может создать дубликат.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>9. Что нужно добавить к простому повтору в реальной системе?</summary>

Задержку с ростом и джиттером, учёт `Retry-After` и общий дедлайн.

→ [экспертный уровень](expert.ru.md#справочник)

</details>

<details><summary>10. Когда лучше библиотека, чем свой клиент?</summary>

Когда нужны перехватчики, повторы и прочая готовая функциональность; свой клиент — при минимуме зависимостей.

→ [экспертный уровень](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [zod](../../libraries/zod/overview.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)

## Источники

- [MDN: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API)
- [MDN: AbortSignal.timeout()](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
- [Zod: Basic usage](https://zod.dev/basics)
