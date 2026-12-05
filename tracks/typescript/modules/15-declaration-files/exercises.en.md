---
title: "Exercises: declaration files"
lang: en
track: typescript
kind: module
doc: exercises
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: declaration files

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Types for JavaScript

**Task:** write `legacy.d.ts` for `legacy.js` (a function `greet(name)` and a constant `VERSION`) and call `greet` from TypeScript.

**Expected result:** `hi Ann 1.0`.

<details><summary>Hint</summary>

`export declare function …`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A module pattern

**Task:** describe the `*.svg` import as a string and import `logo.svg`.

**Expected result:** compilation passes.

<details><summary>Hint</summary>

`declare module "*.svg"` and `export default`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Module augmentation

**Task:** add an optional field `verbose` to the `Options` interface from `lib.ts` with `declare module` and use it.

**Expected result:** `{ name: 'x', verbose: true }`.

<details><summary>Hint</summary>

a `declare module "./lib.js"` block inside a module file.

</details>

<details><summary>Solution</summary>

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

</details>
