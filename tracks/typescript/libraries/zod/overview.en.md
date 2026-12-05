---
title: "Zod"
lang: en
track: typescript
kind: library
doc: overview
slug: zod
part: 2
levels: [1, 2, 3, 4]
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod

🌐 [Русский](overview.ru.md) · **English**

> Zod is a library for describing and checking data at run time; in TypeScript one schema gives both validation and a type.

## In short

TypeScript types are erased at compile time, while data from the network, a file or `JSON.parse` arrives "as is". Zod describes the shape of data with a schema, checks the value at run time and returns it with an exact type. The schema stays the single source of truth: the type is derived from it with `z.infer` instead of being written a second time by hand. This material is about TypeScript; for the runtime, transforms and errors see [Zod in the JavaScript track](../../../javascript/libraries/zod/overview.en.md).

## Key ideas

- `type User = z.infer<typeof User>` — the type is derived from the schema.
- `safeParse` returns a union that narrows on `success`.
- `z.input` and `z.output` differ with `transform`, `default`, `coerce`.
- `discriminatedUnion` + `never` give an exhaustive check.
- `satisfies z.ZodType<T>` ties a schema to an existing type.
- `brand` creates nominal types at no run-time cost.
- Validate at the system boundary: everything that comes from outside has type `unknown`.

## Minimal example

```ts
import { z } from "zod";
const User = z.object({
  name: z.string().min(1),
  age: z.number().int().min(0),
  email: z.email(),
});

type User = z.infer<typeof User>;

const ok: User = User.parse({ name: "Ann", age: 30, email: "ann@example.com" });
console.log(ok);

const raw: unknown = JSON.parse('{"name":"","age":-1,"email":"nope"}');
const r = User.safeParse(raw);
if (!r.success) {
  console.log(r.error.issues.map((i) => `${i.path.join(".")}: ${i.code}`));
}
```

```text
{ name: 'Ann', age: 30, email: 'ann@example.com' }
[ 'name: too_small', 'age: too_small', 'email: invalid_format' ]
```

## When to use and when not

| Task | Choice |
|---|---|
| A request body, an external API response, a settings file, `process.env` | zod: the schema validates and yields the type |
| Data is created and passed only inside your typed code | plain types |
| You need JSON Schema for other languages | zod has `z.toJSONSchema` |
| Bundle size in the browser is critical | consider Valibot |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | schema and type, the `safeParse` result, optional fields, objects |
| [2. Advanced theory](advanced.en.md) | input and output, discriminated unions, recursion, `satisfies`, `brand`, errors |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript zod level 5` |
| 6. Tests | not created yet — `/learn typescript zod level 6` |

## Related materials

- The same tool without types: [Zod in the JavaScript track](../../../javascript/libraries/zod/overview.en.md)
- [13 · Errors and data validation](../../modules/13-errors-and-validation/overview.en.md)
- [06 · Generics](../../modules/06-generics/overview.en.md)
- Analogues: [Python: Pydantic](../../../python/libraries/pydantic/overview.en.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)
- Next steps: Validated config, Typed API client
- [13 · Errors and data validation](../../modules/13-errors-and-validation/overview.en.md)
- [Validated configuration](../../recipes/validated-config/overview.en.md) — environment variables and a schema
