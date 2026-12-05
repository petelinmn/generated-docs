---
title: "Объединения и сужение типов: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Объединения и сужение типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## Объединения

```ts
type Id = string | number;

function show(id: Id) {
  // only members common to both types are available without narrowing
  console.log(id.toString());
}
show(1);
show("a1");
```

```text
1
a1
```

```ts
type Id = string | number;
function f(id: Id) {
  return id.toUpperCase();
}
```

```text
snippet.ts(3,13): error TS2339: Property 'toUpperCase' does not exist on type 'Id'.
  Property 'toUpperCase' does not exist on type 'number'.
```

Пока тип не сужен, доступны только свойства, общие для всех вариантов: `toString` есть у обоих, `toUpperCase` — только у `string`.

## Сужение через typeof

```ts
function pad(x: string | number): string {
  if (typeof x === "number") {
    return x.toFixed(1).padStart(6);     // x is number here
  }
  return x.padEnd(6);                    // x is string here
}
console.log(JSON.stringify([pad(3), pad("ab")]));
```

```text
["   3.0","ab    "]
```

## Сужение по truthiness и равенству

```ts
function len(s: string | null | undefined): number {
  if (s) return s.length;                // truthiness removes null and undefined (and "")
  return 0;
}
function eq(x: string | number, y: string | boolean) {
  if (x === y) {                         // equality narrows both to string
    return x.toUpperCase();
  }
  return "different";
}
console.log(len("abc"), len(""), len(null), eq("a", "a"), eq(1, "1"));
```

```text
3 0 0 A different
```

Проверка `if (s)` отсекает `null`, `undefined` и пустую строку. Сравнение `x === y` сужает оба операнда до общего типа. Для проверки обоих «пустых» значений удобно `x == null`:

```ts
function f(x: string | null | undefined) {
  if (x == null) return "nullish";     // == null covers both null and undefined
  return x.toUpperCase();
}
console.log(f(null), f(undefined), f("a"));
```

```text
nullish nullish A
```

## Сужение через instanceof и in

```ts
function describe(e: Error | string | Date): string {
  if (e instanceof Error) return `error: ${e.message}`;
  if (e instanceof Date) return `date: ${e.getUTCFullYear()}`;
  return `text: ${e}`;
}
console.log(describe(new Error("x")), describe(new Date(0)), describe("hi"));
```

```text
error: x date: 1970 text: hi
```

```ts
type Fish = { swim(): string };
type Bird = { fly(): string };

function move(a: Fish | Bird): string {
  return "swim" in a ? a.swim() : a.fly();
}
console.log(move({ swim: () => "swims" }), move({ fly: () => "flies" }));
```

```text
swims flies
```

## Размеченные объединения

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rect"; width: number; height: number };

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.round(Math.PI * s.radius ** 2);
    case "rect": return s.width * s.height;
  }
}
console.log(area({ kind: "circle", radius: 2 }), area({ kind: "rect", width: 3, height: 4 }));
```

```text
13 12
```

Поле `kind` — «метка»: по нему `switch` определяет вариант, и в каждой ветке доступны поля именно этого варианта. Подробности и исчерпывающая проверка — в [продвинутой теории](advanced.ru.md#проверка-исчерпывающести).

## Пересечения

```ts
type Named = { name: string };
type Aged = { age: number };
type Person = Named & Aged;

const p: Person = { name: "Ann", age: 30 };
console.log(p);

type Impossible = string & number;
declare const x: Impossible;
const never1: never = x;
console.log(typeof never1);
```

```ts
type Named = { name: string };
type Aged = { age: number };
const p: Named & Aged = { name: "Ann" };
```

```text
snippet.ts(3,7): error TS2322: Type '{ name: string; }' is not assignable to type 'Named & Aged'.
  Property 'age' is missing in type '{ name: string; }' but required in type 'Aged'.
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [02 · Базовые типы](../02-basic-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript Handbook: Everyday Types — Union Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#union-types)
- [TypeScript Handbook: Object Types — Intersection Types](https://www.typescriptlang.org/docs/handbook/2/objects.html#intersection-types)
