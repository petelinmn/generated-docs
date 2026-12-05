---
title: "Exercises: generics"
lang: en
track: typescript
kind: module
doc: exercises
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: generics

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A wrapper

**Task:** write `wrap<T>(value: T): { value: T }` and show that `wrap(5).value` is `number`.

**Expected result:** `6`.

<details><summary>Hint</summary>

the type is inferred.

</details>

<details><summary>Solution</summary>

```ts
function wrap<T>(value: T): { value: T } {
  return { value };
}
const n: number = wrap(5).value;
console.log(n + 1);
```

```text
6
```

</details>

## 2. 🟡 Grouping

**Task:** write `groupBy<T, K extends string>(items: T[], key: (t: T) => K): Record<K, T[]>`; group words by a length string.

**Expected result:** `{ '2': ['ab'], '3': ['abc', 'xyz'] }`.

<details><summary>Hint</summary>

`Partial<Record<K, T[]>>` inside, cast the result.

</details>

<details><summary>Solution</summary>

```ts
function groupBy<T, K extends string>(items: T[], key: (t: T) => K): Record<K, T[]> {
  const out: Partial<Record<K, T[]>> = {};
  for (const item of items) {
    (out[key(item)] ??= []).push(item);
  }
  return out as Record<K, T[]>;
}
console.log(groupBy(["abc", "ab", "xyz"], (s) => String(s.length)));
```

```text
{ '2': [ 'ab' ], '3': [ 'abc', 'xyz' ] }
```

</details>

## 3. 🔴 A typed emitter

**Task:** implement a class `Emitter<E extends Record<string, unknown>>` with methods `on(name, handler)` and `emit(name, payload)` where the payload type is determined by the event name.

**Expected result:** `hello Ann` and `3`.

<details><summary>Hint</summary>

`K extends keyof E` and `E[K]`.

</details>

<details><summary>Solution</summary>

```ts
class Emitter<E extends Record<string, unknown>> {
  private handlers: { [K in keyof E]?: Array<(p: E[K]) => void> } = {};

  on<K extends keyof E>(name: K, handler: (p: E[K]) => void): void {
    (this.handlers[name] ??= []).push(handler);
  }
  emit<K extends keyof E>(name: K, payload: E[K]): void {
    this.handlers[name]?.forEach((h) => h(payload));
  }
}

const em = new Emitter<{ greet: string; count: number }>();
em.on("greet", (s) => console.log("hello", s));
em.on("count", (n) => console.log(n + 1));
em.emit("greet", "Ann");
em.emit("count", 2);
```

```text
hello Ann
3
```

</details>
