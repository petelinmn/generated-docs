---
title: "Declaration files: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Declaration files: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and, where possible, run on Node.js 24.15. The example's files sit in one folder.

## A .d.ts next to JavaScript

A `.d.ts` file describes the types of the JavaScript file with the same name. The `declare` keyword says that the implementation exists elsewhere:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet, VERSION } from "./legacy.js";
console.log(greet("Ann"), VERSION);
```

```text
hi Ann 1.0
```

Now a call with a wrong argument fails the check:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet } from "./legacy.js";
greet(1);
```

```text
main.ts(2,7): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

Without a `.d.ts` the compiler does not know the types of the JavaScript file and says so:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

```ts
import { greet } from "./legacy.js";
console.log(greet("Ann"));
```

```text
main.ts(1,23): error TS7016: Could not find a declaration file for module './legacy.js'. 'legacy.js' implicitly has an 'any' type.
```

## A package without types

A package without declarations causes the same error TS7016, and the compiler suggests two solutions — an `@types/…` package or a file with `declare module`:

```ts
import x from "no-types-pkg";
console.log(x);
```

```text
main.ts(1,15): error TS7016: Could not find a declaration file for module 'no-types-pkg'. 'node_modules/no-types-pkg/index.js' implicitly has an 'any' type.
  Try `npm i --save-dev @types/no-types-pkg` if it exists or add a new declaration (.d.ts) file containing `declare module 'no-types-pkg';`
```

A quick fix is the shorthand form of `declare module`: all imports become `any`.

`types.d.ts`:

```ts
declare module "no-types-pkg";
```

```ts
import x from "no-types-pkg";
const n: string = x.anything.goes();       // x is any
console.log(typeof n);
```

It is better to describe the part you need:

`types.d.ts`:

```ts
declare module "no-types-pkg" {
  const value: number;
  export default value;
}
```

```ts
import x from "no-types-pkg";
const n: number = x;
console.log(n);
```

## @types packages

Types for many JavaScript packages are published separately in the `@types` scope (the DefinitelyTyped project): for the package `express` it is `@types/express`. Such a package is installed as a development dependency. If `tsconfig.json` sets a `types` array, only the listed packages are included (see [module 08](../08-modules-and-tsconfig/overview.en.md)).

## Global declarations

Names created by the environment (for example a variable injected by a bundler) are declared in a `.d.ts` file without `import`/`export`. `declare var` is also visible through `globalThis`:

`globals.d.ts`:

```ts
declare var APP_VERSION: string;
```

```ts
console.log(typeof globalThis.APP_VERSION, APP_VERSION.toUpperCase());
```

`declare const` creates a global name, but it is not on `globalThis`:

`globals.d.ts`:

```ts
declare const APP_VERSION: string;
```

```ts
console.log(globalThis.APP_VERSION);
```

```text
main.ts(1,24): error TS2339: Property 'APP_VERSION' does not exist on type 'typeof globalThis'.
```

## Generating declarations

With `"declaration": true` the compiler creates `.d.ts` from the sources; `emitDeclarationOnly` writes only them. Private class members lose their types in the declaration:

`src/a.ts`:

```ts
export interface P { x: number }
export function mk(x: number): P { return { x }; }
export const k = mk(1);
export class C {
  private n = 1;
  get(): number { return this.n; }
}
```

```console
$ npx tsc -p .
```

`types/a.d.ts`:

```ts
export interface P {
    x: number;
}
export declare function mk(x: number): P;
export declare const k: P;
export declare class C {
    private n;
    get(): number;
}
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)

## Sources

- [TypeScript Handbook: Declaration Files — Introduction](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)
- [TypeScript Handbook: Declaration Files — Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [TypeScript: Modules Reference — Ambient modules](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
