---
title: "Basic types: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Basic types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## Literal widening

For `const` the compiler keeps the literal type, for `let` and object properties it widens to `string`/`number`. The suffix `as const` makes the value read-only and literal:

```ts
const c = "up";                  // const: the literal type "up"
let l = "up";                    // let: widened to string
const obj = { dir: "up" };       // properties are mutable: string
const fixed = { dir: "up" } as const;   // readonly and literal

type T1 = typeof c;
type T2 = typeof l;
type T3 = typeof obj.dir;
type T4 = typeof fixed.dir;
const check: [T1, T2, T3, T4] = ["up", "any string", "any string", "up"];
console.log(check);
```

```text
[ 'up', 'any string', 'any string', 'up' ]
```

## Tuples: optional, rest and named

```ts
type Range = [start: number, end?: number];
type Row = [label: string, ...values: number[]];

const a: Range = [1];
const b: Range = [1, 5];
const r: Row = ["sum", 1, 2, 3];
const [label, ...values] = r;
console.log(a.length, b.length, label, values);
```

```text
1 2 sum [ 1, 2, 3 ]
```

The element names (`start:`, `label:`) serve only as documentation and editor hints.

## readonly and as const

```ts
const frozen = [1, 2, 3] as const;            // readonly [1, 2, 3]
type First = (typeof frozen)[0];              // 1
const f: First = 1;
console.log(frozen, f, frozen.length);
```

```text
[ 1, 2, 3 ] 1 3
```

`as const` turns an array into a `readonly` tuple with literal elements.

## enum or a union of literals

A numeric `enum` produces a runtime object:

```ts
enum Color { Red, Green = 5, Blue }
console.log(Color);
```

```text
{ '0': 'Red', '5': 'Green', '6': 'Blue', Red: 0, Green: 5, Blue: 6 }
```

Note that a numeric `enum` contains both forward and reverse keys. The alternative without runtime code is an `as const` object and a union of its values:

```ts
const Level = { Low: "low", High: "high" } as const;
type Level = (typeof Level)[keyof typeof Level];     // "low" | "high"

function describe(l: Level) {
  return l === Level.High ? "careful" : "relax";
}
console.log(describe(Level.High), describe("low"));
```

```text
careful relax
```

A literal outside the enum range is rejected:

```ts
enum Color { Red, Green }
const c: Color = 42;
```

```text
snippet.ts(2,7): error TS2322: Type '42' is not assignable to type 'Color'.
```

But a value of type `number` is assigned to a numeric enum without a check — a known hole in typing:

```ts
enum Color { Red, Green }
const n: number = 42;
const c: Color = n;                // a plain number is still assignable to a numeric enum
console.log(c, Color[c]);
```

```text
42 undefined
```

That is why new code more often chooses unions of literals; `enum` stays where a runtime object is needed.

## null and undefined

```ts
function len(s: string | null): number {
  return s?.length ?? 0;           // optional chaining and nullish coalescing
}
console.log(len("abc"), len(null));

let u: string | undefined;
console.log(u ?? "default", typeof null, typeof undefined);
```

```text
3 0
default object undefined
```

```ts
function len(s: string | null): number {
  return s.length;
}
```

```text
snippet.ts(2,10): error TS18047: 's' is possibly 'null'.
```

The `?.` and `??` operators work with types: the compiler understands that after `?.` the result may be `undefined`.

## Exhaustive checking through never

```ts
type Shape = { kind: "circle"; r: number } | { kind: "square"; side: number };

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.r ** 2;
    case "square": return s.side ** 2;
    default: {
      const _never: never = s;      // a compile error appears if a new kind is added
      return _never;
    }
  }
}
console.log(area({ kind: "square", side: 3 }));
```

```text
9
```

If a new variant is added to `Shape`, the assignment to `never` stops compiling — the compiler itself shows the places to update. More about discriminated unions is in module 05.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)

## Sources

- [TypeScript Handbook: Literal types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#literal-types)
- [TypeScript Handbook: Tuple types](https://www.typescriptlang.org/docs/handbook/2/objects.html#tuple-types)
- [TypeScript Handbook: const assertions](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-3-4.html#const-assertions)
