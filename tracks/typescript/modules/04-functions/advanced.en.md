---
title: "Functions: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Functions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## Overloads

```ts
function len(x: string): number;
function len(x: unknown[]): number;
function len(x: string | unknown[]): number {      // the implementation signature is hidden
  return x.length;
}
console.log(len("abc"), len([1, 2]));
```

```text
3 2
```

The first two lines are public signatures, the third is the implementation: it is not visible from outside code.

```ts
function len(x: string): number;
function len(x: unknown[]): number;
function len(x: string | unknown[]): number { return x.length; }
len(5);
len(Math.random() > 0.5 ? "a" : [1]);
```

```text
snippet.ts(4,5): error TS2769: No overload matches this call.
  The last overload gave the following error.
    Argument of type 'number' is not assignable to parameter of type 'unknown[]'.
snippet.ts(5,5): error TS2769: No overload matches this call.
  The last overload gave the following error.
    Argument of type '"a" | number[]' is not assignable to parameter of type 'unknown[]'.
      Type 'string' is not assignable to type 'unknown[]'.
```

A call with the union `string | unknown[]` fits no overload although the implementation accepts it. If overloads differ only in the type of one parameter, a union or a generic is simpler. Order matters: the compiler picks the first matching signature.

## The this parameter

```ts
interface Counter { count: number }

function inc(this: Counter, by = 1) {
  this.count += by;
  return this.count;
}

const c: Counter = { count: 0 };
console.log(inc.call(c, 5));
```

```text
5
```

```ts
interface Counter { count: number }
function inc(this: Counter) { return ++this.count; }
inc();
```

```text
snippet.ts(3,1): error TS2684: The 'this' context of type 'void' is not assignable to method's 'this' of type 'Counter'.
```

The `this` parameter exists only for type checking and disappears in compiled code. More on `this` binding is in [JavaScript: functions](../../../javascript/modules/04-functions/overview.en.md).

## Generics in functions

```ts
function first<T>(items: readonly T[]): T | undefined {
  return items[0];
}
const n = first([1, 2]);           // T is inferred as number
const s = first(["a"]);
console.log(n, s, first([]));

function pair<A, B>(a: A, b: B): [A, B] {
  return [a, b];
}
console.log(pair("x", 1));
```

```text
1 a undefined
[ 'x', 1 ]
```

```ts
function wrap<T = string>(v?: T): { value: T | undefined } {
  return { value: v };
}
const a = wrap();           // T falls back to string
const b = wrap(5);
console.log(a, b);
```

```text
{ value: undefined } { value: 5 }
```

In detail — in module 06.

## Callbacks with several types

```ts
function map<T, U>(items: T[], fn: (item: T, index: number) => U): U[] {
  return items.map(fn);
}
console.log(map([1, 2, 3], (n, i) => `${i}:${n * 2}`));
```

```text
[ '0:2', '1:4', '2:6' ]
```

## Type guards and assertions

```ts
function assertString(x: unknown): asserts x is string {
  if (typeof x !== "string") throw new TypeError("not a string");
}
function isNumber(x: unknown): x is number {
  return typeof x === "number";
}

const v: unknown = "text";
assertString(v);
console.log(v.toUpperCase());             // v is string after the assertion
const w: unknown = 7;
if (isNumber(w)) console.log(w.toFixed());
```

```text
TEXT
7
```

A function with `x is T` returns `boolean` and narrows the type in an `if` branch; with `asserts x is T` it returns nothing and narrows the type after the call. More in module 05.

## Functions that return never

```ts
function fail(msg: string): never {
  throw new Error(msg);
}
const x: number = Math.random() >= 0 ? 1 : fail("impossible");
console.log(x);
```

```text
1
```

## Utility types for functions

```ts
function f(a: number, b?: string, ...rest: boolean[]) {}
type P = Parameters<typeof f>;
type R = ReturnType<typeof f>;
const p: P = [1, "x", true, false];
const r: R = undefined;
console.log(p, r);
```

```text
[ 1, 'x', true, false ] undefined
```

```ts
function call<A extends unknown[], R>(fn: (...args: A) => R, ...args: A): R {
  return fn(...args);
}
console.log(call((a: number, b: string) => b.repeat(a), 3, "ab"));
```

```text
ababab
```

`Parameters` and `ReturnType` compute types from a function; the parameter tuple can be passed on with `...args: A`. The list of utility types is in module 09.

## An object or a block in an arrow function

```ts
const mk = () => ({ ok: true });         // parentheses: an object literal, not a block
const bad = () => { ok: true };          // a block with a label: returns undefined
console.log(mk(), bad());
```

```text
{ ok: true } undefined
```

Without parentheses `{ ok: true }` is a block with a label, so the function returns `undefined` and the compiler reports nothing here.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)

## Sources

- [TypeScript Handbook: Function Overloads](https://www.typescriptlang.org/docs/handbook/2/functions.html#function-overloads)
- [TypeScript Handbook: Declaring this in a Function](https://www.typescriptlang.org/docs/handbook/2/functions.html#declaring-this-in-a-function)
- [TypeScript Handbook: Assertion functions](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-3-7.html#assertion-functions)
