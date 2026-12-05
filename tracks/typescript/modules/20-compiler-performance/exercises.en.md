---
title: "Exercises: compiler performance"
lang: en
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

# Exercises: compiler performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Narrow lib

**Task:** compare the `--extendedDiagnostics` counters for a project with default settings and with `lib: ["es2023"]`.

**Expected result:** the line count drops from ~57 thousand to ~11 thousand.

<details><summary>Hint</summary>

add `"lib": ["es2023"]` to `compilerOptions`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 The price of recursion

**Task:** measure Types and Instantiations for `Count<900>`.

**Expected result:** hundreds of thousands of types and instantiations.

<details><summary>Hint</summary>

`--extendedDiagnostics` with `lib: ["es2023"]`.

</details>

<details><summary>Solution</summary>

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

**Task:** turn on `isolatedDeclarations`, get the errors and fix them with explicit types.

**Expected result:** errors TS9013 and TS9010 disappear.

<details><summary>Hint</summary>

annotate the function's return value and the constant's type.

</details>

<details><summary>Solution</summary>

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
