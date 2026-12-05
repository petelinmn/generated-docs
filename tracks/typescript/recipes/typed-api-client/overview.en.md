---
title: "Typed API client"
lang: en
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

# Typed API client

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a typed HTTP API client — a function that calls `fetch`, validates the response with a zod schema and returns a value with an exact type; network, status and response-shape errors are distinguishable.

## In short

The response of `fetch(...).then(r => r.json())` has type `any`: the cast `as User` checks nothing. The solution is to describe the response with a [zod](../../libraries/zod/overview.en.md) schema and parse the response at the boundary: the result type is inferred from the schema and a shape mismatch is caught at once. The production version adds error classes (status and response shape), a timeout through `AbortSignal.timeout`, and the scalable one a registry of endpoints with typed arguments and a bounded retry for idempotent requests. The recipe builds on [module 13](../../modules/13-errors-and-validation/overview.en.md) and [module 12](../../modules/12-async-types/overview.en.md).

## Key ideas

- `res.json()` returns `any`; a schema turns it into a checked type.
- The result type: `z.output<typeof Schema>`.
- Distinguishable errors: HTTP status, wrong shape, timeout.
- A timeout: `AbortSignal.timeout(ms)`.
- An endpoint registry: the path and schema in one place, called by name.
- Only idempotent requests may be retried, with a bounded number of attempts.
- Tests use a local server on a free port, with no external network.

## Minimal example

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

The helper server (`server.ts`) is a local test bench on a free port:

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

## When to use and when not

| Situation | Approach |
|---|---|
| An external API whose format may change | a schema at the boundary |
| Your own API with a shared schema | shared schemas or code generation (OpenAPI) |
| One request in a script | `fetch` and a simple check |
| A latency-critical chain | timeouts and a bounded number of retries |

- ❌ Do not cast `res.json()` with `as`: the error shows up later and far away.
- ❌ Do not retry unsafe requests without idempotency.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `getJson` with a schema, a local test bench |
| [2. Advanced theory](advanced.en.md) | error classes, timeout, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript typed-api-client level 5` |
| 6. Tests | not created yet — `/learn typescript typed-api-client level 6` |

## Related materials

- [zod](../../libraries/zod/overview.en.md)
- [12 · Async types](../../modules/12-async-types/overview.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)
- [Validated configuration](../validated-config/overview.en.md)
