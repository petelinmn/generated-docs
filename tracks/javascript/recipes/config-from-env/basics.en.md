---
title: "Configuration from the environment: minimal"
lang: en
track: javascript
kind: recipe
doc: basics
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Configuration from the environment: minimal

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A minimal working solution. The examples were run on Node.js 24.15.

## Environment variables are strings

```js
// every value in process.env is a string or undefined
const raw = { PORT: "8080", DEBUG: "false" };
console.log(typeof raw.PORT, raw.PORT + 1);
console.log(Boolean(raw.DEBUG), raw.DEBUG === "true");

const port = Number(raw.PORT ?? 3000);
const debug = raw.DEBUG === "true";
console.log({ port, debug });
console.log(Number("abc"), Number(""));
```

```text
string 80801
true false
{ port: 8080, debug: false }
NaN 0
```

`process.env.PORT` is the string `"8080"`; `"8080" + 1` gives `"80801"`. The flag `"false"` is a non-empty string, so `Boolean("false")` is `true`. Convert types explicitly: `Number(...)`, the comparison `=== "true"`.

## Defaults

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

The function `loadConfig(env = process.env)` takes the environment as a parameter and returns a settings object. For defaults use `??` (it substitutes a value only for `undefined`/`null`), not `||`.

```js
// typical traps: the strings "0" and "false" are truthy, the number 0 is not
const env = { RETRIES: "0", FEATURE: "false" };
console.log(env.RETRIES || 5);                // "0": a non-empty string, nothing is replaced (and it is still a string)
console.log(Number(env.RETRIES) || 5);        // the number 0 is falsy: the value 0 is lost
console.log(Number(env.RETRIES ?? 5));        // 0: correct, the default applies only to a missing value
console.log(env.FEATURE ? "on" : "off");      // "false" is truthy
```

```text
0
5
0
on
```

The weak spot of this solution is that `PORT=oops` becomes `NaN` without a single error. A schema check at the next level fixes that.

## Related materials

- [Advanced theory](advanced.en.md)
- [Zod](../../libraries/zod/overview.en.md)
- Analogues: [Python: configuration management](../../../python/recipes/config-management/overview.en.md)

## Sources

- [Node.js: process.env](https://nodejs.org/api/process.html#processenv)
- [The Twelve-Factor App: Config](https://12factor.net/config)
