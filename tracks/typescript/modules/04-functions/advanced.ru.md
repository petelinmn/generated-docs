---
title: "Функции: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Функции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Перегрузки

```ts
function len(x: string): number;
function len(x: unknown[]): number;
function len(x: string | unknown[]): number {      // the implementation signature is hidden
  return x.length;
}
console.log(len("abc"), len([1, 2]));
```

```text
3 2
```

Первые две строки — публичные сигнатуры, третья — реализация: из внешнего кода она не видна.

```ts
function len(x: string): number;
function len(x: unknown[]): number;
function len(x: string | unknown[]): number { return x.length; }
len(5);
len(Math.random() > 0.5 ? "a" : [1]);
```

```text
snippet.ts(4,5): error TS2769: No overload matches this call.
  The last overload gave the following error.
    Argument of type 'number' is not assignable to parameter of type 'unknown[]'.
snippet.ts(5,5): error TS2769: No overload matches this call.
  The last overload gave the following error.
    Argument of type '"a" | number[]' is not assignable to parameter of type 'unknown[]'.
      Type 'string' is not assignable to type 'unknown[]'.
```

Вызов с объединением `string | unknown[]` не подходит ни под одну перегрузку, хотя реализация его принимает. Если перегрузки различаются только типом одного параметра, проще объединение или дженерик. Порядок важен: компилятор выбирает первую подходящую сигнатуру.

## Параметр this

```ts
interface Counter { count: number }

function inc(this: Counter, by = 1) {
  this.count += by;
  return this.count;
}

const c: Counter = { count: 0 };
console.log(inc.call(c, 5));
```

```text
5
```

```ts
interface Counter { count: number }
function inc(this: Counter) { return ++this.count; }
inc();
```

```text
snippet.ts(3,1): error TS2684: The 'this' context of type 'void' is not assignable to method's 'this' of type 'Counter'.
```

Параметр `this` существует только для проверки типов и в скомпилированном коде исчезает. Подробнее о привязке `this` — в [JavaScript: функции](../../../javascript/modules/04-functions/overview.ru.md).

## Дженерики в функциях

```ts
function first<T>(items: readonly T[]): T | undefined {
  return items[0];
}
const n = first([1, 2]);           // T is inferred as number
const s = first(["a"]);
console.log(n, s, first([]));

function pair<A, B>(a: A, b: B): [A, B] {
  return [a, b];
}
console.log(pair("x", 1));
```

```text
1 a undefined
[ 'x', 1 ]
```

```ts
function wrap<T = string>(v?: T): { value: T | undefined } {
  return { value: v };
}
const a = wrap();           // T falls back to string
const b = wrap(5);
console.log(a, b);
```

```text
{ value: undefined } { value: 5 }
```

Подробно — в модуле 06.

## Колбэки с несколькими типами

```ts
function map<T, U>(items: T[], fn: (item: T, index: number) => U): U[] {
  return items.map(fn);
}
console.log(map([1, 2, 3], (n, i) => `${i}:${n * 2}`));
```

```text
[ '0:2', '1:4', '2:6' ]
```

## Защитники типов и утверждения

```ts
function assertString(x: unknown): asserts x is string {
  if (typeof x !== "string") throw new TypeError("not a string");
}
function isNumber(x: unknown): x is number {
  return typeof x === "number";
}

const v: unknown = "text";
assertString(v);
console.log(v.toUpperCase());             // v is string after the assertion
const w: unknown = 7;
if (isNumber(w)) console.log(w.toFixed());
```

```text
TEXT
7
```

Функция с `x is T` возвращает `boolean` и сужает тип в ветке `if`; с `asserts x is T` — ничего не возвращает и сужает тип после вызова. Подробнее — в модуле 05.

## Функции, возвращающие never

```ts
function fail(msg: string): never {
  throw new Error(msg);
}
const x: number = Math.random() >= 0 ? 1 : fail("impossible");
console.log(x);
```

```text
1
```

## Служебные типы для функций

```ts
function f(a: number, b?: string, ...rest: boolean[]) {}
type P = Parameters<typeof f>;
type R = ReturnType<typeof f>;
const p: P = [1, "x", true, false];
const r: R = undefined;
console.log(p, r);
```

```text
[ 1, 'x', true, false ] undefined
```

```ts
function call<A extends unknown[], R>(fn: (...args: A) => R, ...args: A): R {
  return fn(...args);
}
console.log(call((a: number, b: string) => b.repeat(a), 3, "ab"));
```

```text
ababab
```

`Parameters` и `ReturnType` вычисляют типы из функции; кортеж параметров можно передавать дальше через `...args: A`. Список служебных типов — в модуле 09.

## Объект или блок в стрелочной функции

```ts
const mk = () => ({ ok: true });         // parentheses: an object literal, not a block
const bad = () => { ok: true };          // a block with a label: returns undefined
console.log(mk(), bad());
```

```text
{ ok: true } undefined
```

Без скобок `{ ok: true }` — блок с меткой, поэтому функция возвращает `undefined`, и компилятор здесь ничего не сообщает.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Function Overloads](https://www.typescriptlang.org/docs/handbook/2/functions.html#function-overloads)
- [TypeScript Handbook: Declaring this in a Function](https://www.typescriptlang.org/docs/handbook/2/functions.html#declaring-this-in-a-function)
- [TypeScript Handbook: Assertion functions](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-3-7.html#assertion-functions)
