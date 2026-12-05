---
title: "TypeScript in production: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on TypeScript 7.0.2 and Node.js 24.15 with `strict`, `module: nodenext`, `lib: ["es2023"]` and `types: ["node"]` unless stated otherwise.

## Gradual migration

The plan: (1) allow JavaScript in the project, (2) turn on checking for individual files, (3) rename files to `.ts` as they become ready. First, `allowJs`:

```jsonc
// tsconfig.json
{
  "compilerOptions": {
    "allowJs": true,
    "checkJs": false,
    "noEmit": true
  },
  "include": ["src"]
}
```

With `allowJs: true` and `checkJs: false` JavaScript is part of the project but is not checked:

`src/total.js`:

```js
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}
```

```console
$ npx tsc -p .   # allowJs, checkJs: false
(no output)
```

## Checking JavaScript: checkJs and @ts-check

The `checkJs: true` option checks all `.js` files of the project at once. For a gradual move it is more convenient to put a `// @ts-check` comment at the top of a file: only that file is checked.

```console
$ npx tsc -p .   # checkJs: false; only a.js has // @ts-check
src/a.js(3,1): error TS2322: Type 'string' is not assignable to type 'number'.
```

The opposite tool is `// @ts-nocheck`: it switches off checking for a file while `checkJs` is on:

```console
$ npx tsc -p .   # checkJs: true; c.js has // @ts-nocheck
src/d.js(2,1): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Types in JavaScript: JSDoc

Types can be given with JSDoc comments without changing the file extension. An error in a call is then found just as in `.ts`:

`src/total.js`:

```js
/**
 * @param {{ price: number }[]} items
 * @returns {number}
 */
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}

total([{ price: "10" }]);
```

```console
$ npx tsc -p .
src/total.js(9,10): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Turning strictness on one flag at a time

The `strict` flag is a set of checks. In an existing project they are turned on one by one and the errors are fixed in batches. A parameter without a type is acceptable with `strict: false`; with `noImplicitAny` it is not:

`src/impl.ts`:

```ts
export function double(x) {
  return x * 2;
}
```

```console
$ npx tsc -p .   # strict: false
(no output)
```

```console
$ npx tsc -p .   # strict: false, noImplicitAny: true
src/impl.ts(1,24): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

`strictNullChecks` behaves the same way:

`src/nulls.ts`:

```ts
export function len(s: string | null): number {
  return s.length;
}
```

```console
$ npx tsc -p .   # strict: false
(no output)
```

```console
$ npx tsc -p .   # strictNullChecks: true
src/nulls.ts(2,10): error TS18047: 's' is possibly 'null'.
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [13 · Errors and validation](../13-errors-and-validation/overview.en.md)

## Sources

- [TypeScript: Migrating from JavaScript](https://www.typescriptlang.org/docs/handbook/migrating-from-javascript.html)
- [TSConfig: allowJs](https://www.typescriptlang.org/tsconfig/#allowJs)
- [TSConfig: checkJs](https://www.typescriptlang.org/tsconfig/#checkJs)
- [TypeScript: JSDoc Reference](https://www.typescriptlang.org/docs/handbook/jsdoc-supported-types.html)
