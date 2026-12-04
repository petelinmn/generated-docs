---
title: "Configuration from the environment: production-ready"
lang: en
track: javascript
kind: recipe
doc: advanced
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Configuration from the environment: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A production-ready solution. Builds on the [minimal one](basics.en.md). The examples were run on Node.js 24.15, zod 4.6.7.

## A zod schema

```js
import { z } from "zod";

const Env = z.object({
  NODE_ENV: z.enum(["development", "test", "production"]).default("development"),
  PORT: z.coerce.number().int().min(1).max(65535).default(3000),
  DEBUG: z.stringbool().default(false),
  DATABASE_URL: z.url(),
  API_KEY: z.string().min(8),
});

export function loadConfig(env = process.env) {
  const r = Env.safeParse(env);
  if (!r.success) {
    const lines = r.error.issues.map((i) => `  ${i.path.join(".")}: ${i.message}`);
    throw new Error("Invalid configuration:\n" + lines.join("\n"));
  }
  const e = r.data;
  return Object.freeze({ env: e.NODE_ENV, port: e.PORT, debug: e.DEBUG, dbUrl: e.DATABASE_URL, apiKey: e.API_KEY });
}

console.log(loadConfig({ DATABASE_URL: "postgres://localhost/app", API_KEY: "s3cret-key", PORT: "8080", DEBUG: "yes" }));
try {
  loadConfig({ PORT: "99999", API_KEY: "short" });
} catch (e) {
  console.log(e.message);
}
```

```text
{
  env: 'development',
  port: 8080,
  debug: true,
  dbUrl: 'postgres://localhost/app',
  apiKey: 's3cret-key'
}
Invalid configuration:
  PORT: Too big: expected number to be <=65535
  DATABASE_URL: Invalid input: expected string, received undefined
  API_KEY: Too small: expected string to have >=8 characters
```

The schema describes each setting: a type, a range, a default. `z.coerce.number()` converts a string to a number, `z.stringbool()` understands `true/false/yes/no/1/0`. On an error the application reports **all** problems at once and does not start. The result is frozen (`Object.freeze`) and passed into the app as a single object.

## Env files

```console
$ node --env-file=.env app.mjs
8080 from-the-file
```

Since Node.js 20.6 a `.env` file is read with the `--env-file` flag; `--env-file-if-exists` does not fail if the file is missing. `process.loadEnvFile` does the same loading, and `util.parseEnv` only parses text:

```js
import { parseEnv } from "node:util";
import { readFileSync, writeFileSync } from "node:fs";

writeFileSync(".env", "PORT=8080\nNAME=\"quoted value\"\n# comment\nEMPTY=\n");
console.log(parseEnv(readFileSync(".env", "utf8")));

process.env.PORT = "9000";
process.loadEnvFile(".env");              // existing variables are not overwritten
console.log(process.env.PORT, process.env.NAME);

try {
  process.loadEnvFile("missing.env");
} catch (e) {
  console.log(e.code);
}
```

```text
{ EMPTY: '', NAME: 'quoted value', PORT: '8080' }
9000 quoted value
ENOENT
```

Priority: **an already set environment variable wins over the file**:

```console
$ PORT=9000 node --env-file=.env app.mjs
9000
```

The rules: `.env` is for development and is in `.gitignore`; the repository holds `.env.example` with names and no values; in production the runtime (a container, an orchestrator) sets the variables.

## Secrets

```js
const config = { port: 8080, apiKey: "sk-live-1234567890", dbUrl: "postgres://user:pass@localhost/app" };

const mask = (s) => (s.length <= 4 ? "****" : s.slice(0, 2) + "***" + s.slice(-2));
const safe = (c) => ({
  ...c,
  apiKey: mask(c.apiKey),
  dbUrl: c.dbUrl.replace(/\/\/([^:]+):[^@]+@/, "//$1:***@"),
});
console.log(safe(config));
console.log(JSON.stringify(config).includes("sk-live"));
```

```text
{
  port: 8080,
  apiKey: 'sk***90',
  dbUrl: 'postgres://user:***@localhost/app'
}
true
```

Do not log the whole configuration object: mask keys and passwords in connection strings. Secrets must not get into the repository, the image or command-line arguments (they are visible in the process list).

## Tests

The `loadConfig(env)` function takes the environment as a parameter, so tests do not touch `process.env`:

```js
import { test } from "node:test";
import assert from "node:assert/strict";
import { z } from "zod";

const Env = z.object({ PORT: z.coerce.number().int().default(3000), API_KEY: z.string().min(8) });
const loadConfig = (env) => Env.parse(env);

test("defaults apply", () => {
  assert.equal(loadConfig({ API_KEY: "12345678" }).PORT, 3000);
});
test("strings are coerced", () => {
  assert.equal(loadConfig({ PORT: "8080", API_KEY: "12345678" }).PORT, 8080);
});
test("a short key is rejected", () => {
  assert.throws(() => loadConfig({ API_KEY: "short" }));
});
```

Running with the built-in runner:

```console
$ node --test config.test.mjs
✔ defaults apply
✔ strings are coerced
✔ a short key is rejected
ℹ tests 3
ℹ pass 3
ℹ fail 0
```

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [Zod](../../libraries/zod/overview.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)

## Sources

- [Node.js: Command-line options (--env-file)](https://nodejs.org/api/cli.html#--env-fileconfig)
- [Node.js: process.loadEnvFile](https://nodejs.org/api/process.html#processloadenvfilepath)
- [Node.js: util.parseEnv](https://nodejs.org/api/util.html#utilparseenvcontent)
- [Zod: Defining schemas](https://zod.dev/api)
