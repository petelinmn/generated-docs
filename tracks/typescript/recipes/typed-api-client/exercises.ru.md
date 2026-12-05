---
title: "Упражнения: типизированный API-клиент"
lang: ru
track: typescript
kind: recipe
doc: exercises
slug: typed-api-client
part: 2
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: типизированный API-клиент

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 getJson

**Задача:** напишите `getJson` со схемой и проверьте верный и неверный ответ.

**Ожидаемый результат:** для `/users/1` печатается `ANN`, для `/bad` — `ZodError`.

<details><summary>Подсказка</summary>

`schema.parse(await res.json())`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Ошибки и таймаут

**Задача:** добавьте классы ошибок и таймаут.

**Ожидаемый результат:** четыре пути дают `ok`, `http 404`, `shape id`, `other TimeoutError`.

<details><summary>Подсказка</summary>

`res.ok`, `safeParse`, `AbortSignal.timeout`.

</details>

<details><summary>Решение</summary>

```ts
import { z } from "zod";
import { startServer } from "./server.js";

export class HttpError extends Error {
  constructor(readonly status: number, readonly url: string) {
    super(`HTTP ${status} for ${url}`);
    this.name = "HttpError";
  }
}

export class ValidationError extends Error {
  constructor(readonly url: string, readonly issues: z.core.$ZodIssue[]) {
    super(`Unexpected response shape from ${url}`);
    this.name = "ValidationError";
  }
}

export async function getJson<S extends z.ZodType>(
  url: string,
  schema: S,
  options: { timeoutMs?: number } = {},
): Promise<z.output<S>> {
  const res = await fetch(url, {
    headers: { accept: "application/json" },
    signal: AbortSignal.timeout(options.timeoutMs ?? 5000),
  });
  if (!res.ok) throw new HttpError(res.status, url);
  const parsed = schema.safeParse(await res.json());
  if (!parsed.success) throw new ValidationError(url, parsed.error.issues);
  return parsed.data;
}

const User = z.object({ id: z.number(), name: z.string() });
const { baseUrl, server } = await startServer();

for (const path of ["/users/1", "/missing", "/bad", "/slow"]) {
  try {
    const u = await getJson(`${baseUrl}${path}`, User, { timeoutMs: 100 });
    console.log(path, "ok", u.name);
  } catch (e) {
    if (e instanceof HttpError) console.log(path, "http", e.status);
    else if (e instanceof ValidationError) console.log(path, "shape", e.issues[0]?.path.join("."));
    else console.log(path, "other", (e as Error).name);
  }
}
server.close();
```

```text
/users/1 ok Ann
/missing http 404
/bad shape id
/slow other TimeoutError
```

</details>

## 3. 🔴 Реестр и повтор

**Задача:** опишите эндпоинты объектом и вызывайте их по имени с повтором на 5xx.

**Ожидаемый результат:** `getFlaky` успешен с третьей попытки.

<details><summary>Подсказка</summary>

`Parameters<Endpoints[K]["path"]>`.

</details>

<details><summary>Решение</summary>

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

</details>
