---
title: "tsx"
lang: en
track: typescript
kind: library
doc: overview
slug: tsx
part: 2
levels: [1, 2, 3, 4]
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx

🌐 [Русский](overview.ru.md) · **English**

> tsx runs TypeScript files in Node.js with a single command: it erases types and understands ESM, CommonJS and `tsconfig.json` paths; it does not check types.

## In short

`tsx` is "Node.js that understands TypeScript": the command `tsx file.ts` runs a file directly, with no separate compilation step. It works with ESM and CommonJS, handles `.ts`, `.mts`, `.cts`, `.tsx`, supports `paths` from `tsconfig.json` and handles features that plain Node.js type stripping does not accept (for example `enum`). `tsx` does not check types: for checking you need `tsc --noEmit`. It is used for scripts, quick experiments and running tests; for production the code is usually built (see [module 16](../../modules/16-build-and-monorepos/overview.en.md)).

## Key ideas

- `tsx file.ts` runs a file; arguments are passed as in Node.js.
- Types are erased but not checked.
- `.mts`, `.cts`, ESM and CommonJS work without configuration.
- `paths` from `tsconfig.json` are resolved.
- `enum` and other constructs that need code generation work (unlike `node file.ts`).
- `node --import tsx file.ts` attaches the same loader to plain `node`.
- For type checking, use `tsc --noEmit` separately.

## Minimal example

`hello.ts`:

```ts
interface User {
  name: string;
}

const u: User = { name: "Ann" };
console.log(`hello, ${u.name}`);
```

```console
$ npx tsx hello.ts
hello, Ann
```

## When to use and when not

| Situation | Choice |
|---|---|
| A script, a prototype, a utility | tsx |
| Running ESM+TypeScript without a build | tsx |
| A production service | built JavaScript |
| Type checking is needed | `tsc --noEmit` |
| Simple `.ts` without `enum` | `node file.ts` (built-in type stripping) |

- ❌ Do not treat running through tsx as a type check: it also runs code with errors.
- ❌ Do not use it instead of a build in production without a conscious decision.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | running, arguments, no type checking, ESM and CommonJS |
| [2. Advanced theory](advanced.en.md) | `paths`, `enum`, attaching to `node` through `--import` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript tsx level 5` |
| 6. Tests | not created yet — `/learn typescript tsx level 6` |

## Related materials

- [08 · Modules and tsconfig](../../modules/08-modules-and-tsconfig/overview.en.md)
- [16 · Build and monorepos](../../modules/16-build-and-monorepos/overview.en.md)
- [vitest](../vitest/overview.en.md)
