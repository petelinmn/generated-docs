---
title: "Validated configuration: advanced"
lang: en
track: typescript
kind: recipe
doc: advanced
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Validated configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## The production version

What is added to the minimal variant: one message with all problems, an immutable result, masking of secrets. The function takes the environment object as a parameter, so it is easy to check in tests (see [module 14](../../modules/14-testing-vitest/overview.en.md)):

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

## A pitfall: the empty string

A variable with an empty value (`PORT=`) arrives as `""`, not as "unset". `z.coerce.number()` turns `""` into `0`, and the default is not applied:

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

So either add a check (`.min(1)`) or remove empty values from the environment beforehand.

## Common mistakes

- **Reading `process.env` directly all over the code:** no types and no single check.
- **`z.coerce.boolean()` for flags:** any non-empty string, including `"false"`, gives `true`; for flags write an explicit conversion.
- **Logging the whole configuration:** secrets end up in the logs.
- **Loading `.env` in production instead of real variables:** a file with secrets in an image is a risk.

> ⚠️ Check: the behaviour of `z.coerce.boolean()` and the handling of `"false"` — see the zod 4 documentation; not run in this recipe.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [14 · Testing: vitest](../../modules/14-testing-vitest/overview.en.md)

## Sources

- [Zod: Error handling](https://zod.dev/error-formatting)
- [Zod: Coercion](https://zod.dev/api?id=coercion)
- [The Twelve-Factor App: Config](https://12factor.net/config)
