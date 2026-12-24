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
updated: 2026-12-24
---

# Declaration files: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and, where possible, run on Node.js 24.15. The example's files sit in one folder.

## What this module is about

A lot of JavaScript code is written without types: old modules of a project, packages from npm, variables inserted by a bundler. TypeScript cannot infer their types itself and while types are absent they are `any`, that is unprotected. A declaration file `.d.ts` describes the types of already existing JavaScript without executing anything. The module shows how to connect unchecked JavaScript to a project: a module next to it, a package without types, a global variable. The running example is price formatting and tax from an old library. It builds on modules and `tsconfig.json` ([module 08](../08-modules-and-tsconfig/basics.en.md)), function description ([module 04](../04-functions/basics.en.md)) and JavaScript modules ([JavaScript: modules](../../../javascript/modules/09-modules/basics.en.md)).

By the end of the module the reader can:

- write a `.d.ts` for a neighboring JavaScript file;
- understand the error `TS7016` and three ways to remove it;
- describe a package without types through `declare module`;
- declare a global name and know that a declaration does not create a value;
- understand that `declaration: true` creates a `.d.ts` from TypeScript.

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

## An analogy: a label on an unmarked jar

JavaScript code is a jar without a label: what is inside is unknown and the compiler by default treats the contents as anything (`any`). A `.d.ts` file is the label: "inside: a function `formatPrice(number, string?)`, returns a string". It neither changes nor fills the jar — it only describes. If the label lies the jar does not change and the program breaks at run time: the compiler trusts the label.

```mermaid
flowchart LR
    M[main.ts] --> L[legacy.js]
    LD[legacy.d.ts] -.->|types for| L
    M --> X[node_modules/legacy-tax]
    TD[types.d.ts: declare module] -.->|types for| X
    M --> G[APP_NAME]
    GD[globals.d.ts: declare const] -.->|name for| G
```

## A scenario: three sources of JavaScript without types

The file `main.ts` uses three things that have no types: the module `legacy.js` from the same project, the package `legacy-tax` (only JavaScript is in `node_modules`) and the global variable `APP_NAME` which the environment will provide. A declaration is added for each of them in turn. `strict`, `noEmit` and `allowImportingTsExtensions` are on in `tsconfig.json`; the files:

```ts
// main.ts
import { formatPrice, VERSION } from "./legacy.js";
import { taxCents } from "legacy-tax";

const net = 1999;
const tax = taxCents(net, 19);
console.log(formatPrice(net + tax), VERSION, APP_NAME);

// legacy.js
export function formatPrice(cents, currency) {
  return (cents / 100).toFixed(2) + " " + (currency || "EUR");
}
export const VERSION = "1.0";

// legacy.d.ts
export declare function formatPrice(cents: number, currency?: string): string;
export declare const VERSION: string;

// node_modules/legacy-tax/index.js
export function taxCents(amount, ratePercent) {
  return Math.round((amount * ratePercent) / 100);
}

// types.d.ts
declare module "legacy-tax" {
  export function taxCents(amount: number, ratePercent: number): number;
}

// globals.d.ts
declare const APP_NAME: string;
```

```text
$ npx tsc -p .            # only main.ts and legacy.js, no declarations yet
main.ts(1,38): error TS7016: Could not find a declaration file for module './legacy.js'. '.../legacy.js' implicitly has an 'any' type.
main.ts(2,26): error TS7016: Could not find a declaration file for module 'legacy-tax'. '.../node_modules/legacy-tax/index.js' implicitly has an 'any' type.
  Try `npm i --save-dev @types/legacy-tax` if it exists or add a new declaration (.d.ts) file containing `declare module 'legacy-tax';`
main.ts(6,46): error TS2304: Cannot find name 'APP_NAME'.

$ npx tsc -p .            # after adding legacy.d.ts
main.ts(2,26): error TS7016: Could not find a declaration file for module 'legacy-tax'. ...
main.ts(6,46): error TS2304: Cannot find name 'APP_NAME'.

$ npx tsc -p .            # after adding types.d.ts
main.ts(6,46): error TS2304: Cannot find name 'APP_NAME'.

$ npx tsc -p .            # after adding globals.d.ts
(no output, exit code 0)

$ node main.ts            # types are fine, but the variable does not exist at run time
ReferenceError: APP_NAME is not defined

$ node run.js             # run.js sets globalThis.APP_NAME = "shop" and imports main.ts
23.79 EUR 1.0 shop
```

### Walkthrough

- The first `tsc` run without declarations gives three errors and the first and second are `TS7016`: "Could not find a declaration file for module". Because of the `noImplicitAny` mode (a part of `strict`) a module without types does not silently become `any` but demands a decision. The hint in the error text lists both paths: a `@types/…` package (if it exists) or a file with `declare module`.
- `legacy.d.ts` stands next to `legacy.js` and has the same name: `tsc` picks it up itself. The keyword `declare` states that the implementation exists elsewhere and `currency?: string` reflects that the argument is optional — in JavaScript this is visible from `currency || "EUR"`. After adding the file two errors remain; the call `formatPrice("19.99")` is now rejected: `Argument of type 'string' is not assignable to parameter of type 'number'`.
- There is no `.d.ts` file for the package `legacy-tax` so a module is declared in `types.d.ts`: `declare module "legacy-tax" { export function taxCents(...) }`. The short form `declare module "legacy-tax";` without a body also removes the error but all the contents become `any` — in the check the assignment `const s: string = taxCents(1, 2)` did not cause an error. Describe only the functions that are used: it is quick and types protect the calls.
- A global name is declared in a file without `import` and `export` (otherwise it is a module and the declaration does not become global): `declare const APP_NAME: string`. After that `tsc` is silent (exit code 0). But a declaration creates nothing: `node main.ts` fails with `ReferenceError: APP_NAME is not defined`. The value must be set by a bundler or launch code — in the scenario it is `run.js` where `globalThis.APP_NAME = "shop"` and the result is `23.79 EUR 1.0 shop` (1999 plus tax 19% — 380 cents — equals 2379).
- Declarations check only the calling side. If `legacy.d.ts` declared `formatPrice` as returning a `number` the compiler would believe it: the error would show at run time. So for popular packages the vetted types from `@types/…` (DefinitelyTyped) are taken and custom declarations are kept small.

## When to use what

| Situation | Solution |
|---|---|
| your own JavaScript file | `name.d.ts` next to it or `allowJs` + `checkJs` |
| an npm package without types | `npm i -D @types/package` if it exists |
| no `@types` | `declare module "package" { ... }` in a `.d.ts` |
| quick and without checking | `declare module "package";` (all `any`) |
| a global variable | `declare const NAME: T` in a file without `import`/`export` |
| your own package in TypeScript | `declaration: true`, `types` in `package.json` |
| extend another package's type | declaration merging, `declare module` with an `interface` |

Comparison: in C# libraries have metadata in the assembly itself, in Python types are shipped as `.pyi` files and the `py.typed` marker ([Python: types](../../../python/modules/01-environment/basics.en.md)) — `.d.ts` plays the same role. An alternative to declarations is rewriting the module in TypeScript or turning on `allowJs` with `checkJs` and the compiler will infer types itself from JSDoc comments and code; this is more costly for others' packages but convenient for your own JavaScript during a gradual migration.

## Try it yourself

1. Replace `types.d.ts` with `declare module "legacy-tax";` and write `const s: string = taxCents(1, 2);`. Will there be an error?
2. Call `formatPrice("19.99")` after adding `legacy.d.ts`. What does `tsc` say?
3. Declare `declare const APP_NAME: string;` but do not set a value and run `node main.ts`. What happens?

<details>
<summary>Answers</summary>

1. No: the short form makes all imports `any` so the assignment passes (`tsc` finishes with exit code 0). Checking of calls is lost — describe the needed functions.
2. `error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.`
3. `tsc` does not object while `node` fails: `ReferenceError: APP_NAME is not defined`. A declaration describes a value but does not create it.

</details>

## Summary

- A `.d.ts` describes the types of existing JavaScript and executes nothing.
- The error `TS7016` means the module has no declarations: install `@types/…` or write your own.
- `declare module "x" { ... }` describes a package; the short form makes it `any`.
- Global names are declared in a file without `import`/`export`; the value must appear at run time.
- The compiler trusts declarations: a wrong declaration breaks the program at run time.

**Next:** in the scenario the project was one small package while a real codebase is several packages built in the right order and referring to each other. How to organize the build is in the module [Build and monorepos](../16-build-and-monorepos/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)

## Sources

- [TypeScript Handbook: Declaration Files — Introduction](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)
- [TypeScript Handbook: Declaration Files — Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [TypeScript: Modules Reference — Ambient modules](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
