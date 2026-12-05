---
title: "tsx: basics"
lang: en
track: typescript
kind: library
doc: basics
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on tsx 4.23.15, TypeScript 7.0.2 and Node.js 24.15.

## Running a file

A file is run with the `tsx` command; no `tsc` or `dist/` is needed:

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

## Command-line arguments

Arguments after the file name are available just as in Node.js:

`args.ts`:

```ts
console.log(process.argv.slice(2));
```

```console
$ npx tsx args.ts a --flag b
[ 'a', '--flag', 'b' ]
```

## Types are not checked

A file with a type error is rejected by `tsc` but run by tsx: types are simply erased.

```ts
const n: number = "not a number";
console.log(typeof n);
```

```text
snippet.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
```

```text
string
```

Checking is done separately: `tsc --noEmit` (see [module 08](../../modules/08-modules-and-tsconfig/overview.en.md)).

## ESM and CommonJS

The file extension selects the module system: `.mts` is ESM, `.cts` is CommonJS. This shows in `typeof require`:

```console
$ npx tsx a.mts
mts 1 undefined
```

```console
$ npx tsx b.cts
cts 2 function
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../../modules/08-modules-and-tsconfig/overview.en.md)

## Sources

- [tsx: Getting started](https://tsx.is/getting-started)
- [tsx: Node.js enhancement](https://tsx.is/node)
- [Node.js: Running TypeScript natively](https://nodejs.org/api/typescript.html)
