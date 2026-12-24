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
updated: 2026-12-24
---

# Build and monorepos: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on TypeScript 7.0.2, esbuild 0.28.2, npm 11 and Node.js 24.15; every command was executed in a clean temporary folder.

## What this module is about

Node.js 24 runs `.ts` directly but a program is most often built anyway: turned into a set of files ready for deployment, modules are merged into one bundle, a `.d.ts` is prepared for a library. The module explains what `tsc` and a bundler (esbuild) do and why these are two different tasks: type checking and building. The running example is computing the sum of an order from two files. It builds on `tsconfig.json` and modules ([module 08](../08-modules-and-tsconfig/basics.en.md)), declaration files ([module 15](../15-declaration-files/basics.en.md)) and running tests ([module 14](../14-testing-vitest/basics.en.md)); building in the JavaScript ecosystem is in the [Modules module](../../../javascript/modules/09-modules/basics.en.md).

By the end of the module the reader can:

- tell type checking (`tsc --noEmit`) from building (`tsc` with `outDir`, esbuild);
- explain the error `TS5011` and set `rootDir`;
- build an esbuild bundle and read the result;
- link checking and building in `package.json` scripts;
- generate `.d.ts` for a library.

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

## An analogy: a proofreader and a print shop

`tsc` is a proofreader: reads the manuscript and finds mistakes. The esbuild bundler is a print shop: takes the manuscript, cuts off the notes in the margins (types), binds the pages into one booklet (a bundle) and prints without reading the meaning. The print shop can print very fast and does not care whether there is a mistake in the text. So the proofreader must check the manuscript before printing and in a good publishing chain printing does not start until the proofreader says "clean".

```mermaid
flowchart LR
    S[src/*.ts] --> C[tsc --noEmit]
    C -->|errors| X[stop: exit code 1]
    C -->|ok| E[esbuild --bundle]
    E --> B[dist/main.js]
    B --> N[node dist/main.js]
    S -.->|declaration| D[.d.ts for a library]
```

## A scenario: building the order calculation

A project of two files is built by the `build` script: first `npm run typecheck` (that is `tsc --noEmit`) and only then esbuild. The condition is executed by the `&&` operator: if the first command ends with an error the second does not start. The packages `typescript` and `esbuild` are installed in the project. The files:

```json
// package.json
{
  "name": "shop-build",
  "private": true,
  "type": "module",
  "scripts": {
    "typecheck": "tsc --noEmit",
    "build": "npm run typecheck && esbuild src/main.ts --bundle --format=esm --platform=node --outfile=dist/main.js",
    "start": "node dist/main.js"
  }
}

// tsconfig.json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "noEmit": true,
    "allowImportingTsExtensions": true,
    "rootDir": "src",
    "types": ["node"]
  },
  "include": ["src"]
}

// src/price.ts
export interface Line {
  sku: string;
  qty: number;
  priceCents: number;
}

export const lineTotal = (line: Line): number => line.qty * line.priceCents;

// src/main.ts
import { lineTotal, type Line } from "./price.ts";

const lines: Line[] = [
  { sku: "M-1", qty: 2, priceCents: 1200 },
  { sku: "T-2", qty: 1, priceCents: 450 },
];
const total: number = lines.reduce((sum, l) => sum + lineTotal(l), 0);
console.log(`total: ${total / 100}`);
```

```text
$ npm run build                 # typecheck first, then the bundle
> tsc --noEmit
  dist\main.js  288b
Done in 13ms

$ npm start
total: 28.5

$ cat dist/main.js
// src/price.ts
var lineTotal = (line) => line.qty * line.priceCents;

// src/main.ts
var lines = [
  { sku: "M-1", qty: 2, priceCents: 1200 },
  { sku: "T-2", qty: 1, priceCents: 450 }
];
var total = lines.reduce((sum, l) => sum + lineTotal(l), 0);
console.log(`total: ${total / 100}`);

# after changing `const total: number` to `const total: string`
$ npm run build
> tsc --noEmit
src/main.ts(7,7): error TS2322: Type 'number' is not assignable to type 'string'.
src/main.ts(8,23): error TS2362: The left-hand side of an arithmetic operation must be of type 'any', 'number', 'bigint' or an enum type.
(exit code 1: esbuild did not run)

$ npx esbuild src/main.ts --bundle --format=esm --platform=node --outfile=dist/main2.js
  dist\main2.js  288b
$ node dist/main2.js           # esbuild alone does not check types
total: 28.5
```

### Walkthrough

- In `build` the command `tsc --noEmit` stands before `esbuild` and is linked by `&&`. So in the block with an error after replacing `number` with `string` the build stopped with code 1 and `esbuild` did not run. `noEmit` is on in `tsconfig.json`: `tsc` here only checks and the files are written by esbuild.
- The file `dist/main.js` shows what a bundler does: both modules are merged into one file in dependency order (first `price.ts` then `main.ts`), `import` disappeared and the type annotations (`: Line[]`, `: number`) and `interface Line` are cut out. The size is 288 bytes. `npm start` prints `total: 28.5` (2 × 12.00 + 4.50 is 28.50).
- Running esbuild separately without `tsc` builds the program with a type error without a single remark and it prints the same `total: 28.5`. A bundler erases types but does not compute them. So a separate check (`tsc --noEmit`) is mandatory both in CI and before building.
- The `rootDir: "src"` option is needed when `tsc` writes files to `outDir`: in TypeScript 7 without it the compiler reports `TS5011: The common source directory of ... is './src'. The 'rootDir' setting must be explicitly set` because it no longer guesses the layout of output files. For the `noEmit` mode it is not required but harmless.
- A library needs `.d.ts` declarations: a bundler does not make them, `tsc` creates them (`--declaration --emitDeclarationOnly --outDir types`): `price.d.ts` with the interface `Line` and the signature of `lineTotal` and `main.d.ts` result. The file `price.d.ts` contains only types — this is what a consumer of the library reads ([module 15](../15-declaration-files/basics.en.md)).

## When to use what

| Task | Tool | Checks types |
|---|---|---|
| check types | `tsc --noEmit` | yes |
| emit `.js` per file | `tsc` with `outDir`, `rootDir` | yes |
| `.d.ts` for a library | `tsc --declaration --emitDeclarationOnly` | yes |
| one bundle, fast | esbuild (`--bundle`) | no |
| a frontend bundle with hot replacement | Vite | no |
| running without a build | `node file.ts` | no |
| tests | Vitest | no |

Comparison: in .NET the compiler checks and builds in a single step (`dotnet build`) and a type error stops the build; in TypeScript these roles are distributed among tools and have to be linked by hand. For a Node.js service `node file.ts` and `tsc --noEmit` in CI are often enough; a bundle is needed for a frontend, cloud functions and when one file is required. In Go and Rust building is built into the language ([Go](../../../golang/overview.en.md), [Rust](../../../rust/overview.en.md)).

## Try it yourself

1. Remove `rootDir` from the configuration and enable file output (`outDir`, without `noEmit`). What does `tsc` say?
2. Add the `--minify` flag to the esbuild command and look at the result.
3. Build with esbuild a file with `const n: number = "x"; console.log(n);` and run it.

<details>
<summary>Answers</summary>

1. `error TS5011: The common source directory of 't.json' is './src'. The 'rootDir' setting must be explicitly set ...` (and with `allowImportingTsExtensions` on also `TS5096`: the option is allowed only together with `noEmit`, `emitDeclarationOnly` or `rewriteRelativeImportExtensions`).
2. The whole bundle is squeezed into one line without spaces and comments: `var t=e=>e.qty*e.priceCents;var r=[...` — the behavior is the same, the size is smaller.
3. esbuild builds without remarks and the program prints `x`: the type `number` does not affect the string. Only `tsc --noEmit` shows the error.

</details>

## Summary

- Type checking (`tsc --noEmit`) and building (esbuild, `tsc` with `outDir`) are different tasks.
- A bundler erases types and merges files but does not find type errors.
- The `build` script puts checking before building through `&&`.
- To emit `.js` in TypeScript 7 an explicit `rootDir` is needed.
- The `.d.ts` for a library is created only by `tsc`.

**Next:** here there is one package; when there are several and they depend on one another checking and building have to be ordered — these are project references and npm workspaces, covered in the [advanced level](advanced.en.md) of this module. The next module of the basic path is how the type mechanism itself works: [Type system internals](../17-type-system-internals/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)

## Sources

- [TypeScript: tsc CLI Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [esbuild: Getting Started](https://esbuild.github.io/getting-started/)
