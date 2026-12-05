---
title: "Exercises: library publishing"
lang: en
track: typescript
kind: recipe
doc: exercises
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Exercises: library publishing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Build and self-reference

**Task:** build the `mylib` package and import it by name.

**Expected result:** `node check.mjs` prints 3.

<details><summary>Hint</summary>

`exports` with the `types` and `default` conditions.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 What is in the package

**Task:** print the list of files of the future package.

**Expected result:** the list has `dist/…` and `package.json`, no `src/`.

<details><summary>Hint</summary>

`files` and `npm pack --dry-run`.

</details>

<details><summary>Solution</summary>

```console
$ npx tsc -p .
$ npm pack --dry-run   # list of files in the tarball
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
package.json
```

</details>

## 3. 🔴 Dual delivery

**Task:** add a CommonJS build and check `import` and `require`.

**Expected result:** both variants print 3.

<details><summary>Hint</summary>

the `import` and `require` conditions, esbuild and `.d.cts`.

</details>

<details><summary>Solution</summary>

```json
// package.json
{
  "name": "mylib",
  "version": "1.0.0",
  "type": "module",
  "exports": {
    ".": {
      "import": {
        "types": "./dist/index.d.ts",
        "default": "./dist/index.js"
      },
      "require": {
        "types": "./dist/index.d.cts",
        "default": "./dist/index.cjs"
      }
    }
  },
  "files": [
    "dist"
  ]
}
```

```console
$ npx tsc -p .
$ npx esbuild src/index.ts --format=cjs --outfile=dist/index.cjs
$ cp dist/index.d.ts dist/index.d.cts
$ node check.mjs   # ESM
3
$ node check.cjs   # CommonJS
3
```

</details>
