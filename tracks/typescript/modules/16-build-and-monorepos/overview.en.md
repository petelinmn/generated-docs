---
title: "Build and monorepos"
lang: en
track: typescript
kind: module
doc: overview
slug: 16-build-and-monorepos
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Build and monorepos

🌐 [Русский](overview.ru.md) · **English**

> Building TypeScript projects and monorepos: `tsc` and bundlers (esbuild, Vite, rolldown), project references (`composite`, `tsc -b`) and npm workspaces.

## In short

TypeScript has to be turned into JavaScript and also type-checked. These are two different jobs: `tsc` does both, while fast bundlers (for example esbuild) only strip types and bundle files, so type checking is run separately (`tsc --noEmit`). For several packages in one repository use **npm workspaces** (packages see each other by name) and **project references** (`composite`, `references`, `tsc -b`): they build projects in dependency order and skip unchanged ones. The previous module is [15 · Declaration files](../15-declaration-files/overview.en.md), the next is [17 · Type system internals](../17-type-system-internals/overview.en.md).

## Key ideas

- `tsc` checks types and writes `.js` and `.d.ts`; `tsc --noEmit` only checks.
- Bundlers (esbuild, Vite, rolldown) bundle fast but do not check types.
- For a library `tsc` generates the `.d.ts` (`declaration`, `emitDeclarationOnly`) and the bundler generates the code.
- `composite: true` and `references` turn packages into projects with links; `tsc -b` builds them in the right order.
- A referenced project must have `composite: true`; an error in it stops the build of its dependents.
- npm workspaces link the repository's packages through links in `node_modules`.
- In TypeScript 7 an explicit `rootDir` is needed for builds.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| A small Node.js project | `tsc` (`outDir`) |
| A web app or a one-file bundle | a bundler + `tsc --noEmit` |
| A library | a bundler or `tsc`, plus `.d.ts` from `tsc` |
| Several packages in a repository | npm workspaces + project references |
| Quick re-checking of changes | `tsc -b` (skips unchanged) |

- ❌ Do not rely on a bundler as a type check: it bundles code with errors too.
- ❌ Do not set up project references for two files: it is extra configuration.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `tsc` and bundlers, `outDir`/`rootDir`, type checking separate from building |
| [2. Advanced theory](advanced.en.md) | workspaces, project references, `tsc -b`, `composite`, separating roles |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 16-build-and-monorepos level 5` |
| 6. Tests | not created yet — `/learn typescript 16-build-and-monorepos level 6` |

## Related materials

- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- Monorepo
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [Compiler performance](../20-compiler-performance/overview.en.md) — measurements, incremental, isolatedDeclarations
- [Library publishing](../../recipes/library-publishing/overview.en.md) — `exports`, types, ESM and CommonJS
- [Monorepo setup (recipe)](../../recipes/monorepo-setup/overview.en.md) — workspaces, project references, `tsc -b`
