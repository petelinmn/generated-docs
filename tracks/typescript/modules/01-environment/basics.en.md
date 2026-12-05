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
updated: 2026-12-04
---

# Environment and tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` and run on TypeScript 7.0.2, Node.js 24.15, tsx 4.23.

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

## Beginner mistakes

- ❌ Assuming `node app.ts` checks types → ✅ only `tsc` (or the editor) does.
- ❌ Writing `tsc a.ts` in a folder with `tsconfig.json` → ✅ `tsc` with no files or `tsc -p .`; in 7.0 it is an error otherwise (details in [advanced theory](advanced.en.md)).
- ❌ Turning `strict` off to "make errors go away" → ✅ fix the cause.
- ❌ Forgetting `types: ["node"]` and wondering why `node:fs` is "not found" → ✅ include the types explicitly.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · JavaScript environment](../../../javascript/modules/01-environment/overview.en.md)
- Next: [02 · Basic types](../02-basic-types/overview.en.md)

## Sources

- [TypeScript: tsc CLI](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TSConfig Reference: strict](https://www.typescriptlang.org/tsconfig/#strict)
- [Announcing TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
