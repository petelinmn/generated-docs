---
title: "Упражнения: ts-pattern"
lang: ru
track: typescript
kind: library
doc: exercises
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: ts-pattern

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Площадь фигуры

**Задача:** вычислите площадь размеченного объединения с `.exhaustive()`.

**Ожидаемый результат:** три фигуры дают 9, 10 и 3.142.

<details><summary>Подсказка</summary>

`match(s).with({ kind: ... }, ...)`.

</details>

<details><summary>Решение</summary>

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number }
  | { kind: "rect"; w: number; h: number };

const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .with({ kind: "square" }, ({ side }) => side ** 2)
    .with({ kind: "rect" }, ({ w, h }) => w * h)
    .exhaustive();

console.log(area({ kind: "square", side: 3 }));
console.log(area({ kind: "rect", w: 2, h: 5 }));
console.log(area({ kind: "circle", r: 1 }).toFixed(3));
```

```text
9
10
3.142
```

</details>

## 2. 🟡 Автомат состояний

**Задача:** опишите переходы автомата через кортеж `[состояние, действие]`.

**Ожидаемый результат:** `idle`+`start` → `loading`; необработанное сочетание оставляет состояние.

<details><summary>Подсказка</summary>

`P.any` и `.otherwise`.

</details>

<details><summary>Решение</summary>

```ts
import { match, P } from "ts-pattern";

type State = "idle" | "loading" | "done";
type Action = "start" | "finish" | "reset";

const next = (s: State, a: Action): State =>
  match([s, a] as const)
    .with(["idle", "start"], () => "loading" as const)
    .with(["loading", "finish"], () => "done" as const)
    .with([P.any, "reset"], () => "idle" as const)
    .otherwise(() => s);

console.log(next("idle", "start"), next("loading", "finish"), next("done", "reset"), next("idle", "finish"));
```

```text
loading done idle idle
```

</details>

## 3. 🔴 Пропущенный вариант

**Задача:** уберите ветку и прочитайте ошибку компилятора.

**Ожидаемый результат:** `.exhaustive()` не компилируется.

<details><summary>Подсказка</summary>

сообщение называет вариант `square`.

</details>

<details><summary>Решение</summary>

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number };

export const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .exhaustive();
```

```text
snippet.ts(10,6): error TS2349: This expression is not callable.
  Type 'NonExhaustiveError<{ kind: "square"; side: number; }>' has no call signatures.
```

</details>
