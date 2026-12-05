---
title: "Exercises: functions"
lang: en
track: typescript
kind: module
doc: exercises
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: functions

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A typed calculator

**Task:** describe `type Op = (a: number, b: number) => number` and a table `ops: Record<"add" | "mul", Op>`; call both.

**Expected result:** `7 12`.

<details><summary>Hint</summary>

literal parameters are inferred from `Op`.

</details>

<details><summary>Solution</summary>

```ts
type Op = (a: number, b: number) => number;
const ops: Record<"add" | "mul", Op> = {
  add: (a, b) => a + b,
  mul: (a, b) => a * b,
};
console.log(ops.add(3, 4), ops.mul(3, 4));
```

```text
7 12
```

</details>

## 2. 🟡 An overload

**Task:** write `toArray` with overloads: `string → string[]` (split by commas) and `number → number[]` (from 1 to n).

**Expected result:** `['a', 'b']` and `[1, 2, 3]`.

<details><summary>Hint</summary>

the implementation accepts `string | number`.

</details>

<details><summary>Solution</summary>

```ts
function toArray(x: string): string[];
function toArray(x: number): number[];
function toArray(x: string | number): string[] | number[] {
  return typeof x === "string" ? x.split(",") : Array.from({ length: x }, (_, i) => i + 1);
}
const a: string[] = toArray("a,b");
const b: number[] = toArray(3);
console.log(a, b);
```

```text
[ 'a', 'b' ] [ 1, 2, 3 ]
```

</details>

## 3. 🔴 A guard and an assertion

**Task:** write a guard `isStringArray(x: unknown): x is string[]` and an assertion `assertDefined<T>(x: T | undefined): asserts x is T`. Show that the types are narrowed after them.

**Expected result:** `A,B` and `5`.

<details><summary>Hint</summary>

check with `Array.isArray` and `every`.

</details>

<details><summary>Solution</summary>

```ts
function isStringArray(x: unknown): x is string[] {
  return Array.isArray(x) && x.every((i) => typeof i === "string");
}
function assertDefined<T>(x: T | undefined): asserts x is T {
  if (x === undefined) throw new Error("undefined");
}

const data: unknown = ["a", "b"];
if (isStringArray(data)) console.log(data.map((s) => s.toUpperCase()).join(","));

const maybe: number | undefined = 5;
assertDefined(maybe);
console.log(maybe.toFixed());
```

```text
A,B
5
```

</details>
