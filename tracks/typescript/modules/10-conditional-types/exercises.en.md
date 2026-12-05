---
title: "Exercises: conditional types"
lang: en
track: typescript
kind: module
doc: exercises
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: conditional types

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 The element type

**Task:** write `Elem<T>` returning the element type of an array (or `T` if not an array). Check on `string[]` and `number`.

**Expected result:** `string` and `number`.

<details><summary>Hint</summary>

`T extends (infer E)[] ? E : T`.

</details>

<details><summary>Solution</summary>

```ts
type Elem<T> = T extends (infer E)[] ? E : T;
const a: Elem<string[]> = "x";
const b: Elem<number> = 1;
console.log(typeof a, typeof b);
```

```text
string number
```

</details>

## 2. 🟡 Your own Awaited

**Task:** write a recursive `Unwrap<T>` that removes nested `Promise`s; check on `Promise<Promise<string>>`.

**Expected result:** `string`.

<details><summary>Hint</summary>

`T extends Promise<infer U> ? Unwrap<U> : T`.

</details>

<details><summary>Solution</summary>

```ts
type Unwrap<T> = T extends Promise<infer U> ? Unwrap<U> : T;
const s: Unwrap<Promise<Promise<string>>> = "deep";
console.log(typeof s);
```

```text
string
```

</details>

## 3. 🔴 Parsing a path

**Task:** write `Params<S>` extracting parameter names from a path such as `/users/:id/posts/:postId` into the union `"id" | "postId"`.

**Expected result:** `id` and `postId`.

<details><summary>Hint</summary>

a recursive template type with `${infer _}:${infer P}/${infer Rest}`.

</details>

<details><summary>Solution</summary>

```ts
type Params<S extends string> =
  S extends `${string}:${infer P}/${infer Rest}` ? P | Params<`/${Rest}`>
  : S extends `${string}:${infer P}` ? P
  : never;

type P = Params<"/users/:id/posts/:postId">;
const a: P = "id";
const b: P = "postId";
console.log(a, b);
```

```text
id postId
```

</details>
