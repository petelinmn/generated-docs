---
title: "Типизированный API-клиент: продвинутая теория"
lang: ru
track: typescript
kind: recipe
doc: advanced
slug: typed-api-client
part: 2
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типизированный API-клиент: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## Версия для продакшена

Добавлены: классы ошибок для статуса и формы ответа, заголовок `accept`, таймаут через `AbortSignal.timeout`. Вызывающий код различает случаи через `instanceof`:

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

Последняя строка показывает таймаут: сервер отвечает медленнее 100 мс, и `fetch` прерывается ошибкой `TimeoutError`.

## Частые ошибки

- **Не проверять `res.ok`:** тело ошибки разбирается схемой успешного ответа и даёт путаное `ValidationError`.
- **Приведение вместо схемы:** `as User` скрывает изменение формата на стороне сервера.
- **Нет таймаута:** запрос без ограничения может висеть неопределённо.
- **Один тип ошибки для всего:** вызывающий код не может решить, что повторять.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)

## Источники

- [MDN: AbortSignal.timeout()](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
- [MDN: Response.ok](https://developer.mozilla.org/en-US/docs/Web/API/Response/ok)
- [Zod: Error handling](https://zod.dev/error-formatting)
