---
title: "Typed API client: expert"
lang: en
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

# Typed API client: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## Endpoint registry and retry

When scaling, paths and schemas are described in one object, and the `call` function takes an endpoint name and the typed arguments of its path. For idempotent requests a bounded retry on 5xx statuses is added (the server answers 503 twice, then succeeds):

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

The argument types are inferred from the path: a wrong argument or endpoint name does not compile:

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

## Reference

| Topic | Solution | Verified |
|---|---|---|
| Response type | `z.output<S>` | yes |
| Status check | `res.ok` and an error class | yes |
| Response shape | `safeParse` and `ValidationError` | yes |
| Timeout | `AbortSignal.timeout` | yes |
| Endpoint registry | an object with `path` and `response` | yes |
| Retry | idempotent requests only, a bounded number of attempts | yes (the simple variant) |
| Delay between retries, `Retry-After`, jitter | not implemented | not run |
| Generation from OpenAPI | a separate tool | not run |

> ⚠️ Check: retry strategies with a delay (exponential backoff, `Retry-After`), cancellation by the user (`AbortController`) and generating a client from OpenAPI — see the documentation; not run here.

## Internals

`fetch` returns a `Response`; `res.json()` reads the body and parses JSON, returning `any`. The schema's `parse` walks the value and either returns a typed result or throws a `ZodError`. The `z.output` type exists only at compile time.

## Gotchas

- **`fetch` does not throw on 4xx/5xx:** verified on `/missing` (the 404 status is checked by hand).
- **The type `Parameters<Endpoints[K]["path"]>` for a path:** with optional or overloaded paths only the last signature is inferred.
- **Retry without idempotency:** re-sending a `POST` can create a duplicate.
- **A timeout is set per request,** not for the whole chain: a common deadline has to be passed separately.
- **The body of `res.json()` can be read only once.**

## Trade-offs and alternatives

- **Your own client or a library (`ky`, `axios`, `ofetch`):** libraries give retries and interceptors, your own client has a minimum of dependencies.
- **Schemas by hand or from OpenAPI:** generation rules out drift but adds a build step.
- **Checking the response or trusting the server:** for your own API with shared types the check can be relaxed; for an external one it cannot.

> ⚠️ Check: the features and API of `ky`, `axios`, `ofetch` and OpenAPI generators — see their documentation; not run.

## Interview questions

<details><summary>1. Why is the cast `res.json() as User` unsafe?</summary>

`json()` returns `any`, and `as` only promises the compiler; a change of format on the server shows up far from its cause.

→ [basics](basics.en.md#the-getjson-function)

</details>

<details><summary>2. How do you get the result type from a schema?</summary>

`z.output<typeof Schema>`; the function parameter is `S extends z.ZodType`.

→ [basics](basics.en.md#the-getjson-function)

</details>

<details><summary>3. Does `fetch` throw on 404?</summary>

No, only on network errors; the status is checked through `res.ok`.

→ [basics](basics.en.md#the-getjson-function)

</details>

<details><summary>4. How do you implement a timeout?</summary>

`signal: AbortSignal.timeout(ms)`; when it expires `fetch` rejects with `TimeoutError`.

→ [advanced level](advanced.en.md#the-production-version)

</details>

<details><summary>5. Why different error classes?</summary>

So that the calling code tells status, wrong shape and timeout apart and makes different decisions (retry, report, abort).

→ [advanced level](advanced.en.md#the-production-version)

</details>

<details><summary>6. What happens if you do not check `res.ok`?</summary>

The error body is parsed with the success schema and gives a confusing wrong-shape message.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>7. What is an endpoint registry for?</summary>

The path and schema are described in one place; calling by name types the arguments and the result.

→ [expert level](expert.en.md#endpoint-registry-and-retry)

</details>

<details><summary>8. Which requests can be retried?</summary>

Idempotent ones (for example `GET`), with a bounded number of attempts; retrying a `POST` can create a duplicate.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>9. What must be added to a simple retry in a real system?</summary>

A growing delay with jitter, honouring `Retry-After` and an overall deadline.

→ [expert level](expert.en.md#reference)

</details>

<details><summary>10. When is a library better than your own client?</summary>

When interceptors, retries and other ready functionality are needed; your own client when dependencies must be minimal.

→ [expert level](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [zod](../../libraries/zod/overview.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)

## Sources

- [MDN: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API)
- [MDN: AbortSignal.timeout()](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
- [Zod: Basic usage](https://zod.dev/basics)
