---
title: "Exercises: mapped and template types"
lang: en
track: typescript
kind: module
doc: exercises
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: mapped and template types

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A flags type

**Task:** write `Flags<T>` — an object with the same keys and `boolean` values; create `Flags<{ dark: string; beta: number }>`.

**Expected result:** `{ dark: true, beta: false }`.

<details><summary>Hint</summary>

`{ [K in keyof T]: boolean }`.

</details>

<details><summary>Solution</summary>

```ts
type Flags<T> = { [K in keyof T]: boolean };
const f: Flags<{ dark: string; beta: number }> = { dark: true, beta: false };
console.log(f);
```

```text
{ dark: true, beta: false }
```

</details>

## 2. 🟡 Getters

**Task:** write `Getters<T>` turning `{ name: string; age: number }` into `{ getName(): string; getAge(): number }` and implement an object of this type.

**Expected result:** `Ann 30`.

<details><summary>Hint</summary>

`as` with `Capitalize<string & K>`.

</details>

<details><summary>Solution</summary>

```ts
type Getters<T> = { [K in keyof T as `get${Capitalize<string & K>}`]: () => T[K] };
type P = { name: string; age: number };
const g: Getters<P> = { getName: () => "Ann", getAge: () => 30 };
console.log(g.getName(), g.getAge());
```

```text
Ann 30
```

</details>

## 3. 🔴 A typed event emitter

**Task:** from the type `{ open: { id: number }; close: undefined }` build the handlers type `{ onOpen: (p: { id: number }) => void; onClose: (p: undefined) => void }` and implement an object.

**Expected result:** `opened 7` and `closed`.

<details><summary>Hint</summary>

``as `on${Capitalize<string & K>}` ``.

</details>

<details><summary>Solution</summary>

```ts
type Events = { open: { id: number }; close: undefined };
type Handlers<E> = { [K in keyof E as `on${Capitalize<string & K>}`]: (p: E[K]) => void };

const h: Handlers<Events> = {
  onOpen: (p) => console.log("opened", p.id),
  onClose: () => console.log("closed"),
};
h.onOpen({ id: 7 });
h.onClose(undefined);
```

```text
opened 7
closed
```

</details>
