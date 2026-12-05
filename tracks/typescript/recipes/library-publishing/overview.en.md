---
title: "Library publishing"
lang: en
track: typescript
kind: recipe
doc: overview
slug: library-publishing
part: 3
levels: [1, 2, 3, 4]
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Library publishing

🌐 [Русский](overview.ru.md) · **English**

> Recipe: publish a TypeScript library so that it can be imported from both ESM and CommonJS, with types and with no extra files in the package.

## In short

The consumer gets not your sources but a built package: JavaScript, `.d.ts` declaration files and `package.json`. The recipe builds the package with `tsc` (JavaScript and `.d.ts`), describes entry points with the `exports` field with a `types` condition, limits the package contents with the `files` field and checks the result: an import by the package name, a type check from the consumer's side and the file list of `npm pack --dry-run`. For dual delivery (ESM and CommonJS) a second build and the `import` and `require` conditions are added. The recipe builds on [module 08](../../modules/08-modules-and-tsconfig/overview.en.md), [module 15](../../modules/15-declaration-files/overview.en.md) and [module 16](../../modules/16-build-and-monorepos/overview.en.md).

## Key ideas

- `exports` is the only public interface of the package; everything else is closed.
- Put the `types` condition first and `default` last.
- `files` limits the package contents (`npm pack --dry-run` shows them).
- Check the package through the consumer's eyes, not from the sources.
- Dual delivery needs separate declarations for CommonJS (`.d.cts`).
- The version and changes follow semantic versioning.
- Publishing is irreversible: run a dry run first.

## Minimal example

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

## When to use and when not

| Situation | Approach |
|---|---|
| A library for external consumers | a built package with `exports` and `.d.ts` |
| ESM consumers only | ESM without CommonJS |
| An internal monorepo package | you can ship sources ([recipe](../monorepo-setup/overview.en.md)) |
| CommonJS is needed | dual delivery |

- ❌ Do not publish source `.ts` instead of built code without a reason.
- ❌ Do not leave `exports` empty: the internals become public.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `package.json`, `exports`, `files`, `npm pack --dry-run` |
| [2. Advanced theory](advanced.en.md) | closed internals, consumer-side checks, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript library-publishing level 5` |
| 6. Tests | not created yet — `/learn typescript library-publishing level 6` |

## Related materials

- [08 · Modules and tsconfig](../../modules/08-modules-and-tsconfig/overview.en.md)
- [15 · Declaration files](../../modules/15-declaration-files/overview.en.md)
- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)
- [Monorepo](../monorepo-setup/overview.en.md)
