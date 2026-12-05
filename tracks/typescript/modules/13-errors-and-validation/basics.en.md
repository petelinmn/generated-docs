---
title: "Errors and data validation: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Errors and data validation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15; the Zod example on zod 4.6.7.

## unknown in catch

Any value can be thrown, so the type of the `catch` variable is `unknown`. You cannot access `e.message` directly:

```ts
try {
  JSON.parse("{");
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(4,15): error TS18046: 'e' is of type 'unknown'.
```

An annotation allows only `unknown` and `any`:

```ts
try { throw 1; } catch (e: string) { }
```

```text
snippet.ts(1,28): error TS1196: Catch clause variable type annotation must be 'any' or 'unknown' if specified.
```

A typical solution is a normalizing function:

```ts
function toError(e: unknown): Error {
  if (e instanceof Error) return e;
  return new Error(typeof e === "string" ? e : JSON.stringify(e));
}

try {
  throw "plain string";
} catch (e) {
  console.log(toError(e).message);
}
try {
  throw { code: 7 };
} catch (e) {
  console.log(toError(e).message);
}
```

```text
plain string
{"code":7}
```

## Custom errors

An error class extends `Error`, sets `name` and can carry extra data. The `cause` parameter keeps the original reason:

```ts
class HttpError extends Error {
  constructor(readonly status: number, message: string, options?: ErrorOptions) {
    super(message, options);
    this.name = "HttpError";
  }
}

try {
  try {
    throw new TypeError("socket closed");
  } catch (e) {
    throw new HttpError(502, "upstream failed", { cause: e });
  }
} catch (e) {
  if (e instanceof HttpError) {
    console.log(e.name, e.status, e.message);
    console.log(e.cause instanceof TypeError, (e.cause as Error).message);
  }
}
```

```text
HttpError 502 upstream failed
true socket closed
```

## try / finally

The `finally` block always runs — after a `return` and after an exception:

```ts
function f(): number {
  try { return 1; } finally { console.log("cleanup"); }
}
console.log(f());
```

```text
cleanup
1
```

## Validating data from the outside world

`JSON.parse` returns `any`, and a typo in a field name goes unnoticed. Assign the result to `unknown` and the compiler demands a check:

```ts
const data = JSON.parse('{"name":"Ann"}');       // any: the typo below is not caught
const typed: unknown = JSON.parse('{"name":"Ann"}');
console.log(data.nme);
console.log(typed.name);
```

```text
snippet.ts(4,13): error TS18046: 'typed' is of type 'unknown'.
```

## Type guards

A function with the return type `v is T` narrows the type in an `if` branch:

```ts
interface User { id: number; name: string }

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}

const raw: unknown = JSON.parse('{"id":1,"name":"Ann"}');
if (isUser(raw)) console.log(raw.name.toUpperCase());
```

```text
ANN
```

## A Zod schema

A schema validates data at run time and infers the type; details are in the [Zod material](../../libraries/zod/overview.en.md). The example at the start of the overview shows `safeParse` and `parse`.

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [Zod](../../libraries/zod/overview.en.md)

## Sources

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [MDN: Error](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error)
- [MDN: try...catch](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/try...catch)
