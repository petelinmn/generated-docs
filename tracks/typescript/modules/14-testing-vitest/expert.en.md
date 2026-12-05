---
title: "Testing: vitest: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Testing: vitest: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `describe`, `it`, `test` | test structure | `it` and `test` are synonyms |
| `it.each(table)` | parametrization | `%i`, `%s` substitute values |
| `it.skip`, `it.todo`, `it.fails` | run control | `fails` expects a failure |
| `it.concurrent` | parallel run within a file | the completion order is undefined |
| `beforeEach`, `afterEach`, `beforeAll`, `afterAll` | hooks | run around tests |
| `expect(x).toBe(y)` | identity (`Object.is`) | for objects use `toEqual` |
| `toEqual`, `toStrictEqual` | structural comparison | `toStrictEqual` counts `undefined` properties |
| `toThrow` | an exception | needs a wrapper function: `expect(() => f())` |
| `resolves`, `rejects` | promises | need `await` |
| `vi.fn`, `vi.spyOn`, `vi.mocked` | mocks and spies | `mockRestore` brings back the original |
| `vi.mock(path, factory)` | replacing a module | hoisted to the top of the file |
| `vi.useFakeTimers`, `vi.advanceTimersByTime` | timers | do not forget `useRealTimers` |
| `test.extend` | fixtures | values are created for every test |
| `toMatchInlineSnapshot` | a snapshot | written into the file |
| `expectTypeOf` | type tests | `*.test-d.ts` files, `--typecheck` |
| `--coverage.provider=v8` | coverage | package `@vitest/coverage-v8` |
| `-t <pattern>` | filter by name | |
| `vitest run`, `vitest` | a single run, watch | `run` exits with code 1 on failure |

Configuration options (`pool`, `projects`, `setupFiles`, `alias` and others) are not in the table: their list changes between versions — see [Configuring](https://vitest.dev/config/).

## Internals

vitest uses Vite to turn TypeScript into JavaScript on the fly (types are only erased, no checking is done) and runs test files in isolated worker processes or threads, so the module state of one file does not leak into another. `vi.mock` is hoisted to the top of the file during transformation — that is why the replacement takes effect before the imports load. Type tests (`*.test-d.ts`) are not executed: vitest calls the compiler and reports its errors as a test failure.

> ⚠️ Check: which pool (threads or processes) is used by default in vitest 5.1.2, and exactly how vitest invokes the compiler in `--typecheck` mode (whether it uses `tsc` from TypeScript 7).

## Gotchas

- **vitest does not check types.** A test with a type error runs and passes: types are checked separately (`tsc --noEmit`) or with the `--typecheck` mode.
- **`toEqual` hides extra `undefined` properties** (see the advanced theory); use `toStrictEqual` for an exact comparison.
- **`toThrow` needs a function**, not a call: `expect(div(1, 0)).toThrow()` throws before the check.
- **Fake timers stay on** until `vi.useRealTimers()` is called.
- **`it.concurrent` and shared state** give flaky tests.
- **`globals: true` without types** works at run time, but `tsc` reports an error.
- **`resolves`/`rejects` assertions without `await`** do not wait for the result, and the test passes too early.

## Trade-offs and alternatives

- **vitest or `node:test`:** vitest is richer (mocks, snapshots, types, coverage) and runs TypeScript fast; `node:test` needs no dependencies.
- **Mocks or real dependencies:** mocks are faster but may diverge from real behaviour; at boundaries (network, time) mocks are appropriate.
- **Snapshots or explicit assertions:** snapshots are convenient for large structures but accept any change when updated blindly.
- **Type tests:** `expectTypeOf` checks types alongside running; for type libraries the `Equal<A, B>` helper is also useful (see [module 11](../11-mapped-and-template-literal-types/overview.en.md)).

## Interview questions

<details><summary>1. How does `vitest run` differ from `vitest`?</summary>

`vitest run` runs the tests once and exits (code 1 on failure); `vitest` stays in watch mode and reruns affected tests.

→ [basics](basics.en.md#the-first-test)

</details>

<details><summary>2. How does `toBe` differ from `toEqual`?</summary>

`toBe` compares with `Object.is` (identity), `toEqual` compares structurally.

→ [expert theory](expert.en.md#reference)

</details>

<details><summary>3. How does `toEqual` differ from `toStrictEqual`?</summary>

`toEqual` ignores properties whose value is `undefined`, `toStrictEqual` counts them.

→ [advanced theory](advanced.en.md#comparison-toequal-and-tostrictequal)

</details>

<details><summary>4. Why does `expect(div(1, 0)).toThrow()` not work?</summary>

The call runs before `expect` and throws; a wrapper function is needed: `expect(() => div(1, 0)).toThrow()`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>5. How to test async code?</summary>

An `async` test and `await expect(promise).resolves.toBe(...)` or `.rejects.toThrow(...)`.

→ [basics](basics.en.md#async-tests)

</details>

<details><summary>6. What does `vi.fn()` do?</summary>

It creates a stub function that records calls and arguments; the return value is set with `mockReturnValue` and similar.

→ [advanced theory](advanced.en.md#mocks-spies-and-timers)

</details>

<details><summary>7. Why does `vi.mock` affect imports above it?</summary>

The call is hoisted to the top of the file at transformation time.

→ [advanced theory](advanced.en.md#replacing-a-module)

</details>

<details><summary>8. How to test time-dependent code?</summary>

`vi.useFakeTimers()` and `vi.advanceTimersByTime(ms)`; then `vi.useRealTimers()`.

→ [advanced theory](advanced.en.md#mocks-spies-and-timers)

</details>

<details><summary>9. Does vitest check types?</summary>

No: types are only erased. Check them separately with `tsc --noEmit` or with `--typecheck` and `expectTypeOf`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What is needed to measure coverage?</summary>

A separate package, for example `@vitest/coverage-v8`, and the `--coverage` flag.

→ [advanced theory](advanced.en.md#coverage)

</details>

<details><summary>11. Why `types: ["vitest/globals"]`?</summary>

With `globals: true` the names `test` and `expect` exist at run time, and the compiler needs their declarations.

→ [advanced theory](advanced.en.md#configuration-and-globals)

</details>

<details><summary>12. What does `it.fails` do?</summary>

It expects the test to fail: while it fails it counts as passed (marked as an expected failure).

→ [advanced theory](advanced.en.md#skip-todo-and-expected-failure)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [vitest](../../libraries/vitest/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [Vitest: API Reference](https://vitest.dev/api/)
- [Vitest: Mocking](https://vitest.dev/guide/mocking.html)
- [Vitest: Testing Types](https://vitest.dev/guide/testing-types.html)
- [Vitest: Configuring](https://vitest.dev/config/)
