---
title: "Environment and tools: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Environment and tools: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Checked on TypeScript 7.0.2, Node.js 24.15.

## Two ways to run

| Way | Checks types | `enum` | When |
|---|---|---|---|
| `tsc` → `node out/app.js` | yes | yes | build and publish |
| `node app.ts` | no | no (flag needed) | scripts, simple services |
| `tsx app.ts` | no | yes | development, `enum`, wide compatibility |

In every case checking is a separate `tsc --noEmit` step: it usually goes into a `typecheck` script in `package.json`.

The Node.js documentation marks type stripping as stable. It replaces annotations with whitespace, so line numbers in stack traces stay correct and no source maps are needed.

## What cannot be erased

`enum` emits code, so `node` stops:

```console
$ node enum.ts
enum.ts:1
enum Color { Red, Green }
^^^^^^^^^^^^^^^^^^^^^^^^^
console.log(Color.Green);

SyntaxError [ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX]: TypeScript enum is not supported in strip-only mode
```

There are two ways out. The transform flag:

```console
$ node --experimental-transform-types enum.ts
1
```

or `tsx`:

```console
$ tsx enum.ts
1 Red
```

The best option is not to use such syntax and to tell the compiler so: `erasableSyntaxOnly` forbids `enum`, constructor parameter properties and `namespace` with code:

```text
a.ts(1,6): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
a.ts(2,23): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
a.ts(3,11): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
```

## Extensions in imports

Node.js requires an extension in relative imports, so a `.ts` file writes `./util.ts`. The compiler does not allow that by default:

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

For running without a build the answer is `allowImportingTsExtensions` (allowed together with `noEmit`):

```console
$ tsc -p .  # allowImportingTsExtensions: true
(no output, exit code 0)
$ node main.ts
42
```

If `.ts` is compiled to `.js`, use `rewriteRelativeImportExtensions`: the compiler rewrites `./util.ts` to `./util.js` in the output.

## Importing types

Node.js does not know `User` is a type. A plain import stays in the code and fails at run time:

```console
$ node main.ts
main.ts:1
import { User, version } from "./types.ts";
         ^^^^
SyntaxError: The requested module './types.ts' does not provide an export named 'User'
```

Mark types with `type`:

```console
$ node main.ts
Ann 1
```

The `verbatimModuleSyntax` option makes the compiler require that marker and not drop imports "by guess":

```text
main.ts(1,10): error TS1484: 'User' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.
```

## Recommended configuration for Node.js

The Node.js documentation for running `.ts` recommends this base (TypeScript 5.8 and newer):

```json
{
  "compilerOptions": {
    "noEmit": true,
    "target": "esnext",
    "module": "nodenext",
    "rewriteRelativeImportExtensions": true,
    "erasableSyntaxOnly": true,
    "verbatimModuleSyntax": true
  }
}
```

Node.js itself does not read `tsconfig.json`: the file is for `tsc` and the editor.

## Best practices

- Keep `strict` on from day one; tightening later costs more.
- Separate checking from running: `typecheck` (`tsc --noEmit`) and `start` scripts.
- Set `types` explicitly: the list of type packages is visible in the configuration.
- Pin the `typescript` version in `devDependencies`: diagnostics change between versions.
- Do not commit `out/` and `dist/`: add them to `.gitignore`.

## Common mistakes

- ❌ `tsc a.ts` when a `tsconfig.json` exists → ✅ `tsc -p .`; in 7.0 it is an error otherwise:

```console
$ tsc a.ts  # a tsconfig.json exists in the folder
error TS5112: tsconfig.json is present but will not be loaded if files are specified on commandline. Use '--ignoreConfig' to skip this error.
```

- ❌ Assuming a type error stops file output → ✅ by default `.js` is still created; `noEmitOnError` can stop it:

```console
a.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
out/a.js was emitted despite the error
```

```console
a.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
nothing emitted
```

- ❌ Not including Node.js types:

```text
a.ts(1,30): error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

✅ install `@types/node` and add `"types": ["node"]`.

## Comparison with other tracks

- Python: annotations exist at runtime too, but an external tool checks them ([mypy/pyright](../../../python/modules/09-type-hints/overview.en.md)); in TypeScript checking is built into the compiler and no annotations exist at runtime.
- C#: type checking is part of compilation to IL; in TypeScript compilation yields JS and does not guarantee that data matches the types.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [01 · JavaScript environment](../../../javascript/modules/01-environment/overview.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)

## Sources

- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
- [TSConfig: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)
- [TSConfig: verbatimModuleSyntax](https://www.typescriptlang.org/tsconfig/#verbatimModuleSyntax)
- [TSConfig: allowImportingTsExtensions](https://www.typescriptlang.org/tsconfig/#allowImportingTsExtensions)
- [TSConfig: noEmitOnError](https://www.typescriptlang.org/tsconfig/#noEmitOnError)
