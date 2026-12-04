---
title: "Zod: expert"
lang: en
track: javascript
kind: library
doc: expert
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15, zod 4.6.7.

## Reference

| Area | Features |
|---|---|
| Primitives | `z.string()`, `z.number()`, `z.boolean()`, `z.bigint()`, `z.date()`, `z.symbol()`, `z.undefined()`, `z.null()`, `z.any()`, `z.unknown()`, `z.never()` |
| String formats | `z.email()`, `z.uuid()`, `z.url()`, `z.iso.date()`, `z.iso.time()`, `z.iso.datetime()`, `z.ipv4()`, `z.ipv6()`, `z.base64()`, `z.jwt()` |
| String checks | `min`, `max`, `length`, `regex`, `startsWith`, `endsWith`, `includes`, `trim`, `toLowerCase`, `toUpperCase` |
| Number checks | `min`/`gte`, `max`/`lte`, `gt`, `lt`, `int`, `positive`, `negative`, `multipleOf` |
| Collections | `z.array`, `z.tuple`, `z.record`, `z.map`, `z.set`, `z.object`, `z.strictObject`, `z.looseObject` |
| Variants | `z.union`, `z.discriminatedUnion`, `z.intersection`, `z.enum`, `z.literal` |
| Wrappers | `optional`, `nullable`, `nullish`, `default`, `catch`, `readonly`, `brand` |
| Composition | `transform`, `pipe`, `refine`, `superRefine`, `z.preprocess`, `z.lazy` (recursive schemas) |
| Conversion | `z.coerce.string/number/boolean/bigint/date`, `z.stringbool()` |
| Running | `parse`, `safeParse`, `parseAsync`, `safeParseAsync` |
| Errors | `z.flattenError`, `z.treeifyError`, `z.prettifyError`, `error.issues` |
| Output | `z.infer`, `z.input`, `z.output`, `z.toJSONSchema`, `z.fromJSONSchema` |


## Internals

A schema is an object with a set of checks; `parse` walks the schema recursively, collects problems (`issues`) and, if there are none, returns a **new** object (the input is not changed).

```js
import { z } from "zod";
const S = z.object({ a: z.number(), nested: z.object({ b: z.number() }) });
const input = { a: 1, nested: { b: 2 }, extra: 0 };
const out = S.parse(input);
console.log(out === input, out.nested === input.nested, "extra" in input);
console.log(S.optional() === S);
```

```text
false false true
false
```

The TypeScript type is derived from the schema but exists only at compile time; at runtime only the checks work. `z.input` and `z.output` have different types when there is a `transform` or `default`.

## Gotchas

- **Extra keys are stripped** — convenient, but data is "lost"; for strict APIs use `strictObject`.
- **`coerce.boolean`** treats `"false"` as true; **`coerce.number`** turns `""` into `0`.
- **`default` does not replace `null`**, only `undefined`.
- **`refine` on an object is not called** if a field has the wrong **type**; on "soft" errors (`too_small` and the like) the refinement still runs:

```js
import { z } from "zod";
const A = z
  .object({ a: z.string().min(3), b: z.string() })
  .refine(() => false, { error: "cross-field" });

// a is too short (a soft issue): the object refinement still runs
console.log(A.safeParse({ a: "x", b: "y" }).error.issues.map((i) => i.code));
// b has the wrong type (a hard issue): the object refinement is skipped
console.log(A.safeParse({ a: "xyz", b: 1 }).error.issues.map((i) => i.code));
```

```text
[ 'too_small', 'custom' ]
[ 'invalid_type' ]
```

- **`brand`** exists only in types — at runtime it is an ordinary value:

```js
import { z } from "zod";
const UserId = z.uuid().brand("UserId");
const id = UserId.parse("00000000-0000-4000-8000-000000000000");
console.log(typeof id, id.length);   // a brand exists only in the type system
```

```text
string 36
```

- **`catch`** hides data errors behind a default value — use it deliberately:

```js
import { z } from "zod";
const Level = z.enum(["low", "high"]).catch("low");
console.log(Level.parse("nope"), Level.parse("high"));

const Safe = z.object({ n: z.number().catch(0) });
console.log(Safe.parse({ n: "x" }));
```

```text
low high
{ n: 0 }
```

- **Number and date checks**: `NaN`, `Infinity` and invalid dates fail:

```js
import { z } from "zod";
console.log(z.number().safeParse(NaN).success, z.string().safeParse(undefined).success);
console.log(z.string().min(3).max(5).safeParse("abcdef").error.issues[0].code);
console.log(z.number().gt(0).lte(10).safeParse(10).success);
console.log(z.string().startsWith("ab").endsWith("yz").safeParse("ab..yz").success);
console.log(z.bigint().safeParse(1n).success, z.date().safeParse(new Date("x")).success);
```

```text
false false
too_big
true
true
true false
```

- **Async checks** need `parseAsync`; plain `parse` throws.
- **Bundle size**: zod is a real dependency; for a small check hand-written code is sometimes enough.

## Trade-offs and alternatives

- **Valibot** — modular, smaller bundle; **ArkType** — syntax in type strings; **Yup/Joi** — older.
- **JSON Schema + Ajv** — the standard for exchanging schemas between languages; zod is handier in TypeScript code.
- **TypeScript only** with no runtime check is unsafe at the system boundary.

## Interview questions

<details><summary>1. How does `parse` differ from `safeParse`?</summary>

`parse` returns the value or throws `ZodError`; `safeParse` returns `{ success, data }` or `{ success: false, error }` and does not throw.

→ [basics](basics.en.md#schemas-parse-and-safeparse)

</details>

<details><summary>2. What happens to extra object keys?</summary>

By default `z.object` **strips** them. `strictObject` gives an error, `looseObject` keeps them.

→ [basics](basics.en.md#objects)

</details>

<details><summary>3. How do `optional`, `nullable` and `default` differ?</summary>

`optional` allows `undefined`, `nullable` — `null`, `nullish` — both. `default` substitutes a value only for `undefined` (not for `null`).

→ [basics](basics.en.md#optional-values-and-defaults)

</details>

<details><summary>4. Why does `z.coerce.boolean().parse("false")` give `true`?</summary>

Coercion uses `Boolean(value)`: any non-empty string is truthy. For `"true"/"false"` strings use `z.stringbool()`.

→ [advanced](advanced.en.md#coercion)

</details>

<details><summary>5. How do you get a TypeScript type from a schema?</summary>

`type User = z.infer<typeof User>` (input — `z.input`, output — `z.output`): the schema stays the single source of truth.

→ [expert](expert.en.md#internals)

</details>

<details><summary>6. When use `discriminatedUnion` rather than `union`?</summary>

When variants share a tag field: the check goes by it directly and the error points at the right variant; `union` tries every variant.

→ [advanced](advanced.en.md#unions-and-collections)

</details>

<details><summary>7. Why might `refine` on an object not run?</summary>

If a field has the wrong type (a hard issue), the whole-object refinement is skipped; on soft issues like `too_small` it still runs.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>8. What does an async `refine` need?</summary>

Use `parseAsync`/`safeParseAsync`: plain `parse` throws an error saying the schema contains async operations.

→ [advanced](advanced.en.md#async-checks)

</details>

<details><summary>9. How does `transform` differ from `pipe`?</summary>

`transform` changes the value with a function; `pipe` passes the result to the next schema to validate the already transformed value.

→ [advanced](advanced.en.md#transforms-and-refinements)

</details>

<details><summary>10. Does zod check data at TypeScript compile time?</summary>

No: types are erased, zod checks data **at runtime** at system boundaries (user input, network, file).

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- Analogues: [Python: Pydantic](../../../python/libraries/pydantic/overview.en.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)

## Sources

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: Error formatting](https://zod.dev/error-formatting)
- [Zod: JSON Schema](https://zod.dev/json-schema)
