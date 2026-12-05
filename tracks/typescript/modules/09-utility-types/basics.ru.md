---
title: "Служебные типы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Служебные типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Во фрагментах с проверкой типов использован помощник `Equal`/`Expect` (он задан в первых двух строках каждого примера): если тип не совпал бы с заявленным, пример не скомпилировался бы.

## Partial, Required, Readonly

```ts
interface User { id: number; name: string; email?: string }

type Patch = Partial<User>;           // every property optional
function update(u: User, patch: Patch): User {
  return { ...u, ...patch };
}
console.log(update({ id: 1, name: "Ann" }, { name: "Anna" }));

type Full = Required<User>;           // every property required (also removes ?)
const f: Full = { id: 1, name: "A", email: "a@x" };
const ro: Readonly<User> = { id: 1, name: "A" };
console.log(f, ro);
```

```text
{ id: 1, name: 'Anna' }
{ id: 1, name: 'A', email: 'a@x' } { id: 1, name: 'A' }
```

```ts
interface User { id: number; name: string; email?: string }
const f: Required<User> = { id: 1, name: "A" };
const ro: Readonly<User> = { id: 1, name: "A" };
ro.name = "B";
```

```text
snippet.ts(2,7): error TS2741: Property 'email' is missing in type '{ id: number; name: string; }' but required in type 'Required<User>'.
snippet.ts(4,4): error TS2540: Cannot assign to 'name' because it is a read-only property.
```

`Partial` делает свойства необязательными, `Required` — обязательными (и убирает `?`), `Readonly` запрещает присваивание. Все три действуют только на верхнем уровне.

## Pick и Omit

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface User { id: number; name: string; email: string; password: string }

type Public = Omit<User, "password">;
type Brief = Pick<User, "id" | "name">;
type _1 = Expect<Equal<Public, { id: number; name: string; email: string }>>;
type _2 = Expect<Equal<Brief, { id: number; name: string }>>;

const pub: Public = { id: 1, name: "Ann", email: "a@x" };
const brief: Brief = { id: 1, name: "Ann" };
console.log(pub, brief);
```

```text
{ id: 1, name: 'Ann', email: 'a@x' } { id: 1, name: 'Ann' }
```

```ts
interface User { id: number; name: string }
type Wrong = Omit<User, "idd">;       // Omit does not check keys: no error
const w: Wrong = { id: 1, name: "x" };
type Right = Pick<User, "idd">;
```

```text
snippet.ts(4,25): error TS2344: Type '"idd"' does not satisfy the constraint 'keyof User'.
```

`Pick` проверяет, что ключи существуют, а `Omit` — нет: опечатка `"idd"` в `Omit` просто ничего не исключит.

## Record

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Role = "admin" | "user" | "guest";
const perms: Record<Role, string[]> = {
  admin: ["read", "write"],
  user: ["read"],
  guest: [],
};
type _1 = Expect<Equal<keyof typeof perms, Role>>;
console.log(perms.admin);

const counts: Record<string, number> = {};
counts["a"] = (counts["a"] ?? 0) + 1;
console.log(counts);
```

```text
[ 'read', 'write' ]
{ a: 1 }
```

```ts
type Role = "admin" | "user";
const perms: Record<Role, number> = { admin: 1 };
```

```text
snippet.ts(2,7): error TS2741: Property 'user' is missing in type '{ admin: number; }' but required in type 'Record<Role, number>'.
```

## Exclude, Extract, NonNullable

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type T = "a" | "b" | 1 | 2 | null | undefined;
type S = Extract<T, string>;                 // "a" | "b"
type N = Exclude<T, string>;                 // 1 | 2 | null | undefined
type NN = NonNullable<T>;                    // "a" | "b" | 1 | 2
type _1 = Expect<Equal<S, "a" | "b">>;
type _2 = Expect<Equal<N, 1 | 2 | null | undefined>>;
type _3 = Expect<Equal<NN, "a" | "b" | 1 | 2>>;
const x: NN = 1;
console.log(x);
```

```text
1
```

## Типы из функций и классов

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function make(id: number, name: string) {
  return { id, name, tags: [] as string[] };
}
type P = Parameters<typeof make>;            // [id: number, name: string]
type R = ReturnType<typeof make>;
type _1 = Expect<Equal<P, [id: number, name: string]>>;
type _2 = Expect<Equal<R, { id: number; name: string; tags: string[] }>>;

const args: P = [1, "a"];
console.log(make(...args));
```

```text
{ id: 1, name: 'a', tags: [] }
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
class Point { constructor(public x: number, public y: number) {} }
type CP = ConstructorParameters<typeof Point>;
type IT = InstanceType<typeof Point>;
type _1 = Expect<Equal<CP, [x: number, y: number]>>;
type _2 = Expect<Equal<IT, Point>>;

const args: CP = [1, 2];
const p: IT = new Point(...args);
console.log(p);
```

```text
Point { x: 1, y: 2 }
```

## Awaited

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
async function load() { return { ok: true }; }
type L = Awaited<ReturnType<typeof load>>;
type _1 = Expect<Equal<L, { ok: boolean }>>;
type _2 = Expect<Equal<Awaited<Promise<Promise<number>>>, number>>;
type _3 = Expect<Equal<Awaited<number | Promise<string>>, number | string>>;
const l: L = { ok: true };
console.log(l);
```

```text
{ ok: true }
```

## Строковые служебные типы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type U = Uppercase<"abc">;
type L = Lowercase<"ABC">;
type C = Capitalize<"abc">;
type Un = Uncapitalize<"ABC">;
type _1 = Expect<Equal<U, "ABC">>;
type _2 = Expect<Equal<L, "abc">>;
type _3 = Expect<Equal<C, "Abc">>;
type _4 = Expect<Equal<Un, "aBC">>;
const c: C = "Abc";
console.log(c);
```

```text
Abc
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)

## Источники

- [TypeScript Handbook: Utility Types](https://www.typescriptlang.org/docs/handbook/utility-types.html)
- [TypeScript Handbook: Template Literal Types — Intrinsic String Manipulation Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html#intrinsic-string-manipulation-types)
