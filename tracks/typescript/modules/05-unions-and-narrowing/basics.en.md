---
title: "Unions and narrowing: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Unions and narrowing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

## What this module is about

The result of an operation in a real program is seldom single: a payment goes through, is declined or fails with an error and a value comes as a string, a number or `null`. A union type describes such "or" cases and narrowing is the checks after which the compiler understands which variant is in front of it. The running example is the result of paying for an order. Literal types and `unknown` were covered in [module 02](../02-basic-types/basics.en.md), objects in [module 03](../03-objects-and-interfaces/basics.en.md), functions in [module 04](../04-functions/basics.en.md) where the result `number | null` has already appeared.

By the end of the module the reader can:

- describe "one of the variants" values with a union `A | B`;
- narrow a type with checks `typeof`, `instanceof`, `in`, equality and truthiness;
- build discriminated unions and handle them through `switch`;
- find forgotten variants with `never`;
- tell a union `|` from an intersection `&`.

## Unions

```ts
type Id = string | number;

function show(id: Id) {
  // only members common to both types are available without narrowing
  console.log(id.toString());
}
show(1);
show("a1");
```

```text
1
a1
```

```ts
type Id = string | number;
function f(id: Id) {
  return id.toUpperCase();
}
```

```text
snippet.ts(3,13): error TS2339: Property 'toUpperCase' does not exist on type 'Id'.
  Property 'toUpperCase' does not exist on type 'number'.
```

Until the type is narrowed, only properties common to all variants are available: `toString` exists on both, `toUpperCase` only on `string`.

## Narrowing with typeof

```ts
function pad(x: string | number): string {
  if (typeof x === "number") {
    return x.toFixed(1).padStart(6);     // x is number here
  }
  return x.padEnd(6);                    // x is string here
}
console.log(JSON.stringify([pad(3), pad("ab")]));
```

```text
["   3.0","ab    "]
```

## Narrowing by truthiness and equality

```ts
function len(s: string | null | undefined): number {
  if (s) return s.length;                // truthiness removes null and undefined (and "")
  return 0;
}
function eq(x: string | number, y: string | boolean) {
  if (x === y) {                         // equality narrows both to string
    return x.toUpperCase();
  }
  return "different";
}
console.log(len("abc"), len(""), len(null), eq("a", "a"), eq(1, "1"));
```

```text
3 0 0 A different
```

The check `if (s)` removes `null`, `undefined` and the empty string. The comparison `x === y` narrows both operands to the common type. To check both "empty" values `x == null` is handy:

```ts
function f(x: string | null | undefined) {
  if (x == null) return "nullish";     // == null covers both null and undefined
  return x.toUpperCase();
}
console.log(f(null), f(undefined), f("a"));
```

```text
nullish nullish A
```

## Narrowing with instanceof and in

```ts
function describe(e: Error | string | Date): string {
  if (e instanceof Error) return `error: ${e.message}`;
  if (e instanceof Date) return `date: ${e.getUTCFullYear()}`;
  return `text: ${e}`;
}
console.log(describe(new Error("x")), describe(new Date(0)), describe("hi"));
```

```text
error: x date: 1970 text: hi
```

```ts
type Fish = { swim(): string };
type Bird = { fly(): string };

function move(a: Fish | Bird): string {
  return "swim" in a ? a.swim() : a.fly();
}
console.log(move({ swim: () => "swims" }), move({ fly: () => "flies" }));
```

```text
swims flies
```

## Discriminated unions

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rect"; width: number; height: number };

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.round(Math.PI * s.radius ** 2);
    case "rect": return s.width * s.height;
  }
}
console.log(area({ kind: "circle", radius: 2 }), area({ kind: "rect", width: 3, height: 4 }));
```

```text
13 12
```

The `kind` field is the "tag": `switch` determines the variant by it, and in each branch the fields of exactly that variant are available. Details and the exhaustiveness check are in the [advanced theory](advanced.en.md#exhaustiveness-check).

## Intersections

```ts
type Named = { name: string };
type Aged = { age: number };
type Person = Named & Aged;

const p: Person = { name: "Ann", age: 30 };
console.log(p);

type Impossible = string & number;
declare const x: Impossible;
const never1: never = x;
console.log(typeof never1);
```

```ts
type Named = { name: string };
type Aged = { age: number };
const p: Named & Aged = { name: "Ann" };
```

```text
snippet.ts(3,7): error TS2322: Type '{ name: string; }' is not assignable to type 'Named & Aged'.
  Property 'age' is missing in type '{ name: string; }' but required in type 'Aged'.
```

## An analogy: a station board and a ticket

A union is a cell that holds one of several kinds of things: a letter, a parcel or a notification. Until you look inside you can only do what suits any item (weigh it). Narrowing is looking inside: having read the label on the envelope (the `kind` field) you know what is inside and can do what is needed for this very item. A discriminated union is when the label is mandatory on every item; `never` is a check at the end of the shift that no unchecked cell remains.

```mermaid
flowchart TD
    R[PaymentResult] --> K{result.kind}
    K -->|paid| P[receiptId, cents]
    K -->|declined| D[reason]
    K -->|failed| F[error]
    K -->|anything else| N[never: compile-time guard]
```

## A scenario: a payment result and value handling

The payment gateway returns one of three variants — `paid`, `declined`, `failed` — so the result is described by a discriminated union on the field `kind`. Around it are three small narrowing tasks: parsing an amount that came as a number or a string, a discount label where 0 is a valid value and parsing an error of an unknown kind. The file `payment.ts` passes `tsc --strict`:

```ts
type PaymentResult =
  | { kind: "paid"; receiptId: string; cents: number }
  | { kind: "declined"; reason: string }
  | { kind: "failed"; error: Error };

function describe(result: PaymentResult): string {
  switch (result.kind) {
    case "paid":
      return `paid ${(result.cents / 100).toFixed(2)}, receipt ${result.receiptId}`;
    case "declined":
      return `declined: ${result.reason}`;
    case "failed":
      return `failed: ${result.error.message}`;
    default: {
      const unreachable: never = result;
      return unreachable;
    }
  }
}

function toCents(amount: string | number): number {
  if (typeof amount === "number") return Math.round(amount * 100);
  return Math.round(Number(amount.replace(",", ".")) * 100);
}

function discountLabel(percent: number | null | undefined): string {
  if (percent == null) return "no discount info";
  return percent === 0 ? "no discount" : `${percent}% off`;
}

function discountLabelWrong(percent: number | null | undefined): string {
  if (!percent) return "no discount info";
  return `${percent}% off`;
}

const results: PaymentResult[] = [
  { kind: "paid", receiptId: "R-17", cents: toCents("19,99") },
  { kind: "declined", reason: "insufficient funds" },
  { kind: "failed", error: new TypeError("gateway timeout") },
];
for (const r of results) console.log(describe(r));

console.log(toCents(5.5), toCents("5.5"));
console.log(discountLabel(0), "|", discountLabelWrong(0), "|", discountLabel(undefined));

function errorText(e: unknown): string {
  if (e instanceof Error) return `${e.name}: ${e.message}`;
  if (typeof e === "object" && e !== null && "code" in e) return `code ${String(e.code)}`;
  return String(e);
}
console.log(errorText(new RangeError("bad")), errorText({ code: 42 }), errorText("boom"));
```

```text
paid 19.99, receipt R-17
declined: insufficient funds
failed: gateway timeout
550 550
no discount | no discount info | no discount info
RangeError: bad code 42 boom
```

### Walkthrough

- In `describe` each `case` narrows `result` to its variant: in the `"paid"` branch `receiptId` and `cents` are available, in `"declined"` — `reason`. Accessing `reason` outside such a check is the error `TS2339: Property 'reason' does not exist on type ...`. The `default` branch assigns `result` to the type `never`: if a fourth variant is added and the branch forgotten, `tsc` will not let the code build.
- `toCents` narrows `amount` through `typeof`: after `typeof amount === "number"` it is a number in the `if` and below it is already a `string` so `replace` is available. The line `550 550` shows both branches: `5.5` and `"5.5"` gave the same result; the comma in `"19,99"` is replaced with a dot (`19.99` in the first line).
- The line `no discount | no discount info | no discount info` shows the truthiness trap. `discountLabel` checks `percent == null` (that is `null` and `undefined`) and `0` remains a valid number and gives `no discount`. `discountLabelWrong` writes `!percent`, which is true for `0`, for `""` and for `NaN`: a 0% discount is wrongly considered missing data. The compiler does not see such a logical error.
- `errorText` receives `unknown` (as a value in `catch`, [module 02](../02-basic-types/basics.en.md)). `instanceof Error` narrows to `Error` and opens `name` and `message`; the check `typeof e === "object" && e !== null && "code" in e` narrows to an object with the property `code` (the `in` operator). The rest is turned into a string. This is what safe handling of unpredictable values looks like: not a single `as`.

## An intersection: "and", not "or"

The `&` operator combines requirements: a value must satisfy both types at once. `Named & Aged` is an object with `name` and `age`; an intersection of incompatible primitives `string & number` gives `never` — there are no values. Confusion with a union is common: `A | B` widens the set of allowed values (more variants, fewer available properties) while `A & B` narrows it (fewer values, more properties). An intersection most often builds an object from parts, for example `Product & { stock: number }`, and in the scenario of this module all the "or" cases are expressed with a union.

## When to use what

| What is checked | Construct | What it gives |
|---|---|---|
| a primitive | `typeof x === "string"` | `string` in the branch |
| a class instance | `x instanceof Date` | `Date` in the branch |
| presence of a property | `"swim" in x` | the variant with this property |
| `null`/`undefined` | `x == null`, `x != null` | excludes both |
| a union variant | `x.kind === "paid"` | the whole variant |
| "truthiness" | `if (x)` | careful: `0`, `""`, `NaN` are also falsy |
| completeness | `const _: never = x` | an error for a forgotten variant |

Comparison: discriminated unions are an analogue of algebraic data types: an `enum` with data in Rust ([Rust](../../../rust/overview.en.md)), a `sealed` hierarchy in Kotlin, a `record` with matching in C#. An alternative is exceptions for errors: they are not visible in a function signature while a union result forces the caller to handle each case. For expected failures (a payment declined) a result is preferable, for unexpected ones (the network went down) an exception.

## Try it yourself

1. Access `result.reason` in a function that accepts `PaymentResult` without checking `kind`. What does `tsc` say?
2. Remove the `"failed"` branch from the `switch`. What happens at compilation?
3. Filter a `(number | null)[]` through `.filter((x) => x !== null)` and sum the result into a `number`. Will `tsc` give an error?

<details>
<summary>Answers</summary>

1. `error TS2339: Property 'reason' does not exist on type 'R'` (with a note that the variant `paid` does not have it): only `kind` is accessible in common.
2. The `default` branch gets `{ kind: "failed"; ... }` instead of `never` and `tsc` reports `TS2322: Type '{ kind: "failed"; error: Error; }' is not assignable to type 'never'`: the code will not build until the variant is handled.
3. No: since TypeScript 5.5 the compiler infers a type predicate for such an arrow so `filter` returns `number[]`. For more complex conditions the predicate is still written by hand: `(x): x is number => ...`.

</details>

## Summary

- A union `A | B` is a value of one of the types; without narrowing only what is common is available.
- Narrowing is done by `typeof`, `instanceof`, `in`, equality, `== null` and a label check.
- A discriminated union with a `kind` field and `switch` is the main way to model results and states.
- `never` in the `default` branch turns a forgotten variant into a compile error.
- The check `if (x)` rejects both `0` and `""`; for `null`/`undefined` `x == null` is more precise.

**Next:** the function `describe` works only with `PaymentResult` and how to write a function that works with any type and keeps the link between input and output is in the module [Generics](../06-generics/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [02 · Basic types](../02-basic-types/overview.en.md)

## Sources

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript Handbook: Everyday Types — Union Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#union-types)
- [TypeScript Handbook: Object Types — Intersection Types](https://www.typescriptlang.org/docs/handbook/2/objects.html#intersection-types)
