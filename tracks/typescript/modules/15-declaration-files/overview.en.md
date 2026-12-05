---
title: "Declaration files"
lang: en
track: typescript
kind: module
doc: overview
slug: 15-declaration-files
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Declaration files

🌐 [Русский](overview.ru.md) · **English**

> TypeScript declaration files (`.d.ts`): how to describe types for JavaScript code, `@types` packages, `declare module`, declaration merging and augmenting other modules.

## In short

A `.d.ts` file contains only types, no code: it describes the shape of a JavaScript module so the compiler can check its use. Types live in the package itself (`types` or `exports` in `package.json`), in a separate `@types/…` package from DefinitelyTyped, in the project's own `.d.ts` file, or are produced by the compiler with `declaration: true`. If an import has no declarations, `tsc` reports TS7016. Other people's types can be extended: by interface merging and `declare module`. The previous module is [14 · Testing: vitest](../14-testing-vitest/overview.en.md), the next is [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md).

## Key ideas

- A `.d.ts` describes code but contains no implementation; `declare` marks "this exists at run time".
- Next to `legacy.js` a file `legacy.d.ts` gives the types for the import `./legacy.js`.
- A package without types gives error TS7016; it can be fixed with `declare module "name";` (everything is `any`) or a full description.
- `declare var` creates a global name that is also visible through `globalThis`; `declare const` is not.
- A `.d.ts` file with `import`/`export` becomes a module, and its top-level declarations stop being global; globals are then declared in `declare global { … }`.
- Interfaces with the same name merge; that is how other people's types are extended.
- `declaration: true` makes `tsc` generate `.d.ts` for a library.

## Minimal example

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet, VERSION } from "./legacy.js";
console.log(greet("Ann"), VERSION);
```

```text
hi Ann 1.0
```

## When to use and when not

| Task | Choice |
|---|---|
| Types for a JavaScript file next to the project | a `.d.ts` next to the file |
| Types for an npm package | `@types/name`, and if none — `declare module` |
| Importing `*.svg`, `*.css` | `declare module "*.svg"` |
| A global variable from the environment | `declare var` |
| Add a field to someone else's interface | merging or `declare module` |
| Publishing your own library | `declaration: true` |

- ❌ Do not use `declare module "x";` as a permanent solution: everything becomes `any`.
- ❌ Do not write declarations for your own TypeScript code: the compiler generates them.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `.d.ts` next to JavaScript, `@types`, packages without types, global declarations, generating declarations |
| [2. Advanced theory](advanced.en.md) | module patterns, augmenting modules and global types, merging, overloads, `skipLibCheck` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 15-declaration-files level 5` |
| 6. Tests | not created yet — `/learn typescript 15-declaration-files level 6` |

## Related materials

- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [14 · Testing: vitest](../14-testing-vitest/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- Library publishing
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [Library publishing](../../recipes/library-publishing/overview.en.md) — `exports`, types, ESM and CommonJS
