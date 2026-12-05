---
title: "Compiler performance"
lang: en
track: typescript
kind: module
doc: overview
slug: 20-compiler-performance
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Compiler performance

🌐 [Русский](overview.ru.md) · **English**

> TypeScript compiler performance: how to measure checking time and volume, what slows it down (`lib`, complex types, union explosion) and how to speed it up (`incremental`, project references, `isolatedDeclarations`).

## In short

Type checking is the most expensive part of working with TypeScript. Start by measuring: `tsc --extendedDiagnostics` shows the number of files, lines, types and instantiations. Typical causes of slow checking: extra files (by default `lib` includes the DOM and other libraries), deep recursive and generic types, template types with a large Cartesian product, no `incremental`. Things that speed it up: narrowing `lib` and `types`, `skipLibCheck`, incremental builds and [project references](../16-build-and-monorepos/overview.en.md), explicit annotations at module boundaries (`isolatedDeclarations`) and simplifying types. The previous module is [19 · Decorators](../19-decorators/overview.en.md), the next is [21 · TypeScript in production](../21-typescript-in-production/overview.en.md).

## Key ideas

- Measure: `--extendedDiagnostics` (Files, Lines, Types, Instantiations, time).
- Fewer files means faster: `lib` and `types` limit the declarations that get included.
- Complex types are expensive: the number of instantiations grows both in the diagnostics and in time.
- `incremental` stores `.tsbuildinfo` and re-checks only what changed.
- Project references split code into independently built parts.
- `isolatedDeclarations` requires explicit types on exports and lets `.d.ts` be built one file at a time.
- Finding hot spots: `--generateTrace` and inspecting the trace.

## Minimal example

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

## When to use and when not

| Symptom | Action |
|---|---|
| Checking is slow for the whole project | `--extendedDiagnostics`, narrow `lib`/`types` |
| One construct is slow | simplify the type, limit recursion |
| Repeated runs are long | `incremental` / `tsc -b` |
| A large monorepo | project references |
| A library with slow `.d.ts` generation | `isolatedDeclarations` |

- ❌ Do not optimize blindly: measure first.
- ❌ Do not switch off `strict` for speed: the gain is small, the loss is large.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `--extendedDiagnostics`, `lib` and `types`, `skipLibCheck`, `incremental` |
| [2. Advanced theory](advanced.en.md) | the price of complex types, union explosion, `isolatedDeclarations`, project references, tracing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 20-compiler-performance level 5` |
| 6. Tests | not created yet — `/learn typescript 20-compiler-performance level 6` |

## Related materials

- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [21 · TypeScript in production](../21-typescript-in-production/overview.en.md)
- [21 · TypeScript in production](../21-typescript-in-production/overview.en.md) — migrating from JavaScript, strictness, API design
- [Monorepo setup (recipe)](../../recipes/monorepo-setup/overview.en.md) — project references in practice
