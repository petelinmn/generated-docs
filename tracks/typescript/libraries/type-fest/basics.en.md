---
title: "type-fest: basics"
lang: en
track: typescript
kind: library
doc: basics
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were verified on type-fest 6.0.3, TypeScript 7.0.2 (`strict`) and Node.js 24.15. The package contains only types, so imports are `import type`.

## Targeted changes to objects

`SetOptional` makes the listed fields optional, `SetRequired` makes them required, `Except` removes fields:

```ts
import type { Except, SetOptional, SetRequired } from "type-fest";

interface User {
  id: number;
  name: string;
  email?: string;
}

type NewUser = SetOptional<User, "id">;
type ContactUser = SetRequired<User, "email">;
type PublicUser = Except<User, "email">;

const n: NewUser = { name: "Ann" };
const c: ContactUser = { id: 1, name: "Ann", email: "a@example.com" };
const p: PublicUser = { id: 1, name: "Ann" };
console.log(n, c, p);

// @ts-expect-error email is required in ContactUser
const bad: ContactUser = { id: 1, name: "Ann" };
// @ts-expect-error email does not exist in PublicUser
const bad2: PublicUser = { id: 1, name: "Ann", email: "x" };
console.log(bad, bad2);
```

```text
{ name: 'Ann' } { id: 1, name: 'Ann', email: 'a@example.com' } { id: 1, name: 'Ann' }
{ id: 1, name: 'Ann' } { id: 1, name: 'Ann', email: 'x' }
```

A violation is caught by the compiler:

```ts
import type { SetRequired } from "type-fest";

interface User {
  id: number;
  name: string;
  email?: string;
}

const bad: SetRequired<User, "email"> = { id: 1, name: "Ann" };
```

```text
snippet.ts(9,7): error TS2741: Property 'email' is missing in type '{ id: number; name: string; }' but required in type '{ id: number; name: string; email: string; }'.
```

## At least one field

`RequireAtLeastOne` requires at least one of the listed keys to be set; `ValueOf` gives the union of an object's values:

```ts
import type { RequireAtLeastOne, ValueOf } from "type-fest";

interface Filter {
  id?: number;
  name?: string;
}

type Query = RequireAtLeastOne<Filter, "id" | "name">;

const q1: Query = { id: 1 };
const q2: Query = { name: "x" };
// @ts-expect-error at least one of id or name is required
const q3: Query = {};
console.log(q1, q2, q3);

const Status = { Ok: "ok", Fail: "fail" } as const;
type StatusValue = ValueOf<typeof Status>;
const s: StatusValue = "ok";
console.log(s);
```

```text
{ id: 1 } { name: 'x' } {}
ok
```

```ts
import type { RequireAtLeastOne } from "type-fest";

interface Filter {
  id?: number;
  name?: string;
}

const q: RequireAtLeastOne<Filter, "id" | "name"> = {};
```

```text
snippet.ts(8,7): error TS2322: Type '{}' is not assignable to type '_RequireAtLeastOneOfOne<Filter, "id" | "name">'.
```

## How to check types

A type is not printed at run time, so it is checked by assignment. `IsEqual<A, B>` gives `true` or `false` at the type level, and a constant of the right value compiles only if the answer is right:

```ts
import type { IsEqual } from "type-fest";
import type { Simplify } from "type-fest";

type A = { a: number };
type B = { b: string };

// An intersection and the flattened object are different types for IsEqual
const before: IsEqual<A & B, { a: number; b: string }> = false;
const after: IsEqual<Simplify<A & B>, { a: number; b: string }> = true;
console.log(before, after);
```

```text
false true
```

`Simplify` flattens the intersection `A & B` into one object — hints in the editor read more easily.

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [06 · Generics](../../modules/06-generics/overview.en.md)

## Sources

- [type-fest: README](https://github.com/sindresorhus/type-fest)
- [type-fest: Simplify](https://github.com/sindresorhus/type-fest/blob/main/source/simplify.d.ts)
- [type-fest: SetOptional](https://github.com/sindresorhus/type-fest/blob/main/source/set-optional.d.ts)
