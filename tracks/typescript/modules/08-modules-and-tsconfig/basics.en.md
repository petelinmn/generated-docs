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
updated: 2026-12-04
---

# Modules and tsconfig: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. The example files sit in one folder; the name of the file that runs appears in the compiler messages.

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

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [01 · TypeScript environment](../01-environment/overview.en.md)
- [07 · Classes](../07-classes/overview.en.md)

## Sources

- [TypeScript: Modules Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: Compiler Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
