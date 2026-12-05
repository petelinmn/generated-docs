---
title: "Упражнения: служебные типы"
lang: ru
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

# Упражнения: служебные типы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Патч пользователя

**Задача:** для `interface User { id: number; name: string; email: string }` напишите `applyPatch(u: User, patch: Partial<Omit<User, "id">>): User`. Покажите, что `id` изменить нельзя.

**Ожидаемый результат:** `{ id: 1, name: 'Ann', email: 'b@x' }`.

<details><summary>Подсказка</summary>

`Partial<Omit<...>>`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Типы из функции

**Задача:** для `async function loadUser(id: number)`, возвращающей `{ id: number; name: string }`, объявите `type User` и `type LoadArgs` без повторного описания структуры.

**Ожидаемый результат:** `{ id: 1, name: 'u1' }` и `[1]`.

<details><summary>Подсказка</summary>

`Awaited<ReturnType<...>>` и `Parameters<...>`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Обязательные ключи

**Задача:** напишите `RequiredKeys<T>` — объединение имён обязательных свойств, и проверьте для `{ id: number; name?: string }` результат `"id"`.

**Ожидаемый результат:** `id`.

<details><summary>Подсказка</summary>

`{} extends Pick<T, K>` распознаёт необязательное свойство.

</details>

<details><summary>Решение</summary>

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
