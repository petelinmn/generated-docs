---
title: "Zod: expert"
lang: en
track: typescript
kind: library
doc: expert
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15, zod 4.6.7.

## Reference

| Area | Features | Result type |
|---|---|---|
| Primitives | `z.string()`, `z.number()`, `z.boolean()`, `z.bigint()`, `z.date()`, `z.symbol()`, `z.undefined()`, `z.null()`, `z.nan()`, `z.void()` | the matching type |
| Wide and empty | `z.any()`, `z.unknown()`, `z.never()` | `any`, `unknown`, `never` |
| String formats | `z.email()`, `z.uuid()`, `z.url()`, `z.iso.date()`, `z.iso.datetime()`, `z.ipv4()`, `z.ipv6()`, `z.base64()`, `z.jwt()`, `z.cuid2()`, `z.ulid()`, `z.nanoid()` | `string` |
| Numbers | `z.int()`, `z.int32()`, `z.float64()`, methods `min`, `max`, `gt`, `lt`, `positive`, `multipleOf` | `number` (integrality is not reflected in the type) |
| Collections | `z.array`, `z.tuple`, `z.record`, `z.partialRecord`, `z.map`, `z.set` | `T[]`, a tuple, `Record`, `Map`, `Set` |
| Objects | `z.object`, `z.strictObject`, `z.looseObject`; `extend`, `safeExtend`, `pick`, `omit`, `partial`, `required`, `keyof`, `catchall` | an object type |
| Variants | `z.union`, `z.discriminatedUnion`, `z.intersection`, `z.enum`, `z.literal`, `z.templateLiteral` | a union |
| Wrappers | `optional`, `nullable`, `nullish`, `default`, `prefault`, `catch`, `readonly`, `brand`, `nonoptional` | change the type |
| Composition | `transform`, `pipe`, `preprocess`, `refine`, `superRefine`, `check`, `z.codec`, `z.lazy` | `z.output` changes after `transform`/`codec` |
| Other | `z.custom`, `z.instanceof`, `z.file`, `z.json`, `z.function` | by definition |
| Conversion | `z.coerce.string/number/boolean/bigint/date`, `z.stringbool()` | input is `unknown` |
| Running | `parse`, `safeParse`, `parseAsync`, `safeParseAsync` | `z.output<S>` |
| Errors | `ZodError`, `z.flattenError`, `z.treeifyError`, `z.prettifyError` | `ZodError<T>` |
| Types | `z.infer`, `z.input`, `z.output`, `z.ZodType<Output, Input>`, `z.core.$ZodType` | — |
| Misc | `z.toJSONSchema`, `z.fromJSONSchema`, `z.registry`, `z.config`, `z.locales` | — |

The presence of every function in the table was checked by running `typeof z.<name>`.

## Internals

- **Two type parameters.** The base schema type is `ZodType<Output, Input, Internals>`. Output and input are "phantom" parameters: they exist only in types. `z.output<S>` and `z.input<S>` read them through `S["_zod"]["output"]` and `S["_zod"]["input"]`; that field is where `satisfies z.ZodType<Account>` found the `_zod.output.email` mismatch.
- **`z.infer` ≡ `z.output`.** Checked at the type level (`Equal<...>` in the basics).
- **A schema is immutable.** Every method (`optional()`, `min()`, `extend()`) returns a new schema, and `parse` returns a new value: the input is not mutated.
- **Type inference is a compiler resource.** For large schemas inference costs `tsc` time; the zod 4 authors claim a substantial compilation speedup compared to zod 3 (see [Zod 4](https://zod.dev/v4)). Compiler diagnostics are in the compiler performance module.
- **Runtime and types are independent.** `brand`, `readonly` (the type part) and `satisfies` exist only before compilation; checking is separate code.

## Gotchas

- **`exactOptionalPropertyTypes` does not forbid `undefined`:** the schema `z.string().optional()` gives `a?: string | undefined`.

```ts
import { z } from "zod";
const S = z.object({ a: z.string().optional() });
type T = z.infer<typeof S>;
const t: T = { a: undefined };
console.log(t);
```

```text
{ a: undefined }
```

- **`z.int()`/`.int()` do not change the type**: it stays `number`; a brand for integers must be added by hand.
- **`z.coerce.*` takes `unknown`** — the compiler will not catch a bad input, and `A.parse(true)` gives `1`, `A.parse(null)` gives `0`:

```ts
import { z } from "zod";
const A = z.coerce.number();
type AIn = z.input<typeof A>;     // unknown
type AOut = z.output<typeof A>;   // number
const x: AIn = { anything: true };
console.log(A.safeParse(x).success, A.parse("5"), A.parse(true), A.parse(null));
```

```text
false 5 1 0
```

- **`satisfies` versus an annotation**: `satisfies` keeps the exact schema type (you can call `.extend`), the annotation `: z.ZodType<T>` narrows it.
- **A TypeScript `enum` in Node.js without tsx:** type stripping cannot generate code. With tsx `z.enum(Color)` works:

```ts
import { z } from "zod";
enum Color { Red = "red", Blue = "blue" }
const C = z.enum(Color);
type C = z.infer<typeof C>;
const c: C = C.parse("red");
console.log(c === Color.Red, C.safeParse("green").success);
```

```text
true false
```

Without tsx (`node snippet.ts`) the same file fails with `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX: TypeScript enum is not supported in strip-only mode` (this is Node.js 24.15 behavior, see [Node.js: TypeScript](https://nodejs.org/docs/latest-v24.x/api/typescript.html)).
- **Intersections and `extend`:** `z.intersection` checks both variants and merges the result; for objects `extend`/`safeExtend` is simpler and faster:

```ts
import { z } from "zod";
const A = z.object({ a: z.string() });
const B = z.object({ b: z.number() });
const AB = z.intersection(A, B);
const x: z.infer<typeof AB> = AB.parse({ a: "x", b: 1 });
const M = A.extend(B.shape);
const y: z.infer<typeof M> = M.parse({ a: "x", b: 1 });
console.log(x, y);
```

```text
{ a: 'x', b: 1 } { a: 'x', b: 1 }
```

- **Custom checks via `check`** work on the whole object:

```ts
import { z } from "zod";
const Range = z
  .object({ from: z.number(), to: z.number() })
  .check((ctx) => {
    if (ctx.value.from > ctx.value.to) {
      ctx.issues.push({ code: "custom", message: "from > to", input: ctx.value, path: ["to"] });
    }
  });
console.log(Range.safeParse({ from: 3, to: 1 }).error?.issues[0]?.message);
console.log(Range.parse({ from: 1, to: 3 }));
```

```text
from > to
{ from: 1, to: 3 }
```

- **`.default(fn)`** is called on every parse, and `default` for a schema with `transform` must have the type of the **output** (`0` in the example, not a string).
- **JSON Schema** describes the output (fields with `default` end up in `required`):

```ts
import { z } from "zod";
const S = z.object({ id: z.number().int(), tags: z.array(z.string()).default([]) });
console.log(JSON.stringify(z.toJSONSchema(S)));
```

```text
{"$schema":"https://json-schema.org/draft/2020-12/schema","type":"object","properties":{"id":{"type":"integer","minimum":-9007199254740991,"maximum":9007199254740991},"tags":{"default":[],"type":"array","items":{"type":"string"}}},"required":["id","tags"],"additionalProperties":false}
```

## Trade-offs and alternatives

- **Valibot** — modular functions designed for tree-shaking; **ArkType** — schemas as type strings; **io-ts / Effect Schema** — functional style.
- **Types only** with no run-time check are unsafe at the system boundary.
- **Generating types from OpenAPI/JSON Schema** (openapi-typescript and the like) gives types but not checking; you can add it with a schema plus `satisfies`.
- Large schemas may increase `tsc` time: measure it (`tsc --extendedDiagnostics`) and move shared parts to separate modules.

## Interview questions

<details><summary>1. How does `z.infer` differ from `z.input` and `z.output`?</summary>

`z.infer` is a synonym of `z.output`: the type of the data **after** parsing. `z.input` is the type of data the schema accepts. They diverge when there is a `transform`, `default` or `coerce`.

→ [advanced](advanced.en.md#input-and-output)

</details>

<details><summary>2. Why does `r.data.id` not compile before checking `r.success`?</summary>

`safeParse` returns the union `{ success: true, data } | { success: false, error }`. Until you check `success`, `data` may be `undefined`, and `tsc` reports `TS18048`.

→ [basics](basics.en.md#the-safeparse-result-and-narrowing)

</details>

<details><summary>3. Why do we need a schema if we already have TypeScript types?</summary>

Types are erased at compile time and check nothing at run time. `JSON.parse` returns `any`, and a bad value surfaces later. A schema validates the value at the boundary and yields the type at the same time.

→ [basics](basics.en.md#schema-and-type)

</details>

<details><summary>4. How do you guarantee that a schema matches an existing interface?</summary>

Write `schema satisfies z.ZodType<Account>`: on a mismatch `tsc` reports that `_zod.output.email` is incompatible. Or declare `const S: z.ZodType<Account> = ...`, but then the methods of the concrete schema are lost.

→ [advanced](advanced.en.md#a-schema-for-an-existing-type)

</details>

<details><summary>5. How do you make a discriminated union check exhaustive?</summary>

In `default` assign the value to a variable of type `never`. Add a variant to the schema and `tsc` reports that the new variant is not assignable to `never`.

→ [advanced](advanced.en.md#discriminated-unions)

</details>

<details><summary>6. How do you describe a recursive schema in TypeScript?</summary>

Declare the type by hand and annotate the schema with `z.ZodType<Category>`; put the recursive reference in an object getter (or `z.lazy`). Without the annotation TypeScript cannot infer the type.

→ [advanced](advanced.en.md#recursive-schemas)

</details>

<details><summary>7. What does `brand` give and where is it checked?</summary>

A nominal type: `UserId` and `OrderId` are both strings but not interchangeable. Only the compiler checks it; at run time it is an ordinary string.

→ [advanced](advanced.en.md#nominal-types-with-brand)

</details>

<details><summary>8. What is the input type of `z.coerce.number()`?</summary>

`unknown`: coercion accepts anything. So the `z.input` of a form with coercion is wider than its `z.output`.

→ [advanced](advanced.en.md#input-and-output)

</details>

<details><summary>9. How do you write a function that accepts any schema and returns its type?</summary>

`function f<S extends z.ZodType>(schema: S): z.output<S>`: the result type is inferred from the schema passed in.

→ [advanced](advanced.en.md#generic-functions-over-schemas)

</details>

<details><summary>10. What does `exactOptionalPropertyTypes` do to a schema type?</summary>

Nothing unexpected: `z.string().optional()` gives `a?: string | undefined`, so `{ a: undefined }` is allowed even with the option on — unlike a hand-written `a?: string`.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. What does `satisfies z.ZodType<T>` show compared with the annotation `: z.ZodType<T>`?</summary>

`satisfies` checks compatibility but keeps the exact schema type (`ZodObject<...>`, with `.shape`, `.extend`). The annotation narrows the type to `ZodType<T>`.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>12. Why can you not use a TypeScript `enum` when running `.ts` directly in Node.js?</summary>

Node.js only strips types and cannot generate code: `enum` gives `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`. Use `z.enum([...])` with string literals or run through tsx.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>13. What does `readonly()` give in the type and at run time?</summary>

In the type — a shallow `Readonly<...>` (assigning to a field is error `TS2540`), at run time — the result itself is frozen; the nested array was not frozen in our run (`Object.isFrozen(c.ports)` is `false`).

→ [advanced](advanced.en.md#immutable-data)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Zod in the JavaScript track](../../../javascript/libraries/zod/expert.en.md)
- Validated config
- Analogues: [Python: Pydantic](../../../python/libraries/pydantic/overview.en.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)

## Sources

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: JSON Schema](https://zod.dev/json-schema)
- [Zod: Codecs](https://zod.dev/codecs)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
