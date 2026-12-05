---
title: "Упражнения: устройство системы типов"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: устройство системы типов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 satisfies

**Задача:** опишите константу `palette` с `satisfies Record<string, string | number[]>` и вызовите метод массива у члена `red`.

**Ожидаемый результат:** `[ 1, 0, 0 ]`.

<details><summary>Подсказка</summary>

без аннотации тип члена остаётся `number[]`.

</details>

<details><summary>Решение</summary>

```ts
const palette = { red: [255, 0, 0], green: "#00ff00" } satisfies Record<string, string | number[]>;
console.log(palette.red.map((n) => n / 255));
```

```text
[ 1, 0, 0 ]
```

</details>

## 2. 🟡 Бренд

**Задача:** создайте брендированный тип `UserId` и функцию `load(id: UserId)`; убедитесь, что вызов со строкой не компилируется.

**Ожидаемый результат:** ошибка TS2345.

<details><summary>Подсказка</summary>

`string & { readonly __brand: "UserId" }`.

</details>

<details><summary>Решение</summary>

```ts
type UserId = string & { readonly __brand: "UserId" };
const mk = (s: string) => s as UserId;
function load(id: UserId) { return id; }

load(mk("u1"));
load("u1");
```

```text
snippet.ts(6,6): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

</details>

## 3. 🔴 Вариантность

**Задача:** объявите `Consumer<in T>` и убедитесь, что `Consumer<Animal>` присваивается `Consumer<Dog>`, но не наоборот.

**Ожидаемый результат:** одна ошибка TS2322.

<details><summary>Подсказка</summary>

аннотация `in`.

</details>

<details><summary>Решение</summary>

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }
interface Consumer<in T> { put(x: T): void }

declare const ca: Consumer<Animal>;
const cd: Consumer<Dog> = ca;
declare const dogConsumer: Consumer<Dog>;
const wrong: Consumer<Animal> = dogConsumer;
```

```text
snippet.ts(8,7): error TS2322: Type 'Consumer<Dog>' is not assignable to type 'Consumer<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

</details>
