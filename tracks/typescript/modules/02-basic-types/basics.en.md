---
title: "Basic types: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Basic types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. The environment is assumed to be set up as in [module 01](../01-environment/overview.en.md).

## What this module is about

A type describes which values are allowed in a variable, a field or a parameter. The module introduces the basic set: primitives, arrays, tuples, literal types, `enum`, `unknown`, `never` and type assertions. All of this comes together in one task of the running example: take an order as JSON text from the outside world and turn it into a typed object. From [module 01](../01-environment/basics.en.md) it is known that types are checked by `tsc` and erased before running; the value types of JavaScript are described in the module [Types and values](../../../javascript/modules/02-types-and-values/basics.en.md).

By the end of the module the reader can:

- annotate variables with primitives, arrays and tuples;
- describe allowed values with literal types and unions;
- choose between `any`, `unknown` and `never` and explain the difference;
- parse outside data safely: `unknown` → check → type;
- understand that the `as` assertion checks nothing.

## Primitives and annotations

```ts
const title: string = "TypeScript";
const year: number = 2012;
const big: bigint = 9007199254740993n;
const ok: boolean = true;
const id: symbol = Symbol("id");
let maybe: string | undefined;                 // before assignment it is undefined
const inferred = 42;                           // no annotation: the compiler infers the type

console.log(typeof title, typeof year, typeof big, typeof ok, typeof id, maybe, inferred);
```

```text
string number bigint boolean symbol undefined 42
```

An annotation is needed when the type cannot be inferred (function parameters, empty variables). For `const inferred = 42` the type is inferred. The wrapper types `String`, `Number`, `Boolean` exist but should not be used as types: write `string`, `number`, `boolean`.

A type mismatch is shown by the compiler as an error:

```ts
let count: number = 1;
count = "two";
const name: string = null;
```

```text
snippet.ts(2,1): error TS2322: Type 'string' is not assignable to type 'number'.
snippet.ts(3,7): error TS2322: Type 'null' is not assignable to type 'string'.
```

With `strictNullChecks` (part of `strict`) `null` and `undefined` are not part of other types.

## Arrays and tuples

```ts
const nums: number[] = [1, 2, 3];
const names: Array<string> = ["Ann", "Bob"];       // the same type, generic syntax
const ro: readonly number[] = nums;

nums.push(4);
console.log(nums, names.length, ro[0]);
```

```text
[ 1, 2, 3, 4 ] 2 1
```

`readonly number[]` forbids mutating methods:

```ts
const ro: readonly number[] = [1, 2];
ro.push(3);
const mixed: number[] = [1, "2"];
```

```text
snippet.ts(2,4): error TS2339: Property 'push' does not exist on type 'readonly number[]'.
snippet.ts(3,29): error TS2322: Type 'string' is not assignable to type 'number'.
```

A tuple fixes the length and the types of positions:

```ts
const point: [number, number] = [10, 20];
const entry: [string, number] = ["age", 30];
const [x, y] = point;
const [key, value] = entry;
console.log(x + y, key, value);
```

```text
30 age 30
```

```ts
const point: [number, number] = [10, 20];
const third = point[2];
const wrong: [string, number] = [30, "age"];
```

```text
snippet.ts(2,21): error TS2493: Tuple type '[number, number]' of length '2' has no element at index '2'.
snippet.ts(3,34): error TS2322: Type 'number' is not assignable to type 'string'.
snippet.ts(3,38): error TS2322: Type 'string' is not assignable to type 'number'.
```

## any, unknown and never

- `any` is a checking switch-off: anything is allowed, and errors move to runtime.
- `unknown` means "there is a value but its type is unknown": to use it you must narrow it.
- `never` is a type with no values: the return of a function that never returns and an "impossible" branch.

```ts
function unsafe(x: any) {
  return x.toUpperCase();          // compiles: any switches checking off
}
function safe(x: unknown) {
  if (typeof x === "string") return x.toUpperCase();   // narrowed to string
  return "not a string";
}
console.log(safe("abc"), safe(1));
try {
  unsafe(1);
} catch (e) {
  console.log((e as Error).constructor.name);
}
```

```text
ABC not a string
TypeError
```

```ts
function f(x: unknown) {
  return x.length;
}
const n: number = (JSON.parse("1") as unknown);
```

```text
snippet.ts(2,10): error TS18046: 'x' is of type 'unknown'.
snippet.ts(4,7): error TS2322: Type 'unknown' is not assignable to type 'number'.
```

```ts
function fail(message: string): never {
  throw new Error(message);          // never returns normally
}

function check(x: string | number) {
  if (typeof x === "string") return "s";
  if (typeof x === "number") return "n";
  const rest: never = x;             // x has no values left here
  return rest;
}

try {
  fail("stop");
} catch (e) {
  console.log((e as Error).message, check(1));
}
```

```text
stop n
```

## Literal types

```ts
type Direction = "up" | "down" | "left" | "right";
const dir: Direction = "up";

type Dice = 1 | 2 | 3 | 4 | 5 | 6;
const roll: Dice = 4;

console.log(dir, roll);
```

```text
up 4
```

```ts
type Direction = "up" | "down";
const d: Direction = "sideways";
const roll: 1 | 2 = 3;
```

```text
snippet.ts(2,7): error TS2322: Type '"sideways"' is not assignable to type 'Direction'.
snippet.ts(3,7): error TS2322: Type '3' is not assignable to type '1 | 2'.
```

## Enums

```ts
enum Color {
  Red,
  Green = 5,
  Blue,
}
console.log(Color.Red, Color.Green, Color.Blue, Color[6]);

enum Level {
  Low = "low",
  High = "high",
}
console.log(Level.High, Object.keys(Level));
```

```text
0 5 6 Blue
high [ 'Low', 'High' ]
```

Numeric enums count from zero or from a given value and allow reverse lookup `Color[6]`. String ones have no such lookup. Details and the alternative are in the [advanced theory](advanced.en.md#enum-or-a-union-of-literals).

## Objects and type assertions

```ts
const user: { name: string; age?: number; readonly id: number } = { name: "Ann", id: 1 };
user.name = "Anna";
console.log(user);
```

```text
{ name: 'Anna', id: 1 }
```

```ts
const user: { name: string; readonly id: number } = { name: "Ann", id: 1 };
user.id = 2;
const p: { name: string } = { name: "Ann", age: 3 };
```

```text
snippet.ts(2,6): error TS2540: Cannot assign to 'id' because it is a read-only property.
snippet.ts(3,44): error TS2353: Object literal may only specify known properties, and 'age' does not exist in type '{ name: string; }'.
```

The `as` assertion only tells the compiler a type; it checks nothing at runtime:

```ts
const raw: unknown = JSON.parse('{"a": 1}');
const a = raw as { a: number };                 // an assertion: you promise, the compiler believes
const wrong = raw as { b: string };             // also accepted: nothing is checked at runtime
console.log(a.a, wrong.b);
```

```text
1 undefined
```

```ts
const n = 5 as string;
```

```text
snippet.ts(1,11): error TS2352: Conversion of type 'number' to type 'string' may be a mistake because neither type sufficiently overlaps with the other. If this was intentional, convert the expression to 'unknown' first.
```

## An analogy: a form with ready-made options

A type is a field of a form. In the "age" field a number is written, in the "status" field one of the ready-made options is ticked and in the "size" field exactly two numbers: width and height. `unknown` is a sealed envelope: until it is opened and the contents are checked it cannot be put into the field. `any` is a stamp "accepted without checking": convenient, but the form loses its meaning. `as` is a signature "I confirm": the signature exists but the check does not.

```mermaid
flowchart LR
    J[JSON text] --> P[JSON.parse]
    P --> U[unknown]
    U -->|typeof, isStatus| N[checked values]
    N --> O[Order]
    U -.->|as Order: no check| O
    S[status: new / paid / shipped] --> L[label: switch + never]
```

## A scenario: accepting an order from JSON

The function `parseOrder` receives text, parses it into `unknown`, checks the fields and returns an `Order`. The status is described by a literal union, the size by a tuple with named positions, `label` handles all statuses and insures itself with the type `never`. The file `shop.ts` passes `tsc --strict` without errors:

```ts
type Status = "new" | "paid" | "shipped";

interface Order {
  id: number;
  status: Status;
  tags: string[];
  size: [width: number, height: number];
  note?: string;
}

const STATUSES: readonly Status[] = ["new", "paid", "shipped"];

function isStatus(value: unknown): value is Status {
  return typeof value === "string" && (STATUSES as readonly string[]).includes(value);
}

function parseOrder(json: string): Order {
  const raw: unknown = JSON.parse(json);
  if (typeof raw !== "object" || raw === null) throw new Error("order must be an object");
  const o = raw as Record<string, unknown>;
  if (typeof o.id !== "number") throw new Error("id must be a number");
  if (!isStatus(o.status)) throw new Error(`bad status: ${String(o.status)}`);
  const tags = Array.isArray(o.tags) ? o.tags.map(String) : [];
  return { id: o.id, status: o.status, tags, size: [10, 20] };
}

function label(status: Status): string {
  switch (status) {
    case "new": return "waiting for payment";
    case "paid": return "packing";
    case "shipped": return "on the way";
    default: {
      const unreachable: never = status;
      return unreachable;
    }
  }
}

const inputs = [
  '{"id":1,"status":"paid","tags":["gift",7]}',
  '{"id":"2","status":"paid"}',
  '{"id":3,"status":"lost"}',
];
for (const text of inputs) {
  try {
    const order = parseOrder(text);
    console.log(order.id, label(order.status), order.tags, order.size);
  } catch (e) {
    console.log("rejected:", (e as Error).message);
  }
}
```

```text
1 packing [ 'gift', '7' ] [ 10, 20 ]
rejected: id must be a number
rejected: bad status: lost
```

### Walkthrough

- `JSON.parse` returns `any`, so the result is put into `unknown` right away: it can be used further only after a check. `typeof raw !== "object" || raw === null` rejects numbers and `null` (in JavaScript `typeof null` is `"object"`). Only after that is the value cast to `Record<string, unknown>`: this is an acceptable assertion because the shape has already been checked.
- `isStatus` is a predicate function with the result type `value is Status`: if it returned `true` the compiler treats `o.status` as a `Status` value. Thanks to this the `status` field was accepted in `return` without `as`. The second output line `rejected: id must be a number` — the order with `"id":"2"` was rejected, the third — the status `lost` is not in the union.
- The first output line shows the limits of checking: the element `7` of `tags` became the string `'7'` thanks to `map(String)` and `size` is always `[10, 20]` — the tuple `[width: number, height: number]` sets the shape but not the source of values.
- In `label` the `default` branch assigns `status` to a variable of type `never`: by that point all three literals are handled and the compiler sees that no values remain. If a fourth variant is added to `Status` and no branch is written, `tsc` reports `Type '"shipped"' is not assignable to type 'never'` (this is the error when a branch is removed) — a forgotten case is found at compile time and not in production.

## Type inference and when to write annotations

The compiler infers a type from the value: `const inferred = 42` gets the literal type `42` for `const` and `number` for `let`. An explicit annotation is needed where inference is impossible or imprecise: function parameters, empty arrays (`const xs: string[] = []`), results that must be narrower than the value. A typical rule: annotate boundaries (parameters and return values of public functions) and leave local variables to inference. The code stays readable and changing the implementation does not require editing dozens of annotations.

## One source for the list of values and the type

In the scenario the list of statuses is written twice: in the type `Status` and in the array `STATUSES`. The duplication can be removed with the `as const` assertion: it fixes the literals and makes the array read-only.

```ts
const DIRS = ["up", "down"] as const;
type Dir = (typeof DIRS)[number];   // "up" | "down"
const d: Dir = "left";
```

```text
t4.ts(3,7): error TS2322: Type '"left"' is not assignable to type '"down" | "up"'.
```

`typeof DIRS` takes the type of the value, `[number]` the element type. Now adding a value to the array widens the type automatically and the check in `isStatus` cannot diverge from the type. Here `as const` is not a false assertion like `as { id: number }`: it narrows the type to what the compiler already knows about the literal.

## When to use what

| Type | Meaning | When to take |
|---|---|---|
| `string`, `number`, `boolean`, `bigint` | primitives | ordinary values |
| `T[]`, `readonly T[]` | a list of same-type elements | collections |
| `[A, B]` | a tuple: length and types of positions | a key–value pair, coordinates |
| `"a" \| "b"` | a literal union | a limited set of values |
| `enum` | named constants that remain in the code | reverse lookup or compatibility is needed |
| `unknown` | a value of unknown type | outside data before checking |
| `any` | switching checking off | almost never; migrating old code |
| `never` | there are no values | exhaustive checks, error functions |

Comparison: a literal union is erased completely and creates no code, while an `enum` turns into a run-time object, so a union is more often taken in new code. The analogue of `unknown` in C# is `object` with an `is` check, in Python `object` and `isinstance` ([Python: types](../../../python/modules/01-environment/basics.en.md)). For parsing outside data with whole schemas validation libraries will be useful later (the module [Errors and validation](../13-errors-and-validation/basics.en.md)).

## Try it yourself

1. Remove the line `case "shipped": ...` from `label`. What error does `tsc` give?
2. Replace the id check with `const o = JSON.parse('{"id":"2"}') as { id: number }; console.log(o.id + 1);`. What does `tsc` say and what does the program print?
3. Declare `const size: [number, number] = [10, 20]; size.push(30);`. Will the compiler stop this?

<details>
<summary>Answers</summary>

1. `error TS2322: Type '"shipped"' is not assignable to type 'never'` on the line with `const unreachable: never = status`: the status `shipped` remained unhandled.
2. `tsc` is silent (exit code 0) and the program prints `21`: `"2" + 1` is string concatenation. The `as` assertion lied to the compiler and the type `number` does not match the value.
3. No: `tsc` is silent and the console shows `[ 10, 20, 30 ] 3`. A tuple protects assignment and indexes but `push` is allowed; to forbid it `readonly [number, number]` is needed.

</details>

## Summary

- Primitives, arrays and tuples annotate variables; the type is often inferred.
- Literal unions restrict the set of values and give an exhaustiveness check through `never`.
- `unknown` obliges checking a value before use; `any` switches checking off.
- A predicate function `value is T` links a run-time check with the type.
- `as` is a promise and not a check: the error will show at run time.

**Next:** in the scenario the `Order` object is described by an interface but the details — optional fields, `readonly`, extension, the difference between `interface` and `type` — the module did not touch. They are in the module [Objects and interfaces](../03-objects-and-interfaces/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [02 · Types and values (JavaScript)](../../../javascript/modules/02-types-and-values/overview.en.md)
- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)

## Sources

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript Handbook: Enums](https://www.typescriptlang.org/docs/handbook/enums.html)
- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
