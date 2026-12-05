---
title: "Build and monorepos: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Build and monorepos: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, npm 11, Node.js 24.15, esbuild 0.28.2.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `tsc -p .` | check and build by `tsconfig.json` | writes files unless `noEmit` |
| `tsc --noEmit` | check only | the basis of CI checking |
| `tsc -b` | project build mode | builds by `references`, skips up-to-date |
| `--listEmittedFiles` | show the files written | |
| `composite` | a project usable in `references` | enables `declaration` and `.tsbuildinfo` storage |
| `references` | dependencies between projects | point to a folder or `tsconfig.json` |
| `files: []` | a root "solution" `tsconfig` | just a list of references |
| `outDir`, `rootDir` | where to write and read from | `rootDir` is needed in TypeScript 7 when sources are not in the root |
| `emitDeclarationOnly` | only `.d.ts` | paired with a bundler |
| `workspaces` | the repository's packages (npm) | `npm install` creates links |
| `exports` with `types` | entry points and package types | see [module 15](../15-declaration-files/overview.en.md) |
| esbuild `--bundle --format=esm --outfile` | bundle into one file | does not check types |

> ⚠️ Check: the list of additional build-mode flags (`--clean`, `--force`, `--watch`, `--verbose`) and the exact set of what `composite` enables — taken from the documentation, not verified by running.

## Internals

In `-b` mode the compiler builds a project graph from `references`, walks it from dependencies to dependents and for each project decides whether the output is up to date by comparing input files with outputs and with data from `.tsbuildinfo`. A dependent project reads the referenced one's types from its `.d.ts` in `outDir`, not from the sources, so the referenced project must be built first. A bundler (esbuild) parses each file on its own, removing types without analysing them; that makes it fast but unaware of type errors. npm workspaces create links to the repository's packages in `node_modules`, so `import "@demo/core"` resolves like an ordinary package.

## Gotchas

- **A bundler bundles code with type errors** (see the basic theory): neither esbuild nor similar tools replace `tsc --noEmit`.
- **`.d.ts` and JavaScript use different extensions.** The import is written with `.js` (see [module 08](../08-modules-and-tsconfig/overview.en.md)) although the source is `.ts`.
- **Stopping at the first dependency error:** `tsc -b` does not build dependent projects until the error is fixed (see the advanced theory).
- **A forgotten `composite`** in a referenced project is error TS6306.
- **Without `rootDir`** the `dist` structure is undefined, and in TypeScript 7 the compiler demands it explicitly.
- **Linked packages are visible only after `npm install`:** without the links in `node_modules` an import by name will not resolve.

## Trade-offs and alternatives

- **`tsc` or a bundler:** `tsc` checks and builds but does not bundle; a bundler is fast but needs a separate type check.
- **Project references or a single `tsconfig`:** references speed up rebuilds and set boundaries but complicate configuration; a small project is fine with one `tsconfig`.
- **npm workspaces or other managers (pnpm, Yarn):** the principle is the same — linking packages; commands and install policy differ.
- **Monorepo tools (Nx, Turborepo):** add caching and task running over the graph; not needed for small repositories.

## Interview questions

<details><summary>1. How does type checking differ from building?</summary>

Checking finds type errors (`tsc`); building turns code into JavaScript. Bundlers (esbuild) bundle code without checking types.

→ [basics](basics.en.md#type-checking-and-building-are-different-jobs)

</details>

<details><summary>2. Why `tsc --noEmit` next to a bundler?</summary>

The bundler does not check types; `tsc --noEmit` checks them without creating files.

→ [basics](basics.en.md#type-checking-and-building-are-different-jobs)

</details>

<details><summary>3. What are `outDir` and `rootDir` for?</summary>

`outDir` is where to write the result, `rootDir` is the source root for the output structure; in TypeScript 7 without an explicit `rootDir` error TS5011 occurs.

→ [basics](basics.en.md#tsc-checking-and-building)

</details>

<details><summary>4. What does `tsc -b` do?</summary>

It builds projects by `references` in dependency order, skipping up-to-date ones.

→ [advanced theory](advanced.en.md#a-monorepo-workspaces-and-project-references)

</details>

<details><summary>5. What is required of a project pointed to by `references`?</summary>

`"composite": true` (otherwise TS6306).

→ [advanced theory](advanced.en.md#composite-is-required-for-referenced-projects)

</details>

<details><summary>6. What happens on an error in a dependency project?</summary>

`tsc -b` reports the error and does not build the projects that depend on it.

→ [advanced theory](advanced.en.md#an-error-in-a-dependency)

</details>

<details><summary>7. What are npm workspaces?</summary>

The `workspaces` field in the root `package.json`: `npm install` links the repository's packages in `node_modules`, and they are imported by name.

→ [advanced theory](advanced.en.md#a-monorepo-workspaces-and-project-references)

</details>

<details><summary>8. How does an application get a monorepo package's types?</summary>

From the `.d.ts` in the package's `dist` through the `types` condition in `exports`; so the package must be built before the application.

→ [advanced theory](advanced.en.md#a-monorepo-workspaces-and-project-references)

</details>

<details><summary>9. Why does a bundler not replace `tsc`?</summary>

It parses each file separately and strips types without analysing them: errors are not detected.

→ [expert theory](expert.en.md#internals)

</details>

<details><summary>10. When are project references not needed?</summary>

For a small project with one `tsconfig`: they complicate configuration without noticeable benefit.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>11. What does `files: []` do in the root `tsconfig.json`?</summary>

It makes the root file a "solution" file: it only lists projects in `references` and compiles nothing itself.

→ [expert theory](expert.en.md#reference)

</details>

<details><summary>12. Why `emitDeclarationOnly`?</summary>

When a bundler builds the code, `tsc` produces only the `.d.ts`.

→ [advanced theory](advanced.en.md#separating-roles)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)
- Monorepo

## Sources

- [TypeScript Handbook: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [TSConfig: composite](https://www.typescriptlang.org/tsconfig/#composite)
- [esbuild: API](https://esbuild.github.io/api/)
- [npm: workspaces](https://docs.npmjs.com/cli/using-npm/workspaces)
