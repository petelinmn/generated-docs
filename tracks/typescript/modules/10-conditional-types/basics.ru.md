---
title: "Условные типы и infer: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Условные типы и infer: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы проверяются помощником `Equal`/`Expect` из первых строк каждого примера: если вычисленный тип не совпадёт с заявленным, пример не скомпилируется.

## Условный тип

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsString<T> = T extends string ? "yes" : "no";

type A = IsString<string>;          // "yes"
type B = IsString<number>;          // "no"
type C = IsString<"literal">;       // "yes": a literal extends string
type _1 = Expect<Equal<A, "yes">>;
type _2 = Expect<Equal<B, "no">>;
type _3 = Expect<Equal<C, "yes">>;

const a: A = "yes";
console.log(a);
```

```text
yes
```

Условие `T extends U` — это проверка присваиваемости: литерал `"literal"` присваивается `string`, поэтому результат `"yes"`.

## Распределение по объединению

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type ToArray<T> = T extends unknown ? T[] : never;
type D = ToArray<string | number>;               // distributes: string[] | number[]
type _1 = Expect<Equal<D, string[] | number[]>>;

type ToArrayNo<T> = [T] extends [unknown] ? T[] : never;
type N = ToArrayNo<string | number>;             // no distribution: (string | number)[]
type _2 = Expect<Equal<N, (string | number)[]>>;

const d: D = [1];
const n: N = [1, "a"];
console.log(d, n);
```

```text
[ 1 ] [ 1, 'a' ]
```

Когда проверяемый тип — «голый» параметр (`T extends ...`), условный тип применяется к каждому члену объединения отдельно, а результаты объединяются. Обёртка `[T] extends [U]` проверяет объединение целиком.

## Вывод типов: infer

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type ElementOf<T> = T extends readonly (infer E)[] ? E : never;
type Unwrap<T> = T extends Promise<infer U> ? U : T;
type Ret<F> = F extends (...args: any[]) => infer R ? R : never;
type First<T> = T extends [infer H, ...unknown[]] ? H : never;

type _1 = Expect<Equal<ElementOf<string[]>, string>>;
type _2 = Expect<Equal<Unwrap<Promise<number>>, number>>;
type _3 = Expect<Equal<Ret<() => boolean>, boolean>>;
type _4 = Expect<Equal<First<[1, "a"]>, 1>>;
type _5 = Expect<Equal<ElementOf<number>, never>>;
console.log("all checked at compile time");
```

```text
all checked at compile time
```

`infer E` вводит переменную типа внутри условия; если шаблон не подошёл, получается `never`. Так работают `ReturnType`, `Parameters`, `Awaited`.

## Цепочки условий

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type TypeName<T> =
  T extends string ? "string" :
  T extends number ? "number" :
  T extends boolean ? "boolean" :
  T extends undefined ? "undefined" :
  T extends (...a: any[]) => any ? "function" :
  "object";

type _1 = Expect<Equal<TypeName<"a">, "string">>;
type _2 = Expect<Equal<TypeName<() => void>, "function">>;
type _3 = Expect<Equal<TypeName<string | number>, "string" | "number">>;
type _4 = Expect<Equal<TypeName<{ a: 1 }>, "object">>;
console.log("ok");
```

```text
ok
```

## Значение `never` и `boolean`

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsNever<T> = T extends never ? true : false;
type R = IsNever<never>;                    // never: distribution over an empty union
type _1 = Expect<Equal<R, never>>;

type IsNever2<T> = [T] extends [never] ? true : false;
type _2 = Expect<Equal<IsNever2<never>, true>>;
type _3 = Expect<Equal<IsNever2<string>, false>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Y<T> = T extends true ? "t" : "f";
type _1 = Expect<Equal<Y<boolean>, "t" | "f">>;      // boolean is true | false: distributes
console.log("ok");
```

```text
ok
```

Пустое объединение `never` при распределении даёт `never` (а не `true`/`false`), поэтому для проверки на `never` используют `[T] extends [never]`. Тип `boolean` — это `true | false`, он тоже распределяется.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Inferring Within Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#inferring-within-conditional-types)
