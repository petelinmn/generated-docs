---
title: "Упражнения: базовые типы"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: базовые типы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Кортеж координат

**Задача:** опишите тип `Point = [x: number, y: number]` и функцию `dist(a, b)`, возвращающую расстояние между точками.

**Ожидаемый результат:** `5`.

<details><summary>Подсказка</summary>

`Math.hypot`.

</details>

<details><summary>Решение</summary>

```ts
type Point = [x: number, y: number];

function dist(a: Point, b: Point): number {
  return Math.hypot(a[0] - b[0], a[1] - b[1]);
}

console.log(dist([0, 0], [3, 4]));
```

```text
5
```

</details>

## 2. 🟡 Безопасный разбор

**Задача:** напишите `toNumber(x: unknown): number | undefined`: число возвращается как есть, строка с числом — разбирается, остальное — `undefined`.

**Ожидаемый результат:** `[5, 7, undefined, undefined]`.

<details><summary>Подсказка</summary>

`typeof x` и `Number.isNaN`.

</details>

<details><summary>Решение</summary>

```ts
function toNumber(x: unknown): number | undefined {
  if (typeof x === "number") return x;
  if (typeof x === "string") {
    const n = Number(x);
    return Number.isNaN(n) ? undefined : n;
  }
  return undefined;
}

console.log([toNumber(5), toNumber("7"), toNumber("abc"), toNumber({})]);
```

```text
[ 5, 7, undefined, undefined ]
```

</details>

## 3. 🔴 Исчерпывающая проверка

**Задача:** задайте `type Light = "red" | "yellow" | "green"` и функцию `next(l: Light): Light` через `switch` с веткой `never`. Покажите цикл светофора.

**Ожидаемый результат:** `red -> green -> yellow -> red`.

<details><summary>Подсказка</summary>

ветка `default` присваивает `l` переменной типа `never`.

</details>

<details><summary>Решение</summary>

```ts
type Light = "red" | "yellow" | "green";

function next(l: Light): Light {
  switch (l) {
    case "red": return "green";
    case "green": return "yellow";
    case "yellow": return "red";
    default: {
      const unreachable: never = l;
      return unreachable;
    }
  }
}

let l: Light = "red";
const path: Light[] = [l];
for (let i = 0; i < 3; i++) path.push((l = next(l)));
console.log(path.join(" -> "));
```

```text
red -> green -> yellow -> red
```

</details>
