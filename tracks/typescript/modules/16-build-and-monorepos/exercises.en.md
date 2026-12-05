---
title: "Exercises: build and monorepos"
lang: en
track: typescript
kind: module
doc: exercises
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Exercises: build and monorepos

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 An esbuild bundle

**Task:** bundle `src/main.ts` (importing `src/util.ts`) into one file `dist/main.js` with esbuild and run the result.

**Expected result:** `42`.

<details><summary>Hint</summary>

`--bundle --format=esm --outfile=dist/main.js`.

</details>

<details><summary>Solution</summary>

```console
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ node dist/main.js
42
```

</details>

## 2. 🟡 An error in a dependency

**Task:** create two projects `core` and `app` with a reference and make sure a type error in `core` stops the build of `app`.

**Expected result:** a single `TS2322` error from `core`.

<details><summary>Hint</summary>

`tsc -b` in the root with `references`.

</details>

<details><summary>Solution</summary>

```console
$ npx tsc -b
core/src/index.ts(1,14): error TS2322: Type 'string' is not assignable to type 'number'.
(exit code 2)
```

</details>

## 3. 🔴 A forgotten composite

**Task:** remove `composite` from `core` and look at the errors `tsc -b` gives.

**Expected result:** error TS6306.

<details><summary>Hint</summary>

a referenced project must be `composite`.

</details>

<details><summary>Solution</summary>

```console
$ npx tsc -b
app/tsconfig.json(1,168): error TS6306: Referenced project 'core' must have setting "composite": true.
(exit code 2)
```

</details>
