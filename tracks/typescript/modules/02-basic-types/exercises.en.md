---
title: "Exercises: basic types"
lang: en
track: typescript
kind: module
doc: exercises
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: basic types

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A coordinate tuple

**Task:** describe the type `Point = [x: number, y: number]` and a function `dist(a, b)` returning the distance between points.

**Expected result:** `5`.

<details><summary>Hint</summary>

`Math.hypot`.

</details>

<details><summary>Solution</summary>

```ts
type Point = [x: number, y: number];

function dist(a: Point, b: Point): number {
  return Math.hypot(a[0] - b[0], a[1] - b[1]);
}

console.log(dist([0, 0], [3, 4]));
```

```text
5
```

</details>

## 2. 🟡 Safe parsing

**Task:** write `toNumber(x: unknown): number | undefined`: a number is returned as is, a numeric string is parsed, anything else is `undefined`.

**Expected result:** `[5, 7, undefined, undefined]`.

<details><summary>Hint</summary>

`typeof x` and `Number.isNaN`.

</details>

<details><summary>Solution</summary>

```ts
function toNumber(x: unknown): number | undefined {
  if (typeof x === "number") return x;
  if (typeof x === "string") {
    const n = Number(x);
    return Number.isNaN(n) ? undefined : n;
  }
  return undefined;
}

console.log([toNumber(5), toNumber("7"), toNumber("abc"), toNumber({})]);
```

```text
[ 5, 7, undefined, undefined ]
```

</details>

## 3. 🔴 An exhaustive check

**Task:** define `type Light = "red" | "yellow" | "green"` and a function `next(l: Light): Light` through a `switch` with a `never` branch. Show a traffic light cycle.

**Expected result:** `red -> green -> yellow -> red`.

<details><summary>Hint</summary>

the `default` branch assigns `l` to a `never` variable.

</details>

<details><summary>Solution</summary>

```ts
type Light = "red" | "yellow" | "green";

function next(l: Light): Light {
  switch (l) {
    case "red": return "green";
    case "green": return "yellow";
    case "yellow": return "red";
    default: {
      const unreachable: never = l;
      return unreachable;
    }
  }
}

let l: Light = "red";
const path: Light[] = [l];
for (let i = 0; i < 3; i++) path.push((l = next(l)));
console.log(path.join(" -> "));
```

```text
red -> green -> yellow -> red
```

</details>
