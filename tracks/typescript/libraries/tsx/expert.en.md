---
title: "tsx: expert"
lang: en
track: typescript
kind: library
doc: expert
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15.

## Reference

| What | Purpose | Notes |
|---|---|---|
| `tsx file.ts [args]` | run a file | verified above |
| `.ts`, `.mts`, `.cts` | file types | `.mts` is ESM, `.cts` is CommonJS (verified) |
| `paths` | aliases from `tsconfig.json` | verified; `baseUrl` is removed in TypeScript 7 |
| `enum`, `namespace` | constructs with code | work in tsx, not in `node file.ts` (verified) |
| `node --import tsx file.ts` | a loader for `node` | verified |
| `tsx watch file.ts` | restart on change | interactive mode |
| `--tsconfig <path>` | another configuration file | |
| type checking | not performed | `tsc --noEmit` |

> ⚠️ Check: `tsx watch`, the `--tsconfig` flag and the other CLI options — see the tsx documentation; they were not run in these materials.

## Internals

tsx uses esbuild to transform sources on the fly and attaches to Node.js through module loading hooks. The results of the transformation are cached.

> ⚠️ Check: the cache layout and the esbuild version inside tsx 4.23 — see the tsx documentation and sources; not verified.

## Gotchas

- **Code with type errors runs:** verified in the basics (`typeof n` is printed for `n: number = "..."`).
- **`enum` does not work in `node file.ts`:** verified above; this is an error of built-in type stripping.
- **`paths` without `baseUrl`:** paths are relative to `tsconfig.json`.
- **The extension decides the module system:** `.cts` has no `import`/`export` and has `require`.
- **Is a build needed?** For production the decision is yours; tsx adds a loader and start-up time.

## Trade-offs and alternatives

- **tsx or `node file.ts`:** the built-in option has no dependencies but no `enum` and `namespace`.
- **tsx or a build (`tsc`, esbuild):** tsx is simpler for scripts; a build is for publishing and production (see [module 16](../../modules/16-build-and-monorepos/overview.en.md)).
- **tsx or `ts-node`:** both run without a build; the comparison of speed and ESM compatibility was not verified.

> ⚠️ Check: the comparison with `ts-node` on speed and ESM support.

## Interview questions

<details><summary>1. What does tsx do?</summary>

It runs `.ts` directly: erases types (via esbuild) and supports ESM, CommonJS and `paths`.

→ [basics](basics.en.md#running-a-file)

</details>

<details><summary>2. Does tsx check types?</summary>

No: code with type errors runs; checking is done by `tsc --noEmit`.

→ [basics](basics.en.md#types-are-not-checked)

</details>

<details><summary>3. How does tsx choose the module system?</summary>

By the extension and `package.json`: `.mts` is ESM, `.cts` is CommonJS.

→ [basics](basics.en.md#esm-and-commonjs)

</details>

<details><summary>4. How do you pass arguments to a script?</summary>

After the file name: they end up in `process.argv.slice(2)`.

→ [basics](basics.en.md#command-line-arguments)

</details>

<details><summary>5. Do `paths` aliases work?</summary>

Yes, tsx resolves them; in TypeScript 7 without `baseUrl` the paths are written relative to `tsconfig.json`.

→ [advanced theory](advanced.en.md#paths-from-tsconfig)

</details>

<details><summary>6. Why does `enum` not run in `node file.ts`?</summary>

Built-in type stripping does not generate code; `enum` gives an error, and tsx works around it.

→ [advanced theory](advanced.en.md#enum-tsx-and-nodejs-built-in-type-stripping)

</details>

<details><summary>7. How do you attach tsx to `node`?</summary>

`node --import tsx file.ts`.

→ [advanced theory](advanced.en.md#attaching-to-node---import)

</details>

<details><summary>8. What to use instead of `enum`?</summary>

An `as const` object and a type from its values.

→ [advanced theory](advanced.en.md#common-mistakes)

</details>

<details><summary>9. Is tsx suitable for production?</summary>

The decision is yours: it adds a loader and start-up time; for publishing, JavaScript is usually built.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. When is `node file.ts` better?</summary>

For simple files without `enum` and `namespace`, when a dependency is not wanted.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../../modules/08-modules-and-tsconfig/overview.en.md)
- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)

## Sources

- [tsx: Getting started](https://tsx.is/getting-started)
- [tsx: Node.js enhancement](https://tsx.is/node)
- [Node.js: Running TypeScript natively](https://nodejs.org/api/typescript.html)
