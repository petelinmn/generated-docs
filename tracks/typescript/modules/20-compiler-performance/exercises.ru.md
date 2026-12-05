---
title: "Упражнения: производительность компилятора"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: производительность компилятора

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Сузить lib

**Задача:** сравните счётчики `--extendedDiagnostics` для проекта с настройками по умолчанию и с `lib: ["es2023"]`.

**Ожидаемый результат:** число строк падает с ~57 тысяч до ~11 тысяч.

<details><summary>Подсказка</summary>

добавьте `"lib": ["es2023"]` в `compilerOptions`.

</details>

<details><summary>Решение</summary>

```console
$ npx tsc --extendedDiagnostics
Files:              68
Lines:           57173
Types:             342
Instantiations:      0
```

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

</details>

## 2. 🟡 Цена рекурсии

**Задача:** измерьте Types и Instantiations для `Count<900>`.

**Ожидаемый результат:** сотни тысяч типов и инстанцирований.

<details><summary>Подсказка</summary>

`--extendedDiagnostics` с `lib: ["es2023"]`.

</details>

<details><summary>Решение</summary>

`src/a.ts`:

```ts
type Count<N extends number, T extends unknown[] = []> = T["length"] extends N ? T : Count<N, [...T, 0]>;
export type Big = Count<900>["length"];
export const x: Big = 900;
```

```console
$ npx tsc --extendedDiagnostics
Files:               62
Lines:            11645
Types:           412162
Instantiations:  412674
```

</details>

## 3. 🔴 isolatedDeclarations

**Задача:** включите `isolatedDeclarations`, получите ошибки и исправьте их явными типами.

**Ожидаемый результат:** ошибки TS9013 и TS9010 исчезают.

<details><summary>Подсказка</summary>

аннотируйте возвращаемое значение функции и тип константы.

</details>

<details><summary>Решение</summary>

```ts
export function f(n: number) {
  return n * 2;
}
export const k = [1, 2, 3].map((x) => x);
```

```text
snippet.ts(2,10): error TS9013: Expression type can't be inferred with --isolatedDeclarations.
snippet.ts(4,14): error TS9010: Variable must have an explicit type annotation with --isolatedDeclarations.
```

```ts
export function f(n: number): number {
  return n * 2;
}
export const k: number[] = [1, 2, 3].map((x) => x);
```

</details>
