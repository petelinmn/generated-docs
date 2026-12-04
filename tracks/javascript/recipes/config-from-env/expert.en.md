---
title: "Configuration from the environment: scale and edge cases"
lang: en
track: javascript
kind: recipe
doc: expert
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Configuration from the environment: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and the [advanced solution](advanced.en.md). The examples were run on Node.js 24.15.

## Configuration layers

```js
const defaults = { port: 3000, logLevel: "info", features: { beta: false } };
const fromFile = { port: 4000, features: { beta: true } };
const fromEnv = { logLevel: "debug" };

const merge = (a, b) =>
  Object.fromEntries(
    Object.entries({ ...a, ...b }).map(([k, v]) => [k, v && typeof v === "object" && a[k] ? merge(a[k], v) : v]),
  );

console.log([defaults, fromFile, fromEnv].reduce(merge));
```

```text
{ port: 4000, logLevel: 'debug', features: { beta: true } }
```

The typical order (from weak to strong): defaults in code → a settings file (JSON) → environment variables → command-line arguments. Each layer overrides the previous; the merge is deep for nested objects, but arrays are usually replaced wholesale. After the merge — one schema check.

## Reference

| Way | What it gives | Notes |
|---|---|---|
| `process.env` | the process's environment variables | strings only |
| `node --env-file=.env` | loading a file before launch | does not overwrite existing variables |
| `--env-file-if-exists` | the same, without an error when the file is missing | for optional files |
| `process.loadEnvFile(path)` | loading from code | throws `ENOENT` for a missing file |
| `util.parseEnv(text)` | parses `.env` text into an object | changes nothing in `process.env` |
| a JSON file + `JSON.parse` | structured settings | do not store secrets |

## Internals

`process.env` is a special object: assigning any value converts it to a string (`process.env.A = 1` stores `"1"`), and `undefined` becomes the string `"undefined"`. Environment variables are inherited by child processes and visible locally (for example in the process list or `/proc/<pid>/environ`) — this matters for secrets.

## Gotchas

- **Assigning to `process.env` converts to a string**: `process.env.X = undefined` gives the string `"undefined"` — remove through `delete process.env.X`:

```js
process.env.A = 1;
process.env.B = undefined;
console.log(typeof process.env.A, process.env.A, JSON.stringify(process.env.B));
delete process.env.B;
console.log(process.env.B);
```

```text
string 1 "undefined"
undefined
```
- **`||` instead of `??`** replaces values you need (an empty string, `0`).
- **`Boolean("false")` is `true`**: compare with the string or use `z.stringbool()`.
- **An empty variable (`PORT=`)** is `""`, not `undefined`: the `z.coerce.number()` schema turns it into `0`, so bound it with a minimum.
- **Freezing is shallow**: `Object.freeze` does not freeze nested objects.
- **Reading `process.env` all over the code** spreads the dependency on the environment — read once at startup and pass the object.
- **Quotes and comments in `.env`** are parsed by Node.js's rules; different libraries (`dotenv` and others) behave slightly differently.
- **Secrets in command-line arguments** are visible in the process list.

## Trade-offs and alternatives

- **dotenv**, **envalid**, **convict** — popular libraries; the built-in `--env-file` and zod cover most tasks without dependencies.
- **Secret stores** (Vault, cloud secret managers, Kubernetes Secrets) — for production instead of files.
- **Configuration files** (JSON/YAML) — for structured settings, not for secrets.

## Interview questions

<details><summary>1. Why are `process.env` values always strings?</summary>

A process environment is text: `process.env.PORT` is `"8080"`, not a number; you must convert and validate values yourself.

→ [basics](basics.en.md#environment-variables-are-strings)

</details>

<details><summary>2. Why is `||` dangerous when reading configuration?</summary>

After conversion `Number("0")` is `0` — a falsy value, and `||` replaces it with the default. Apply the default with `??` before converting the type.

→ [basics](basics.en.md#defaults)

</details>

<details><summary>3. What does "fail fast" mean for configuration?</summary>

Check the whole environment at startup and exit with a clear list of errors rather than failing later in a random place.

→ [advanced](advanced.en.md#a-zod-schema)

</details>

<details><summary>4. Which source wins: an environment variable or the `.env` file?</summary>

An already set environment variable: `--env-file` and `process.loadEnvFile` do not overwrite existing values.

→ [advanced](advanced.en.md#env-files)

</details>

<details><summary>5. How do you load `.env` without libraries?</summary>

The flag `node --env-file=.env` or `process.loadEnvFile(".env")`; the content can be parsed with `util.parseEnv`.

→ [advanced](advanced.en.md#env-files)

</details>

<details><summary>6. Why must `.env` not be committed?</summary>

It holds secrets: the file goes into `.gitignore`, and the repository holds `.env.example` without values.

→ [advanced](advanced.en.md#env-files)

</details>

<details><summary>7. How do you test configuration?</summary>

A `loadConfig(env)` function takes the environment object as a parameter — tests pass their own values and do not touch `process.env`.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>8. How do you avoid printing a secret to the log?</summary>

Mask values before logging and do not log the whole configuration object.

→ [advanced](advanced.en.md#secrets)

</details>

<details><summary>9. Why `Object.freeze` for configuration?</summary>

So an accidental change in code does not alter settings on the fly; freezing is shallow — nested objects are frozen separately.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why is layered configuration better than a single source?</summary>

Defaults, a file and the environment are merged in a clear priority order: the environment overrides the file, the file overrides the defaults.

→ [expert](expert.en.md#configuration-layers)

</details>


## Related materials

- [Advanced solution](advanced.en.md)
- [Zod](../../libraries/zod/overview.en.md)
- Analogues: [Python: configuration management](../../../python/recipes/config-management/overview.en.md)

## Sources

- [The Twelve-Factor App: Config](https://12factor.net/config)
- [Node.js: process.env](https://nodejs.org/api/process.html#processenv)
- [Node.js: Command-line options](https://nodejs.org/api/cli.html#--env-fileconfig)
