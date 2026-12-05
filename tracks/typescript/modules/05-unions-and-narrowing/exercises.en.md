---
title: "Exercises: unions and narrowing"
lang: en
track: typescript
kind: module
doc: exercises
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: unions and narrowing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Formatting an identifier

**Task:** write `fmt(id: string | number): string`: a number — zero-padded to 4 digits, a string — uppercased.

**Expected result:** `0042` and `AB`.

<details><summary>Hint</summary>

`typeof id === "number"`.

</details>

<details><summary>Solution</summary>

```ts
function fmt(id: string | number): string {
  return typeof id === "number" ? String(id).padStart(4, "0") : id.toUpperCase();
}
console.log(fmt(42), fmt("ab"));
```

```text
0042 AB
```

</details>

## 2. 🟡 Discriminated events

**Task:** describe the events `{ type: "click"; x: number; y: number }`, `{ type: "key"; key: string }`, `{ type: "close" }` and a function `describe(e)` with an exhaustiveness check.

**Expected result:** `click@1,2`, `key:a`, `close`.

<details><summary>Hint</summary>

`switch (e.type)` and `never` in `default`.

</details>

<details><summary>Solution</summary>

```ts
type Ev =
  | { type: "click"; x: number; y: number }
  | { type: "key"; key: string }
  | { type: "close" };

function describe(e: Ev): string {
  switch (e.type) {
    case "click": return `click@${e.x},${e.y}`;
    case "key": return `key:${e.key}`;
    case "close": return "close";
    default: {
      const unreachable: never = e;
      return unreachable;
    }
  }
}
console.log([{ type: "click", x: 1, y: 2 }, { type: "key", key: "a" }, { type: "close" }].map((e) => describe(e as Ev)).join(", "));
```

```text
click@1,2, key:a, close
```

</details>

## 3. 🔴 Result and a chain

**Task:** implement `type Result<T> = { ok: true; value: T } | { ok: false; error: string }` and a function `map<T, U>(r: Result<T>, f: (t: T) => U): Result<U>`. Apply it to a successful and a failed result.

**Expected result:** `{ ok: true, value: 6 }` and `{ ok: false, error: 'bad' }`.

<details><summary>Hint</summary>

the `r.ok` branch narrows `r`.

</details>

<details><summary>Solution</summary>

```ts
type Result<T> = { ok: true; value: T } | { ok: false; error: string };

function map<T, U>(r: Result<T>, f: (t: T) => U): Result<U> {
  return r.ok ? { ok: true, value: f(r.value) } : r;
}

console.log(map({ ok: true, value: 3 }, (n) => n * 2), map({ ok: false, error: "bad" }, (n: number) => n * 2));
```

```text
{ ok: true, value: 6 } { ok: false, error: 'bad' }
```

</details>
