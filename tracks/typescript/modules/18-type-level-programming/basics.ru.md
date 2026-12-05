---
title: "Программирование на уровне типов: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Программирование на уровне типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы сверяются помощником `Equal`/`Expect` — при несовпадении пример не скомпилируется, а печатается лишь сообщение об успешной проверке.

## Кортежи как списки

Рекурсивный условный тип разбирает кортеж так же, как функциональный язык разбирает список: голова, хвост, последний элемент, разворот:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Head<T extends readonly unknown[]> = T extends readonly [infer H, ...unknown[]] ? H : never;
type Tail<T extends readonly unknown[]> = T extends readonly [unknown, ...infer R] ? R : [];
type Last<T extends readonly unknown[]> = T extends readonly [...unknown[], infer L] ? L : never;
type Reverse<T extends readonly unknown[]> = T extends readonly [infer H, ...infer R] ? [...Reverse<R>, H] : [];

type _1 = Expect<Equal<Head<[1, 2, 3]>, 1>>;
type _2 = Expect<Equal<Tail<[1, 2, 3]>, [2, 3]>>;
type _3 = Expect<Equal<Last<[1, 2, 3]>, 3>>;
type _4 = Expect<Equal<Reverse<[1, 2, 3]>, [3, 2, 1]>>;
type _5 = Expect<Equal<[1, 2, 3]["length"], 3>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Арифметика на длине кортежа

Числа на уровне типов представляют длиной кортежа: `BuildTuple<N>` строит кортеж из `N` элементов, а сложение — это склейка двух кортежей:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type BuildTuple<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : BuildTuple<N, [...T, unknown]>;
type Add<A extends number, B extends number> = [...BuildTuple<A>, ...BuildTuple<B>]["length"];

type _1 = Expect<Equal<Add<2, 3>, 5>>;
type _2 = Expect<Equal<Add<10, 15>, 25>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Разбор строк

Шаблонные типы с `infer` режут строку по разделителю; рекурсия собирает результат:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string, D extends string> =
  S extends `${infer H}${D}${infer R}` ? [H, ...Split<R, D>] : S extends "" ? [] : [S];
type Join<T extends readonly string[], D extends string> =
  T extends readonly [infer H extends string] ? H
  : T extends readonly [infer H extends string, ...infer R extends string[]] ? `${H}${D}${Join<R, D>}`
  : "";
type CamelCase<S extends string> =
  S extends `${infer H}_${infer R}` ? `${H}${Capitalize<CamelCase<R>>}` : S;

type _1 = Expect<Equal<Split<"a.b.c", ".">, ["a", "b", "c"]>>;
type _2 = Expect<Equal<Join<["a", "b", "c"], "-">, "a-b-c">>;
type _3 = Expect<Equal<CamelCase<"user_first_name">, "userFirstName">>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Рекурсивные отображения

Рекурсивный отображаемый тип применяет преобразование на всех уровнях объекта; функции пропускают, чтобы не превращать их в объекты:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type DeepReadonly<T> = T extends (...args: never[]) => unknown ? T
  : T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
  : T;

type Cfg = { db: { host: string; ports: number[] }; name: string };
const c: DeepReadonly<Cfg> = { db: { host: "h", ports: [1] }, name: "n" };
c.db.host = "x";
```

```text
snippet.ts(9,6): error TS2540: Cannot assign to 'host' because it is a read-only property.
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [10 · Условные типы и `infer`](../10-conditional-types/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Variadic Tuple Types (4.0)](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-0.html)
