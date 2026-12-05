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
updated: 2026-12-04
---

# Functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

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

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [04 · Functions (JavaScript)](../../../javascript/modules/04-functions/overview.en.md)

## Sources

- [TypeScript Handbook: More on Functions](https://www.typescriptlang.org/docs/handbook/2/functions.html)
- [TypeScript Handbook: Everyday Types — Functions](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#functions)
