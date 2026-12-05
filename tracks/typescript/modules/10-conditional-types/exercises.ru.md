---
title: "Упражнения: условные типы"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: условные типы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Тип элемента

**Задача:** напишите `Elem<T>`, возвращающий тип элемента массива (или `T`, если не массив). Проверьте на `string[]` и `number`.

**Ожидаемый результат:** `string` и `number`.

<details><summary>Подсказка</summary>

`T extends (infer E)[] ? E : T`.

</details>

<details><summary>Решение</summary>

```ts
type Elem<T> = T extends (infer E)[] ? E : T;
const a: Elem<string[]> = "x";
const b: Elem<number> = 1;
console.log(typeof a, typeof b);
```

```text
string number
```

</details>

## 2. 🟡 Свой Awaited

**Задача:** напишите рекурсивный `Unwrap<T>`, снимающий вложенные `Promise`; проверьте на `Promise<Promise<string>>`.

**Ожидаемый результат:** `string`.

<details><summary>Подсказка</summary>

`T extends Promise<infer U> ? Unwrap<U> : T`.

</details>

<details><summary>Решение</summary>

```ts
type Unwrap<T> = T extends Promise<infer U> ? Unwrap<U> : T;
const s: Unwrap<Promise<Promise<string>>> = "deep";
console.log(typeof s);
```

```text
string
```

</details>

## 3. 🔴 Разбор пути

**Задача:** напишите `Params<S>`, извлекающий имена параметров из пути вида `/users/:id/posts/:postId` в объединение `"id" | "postId"`.

**Ожидаемый результат:** `id` и `postId`.

<details><summary>Подсказка</summary>

рекурсивный шаблонный тип с `${infer _}:${infer P}/${infer Rest}`.

</details>

<details><summary>Решение</summary>

```ts
type Params<S extends string> =
  S extends `${string}:${infer P}/${infer Rest}` ? P | Params<`/${Rest}`>
  : S extends `${string}:${infer P}` ? P
  : never;

type P = Params<"/users/:id/posts/:postId">;
const a: P = "id";
const b: P = "postId";
console.log(a, b);
```

```text
id postId
```

</details>
