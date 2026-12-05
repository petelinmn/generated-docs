---
title: "Build and monorepos: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Build and monorepos: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, npm 11, Node.js 24.15.

## A monorepo: workspaces and project references

A repository with two packages: `@demo/core` (a library) and `@demo/app` (an application that depends on `core`). The `workspaces` field in the root `package.json` enables npm workspaces, while `references` in `tsconfig.json` link the projects for the compiler:

`package.json`:

```json
{"name":"root","private":true,"workspaces":["packages/*"]}
```

`tsconfig.json`:

```json
{"files":[],"references":[{"path":"./packages/core"},{"path":"./packages/app"}]}
```

`packages/core/package.json`:

```json
{"name":"@demo/core","version":"1.0.0","type":"module","exports":{".":{"types":"./dist/index.d.ts","default":"./dist/index.js"}}}
```

`packages/core/tsconfig.json`:

```json
{"compilerOptions":{"composite":true,"declaration":true,"module":"nodenext","target":"es2023","strict":true,"skipLibCheck":true,"types":[],"rootDir":"src","outDir":"dist"},"include":["src"]}
```

`packages/core/src/index.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

`packages/app/package.json`:

```json
{"name":"@demo/app","version":"1.0.0","type":"module","dependencies":{"@demo/core":"1.0.0"}}
```

`packages/app/tsconfig.json`:

```json
{"compilerOptions":{"composite":true,"module":"nodenext","target":"es2023","strict":true,"skipLibCheck":true,"types":[],"rootDir":"src","outDir":"dist"},"include":["src"],"references":[{"path":"../core"}]}
```

`packages/app/src/main.ts`:

```ts
import { add } from "@demo/core";
console.log(add(1, 2));
```

The commands: `npm install` creates links to the packages in `node_modules/@demo`, `tsc -b` builds the projects in dependency order (first `core`, then `app`), and `node` runs the result:

```console
$ npm install
added 2 packages
$ npx tsc -b
$ ls packages/*/dist
packages/app/dist/main.d.ts
packages/app/dist/main.js
packages/core/dist/index.d.ts
packages/core/dist/index.js
$ node packages/app/dist/main.js
3
```

The application imports `@demo/core` by name. The types come from `dist/index.d.ts` thanks to the `types` condition in the `exports` of `core` (see [module 15](../15-declaration-files/overview.en.md)), so `core` must be built before `app` — which is what `tsc -b` does.

## An error in a dependency

If a project that others depend on contains an error, `tsc -b` reports it and does not build the dependent projects:

```console
$ npx tsc -b
core/src/index.ts(1,14): error TS2322: Type 'string' is not assignable to type 'number'.
(exit code 2)
```

## composite is required for referenced projects

A project pointed to by `references` must have `"composite": true`. Without it `tsc -b` reports error TS6306:

```console
$ npx tsc -b
app/tsconfig.json(1,168): error TS6306: Referenced project 'core' must have setting "composite": true.
(exit code 2)
```

## Separating roles

A typical project with a bundler: the compiler is responsible for checking and `.d.ts` (`tsc --noEmit`, `tsc --emitDeclarationOnly`), the bundler for the code. Both tools read the same `tsconfig.json`, so options (`paths`, `target`) must be coordinated (see [module 08](../08-modules-and-tsconfig/overview.en.md)).

## Common mistakes

- **No type checking in the build** — a bundler will not report errors; add `tsc --noEmit`.
- **No `rootDir` in TypeScript 7** — error TS5011.
- **No `composite` in a referenced project** — error TS6306.
- **An application imports a neighbour package's sources through `../../`** — bypasses the package boundary; import by name.
- **`dist` in Git** — build artifacts are not committed (see `.gitignore`).

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- Monorepo
- [Library publishing](../../recipes/library-publishing/overview.en.md)

## Sources

- [TypeScript Handbook: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [npm: workspaces](https://docs.npmjs.com/cli/using-npm/workspaces)
- [Node.js: Package exports](https://nodejs.org/api/packages.html#package-entry-points)
