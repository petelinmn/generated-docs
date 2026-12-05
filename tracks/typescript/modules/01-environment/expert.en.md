---
title: "Environment and tools: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Environment and tools: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Checked on TypeScript 7.0.2, Node.js 24.15.

## Reference

### The tsc command

| Call | What it does |
|---|---|
| `tsc` | compiles the project from `tsconfig.json` in the current folder |
| `tsc -p <path>` (`--project`) | a project by file or by a folder with `tsconfig.json` |
| `tsc --init` | creates `tsconfig.json` with recommended values |
| `tsc --noEmit` | check without writing files |
| `tsc --watch` (`-w`) | watches files and re-checks |
| `tsc --showConfig` | prints the final configuration |
| `tsc --build` (`-b`) | builds referenced projects, only the out-of-date ones |
| `tsc --ignoreConfig` | ignore the found `tsconfig.json` (needed for `tsc file.ts` when one exists) |
| `tsc --version`, `--help`, `--help --all` | help |
| `--checkers N`, `--builders N`, `--singleThreaded` | parallelism in 7.0 (experimental: `--checkers`, `--builders`) |

### Defaults in 7.0

| Option | Value |
|---|---|
| `strict` | `true` |
| `module` | `esnext` (per the release post) |
| `target` | `es2025` per `tsc --help` (the version before `esnext`) |
| `types` | `[]` |
| `noUncheckedSideEffectImports` | `true` |
| `esModuleInterop` | `true` (`false` is an error) |
| `rootDir` | `./` |
| `libReplacement` | `false` |

### Options removed in 7.0

`target: es5`, `downlevelIteration`, `moduleResolution: node`/`node10`/`classic`, `module: amd`/`umd`/`systemjs`/`none`, `baseUrl`, `esModuleInterop: false`, `allowSyntheticDefaultImports: false`, `alwaysStrict: false`.

### The strict family

| Option | Finds |
|---|---|
| `strictNullChecks` | `null`/`undefined` used as a value of another type |
| `noImplicitAny` | parameters and variables with an implicit `any` |
| `strictFunctionTypes` | contravariance of function parameters |
| `strictBindCallApply` | types in `bind`/`call`/`apply` |
| `strictPropertyInitialization` | class fields without initialization |
| `noImplicitThis` | implicit `this: any` |
| `useUnknownInCatchVariables` | `catch (e)` types `e` as `unknown` |
| `alwaysStrict` | `"use strict"` in the output |

### Node.js and `.ts`

| What | Behaviour (Node.js 24) |
|---|---|
| Extensions | required in imports: `./a.ts` |
| `.ts` | format from `type` in the nearest `package.json` |
| `.mts` / `.cts` | always ESM / CommonJS |
| `.tsx` | not supported |
| `enum`, `namespace` with code, parameter properties, `import x = require()` | `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`, needs `--experimental-transform-types` |
| `--no-strip-types` | disables stripping |
| Decorators | not transformed, parse error |
| `node_modules` | `.ts` inside is not processed |
| tsconfig `paths` | not supported; use `imports` with `#` |
| `tsconfig.json` | not read by the runtime |

## Internals

The compiler goes through stages: the scanner and parser build a syntax tree, the binder links names to symbols, the checker verifies types, the emitter writes `.js`, `.d.ts` and source maps. Since 7.0 all of this is a native program written in Go; some checking work can run in parallel (`--checkers`).

Type stripping in Node.js is a different operation: it builds no types at all and replaces annotation syntax with whitespace. That is why `node app.ts` is fast, sees no errors and does not understand constructs that need code generation.

A rule follows: what `tsc` checks and what the runtime erases are different questions. The `erasableSyntaxOnly` and `verbatimModuleSyntax` options reconcile them, so that what the author sees matches what the runtime executes.

## Gotchas

- **Output is created despite type errors.** A type is not a guarantee that no `.js` appears:

```console
a.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
out/a.js was emitted despite the error
```

- **A type does not protect data.** Types are erased, so a value of another type flows on without complaint if the error is hidden (`as`, `any`):

```console
$ node app.ts
Ann not a number
```

- **`tsc file.ts` next to `tsconfig.json`** is an error in 7.0:

```console
$ tsc a.ts  # a tsconfig.json exists in the folder
error TS5112: tsconfig.json is present but will not be loaded if files are specified on commandline. Use '--ignoreConfig' to skip this error.
```

- **A `.ts` in an import** does not compile without the right option (TS5097):

```ts
import { double } from "./util.ts";
console.log(double(21));
```

Compiler errors:

```text
snippet.ts(1,24): error TS5097: An import path can only end with a '.ts' extension when 'allowImportingTsExtensions' is enabled.
```

```text
42
```

- **A type imported as a value** breaks the run in Node.js:

```console
$ node main.ts
main.ts:1
import { User, version } from "./types.ts";
         ^^^^
SyntaxError: The requested module './types.ts' does not provide an export named 'User'
```

- **Without `types`, Node.js types are not visible:**

```text
a.ts(1,30): error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| `tsc` for checking and building | the single source of truth on types | a separate step in the workflow |
| `node app.ts` | nothing to install | erasable syntax only, no checks |
| `tsx` | `enum`, convenient development | no type checking, an extra dependency |
| Bundlers (esbuild, swc, vite) | speed, bundling | they do not check types either; keep `tsc --noEmit` beside them |

## Interview questions

<details><summary>1. Does `tsc` erase types, and does it change program behaviour?</summary>

Types are erased when JavaScript is emitted; behaviour is defined by the JS code. Types affect only diagnostics (and a few constructs, such as `enum` and `namespace`, that emit code).

→ [basics](basics.en.md)

</details>

<details><summary>2. Does Node.js check types on `node app.ts`?</summary>

No. Node.js 24 strips annotations (type stripping) without checking; type errors are found only by `tsc --noEmit` or the editor.

→ [basics](basics.en.md)

</details>

<details><summary>3. What does `strict` give, and what changed about it by default in TypeScript 7.0?</summary>

`strict` enables a family of checks (`strictNullChecks`, `noImplicitAny`, `strictFunctionTypes`, `strictBindCallApply`, `strictPropertyInitialization`, `noImplicitThis`, `useUnknownInCatchVariables`, `alwaysStrict`). In 7.0 `strict` is `true` by default.

→ [basics](basics.en.md)

</details>

<details><summary>4. Why does `node app.ts` fail on `enum`?</summary>

An `enum` emits code, while type stripping can only erase. Fixes: `--experimental-transform-types`, running through `tsx`, or replacing `enum` with an `as const` object and enabling `erasableSyntaxOnly`.

→ [advanced](advanced.en.md)

</details>

<details><summary>5. What is `erasableSyntaxOnly` for?</summary>

It forbids syntax that cannot simply be erased: `enum`, `namespace` with code, constructor parameter properties, `import x = require()`. The code is then guaranteed to run in Node.js without transformation.

→ [advanced](advanced.en.md)

</details>

<details><summary>6. Why `import type` / `verbatimModuleSyntax`?</summary>

Node.js erases annotations but does not know which import is a type. A type import without `type` stays in the code and fails at runtime. `verbatimModuleSyntax` forces you to write `type` explicitly and keeps other imports as they are.

→ [advanced](advanced.en.md)

</details>

<details><summary>7. What happens on `tsc a.ts` when the folder has a `tsconfig.json`?</summary>

In TypeScript 7.0 this is an error: files on the command line are not allowed when a `tsconfig.json` is present, unless `--ignoreConfig` is passed.

→ [expert](expert.en.md)

</details>

<details><summary>8. Does `tsc` emit JavaScript when there are type errors?</summary>

Yes, by default it emits and exits with an error code. To stop emitting, use `noEmitOnError`.

→ [expert](expert.en.md)

</details>

<details><summary>9. Why does `import { double } from "./util.ts"` not compile?</summary>

A `.ts` extension in an import is allowed only with `allowImportingTsExtensions` (with `noEmit`) or `rewriteRelativeImportExtensions`; otherwise TS5097.

→ [expert](expert.en.md)

</details>

<details><summary>10. Why is `node:fs` not found without `types` in `tsconfig`?</summary>

In 7.0 `types` defaults to `[]`: `@types/*` packages are not picked up automatically. You need `"types": ["node"]` (or `["*"]` for the old behaviour).

→ [expert](expert.en.md)

</details>

<details><summary>11. How does `tsc` differ from `tsx` and `node file.ts`?</summary>

`tsc` checks types (and can emit JS); `node file.ts` and `tsx` only run, erasing types; `tsx` also transforms `enum` and handles more import styles.

→ [advanced](advanced.en.md)

</details>

<details><summary>12. What options were removed in TypeScript 7.0?</summary>

Among others: `target: es5`, `downlevelIteration`, `moduleResolution: node10`/`classic`, `baseUrl`, the `amd`/`umd`/`systemjs` module kinds.

→ [expert](expert.en.md)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)

## Sources

- [Announcing TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/)
- [TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: tsc CLI Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
