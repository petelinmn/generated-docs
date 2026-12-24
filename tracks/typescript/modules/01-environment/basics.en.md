---
title: "Environment and tools: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Environment and tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` and run on TypeScript 7.0.2, Node.js 24.15, tsx 4.23.

## What this module is about

Every TypeScript project starts with three things: the `tsc` compiler, the `tsconfig.json` settings file and a way to run the code. The module shows them on a small program that computes the total of an order line — this is the running example of the track: an online shop with orders, products and prices. TypeScript is [JavaScript](../../../javascript/modules/01-environment/basics.en.md) with type checking, so familiarity with JavaScript and Node.js (npm, running scripts) is expected from the corresponding track.

By the end of the module the reader can:

- install TypeScript and check a project with `tsc --noEmit`;
- read compiler messages like `error TS2322`;
- understand that types are erased and do not exist at run time;
- set up `tsconfig.json` and turn on `strict` mode;
- run a `.ts` file directly in Node.js and explain what this run does not check.

## Why it matters

JavaScript finds a type error only when execution reaches it. TypeScript catches such errors before running, in the editor and in `tsc`. The price is an extra checking step and a settings file.

## Installation

```console
npm install --save-dev typescript @types/node
```

The `typescript` package provides the `tsc` command; `@types/node` provides types for built-in Node.js modules (`node:fs`, `process`, `console`).

```console
Version 7.0.2
```

## Type checking

`tsc` reads `tsconfig.json` and reports problems as `file(line,column): error TSxxxx: message`. The `TSxxxx` code is a stable diagnostic identifier, handy for searching documentation.

```console
npx tsc --noEmit
```

`--noEmit` means "check only, write nothing". It is the main mode when `tsx` or `node` does the running.

## What happens to types

Annotations are erased, JavaScript remains. Let us look at `tsc` output and run the result:

`a.ts`:

```ts
interface User { name: string }
function hi(u: User): string { return `hi ${u.name}`; }
console.log(hi({ name: "Ann" }));
```

`tsc -p .` creates `out/a.js`:

```js
function hi(u) { return `hi ${u.name}`; }
console.log(hi({ name: "Ann" }));
```

```text
hi Ann
```

The `interface` disappeared entirely, the parameter lost its annotation, everything else stayed as it was.

## tsconfig.json

`tsconfig.json` lives in the project root. `tsc --init` creates it with recommended values (7.0.2 output, comments removed):

```console

Created a new tsconfig.json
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
    "skipLibCheck": true,
  }
}
```

The main options to start with:

| Option | Meaning |
|---|---|
| `strict` | strict checks (default `true` in 7.0) |
| `target` | the JavaScript version emitted |
| `module` | module format: `nodenext` for Node.js |
| `types` | which `@types/*` packages to include; `[]` means none |
| `noEmit` | check only, no files |
| `outDir` | where to write `.js` |
| `include` | which files belong to the project |

`tsc --showConfig` prints the final configuration (after `extends`, with computed `include` and `exclude`):

```console
{
    "compilerOptions": {
        "outDir": "./out"
    },
    "include": [
        "src"
    ],
    "exclude": [
        "out"
    ]
}
```

## Strict mode

`strict` is not one check but a group: `strictNullChecks`, `noImplicitAny`, `strictFunctionTypes`, `strictBindCallApply`, `strictPropertyInitialization`, `noImplicitThis`, `useUnknownInCatchVariables`, `alwaysStrict`. Here is what they find:

```ts
function len(s: string | null): number {
  return s.length;
}
function add(a, b) {
  return a + b;
}
let x: string = undefined;
```

Compiler errors:

```text
snippet.ts(2,10): error TS18047: 's' is possibly 'null'.
snippet.ts(4,14): error TS7006: Parameter 'a' implicitly has an 'any' type.
snippet.ts(4,17): error TS7006: Parameter 'b' implicitly has an 'any' type.
snippet.ts(7,5): error TS2322: Type 'undefined' is not assignable to type 'string'.
```

Without `strict` the same code compiles silently:

```console
tsc -p .  # strict: false
(no output, exit code 0)
```

Write new code with `strict`; in 7.0 it is the default.

## Running .ts in Node.js

Node.js 24 runs `.ts` directly: it simply erases annotations and checks nothing.

```console
$ node app.ts
Ann not a number
```

Node.js does not see type errors: the value of `n` was printed as is. So a project needs both steps: checking (`tsc --noEmit`) and running.

## An analogy: a proofreader before printing

JavaScript is a manuscript that goes to print as is: the reader notices a typo. TypeScript adds a proofreader: they read the manuscript before printing and mark mistakes in the margins (`tsc` and the editor). After proofreading the margin notes do not enter the print run — types are erased and plain JavaScript remains. The printing press (Node.js) does not ask the proofreader: it prints any manuscript and if it was not proofread, the error reaches the reader.

```mermaid
flowchart LR
    A[price.ts] --> B[tsc: check types]
    B -->|errors| C[fix the code]
    C --> A
    B -->|ok| D[types erased]
    D --> E[JavaScript]
    E --> F[Node.js runs it]
    A -.->|node price.ts: no check| F
```

## A scenario: an order line and a wrong quantity type

The program reads the quantity from a command-line argument and prints the line total. Command-line arguments in Node.js are always strings, so the first version, where `qty: process.argv[2] ?? "3"`, contains a type error. The file `price.ts` below is the fixed version; `tsconfig.json` lies next to it: `strict: true`, `noEmit: true`, `types: ["node"]` (for `process`), `allowImportingTsExtensions` and `module: nodenext`.

```ts
interface OrderLine {
  sku: string;
  qty: number;
  priceCents: number;
}

function lineTotal(line: OrderLine): number {
  return line.qty * line.priceCents;
}

function format(cents: number): string {
  return (cents / 100).toFixed(2);
}

const line: OrderLine = { sku: "A-1", qty: Number(process.argv[2] ?? "3"), priceCents: 1999 };
console.log(`${line.sku}: ${format(lineTotal(line))}`);
```

```text
$ npx tsc -p .          # with qty: process.argv[2] ?? "3" (before the fix)
price.ts(15,39): error TS2322: Type 'string' is not assignable to type 'number'.

$ node price.ts 5      # the same unfixed file still runs: Node only strips types
A-1: 99.95

$ npx tsc -p .         # after the fix, with Number(...)
$ node price.ts
A-1: 59.97
$ node price.ts abc
A-1: NaN
```

### Walkthrough

- `interface OrderLine` describes the shape of an object: three fields with types. It is only a description for the compiler — it turns into nothing in JavaScript.
- The first `tsc` run reports `error TS2322` at line 15, column 39: the string `"3"` is assigned to a field of type `number`. The code `TS2322` is a stable diagnostic number used to look up an explanation.
- The unfixed file still ran and printed `99.95`: JavaScript multiplied the string `"5"` by the number `1999` and coerced it. The error went unnoticed and with `"abc"` the result would be `NaN`. Node.js merely erases the annotations and does not check them, so `tsc` is needed as a separate step.
- The fix `Number(...)` converts the string to a number explicitly and `tsc` is silent (empty output, exit code 0). But the type check is not responsible for values: `node price.ts abc` prints `NaN` because `Number("abc")` is also a `number`. Types catch a mismatch of kinds of data, not wrong data: that requires a run-time check (the module [Errors and validation](../13-errors-and-validation/basics.en.md)).
- The `noEmit` option means "only check": no `.js` files are created because Node.js takes care of running. The `types: ["node"]` option includes the Node.js types; without it `process` is not found (see "Try it yourself").

## Why checking and running are separate

In the JavaScript ecosystem each step belongs to a separate tool: the editor shows errors while typing, `tsc` checks the whole project, Node.js or a browser runs the result, tests verify behavior. TypeScript fits into this chain rather than replacing it: the type check is the cheapest level of control (seconds, without running the program) but not the only one. In practice the command `tsc --noEmit` sits in an `npm run typecheck` script, runs in CI before the tests and blocks merging on errors. The separation gives speed: running and tests work on erased types while the slower check runs separately and in parallel.

## When to use what

| Approach | Who checks types | When it fits |
|---|---|---|
| `tsc --noEmit` + `node file.ts` | `tsc` | services and scripts on Node.js 24+ |
| `tsc` with `outDir` | `tsc` | publishing a library, building for old environments |
| `tsx file.ts` | nobody | quick script runs |
| a bundler (Vite, esbuild) | nobody (types — a separate `tsc`) | frontend |
| an editor | the editor by `tsconfig.json` | hints while writing |
| JavaScript + JSDoc + `checkJs` | `tsc` | you do not want to change file extensions |

Comparison: TypeScript is not the only way to check types. In Python the analogue is annotations and `mypy`/Pyright ([Python: types](../../../python/modules/01-environment/basics.en.md)), in C# the compiler itself checks types and without them the code does not build. The TypeScript peculiarity is that types are not needed for execution and are erased completely, so the guarantee holds only at the boundary where data enters the program from outside (JSON, arguments, network responses).

## Try it yourself

1. Remove the parameter type annotation: `function lineTotal(line)`. What does `tsc` report with `strict: true` and with `--strict false`?
2. Replace `priceCents: 1999` with `priceCents: "1999"` and run `tsc`, then `node price.ts 2`.
3. Set `"types": []` in `tsconfig.json` and run `tsc -p .`.

<details>
<summary>Answers</summary>

1. With `strict: true`: `error TS7006: Parameter 'line' implicitly has an 'any' type.` With `--strict false` there are no errors (exit code 0): the parameter silently becomes `any` and checking inside the function is switched off.
2. `tsc` reports `error TS2322: Type 'string' is not assignable to type 'number'` but `node price.ts 2` still prints `A-1: 39.98`: JavaScript coerces `"1999" * 2` to a number. A type error does not stop the run.
3. `error TS2591: Cannot find name 'process'. Do you need to install type definitions for node?` — without `@types/node` in `types` the compiler does not know the Node.js globals.

</details>

## Beginner mistakes

- ❌ Assuming `node app.ts` checks types → ✅ only `tsc` (or the editor) does.
- ❌ Writing `tsc a.ts` in a folder with `tsconfig.json` → ✅ `tsc` with no files or `tsc -p .`; in 7.0 it is an error otherwise (details in [advanced theory](advanced.en.md)).
- ❌ Turning `strict` off to "make errors go away" → ✅ fix the cause.
- ❌ Forgetting `types: ["node"]` and wondering why `node:fs` is "not found" → ✅ include the types explicitly.

## Summary

- `tsc` checks types and emits `TSxxxx` diagnostics; `--noEmit` means check only.
- Types are erased: plain JavaScript remains at run time and types guarantee nothing for data from outside.
- `tsconfig.json` sets the project rules; new code is written with `strict`.
- `node file.ts` runs TypeScript but does not check it: both steps are needed.
- Including the Node.js types (`types: ["node"]`) is a separate step.

**Next:** a `string` instead of a `number` is the first example of basic types. Which primitives, arrays and tuples exist and how type inference works is in the module [Basic types](../02-basic-types/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · JavaScript environment](../../../javascript/modules/01-environment/overview.en.md)
- Next: [02 · Basic types](../02-basic-types/overview.en.md)

## Sources

- [TypeScript: tsc CLI](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TSConfig Reference: strict](https://www.typescriptlang.org/tsconfig/#strict)
- [Announcing TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
