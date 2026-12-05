---
title: "Exercises: utility types"
lang: en
track: typescript
kind: module
doc: exercises
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: utility types

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A user patch

**Task:** for `interface User { id: number; name: string; email: string }` write `applyPatch(u: User, patch: Partial<Omit<User, "id">>): User`. Show that `id` cannot be changed.

**Expected result:** `{ id: 1, name: 'Ann', email: 'b@x' }`.

<details><summary>Hint</summary>

`Partial<Omit<...>>`.

</details>

<details><summary>Solution</summary>

```ts
interface User { id: number; name: string; email: string }

function applyPatch(u: User, patch: Partial<Omit<User, "id">>): User {
  return { ...u, ...patch };
}
console.log(applyPatch({ id: 1, name: "Ann", email: "a@x" }, { email: "b@x" }));
```

```text
{ id: 1, name: 'Ann', email: 'b@x' }
```

</details>

## 2. 🟡 Types from a function

**Task:** for `async function loadUser(id: number)` returning `{ id: number; name: string }`, declare `type User` and `type LoadArgs` without describing the structure again.

**Expected result:** `{ id: 1, name: 'u1' }` and `[1]`.

<details><summary>Hint</summary>

`Awaited<ReturnType<...>>` and `Parameters<...>`.

</details>

<details><summary>Solution</summary>

```ts
async function loadUser(id: number) {
  return { id, name: `u${id}` };
}
type User = Awaited<ReturnType<typeof loadUser>>;
type LoadArgs = Parameters<typeof loadUser>;

const args: LoadArgs = [1];
const u: User = await loadUser(...args);
console.log(u, args);
```

```text
{ id: 1, name: 'u1' } [ 1 ]
```

</details>

## 3. 🔴 Required keys

**Task:** write `RequiredKeys<T>` — a union of the names of required properties — and check that for `{ id: number; name?: string }` the result is `"id"`.

**Expected result:** `id`.

<details><summary>Hint</summary>

`{} extends Pick<T, K>` recognizes an optional property.

</details>

<details><summary>Solution</summary>

```ts
type RequiredKeys<T> = { [K in keyof T]-?: {} extends Pick<T, K> ? never : K }[keyof T];

interface U { id: number; name?: string }
const k: RequiredKeys<U> = "id";
console.log(k);
```

```text
id
```

</details>
