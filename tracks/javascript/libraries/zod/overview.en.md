---
title: "Zod"
lang: en
track: javascript
kind: library
doc: overview
slug: zod
part: 2
levels: [1, 2, 3, 4, 5]
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-17
---

# Zod

🌐 [Русский](overview.ru.md) · **English**

> Zod is a library for describing and checking data at runtime: one schema gives both validation and a TypeScript type.

## In short

Data from the network, a file or a form arrives "as is", and TypeScript types disappear after compilation. Zod describes the shape of data with a schema, checks the value at run time and returns an already validated result. It works in plain JavaScript too.

## Key ideas

- A schema is a value: `z.object({ ... })`, and the type `z.infer` is derived from it.
- `parse` throws `ZodError`, `safeParse` returns a result with `success`.
- Objects strip extra keys by default.
- `optional`, `nullable`, `default` differ: they are three different cases.
- `transform`, `refine`, `pipe` add transformations and rules.
- Validate at the system boundary, not inside.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| Checking a request body, a settings file, an external API response | zod |
| Data is already typed and comes from your own code | plain TypeScript types |
| Describing a format for other languages | JSON Schema (zod can generate it) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | schemas, `parse` and `safeParse`, objects, optional fields, defaults |
| [2. Advanced theory](advanced.en.md) | transforms, refinements, unions, coercion, errors and their formatting, async checks |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript zod level 6` |

## Related materials

- [12 · Promises and async/await](../../modules/12-promises-and-async-await/overview.en.md)
- [14 · Errors and debugging](../../modules/14-errors-and-debugging/overview.en.md)
- Analogues: [Python: Pydantic](../../../python/libraries/pydantic/overview.en.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)
- Recipe: [configuration from the environment](../../recipes/config-from-env/overview.en.md)
- Security: [20 · Security](../../modules/20-security/overview.en.md)
- [TypeScript: Zod](../../../typescript/libraries/zod/overview.en.md)
