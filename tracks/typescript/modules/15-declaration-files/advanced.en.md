---
title: "Declaration files: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Declaration files: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Module patterns

`declare module "*.svg"` describes all imports that match the pattern — useful for assets handled by a bundler:

`types.d.ts`:

```ts
declare module "*.svg" {
  const url: string;
  export default url;
}
```

`logo.svg`:

```text
<svg/>
```

```ts
import url from "./logo.svg";
const s: string = url;
console.log(s);
```

## Declarations for modules with export =

A CommonJS module with `export =` is imported with the form `import x = require(...)` (in a `.cts` file):

`m.cts`:

```text
function name() { return "m"; }
export = { name };
```

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"]},"include":["*.ts","*.cts","*.mts"]}
```

```ts
import m = require("./m.cjs");
console.log(m.name());
```

```text
m
```

## Module augmentation

A `declare module "./lib.js"` block inside a module file **extends** an existing module: the interfaces merge, so `Options` gets a new field:

`lib.ts`:

```ts
export interface Options { name: string }
export const x = 1;
```

```ts
import type { Options } from "./lib.js";

declare module "./lib.js" {
  interface Options { verbose?: boolean }
}

const o: Options = { name: "x", verbose: true };
console.log(o);
```

```text
{ name: 'x', verbose: true }
```

## Augmenting global types

In a module file global types are extended inside `declare global`:

```ts
export {};

declare global {
  interface Array<T> {
    last(): T | undefined;
  }
}

Array.prototype.last = function () {
  return this[this.length - 1];
};
console.log([1, 2, 3].last());
```

```text
3
```

## Declaration merging

Interfaces with the same name in the same scope merge into one:

```ts
interface Box { w: number }
interface Box { h: number }

const b: Box = { w: 1, h: 2 };
console.log(b);
```

```text
{ w: 1, h: 2 }
```

A function can be merged with a `namespace` — this is how functions with properties are described:

```ts
function greet(n: string) {
  return "hi " + n;
}
namespace greet {
  export const lang = "en";
}
console.log(greet("x"), greet.lang);
```

```text
hi x en
```

## Overloads in declarations

Several `declare function` declarations with one name form overloads; the matching one is chosen by the arguments:

```ts
declare function parse(s: string): number;
declare function parse(s: string, radix: 16): bigint;

const a: number = parse("1");
const b: bigint = parse("ff", 16);
export { a, b };
```

## Types in package.json

If a package ships its own declarations the compiler takes them from the `types` field or from the `types` condition in `exports`. In this example the declaration says that `hello()` returns `string`:

```ts
import { hello } from "typed-pkg";
const s: number = hello();
```

```text
main.ts(2,7): error TS2322: Type 'string' is not assignable to type 'number'.
```

Publishing details are in module 16 and the recipe.

## skipLibCheck

Errors inside `.d.ts` files are checked unless `skipLibCheck` is set:

`bad.d.ts`:

```ts
export const x: Missing;
```

```ts
import { x } from "./bad.js";
console.log(x);
```

```text
bad.d.ts(1,17): error TS2304: Cannot find name 'Missing'.
```

With `skipLibCheck: true` checking of declarations is skipped and the error goes unnoticed; the option is on in the starter `tsconfig.json` (`tsc --init`):

`bad.d.ts`:

```ts
export const x: Missing;
```

```ts
import { x } from "./bad.js";
console.log(typeof x);
```

## Common mistakes

- **The declaration is not picked up** — the file is not in `include` or is declared in a module rather than as a global.
- **`declare module "x";` as a permanent solution** — all types of the package become `any`.
- **Augmentation without an `import`** — a `declare module "x"` block in a file without `import`/`export` declares a new module instead of extending.
- **`skipLibCheck: true` hides errors** in declarations — enable it deliberately.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [11 · Mapped and template literal types](../11-mapped-and-template-literal-types/overview.en.md)

## Sources

- [TypeScript Handbook: Declaration Merging](https://www.typescriptlang.org/docs/handbook/declaration-merging.html)
- [TypeScript Handbook: Modules .d.ts](https://www.typescriptlang.org/docs/handbook/declaration-files/templates/module-d-ts.html)
- [TypeScript Handbook: Publishing](https://www.typescriptlang.org/docs/handbook/declaration-files/publishing.html)
