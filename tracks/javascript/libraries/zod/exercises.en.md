---
title: "Exercises: Zod"
lang: en
track: javascript
kind: library
doc: exercises
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: Zod

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A signup form

**Task:** describe a schema `{ email, age }`: email is a valid address, age is an integer from 18. Check valid and invalid input and print the issue codes.

**Expected result:** the valid object and `['invalid_format', 'too_small']`.

<details><summary>Hint</summary>

`z.email()`, `z.number().int().min(18)`, `safeParse`.

</details>

<details><summary>Solution</summary>

```js
import { z } from "zod";

const Signup = z.object({ email: z.email(), age: z.number().int().min(18) });

console.log(Signup.parse({ email: "a@b.co", age: 20 }));
const r = Signup.safeParse({ email: "bad", age: 10 });
console.log(r.error.issues.map((i) => i.code));
```

```text
{ email: 'a@b.co', age: 20 }
[ 'invalid_format', 'too_small' ]
```

</details>

## 2. 🟡 Environment variables

**Task:** turn the object of strings `{ PORT: "8080", DEBUG: "true", MODE: "dev" }` into `{ port: number, debug: boolean, mode }`; `MODE` is `dev` or `prod`, `dev` by default.

**Expected result:** `{ port: 8080, debug: true, mode: 'dev' }`.

<details><summary>Hint</summary>

`z.coerce.number()`, `z.stringbool()`, `z.enum(...).default(...)`, `transform`.

</details>

<details><summary>Solution</summary>

```js
import { z } from "zod";

const Env = z
  .object({
    PORT: z.coerce.number().int().min(1).max(65535),
    DEBUG: z.stringbool().default(false),
    MODE: z.enum(["dev", "prod"]).default("dev"),
  })
  .transform((e) => ({ port: e.PORT, debug: e.DEBUG, mode: e.MODE }));

console.log(Env.parse({ PORT: "8080", DEBUG: "true" }));
```

```text
{ port: 8080, debug: true, mode: 'dev' }
```

</details>

## 3. 🔴 Events

**Task:** describe the events `click { x, y }` and `key { code }` with `discriminatedUnion` and check a `handle` function that returns a string for each type; an unknown type must give `invalid_union`.

**Expected result:** `click at 1,2`, `key Enter`, `invalid_union`.

<details><summary>Hint</summary>

the tag field is `type`; `switch` on `e.type`.

</details>

<details><summary>Solution</summary>

```js
import { z } from "zod";

const Event = z.discriminatedUnion("type", [
  z.object({ type: z.literal("click"), x: z.number(), y: z.number() }),
  z.object({ type: z.literal("key"), code: z.string() }),
]);

function handle(raw) {
  const e = Event.parse(raw);
  switch (e.type) {
    case "click": return `click at ${e.x},${e.y}`;
    case "key": return `key ${e.code}`;
  }
}

console.log(handle({ type: "click", x: 1, y: 2 }));
console.log(handle({ type: "key", code: "Enter" }));
console.log(Event.safeParse({ type: "scroll" }).error.issues[0].code);
```

```text
click at 1,2
key Enter
invalid_union
```

</details>
