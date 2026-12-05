---
title: "vitest: basics"
lang: en
track: typescript
kind: library
doc: basics
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on vitest 5.1.2, TypeScript 7.0.2 and Node.js 24.15. Run times are removed from the output.

## Running

`vitest run` executes all tests once and exits; without `run` vitest stays in watch mode and re-runs the affected tests when files change. Two test files — `calc.test.ts` and `other.test.ts`:

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ other.test.ts > is a second file
 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  2 passed (2)
      Tests  3 passed (3)
```

## Filters

A word after `run` is a substring of the file path; only matching files run:

```console
$ npx vitest run calc --reporter=verbose
 RUN  v5.1.2 .

 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

The `-t` option selects tests by name (the others are skipped in this run):

```console
$ npx vitest run -t adds --reporter=verbose
 RUN  v5.1.2 .

 ↓ other.test.ts > is a second file
 ✓ calc.test.ts > calc > adds
 ↓ calc.test.ts > calc > divides

 Test Files  1 passed | 1 skipped (2)
      Tests  1 passed | 2 skipped (3)
```

If there are no tests, vitest exits with code 1:

```console
$ npx vitest run
 RUN  v5.1.2 .

No test files found, exiting with code 1

include: **/*.{test,spec}.?(c|m)[jt]s?(x)
exclude:  **/node_modules/**, **/.git/**
```

For an empty project in CI use `--passWithNoTests`:

```console
$ npx vitest run --passWithNoTests
 RUN  v5.1.2 .

No test files found, exiting with code 0

include: **/*.{test,spec}.?(c|m)[jt]s?(x)
exclude:  **/node_modules/**, **/.git/**
```

## Configuration

The `vitest.config.ts` file describes which files count as tests (`include`) and what to run before every file (`setupFiles`). In the example the test outside `tests/` does not run:

`vitest.config.ts`:

```ts
import { defineConfig } from "vitest/config";

export default defineConfig({
  test: {
    include: ["tests/**/*.test.ts"],
    setupFiles: ["./tests/setup.ts"],
  },
});
```

`tests/setup.ts`:

```ts
import { beforeEach } from "vitest";

beforeEach(() => {
  console.log("setup ran");
});
```

`tests/a.test.ts`:

```ts
import { expect, it } from "vitest";

it("runs", () => {
  expect(true).toBe(true);
});
```

`ignored.test.ts`:

```ts
import { expect, it } from "vitest";

it("is outside include", () => {
  expect(true).toBe(false);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

stdout | tests/a.test.ts > runs
setup ran

 ✓ tests/a.test.ts > runs

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [14 · Testing: vitest](../../modules/14-testing-vitest/overview.en.md)

## Sources

- [Vitest: Getting Started](https://vitest.dev/guide/)
- [Vitest: CLI](https://vitest.dev/guide/cli.html)
- [Vitest: Configuring Vitest](https://vitest.dev/config/)
