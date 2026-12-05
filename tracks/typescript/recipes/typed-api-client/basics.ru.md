---
title: "Типизированный API-клиент: базовая теория"
lang: ru
track: typescript
kind: recipe
doc: basics
slug: typed-api-client
part: 2
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типизированный API-клиент: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код запущен на zod 4.6.7, TypeScript 7.0.2 (`strict`) и Node.js 24.15; `fetch` встроен в Node.js. Сервер из `server.ts` слушает `127.0.0.1` на свободном порту.

## Функция getJson

Схема описывает ответ, `getJson` разбирает его и возвращает значение с точным типом. Для верного ответа доступны поля `user.name`; неверная форма даёт `ZodError`:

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

Обратите внимание: `fetch` не бросает исключение при статусе 404 или 500 — проверять `res.ok` нужно самому (следующий уровень).

## Стенд

Все примеры выполняются против локального сервера, чтобы не зависеть от сети и повторяться одинаково:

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

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [zod](../../libraries/zod/overview.ru.md)
- [12 · Асинхронные типы](../../modules/12-async-types/overview.ru.md)

## Источники

- [MDN: Using the Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [Node.js: fetch](https://nodejs.org/api/globals.html#fetch)
- [Zod: Basic usage](https://zod.dev/basics)
