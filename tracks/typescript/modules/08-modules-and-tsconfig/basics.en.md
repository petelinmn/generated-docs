---
title: "Modules and tsconfig: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Modules and tsconfig: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. The example files sit in one folder; the name of the file that runs appears in the compiler messages.

## What this module is about

A real program consists of many files and two questions decide whether it builds: how files import one another (modules and paths) and how to explain the project rules to the compiler (`tsconfig.json`). The module covers both on a project of three files: types, money functions and the order entry point. The basics of the environment and the `strict` setting are in [module 01](../01-environment/basics.en.md); JavaScript ES modules in the module [Modules](../../../javascript/modules/09-modules/basics.en.md); the limits of running `.ts` directly have already appeared in [module 07](../07-classes/basics.en.md).

By the end of the module the reader can:

- connect files through `import`/`export` and understand why a path needs an extension;
- tell `import type` from an ordinary import and know what `verbatimModuleSyntax` does;
- set up `tsconfig.json` for building into `dist` and for running `node src/index.ts`;
- read the final configuration through `--showConfig` and the list of files through `--listEmittedFiles`;
- choose additional strictness options.

## ES modules: import and export

A file becomes a module as soon as it contains an `import` or `export`. Named exports are imported in braces, the default export without them:

`m.ts`:

```ts
export default 1;
export const x = 2;
```

```ts
import def, { x } from "./m.js";
console.log(def, x);
```

```text
1 2
```

Re-exports collect a package's API in one file:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
export * as math from "./util.js";
export { add as sum } from "./util.js";
```

## Extensions in paths

Node.js does not add extensions in ESM, so with `module: nodenext` the compiler requires an extension in relative paths — and it is the extension of the **output** file (`.js`), not of the source:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "./util";
console.log(add(1, 2));
```

```text
main.ts(1,21): error TS2835: Relative import paths need explicit file extensions in ECMAScript imports when '--moduleResolution' is 'node16' or 'nodenext'. Did you mean './util.js'?
```

For code built by a bundler extensions are not needed: `"module": "esnext"` and `"moduleResolution": "bundler"`.

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "./util";
console.log(add(1, 2));
```

## Type-only imports and exports

`import type` brings in only a type: such an import disappears from the output JavaScript and cannot be used as a value.

`util.ts`:

```ts
export class Pair {}
```

```ts
import type { Pair } from "./util.js";

const p: Pair = new Pair();
```

```text
main.ts(3,21): error TS1361: 'Pair' cannot be used as a value because it was imported using 'import type'.
```

The `import { add, type Pair }` form (see the example above) mixes values and types in one import.

## tsconfig.json: where to start

`tsc --init` creates a starter file. In TypeScript 7.0.2 it contains these options (comments omitted):

```json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "esnext",
    "types": [],
    "sourceMap": true,
    "declaration": true,
    "declarationMap": true,
    "noUncheckedIndexedAccess": true,
    "exactOptionalPropertyTypes": true,
    "strict": true,
    "jsx": "react-jsx",
    "verbatimModuleSyntax": true,
    "isolatedModules": true,
    "noUncheckedSideEffectImports": true,
    "moduleDetection": "force",
    "skipLibCheck": true
  }
}
```

`tsc --showConfig` prints the resulting configuration with `extends` applied and the values the compiler derives itself. For example, `moduleResolution` is not set but is derived from `module`:

```console
$ npx tsc --showConfig
{
    "compilerOptions": {
        "module": "nodenext",
        "strict": true,
        "target": "es2023",
        "moduleResolution": "nodenext",
        "moduleDetection": "force"
    }
}
```

Important defaults in TypeScript 7.0.2. Strict mode is on without any configuration:

`tsconfig.json`:

```json
{"compilerOptions":{"noEmit":true,"types":[]}}
```

```ts
let f = (x) => x;
export { f };
```

```text
t.ts(1,10): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

`@types/*` packages are not picked up automatically: `types` is empty by default, so Node.js globals are unavailable until `"types": ["node"]` is set:

`tsconfig.json`:

```json
{"compilerOptions":{"noEmit":true}}
```

```ts
console.log(process.argv.length);
export {};
```

```text
t.ts(1,13): error TS2591: Cannot find name 'process'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

## Checking and building

`tsc -p .` checks the project and, unless `noEmit` is on, writes files. `outDir` sets the output folder, `rootDir` the root of the sources, `declaration` adds `.d.ts`. The files the compiler will write are shown by `--listEmittedFiles`:

```console
$ npx tsc -p . --listEmittedFiles
TSFILE: dist/a.js
TSFILE: dist/a.d.ts
TSFILE: dist/b.js
TSFILE: dist/b.d.ts
```

## Key strictness options

`strict` is a set of checks that is on by default. A few options are not part of it but are worth enabling:

| Option | What it does |
|---|---|
| `noUncheckedIndexedAccess` | an array element or index-signature value gets the type `T \| undefined` |
| `exactOptionalPropertyTypes` | `a?: number` does not accept an explicit `undefined` |
| `noImplicitOverride` | overriding a method requires `override` |
| `noUnusedLocals`, `noUnusedParameters` | forbid unused variables and parameters |
| `noFallthroughCasesInSwitch` | forbids fallthrough in `switch` |

```ts
const a: number[] = [1];
const x = a[5];
console.log(x.toFixed());
```

```text
snippet.ts(3,13): error TS18048: 'x' is possibly 'undefined'.
```

```ts
interface O { a?: number }
const o: O = { a: undefined };
```

```text
snippet.ts(2,7): error TS2375: Type '{ a: undefined; }' is not assignable to type 'O' with 'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the types of the target's properties.
  Types of property 'a' are incompatible.
    Type 'undefined' is not assignable to type 'number'.
```

## An analogy: a library with a catalog

Modules are books in a library and `import` is a request for a book in the catalog. The catalog requires an exact address: the shelf and the title with the extension, because the reading room (Node.js) guesses nothing itself. `tsconfig.json` is the library rules: where to take books from (`include`), where to put copies (`outDir`), which books to count as reference ones and not hand out (`import type`).

```mermaid
flowchart LR
    I[src/index.ts] --> M[src/money.ts]
    I -.->|import type| T[src/types.ts]
    M -.->|import type| T
    I --> N[node src/index.ts: run directly]
    I --> C[tsc -p . ] --> D[dist/*.js] --> R[node dist/index.js]
```

## A scenario: a project of three files: running and building

The file `tsconfig.json` in the project root sets a build into `dist`, strict mode, the Node.js types, `verbatimModuleSyntax` (imports stay as written), `erasableSyntaxOnly` (only erasable syntax so that Node.js can run `.ts`) and `rewriteRelativeImportExtensions` (on build `.ts` in paths is replaced with `.js`):

```json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "types": ["node"],
    "rootDir": "src",
    "outDir": "dist",
    "rewriteRelativeImportExtensions": true,
    "verbatimModuleSyntax": true,
    "erasableSyntaxOnly": true
  },
  "include": ["src"]
}
```

The file `package.json` contains `{"type":"module"}`. In the sources paths are written with the `.ts` extension:

```ts
// src/types.ts
export interface Line {
  sku: string;
  qty: number;
  priceCents: number;
}

// src/money.ts
import type { Line } from "./types.ts";

export const CURRENCY = "EUR";

export function total(lines: Line[]): number {
  return lines.reduce((sum, l) => sum + l.qty * l.priceCents, 0);
}

export function format(cents: number): string {
  return `${(cents / 100).toFixed(2)} ${CURRENCY}`;
}

// src/index.ts
import { format, total } from "./money.ts";
import type { Line } from "./types.ts";

const lines: Line[] = [
  { sku: "M-1", qty: 2, priceCents: 1200 },
  { sku: "T-2", qty: 1, priceCents: 450 },
];

console.log(format(total(lines)));
```

```text
$ node src/index.ts
28.50 EUR

$ npx tsc -p . --listEmittedFiles
TSFILE: .../dist/types.js
TSFILE: .../dist/money.js
TSFILE: .../dist/index.js

$ cat dist/index.js
import { format, total } from "./money.js";
const lines = [
    { sku: "M-1", qty: 2, priceCents: 1200 },
    { sku: "T-2", qty: 1, priceCents: 450 },
];
console.log(format(total(lines)));

$ node dist/index.js
28.50 EUR
```

### Walkthrough

- `node src/index.ts` works without a build: Node.js erases types and loads `./money.ts` itself — so the path must contain the real file name with the `.ts` extension. The line `28.50 EUR` is the result of `2 × 12.00 + 4.50`.
- On a build `tsc` writes three files into `dist` (the output of `--listEmittedFiles`) and in `dist/index.js` the import became `./money.js`: this was done by the `rewriteRelativeImportExtensions` option. The file `dist/types.js` is almost empty: it has only types, which were erased. `node dist/index.js` prints the same.
- `import type { Line }` disappears from the output JavaScript completely while `import { format, total }` stays: with `verbatimModuleSyntax` the compiler does not guess what to erase and carries the statement over as is, so a type must be imported explicitly through `type`. If `import { Line } from "./types.ts"` is written, `tsc` reports `TS1484: 'Line' is a type and must be imported using a type-only import` and Node.js running without a check fails with `SyntaxError: ... does not provide an export named 'Line'`.
- A path without an extension (`"./money"`) is rejected even before running: `TS2835: Relative import paths need explicit file extensions ... Did you mean './money.js'?` because Node.js does not add extensions in ESM. And writing `"./money.js"` in a source passes the `tsc` check (it maps `.js` to `money.ts`) but `node src/index.ts` fails: `ERR_MODULE_NOT_FOUND ... src\money.js` since there is no `.js` file next to it. Choose one way: `.ts` extensions and running `node src/...` or `.js` extensions and a mandatory build.

## When to use what

| Task | `tsconfig.json` options |
|---|---|
| a check only, running with Node.js | `noEmit`, `allowImportingTsExtensions` |
| building a package for Node.js | `outDir`, `rootDir`, `declaration` |
| unified `.ts` run and build | `rewriteRelativeImportExtensions` |
| code for a bundler (Vite, esbuild) | `module: esnext`, `moduleResolution: bundler` |
| Node.js types | `types: ["node"]` |
| a strict separation of types and values | `verbatimModuleSyntax` |
| forbid non-erasable syntax | `erasableSyntaxOnly` |
| checking indexes and optional fields | `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes` |

Comparison: in Python imports are resolved by `sys.path` without extensions ([Python: modules](../../../python/modules/04-modules-and-packages/basics.en.md)), in C# a project is built from all files of a folder without `import`. For a browser and frontend a bundler takes care of building and extensions in paths are not needed; for Node.js it is important that the statement in a source matches what Node.js will find at run time.

## Try it yourself

1. Replace the path `"./money.ts"` with `"./money"` in `index.ts` and run `tsc -p . --noEmit`. What does the compiler report?
2. Replace `import type { Line }` with `import { Line }`. What does `tsc` say and what happens on `node src/index.ts`?
3. Write the path `"./money.js"` in a source and run `node src/index.ts`. What happens and does `tsc` pass?

<details>
<summary>Answers</summary>

1. `error TS2835: Relative import paths need explicit file extensions in ECMAScript imports when '--moduleResolution' is 'node16' or 'nodenext'. Did you mean './money.js'?` — the `nodenext` module requires an extension.
2. `tsc`: `error TS1484: 'Line' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.` Node.js: `SyntaxError: The requested module './types.ts' does not provide an export named 'Line'` (in this example the type import is not erased).
3. `tsc` gives no errors (exit code 0) while Node.js fails: `ERR_MODULE_NOT_FOUND: Cannot find module '...\src\money.js'`. There is no `money.js` file in `src`, it will appear only after a build in `dist`.

</details>

## Summary

- A file with `import` or `export` is a module; relative paths in ESM are written with an extension.
- `import type` is erased without a trace; `verbatimModuleSyntax` requires separating types and values explicitly.
- `tsconfig.json` sets `include`, `outDir`, `module`, `types` and strictness; `--showConfig` shows the result, `--listEmittedFiles` the build output.
- To run `.ts` in Node.js `erasableSyntaxOnly` is turned on and paths are written with `.ts` (`rewriteRelativeImportExtensions` fixes them on build).
- Additional options — `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes` — catch what is not included in `strict`.

**Next:** the project already has its own types and `types: ["node"]` brought in ready-made ones. How to derive some types from others — `Partial`, `Pick`, `Omit`, `Record` and relatives — is in the module [Utility types](../09-utility-types/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [01 · TypeScript environment](../01-environment/overview.en.md)
- [07 · Classes](../07-classes/overview.en.md)

## Sources

- [TypeScript: Modules Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: Compiler Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
