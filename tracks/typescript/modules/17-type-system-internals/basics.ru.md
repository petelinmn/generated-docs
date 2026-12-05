---
title: "Устройство системы типов: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Устройство системы типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы сверяются помощником `Equal`/`Expect`: при несовпадении пример не скомпилируется.

## Структурная совместимость

Значение подходит, если у него есть все нужные члены. Имя класса или интерфейса не имеет значения, лишние члены допустимы:

```ts
interface Point { x: number; y: number }
class P3 { constructor(public x: number, public y: number, public z: number) {} }

const p: Point = new P3(1, 2, 3);            // structural: the extra member z does not matter
console.log(p.x + p.y);
```

```text
3
```

Исключение — «свежий» литерал объекта: для него действует проверка избыточных свойств. Тот же объект через переменную проверку проходит:

```ts
interface Point { x: number; y: number }

const a: Point = { x: 1, y: 2, z: 3 };       // a fresh literal: excess property check
const o = { x: 1, y: 2, z: 3 };
const b: Point = o;                          // a variable: no check
console.log(b);
```

```text
snippet.ts(3,32): error TS2353: Object literal may only specify known properties, and 'z' does not exist in type 'Point'.
```

## Расширение литералов

`let` расширяет тип литерала до примитива, `const` сохраняет точный тип, а массив из разных значений получает объединение:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
let a = "x";
const b = "x";
let c = [1, "a"];
const d = { n: 1 } as const;
type _1 = Expect<Equal<typeof a, string>>;
type _2 = Expect<Equal<typeof b, "x">>;
type _3 = Expect<Equal<typeof c, (string | number)[]>>;
type _4 = Expect<Equal<typeof d, { readonly n: 1 }>>;
console.log(a, b, c, d);
```

```text
x x [ 1, 'a' ] { n: 1 }
```

## Подтипы и особые типы

Литерал — подтип своего примитива, но не наоборот:

```ts
let a: "x" = "x";
let b: string = a;                           // a literal is a subtype of string
let c: "x" = b;                              // the other way round is not allowed
```

```text
snippet.ts(3,5): error TS2322: Type 'string' is not assignable to type '"x"'.
```

`unknown` присваивается только `unknown` и `any`; всё остальное требует сужения:

```ts
declare const u: unknown;
const s: string = u;
```

```text
snippet.ts(2,7): error TS2322: Type 'unknown' is not assignable to type 'string'.
```

`never` присваивается чему угодно, потому что значения такого типа не существует:

```ts
declare const n: never;
const s: string = n;                         // never is assignable to everything
const x: number = n;
export { s, x };
```

## satisfies

`satisfies` проверяет выражение на соответствие типу, но сохраняет его собственный тип. Аннотация, напротив, расширяет тип до объявленного (`palette.red.map` в конце недоступен):

```ts
type Colors = Record<string, string | number[]>;

const palette = { red: [255, 0, 0], green: "#00ff00" } satisfies Colors;
console.log(palette.red.map((n) => n / 255), palette.green.toUpperCase());

const widened: Colors = { red: [255, 0, 0], green: "#00ff00" };
console.log(widened.red.map);
```

```text
snippet.ts(7,25): error TS2339: Property 'map' does not exist on type 'string | number[]'.
  Property 'map' does not exist on type 'string'.
```

`satisfies` ловит и опечатки в ключах:

```ts
type Config = { host: string; port: number };
const c = { host: "x", prot: 80 } satisfies Config;
```

```text
snippet.ts(2,24): error TS2353: Object literal may only specify known properties, and 'prot' does not exist in type 'Config'.
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)

## Источники

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript 4.9: the satisfies operator](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html)
