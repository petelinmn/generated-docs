---
title: "Упражнения: функции"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: функции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Типизированный калькулятор

**Задача:** опишите `type Op = (a: number, b: number) => number` и таблицу `ops: Record<"add" | "mul", Op>`; вызовите обе.

**Ожидаемый результат:** `7 12`.

<details><summary>Подсказка</summary>

параметры литералов выводятся из `Op`.

</details>

<details><summary>Решение</summary>

```ts
type Op = (a: number, b: number) => number;
const ops: Record<"add" | "mul", Op> = {
  add: (a, b) => a + b,
  mul: (a, b) => a * b,
};
console.log(ops.add(3, 4), ops.mul(3, 4));
```

```text
7 12
```

</details>

## 2. 🟡 Перегрузка

**Задача:** напишите `toArray` с перегрузками: `string → string[]` (разбить по запятым) и `number → number[]` (от 1 до n).

**Ожидаемый результат:** `['a', 'b']` и `[1, 2, 3]`.

<details><summary>Подсказка</summary>

реализация принимает `string | number`.

</details>

<details><summary>Решение</summary>

```ts
function toArray(x: string): string[];
function toArray(x: number): number[];
function toArray(x: string | number): string[] | number[] {
  return typeof x === "string" ? x.split(",") : Array.from({ length: x }, (_, i) => i + 1);
}
const a: string[] = toArray("a,b");
const b: number[] = toArray(3);
console.log(a, b);
```

```text
[ 'a', 'b' ] [ 1, 2, 3 ]
```

</details>

## 3. 🔴 Защитник и утверждение

**Задача:** напишите защитник `isStringArray(x: unknown): x is string[]` и утверждение `assertDefined<T>(x: T | undefined): asserts x is T`. Покажите, что после них типы сужены.

**Ожидаемый результат:** `A,B` и `5`.

<details><summary>Подсказка</summary>

проверяйте `Array.isArray` и `every`.

</details>

<details><summary>Решение</summary>

```ts
function isStringArray(x: unknown): x is string[] {
  return Array.isArray(x) && x.every((i) => typeof i === "string");
}
function assertDefined<T>(x: T | undefined): asserts x is T {
  if (x === undefined) throw new Error("undefined");
}

const data: unknown = ["a", "b"];
if (isStringArray(data)) console.log(data.map((s) => s.toUpperCase()).join(","));

const maybe: number | undefined = 5;
assertDefined(maybe);
console.log(maybe.toFixed());
```

```text
A,B
5
```

</details>
