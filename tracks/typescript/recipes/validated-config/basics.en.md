---
title: "Validated configuration: basics"
lang: en
track: typescript
kind: recipe
doc: basics
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Validated configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The code was run on zod 4.6.7, TypeScript 7.0.2 (`strict`) and Node.js 24.15.

## Schema, type and parsing

The schema describes the variables, `z.infer` gives the type, `parse` checks and returns an object. `PORT` arrives as a string — `z.coerce.number()` converts it; `DATABASE_URL` is required and must be a URL:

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

## Errors

A bad value gives a `ZodError` with a list of problems: the field path and a message. Note that the missing `DATABASE_URL` is named too:

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  DATABASE_URL: z.url(),
});

try {
  Env.parse({ PORT: "99999" });
} catch (e) {
  if (e instanceof z.ZodError) {
    for (const i of e.issues) console.log(i.path.join("."), "-", i.message);
  }
}
```

```text
PORT - Too big: expected number to be <=65535
DATABASE_URL - Invalid input: expected string, received undefined
```

## Loading from a .env file

Node.js can read `.env` itself, with the `--env-file` flag; the values end up in `process.env`. The `.env` file is not added to the repository (see `.gitignore`).

`.env`:

```text
PORT=4000
DATABASE_URL=postgres://db.example/app
```

`app.ts`:

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number(),
  DATABASE_URL: z.url(),
});

console.log(Env.parse(process.env));
```

```console
$ node --env-file=.env app.ts
{ PORT: 4000, DATABASE_URL: 'postgres://db.example/app' }
```

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [zod](../../libraries/zod/overview.en.md)

## Sources

- [Zod: Basic usage](https://zod.dev/basics)
- [Node.js: --env-file](https://nodejs.org/api/cli.html#--env-fileconfig)
- [Zod: Coercion](https://zod.dev/api?id=coercion)
