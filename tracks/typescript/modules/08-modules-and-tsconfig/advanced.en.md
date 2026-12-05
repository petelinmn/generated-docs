---
title: "Modules and tsconfig: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Modules and tsconfig: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Module format: ESM and CommonJS

With `module: nodenext` the format of each file is decided by the extension and the `type` field of the nearest `package.json`: `.mts` is ESM, `.cts` is CommonJS, `.ts` follows `type` (`module` or `commonjs`). The format affects the allowed syntax. Top-level `await` cannot be used in a CommonJS file:

`package.json`:

```json
{"type": "commonjs"}
```

```ts
await Promise.resolve(1);
export {};
```

```text
main.ts(1,1): error TS1309: The current file is a CommonJS module and cannot use 'await' at the top level.
```

In an `.mts` file it is allowed:

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"],"lib":["es2023"]},"include":["*.ts","*.mts","*.cts"]}
```

```ts
const v = await Promise.resolve(5);
console.log(v);
```

```text
5
```

A `.cts` file uses the CommonJS form: `import x = require(...)` and `export =`.

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"],"lib":["es2023"]},"include":["*.ts","*.mts","*.cts"]}
```

```ts
import path = require("node:path");
console.log(path.basename("/a/b.txt"));
export = {};
```

```text
b.txt
```

An ESM file can import a CommonJS module by default and receives the `export =` value:

`a.cts`:

```text
export = { n: 1 };
```

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"],"lib":["es2023"]},"include":["*.ts","*.mts","*.cts"]}
```

```ts
import a from "./a.cjs";
console.log(a.n);
```

```text
1
```

## module and moduleResolution

| `module` | When |
|---|---|
| `nodenext` | Node.js runs the code (ESM and CommonJS together) |
| `esnext` | a bundler builds the code |
| `commonjs` | CommonJS only (`import.meta` is unavailable) |

`moduleResolution: "nodenext"` follows the Node.js rules (the `exports` field, extensions), `"bundler"` follows the bundler rules (extensions optional, `exports` supported). In TypeScript 7 the `node10` value is removed:

```text
tsconfig.json(1,54): error TS5108: Option 'moduleResolution=node10' has been removed. Please remove it from your configuration.
```

## verbatimModuleSyntax and isolatedModules

`verbatimModuleSyntax` requires `import type` for types and keeps all other imports as they are. That way single-file transpilers (esbuild, tsx, Babel) know what to erase without analysing neighbouring files:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
export type Pair = [number, number];
```

```ts
import { Pair } from "./util.js";

const p: Pair = [1, 2];
console.log(p);
```

```text
main.ts(1,10): error TS1484: 'Pair' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.
```

`isolatedModules` forbids constructs that cannot be compiled one file at a time, for example re-exporting a type without `type`:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
export type Pair = [number, number];
```

```ts
export { Pair } from "./util.js";
```

```text
main.ts(1,10): error TS1205: Re-exporting a type when 'isolatedModules' is enabled requires using 'export type'.
```

## paths and aliases

`paths` maps an import path to files. The `baseUrl` option that `paths` used to need is removed in TypeScript 7:

```text
tsconfig.json(1,35): error TS5102: Option 'baseUrl' has been removed. Please remove it from your configuration.
  Use '"paths": {"*": ["./*"]}' instead.
```

Paths in `paths` are relative to `tsconfig.json`:

`src/lib/util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "@lib/util.js";
console.log(add(1, 2));
```

```text
3
```

`tsc` does not rewrite paths in the output files: the aliases must be understood by the bundler or the runtime loader.

## extends and configuration inheritance

`extends` pulls in a base file, and the child's options override its options (`strict: false` below replaced `true`):

```console
$ npx tsc --showConfig
{
    "compilerOptions": {
        "module": "nodenext",
        "strict": false,
        "target": "es2023",
        "moduleResolution": "nodenext",
        "moduleDetection": "force"
    }
}
```

## Projects: composite and tsc -b

A project with `"composite": true` can be included in another through `references`, and `tsc -b` (build mode) builds projects in dependency order and skips unchanged ones. The root `tsconfig.json` contains `"files": []` and a list of `references`; a successful build prints nothing. More in module 16.

## More strictness options

```ts
export function f(a: number) {
  const b = 1;
}
```

```text
snippet.ts(1,19): error TS6133: 'a' is declared but its value is never read.
snippet.ts(2,9): error TS6133: 'b' is declared but its value is never read.
```

```ts
class A { run() {} }
class B extends A { run() {} }
```

```text
snippet.ts(2,21): error TS4114: This member must have an 'override' modifier because it overrides a member in the base class 'A'.
```

```ts
export function f(n: number) {
  switch (n) {
    case 1:
      console.log("one");
    case 2:
      console.log("two");
  }
}
```

```text
snippet.ts(3,5): error TS7029: Fallthrough case in switch.
```

## Dynamic import and JSON

`import()` returns a `Promise` of the module with all its types:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
const m = await import("./util.js");
const r: number = m.add(1, 2);
console.log(r);
```

```text
3
```

A JSON file is imported with `resolveJsonModule`; `nodenext` requires the import attribute `with { type: "json" }`:

`data.json`:

```json
{"port": 8080}
```

```ts
import data from "./data.json" with { type: "json" };
console.log(data.port);
```

```text
8080
```

## erasableSyntaxOnly and running without a build

Node.js can run `.ts` files by stripping types, but cannot execute constructs that need code generation (`enum`, `namespace` with values, parameter properties). `erasableSyntaxOnly` forbids them:

```ts
enum Color { Red }
console.log(Color.Red);
```

```text
snippet.ts(1,6): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
```

`rewriteRelativeImportExtensions` allows writing `./util.ts` in the sources and replaces the extension with `.js` on compilation:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "./util.ts";
console.log(add(1, 2));
```

```text
3
```

## Common mistakes

- **`./util` without an extension in `nodenext`** — error TS2835; add `.js`.
- **Node.js globals not found** — add `"types": ["node"]` and install `@types/node`.
- **Types imported without `type` under `verbatimModuleSyntax`** — error TS1484.
- **`paths` aliases work in `tsc` but not in Node.js** — `tsc` does not rewrite them.
- **`moduleResolution` does not match the runtime** — the code passes checking but does not run.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)

## Sources

- [TypeScript: Modules — Theory](https://www.typescriptlang.org/docs/handbook/modules/theory.html)
- [TypeScript: Modules — Guide for choosing compiler options](https://www.typescriptlang.org/docs/handbook/modules/guides/choosing-compiler-options.html)
- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [Node.js: Modules — TypeScript](https://nodejs.org/api/typescript.html)
