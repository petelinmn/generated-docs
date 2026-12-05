---
title: "Modules and tsconfig"
lang: en
track: typescript
kind: module
doc: overview
slug: 08-modules-and-tsconfig
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Modules and tsconfig

🌐 [Русский](overview.ru.md) · **English**

> TypeScript modules and configuration: `import`/`export`, ESM and CommonJS, `module`, `moduleResolution` and the key `tsconfig.json` options.

## In short

Every file with an `import` or `export` is a module. How the compiler finds imported files and which format it turns modules into is set by `module` and `moduleResolution` in `tsconfig.json`. For Node.js choose `"module": "nodenext"`: the file format is controlled by the extension (`.mts`, `.cts`) and the `type` field in `package.json`, and relative paths carry the `.js` extension. For code built by a bundler `"moduleResolution": "bundler"` fits. The other `tsconfig` options switch on strict checks and control the output files. The previous module is [07 · Classes](../07-classes/overview.en.md), the next is [09 · Utility types](../09-utility-types/overview.en.md).

## Key ideas

- `import`/`export` make a file a module; without them a file is a "script" with a global scope (with `moduleDetection: "force"` any file becomes a module).
- In `nodenext` relative imports carry the extension of the **output** file: `./util.js`, even if the source is `util.ts`.
- `import type` and `export type` are erased at compile time and create no runtime dependency.
- In `nodenext` the module format is decided by the extension and `"type"` in `package.json`: `.mts` is always ESM, `.cts` is always CommonJS.
- In TypeScript 7 `strict` is on by default and `types` is empty by default: Node.js types are added explicitly (`"types": ["node"]`).
- `tsc --showConfig` prints the resulting configuration, `tsc --init` creates a starter `tsconfig.json`.
- The `baseUrl` option and `moduleResolution: "node10"` are removed in TypeScript 7.

## Minimal example

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
export type Pair = [number, number];
```

```ts
import { add, type Pair } from "./util.js";

const p: Pair = [1, 2];
console.log(add(...p));
```

```text
3
```

## When to use and when not

| Situation | Setting |
|---|---|
| An app or library for Node.js | `module: nodenext` |
| Code built by Vite, esbuild, webpack | `module: esnext`, `moduleResolution: bundler` |
| Node.js runs the file itself without a build | `erasableSyntaxOnly`, `rewriteRelativeImportExtensions` |
| Types needed for both `tsc` and a bundler | `verbatimModuleSyntax` |

- ❌ Do not leave `moduleResolution` at a value that does not match the runtime: the code passes type checking but does not run.
- ❌ Do not copy somebody else's `tsconfig.json` wholesale: every option must be understood.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `import`/`export`, extensions in paths, `import type`, `tsconfig.json`, strict options |
| [2. Advanced theory](advanced.en.md) | ESM and CommonJS, `module`/`moduleResolution`, `paths`, `extends`, `composite`, `erasableSyntaxOnly` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 08-modules-and-tsconfig level 5` |
| 6. Tests | not created yet — `/learn typescript 08-modules-and-tsconfig level 6` |

## Related materials

- [07 · Classes](../07-classes/overview.en.md)
- [09 · Utility types](../09-utility-types/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [01 · TypeScript environment](../01-environment/overview.en.md)
- [14 · Testing: vitest](../14-testing-vitest/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [21 · TypeScript in production](../21-typescript-in-production/overview.en.md) — migrating from JavaScript, strictness, API design
- [tsx (library)](../../libraries/tsx/overview.en.md) — running TypeScript without a build
