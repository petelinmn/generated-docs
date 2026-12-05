---
title: "Library publishing: expert"
lang: en
track: typescript
kind: recipe
doc: expert
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Library publishing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11.

## Dual delivery: ESM and CommonJS

For the package to work through both `import` and `require`, each entry point has two conditions. The second build is done with esbuild; the declarations for CommonJS live in a `.d.cts` file (here a copy of `.d.ts`):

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

## Reference

| Field or step | Purpose | Verified |
|---|---|---|
| `exports` | public entry points and conditions | yes |
| the `types` condition | the path to `.d.ts` | yes |
| `import` / `require` conditions | different files for ESM and CommonJS | yes |
| `files` | the package contents | yes |
| `npm pack --dry-run` | the file list without publishing | yes |
| self-reference by the package name | a check by the consumer | yes |
| `.d.cts` | declarations for CommonJS | yes (a copy) |
| top-level `main`, `module`, `types` | fallback fields for old tools | not run |
| `publishConfig`, `provenance`, `npm publish` | publishing | not run |
| `sideEffects` | a hint for bundlers | not run |

> ⚠️ Check: checking declaration compatibility with a tool (for example `arethetypeswrong`), the `sideEffects` field, `npm publish` with `provenance` — see the documentation; not run here (nothing was published).

## Internals

Node.js and TypeScript resolve `import "mylib"` through `exports`: the first matching entry by conditions (`import`, `require`, `types`, `default`) is chosen. For a CommonJS consumer TypeScript chooses declarations by extension: `.d.cts` corresponds to `.cjs`.

## Gotchas

- **A copy of `.d.ts` as `.d.cts` works for simple types:** with complex dependencies between modules a full declaration build for CommonJS is needed.
- **The `ERR_PACKAGE_PATH_NOT_EXPORTED` error** for paths outside `exports` is intentional (verified).
- **Dual delivery risks the "two copies" problem:** the state of a module loaded as both ESM and CommonJS is not shared.
- **`npm publish` is irreversible:** a version can be taken down only in a limited way, so run `--dry-run` first.

## Trade-offs and alternatives

- **ESM only:** simpler; CommonJS consumers use dynamic `import()` (or `require` of ESM in newer Node.js versions).
- **A bundler (`tsup`, `unbuild`) or `tsc` + esbuild:** bundlers combine the steps but add a dependency.
- **A monorepo and publishing several packages:** see the [recipe](../monorepo-setup/overview.en.md).

> ⚠️ Check: the ability to `require` ESM modules in Node.js 24 and the comparison with `tsup`/`unbuild` — see the documentation; not run.

## Interview questions

<details><summary>1. What does a consumer get when installing a package?</summary>

Built JavaScript, `.d.ts` declarations and `package.json`; sources only if they ended up in the package.

→ [basics](basics.en.md#what-goes-into-the-package)

</details>

<details><summary>2. Why the `exports` field?</summary>

It defines the public entry points and closes the rest; it sets the `types`, `import`, `require` conditions.

→ [basics](basics.en.md#packagejson-and-tsconfigjson)

</details>

<details><summary>3. How do you check a package without publishing?</summary>

`npm pack --dry-run` for the file list, a self-reference by the package name and a type check with a separate configuration.

→ [basics](basics.en.md#what-goes-into-the-package)

</details>

<details><summary>4. What does the `files` field give?</summary>

It limits the package contents, excluding sources and tests.

→ [basics](basics.en.md#what-goes-into-the-package)

</details>

<details><summary>5. What happens on importing a file outside `exports`?</summary>

The `ERR_PACKAGE_PATH_NOT_EXPORTED` error.

→ [advanced level](advanced.en.md#closed-internals)

</details>

<details><summary>6. How do you check types through the consumer's eyes?</summary>

A separate file and configuration that import the package by name.

→ [advanced level](advanced.en.md#type-checking-through-the-consumers-eyes)

</details>

<details><summary>7. Why is the `types` condition put first?</summary>

Conditions are checked in order; `default` matches any request and shadows the later ones.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>8. How do you organize dual delivery?</summary>

Two conditions (`import`, `require`) with separate files and declarations (`.d.ts`, `.d.cts`), a second build (for example esbuild).

→ [expert level](expert.en.md#dual-delivery-esm-and-commonjs)

</details>

<details><summary>9. What is the risk of dual delivery?</summary>

Two copies of a module with different state when loaded from ESM and CommonJS.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>10. Why `--dry-run` first?</summary>

Publishing is irreversible; a dry run shows the package contents.

→ [expert level](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)
- [Monorepo](../monorepo-setup/overview.en.md)

## Sources

- [Node.js: Package exports](https://nodejs.org/api/packages.html#exports)
- [Node.js: Dual CommonJS/ES module packages](https://nodejs.org/api/packages.html#dual-commonjses-module-packages)
- [TypeScript: Modules — Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
