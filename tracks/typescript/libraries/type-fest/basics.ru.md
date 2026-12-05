---
title: "type-fest: базовая теория"
lang: ru
track: typescript
kind: library
doc: basics
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на type-fest 6.0.3, TypeScript 7.0.2 (`strict`) и Node.js 24.15. Пакет содержит только типы, поэтому импорты — `import type`.

## Точечные изменения объектов

`SetOptional` делает необязательными указанные поля, `SetRequired` — обязательными, `Except` убирает поля:

```ts
import type { Except, SetOptional, SetRequired } from "type-fest";

interface User {
  id: number;
  name: string;
  email?: string;
}

type NewUser = SetOptional<User, "id">;
type ContactUser = SetRequired<User, "email">;
type PublicUser = Except<User, "email">;

const n: NewUser = { name: "Ann" };
const c: ContactUser = { id: 1, name: "Ann", email: "a@example.com" };
const p: PublicUser = { id: 1, name: "Ann" };
console.log(n, c, p);

// @ts-expect-error email is required in ContactUser
const bad: ContactUser = { id: 1, name: "Ann" };
// @ts-expect-error email does not exist in PublicUser
const bad2: PublicUser = { id: 1, name: "Ann", email: "x" };
console.log(bad, bad2);
```

```text
{ name: 'Ann' } { id: 1, name: 'Ann', email: 'a@example.com' } { id: 1, name: 'Ann' }
{ id: 1, name: 'Ann' } { id: 1, name: 'Ann', email: 'x' }
```

Нарушение проверяется компилятором:

```ts
import type { SetRequired } from "type-fest";

interface User {
  id: number;
  name: string;
  email?: string;
}

const bad: SetRequired<User, "email"> = { id: 1, name: "Ann" };
```

```text
snippet.ts(9,7): error TS2741: Property 'email' is missing in type '{ id: number; name: string; }' but required in type '{ id: number; name: string; email: string; }'.
```

## Хотя бы одно поле

`RequireAtLeastOne` требует, чтобы был задан хотя бы один из перечисленных ключей; `ValueOf` даёт объединение значений объекта:

```ts
import type { RequireAtLeastOne, ValueOf } from "type-fest";

interface Filter {
  id?: number;
  name?: string;
}

type Query = RequireAtLeastOne<Filter, "id" | "name">;

const q1: Query = { id: 1 };
const q2: Query = { name: "x" };
// @ts-expect-error at least one of id or name is required
const q3: Query = {};
console.log(q1, q2, q3);

const Status = { Ok: "ok", Fail: "fail" } as const;
type StatusValue = ValueOf<typeof Status>;
const s: StatusValue = "ok";
console.log(s);
```

```text
{ id: 1 } { name: 'x' } {}
ok
```

```ts
import type { RequireAtLeastOne } from "type-fest";

interface Filter {
  id?: number;
  name?: string;
}

const q: RequireAtLeastOne<Filter, "id" | "name"> = {};
```

```text
snippet.ts(8,7): error TS2322: Type '{}' is not assignable to type '_RequireAtLeastOneOfOne<Filter, "id" | "name">'.
```

## Как проверять типы

Тип не печатается во время выполнения, поэтому его проверяют присваиванием. `IsEqual<A, B>` даёт `true` или `false` на уровне типов, и константа нужного значения компилируется только при верном ответе:

```ts
import type { IsEqual } from "type-fest";
import type { Simplify } from "type-fest";

type A = { a: number };
type B = { b: string };

// An intersection and the flattened object are different types for IsEqual
const before: IsEqual<A & B, { a: number; b: string }> = false;
const after: IsEqual<Simplify<A & B>, { a: number; b: string }> = true;
console.log(before, after);
```

```text
false true
```

`Simplify` разворачивает пересечение `A & B` в один объект — так подсказки в редакторе читаются проще.

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [06 · Дженерики](../../modules/06-generics/overview.ru.md)

## Источники

- [type-fest: README](https://github.com/sindresorhus/type-fest)
- [type-fest: Simplify](https://github.com/sindresorhus/type-fest/blob/main/source/simplify.d.ts)
- [type-fest: SetOptional](https://github.com/sindresorhus/type-fest/blob/main/source/set-optional.d.ts)
