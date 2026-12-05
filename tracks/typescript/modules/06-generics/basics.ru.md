---
title: "Дженерики: базовая теория"
lang: ru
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

# Дженерики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## Зачем дженерики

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

Параметр `T` выводится из аргумента: для `5` это `number`, для `"s"` — `string`. Сравните с `any`:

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

Функция с `any` не защищает, дженерик сохраняет тип результата.

## Ограничения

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

Без ограничения `T` может быть чем угодно, поэтому обратиться к `x.length` нельзя.

## Несколько параметров типов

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

## Дженерик-интерфейсы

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

## Дженерик-классы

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

## Значения по умолчанию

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

## Связь ключа и объекта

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [04 · Функции](../04-functions/overview.ru.md)

## Источники

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript Handbook: Keyof Type Operator](https://www.typescriptlang.org/docs/handbook/2/keyof-types.html)
