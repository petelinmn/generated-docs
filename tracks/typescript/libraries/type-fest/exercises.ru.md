---
title: "Упражнения: type-fest"
lang: ru
track: typescript
kind: library
doc: exercises
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: type-fest

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Один необязательный

**Задача:** сделайте необязательным только `id` в `User`.

**Ожидаемый результат:** `{ name: "Ann" }` проходит, остальные поля сохраняются.

<details><summary>Подсказка</summary>

`SetOptional<User, "id">`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Хотя бы одно поле

**Задача:** запретите запрос без `id` и `name`.

**Ожидаемый результат:** пустой объект не компилируется.

<details><summary>Подсказка</summary>

`RequireAtLeastOne`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Типы после JSON

**Задача:** опишите тип события после `JSON.stringify`.

**Ожидаемый результат:** `Date` стал `string`, функция исчезла.

<details><summary>Подсказка</summary>

`Jsonify<Event>` и `IsEqual`.

</details>

<details><summary>Решение</summary>

```ts
import type { IsEqual } from "type-fest";
import type { Jsonify } from "type-fest";

interface Event {
  at: Date;
  id: number;
  run: () => void;
}

// JSON.stringify turns Date into string and drops functions
const j: IsEqual<Jsonify<Event>, { at: string; id: number }> = true;
const text = JSON.stringify({ at: new Date(0), id: 1, run() {} });
console.log(j, text);
```

```text
true {"at":"1970-01-01T00:00:00.000Z","id":1}
```

</details>
