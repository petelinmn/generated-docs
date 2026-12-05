---
title: "Отображаемые и шаблонные литеральные типы: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Отображаемые и шаблонные литеральные типы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Переименование и фильтрация ключей через as

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Getters<T> = {
  [K in keyof T as `get${Capitalize<string & K>}`]: () => T[K];
};
interface P { name: string; age: number }
type G = Getters<P>;
type _1 = Expect<Equal<G, { getName: () => string; getAge: () => number }>>;

const g: G = { getName: () => "Ann", getAge: () => 30 };
console.log(g.getName(), g.getAge());

type OmitByType<T, V> = { [K in keyof T as T[K] extends V ? never : K]: T[K] };
type NoStrings = OmitByType<P, string>;
type _2 = Expect<Equal<NoStrings, { age: number }>>;
```

```text
Ann 30
```

Часть `as` после `in keyof T` переименовывает ключ; если результат — `never`, ключ пропадает.

## Разбор строк

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string, D extends string> =
  S extends `${infer H}${D}${infer T}` ? [H, ...Split<T, D>] : [S];
type _1 = Expect<Equal<Split<"a.b.c", ".">, ["a", "b", "c"]>>;

type CamelToSnake<S extends string> =
  S extends `${infer H}${infer T}`
    ? `${H extends Lowercase<H> ? H : `_${Lowercase<H>}`}${CamelToSnake<T>}`
    : S;
type _2 = Expect<Equal<CamelToSnake<"userFirstName">, "user_first_name">>;
console.log("ok");
```

```text
ok
```

## Типы маршрутов

```ts
type RouteParams<R extends string> =
  R extends `${string}:${infer P}/${infer Rest}` ? P | RouteParams<`/${Rest}`>
  : R extends `${string}:${infer P}` ? P
  : never;

function route<R extends string>(path: R, handler: (params: Record<RouteParams<R>, string>) => string) {
  return { path, handler };
}
const r = route("/users/:id/posts/:postId", (p) => `${p.id}/${p.postId}`);
console.log(r.handler({ id: "1", postId: "9" }));
```

```text
1/9
```

```ts
type RouteParams<R extends string> =
  R extends `${string}:${infer P}/${infer Rest}` ? P | RouteParams<`/${Rest}`>
  : R extends `${string}:${infer P}` ? P
  : never;
declare function route<R extends string>(path: R, handler: (params: Record<RouteParams<R>, string>) => string): void;
route("/users/:id", (p) => p.name);
```

```text
snippet.ts(6,30): error TS2339: Property 'name' does not exist on type 'Record<"id", string>'.
```

Имена параметров извлекаются из строкового литерала пути, и обработчик получает объект с ровно этими ключами.

## Гомоморфные отображения

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Copy<T> = { [K in keyof T]: T[K] };
type A = Copy<string[]>;                         // a homomorphic mapping over an array stays an array
type B = Copy<[number, string]>;                 // and a tuple stays a tuple
type _1 = Expect<Equal<A, string[]>>;
type _2 = Expect<Equal<B, [number, string]>>;

type KeyMap = { [K in "a" | "b"]: number };      // not homomorphic: a union of literals
type _3 = Expect<Equal<KeyMap, { a: number; b: number }>>;
console.log("ok");
```

```text
ok
```

Отображение по `keyof T` для параметра-массива или кортежа возвращает массив или кортеж; отображение по явному объединению литералов (`in "a" | "b"`) такого свойства не имеет.

## Имена событий

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Handlers<E extends string> = { [K in E as `on${Capitalize<K>}`]: (payload: unknown) => void };
type H = Handlers<"open" | "close">;
type _1 = Expect<Equal<keyof H, "onOpen" | "onClose">>;
const h: H = { onOpen: () => {}, onClose: () => {} };
console.log(Object.keys(h));
```

```text
[ 'onOpen', 'onClose' ]
```

## Entries

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Entries<T> = { [K in keyof T]: [K, T[K]] }[keyof T][];
interface P { a: number; b: string }
const entries = Object.entries({ a: 1, b: "x" }) as Entries<P>;
type _1 = Expect<Equal<Entries<P>, (["a", number] | ["b", string])[]>>;
console.log(entries);
```

```text
[ [ 'a', 1 ], [ 'b', 'x' ] ]
```

`Object.entries` возвращает `[string, any][]`; точный тип записей можно задать самостоятельно.

## Строковые типы и числа

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type _1 = Expect<Equal<Uppercase<`a${"b" | "c"}`>, "AB" | "AC">>;
type _2 = Expect<Equal<Capitalize<"hello">, "Hello">>;
type _3 = Expect<Equal<`${number}`, `${number}`>>;
const n: `${number}px` = "12.5px";
console.log(n);
```

```text
12.5px
```

```ts
const n: `${number}px` = "abcpx";
```

```text
snippet.ts(1,7): error TS2322: Type '"abcpx"' is not assignable to type '`${number}px`'.
```

`` `${number}` `` описывает строки, допускающие приведение к числу.

## Взрыв объединений и символы

```ts
type Letter = "a" | "b" | "c" | "d" | "e" | "f" | "g" | "h" | "i" | "j";
type Two = `${Letter}${Letter}${Letter}${Letter}`;     // 10^4 = 10000 members
const x: Two = "abcd";
console.log(x);
```

```text
abcd
```

Тип `Two` содержит 10 000 членов: произведение объединений быстро растёт, а уже 100 000 членов (пять десятичных цифр подряд) приводят к ошибке TS2590 «Expression produces a union type that is too complex to represent» (проверено на TypeScript 7.0.2). Ключи-символы тоже входят в `keyof`:

```ts
const sym = Symbol("s");
type T = { [sym]: number; a: string };
type Keys = keyof T;                                    // typeof sym | "a"
const t: T = { [sym]: 1, a: "x" };
const k: Keys = sym;
console.log(t[sym], typeof k);
```

```text
1 symbol
```

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [10 · Условные типы и `infer`](../10-conditional-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)

## Источники

- [TypeScript Handbook: Mapped Types — Key Remapping via as](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html#key-remapping-via-as)
- [TypeScript 4.1: Template Literal Types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-1.html#template-literal-types)
- [TypeScript Handbook: Template Literal Types — Inference](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html#inference-with-template-literals)
