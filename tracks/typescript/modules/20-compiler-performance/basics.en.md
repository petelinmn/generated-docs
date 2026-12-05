---
title: "Compiler performance: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Compiler performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on TypeScript 7.0.2 and Node.js 24.15. Times and memory are removed from the output (they change from run to run), only the counters are kept. Absolute values depend on the TypeScript version and the `lib` set.

## Measuring: --extendedDiagnostics

The `--extendedDiagnostics` flag prints checking statistics: the number of files, lines, types and instantiations, plus time and memory. For a one-file project with default settings:

```console
$ npx tsc --extendedDiagnostics
Files:              68
Lines:           57173
Types:             342
Instantiations:      0
```

Almost 57 thousand lines are not your code but the built-in `lib` declarations: by default the DOM and related libraries are included.

## Fewer files: lib and types

Limit `lib` to what is really needed (for Node.js — `es2023`), and the counters drop several times:

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

More on the options is in [module 08](../08-modules-and-tsconfig/overview.en.md): in TypeScript 7 `types` is empty by default, so `@types` packages are not picked up on their own.

## skipLibCheck

The `skipLibCheck` option skips checking `.d.ts` files (including those from `node_modules`): checking gets faster at the price of errors in declarations going unnoticed (see [module 15](../15-declaration-files/overview.en.md)). It is on in the file created by `tsc --init`.

## Incremental builds

The `incremental` option writes information about the checked files to a `.tsbuildinfo` file, and the next run checks only what changed. The file path is set by `tsBuildInfoFile`:

```console
$ npx tsc -p .
$ ls .cache
.cache/app.tsbuildinfo
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)

## Sources

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TSConfig: incremental](https://www.typescriptlang.org/tsconfig/#incremental)
- [TSConfig: skipLibCheck](https://www.typescriptlang.org/tsconfig/#skipLibCheck)
