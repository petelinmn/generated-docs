---
title: "Exercises: errors and validation"
lang: en
track: typescript
kind: module
doc: exercises
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Exercises: errors and validation

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Normalizing an error

**Task:** write `toError(e: unknown): Error` and use it in `catch` for a thrown string.

**Expected result:** `plain string`.

<details><summary>Hint</summary>

`instanceof Error`, otherwise a new error.

</details>

<details><summary>Solution</summary>

```ts
function toError(e: unknown): Error {
  return e instanceof Error ? e : new Error(String(e));
}
try {
  throw "plain string";
} catch (e) {
  console.log(toError(e).message);
}
```

```text
plain string
```

</details>

## 2. 🟡 Result

**Task:** implement `parsePort(s): Result<number, string>` and handle `"8080"` and `"x"`.

**Expected result:** `port 8080` and `error bad port: x`.

<details><summary>Hint</summary>

the `ok` discriminant.

</details>

<details><summary>Solution</summary>

```ts
type Result<T, E> = { ok: true; value: T } | { ok: false; error: E };

function parsePort(s: string): Result<number, string> {
  const n = Number(s);
  return Number.isInteger(n) && n > 0 && n < 65536 ? { ok: true, value: n } : { ok: false, error: `bad port: ${s}` };
}

for (const s of ["8080", "x"]) {
  const r = parsePort(s);
  console.log(r.ok ? `port ${r.value}` : `error ${r.error}`);
}
```

```text
port 8080
error bad port: x
```

</details>

## 3. 🔴 A guard and a schema

**Task:** check `{ id: 1, name: "Ann" }` with a type guard and a Zod schema and make sure both accept the data.

**Expected result:** `true true`.

<details><summary>Hint</summary>

`z.object(...).safeParse(...).success`.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

interface User { id: number; name: string }
function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}
const User = z.object({ id: z.number(), name: z.string() });

const data: unknown = { id: 1, name: "Ann" };
console.log(isUser(data), User.safeParse(data).success);
```

```text
true true
```

</details>
