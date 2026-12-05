---
title: "Library publishing: advanced"
lang: en
track: typescript
kind: recipe
doc: advanced
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Library publishing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15, npm 11.

## Closed internals

Everything not listed in `exports` is unavailable from outside. An attempt to import an internal file gives an error although the file is in `dist`:

```console
$ npx tsc -p .
$ node deep.mjs   # import "mylib/dist/internal.js"
node:internal/modules/esm/resolve:310
  return new ERR_PACKAGE_PATH_NOT_EXPORTED(
         ^

Error [ERR_PACKAGE_PATH_NOT_EXPORTED]: Package subpath './dist/internal.js' is not defined by "exports" in package.json imported from deep.mjs
  code: 'ERR_PACKAGE_PATH_NOT_EXPORTED'
}

Node.js v24.15.0
(exit code 1)
```

## Type checking through the consumer's eyes

The `consumer.ts` file imports the package by name and is checked with a separate configuration. A type error in the usage (`add` returns `number`) is visible to the consumer thanks to `.d.ts`:

`consumer.ts`:

```ts
import { add, type Options } from "mylib";

const o: Options = { precision: 2 };
const n: string = add(1, 2);
console.log(o, n);
```

```console
$ npx tsc -p .
$ npx tsc -p tsconfig.consumer.json
consumer.ts(4,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 1)
```

## Common mistakes

- **An empty or missing `exports`:** internal files become public API.
- **The `types` condition after `default`:** TypeScript will not reach the declarations (conditions are checked in order).
- **Sources and tests ended up in the package:** `files` or `.npmignore` was forgotten.
- **Publishing without a check from the consumer's side:** everything works inside the project, but not outside.

> ⚠️ Check: the order of conditions in `exports` and the behaviour of TypeScript with `types` after `default` — see the Node.js and TypeScript documentation; not run in this recipe.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [15 · Declaration files](../../modules/15-declaration-files/overview.en.md)

## Sources

- [Node.js: Package exports](https://nodejs.org/api/packages.html#exports)
- [TypeScript: Modules — Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [npm: npm-pack](https://docs.npmjs.com/cli/v11/commands/npm-pack)
