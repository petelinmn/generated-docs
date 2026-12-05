---
title: "Monorepo setup: basics"
lang: en
track: typescript
kind: recipe
doc: basics
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Monorepo setup: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on TypeScript 7.0.2, Node.js 24.15 and npm 11 (dependency installation is offline: workspace packages are linked locally).

## Structure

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

## Root files

The root has `package.json` with `workspaces` and scripts, a `tsconfig.json` with references only and a shared `tsconfig.base.json`:

```json
// package.json
{
  "name": "root",
  "private": true,
  "workspaces": [
    "packages/*"
  ],
  "scripts": {
    "build": "tsc -b",
    "clean": "tsc -b --clean"
  }
}
```

```json
// tsconfig.json
{
  "files": [],
  "references": [
    {
      "path": "./packages/core"
    },
    {
      "path": "./packages/app"
    }
  ]
}
```

```json
// tsconfig.base.json
{
  "compilerOptions": {
    "composite": true,
    "declaration": true,
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "skipLibCheck": true,
    "types": []
  }
}
```

## Package configuration

A package inherits the base settings and points to its dependencies with references (`composite` is inherited from the base file):

```json
// packages/app/tsconfig.json
{
  "extends": "../../tsconfig.base.json",
  "compilerOptions": {
    "rootDir": "src",
    "outDir": "dist"
  },
  "include": [
    "src"
  ],
  "references": [
    {
      "path": "../core"
    }
  ]
}
```

## Building and running

`npm install` links the packages, `npm run build` runs `tsc -b`:

```console
$ npm install
added 2 packages
$ npm run build
$ node packages/app/dist/main.js
3
```

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)

## Sources

- [npm: Workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces)
- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [TSConfig: extends](https://www.typescriptlang.org/tsconfig/#extends)
