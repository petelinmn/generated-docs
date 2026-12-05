---
title: "Build and monorepos: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Build and monorepos: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on TypeScript 7.0.2, esbuild 0.28.2, npm 11 and Node.js 24.15; every command was executed in a clean temporary folder.

## tsc: checking and building

`tsc -p .` reads `tsconfig.json`, checks the types and writes files to `outDir`. In TypeScript 7 a build needs an explicit `rootDir`: without it the compiler does not guess the source root:

```console
$ npx tsc -p .
tsconfig.json(1,21): error TS5011: The common source directory of 'tsconfig.json' is './src'. The 'rootDir' setting must be explicitly set to this or another path to adjust your output's file layout.
(exit code 2)
```

With `rootDir: "src"` the output files repeat the structure of the sources; `--listEmittedFiles` shows what was written:

```console
$ npx tsc -p . --listEmittedFiles
TSFILE: dist/a.js
TSFILE: dist/a.d.ts
TSFILE: dist/b.js
TSFILE: dist/b.d.ts
```

## Type checking and building are different jobs

A bundler strips types and glues files together but does not check them. In the example below `tsc` finds an error while esbuild bundles anyway, and the program prints `42`:

`src/main.ts`:

```ts
import { twice } from "./util.js";
const s: string = twice(21);
console.log(s);
```

```console
$ npx tsc --noEmit
src/main.ts(2,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 1)
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ node dist/main.js
42
```

So in a project with a bundler a separate `tsc --noEmit` command is a mandatory part of checking (for example in CI).

## What ends up in the bundle

esbuild glues the sources into one file and removes the types:

```console
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ cat dist/main.js
// src/util.ts
var twice = (n) => n * 2;

// src/main.ts
console.log(twice(21));
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)

## Sources

- [TypeScript: tsc CLI Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [esbuild: Getting Started](https://esbuild.github.io/getting-started/)
