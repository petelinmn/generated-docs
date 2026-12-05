---
title: "Unions and narrowing: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Unions and narrowing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## Exhaustiveness check

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rect"; width: number; height: number }
  | { kind: "tri"; base: number; height: number };

function assertNever(x: never): never {
  throw new Error(`unexpected: ${JSON.stringify(x)}`);
}

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.radius ** 2;
    case "rect": return s.width * s.height;
    default: return assertNever(s);
  }
}
```

```text
snippet.ts(14,33): error TS2345: Argument of type '{ kind: "tri"; base: number; height: number; }' is not assignable to parameter of type 'never'.
```

If a variant `tri` is added to `Shape` and not handled, `assertNever(s)` stops compiling: `s` keeps the unhandled variant instead of `never`. The same trick works with `const _: never = s`.

## A "success or error" result

```ts
type Result<T> = { ok: true; value: T } | { ok: false; error: string };

function parse(s: string): Result<number> {
  const n = Number(s);
  return Number.isNaN(n) ? { ok: false, error: `bad number: ${s}` } : { ok: true, value: n };
}

for (const s of ["42", "x"]) {
  const r = parse(s);
  console.log(r.ok ? r.value * 2 : r.error);
}
```

```text
84
bad number: x
```

A union of two discriminated variants (`ok: true` / `ok: false`) replaces exceptions where an error is an expected part of the logic.

## Custom predicates

```ts
interface Cat { meow(): string }
interface Dog { bark(): string }

function isCat(p: Cat | Dog): p is Cat {
  return "meow" in p;
}
function talk(p: Cat | Dog): string {
  return isCat(p) ? p.meow() : p.bark();     // in the else branch p is Dog
}
console.log(talk({ meow: () => "meow" }), talk({ bark: () => "woof" }));

const mixed = [1, "a", null, 2, undefined];
const nums = mixed.filter((x): x is number => typeof x === "number");
console.log(nums);
```

```text
meow woof
[ 1, 2 ]
```

The predicate `p is Cat` narrows the argument in the calling code; in the `else` branch it automatically gets the remaining type. `filter` with a predicate returns an array of the narrowed type.

## Narrowing unknown

```ts
function parse(x: unknown): string {
  if (typeof x === "string") return x;
  if (typeof x === "number") return x.toFixed(0);
  if (Array.isArray(x)) return `list of ${x.length}`;
  if (typeof x === "object" && x !== null && "id" in x) return `id=${String(x.id)}`;
  return "?";
}
console.log(parse("a"), parse(2), parse([1, 2]), parse({ id: 7 }), parse(null));
```

```text
a 2 list of 2 id=7 ?
```

For an object of unknown shape check `typeof x === "object"`, then `x !== null` and `"id" in x`: `in` narrows `object` to a type with that property.

## Narrowing on assignment

```ts
let v: string | number = "text";
console.log(v.toUpperCase());      // after assignment v is narrowed to string
v = 5;
console.log(v.toFixed());
```

```text
TEXT
5
```

After an assignment the variable's type is narrowed to the type of the assigned value (within the declared union).

## Common fields of a union

```ts
type A = { id: number; a: string };
type B = { id: number; b: string };
function f(x: A | B) {
  console.log(x.id);            // a common property is available
  return x.a;                   // a is not on every member
}
```

```text
snippet.ts(5,12): error TS2339: Property 'a' does not exist on type 'A | B'.
  Property 'a' does not exist on type 'B'.
```

## Literal unions and widening

```ts
type Mode = "r" | "w" | "rw";
function open(path: string, mode: Mode = "r") {
  return `${mode}:${path}`;
}
console.log(open("a"), open("b", "w"));
const m = "rw";                   // the type "rw", assignable to Mode
console.log(open("c", m));
let m2 = "rw";                    // widened to string
open("d", m2);
```

```text
snippet.ts(9,11): error TS2345: Argument of type 'string' is not assignable to parameter of type 'Mode | undefined'.
```

A `let` variable widens a literal to `string` — literal unions need `const` or an annotation (see [module 02](../02-basic-types/overview.en.md)).

## Narrowing and closures

```ts
function f(x: string | undefined) {
  if (x === undefined) return "none";
  const g = () => x.length;      // x stays string inside the closure of a const parameter
  return g();
}
console.log(f("abc"), f(undefined));
```

```text
3 none
```

```ts
function f(): string | undefined { return "x"; }
let s = f();
if (s !== undefined) {
  const cb = () => s.length;        // kept (TS 5.4+): s is not reassigned after the check
  console.log(cb());
}
```

```text
1
```

Narrowing is kept in a closure if the variable does not change after the check; for `let` variables assigned later the compiler is more careful.

## Distribution of conditional types

```ts
type ToArray<T> = T extends unknown ? T[] : never;
type A = ToArray<string | number>;            // string[] | number[]
const a: A = ["x"];
const b: A = [1];
console.log(a, b);
```

```text
[ 'x' ] [ 1 ]
```

A conditional type `T extends U ? X : Y` is applied to each member of a union separately — details in module 10.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [10 · Conditional types and infer](../10-conditional-types/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)

## Sources

- [TypeScript Handbook: Discriminated unions](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#discriminated-unions)
- [TypeScript Handbook: Exhaustiveness checking](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#exhaustiveness-checking)
- [TypeScript Handbook: Using type predicates](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#using-type-predicates)
