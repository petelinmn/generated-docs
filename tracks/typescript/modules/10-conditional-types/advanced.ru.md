---
title: "Условные типы и infer: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Условные типы и infer: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Условные типы в сигнатурах функций

```ts
type Result<T> = T extends Error ? { ok: false; error: T } : { ok: true; value: T };

function wrap<T>(x: T): Result<T> {
  return (x instanceof Error ? { ok: false, error: x } : { ok: true, value: x }) as Result<T>;
}
const a = wrap(5);
const b = wrap(new Error("boom"));
console.log(a, b.ok);
```

```text
{ ok: true, value: 5 } false
```

```ts
type Result<T> = T extends Error ? { ok: false; error: T } : { ok: true; value: T };
function wrap<T>(x: T): Result<T> {
  return x instanceof Error ? { ok: false, error: x } : { ok: true, value: x };
}
```

```text
snippet.ts(3,31): error TS2322: Type '{ ok: false; error: T & Error; }' is not assignable to type 'Result<T>'.
snippet.ts(3,57): error TS2322: Type '{ ok: true; value: T; }' is not assignable to type 'Result<T>'.
```

Внутри тела дженерик-функции `Result<T>` остаётся неразрешённым: компилятор не знает, какая ветка выбрана, и не сужает его по `instanceof`. Поэтому нужно приведение `as Result<T>` (либо перегрузки).

```ts
function f<T>(x: T): T extends string ? number : boolean {
  return typeof x === "string" ? 1 : false;
}
```

```text
snippet.ts(2,34): error TS2322: Type '1' is not assignable to type 'T extends string ? number : boolean'.
snippet.ts(2,38): error TS2322: Type 'false' is not assignable to type 'T extends string ? number : boolean'.
```

```ts
function f<T>(x: T): T extends string ? number : boolean {
  return (typeof x === "string" ? 1 : false) as T extends string ? number : boolean;
}
const a: number = f("s");
const b: boolean = f(1);
console.log(a, b);
```

```text
1 false
```

Для вызывающего кода тип уже разрешён: `f("s")` — `number`, `f(1)` — `boolean`.

## Фильтрация ключей

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type NonFunctionKeys<T> = { [K in keyof T]: T[K] extends (...a: any[]) => any ? never : K }[keyof T];
type OnlyData<T> = Pick<T, NonFunctionKeys<T>>;

interface Account { id: number; owner: string; deposit(n: number): void }
type Data = OnlyData<Account>;
type _1 = Expect<Equal<Data, { id: number; owner: string }>>;
const d: Data = { id: 1, owner: "Ann" };
console.log(d);
```

```text
{ id: 1, owner: 'Ann' }
```

Условный тип внутри отображаемого типа превращает ненужные ключи в `never`, а индексация `[keyof T]` собирает оставшиеся.

## infer с ограничением и в шаблонах

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type FirstNum<T> = T extends [infer H extends number, ...unknown[]] ? H : never;
type _1 = Expect<Equal<FirstNum<[1, "a"]>, 1>>;
type _2 = Expect<Equal<FirstNum<["a", 1]>, never>>;

type ParseInt<S> = S extends `${infer N extends number}` ? N : never;
type _3 = Expect<Equal<ParseInt<"42">, 42>>;
type _4 = Expect<Equal<ParseInt<"x">, never>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string> = S extends `${infer H},${infer T}` ? [H, ...Split<T>] : [S];
type _1 = Expect<Equal<Split<"a,b,c">, ["a", "b", "c"]>>;

type Trim<S extends string> = S extends ` ${infer R}` | `${infer R} ` ? Trim<R> : S;
type _2 = Expect<Equal<Trim<"  hi ">, "hi">>;
console.log("ok");
```

```text
ok
```

`infer X extends number` (TS 4.7+) ограничивает вывод, а в шаблонных литеральных типах `infer` разбирает строки — это основа типов для маршрутов и путей (модуль 11).

## Несколько infer одной переменной

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Pair<T> = T extends { a: infer X; b: infer X } ? X : never;   // the same infer in two covariant positions: union
type _1 = Expect<Equal<Pair<{ a: string; b: number }>, string | number>>;

type Fn<T> = T extends { f: (x: infer X) => void; g: (x: infer X) => void } ? X : never;   // contravariant positions: intersection
type _2 = Expect<Equal<Fn<{ f: (x: string) => void; g: (x: number) => void }>, string & number>>;
console.log("ok");
```

```text
ok
```

Одна и та же переменная в ковариантных позициях даёт объединение, в контравариантных — пересечение.

## Служебные типы на основе условных

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type MyExclude<T, U> = T extends U ? never : T;
type MyExtract<T, U> = T extends U ? T : never;
type _1 = Expect<Equal<MyExclude<"a" | "b" | "c", "a">, "b" | "c">>;
type _2 = Expect<Equal<MyExtract<"a" | 1, string>, "a">>;
console.log("ok");
```

```text
ok
```

## Перегрузки и ReturnType

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
declare function f(x: string): number;
declare function f(x: number): string;
type R = ReturnType<typeof f>;
type _1 = Expect<Equal<R, string>>;          // the last overload wins
console.log("ok");
```

```text
ok
```

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)

## Источники

- [TypeScript Handbook: Distributive Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#distributive-conditional-types)
- [TypeScript 4.7: extends Constraints on infer](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html#extends-constraints-on-infer-type-variables)
