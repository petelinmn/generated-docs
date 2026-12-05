---
title: "Testing: vitest: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Testing: vitest: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Mocks, spies and timers

`vi.fn()` creates a stub function that records calls; `vi.spyOn` wraps an existing method; `vi.useFakeTimers()` replaces the timers, and time is advanced by hand:

`t.test.ts`:

```ts
import { expect, it, vi } from "vitest";

interface Clock { now(): number }
const greeting = (c: Clock) => (c.now() < 12 ? "morning" : "day");

it("uses a mocked clock", () => {
  const now = vi.fn<() => number>().mockReturnValueOnce(9).mockReturnValueOnce(15);
  expect(greeting({ now })).toBe("morning");
  expect(greeting({ now })).toBe("day");
  expect(now).toHaveBeenCalledTimes(2);
});

it("fake timers", () => {
  vi.useFakeTimers();
  const fn = vi.fn();
  setTimeout(fn, 1000);
  vi.advanceTimersByTime(999);
  expect(fn).not.toHaveBeenCalled();
  vi.advanceTimersByTime(1);
  expect(fn).toHaveBeenCalledOnce();
  vi.useRealTimers();
});

it("spy", () => {
  const spy = vi.spyOn(Math, "random").mockReturnValue(0.5);
  expect(Math.random()).toBe(0.5);
  spy.mockRestore();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > uses a mocked clock
 ✓ t.test.ts > fake timers
 ✓ t.test.ts > spy

 Test Files  1 passed (1)
      Tests  3 passed (3)
```

## Replacing a module

`vi.mock(path, factory)` replaces a module entirely. The call is hoisted to the top of the file, so it also affects imports written above it; `vi.mocked(fn)` returns a typed mock:

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

`use.ts`:

```ts
import { add } from "./calc.js";
export const triple = (x: number): number => add(x, add(x, x));
```

`t.test.ts`:

```ts
import { expect, it, vi } from "vitest";
import { add } from "./calc.js";
import { triple } from "./use.js";

vi.mock("./calc.js", () => ({ add: vi.fn(() => 100) }));

it("uses the mocked module", () => {
  expect(triple(1)).toBe(100);
  expect(vi.mocked(add)).toHaveBeenCalledTimes(2);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > uses the mocked module

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Comparison: toEqual and toStrictEqual

`toEqual` ignores properties whose value is `undefined`, `toStrictEqual` does not:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

it("toEqual ignores undefined properties", () => {
  expect({ a: 1, b: undefined }).toEqual({ a: 1 });
});

it("toStrictEqual does not", () => {
  expect({ a: 1, b: undefined }).toStrictEqual({ a: 1 });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > toEqual ignores undefined properties
 × t.test.ts > toStrictEqual does not
   → expected { a: 1, b: undefined } to strictly equal { a: 1 }

 Test Files  1 failed (1)
      Tests  1 failed | 1 passed (2)


⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  t.test.ts > toStrictEqual does not
AssertionError: expected { a: 1, b: undefined } to strictly equal { a: 1 }

- Expected
+ Received

  {
    "a": 1,
+   "b": undefined,
  }

 ❯ t.test.ts:8:34
      6|
      7| it("toStrictEqual does not", () => {
      8|   expect({ a: 1, b: undefined }).toStrictEqual({ a: 1 });
       |                                  ^
      9| });
     10|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯
```

## Configuration and globals

The `vitest.config.ts` file defines which files count as tests and in which environment they run. With `globals: true` `test` and `expect` are available without an import:

`vitest.config.ts`:

```ts
import { defineConfig } from "vitest/config";

export default defineConfig({
  test: { include: ["tests/**/*.test.ts"], environment: "node", globals: true },
});
```

`tests/a.test.ts`:

```ts
test("globals", () => {
  expect(1 + 1).toBe(2);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ tests/a.test.ts > globals

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

For the compiler the globals must be declared through `types`; otherwise `tsc` does not find the names:

```ts
test("globals", () => { expect(1).toBe(1); });
```

```text
a.test.ts(1,1): error TS2593: Cannot find name 'test'. Do you need to install type definitions for a test runner? Try `npm i --save-dev @types/jest` or `npm i --save-dev @types/mocha` and then add 'jest' or 'mocha' to the types field in your tsconfig.
a.test.ts(1,25): error TS2304: Cannot find name 'expect'.
```

Adding the vitest types:

```ts
test("globals", () => { expect(1).toBe(1); });
```

## Skip, todo and expected failure

`it.skip` skips a test, `it.todo` marks one not yet written, `it.fails` expects a failure and counts as passed while the test fails:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

it.skip("skipped", () => {});
it.todo("later");
it("runs", () => { expect(1).toBe(1); });
it.fails("known bug", () => { expect(1).toBe(2); });
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ↓ t.test.ts > skipped
 □ t.test.ts > later
 ✓ t.test.ts > runs
 ✓ t.test.ts > known bug

 Test Files  1 passed (1)
      Tests  1 passed | 1 expected fail | 1 skipped | 1 todo (4)
```

## Concurrent tests

Within a file tests run one after another; `it.concurrent` runs them at the same time, so the completion order is set by the delays:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

const sleep = (ms: number) => new Promise((r) => setTimeout(r, ms));
const order: string[] = [];

it.concurrent("slow", async () => { await sleep(30); order.push("slow"); });
it.concurrent("fast", async () => { await sleep(1); order.push("fast"); });
it("order", async () => {
  await sleep(60);
  expect(order).toEqual(["fast", "slow"]);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > fast
 ✓ t.test.ts > slow
 ✓ t.test.ts > order

 Test Files  1 passed (1)
      Tests  3 passed (3)
```

## Fixtures

`test.extend` adds values that vitest creates for each test:

`t.test.ts`:

```ts
import { expect, test as base } from "vitest";

const test = base.extend<{ user: { name: string } }>({
  user: async ({}, use) => {
    await use({ name: "Ann" });
  },
});

test("fixture", ({ user }) => {
  expect(user.name).toBe("Ann");
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > fixture

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Snapshots

`toMatchInlineSnapshot()` with no argument writes the received value straight into the test file on the first run:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

it("inline snapshot", () => {
  expect({ a: 1, b: [1, 2] }).toMatchInlineSnapshot();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > inline snapshot

  Snapshots  1 written
 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Type tests

`*.test-d.ts` files are checked by the compiler, not executed. The `--typecheck.only` mode runs only them and needs a `tsconfig.json`:

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":[]},"include":["*.ts"]}
```

`t.test-d.ts`:

```ts
import { expectTypeOf, test } from "vitest";

test("types", () => {
  expectTypeOf<number>().toBeNumber();
  expectTypeOf((a: string) => a.length).returns.toEqualTypeOf<number>();
});
```

```console
$ npx vitest run --typecheck.only
 RUN  v5.1.2 .


 Test Files  1 passed (1)
      Tests  1 passed (1)
Type Errors  no errors

Testing types with tsc and vue-tsc is an experimental feature.
Breaking changes might not follow SemVer, please pin Vitest's version when using it.
```

On a type mismatch the test fails with a compiler error:

```console
$ npx vitest run --typecheck.only
 RUN  v5.1.2 .

 ❯  TS  t.test-d.ts (1 test | 1 failed)
   × types

 Test Files  1 failed (1)
      Tests  1 failed (1)
Type Errors  no errors

Testing types with tsc and vue-tsc is an experimental feature.
Breaking changes might not follow SemVer, please pin Vitest's version when using it.

⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  t.test-d.ts:3 > types
TypeCheckError: This expression is not callable. Type 'ExpectString<number>' has no call signatures.
 ❯ t.test-d.ts:4:26
      2|
      3| test("types", () => {
      4|   expectTypeOf<number>().toBeString();
       |                          ^
      5| });
      6|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯
```

## Coverage

Code coverage needs a separate package `@vitest/coverage-v8`. The report shows the share of checked statements, branches and functions (the function `unused` is not called, the branch `b === 0` is not taken):

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
export const unused = (): string => "never called";
```

`calc.test.ts`:

```ts
import { expect, it } from "vitest";
import { add, div } from "./calc.js";

it("adds", () => { expect(add(1, 2)).toBe(3); });
it("divides", () => { expect(div(4, 2)).toBe(2); });
```

```console
$ npx vitest run --coverage.enabled --coverage.provider=v8 --coverage.include=calc.ts --coverage.reporter=text
 RUN  v5.1.2 .
      Coverage enabled with v8


 Test Files  1 passed (1)
      Tests  2 passed (2)

 % Coverage report from v8
----------|---------|----------|---------|---------|-------------------
File      | % Stmts | % Branch | % Funcs | % Lines | Uncovered Line #s 
----------|---------|----------|---------|---------|-------------------
All files |   71.42 |       50 |   66.66 |     100 |                   
 calc.ts  |   71.42 |       50 |   66.66 |     100 | 4                 
----------|---------|----------|---------|---------|-------------------

=============================== Coverage summary ===============================
Statements   : 71.42% ( 5/7 )
Branches     : 50% ( 1/2 )
Functions    : 66.66% ( 2/3 )
Lines        : 100% ( 4/4 )
================================================================================
```

## Common mistakes

- **Globals without `types: ["vitest/globals"]`** — `tsc` does not find `test` and `expect`.
- **Shared state between tests** — tests depend on order.
- **`vi.useFakeTimers()` without `vi.useRealTimers()`** — other tests get the replacement.
- **An extension in imports** — `./calc` instead of `./calc.js` with `nodenext` (see [module 08](../08-modules-and-tsconfig/overview.en.md)).
- **Coverage without the package** — a command with `--coverage` needs `@vitest/coverage-v8`.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [vitest](../../libraries/vitest/overview.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)

## Sources

- [Vitest: Mocking](https://vitest.dev/guide/mocking.html)
- [Vitest: Testing Types](https://vitest.dev/guide/testing-types.html)
- [Vitest: Coverage](https://vitest.dev/guide/coverage.html)
- [Vitest: Configuring](https://vitest.dev/config/)
