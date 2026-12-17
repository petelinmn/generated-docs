---
title: "Recipe: configuration from the environment"
lang: en
track: javascript
kind: recipe
doc: overview
slug: config-from-env
part: 2
levels: [1, 2, 3, 4, 5]
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-17
---

# Recipe: configuration from the environment

🌐 [Русский](overview.ru.md) · **English**

> Recipe: reliably read the settings of a Node.js application from environment variables — with types, defaults, a check at startup and no secret leaks.

## In short

Settings (a port, a database address, keys) come from the environment and are strings by definition. The recipe goes from three lines with `process.env` to a check by a [zod](../../libraries/zod/overview.en.md) schema: the application either starts with a correct configuration or immediately says what is wrong.

## Key ideas

- Environment variables are strings: convert numbers and flags explicitly.
- `??` for defaults, not `||`.
- A check at startup with a list of all errors (fail fast).
- The `.env` file is for development only; already set variables win.
- A `loadConfig(env)` function takes the environment as a parameter — easy to test.
- Secrets do not get into the log or the repository.

## Minimal example

```js
function loadConfig(env = process.env) {
  return {
    port: Number(env.PORT ?? 3000),
    debug: (env.DEBUG ?? "false") === "true",
    dbUrl: env.DATABASE_URL ?? "sqlite:./dev.db",
  };
}

console.log(loadConfig({}));
console.log(loadConfig({ PORT: "8080", DEBUG: "true" }));
console.log(loadConfig({ PORT: "oops" }));      // NaN slips through silently
```

```text
{ port: 3000, debug: false, dbUrl: 'sqlite:./dev.db' }
{ port: 8080, debug: true, dbUrl: 'sqlite:./dev.db' }
{ port: NaN, debug: false, dbUrl: 'sqlite:./dev.db' }
```

## When to use

| Situation | Solution |
|---|---|
| A small script | three lines with `process.env` and `??` |
| A service with several mandatory settings | a zod schema and fail fast |
| Many environments and sources | layered configuration (defaults → file → environment) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal solution: reading `process.env`, defaults, type conversion |
| [2. Advanced theory](advanced.en.md) | production-ready: a zod schema, failing fast, `.env` files, secrets, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript recipes/config-from-env level 6` |

## Related materials

- [Zod](../../libraries/zod/overview.en.md)
- [Pino](../../libraries/pino/overview.en.md)
- [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)
- Analogues: [Python: configuration management](../../../python/recipes/config-management/overview.en.md)
