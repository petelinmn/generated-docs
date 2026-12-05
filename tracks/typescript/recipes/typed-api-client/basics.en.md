---
title: "Typed API client: basics"
lang: en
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

# Typed API client: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The code was run on zod 4.6.7, TypeScript 7.0.2 (`strict`) and Node.js 24.15; `fetch` is built into Node.js. The server from `server.ts` listens on `127.0.0.1` on a free port.

## The getJson function

A schema describes the response, `getJson` parses it and returns a value with an exact type. For a correct response the fields such as `user.name` are available; a wrong shape gives a `ZodError`:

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

Note: `fetch` does not throw on status 404 or 500 — you have to check `res.ok` yourself (next level).

## The test bench

All examples run against a local server so that they do not depend on the network and repeat identically:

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

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [zod](../../libraries/zod/overview.en.md)
- [12 · Async types](../../modules/12-async-types/overview.en.md)

## Sources

- [MDN: Using the Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [Node.js: fetch](https://nodejs.org/api/globals.html#fetch)
- [Zod: Basic usage](https://zod.dev/basics)
