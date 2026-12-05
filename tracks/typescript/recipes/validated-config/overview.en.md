---
title: "Validated configuration"
lang: en
track: typescript
kind: recipe
doc: overview
slug: validated-config
part: 2
levels: [1, 2, 3, 4]
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Validated configuration

🌐 [Русский](overview.ru.md) · **English**

> Recipe: read the configuration from environment variables once at start-up, validate it with a zod schema and then work with a typed immutable object; on an error the application fails at once with a clear message.

## In short

Environment variables are untyped strings, and a typo in a name or value shows up deep inside the running application. The solution is to describe the configuration with a [zod](../../libraries/zod/overview.en.md) schema, parse `process.env` at start-up and use only the resulting object. The `Config` type is inferred from the schema, values are converted (`PORT` is a number), defaults are set, and an invalid configuration stops the start with a list of all problems. The recipe builds on [module 13](../../modules/13-errors-and-validation/overview.en.md).

## Key ideas

- One schema is the single source of truth for both validation and the type.
- Parse once at start-up; the rest of the code receives a ready object.
- `z.coerce` converts strings to numbers; `default` sets defaults.
- The error message lists all problems at once.
- Secrets do not reach the logs.
- An empty string is not the same as "unset".
- Node.js reads the `.env` file: `node --env-file=.env`.

## Minimal example

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  NODE_ENV: z.enum(["development", "production", "test"]).default("development"),
  DATABASE_URL: z.url(),
});

export type Config = z.infer<typeof Env>;

export function loadConfig(env: Record<string, string | undefined>): Config {
  return Env.parse(env);
}

console.log(loadConfig({ DATABASE_URL: "postgres://db.example/app" }));
console.log(loadConfig({ DATABASE_URL: "postgres://db.example/app", PORT: "8080", NODE_ENV: "production" }));
```

```text
{
  PORT: 3000,
  NODE_ENV: 'development',
  DATABASE_URL: 'postgres://db.example/app'
}
{
  PORT: 8080,
  NODE_ENV: 'production',
  DATABASE_URL: 'postgres://db.example/app'
}
```

## When to use and when not

| Situation | Approach |
|---|---|
| A service with several variables | a schema and one parse at start-up |
| A script with one parameter | `process.env.X ?? "default"` |
| Secrets | environment variables or a secrets manager; not in the repository |
| Configuration changes on the fly | a separate mechanism, not a one-time read |

- ❌ Do not read `process.env` all over the code: no types, late errors.
- ❌ Do not log the whole configuration: it holds secrets.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | schema, type, parsing, errors, `.env` |
| [2. Advanced theory](advanced.en.md) | the production version, empty variables, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript validated-config level 5` |
| 6. Tests | not created yet — `/learn typescript validated-config level 6` |

## Related materials

- [zod](../../libraries/zod/overview.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)
- [Typed API client](../typed-api-client/overview.en.md) — the next recipe
