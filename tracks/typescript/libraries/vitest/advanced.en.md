---
title: "vitest: advanced"
lang: en
track: typescript
kind: library
doc: advanced
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Custom matchers

`expect.extend` registers a matcher; for `tsc` to know about it, the `Matchers` interface is augmented in a `.d.ts` file:

`vitest.d.ts`:

```ts
import "vitest";

declare module "vitest" {
  interface Matchers<T = any> {
    toBeEven(): T;
  }
}
```

`even.test.ts`:

```ts
import { expect, it } from "vitest";

expect.extend({
  toBeEven(received: number) {
    return {
      pass: received % 2 === 0,
      message: () => `expected ${received} to be even`,
    };
  },
});

it("custom matcher", () => {
  expect(4).toBeEven();
  expect(3).not.toBeEven();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ even.test.ts > custom matcher

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

Without the declaration the matcher type is unknown and `tsc` reports an error:

```ts
import { expect, it } from "vitest";

expect.extend({
  toBeEven(received: number) {
    return { pass: received % 2 === 0, message: () => `expected ${received} to be even` };
  },
});

it("custom matcher", () => {
  expect(4).toBeEven();
});
```

```text
even.test.ts(10,13): error TS2339: Property 'toBeEven' does not exist on type 'Assertion<void, number>'.
```

## Environment variables

`vi.stubEnv` replaces an environment variable and `vi.unstubAllEnvs` restores the original state (here in `afterEach`):

`env.test.ts`:

```ts
import { afterEach, expect, it, vi } from "vitest";

afterEach(() => {
  vi.unstubAllEnvs();
});

it("stubs an env var", () => {
  vi.stubEnv("MODE_X", "test");
  expect(process.env.MODE_X).toBe("test");
});

it("restores it", () => {
  expect(process.env.MODE_X).toBeUndefined();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ env.test.ts > stubs an env var
 ✓ env.test.ts > restores it

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Parameter tables

`it.each` also accepts a table as a template string; `$name` is substituted into the title:

`each.test.ts`:

```ts
import { expect, it } from "vitest";

it.each`
  a    | b    | sum
  ${1} | ${2} | ${3}
  ${2} | ${5} | ${7}
`("$a + $b = $sum", ({ a, b, sum }: { a: number; b: number; sum: number }) => {
  expect(a + b).toBe(sum);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ each.test.ts > 1 + 2 = 3
 ✓ each.test.ts > 2 + 5 = 7

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Projects

The `projects` field splits a run into named sets with their own configuration (for example fast and slow tests, different environments):

`vitest.config.ts`:

```ts
import { defineConfig } from "vitest/config";

export default defineConfig({
  test: {
    projects: [
      { test: { name: "unit", include: ["unit/**/*.test.ts"] } },
      { test: { name: "slow", include: ["slow/**/*.test.ts"] } },
    ],
  },
});
```

`unit/a.test.ts`:

```ts
import { expect, it } from "vitest";

it("unit test", () => {
  expect(1).toBe(1);
});
```

`slow/b.test.ts`:

```ts
import { expect, it } from "vitest";

it("slow test", () => {
  expect(2).toBe(2);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ |slow| slow/b.test.ts > slow test
 ✓ |unit| unit/a.test.ts > unit test

 Test Files  2 passed (2)
      Tests  2 passed (2)
```

The `--project` option runs a single set:

```console
$ npx vitest run --project unit --reporter=verbose
 RUN  v5.1.2 .

 ✓ |unit| unit/a.test.ts > unit test

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Common mistakes

- **Expecting type checking:** vitest erases types; type errors are found by `tsc`.
- **A forgotten `afterEach` for mocks and environment:** state leaks between tests.
- **A matcher without a type declaration:** the test runs, but `tsc` reports an error.
- **Too wide an `include`:** files that are not tests are run.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [14 · Testing: vitest](../../modules/14-testing-vitest/overview.en.md)

## Sources

- [Vitest: Extending Matchers](https://vitest.dev/guide/extending-matchers.html)
- [Vitest: vi.stubEnv](https://vitest.dev/api/vi.html#vi-stubenv)
- [Vitest: Test Projects](https://vitest.dev/guide/projects.html)
