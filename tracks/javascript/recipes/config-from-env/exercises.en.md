---
title: "Exercises: Configuration from the environment"
lang: en
track: javascript
kind: recipe
doc: exercises
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Exercises: Configuration from the environment

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A safe port

**Task:** write `readPort(env)`: `3000` by default; if the value is not an integer from 1 to 65535, throw the error `invalid PORT`. Check `{}`, `{ PORT: "8080" }`, `{ PORT: "oops" }`.

**Expected result:** `3000`, `8080`, `invalid PORT`.

<details><summary>Hint</summary>

`Number`, `Number.isInteger`, `??`.

</details>

<details><summary>Solution</summary>

```js
function readPort(env) {
  const n = Number(env.PORT ?? 3000);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new Error("invalid PORT");
  return n;
}

console.log(readPort({}), readPort({ PORT: "8080" }));
try {
  readPort({ PORT: "oops" });
} catch (e) {
  console.log(e.message);
}
```

```text
3000 8080
invalid PORT
```

</details>

## 2. 🟡 A configuration with a schema

**Task:** describe a zod schema for `{ HOST (default localhost), PORT (a number), DEBUG (stringbool), TOKEN (≥8 characters) }` and show a successful parse and the list of errors for `{ PORT: "x", TOKEN: "abc" }`.

**Expected result:** `{ host: 'localhost', port: 80, debug: true, token: 'abcdefgh' }` and two error messages.

<details><summary>Hint</summary>

`z.coerce.number()`, `z.stringbool()`, `safeParse`, `error.issues`.

</details>

<details><summary>Solution</summary>

```js
import { z } from "zod";

const Env = z.object({
  HOST: z.string().default("localhost"),
  PORT: z.coerce.number().int(),
  DEBUG: z.stringbool().default(false),
  TOKEN: z.string().min(8),
});

const ok = Env.parse({ PORT: "80", DEBUG: "true", TOKEN: "abcdefgh" });
console.log({ host: ok.HOST, port: ok.PORT, debug: ok.DEBUG, token: ok.TOKEN });

const bad = Env.safeParse({ PORT: "x", TOKEN: "abc" });
console.log(bad.error.issues.map((i) => `${i.path[0]}: ${i.code}`));
```

```text
{ host: 'localhost', port: 80, debug: true, token: 'abcdefgh' }
[ 'PORT: invalid_type', 'TOKEN: too_small' ]
```

</details>

## 3. 🔴 Layers and masking

**Task:** merge the defaults `{ port: 3000, db: { host: "localhost", password: "" } }`, a "file" `{ db: { host: "db.internal" } }` and the environment `{ db: { password: "s3cret-pass" } }`; print the result with the password masked and make sure the original object is unchanged.

**Expected result:** `{ port: 3000, db: { host: 'db.internal', password: 's3***ss' } }` and `true`.

<details><summary>Hint</summary>

a deep merge without mutation and a `mask` function.

</details>

<details><summary>Solution</summary>

```js
const isObj = (v) => v && typeof v === "object" && !Array.isArray(v);
const merge = (a, b) => {
  const out = { ...a };
  for (const [k, v] of Object.entries(b)) out[k] = isObj(v) && isObj(a[k]) ? merge(a[k], v) : v;
  return out;
};

const defaults = { port: 3000, db: { host: "localhost", password: "" } };
const cfg = [{ db: { host: "db.internal" } }, { db: { password: "s3cret-pass" } }].reduce(merge, defaults);

const mask = (s) => s.slice(0, 2) + "***" + s.slice(-2);
console.log({ ...cfg, db: { ...cfg.db, password: mask(cfg.db.password) } });
console.log(defaults.db.password === "");
```

```text
{ port: 3000, db: { host: 'db.internal', password: 's3***ss' } }
true
```

</details>
