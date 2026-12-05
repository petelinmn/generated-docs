---
title: "Monorepo setup"
lang: en
track: typescript
kind: recipe
doc: overview
slug: monorepo-setup
part: 3
levels: [1, 2, 3, 4]
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Monorepo setup

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a TypeScript monorepo — npm workspaces to link packages, a shared base `tsconfig`, project references and the `tsc -b` build that rebuilds only what changed.

## In short

A monorepo keeps several packages in one repository. Three parts: npm **workspaces** link the packages together (the `@demo/app` package sees `@demo/core` without publishing), **project references** tell the compiler the build order and project boundaries, and the shared **`tsconfig.base.json`** removes duplicated settings. The `tsc -b` command builds projects in order and skips up-to-date ones. The recipe builds on [module 16](../../modules/16-build-and-monorepos/overview.en.md) and [module 20](../../modules/20-compiler-performance/overview.en.md).

## Key ideas

- `"workspaces": ["packages/*"]` — packages are linked on `npm install`.
- Each package has its own `tsconfig.json` with `composite` and `references` to its dependencies.
- The root `tsconfig.json` contains only references (`"files": []`).
- Shared settings live in `tsconfig.base.json`; packages inherit them through `extends`.
- `tsc -b` builds along the reference graph; `tsc -b --clean` removes the output.
- A consumer takes a dependency through `exports` and `types`, like an ordinary package.
- Root scripts (`build`, `clean`) give one entry point for people and CI.

## Minimal example

```text
.
├── package.json
├── tsconfig.json
├── tsconfig.base.json
└── packages
    ├── core
    │   ├── package.json
    │   ├── tsconfig.json
    │   └── src/index.ts
    └── app
        ├── package.json
        ├── tsconfig.json
        └── src/main.ts
```

```console
$ npm install
added 2 packages
$ npm run build
$ node packages/app/dist/main.js
3
```

## When to use and when not

| Situation | Approach |
|---|---|
| Several related packages with shared code | a monorepo |
| One package | an ordinary project |
| Packages must be published | see [library publishing](../library-publishing/overview.en.md) |
| A very large monorepo | caching and orchestrators (for example Nx, Turborepo) |

- ❌ Do not keep links between packages as "by relative path" (`../core/src`): project boundaries break.
- ❌ Do not forget `references`: without them `tsc -b` does not know the order.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `workspaces`, `tsconfig.base.json`, `references`, `tsc -b` |
| [2. Advanced theory](advanced.en.md) | incremental builds, cleaning, dependency errors |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript monorepo-setup level 5` |
| 6. Tests | not created yet — `/learn typescript monorepo-setup level 6` |

## Related materials

- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)
- [20 · Compiler performance](../../modules/20-compiler-performance/overview.en.md)
- [Library publishing](../library-publishing/overview.en.md)
