---
title: "Typed API client: advanced"
lang: en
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

# Typed API client: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## The production version

Added: error classes for the status and the response shape, an `accept` header, a timeout through `AbortSignal.timeout`. The calling code tells the cases apart with `instanceof`:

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

The last line shows the timeout: the server answers slower than 100 ms, and `fetch` is aborted with a `TimeoutError`.

## Common mistakes

- **Not checking `res.ok`:** an error body is parsed with the success schema and gives a confusing `ValidationError`.
- **A cast instead of a schema:** `as User` hides a change of the format on the server side.
- **No timeout:** a request without a limit can hang indefinitely.
- **One error type for everything:** the calling code cannot decide what to retry.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)

## Sources

- [MDN: AbortSignal.timeout()](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
- [MDN: Response.ok](https://developer.mozilla.org/en-US/docs/Web/API/Response/ok)
- [Zod: Error handling](https://zod.dev/error-formatting)
