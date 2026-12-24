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
updated: 2026-12-24
---

# TypeScript in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on TypeScript 7.0.2 and Node.js 24.15 with `strict`, `module: nodenext`, `lib: ["es2023"]` and `types: ["node"]` unless stated otherwise.

## What this module is about

A new TypeScript project is a rarity: more often TypeScript has to be connected to already working JavaScript code. Rewriting everything at once is risky so the migration goes in small steps and each step leaves the project working. The module shows such a path on a project of three files: `allowJs`, `// @ts-check`, types in JSDoc, turning strict flags on one at a time. The running example is computing a shop order, already written in JavaScript. It builds on `tsconfig.json` ([module 08](../08-modules-and-tsconfig/basics.en.md)), the `strict` mode ([module 01](../01-environment/basics.en.md)), errors and data validation ([module 13](../13-errors-and-validation/basics.en.md)), declarations ([module 15](../15-declaration-files/basics.en.md)) and measuring checking ([module 20](../20-compiler-performance/basics.en.md)); the code itself is from [JavaScript](../../../javascript/overview.en.md).

By the end of the module the reader can:

- connect TypeScript to a JavaScript project without rewriting (`allowJs`, `checkJs`);
- turn on checking file by file through `// @ts-check` and turn it off through `// @ts-nocheck`;
- describe types in JSDoc without changing file extensions;
- turn strict flags on one by one and read what each finds;
- plan the migration order: first checking, then types, then `.ts`.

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

## An analogy: renovating a flat without moving out

Migration is renovating a flat in which people keep living. All the walls cannot be torn down at once: room after room is changed and after each room one can live there. First the inspector is invited to only one room (`@ts-check`), then to every one (`checkJs`), then tags are hung on the furniture (JSDoc types) and only then the finish is changed to the permanent one (`.ts` and `strict`). On the way the inspector finds hidden defects — this is the benefit.

```mermaid
flowchart LR
    A[JS works] --> B["allowJs: tsc sees JS"]
    B --> C["// @ts-check in one file"]
    C --> D["checkJs: all files"]
    D --> E["JSDoc types, noImplicitAny"]
    E --> F["strictNullChecks, strict"]
    F --> G[".ts files, declarations"]
```

## A scenario: migrating the order calculation

Three JavaScript files compute an order total with the customer's discount. The code works and prints correct amounts but contains two hidden defects which only type checking reveals: in `main.js` the quantity is passed as the string `"3"` and `orders.js` does not handle an unknown customer. The migration goes in steps; below is the final state of the files and the output shows what each step finds. The project is checked with `tsc 7.0.2` under `noEmit`:

```js
// tsconfig.json (final state of the migration)
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "noEmit": true,
    "allowJs": true,
    "checkJs": true,
    "strict": true
  },
  "include": ["src"]
}

// src/pricing.js
/**
 * @typedef {{ qty: number, priceCents: number }} Line
 */

/**
 * @param {Line} line
 * @returns {number}
 */
export function lineTotal(line) {
  return line.qty * line.priceCents;
}

/**
 * @param {number} total
 * @param {number} percent
 * @returns {number}
 */
export function applyDiscount(total, percent) {
  return Math.round(total * (100 - percent) / 100);
}

// src/orders.js
// @ts-check
import { applyDiscount, lineTotal } from "./pricing.js";

/**
 * @typedef {import("./pricing.js").Line} Line
 * @typedef {{ id: number, customerId: string, lines: Line[] }} Order
 */

/** @type {Map<string, { name: string, discountPercent: number }>} */
const customers = new Map([["c1", { name: "Ann", discountPercent: 10 }]]);

/**
 * @param {Order} order
 * @returns {number}
 */
export function orderTotal(order) {
  const customer = customers.get(order.customerId);
  if (!customer) throw new Error(`unknown customer ${order.customerId}`);
  const sum = order.lines.reduce((acc, line) => acc + lineTotal(line), 0);
  return applyDiscount(sum, customer.discountPercent);
}

/**
 * @param {Order} order
 * @returns {string}
 */
export function describe(order) {
  return `order ${order.id}: ${(orderTotal(order) / 100).toFixed(2)}`;
}

// src/main.js
import { describe } from "./orders.js";

const order = { id: 1, customerId: "c1", lines: [{ qty: 2, priceCents: 1200 }, { qty: 1, priceCents: 450 }] };
console.log(describe(order));
console.log(describe({ id: 2, customerId: "c1", lines: [{ qty: 3, priceCents: 100 }] }));
```

```text
# step 0: the JavaScript project works
$ node src/main.js
order 1: 25.65
order 2: 2.70

# step 1-3: allowJs; "// @ts-check" in orders.js; checkJs: true -- all with strict: false
$ npx tsc -p .
(no output, exit code 0)

# step 4: strict: true on untyped JavaScript
$ npx tsc -p . | grep -c "error TS"
8       (7x TS7006 "implicitly has an 'any' type", 1x TS18048 "'customer' is possibly 'undefined'")

# step 5: strict: false, noImplicitAny: true
$ npx tsc -p . | grep -c "error TS"
7

# step 6: JSDoc types in pricing.js and orders.js, noImplicitAny
$ npx tsc -p .
src/main.js(5,59): error TS2322: Type 'string' is not assignable to type 'number'.

# step 7: + strictNullChecks
$ npx tsc -p .
src/main.js(5,59): error TS2322: Type 'string' is not assignable to type 'number'.
src/orders.js(19,29): error TS18048: 'customer' is possibly 'undefined'.

# the bug behind step 7, before the fix
> describe({ id: 3, customerId: "zz", lines: [] })
TypeError: Cannot read properties of undefined (reading 'discountPercent')

# step 8: fixes (qty: 3, a check for the customer), strict: true
$ npx tsc -p .
(no output, exit code 0)
$ node src/main.js
order 1: 25.65
order 2: 2.70
```

### Walkthrough

- Steps 1–3 with `strict: false` give no errors at all: parameters without types are `any` so there is nothing to check. This is a normal start: the project stays working and `tsc` already reads JavaScript and uses it for hints in the editor. The line `// @ts-check` in `orders.js` turns on checking only in this file, `checkJs: true` in all of them.
- Step 4 turns on the whole `strict` at once: eight errors. Seven of them are `TS7006` (parameters without a type), one is `TS18048` (`customer` may be `undefined`). Step 5 turns on only `noImplicitAny` and reduces the set to seven: this way flags are dealt with in turn and each commit fixes one category. The order is usually: `noImplicitAny`, then `strictNullChecks`, then the other parts of `strict`.
- Step 6 describes types with JSDoc comments (`@param`, `@returns`, `@typedef`) without changing the extension. The `TS7006` errors are gone and the first real defect is found: `src/main.js(5,59): Type 'string' is not assignable to type 'number'` — in the call of `describe` the quantity is written as the string `"3"`. The program was working: JavaScript coerced `"3" * 100` to a number and the total `2.70` was right by accident.
- Step 7 adds `strictNullChecks` and finds the second defect: `Map.get` returns `undefined` for an unknown key and the code accesses `customer.discountPercent` without a check. The block "the bug behind step 7" shows how this ends at run time: `TypeError: Cannot read properties of undefined (reading 'discountPercent')`. The fix is an explicit check `if (!customer) throw ...`: now the error is meaningful.
- Step 8 is the final state: `strict: true`, `checkJs: true`, `tsc` is silent. Next the files can be renamed to `.ts` one by one (and the JSDoc replaced with annotations), `.ts` and `.js` import each other: types from `.ts` check the calls from `.js` with `// @ts-check` (verified: the call `lineTotal({ qty: 1 })` gives `Property 'priceCents' is missing`). The migration ends when `allowJs` is no longer needed.

## When to use what

| Stage | Options | What happens |
|---|---|---|
| 1. connect | `allowJs`, `noEmit` | `tsc` reads JS, no errors |
| 2. file by file | `// @ts-check` | only this file is checked |
| 3. all files | `checkJs` | all JS is checked |
| 4. types | JSDoc `@param`, `@typedef` | calls are checked |
| 5. strictness | `noImplicitAny`, `strictNullChecks`, then `strict` | one flag per PR |
| 6. moving to `.ts` | renaming files | types in annotations |
| 7. lock in | `tsc --noEmit` in CI, a linter rule | regressions do not pass |
| exceptions | `// @ts-nocheck`, `// @ts-expect-error` | temporary, with a comment |

Comparison: gradual typing is a feature of TypeScript and Python (`mypy` with `--strict` per module, [Python: types](../../../python/modules/01-environment/basics.en.md)); in C# strictness is set for a whole project (`Nullable enable`) and per file by the `#nullable` directive. An alternative to rewriting is keeping JavaScript with JSDoc and `checkJs`: the types are the same, the build is simpler but expressiveness is lower (the complex types from [modules 10–11](../10-conditional-types/basics.en.md) are awkward to write in JSDoc). For libraries without types declarations remain ([module 15](../15-declaration-files/basics.en.md)).

## Try it yourself

1. Add `// @ts-check` to a file with unannotated parameters with `strict: false`. How many errors does `tsc` show?
2. Turn on only `noImplicitAny` on the original files without JSDoc and count the errors. How does the result differ from the full `strict`?
3. Call `describe` with `customerId: "zz"` before fixing `orders.js`. What happens at run time?

<details>
<summary>Answers</summary>

1. None: without `noImplicitAny` parameters without types are `any` and there is nothing to check (step 2 in the output).
2. Seven errors instead of eight: all `TS7006`; the `TS18048` error (a possible `undefined`) is absent because `strictNullChecks` is still off.
3. `TypeError: Cannot read properties of undefined (reading 'discountPercent')`: `Map.get` returned `undefined`. `strictNullChecks` warns about this before running.

</details>

## Summary

- The migration goes in small steps and after each the project stays working.
- `allowJs` connects JavaScript, `// @ts-check` and `checkJs` turn checking on, JSDoc sets types without changing the extension.
- Strict flags are turned on one by one (`noImplicitAny` then `strictNullChecks`) and errors are fixed in batches.
- Type checking finds hidden defects of already working code: a string instead of a number and an unhandled `undefined`.
- The result is locked in by a `tsc --noEmit` check in CI.

**Next:** this is the last module of the basic path: from the environment and types to migrating a real project. The next step is the `advanced` and `expert` files of the modules where non-trivial scenarios and internals are covered, and related tracks: [JavaScript](../../../javascript/overview.en.md), [React](../../../react/overview.en.md), [Angular](../../../angular/overview.en.md).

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
