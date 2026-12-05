---
title: "Modules and tsconfig: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Modules and tsconfig: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Option | Purpose | Notes |
|---|---|---|
| `module` | the output module format | `nodenext`, `esnext`, `commonjs`, etc. |
| `moduleResolution` | how files are found from an import path | `nodenext`, `bundler`; `node10` removed |
| `target` | the output JavaScript version | `esnext` in the starter `tsconfig` |
| `lib` | types of built-in APIs | |
| `types` | which `@types` packages are included | empty by default |
| `strict` | a set of strict checks | on by default |
| `noEmit` | do not write files | check only |
| `outDir`, `rootDir` | where to write and read from | the folder structure is kept |
| `declaration`, `declarationMap` | `.d.ts` and their maps | needed by libraries |
| `sourceMap` | source maps | for debugging |
| `paths` | path aliases | `tsc` does not rewrite the output |
| `baseUrl` | — | removed in TypeScript 7 |
| `resolveJsonModule` | importing `.json` | `nodenext` needs `with { type: "json" }` |
| `verbatimModuleSyntax` | keep imports exactly | requires `import type` |
| `isolatedModules` | forbid constructs not compilable one file at a time | |
| `erasableSyntaxOnly` | erasable syntax only | `enum`, parameter properties forbidden |
| `rewriteRelativeImportExtensions` | `./a.ts` → `./a.js` in the output | |
| `moduleDetection` | what counts as a module | `force` — any file |
| `noUncheckedSideEffectImports` | check `import "x"` | see gotchas |
| `composite`, `references` | projects and `tsc -b` | |
| `extends` | configuration inheritance | child options override base ones |

Options that could not be checked in TypeScript 7.0.2 are not in the table; the full list is in the [TSConfig Reference](https://www.typescriptlang.org/tsconfig/).

> ⚠️ Check: the default values of `target`/`lib` in TypeScript 7.0.2 (the table gives only the value from `tsc --init`).

## Internals

The compiler builds a module graph from the files listed in `files`/`include` and finds every imported file by `moduleResolution`. It then checks the types of the whole graph and, unless `noEmit` is on, writes JavaScript and `.d.ts` for each file. `tsc` does not bundle and does not rewrite paths (except extensions with `rewriteRelativeImportExtensions`): it only checks them and keeps them in the output as they are. The `tsc -b` mode stores information about the previous build in `.tsbuildinfo` files and rebuilds only the changed projects.

## Gotchas

- **A side-effect import is checked.** `import "./nothing.js"` for a missing file gives error TS2882 (the `noUncheckedSideEffectImports` option is on by default in TypeScript 7.0.2):

```text
t.ts(1,8): error TS2882: Cannot find module or type declarations for side-effect import of './nothing.js'.
```

- **"Script" mode.** Without `import`/`export` and without `moduleDetection: "force"` two files declare shared global names:

`b.ts`:

```ts
const x = 2;
```

```ts
const x = 1;
```

```text
b.ts(1,7): error TS2451: Cannot redeclare block-scoped variable 'x'.
main.ts(1,7): error TS2451: Cannot redeclare block-scoped variable 'x'.
```

- **`import.meta` is not available everywhere.** `import.meta.dirname` and `import.meta.filename` work in ESM in Node.js 24; with `module: commonjs` the compiler reports an error:

```ts
console.log(typeof import.meta.dirname, import.meta.filename.endsWith("main.ts"));
```

```text
string true
```

```ts
export const url = import.meta.url;
```

```text
main.ts(1,20): error TS1343: The 'import.meta' meta-property is only allowed when the '--module' option is 'es2020', 'es2022', 'esnext', 'system', 'node16', 'node18', 'node20', or 'nodenext'.
```

- **`paths` does not change the output.** After compilation `dist/` still contains `@lib/util.js`, which Node.js will not find.
- **The extension is the output one.** In a `.ts` file the import `./util.js` refers to `util.ts`; forgetting this is the most common mistake when moving to ESM.
- **`type` in `package.json` affects the file kind.** The same `.ts` in folders with different `type` compiles to different formats.

## Trade-offs and alternatives

- **`nodenext` or `bundler`:** `nodenext` models Node.js faithfully, `bundler` is more convenient but allows paths Node.js will not find.
- **`tsc` or a transpiler:** esbuild, tsx and SWC are faster but do not check types — they are combined with `tsc --noEmit`.
- **`paths` aliases or workspaces:** aliases need support in the bundler, workspace packages work without it (see module 16).

## Interview questions

<details><summary>1. Why write `./util.js` and not `./util.ts` with `nodenext`?</summary>

Node loads the output file, so the path carries the output extension; the compiler maps `.js` to the source `.ts`.

→ [basics](basics.en.md#extensions-in-paths)

</details>

<details><summary>2. What does `import type` do?</summary>

It brings in only a type: the import is erased from JavaScript and cannot be used as a value.

→ [basics](basics.en.md#type-only-imports-and-exports)

</details>

<details><summary>3. How does `nodenext` differ from `bundler`?</summary>

`nodenext` follows the Node.js rules (extensions required), `bundler` follows the bundler rules (extensions optional).

→ [advanced theory](advanced.en.md#module-and-moduleresolution)

</details>

<details><summary>4. How is a file's format decided with `nodenext`?</summary>

By the extension (`.mts` is ESM, `.cts` is CommonJS) or by `type` in the nearest `package.json` for `.ts`.

→ [advanced theory](advanced.en.md#module-format-esm-and-commonjs)

</details>

<details><summary>5. What is `verbatimModuleSyntax` for?</summary>

It requires `import type` for types and keeps all other imports as they are, so transpilers need not analyse neighbouring files.

→ [advanced theory](advanced.en.md#verbatimmodulesyntax-and-isolatedmodules)

</details>

<details><summary>6. What does `isolatedModules` forbid?</summary>

Constructs that cannot be compiled one file at a time, for example re-exporting a type without `type`.

→ [advanced theory](advanced.en.md#verbatimmodulesyntax-and-isolatedmodules)

</details>

<details><summary>7. Does `tsc` rewrite `paths` aliases?</summary>

No: the output files keep the original paths, so the bundler or loader must understand the aliases.

→ [advanced theory](advanced.en.md#paths-and-aliases)

</details>

<details><summary>8. What does `erasableSyntaxOnly` give?</summary>

It forbids syntax that cannot be obtained by simply erasing types (`enum`, parameter properties), so that Node.js can run `.ts` directly.

→ [advanced theory](advanced.en.md#erasablesyntaxonly-and-running-without-a-build)

</details>

<details><summary>9. What does `strict` by default mean in TypeScript 7?</summary>

Strict checks are on without any configuration: an implicit `any` is an error.

→ [basics](basics.en.md#tsconfigjson-where-to-start)

</details>

<details><summary>10. Why is `process` not found without `types`?</summary>

In TypeScript 7 `types` is empty by default, so the `@types/node` package must be added explicitly.

→ [basics](basics.en.md#tsconfigjson-where-to-start)

</details>

<details><summary>11. What does `tsc --showConfig` do?</summary>

It prints the resulting configuration with `extends` applied and the derived values.

→ [basics](basics.en.md#tsconfigjson-where-to-start)

</details>

<details><summary>12. Why `composite` and `tsc -b`?</summary>

They let you build projects by `references` in dependency order and skip unchanged ones.

→ [advanced theory](advanced.en.md#projects-composite-and-tsc--b)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: Modules Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
