---
title: "Declaration files: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Declaration files: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `declare function`, `declare const`, `declare var`, `declare class` | describe an existing value | no implementation |
| `declare module "name" { … }` | types for a module | in a file without `import`/`export` it declares a module |
| `declare module "name";` | shorthand | all imports are `any` |
| `declare module "*.svg"` | a pattern | matching by pattern |
| `declare global { … }` | global types from a module | only in a module file |
| `declare namespace` | a group of names | merges with a function, class, enum |
| `export =` and `import x = require()` | CommonJS modules | in `.cts` files |
| `interface` with the same name | merging | `type` does not merge |
| `types`, `typings` in `package.json` | the path to declarations | `exports` with the `types` condition |
| `@types/name` | declarations from DefinitelyTyped | included automatically if there is no `types` |
| `declaration`, `emitDeclarationOnly`, `declarationMap` | generating `.d.ts` | needs `rootDir` or a common source root |
| `skipLibCheck` | do not check `.d.ts` | on in `tsc --init` |
| `/// <reference types="…" />` | including types | rarely needed in modules |

> ⚠️ Check: the order in which the compiler looks for a package's declarations (`types`/`exports`, then `@types`) and the behaviour of `typesVersions` — taken from the documentation, not verified by running.

## Internals

For an import the compiler, following the `moduleResolution` rules, looks for a `.ts`, `.tsx`, `.d.ts` file, and for a package the `types`/`exports` field in its `package.json`, then the `@types/…` package. The found `.d.ts` is read as a set of types without code; at run time Node.js loads the real `.js`, so the declarations and the implementation must match — the compiler does not check that. A file without `import`/`export` is a script and adds declarations to the global scope; a file with them is a module. To generate `.d.ts` the compiler infers the types of exported values and writes them; private class members stay as names without types.

## Gotchas

- **A `.d.ts` with `import` stops being global.** A name from it is unavailable without an explicit import:

`globals.d.ts`:

```ts
import type { Pair } from "./util.js";
declare var APP_VERSION: string;
export type P = Pair;
```

`util.ts`:

```ts
export type Pair = [number, number];
```

```ts
console.log(APP_VERSION);
```

```text
main.ts(1,13): error TS2304: Cannot find name 'APP_VERSION'.
```

- **`declare const` does not land on `globalThis`**, `declare var` does (see the basic theory).
- **Generating declarations needs `rootDir`.** In TypeScript 7 the compiler reports an error when it is missing:

```console
$ npx tsc -p .
tsconfig.json(1,67): error TS5011: The common source directory of 'tsconfig.json' is './src'. The 'rootDir' setting must be explicitly set to this or another path to adjust your output's file layout.
```

- **An ambient `const enum` under `verbatimModuleSyntax`** is unavailable:

```ts
declare const enum Dir { Up, Down }
console.log(Dir.Up);
```

```text
snippet.ts(2,13): error TS2748: Cannot access ambient const enums when 'verbatimModuleSyntax' is enabled.
```

- **Declarations are not checked against the JavaScript.** If a `.d.ts` promises a function that does not exist, the error appears only at run time.
- **`skipLibCheck` hides errors** in declarations, including other people's.
- **Augmentation needs an existing module** with the same path; a typo in the path creates a new module.

## Trade-offs and alternatives

- **Own declarations or `@types`:** an `@types` package is maintained by the community and may lag behind the library version; own declarations are exact but need maintenance.
- **`.d.ts` or JSDoc in JavaScript:** TypeScript can check `.js` by JSDoc comments (`allowJs`, `checkJs`) — good for gradual migration (see module 21).
- **Generated or hand-written declarations for your own library:** generation is more reliable; hand-write only for other people's JavaScript.

## Interview questions

<details><summary>1. What is a `.d.ts` file?</summary>

A file with only types and no implementation: it describes the shape of JavaScript code for the compiler.

→ [basics](basics.en.md#a-dts-next-to-javascript)

</details>

<details><summary>2. What does error TS7016 mean?</summary>

The imported module has no type declarations: you need `@types/…`, your own `.d.ts` or `declare module`.

→ [basics](basics.en.md#a-package-without-types)

</details>

<details><summary>3. What is `@types`?</summary>

Packages with declarations from the DefinitelyTyped project for JavaScript libraries without their own types.

→ [basics](basics.en.md#types-packages)

</details>

<details><summary>4. How does `declare var` differ from `declare const` for global names?</summary>

`var` lands on `globalThis`, `const` does not.

→ [basics](basics.en.md#global-declarations)

</details>

<details><summary>5. How to describe an `*.svg` import?</summary>

`declare module "*.svg" { const url: string; export default url; }`.

→ [advanced theory](advanced.en.md#module-patterns)

</details>

<details><summary>6. What is module augmentation?</summary>

A `declare module "path"` block in a module file: interfaces merge with the existing ones, adding properties.

→ [advanced theory](advanced.en.md#module-augmentation)

</details>

<details><summary>7. Why `declare global`?</summary>

To extend global types (for example `Array`) from a module file.

→ [advanced theory](advanced.en.md#augmenting-global-types)

</details>

<details><summary>8. What is declaration merging?</summary>

Declarations with the same name (interfaces, namespaces and functions) combine into one.

→ [advanced theory](advanced.en.md#declaration-merging)

</details>

<details><summary>9. Why does a `.d.ts` with `import` not create global names?</summary>

It becomes a module: its declarations are visible only through an import; globals are declared in `declare global`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What does `skipLibCheck` do?</summary>

It skips checking `.d.ts` files: faster, but errors in declarations stay invisible.

→ [advanced theory](advanced.en.md#skiplibcheck)

</details>

<details><summary>11. Why is `rootDir` needed when generating declarations?</summary>

It defines the output folder structure; in TypeScript 7 the default root is the folder with `tsconfig.json`, and if the sources sit deeper (`src/`), error TS5011 occurs without an explicit `rootDir`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. Does the compiler check that a `.d.ts` matches the JavaScript?</summary>

No: a mismatch shows only at run time.

→ [expert theory](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript Handbook: Declaration Files](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)
- [TypeScript Handbook: Declaration Merging](https://www.typescriptlang.org/docs/handbook/declaration-merging.html)
- [TSConfig: declaration](https://www.typescriptlang.org/tsconfig/#declaration)
- [DefinitelyTyped](https://github.com/DefinitelyTyped/DefinitelyTyped)
