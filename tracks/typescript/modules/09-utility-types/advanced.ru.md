---
title: "Служебные типы: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Служебные типы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## Комбинирование: PartialBy и RequiredBy

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type PartialBy<T, K extends keyof T> = Omit<T, K> & Partial<Pick<T, K>>;
interface User { id: number; name: string; email: string }
type NewUser = PartialBy<User, "id">;
const u: NewUser = { name: "A", email: "a@x" };
console.log(u);
```

```text
{ name: 'A', email: 'a@x' }
```

Типы собираются из простых: `Omit<T, K> & Partial<Pick<T, K>>` делает необязательными только выбранные ключи.

## Глубокие версии

```ts
interface Cfg { db: { host: string }; tags: string[] }
const c: Readonly<Cfg> = { db: { host: "h" }, tags: ["a"] };
c.db.host = "other";           // Readonly is shallow
c.tags.push("b");
console.log(c);
```

```text
{ db: { host: 'other' }, tags: [ 'a', 'b' ] }
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type DeepReadonly<T> = T extends (infer U)[]
  ? ReadonlyArray<DeepReadonly<U>>
  : T extends object
    ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
    : T;

interface Cfg { db: { host: string }; tags: string[] }
type D = DeepReadonly<Cfg>;
type _1 = Expect<Equal<D["db"]["host"], string>>;
const c: D = { db: { host: "h" }, tags: ["a"] };
console.log(c);
```

```text
{ db: { host: 'h' }, tags: [ 'a' ] }
```

```ts
type DeepReadonly<T> = T extends (infer U)[]
  ? ReadonlyArray<DeepReadonly<U>>
  : T extends object
    ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
    : T;
interface Cfg { db: { host: string }; tags: string[] }
const c: DeepReadonly<Cfg> = { db: { host: "h" }, tags: ["a"] };
c.db.host = "x";
c.tags.push("b");
```

```text
snippet.ts(8,6): error TS2540: Cannot assign to 'host' because it is a read-only property.
snippet.ts(9,8): error TS2339: Property 'push' does not exist on type 'readonly string[]'.
```

`Readonly` поверхностен. Глубокую версию пишут рекурсивным условным типом (или берут готовую из type-fest).

## NoInfer

```ts
function pick<T>(items: T[], fallback: NoInfer<T>): T {
  return items[0] ?? fallback;
}
console.log(pick(["a", "b"], "c"));
```

```text
a
```

```ts
function pick<T>(items: T[], fallback: NoInfer<T>): T { return items[0] ?? fallback; }
pick(["a", "b"], 5);
```

```text
snippet.ts(2,18): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

`NoInfer<T>` (TS 5.4+) не позволяет позиции участвовать в выводе `T`: `T` берётся из `items`, а `fallback` проверяется против него.

## Omit и объединения

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type A = { kind: "a"; a: number; shared: string };
type B = { kind: "b"; b: number; shared: string };
type U = A | B;
type O1 = Omit<U, "shared">;                      // Omit does not distribute: keys of the union
type DistOmit<T, K extends PropertyKey> = T extends unknown ? Omit<T, K> : never;   // T is a naked parameter: distributes
type O2 = DistOmit<U, "shared">;
type _1 = Expect<Equal<keyof O1, "kind">>;
type _2 = Expect<Equal<O2, { kind: "a"; a: number } | { kind: "b"; b: number }>>;
console.log("checked");
```

```text
checked
```

`Omit` не распределяется по объединению: для `A | B` он работает с общими ключами. Чтобы удалить ключ из каждого варианта, пишут распределяющую версию через условный тип.

## Модификаторы и гомоморфные отображения

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface U { id: number; name?: string; readonly tag: string }
type Copy = { [K in keyof U]: U[K] };      // homomorphic: keeps ? and readonly
type _1 = Expect<Equal<Copy, U>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Req<T> = { [K in keyof T as {} extends Pick<T, K> ? never : K]: T[K] };
interface U { id: number; name?: string }
type _1 = Expect<Equal<Req<U>, { id: number }>>;
console.log("ok");
```

```text
ok
```

Отображение `{ [K in keyof T]: ... }` по `keyof T` сохраняет `?` и `readonly` — такие типы называют гомоморфными. Подробнее — в модуле 11.

## ThisParameterType и OmitThisParameter

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function f(this: { n: number }, x: string) { return this.n + x.length; }
type T = ThisParameterType<typeof f>;
type O = OmitThisParameter<typeof f>;
type _1 = Expect<Equal<T, { n: number }>>;
type _2 = Expect<Equal<O, (x: string) => number>>;
console.log("ok");
```

```text
ok
```

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [10 · Условные типы и infer](../10-conditional-types/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)
- [type-fest](../../libraries/type-fest/overview.ru.md)

## Источники

- [TypeScript Handbook: Utility Types — NoInfer](https://www.typescriptlang.org/docs/handbook/utility-types.html#noinfertype)
- [TypeScript Handbook: Mapped Types — Mapping Modifiers](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html#mapping-modifiers)
- [TypeScript Handbook: Conditional Types — Distributive](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#distributive-conditional-types)
