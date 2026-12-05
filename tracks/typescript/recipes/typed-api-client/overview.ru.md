---
title: "Типизированный API-клиент"
lang: ru
track: typescript
kind: recipe
doc: overview
slug: typed-api-client
part: 2
levels: [1, 2, 3, 4]
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типизированный API-клиент

🌐 **Русский** · [English](overview.en.md)

> Рецепт: типизированный клиент для HTTP API — функция, которая вызывает `fetch`, проверяет ответ схемой zod и возвращает значение с точным типом; ошибки сети, статуса и формы ответа различимы.

## Коротко

Ответ `fetch(...).then(r => r.json())` имеет тип `any`: приведение `as User` ничего не проверяет. Решение — описывать ответ схемой [zod](../../libraries/zod/overview.ru.md) и разбирать ответ на границе: тип результата выводится из схемы, а несоответствие формы ловится сразу. В продакшен-версии добавляются классы ошибок (статус и форма ответа), таймаут через `AbortSignal.timeout`, а в масштабируемой — реестр эндпоинтов с типизированными аргументами и ограниченный повтор для идемпотентных запросов. Рецепт опирается на [модуль 13](../../modules/13-errors-and-validation/overview.ru.md) и [модуль 12](../../modules/12-async-types/overview.ru.md).

## Ключевые идеи

- `res.json()` возвращает `any`; схема превращает его в проверенный тип.
- Тип результата: `z.output<typeof Schema>`.
- Различимые ошибки: статус HTTP, неверная форма, таймаут.
- Таймаут: `AbortSignal.timeout(ms)`.
- Реестр эндпоинтов: путь и схема в одном месте, вызов по имени.
- Повторять можно только идемпотентные запросы и с ограничением числа попыток.
- Тесты — с локальным сервером на свободном порту, без внешней сети.

## Минимальный пример

```ts
import { z } from "zod";
import { startServer } from "./server.js";

const User = z.object({ id: z.number(), name: z.string() });

// The type of the result comes from the schema, not from a cast
async function getJson<S extends z.ZodType>(url: string, schema: S): Promise<z.output<S>> {
  const res = await fetch(url);
  return schema.parse(await res.json());
}

const { baseUrl, server } = await startServer();
const user = await getJson(`${baseUrl}/users/1`, User);
console.log(user.name.toUpperCase());

try {
  await getJson(`${baseUrl}/bad`, User);
} catch (e) {
  console.log((e as Error).name);
}
server.close();
```

```text
ANN
ZodError
```

Вспомогательный сервер (`server.ts`) — локальный стенд на свободном порту:

`server.ts`:

```ts
import { createServer, type Server } from "node:http";
import type { AddressInfo } from "node:net";

// A throw-away loopback server standing in for a real API
export async function startServer(): Promise<{ baseUrl: string; server: Server; hits: Map<string, number> }> {
  const hits = new Map<string, number>();
  const server = createServer((req, res) => {
    const url = req.url ?? "/";
    hits.set(url, (hits.get(url) ?? 0) + 1);
    res.setHeader("content-type", "application/json");
    if (url === "/users/1") {
      res.end(JSON.stringify({ id: 1, name: "Ann" }));
    } else if (url === "/bad") {
      res.end(JSON.stringify({ id: "one" }));
    } else if (url === "/flaky" && (hits.get(url) ?? 0) < 3) {
      res.statusCode = 503;
      res.end(JSON.stringify({ error: "try later" }));
    } else if (url === "/flaky") {
      res.end(JSON.stringify({ id: 2, name: "Bob" }));
    } else if (url === "/slow") {
      setTimeout(() => res.end(JSON.stringify({ id: 3, name: "Slow" })), 300);
    } else {
      res.statusCode = 404;
      res.end(JSON.stringify({ error: "not found" }));
    }
  });
  await new Promise<void>((r) => server.listen(0, "127.0.0.1", r));
  const { port } = server.address() as AddressInfo;
  return { baseUrl: `http://127.0.0.1:${port}`, server, hits };
}
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Внешний API, формат которого может измениться | схема на границе |
| Свой API с общей схемой | общие схемы или кодогенерация (OpenAPI) |
| Один запрос в скрипте | `fetch` и простая проверка |
| Критичная к задержке цепочка | таймауты и ограничение повторов |

- ❌ Не приводите `res.json()` через `as`: ошибка проявится позже и далеко.
- ❌ Не повторяйте небезопасные (непериодичные) запросы без идемпотентности.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `getJson` со схемой, локальный стенд |
| [2. Продвинутая теория](advanced.ru.md) | классы ошибок, таймаут, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript typed-api-client level 5` |
| 6. Тесты | пока не создан — `/learn typescript typed-api-client level 6` |

## Связанные материалы

- [zod](../../libraries/zod/overview.ru.md)
- [12 · Асинхронные типы](../../modules/12-async-types/overview.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)
- [Проверенная конфигурация](../validated-config/overview.ru.md)
