---
title: "Compiler performance: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Compiler performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## The price of complex types

A single recursive type can produce hundreds of thousands of types. For `Count<900>` from [module 18](../18-type-level-programming/overview.en.md):

`src/a.ts`:

```ts
type Count<N extends number, T extends unknown[] = []> = T["length"] extends N ? T : Count<N, [...T, 0]>;
export type Big = Count<900>["length"];
export const x: Big = 900;
```

the counters after checking (with `lib: es2023`) are:

```console
$ npx tsc --extendedDiagnostics
Files:               62
Lines:            11645
Types:           412162
Instantiations:  412674
```

Compare: without this type the project has 342 types and 0 instantiations (see the basic theory). Time grows with the number of instantiations, so deep recursive types are worth limiting.

## Union explosion

A template type with several unions builds a Cartesian product: four positions with ten variants each is 10,000 members:

`src/a.ts`:

```ts
type L = "a" | "b" | "c" | "d" | "e" | "f" | "g" | "h" | "i" | "j";
export type T4 = `${L}${L}${L}${L}`;
export const x: T4 = "abcd";
```

The counters show it at once:

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11645
Types:           11474
Instantiations:      0
```

## isolatedDeclarations

The `isolatedDeclarations` option (together with `declaration`) requires everything exported to have explicit types: then a `.d.ts` can be built from one file without computing types from others. Without annotations the compiler reports errors:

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

With annotations all is well:

```ts
export function f(n: number): number {
  return n * 2;
}
export const k: number[] = [1, 2, 3].map((x) => x);
```

This is convenient for large libraries: declaration generation can be parallelized and run by third-party tools. The price is explicit return types and constant types at the module boundary.

## Project references

Splitting a project into parts (`composite`, `tsc -b`) limits the amount of checking after a change: only the affected projects are rebuilt (see [module 16](../16-build-and-monorepos/overview.en.md)).

## Finding hot spots

The `--generateTrace <folder>` flag writes a trace of checking: it is used to find the files and types that take the most time.

> ⚠️ Check: the format of the trace files and the tools for analysing them in TypeScript 7.0.2 — taken from the documentation, not verified by running.

## Common mistakes

- **Optimizing without measuring** — no visible improvement while complexity grew.
- **The DOM in a Node.js project** — tens of thousands of extra declaration lines (narrow `lib`).
- **Deep recursive types in a public API** — an expensive check for every user of the library.
- **Implicit types at a module boundary** under `isolatedDeclarations` — TS90xx errors.
- **`skipLibCheck` as a cure for other people's errors** — it hides your own too.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)

## Sources

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TypeScript 5.5: isolatedDeclarations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-5.html)
- [TSConfig: isolatedDeclarations](https://www.typescriptlang.org/tsconfig/#isolatedDeclarations)
