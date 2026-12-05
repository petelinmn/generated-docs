---
title: "Generics: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Generics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15.

## Why generics

```ts
function identity<T>(x: T): T {
  return x;
}
const a = identity(5);              // T inferred as number
const b = identity("s");            // T inferred as string
const c = identity<boolean>(true);  // T given explicitly
console.log(a, b, c);
```

```text
5 s true
```

The parameter `T` is inferred from the argument: for `5` it is `number`, for `"s"` — `string`. Compare with `any`:

```ts
function idAny(x: any): any { return x; }
function idGen<T>(x: T): T { return x; }

const r1 = idAny("text");
const r2 = idGen("text");
console.log(r1.nonexistent === undefined);   // any: compiles, no check
console.log(r2.toUpperCase());               // string: checked
```

```text
true
TEXT
```

```ts
function idGen<T>(x: T): T { return x; }
const r2 = idGen("text");
r2.nonexistent;
```

```text
snippet.ts(3,4): error TS2339: Property 'nonexistent' does not exist on type '"text"'.
```

A function with `any` does not protect, a generic keeps the result type.

## Constraints

```ts
interface HasLength { length: number }

function longest<T extends HasLength>(a: T, b: T): T {
  return a.length >= b.length ? a : b;
}
console.log(longest("abc", "de"), longest([1, 2, 3], [1]));
```

```text
abc [ 1, 2, 3 ]
```

```ts
interface HasLength { length: number }
function longest<T extends HasLength>(a: T, b: T): T { return a.length >= b.length ? a : b; }
longest(10, 20);
function bad<T>(x: T) { return x.length; }
```

```text
snippet.ts(3,9): error TS2345: Argument of type 'number' is not assignable to parameter of type 'HasLength'.
snippet.ts(4,34): error TS2339: Property 'length' does not exist on type 'T'.
```

Without a constraint `T` can be anything, so `x.length` cannot be accessed.

## Several type parameters

```ts
function pair<A, B>(a: A, b: B): [A, B] {
  return [a, b];
}
const p = pair("x", 1);                  // [string, number]
console.log(p);

function mapObj<T, U>(o: Record<string, T>, f: (v: T) => U): Record<string, U> {
  return Object.fromEntries(Object.entries(o).map(([k, v]) => [k, f(v)]));
}
console.log(mapObj({ a: 1, b: 2 }, (n) => n * 10));
```

```text
[ 'x', 1 ]
{ a: 10, b: 20 }
```

## Generic interfaces

```ts
interface Box<T> {
  value: T;
  map<U>(f: (v: T) => U): Box<U>;
}

function box<T>(value: T): Box<T> {
  return { value, map: (f) => box(f(value)) };
}
console.log(box(2).map((n) => n + 1).map(String).value);
```

```text
3
```

## Generic classes

```ts
class Stack<T> {
  private items: T[] = [];
  push(x: T): void { this.items.push(x); }
  pop(): T | undefined { return this.items.pop(); }
  get size(): number { return this.items.length; }
}

const s = new Stack<number>();
s.push(1); s.push(2);
console.log(s.pop(), s.size);
```

```text
2 1
```

```ts
class Stack<T> {
  private items: T[] = [];
  push(x: T): void { this.items.push(x); }
}
const s = new Stack<number>();
s.push("a");
```

```text
snippet.ts(6,8): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

## Default values

```ts
interface Response<T = unknown, E = Error> {
  data?: T;
  error?: E;
}
const a: Response = { data: 1 };                 // T = unknown
const b: Response<string> = { data: "ok" };      // E = Error
const c: Response<number, string> = { error: "bad" };
console.log(a, b, c);
```

```text
{ data: 1 } { data: 'ok' } { error: 'bad' }
```

## Linking a key and an object

```ts
function get<T, K extends keyof T>(obj: T, key: K): T[K] {
  return obj[key];
}
const user = { id: 1, name: "Ann" };
const name: string = get(user, "name");
const id: number = get(user, "id");
console.log(name, id);
```

```text
Ann 1
```

```ts
function get<T, K extends keyof T>(obj: T, key: K): T[K] { return obj[key]; }
get({ id: 1 }, "name");
```

```text
snippet.ts(2,16): error TS2345: Argument of type '"name"' is not assignable to parameter of type '"id"'.
```

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [04 · Functions](../04-functions/overview.en.md)

## Sources

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript Handbook: Keyof Type Operator](https://www.typescriptlang.org/docs/handbook/2/keyof-types.html)
