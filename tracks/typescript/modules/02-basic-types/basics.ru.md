---
title: "Базовые типы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Базовые типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Предполагается, что окружение настроено по [модулю 01](../01-environment/overview.ru.md).

## Примитивы и аннотации

```ts
const title: string = "TypeScript";
const year: number = 2012;
const big: bigint = 9007199254740993n;
const ok: boolean = true;
const id: symbol = Symbol("id");
let maybe: string | undefined;                 // before assignment it is undefined
const inferred = 42;                           // no annotation: the compiler infers the type

console.log(typeof title, typeof year, typeof big, typeof ok, typeof id, maybe, inferred);
```

```text
string number bigint boolean symbol undefined 42
```

Аннотация нужна, когда тип нельзя вывести (параметры функций, пустые переменные). Для `const inferred = 42` тип выводится сам. Типы-обёртки `String`, `Number`, `Boolean` существуют, но использовать их как типы не следует: пишите `string`, `number`, `boolean`.

Несоответствие типа компилятор показывает как ошибку:

```ts
let count: number = 1;
count = "two";
const name: string = null;
```

```text
snippet.ts(2,1): error TS2322: Type 'string' is not assignable to type 'number'.
snippet.ts(3,7): error TS2322: Type 'null' is not assignable to type 'string'.
```

В режиме `strictNullChecks` (входит в `strict`) `null` и `undefined` не входят в другие типы.

## Массивы и кортежи

```ts
const nums: number[] = [1, 2, 3];
const names: Array<string> = ["Ann", "Bob"];       // the same type, generic syntax
const ro: readonly number[] = nums;

nums.push(4);
console.log(nums, names.length, ro[0]);
```

```text
[ 1, 2, 3, 4 ] 2 1
```

`readonly number[]` запрещает мутирующие методы:

```ts
const ro: readonly number[] = [1, 2];
ro.push(3);
const mixed: number[] = [1, "2"];
```

```text
snippet.ts(2,4): error TS2339: Property 'push' does not exist on type 'readonly number[]'.
snippet.ts(3,29): error TS2322: Type 'string' is not assignable to type 'number'.
```

Кортеж фиксирует длину и тип позиций:

```ts
const point: [number, number] = [10, 20];
const entry: [string, number] = ["age", 30];
const [x, y] = point;
const [key, value] = entry;
console.log(x + y, key, value);
```

```text
30 age 30
```

```ts
const point: [number, number] = [10, 20];
const third = point[2];
const wrong: [string, number] = [30, "age"];
```

```text
snippet.ts(2,21): error TS2493: Tuple type '[number, number]' of length '2' has no element at index '2'.
snippet.ts(3,34): error TS2322: Type 'number' is not assignable to type 'string'.
snippet.ts(3,38): error TS2322: Type 'string' is not assignable to type 'number'.
```

## any, unknown и never

- `any` — выключатель проверки: с ним доступно что угодно, и ошибки уходят в выполнение.
- `unknown` — «значение есть, но его тип неизвестен»: чтобы им пользоваться, его нужно сузить.
- `never` — тип без значений: возврат функции, которая не возвращается, и «невозможная» ветка.

```ts
function unsafe(x: any) {
  return x.toUpperCase();          // compiles: any switches checking off
}
function safe(x: unknown) {
  if (typeof x === "string") return x.toUpperCase();   // narrowed to string
  return "not a string";
}
console.log(safe("abc"), safe(1));
try {
  unsafe(1);
} catch (e) {
  console.log((e as Error).constructor.name);
}
```

```text
ABC not a string
TypeError
```

```ts
function f(x: unknown) {
  return x.length;
}
const n: number = (JSON.parse("1") as unknown);
```

```text
snippet.ts(2,10): error TS18046: 'x' is of type 'unknown'.
snippet.ts(4,7): error TS2322: Type 'unknown' is not assignable to type 'number'.
```

```ts
function fail(message: string): never {
  throw new Error(message);          // never returns normally
}

function check(x: string | number) {
  if (typeof x === "string") return "s";
  if (typeof x === "number") return "n";
  const rest: never = x;             // x has no values left here
  return rest;
}

try {
  fail("stop");
} catch (e) {
  console.log((e as Error).message, check(1));
}
```

```text
stop n
```

## Литеральные типы

```ts
type Direction = "up" | "down" | "left" | "right";
const dir: Direction = "up";

type Dice = 1 | 2 | 3 | 4 | 5 | 6;
const roll: Dice = 4;

console.log(dir, roll);
```

```text
up 4
```

```ts
type Direction = "up" | "down";
const d: Direction = "sideways";
const roll: 1 | 2 = 3;
```

```text
snippet.ts(2,7): error TS2322: Type '"sideways"' is not assignable to type 'Direction'.
snippet.ts(3,7): error TS2322: Type '3' is not assignable to type '1 | 2'.
```

## Перечисления enum

```ts
enum Color {
  Red,
  Green = 5,
  Blue,
}
console.log(Color.Red, Color.Green, Color.Blue, Color[6]);

enum Level {
  Low = "low",
  High = "high",
}
console.log(Level.High, Object.keys(Level));
```

```text
0 5 6 Blue
high [ 'Low', 'High' ]
```

Числовые перечисления нумеруются с нуля или с заданного значения и позволяют обратный поиск `Color[6]`. Строковые такого поиска не имеют. Подробности и альтернатива — в [продвинутой теории](advanced.ru.md#enum-или-объединение-литералов).

## Объекты и утверждения типов

```ts
const user: { name: string; age?: number; readonly id: number } = { name: "Ann", id: 1 };
user.name = "Anna";
console.log(user);
```

```text
{ name: 'Anna', id: 1 }
```

```ts
const user: { name: string; readonly id: number } = { name: "Ann", id: 1 };
user.id = 2;
const p: { name: string } = { name: "Ann", age: 3 };
```

```text
snippet.ts(2,6): error TS2540: Cannot assign to 'id' because it is a read-only property.
snippet.ts(3,44): error TS2353: Object literal may only specify known properties, and 'age' does not exist in type '{ name: string; }'.
```

Утверждение `as` лишь сообщает компилятору тип; во время выполнения оно ничего не проверяет:

```ts
const raw: unknown = JSON.parse('{"a": 1}');
const a = raw as { a: number };                 // an assertion: you promise, the compiler believes
const wrong = raw as { b: string };             // also accepted: nothing is checked at runtime
console.log(a.a, wrong.b);
```

```text
1 undefined
```

```ts
const n = 5 as string;
```

```text
snippet.ts(1,11): error TS2352: Conversion of type 'number' to type 'string' may be a mistake because neither type sufficiently overlaps with the other. If this was intentional, convert the expression to 'unknown' first.
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [02 · Типы и значения (JavaScript)](../../../javascript/modules/02-types-and-values/overview.ru.md)
- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)

## Источники

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript Handbook: Enums](https://www.typescriptlang.org/docs/handbook/enums.html)
- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
