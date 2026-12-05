---
title: "Exercises: validated configuration"
lang: en
track: typescript
kind: recipe
doc: exercises
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: validated configuration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Port and URL

**Task:** describe a schema with `PORT` (default 3000) and a required `DATABASE_URL`.

**Expected result:** without `PORT` you get 3000, with `PORT="8080"` the number 8080.

<details><summary>Hint</summary>

`z.coerce.number().default(3000)` and `z.url()`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 All errors at once

**Task:** build a message with all problems and secret masking.

**Expected result:** the message names `PORT`, `DATABASE_URL` and `API_KEY`.

<details><summary>Hint</summary>

`safeParse`, `issues`, `Object.freeze`.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

const Env = z.object({
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  DATABASE_URL: z.url(),
  API_KEY: z.string().min(8),
});

export type Config = Readonly<z.infer<typeof Env>>;

export function loadConfig(env: Record<string, string | undefined>): Config {
  const r = Env.safeParse(env);
  if (!r.success) {
    const lines = r.error.issues.map((i) => `  ${i.path.join(".")}: ${i.message}`);
    throw new Error(`Invalid configuration:\n${lines.join("\n")}`);
  }
  return Object.freeze(r.data);
}

// A secret must never reach the logs
export const describe = (c: Config): string => `port=${c.PORT} db=${new URL(c.DATABASE_URL).host} key=***`;

try {
  loadConfig({ PORT: "x", API_KEY: "short" });
} catch (e) {
  console.log((e as Error).message);
}

const cfg = loadConfig({ DATABASE_URL: "postgres://user:pw@db.example/app", API_KEY: "0123456789" });
console.log(describe(cfg));
console.log(Object.isFrozen(cfg));
```

```text
Invalid configuration:
  PORT: Invalid input: expected number, received NaN
  DATABASE_URL: Invalid input: expected string, received undefined
  API_KEY: Too small: expected string to have >=8 characters
port=3000 db=db.example key=***
true
```

</details>

## 3. 🔴 An empty variable

**Task:** catch the `PORT=` case and explain the result.

**Expected result:** `""` becomes 0, the default does not apply.

<details><summary>Hint</summary>

`z.coerce.number()` for an empty string.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

// Environment variables are always strings; an empty value is not "unset"
const Env = z.object({ PORT: z.coerce.number().default(3000) });

console.log(Env.parse({}));
console.log(Env.parse({ PORT: "" }));
```

```text
{ PORT: 3000 }
{ PORT: 0 }
```

</details>
