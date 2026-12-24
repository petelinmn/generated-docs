---
title: "Testing: vitest: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-24
---

# Testing: vitest: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on vitest 5.1.2 and Node.js 24.15; the types of the test files were checked with `tsc --strict` (TypeScript 7.0.2). Execution times are removed from the output.

## What this module is about

A test is a program that calls code and compares the result with the expected one. Without tests every change is checked by hand and errors are found by a user. The module shows Vitest: a test runner for TypeScript that runs `.ts` files without a separate build. The running example is computing an order cart: totals, a discount, an error for a wrong quantity and asynchronous price loading. Testing in JavaScript with the built-in `node:test` is covered in [module 15](../../../javascript/modules/15-testing/basics.en.md); here types ([module 02](../02-basic-types/basics.en.md)), functions ([module 04](../04-functions/basics.en.md)), asynchrony ([module 12](../12-async-types/basics.en.md)) and errors ([module 13](../13-errors-and-validation/basics.en.md)) are used.

By the end of the module the reader can:

- write a test with `describe`, `it`, `expect` and run `vitest run`;
- read the output of a failing test: expected, received, location in the code;
- check exceptions and promises through `toThrow`, `resolves`, `rejects`;
- prepare state in `beforeEach` and replace a dependency with a `vi.fn` function;
- run part of the tests and tell `toBe` from `toEqual`.

## The first test

A test imports the code under test with the `.js` extension (see [module 08](../08-modules-and-tsconfig/overview.en.md)). The `--reporter=verbose` mode prints every test on its own line; `it.each` creates a test for each data set:

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
```

`calc.test.ts`:

```ts
import { describe, expect, it } from "vitest";
import { add, div } from "./calc.js";

describe("calc", () => {
  it("adds", () => {
    expect(add(1, 2)).toBe(3);
  });

  it("throws on zero", () => {
    expect(() => div(1, 0)).toThrow("division by zero");
    expect(() => div(1, 0)).toThrow(RangeError);
  });

  it.each([[1, 1, 2], [2, 3, 5]])("add(%i, %i) = %i", (a, b, r) => {
    expect(add(a, b)).toBe(r);
  });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > throws on zero
 ✓ calc.test.ts > calc > add(1, 1) = 2
 ✓ calc.test.ts > calc > add(2, 3) = 5

 Test Files  1 passed (1)
      Tests  4 passed (4)
```

## A failing test

On a mismatch vitest shows the expected and received values and the place in the code, and the process exits with code 1:

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
```

`calc.test.ts`:

```ts
import { expect, it } from "vitest";
import { add } from "./calc.js";

it("adds", () => {
  expect(add(1, 2)).toBe(4);
});
```

```console
$ npx vitest run
 RUN  v5.1.2 .

 ❯ calc.test.ts (1 test | 1 failed)
   × adds

 Test Files  1 failed (1)
      Tests  1 failed (1)


⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  calc.test.ts > adds
AssertionError: expected 3 to be 4 // Object.is equality

- Expected
+ Received

- 4
+ 3

 ❯ calc.test.ts:5:21
      3|
      4| it("adds", () => {
      5|   expect(add(1, 2)).toBe(4);
       |                     ^
      6| });
      7|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯
```

## Async tests

A test can be `async`; `resolves` and `rejects` check a promise's result:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

const get = async (ok: boolean) => {
  if (!ok) throw new Error("boom");
  return 1;
};

it("resolves", async () => {
  await expect(get(true)).resolves.toBe(1);
});

it("rejects", async () => {
  await expect(get(false)).rejects.toThrow("boom");
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > resolves
 ✓ t.test.ts > rejects

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Setup and cleanup

`beforeEach` and `afterEach` run around each test, so tests must not depend on each other through shared state:

`t.test.ts`:

```ts
import { afterEach, beforeEach, describe, expect, it } from "vitest";

describe("hooks", () => {
  const log: string[] = [];
  beforeEach(() => { log.push("before"); });
  afterEach(() => { log.push("after"); });

  it("a", () => { expect(log).toEqual(["before"]); });
  it("b", () => { expect(log).toEqual(["before", "after", "before"]); });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > hooks > a
 ✓ t.test.ts > hooks > b

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Limiting the run

The `-t` flag runs only the tests whose name matches the pattern; the others are marked as skipped:

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
```

`calc.test.ts`:

```ts
import { expect, it } from "vitest";
import { add, div } from "./calc.js";

it("adds", () => { expect(add(1, 2)).toBe(3); });
it("divides", () => { expect(div(4, 2)).toBe(2); });
```

```console
$ npx vitest run --reporter=verbose -t adds
 RUN  v5.1.2 .

 ✓ calc.test.ts > adds
 ↓ calc.test.ts > divides

 Test Files  1 passed (1)
      Tests  1 passed | 1 skipped (2)
```

## An analogy: a test paper with an answer key

A test is a test paper with an answer key: a condition (a function call), a correct answer (`expect(...).toBe(...)`) and automatic checking. A `describe` group is a section of the paper, `it` is one task. `beforeEach` is a clean sheet before every task so that answers do not depend on each other. A `vi.fn` mock is a stand-in assistant: instead of the real service it answers what is known beforehand and records what it was asked.

```mermaid
flowchart LR
    C[cart.ts] --> T[cart.test.ts]
    T --> R[vitest run]
    R -->|all expect pass| OK[exit code 0]
    R -->|a mismatch| F[expected vs received + code frame, exit code 1]
```

## A scenario: tests of an order cart

`cart.ts` has three functions: `lineTotal` throws a `RangeError` for a quantity below one, `cartTotal` sums lines and applies a discount, `loadPrice` gets a price through a passed function. In `cart.test.ts` nine checks are written for them. The type of the test file is checked by the same `tsc`: `allowImportingTsExtensions` is on in `tsconfig` so the path is written as `./cart.ts` ([module 08](../08-modules-and-tsconfig/basics.en.md)).

```ts
// cart.ts
export interface CartLine {
  sku: string;
  qty: number;
  priceCents: number;
}

export function lineTotal(line: CartLine): number {
  if (line.qty < 1) throw new RangeError("qty must be positive");
  return line.qty * line.priceCents;
}

export function cartTotal(lines: CartLine[], discountPercent = 0): number {
  const sum = lines.reduce((acc, l) => acc + lineTotal(l), 0);
  return Math.round(sum * (100 - discountPercent) / 100);
}

export async function loadPrice(sku: string, fetchPrice: (sku: string) => Promise<number | undefined>): Promise<number> {
  const price = await fetchPrice(sku);
  if (price === undefined) throw new Error(`unknown sku ${sku}`);
  return price;
}

// cart.test.ts
import { beforeEach, describe, expect, it, vi } from "vitest";
import { cartTotal, lineTotal, loadPrice, type CartLine } from "./cart.ts";

describe("cartTotal", () => {
  let lines: CartLine[];

  beforeEach(() => {
    lines = [
      { sku: "M-1", qty: 2, priceCents: 1200 },
      { sku: "T-2", qty: 1, priceCents: 450 },
    ];
  });

  it("sums all lines", () => {
    expect(cartTotal(lines)).toBe(2850);
  });

  it("applies a discount and rounds to cents", () => {
    expect(cartTotal(lines, 10)).toBe(2565);
  });

  it.each([
    [0, 2850],
    [50, 1425],
    [100, 0],
  ])("discount %i percent gives %i", (percent, expected) => {
    expect(cartTotal(lines, percent)).toBe(expected);
  });

  it("does not mutate the cart", () => {
    const before = structuredClone(lines);
    cartTotal(lines, 20);
    expect(lines).toEqual(before);
  });
});

describe("lineTotal", () => {
  it("rejects a non-positive quantity", () => {
    expect(() => lineTotal({ sku: "x", qty: 0, priceCents: 1 })).toThrow(RangeError);
    expect(() => lineTotal({ sku: "x", qty: 0, priceCents: 1 })).toThrow("qty must be positive");
  });
});

describe("loadPrice", () => {
  it("returns the fetched price and calls the fetcher once", async () => {
    const fetchPrice = vi.fn(async (_sku: string) => 1200);
    await expect(loadPrice("M-1", fetchPrice)).resolves.toBe(1200);
    expect(fetchPrice).toHaveBeenCalledTimes(1);
    expect(fetchPrice).toHaveBeenCalledWith("M-1");
  });

  it("rejects for an unknown sku", async () => {
    await expect(loadPrice("zzz", async () => undefined)).rejects.toThrow("unknown sku zzz");
  });
});
```

```text
$ npx tsc -p .            # types of the code and of the tests: no output
$ npx vitest run --reporter=verbose
 RUN  v5.1.2

 ✓ cart.test.ts > cartTotal > sums all lines
 ✓ cart.test.ts > cartTotal > applies a discount and rounds to cents
 ✓ cart.test.ts > cartTotal > discount 0 percent gives 2850
 ✓ cart.test.ts > cartTotal > discount 50 percent gives 1425
 ✓ cart.test.ts > cartTotal > discount 100 percent gives 0
 ✓ cart.test.ts > cartTotal > does not mutate the cart
 ✓ cart.test.ts > lineTotal > rejects a non-positive quantity
 ✓ cart.test.ts > loadPrice > returns the fetched price and calls the fetcher once
 ✓ cart.test.ts > loadPrice > rejects for an unknown sku

 Test Files  1 passed (1)
      Tests  9 passed (9)

# with the expectation changed to toBe(2570):
 FAIL  cart.test.ts > cartTotal > applies a discount and rounds to cents
AssertionError: expected 2565 to be 2570 // Object.is equality

- Expected
+ Received

- 2570
+ 2565

 ❯ cart.test.ts:19:34
     19|     expect(cartTotal(lines, 10)).toBe(2570);
       |                                  ^

 Test Files  1 failed (1)
      Tests  1 failed | 8 passed (9)
```

### Walkthrough

- `describe("cartTotal", ...)` groups the tests and `beforeEach` creates `lines` again before every test: so the test "does not mutate the cart" which checks the cart is unchanged does not disturb the others. If the array were shared and one test changed it the test order would influence the result — a frequent cause of "floating" tests.
- `it.each([...])("discount %i percent gives %i", ...)` generates a test for every row of the table — three lines in the output with the numbers substituted. The `%i` specifiers substitute values in order; it is better not to write a percent sign right after `%i` (in this version `%%` does not skip a value and the substitution shifts) hence the word `percent`.
- `toBe` compares like `Object.is` (identical primitives or the very same object), `toEqual` compares deeply by content. The immutability test uses `toEqual(before)` where `before` is a `structuredClone` copy. For floating-point numbers `toBeCloseTo(0.3)` is used instead of `toBe(0.3)`: `0.1 + 0.2` equals `0.30000000000000004`.
- Exceptions are checked by wrapping in a function: `expect(() => lineTotal(...)).toThrow(RangeError)`. Without the function the exception would fly out before `expect` sees it. For promises `await expect(promise).resolves...` / `.rejects...` is used; `await` is mandatory — without it Vitest reports `Promise returned by expect(actual).resolves.toBe(expected) was not awaited`.
- `vi.fn(async (_sku) => 1200)` creates a spy: it returns the given value and remembers calls so `toHaveBeenCalledTimes(1)` and `toHaveBeenCalledWith("M-1")` check how the code addressed the dependency without a network or database. The block "with the expectation changed to toBe(2570)" in the output shows what a failure looks like: the expected and received values, a code fragment with a pointer and exit code 1.

## When to use what

| Need | Tool | Note |
|---|---|---|
| compare a primitive or a reference | `toBe` | `Object.is` |
| compare object content | `toEqual`, `toStrictEqual` | deeply |
| floating-point numbers | `toBeCloseTo` | the default tolerance is 2 digits |
| an exception | `expect(() => f()).toThrow(...)` | a wrapper function is required |
| a promise | `await expect(p).resolves/rejects` | without `await` the test is unreliable |
| a table of cases | `it.each` | one test per row |
| clean state | `beforeEach` | tests are independent |
| replacing a dependency | `vi.fn` | a spy and a stub |
| part of the tests | `-t "name"`, `it.only`, `it.skip` | do not leave `.only` in a commit |

Comparison: Vitest is API-compatible with Jest and uses the Vite configuration so TypeScript, ESM and `import` work without Babel; Jest needs a separate transform setup. The built-in `node:test` ([JavaScript: testing](../../../javascript/modules/15-testing/basics.en.md)) needs no dependencies but is weaker in mocks and in showing differences. In Python the analogue is pytest ([Python: pytest](../../../python/modules/12-testing-pytest/basics.en.md)), in C# xUnit. More on the library is in the [vitest](../../libraries/vitest/overview.en.md) material.

## Try it yourself

1. Write `expect({ a: 1 }).toBe({ a: 1 })` and `expect({ a: 1 }).toEqual({ a: 1 })`. Which passes?
2. Check `expect(0.1 + 0.2).toBe(0.3)` and `.toBeCloseTo(0.3)`.
3. Remove `await` before `expect(...).resolves.toBe(2)` for the promise `Promise.resolve(1)`. What does Vitest report?

<details>
<summary>Answers</summary>

1. Only `toEqual` passes. `toBe` fails: `expected { a: 1 } to be { a: 1 } // Object.is equality` with a hint to replace it with `toStrictEqual`: these are two different objects.
2. `toBe(0.3)` fails: `expected 0.30000000000000004 to be 0.3`; `toBeCloseTo(0.3)` passes.
3. The test fails with the message `Promise returned by expect(actual).resolves.toBe(expected) was not awaited` (and the error `expected 1 to be 2`): the assertion is asynchronous and must be awaited.

</details>

## Summary

- A test consists of a call and `expect`; Vitest runs `.ts` without a build with the command `vitest run`.
- A failure shows the expected, the received and the place in the code, the process ends with code 1.
- Exceptions are checked by wrapping, promises through `await expect(...).resolves/rejects`.
- `beforeEach` makes tests independent; `it.each` describes a table of cases; `vi.fn` replaces a dependency.
- The types of tests are checked by the same `tsc`.

**Next:** tests and code lie in one folder while a real project is hundreds of files and type descriptions for libraries without types. How to connect someone else's JavaScript to types is in the module [Declaration files](../15-declaration-files/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)
- [vitest](../../libraries/vitest/overview.en.md)

## Sources

- [Vitest: Getting Started](https://vitest.dev/guide/)
- [Vitest: API Reference](https://vitest.dev/api/)
- [Vitest: Command Line Interface](https://vitest.dev/guide/cli.html)
