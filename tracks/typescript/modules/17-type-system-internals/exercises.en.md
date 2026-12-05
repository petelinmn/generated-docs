---
title: "Exercises: type system internals"
lang: en
track: typescript
kind: module
doc: exercises
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: type system internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 satisfies

**Task:** describe a constant `palette` with `satisfies Record<string, string | number[]>` and call an array method on the `red` member.

**Expected result:** `[ 1, 0, 0 ]`.

<details><summary>Hint</summary>

without an annotation the member's type stays `number[]`.

</details>

<details><summary>Solution</summary>

```ts
const palette = { red: [255, 0, 0], green: "#00ff00" } satisfies Record<string, string | number[]>;
console.log(palette.red.map((n) => n / 255));
```

```text
[ 1, 0, 0 ]
```

</details>

## 2. 🟡 A brand

**Task:** create a branded type `UserId` and a function `load(id: UserId)`; make sure a call with a plain string does not compile.

**Expected result:** error TS2345.

<details><summary>Hint</summary>

`string & { readonly __brand: "UserId" }`.

</details>

<details><summary>Solution</summary>

```ts
type UserId = string & { readonly __brand: "UserId" };
const mk = (s: string) => s as UserId;
function load(id: UserId) { return id; }

load(mk("u1"));
load("u1");
```

```text
snippet.ts(6,6): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

</details>

## 3. 🔴 Variance

**Task:** declare `Consumer<in T>` and make sure `Consumer<Animal>` is assignable to `Consumer<Dog>` but not the other way round.

**Expected result:** one TS2322 error.

<details><summary>Hint</summary>

the `in` annotation.

</details>

<details><summary>Solution</summary>

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }
interface Consumer<in T> { put(x: T): void }

declare const ca: Consumer<Animal>;
const cd: Consumer<Dog> = ca;
declare const dogConsumer: Consumer<Dog>;
const wrong: Consumer<Animal> = dogConsumer;
```

```text
snippet.ts(8,7): error TS2322: Type 'Consumer<Dog>' is not assignable to type 'Consumer<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

</details>
