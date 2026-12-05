---
title: "Monorepo setup: expert"
lang: en
track: typescript
kind: recipe
doc: expert
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Monorepo setup: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15, npm 11.

## Reference

| Element | Purpose | Verified |
|---|---|---|
| `workspaces` | linking packages in npm | yes |
| `extends` | shared settings | yes |
| `composite` | the project can be referenced | yes |
| `references` | build order and boundaries | yes |
| `tsc -b` | a build along the graph | yes |
| `tsc -b --clean` | cleaning | yes |
| `tsc -b --watch`, `--force`, `--verbose` | build modes | not run |
| `npm run -w <package>` | a script of one package | not run |
| task caching (Nx, Turborepo) | speeding up large repositories | not run |

> ⚠️ Check: `tsc -b --watch/--force/--verbose`, running scripts of individual packages (`npm run -w`), a single version of dependencies (hoisting) and orchestrators (Nx, Turborepo) — see the documentation; not run here.

## Internals

`tsc -b` builds a graph of projects from `references`, checks the freshness of each (by modification times and the information in `.tsbuildinfo` files) and builds only the stale ones. Dependent projects read not sources but the `.d.ts` of the built project.

> ⚠️ Check: the exact rules of project freshness and reuse of the result when declarations are unchanged in TypeScript 7 — see the documentation; only the behaviour shown in the examples is confirmed.

## Gotchas

- **An edit of a function body** without changing public types does not rebuild dependents: verified above, `app` stayed as it was.
- **Build output (`dist`, `.tsbuildinfo`) is not committed:** add it to `.gitignore`.
- **The workspace link works after `npm install`:** without it `@demo/core` is not found.
- **Circular references are forbidden:** the project graph must be acyclic.
- **`composite` requires `declaration` and an explicit set of files (`include`).**

## Trade-offs and alternatives

- **Project references or one project:** references speed up repeated builds but complicate configuration.
- **npm workspaces, pnpm or Yarn:** they differ in how dependencies are installed and stored.
- **Orchestrators (Nx, Turborepo):** caching and parallelism for large repositories, but a new dependency.

> ⚠️ Check: the comparison of npm, pnpm and Yarn workspaces, and of Nx and Turborepo — see the documentation; not run.

## Interview questions

<details><summary>1. What links the packages of a monorepo?</summary>

npm workspaces: on `npm install` the workspace packages are linked and one package imports another by name.

→ [basics](basics.en.md#building-and-running)

</details>

<details><summary>2. Why a root `tsconfig.json` with references only?</summary>

It defines the project graph for `tsc -b` and has no files of its own (`"files": []`).

→ [basics](basics.en.md#root-files)

</details>

<details><summary>3. Why `tsconfig.base.json`?</summary>

Shared settings in one place; packages inherit them through `extends`.

→ [basics](basics.en.md#root-files)

</details>

<details><summary>4. What does `composite` do?</summary>

It makes a project referenceable: it requires declarations and an explicit set of files.

→ [basics](basics.en.md#package-configuration)

</details>

<details><summary>5. How does `tsc -b` differ from `tsc -p`?</summary>

`-b` builds the reference graph and rebuilds only stale projects; `-p` builds one project.

→ [advanced level](advanced.en.md#incremental-builds)

</details>

<details><summary>6. How do you clean the build output?</summary>

`tsc -b --clean`.

→ [advanced level](advanced.en.md#cleaning)

</details>

<details><summary>7. What happens without `references`?</summary>

Building the dependent package alone does not find the built types of the dependency.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>8. What does a dependent project read — sources or declarations?</summary>

The `.d.ts` declarations of the built project.

→ [expert level](expert.en.md#internals)

</details>

<details><summary>9. Are circular references allowed?</summary>

No, the project graph must be acyclic.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>10. When are Nx or Turborepo needed?</summary>

In large repositories: task caching and parallelism; for small ones workspaces and `tsc -b` are enough.

→ [expert level](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)
- [Library publishing](../library-publishing/overview.en.md)

## Sources

- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [npm: Workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces)
- [TSConfig: composite](https://www.typescriptlang.org/tsconfig/#composite)
