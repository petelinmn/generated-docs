---
title: "Library publishing: basics"
lang: en
track: typescript
kind: recipe
doc: basics
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Library publishing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on TypeScript 7.0.2, Node.js 24.15 and npm 11. The package is called `mylib`.

## package.json and tsconfig.json

`type: "module"` makes `.js` ESM. The `exports` field lists the entry points; for TypeScript the `types` condition comes first. The `files` field keeps only `dist` in the package:

```json
// package.json
{
  "name": "mylib",
  "version": "1.0.0",
  "type": "module",
  "exports": {
    ".": {
      "types": "./dist/index.d.ts",
      "default": "./dist/index.js"
    }
  },
  "files": [
    "dist"
  ]
}
```

The build configuration emits JavaScript and declarations to `dist`:

```json
// tsconfig.json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "skipLibCheck": true,
    "types": [],
    "declaration": true,
    "rootDir": "src",
    "outDir": "dist"
  },
  "include": [
    "src"
  ]
}
```

## Building and checking by the package name

A package can be imported by its own name (self-reference works when `exports` is set) — that is a check through the consumer's eyes:

```console
$ npx tsc -p .
$ ls dist
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
$ node check.mjs   # imports the package by its own name
3
```

## What goes into the package

The `npm pack --dry-run` command shows the list of files of the future archive without publishing anything. The sources (`src/`) are not included thanks to `files`; `package.json` is always included:

```console
$ npx tsc -p .
$ npm pack --dry-run   # list of files in the tarball
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
package.json
```

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [08 · Modules and tsconfig](../../modules/08-modules-and-tsconfig/overview.en.md)
- [15 · Declaration files](../../modules/15-declaration-files/overview.en.md)

## Sources

- [Node.js: Package exports](https://nodejs.org/api/packages.html#exports)
- [npm: package.json — files](https://docs.npmjs.com/cli/v11/configuring-npm/package-json#files)
- [TypeScript: Publishing](https://www.typescriptlang.org/docs/handbook/declaration-files/publishing.html)
