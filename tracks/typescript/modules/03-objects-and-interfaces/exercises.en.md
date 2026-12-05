---
title: "Exercises: objects and interfaces"
lang: en
track: typescript
kind: module
doc: exercises
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: objects and interfaces

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A product interface

**Task:** describe `interface Product { id: number; title: string; price: number; tags?: string[] }` and a function `total(items)` that sums the prices.

**Expected result:** `30`.

<details><summary>Hint</summary>

`reduce`.

</details>

<details><summary>Solution</summary>

```ts
interface Product { id: number; title: string; price: number; tags?: string[] }

function total(items: readonly Product[]): number {
  return items.reduce((sum, p) => sum + p.price, 0);
}

console.log(total([{ id: 1, title: "a", price: 10 }, { id: 2, title: "b", price: 20, tags: ["x"] }]));
```

```text
30
```

</details>

## 2. 🟡 Extending an interface

**Task:** create `interface Entity { id: number }`, `interface Timestamped { createdAt: Date }` and a `Post` that extends both and adds `title`. Write `describe(p: Post)`.

**Expected result:** `#1 Hello (1970-01-01)`.

<details><summary>Hint</summary>

`interface Post extends Entity, Timestamped`.

</details>

<details><summary>Solution</summary>

```ts
interface Entity { id: number }
interface Timestamped { createdAt: Date }
interface Post extends Entity, Timestamped { title: string }

function describe(p: Post): string {
  return `#${p.id} ${p.title} (${p.createdAt.toISOString().slice(0, 10)})`;
}

console.log(describe({ id: 1, title: "Hello", createdAt: new Date(0) }));
```

```text
#1 Hello (1970-01-01)
```

</details>

## 3. 🔴 Type-safe access

**Task:** write `pluck<T, K extends keyof T>(items: T[], key: K): T[K][]`. Show that for `{ id: number; name: string }` the result for key `name` is `string[]`.

**Expected result:** `['Ann', 'Bob']`.

<details><summary>Hint</summary>

`items.map((i) => i[key])`.

</details>

<details><summary>Solution</summary>

```ts
function pluck<T, K extends keyof T>(items: T[], key: K): T[K][] {
  return items.map((i) => i[key]);
}

const people = [{ id: 1, name: "Ann" }, { id: 2, name: "Bob" }];
const names: string[] = pluck(people, "name");
console.log(names);
```

```text
[ 'Ann', 'Bob' ]
```

</details>
