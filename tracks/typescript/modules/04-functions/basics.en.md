---
title: "Functions: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

## What this module is about

A function is a unit of logic and its contract is the types of parameters and result. The module shows how TypeScript checks calls, how optional, default and rest parameters are described, how to set the type of a function itself to pass it as a value and what `void` means. The running example is computing the price of an order line with discounts. Value types are known from [module 02](../02-basic-types/basics.en.md), object description from [module 03](../03-objects-and-interfaces/basics.en.md); JavaScript functions (closures, arrow functions) are in the module [Functions](../../../javascript/modules/04-functions/basics.en.md).

By the end of the module the reader can:

- annotate parameters and the result and read the call errors `TS2554`/`TS2345`;
- use default, optional and rest parameters;
- describe a function type and pass functions as values;
- distinguish `void` of a function and of a callback type;
- understand when the result type is inferred and when it must be written.

## Parameters and the result

```ts
function add(a: number, b: number): number {
  return a + b;
}
const mul = (a: number, b: number) => a * b;       // the return type is inferred

console.log(add(2, 3), mul(2, 3));
```

```text
5 6
```

The number and types of arguments are checked at the call:

```ts
function add(a: number, b: number): number { return a + b; }
add(1);
add(1, 2, 3);
add("1", 2);
```

```text
snippet.ts(2,1): error TS2554: Expected 2 arguments, but got 1.
snippet.ts(3,11): error TS2554: Expected 2 arguments, but got 3.
snippet.ts(4,5): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

## Optional, default and rest parameters

```ts
function greet(name: string, greeting = "Hello", punct?: string): string {
  return `${greeting}, ${name}${punct ?? "!"}`;
}
console.log(greet("Ann"), greet("Bob", "Hi"), greet("Cy", "Yo", "?"));

function sum(...nums: number[]): number {
  return nums.reduce((a, b) => a + b, 0);
}
console.log(sum(), sum(1, 2, 3));
```

```text
Hello, Ann! Hi, Bob! Yo, Cy?
0 6
```

A parameter with a default value is automatically optional and its type is inferred from the value. An optional parameter cannot precede a required one.

## Function types

```ts
type BinaryOp = (a: number, b: number) => number;
const ops: Record<string, BinaryOp> = {
  add: (a, b) => a + b,          // parameter types come from the context
  sub: (a, b) => a - b,
};
console.log(ops.add(5, 3), ops.sub(5, 3));

function apply(op: BinaryOp, x: number, y: number) {
  return op(x, y);
}
console.log(apply(Math.max, 3, 9));
```

```text
8 2
9
```

The parameters `a` and `b` in the literal are not annotated: the types come from `BinaryOp`. Such inference is called contextual typing.

```ts
function bad(x) {
  return x;
}
const arr = [1, 2, 3].map((n) => n * 2);   // contextual typing: n is number
```

```text
snippet.ts(1,14): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

Without a context a parameter gets an implicit `any`, which `noImplicitAny` forbids.

## void

```ts
function log(msg: string): void {
  console.log(msg);
}
const r = log("hi");
console.log(r);

const callbacks: Array<() => void> = [];
callbacks.push(() => 42);          // a callback typed void may return a value
console.log(callbacks[0]());
```

```text
hi
undefined
42
```

```ts
function f(): void {
  return 42;
}
```

```text
snippet.ts(2,3): error TS2322: Type 'number' is not assignable to type 'void'.
```

A function annotated `: void` cannot return a value, but the *function type* `() => void` accepts functions with any result: the returned value is simply ignored.

## Inferring the result type

```ts
function parse(s: string) {
  if (s === "") return null;
  return Number(s);
}
const r = parse("5");                     // number | null
console.log(r === null ? "empty" : r + 1);
type R = ReturnType<typeof parse>;
const check: R = null;
console.log(check);
```

```text
6
null
```

## An analogy: an order form with fields

A function signature is an order form: it states how many fields and which, which are mandatory, which can be skipped (optional), which fill themselves in (default) and whether any number of lines can be added at the bottom (rest). The compiler is the form clerk: it refuses without waiting for the order to reach the warehouse. The result is a receipt: its format is also specified. And `void` means "no receipt, only the action itself matters".

```mermaid
flowchart LR
    C["priceLine(1999, 3, tenPercent)"] --> T{tsc: arguments match?}
    T -->|no| E[TS2554 / TS2345]
    T -->|yes| F[priceLine]
    F --> D[discount: Discount]
    D --> R[string result]
```

## A scenario: a line price with a discount

A discount is a function from cents to cents so it has its own type `Discount`. The function `priceLine` receives a price, a quantity (1 by default), a discount (by default "none") and an optional note. The file `pricing.ts` passes `tsc --strict`:

```ts
type Discount = (cents: number) => number;

const discounts: Record<string, Discount> = {
  none: (cents) => cents,
  tenPercent: (cents) => Math.round(cents * 0.9),
  fiveOff: (cents) => Math.max(0, cents - 500),
};

function priceLine(
  priceCents: number,
  qty = 1,
  discount: Discount = discounts.none,
  note?: string,
): string {
  const total = discount(priceCents * qty);
  return `${(total / 100).toFixed(2)}${note ? ` (${note})` : ""}`;
}

function sumCents(...parts: number[]): number {
  return parts.reduce((acc, p) => acc + p, 0);
}

function parseQty(text: string) {
  if (text.trim() === "") return null;
  const n = Number(text);
  return Number.isInteger(n) && n > 0 ? n : null;
}

function forEachLine(lines: string[], visit: (line: string, index: number) => void): void {
  lines.forEach(visit);
}

console.log(priceLine(1999));
console.log(priceLine(1999, 3, discounts.tenPercent));
console.log(priceLine(1999, 3, discounts.fiveOff, "promo"));
console.log(sumCents(), sumCents(1999, 500, 250));

const results = ["2", "", "x", "3"].map(parseQty);
console.log(results);

const seen: number[] = [];
forEachLine(["a", "b"], (line, i) => seen.push(i * line.length));
console.log(seen);
```

```text
19.99
53.97
54.97 (promo)
0 2749
[ 2, null, null, 3 ]
[ 0, 1 ]
```

### Walkthrough

- `type Discount = (cents: number) => number` names a function type. In the literals of `discounts` the parameter `cents` is not annotated: the type comes from `Record<string, Discount>` — this is contextual typing. Without such a context the parameter would become an implicit `any` and `strict` would reject the code (`TS7006`).
- `priceLine` has three kinds of optionality: `qty = 1` and `discount = discounts.none` set a default value (so `priceLine(1999)` prints `19.99`) and `note?` may be absent altogether (then inside it is `string | undefined` and the check `note ? ... : ""` is required). The third call passes all four arguments and adds `(promo)`.
- `sumCents(...parts: number[])` accepts any number of arguments and receives an array: `sumCents()` gives `0` and `sumCents(1999, 500, 250)` gives `2749`. A rest parameter is always last.
- The result of `parseQty` is not written, the compiler infers it: `number | null`. The output `[ 2, null, null, 3 ]` shows both cases and the calling code must handle `null` — otherwise `tsc` reports `'q' is possibly 'null'` (see "Try it yourself"). For public functions it is still better to write the result explicitly: then an internal change does not silently alter the contract.
- `visit: (line: string, index: number) => void` is a callback type. The passed arrow returns a number (`push` returns the new length) and the compiler accepts this: the returned value of a `() => void` type is ignored. So the array `seen` contains `[ 0, 1 ]` and the result of `push` is lost.

## Default arguments and `undefined`

A parameter with a default value substitutes it when the argument is not passed or equals `undefined` but not `null`. So `priceLine(5, undefined)` uses the default and `null` stays `null` (in strict mode it cannot even be passed if the parameter type is `number`). This is convenient when arguments are passed along a chain: the calling code can pass `undefined` for "not set" without repeating the default.

```ts
function priceLine(p: number, qty = 1) { return p * qty; }
console.log(priceLine(5, undefined), priceLine(5, null as any));
```

```text
5 0
```

The second call bypasses the type check with the `as any` assertion: `null` is not replaced by the default and `5 * null` equals `0`. So bypassing the check leads to a wrong result without errors.

## When to use what

| Need | Construct | Example |
|---|---|---|
| a default value | `p = value` | `qty = 1` |
| a parameter can be omitted | `p?: T` | `note?: string` |
| any number of arguments | `...p: T[]` | `...parts: number[]` |
| a function type | `(a: A) => R` | `type Discount = ...` |
| the result is not needed | `: void` | callbacks |
| "never returns" | `: never` | exception functions |
| the result is inferred | no annotation | local functions |
| a public contract | an explicit result | exported functions |

Comparison: in JavaScript the number of arguments is not checked at all, extras are dropped, missing ones become `undefined`, so a call error shows at run time. In Python similar flexibility (`*args`, default values) is checked only by external tools ([Python: functions](../../../python/modules/03-control-flow-and-functions/basics.en.md)), in C# by the compiler, as in TypeScript. A difference of TypeScript: function types are structural and any function with suitable parameters fits the type `Discount` without declaring a delegate.

## Try it yourself

1. Write `function f(a?: number, b: number)`. What does `tsc` say?
2. Take `parseQty("2")` and perform `q + 1` where `q` is the result. What does `tsc` say?
3. Pass the arrow `() => 42` to a function with a parameter `cb: () => void` and print the call result. What is printed and will the compiler let it through?

<details>
<summary>Answers</summary>

1. `error TS1016: A required parameter cannot follow an optional parameter.` Optional parameters come after mandatory ones.
2. `error TS18047: 'q' is possibly 'null'.` The result is `number | null` and `null` must be excluded by a check.
3. The compiler lets it through and `42` is printed at run time: the `void` type of a parameter means "the caller is not interested in the result" and not "there is no result". But for a function declared with `: void`, `return 42` is the error `TS2322`.

</details>

## Summary

- The compiler checks the number and types of arguments at a call.
- Parameters are mandatory, optional (`?`), default and rest (`...`); optional ones come after mandatory ones.
- A function type is written as `(a: A) => R`; context allows leaving the parameters of literals unannotated.
- `void` of a callback means "the result is ignored".
- The function result is inferred but for public functions it is better to write it explicitly.

**Next:** the result `number | null` is an example of a union of types. How to work with such values safely by checking their kinds (narrowing) is in the module [Unions and narrowing](../05-unions-and-narrowing/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [04 · Functions (JavaScript)](../../../javascript/modules/04-functions/overview.en.md)

## Sources

- [TypeScript Handbook: More on Functions](https://www.typescriptlang.org/docs/handbook/2/functions.html)
- [TypeScript Handbook: Everyday Types — Functions](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#functions)
