---
title: "Отображаемые и шаблонные литеральные типы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Отображаемые и шаблонные литеральные типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы сверяются помощником `Equal`/`Expect`: при несовпадении пример не скомпилируется.

## keyof и индексированный доступ

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface User { id: number; name: string }

type K = keyof User;                       // "id" | "name"
type V = User[keyof User];                 // string | number
type N = User["name"];                     // string
type _1 = Expect<Equal<K, "id" | "name">>;
type _2 = Expect<Equal<V, string | number>>;
type _3 = Expect<Equal<N, string>>;

const user: User = { id: 1, name: "Ann" };
const k: K = "name";
console.log(user[k]);
```

```text
Ann
```

## typeof и as const

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
const config = { host: "localhost", port: 8080, tls: false };
type Config = typeof config;
type Keys = keyof typeof config;
type _1 = Expect<Equal<Config, { host: string; port: number; tls: boolean }>>;
type _2 = Expect<Equal<Keys, "host" | "port" | "tls">>;

const roles = ["admin", "user"] as const;
type Role = (typeof roles)[number];              // "admin" | "user"
type _3 = Expect<Equal<Role, "admin" | "user">>;
const r: Role = "admin";
console.log(r, config.port);
```

```text
admin 8080
```

`typeof` берёт тип *значения*, а `as const` превращает массив в `readonly`-кортеж литералов, из которого `(typeof roles)[number]` строит объединение.

## Отображаемые типы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Flags<T> = { [K in keyof T]: boolean };
interface Features { dark: string; beta: number }

type F = Flags<Features>;                  // { dark: boolean; beta: boolean }
type _1 = Expect<Equal<F, { dark: boolean; beta: boolean }>>;
const f: F = { dark: true, beta: false };
console.log(f);

type Getters<T> = { [K in keyof T]: () => T[K] };
type G = Getters<Features>;
const g: G = { dark: () => "x", beta: () => 1 };
console.log(g.beta());
```

```text
{ dark: true, beta: false }
1
```

Отображаемый тип обходит каждый ключ `K` из `keyof T` и строит новое свойство.

## Модификаторы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface U { id: number; name?: string; readonly tag: string }

type Mutable<T> = { -readonly [K in keyof T]: T[K] };
type Req<T> = { [K in keyof T]-?: T[K] };
type Opt<T> = { [K in keyof T]+?: T[K] };

type _1 = Expect<Equal<Mutable<U>, { id: number; name?: string; tag: string }>>;
type _2 = Expect<Equal<Req<U>, { id: number; name: string; readonly tag: string }>>;
type _3 = Expect<Equal<Opt<U>, { id?: number; name?: string; readonly tag?: string }>>;
console.log("ok");
```

```text
ok
```

Префиксы `+`/`-` добавляют или снимают модификаторы; без префикса `+` подразумевается.

## Шаблонные литеральные типы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Greeting = `Hello, ${string}!`;
const g1: Greeting = "Hello, Ann!";

type Color = "red" | "green";
type Size = "s" | "m";
type Variant = `${Color}-${Size}`;
type _1 = Expect<Equal<Variant, "red-s" | "red-m" | "green-s" | "green-m">>;

type Event = `on${Capitalize<"click" | "hover">}`;
type _2 = Expect<Equal<Event, "onClick" | "onHover">>;
const v: Variant = "green-m";
console.log(g1, v);
```

```text
Hello, Ann! green-m
```

```ts
type Greeting = `Hello, ${string}!`;
const bad: Greeting = "Hi, Ann!";
type Variant = `${"a" | "b"}-${1 | 2}`;
const v: Variant = "a-3";
```

```text
snippet.ts(2,7): error TS2322: Type '"Hi, Ann!"' is not assignable to type '`Hello, ${string}!`'.
snippet.ts(4,7): error TS2322: Type '"a-3"' is not assignable to type '"a-1" | "a-2" | "b-1" | "b-2"'.
```

## Индексированный доступ по кортежам и массивам

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Roles = ["admin", "user", "guest"];
type R = Roles[number];                              // an element of any index
type First = Roles[0];
type Len = Roles["length"];
type _1 = Expect<Equal<R, "admin" | "user" | "guest">>;
type _2 = Expect<Equal<First, "admin">>;
type _3 = Expect<Equal<Len, 3>>;

interface Api { users: { id: number }[]; version: string }
type Item = Api["users"][number];
type _4 = Expect<Equal<Item, { id: number }>>;
console.log("ok");
```

```text
ok
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Mapped Types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Indexed Access Types](https://www.typescriptlang.org/docs/handbook/2/indexed-access-types.html)
- [TypeScript Handbook: Typeof Type Operator](https://www.typescriptlang.org/docs/handbook/2/typeof-types.html)
