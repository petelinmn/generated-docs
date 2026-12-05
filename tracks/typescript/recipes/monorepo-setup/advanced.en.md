---
title: "Monorepo setup: advanced"
lang: en
track: typescript
kind: recipe
doc: advanced
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Monorepo setup: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15, npm 11.

## Incremental builds

The `stamp.mjs` file remembers the modification time of the built files and after the next build shows what was rebuilt. When nothing changed, `tsc -b` does nothing; an edit in the app rebuilds only the app; a new export in `core` rebuilds both `core` and the dependent `app`:

```console
$ npm install
added 2 packages
$ npx tsc -b   # first build
$ node stamp.mjs save
$ npx tsc -b   # nothing changed
$ node stamp.mjs
core: unchanged
app: unchanged
$ # edit packages/app/src/main.ts
$ npx tsc -b
$ node stamp.mjs
core: unchanged
app: rebuilt
$ # add an export to packages/core/src/index.ts (the public types change)
$ npx tsc -b
$ node stamp.mjs
core: rebuilt
app: rebuilt
```

## Changing only a function body

If only the implementation in `core` changes and the public types stay the same, only `core` is rebuilt: the `.d.ts` files did not change, and `app` stays as it was:

```console
$ npm install
added 2 packages
$ npx tsc -b
$ node stamp.mjs save
$ # change only the body of add in packages/core/src/index.ts
$ npx tsc -b
$ node stamp.mjs
core: rebuilt
app: unchanged
```

## Cleaning

`tsc -b --clean` removes the build output of all projects in the graph; afterwards `dist` is empty (the `ls` command prints nothing):

```console
$ npm install
added 2 packages
$ npx tsc -b
$ npx tsc -b --clean
$ ls packages/*/dist
```

## An error in a dependent package

Type errors are shown with the package path, and the build of dependents stops:

```console
$ npm install
added 2 packages
$ npx tsc -b
packages/app/src/main.ts(3,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 2)
```

## Common mistakes

- **No `references` in the dependent package:** `tsc -p packages/app` looks for the `@demo/core` types in `dist`, which may not exist (see below).
- **`rootDir` is not set:** extra paths end up in `dist`.
- **Overlapping `include`:** files of one package end up in another project.
- **Running `tsc` without `-b`:** dependencies are not rebuilt.

Without references to `core`, building `app` alone sees that the dependency is not built:

```console
$ npm install
added 2 packages
$ npx tsc -p packages/app
packages/app/src/main.ts(1,21): error TS2307: Cannot find module '@demo/core' or its corresponding type declarations.
(exit code 2)
```

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [20 · Compiler performance](../../modules/20-compiler-performance/overview.en.md)

## Sources

- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [TypeScript: Build Mode](https://www.typescriptlang.org/docs/handbook/project-references.html#build-mode-for-typescript)
- [npm: Workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces)
