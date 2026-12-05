---
title: "Testing: vitest"
lang: en
track: typescript
kind: module
doc: overview
slug: 14-testing-vitest
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Testing: vitest

🌐 [Русский](overview.ru.md) · **English**

> Testing TypeScript code with vitest: tests and assertions, async code, mocks, `expectTypeOf` type tests, configuration and coverage.

## In short

vitest is a Vite-based test framework: it runs `.ts` files without a separate build and supports ESM, mocks, timers, snapshots and type tests. A test is a call `it("description", () => { ... })` with assertions `expect(value).toBe(expected)`; `vitest run` executes all `*.test.ts` files once and exits with code 1 on failure. The types of the test files are checked by `tsc`, while vitest only executes the code. The previous module is [13 · Errors and data validation](../13-errors-and-validation/overview.en.md), the next is [15 · Declaration files](../15-declaration-files/overview.en.md).

## Key ideas

- `*.test.ts` (and `*.spec.ts`) files are discovered automatically; `vitest run` is a single run, `vitest` is watch mode.
- Structure: `describe` groups, `it`/`test` is a single test, `beforeEach`/`afterEach` set up and clean up.
- Assertions: `expect(x).toBe(y)` (identity), `toEqual` (structure), `toThrow`, `resolves`/`rejects`.
- Mocks: `vi.fn()`, `vi.spyOn`, `vi.mock`, time control with `vi.useFakeTimers()`.
- Type tests: `*.test-d.ts` files and `expectTypeOf` with the `--typecheck` flag.
- Coverage needs a separate package `@vitest/coverage-v8`.
- The globals `test`, `expect` are available with `globals: true`, and for types `types: ["vitest/globals"]` is needed.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| Unit tests of an ESM/TypeScript project | vitest |
| Checking inferred types | `expectTypeOf` and `--typecheck` |
| Replacing a dependency | `vi.fn`, `vi.mock` |
| A time-dependent test | `vi.useFakeTimers()` |
| The built-in Node.js runner without dependencies | `node:test` (see [JavaScript](../../../javascript/overview.en.md)) |

- ❌ Do not test the implementation of mocks: check behaviour.
- ❌ Do not leave tests that depend on order: each must be independent.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `describe`/`it`/`expect`, async tests, hooks, run filters |
| [2. Advanced theory](advanced.en.md) | mocks and timers, `vi.mock`, configuration, fixtures, snapshots, type tests, coverage |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 14-testing-vitest level 5` |
| 6. Tests | not created yet — `/learn typescript 14-testing-vitest level 6` |

## Related materials

- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- vitest
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- [vitest (library)](../../libraries/vitest/overview.en.md) — reference for running, configuration and projects
