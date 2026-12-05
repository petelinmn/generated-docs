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
updated: 2026-12-04
---

# Testing: vitest: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on vitest 5.1.2 and Node.js 24.15; the types of the test files were checked with `tsc --strict` (TypeScript 7.0.2). Execution times are removed from the output.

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

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)
- [vitest](../../libraries/vitest/overview.en.md)

## Sources

- [Vitest: Getting Started](https://vitest.dev/guide/)
- [Vitest: API Reference](https://vitest.dev/api/)
- [Vitest: Command Line Interface](https://vitest.dev/guide/cli.html)
