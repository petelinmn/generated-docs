---
title: "Zod: basics"
lang: en
track: typescript
kind: library
doc: basics
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15, zod 4.6.7. The library is tested against TypeScript 5.5 and later and requires `strict` mode in `tsconfig.json`.

## Installation

```console
npm install zod
```

## Schema and type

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

- `User` is a value (the schema), `type User` is a type; they share one name, which TypeScript allows.
- `parse` returns a value of type `User` or throws `ZodError`.
- `JSON.parse` returns `any`: the compiler checks nothing. A schema turns such a value into a checked one:

```ts
import { z } from "zod";
const data = JSON.parse('{"a":1}');   // any: no checking at all
const n: string = data.a;             // compiles, but is wrong
console.log(typeof n);
const typed = z.object({ a: z.string() }).safeParse(data);
console.log(typed.success);
```

```text
number
false
```

The compiler let the wrong type of `n` pass: `JSON.parse` returned `any`, so `typeof n` turned out to be `number` despite the annotation. `safeParse` on the same value honestly reports `false`.

The schema and the type agree: the compiler does not let you assign a wrongly shaped value to a variable of type `z.infer`:

```ts
import { z } from "zod";
const S = z.object({ id: z.number() });
type S = z.infer<typeof S>;
const s: S = { id: "1" };
```

```console
$ tsc --noEmit --strict
snippet.ts(4,16): error TS2322: Type 'string' is not assignable to type 'number'.
```

## The safeParse result and narrowing

`safeParse` returns a union of two variants, so you cannot touch `data` before checking `success`:

```ts
import { z } from "zod";
const S = z.object({ id: z.number() });
const r = S.safeParse({ id: 1 });
console.log(r.data.id);
```

```console
$ tsc --noEmit --strict
snippet.ts(4,13): error TS18048: 'r.data' is possibly 'undefined'.
```

After the check TypeScript narrows the type itself:

```ts
import { z } from "zod";
const S = z.object({ id: z.number() });
const r = S.safeParse({ id: 1 });
if (r.success) {
  console.log(r.data.id);       // r.data: { id: number }
} else {
  console.log(r.error.issues);  // r.error: ZodError
}
```

```text
1
```

It is convenient to accept external data as `unknown` and check it with a schema:

```ts
import { z } from "zod";
function handle(body: unknown): string {
  const S = z.object({ id: z.number() });
  const r = S.safeParse(body);
  return r.success ? `id=${r.data.id}` : `invalid (${r.error.issues.length})`;
}
console.log(handle({ id: 7 }), handle("x"));
```

```text
id=7 invalid (1)
```

## Optional values

`optional`, `nullable`, `nullish` and `default` affect the type in different ways. For `default` it matters to tell input from output:

```ts
import { z } from "zod";
const S = z.object({
  a: z.string().optional(),
  b: z.string().nullable(),
  c: z.string().nullish(),
  d: z.string().default("x"),
});
type In = z.input<typeof S>;
type Out = z.output<typeof S>;

const i: In = { b: null };                       // a, c, d may be omitted on input
const o: Out = { b: null, d: "x" };              // d is always present on output
console.log(S.parse(i), o);
// @ts-expect-error: b is required (null is allowed, a missing key is not)
const bad: In = {};
```

```text
{ b: null, d: 'x' } { b: null, d: 'x' }
```

- `a?: string | undefined` — the key may be omitted, `b: string | null` — the key is required but allows `null`.
- In `z.input` a `default` field has an optional key, in `z.output` it is always present.

The schema gives exactly the type you expect. You can check it at the type level:

```ts
import { z } from "zod";
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends <T>() => T extends B ? 1 : 2 ? true : false;

const S = z.object({ id: z.number(), tag: z.enum(["a", "b"]).optional() });
type T = z.infer<typeof S>;
const same: Equal<T, { id: number; tag?: "a" | "b" | undefined }> = true;
const sameOut: Equal<z.infer<typeof S>, z.output<typeof S>> = true;
console.log(same, sameOut);
```

```text
true true
```

## Enums, tuples and records

```ts
import { z } from "zod";
const Pair = z.tuple([z.string(), z.number()]);
const Rec = z.record(z.string(), z.number());
const Role = z.enum(["admin", "user"]);
type Pair = z.infer<typeof Pair>;     // [string, number]
type Rec = z.infer<typeof Rec>;       // Record<string, number>
type Role = z.infer<typeof Role>;     // "admin" | "user"

const roles: Role[] = Role.options;
console.log(Pair.parse(["a", 1]), Rec.parse({ x: 1 }), roles, Role.enum.admin);
```

```text
[ 'a', 1 ] { x: 1 } [ 'admin', 'user' ] admin
```

`z.enum([...])` gives a union of literals, `Role.options` is an array of values, `Role.enum` is a "name → value" object.

## Objects and extra keys

By default `z.object` strips unknown keys when parsing, while `z.looseObject` lets them through and adds an index signature to the type:

```ts
import { z } from "zod";
const Loose = z.object({ a: z.string() });
const Strict = z.strictObject({ a: z.string() });
const LooseObj = z.looseObject({ a: z.string() });
type L = z.infer<typeof Loose>;
type St = z.infer<typeof Strict>;
type Lo = z.infer<typeof LooseObj>;
const lo: Lo = { a: "x", anything: 1 };      // loose adds an index signature
console.log(lo.anything);
const l: L = { a: "x" };
console.log(l.a);
```

```text
1
x
```

The compiler checks extra keys only in an object literal, not in a variable:

```ts
import { z } from "zod";
const Loose = z.object({ a: z.string() });
type L = z.infer<typeof Loose>;
const l: L = { a: "x", extra: 1 };
const l2 = { a: "x", extra: 1 };
const ok: L = l2;       // a variable is not checked for extra keys
console.log(ok);
```

```console
$ tsc --noEmit --strict
snippet.ts(4,24): error TS2353: Object literal may only specify known properties, and 'extra' does not exist in type '{ a: string; }'.
```

## Related materials

- [Advanced theory](advanced.en.md)
- [Zod in the JavaScript track](../../../javascript/libraries/zod/overview.en.md) — the runtime: coercion, errors, async checks
- [13 · Errors and data validation](../../modules/13-errors-and-validation/overview.en.md)

## Sources

- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Installation (the Requirements section: TypeScript 5.5+, strict mode)](https://zod.dev/)
