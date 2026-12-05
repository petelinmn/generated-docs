---
title: "Exercises: monorepo setup"
lang: en
track: typescript
kind: recipe
doc: exercises
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Exercises: monorepo setup

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Two packages

**Task:** create `core` and `app`, link them with workspaces and build with `tsc -b`.

**Expected result:** `node packages/app/dist/main.js` prints 3.

<details><summary>Hint</summary>

`workspaces`, `references`, `composite`.

</details>

<details><summary>Solution</summary>

```console
$ npm install
added 2 packages
$ npm run build
$ node packages/app/dist/main.js
3
```

</details>

## 2. 🟡 What was rebuilt

**Task:** change only the app and make sure that only it was rebuilt.

**Expected result:** `core: unchanged`, `app: rebuilt`.

<details><summary>Hint</summary>

`tsc -b` and comparing times.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 A dependency error

**Task:** break a type in the app and read the build error.

**Expected result:** a TS2322 error with the `packages/app` path.

<details><summary>Hint</summary>

`tsc -b` shows the package path.

</details>

<details><summary>Solution</summary>

```console
$ npm install
added 2 packages
$ npx tsc -b
packages/app/src/main.ts(3,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 2)
```

</details>
