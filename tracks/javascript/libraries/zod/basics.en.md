---
title: "Zod: basics"
lang: en
track: javascript
kind: library
doc: basics
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Node.js 24.15, zod 4.6.7 (ESM: `import { z } from "zod"`).

## Installation

```console
npm install zod
```

## Schemas, parse and safeParse

```js
import { z } from "zod";
const User = z.object({
  name: z.string().min(1),
  age: z.number().int().min(0),
  email: z.email(),
});

console.log(User.parse({ name: "Ann", age: 30, email: "ann@example.com" }));

const bad = User.safeParse({ name: "", age: -1.5, email: "nope" });
console.log(bad.success);
console.log(bad.error.issues.map((i) => `${i.path.join(".")}: ${i.code}`));
```

```text
{ name: 'Ann', age: 30, email: 'ann@example.com' }
false
[ 'name: too_small', 'age: invalid_type', 'email: invalid_format' ]
```

- `parse(value)` returns the validated value or throws `ZodError`.
- `safeParse(value)` does not throw: look at `success`, then `data` or `error`.
- `error.issues` is a list of problems with `path` (the path to the field), `code` and `message`.

## Primitives and formats

```js
import { z } from "zod";
console.log(z.string().safeParse("x").success, z.string().safeParse(1).success);
console.log(z.number().safeParse(NaN).success, z.number().safeParse(Infinity).success);
console.log(z.number().int().safeParse(1.5).success);
console.log(z.uuid().safeParse("00000000-0000-4000-8000-000000000000").success);
console.log(z.url().safeParse("https://example.com/a?b=1").success, z.url().safeParse("not a url").success);
console.log(z.iso.datetime().safeParse("2026-12-04T10:00:00Z").success);
console.log(z.enum(["draft", "published"]).parse("draft"));
console.log(z.literal(42).safeParse(41).success);
```

```text
true false
false false
false
true
true false
true
draft
false
```

`NaN` and `Infinity` do not count as numbers. String formats (`z.email()`, `z.uuid()`, `z.url()`, `z.iso.datetime()`) are top-level functions of `z`.

## Objects

```js
import { z } from "zod";
const Base = z.object({ id: z.number(), name: z.string() });

console.log(Base.parse({ id: 1, name: "a", extra: true }));            // unknown keys are stripped
console.log(Base.strict().safeParse({ id: 1, name: "a", extra: 1 }).success);
console.log(z.looseObject({ id: z.number() }).parse({ id: 1, extra: 1 }));

console.log(Object.keys(Base.partial().shape));
console.log(Object.keys(Base.pick({ id: true }).shape), Object.keys(Base.omit({ id: true }).shape));
console.log(Object.keys(Base.extend({ role: z.string() }).shape));
```

```text
{ id: 1, name: 'a' }
false
{ id: 1, extra: 1 }
[ 'id', 'name' ]
[ 'id' ] [ 'name' ]
[ 'id', 'name', 'role' ]
```

- `z.object` strips unknown keys, `strict()` (or `z.strictObject`) forbids them, `z.looseObject` keeps them.
- `partial`, `pick`, `omit`, `extend` build new schemas from existing ones.

## Optional values and defaults

```js
import { z } from "zod";
const S = z.object({
  a: z.string().optional(),
  b: z.string().nullable(),
  c: z.string().default("dflt"),
  d: z.string().nullish(),
});

console.log(S.parse({ b: null }));
console.log(S.safeParse({}).success);                       // b is required (null allowed, undefined not)
console.log(z.string().default("x").parse(undefined), z.string().default("x").safeParse(null).success);
```

```text
{ b: null, c: 'dflt' }
false
x false
```

`optional` allows `undefined`, `nullable` — `null`, `nullish` — both. `default` triggers only on `undefined`.

## Related materials

- [Advanced theory](advanced.en.md)
- [14 · Errors and debugging](../../modules/14-errors-and-debugging/overview.en.md)
- Analogues: [Python: Pydantic](../../../python/libraries/pydantic/overview.en.md)

## Sources

- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Release notes (Zod 4)](https://zod.dev/v4)
