---
title: "vitest"
lang: en
track: typescript
kind: library
doc: overview
slug: vitest
part: 2
levels: [1, 2, 3, 4]
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest

🌐 [Русский](overview.ru.md) · **English**

> Vitest is a test framework for TypeScript and JavaScript built on Vite: TypeScript without a separate build, a Jest-compatible API (`describe`, `it`, `expect`), watch mode, mocks and coverage.

## In short

Vitest runs tests written in `.ts` without a separate compilation step, uses an API familiar from Jest and is configured with a single `vitest.config.ts` file. By default `vitest` runs in watch mode, while `vitest run` executes the tests once (suitable for CI). Files and tests are filtered with command-line arguments, and several sets of tests (for example fast and slow) are described with `projects`. A detailed treatment of testing in TypeScript is in [module 14](../../modules/14-testing-vitest/overview.en.md); this material is a reference for the library itself.

## Key ideas

- `vitest run` is a single run; `vitest` is watch mode.
- Test files are found by a name pattern (`*.test.ts`, `*.spec.ts`) or by `include`.
- Filters: a part of the file name and `-t` for the test name.
- `expect.extend` adds your own matchers; types are extended through `declare module "vitest"`.
- `setupFiles` run before every test file.
- `projects` split a run into named sets with different configuration.
- Types are not checked when running: use `tsc --noEmit` or the type-test mode.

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

  it("divides", () => {
    expect(div(6, 3)).toBe(2);
  });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ other.test.ts > is a second file
 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  2 passed (2)
      Tests  3 passed (3)
```

## When to use and when not

| Situation | Choice |
|---|---|
| A project on Vite, TypeScript, ESM | vitest |
| Migrating from Jest | vitest: a close API |
| A built-in runner with no dependencies | `node:test` |
| Tests in a browser with a real engine | vitest browser mode or Playwright |

- ❌ Do not rely on vitest as a type check: it erases types.
- ❌ Do not turn on global functions (`globals`) without need: explicit imports are more transparent.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | running, filters, `include` and `setupFiles` |
| [2. Advanced theory](advanced.en.md) | custom matchers, environment, parameter tables, `projects` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript vitest level 5` |
| 6. Tests | not created yet — `/learn typescript vitest level 6` |

## Related materials

- [14 · Testing: vitest](../../modules/14-testing-vitest/overview.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)
- tsx
- [tsx](../tsx/overview.en.md) — running TypeScript without a build
