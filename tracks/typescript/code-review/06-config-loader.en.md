---
title: "06 · Loading configuration"
lang: en
track: typescript
kind: code-review
doc: task
slug: 06-config-loader
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 06 · Loading configuration 🟡

🌐 [Русский](06-config-loader.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service reads settings at start-up. Requirements:

- `read()` asynchronously returns JSON text; `port` is an integer from 1 to 65535, 3000 by default.
- `debug` comes from the `DEBUG` environment variable: it is on only for the value `"true"`.
- A missing file (`ENOENT`) means default settings.
- Any other error (permissions, syntax, a wrong value) stops the start-up.

## Code

`config-loader.ts`:

```typescript
export interface Config {
  port: number
  debug: boolean
}

export async function loadConfig(
  read: () => Promise<string>,
  env: Record<string, string | undefined>,
): Promise<Config> {
  const debug = Boolean(env.DEBUG)
  try {
    return parse(read(), debug)
  } catch (error) {
    return { port: 3000, debug }
  }
}

async function parse(text: Promise<string>, debug: boolean): Promise<Config> {
  const data = JSON.parse(await text)
  return { port: data.port || 3000, debug }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 10 · important · `"false"` turns debugging on**

Any non-empty string is truthy. Environment variables are strings, compare explicitly: `=== 'true'`.

**PR comment:** "`DEBUG=false` turns debugging on"

</details>

<details><summary>Problem 2</summary>

**Line 12 · blocker · `try/catch` does not work without `await`**

A pending promise is returned and control leaves the `try`. Errors come later: the `catch` never runs, and a missing file breaks the start-up. `await` inside the `try`.

**PR comment:** "Blocker: the `catch` is dead, no file means no start"

</details>

<details><summary>Problem 3</summary>

**Line 14 · important · the `catch` is meant for any error**

The intent is to fall back to defaults on anything, permission problems and a corrupted file included. Once `await` is added it shows: the service starts on the wrong port. Fall back for `ENOENT` only and rethrow the rest.

**PR comment:** "Only `ENOENT`, rethrow the rest"

</details>

<details><summary>Problem 4</summary>

**Line 20 · important · the port is not validated**

`data` is `any`: the string `"80"` passes as a number, `0` silently becomes 3000. Treat the data as `unknown` and check type and range.

**PR comment:** "`any` from `JSON.parse`: validate the port"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 8.** The environment is a parameter instead of being read from `process.env` inside: the function can be tested without touching global state.

</details>

<details><summary>Comments that do not count</summary>

`error` is unused in the `catch`; a linter would notice. Configuration is usually validated with a schema.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/config-loader.ts](code/fixed/config-loader.ts), [code/tests/config-loader.test.ts](code/tests/config-loader.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run config-loader
```

</details>

<details><summary>Related materials</summary>

- [Types for asynchronous code](../modules/12-async-types/overview.en.md)
- [Errors and data validation](../modules/13-errors-and-validation/overview.en.md)

</details>

<details><summary>Sources</summary>

- [async function: return await](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/async_function)
- [Boolean coercion](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Boolean#boolean_coercion)

</details>
