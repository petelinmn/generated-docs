---
title: "vitest: expert"
lang: en
track: typescript
kind: library
doc: expert
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Reference

| What | Purpose | Notes |
|---|---|---|
| `vitest` | watch mode | in CI use `vitest run` instead |
| `vitest run <filter>` | a single run of files matching the substring | verified above |
| `-t <name>` | filter by test name | the others are skipped |
| `--reporter=verbose` | a detailed per-test report | other reporters exist |
| `--passWithNoTests` | do not fail if there are no tests | verified above |
| `--project <name>` | run one project | with `projects` |
| `test.include` | test file patterns | verified above |
| `test.setupFiles` | code before every file | verified above |
| `test.projects` | named sets | each has its own `test.*` |
| `expect.extend` | custom matchers | types through `declare module "vitest"` |
| `vi.stubEnv`, `vi.unstubAllEnvs` | environment substitution | reset in `afterEach` |
| `it.each` | parameterized tests | an array or a template table |

> ⚠️ Check: the other CLI and configuration options (`--coverage`, `--shard`, `--changed`, `environment`, `pool`, `browser`) in the vitest documentation: they were not run in these materials.

## Internals

Vitest uses Vite to transform files (including erasing TypeScript types) and runs tests in worker processes or threads; watch mode re-runs only the affected tests using the import graph.

> ⚠️ Check: the details of the default worker pool and of building the dependency graph in vitest 5 — see the documentation; not verified.

## Gotchas

- **Without `run` vitest does not exit:** in CI that is a hang. Verified: the call form is `vitest run`.
- **A test outside `include` silently does not run:** in the `include` example the file `ignored.test.ts` was not executed.
- **A matcher's type and its implementation are independent:** `expect.extend` without `declare module` works at run time but does not pass `tsc`.
- **`setupFiles` run before every test file,** not once per run; for one-time preparation use `globalSetup`.

> ⚠️ Check: the behaviour of `globalSetup` — see the documentation; not run.

## Trade-offs and alternatives

- **vitest or `node:test`:** vitest is richer (mocks, snapshots, coverage, type tests) at the price of a dependency; `node:test` is built in.
- **`projects` or several configs:** `projects` keeps everything in one run and one report.
- **Globals or explicit imports:** explicit imports are more transparent and work better with types.

## Interview questions

<details><summary>1. How does `vitest` differ from `vitest run`?</summary>

`vitest` stays in watch mode and re-runs tests on changes; `vitest run` executes them once and exits.

→ [basics](basics.en.md#running)

</details>

<details><summary>2. How do you run one file or one test?</summary>

A path substring after `run` selects files, `-t` selects tests by name.

→ [basics](basics.en.md#filters)

</details>

<details><summary>3. What does `--passWithNoTests` do?</summary>

It does not treat the absence of tests as an error.

→ [basics](basics.en.md#filters)

</details>

<details><summary>4. What are `include` and `setupFiles` for?</summary>

`include` defines the test files, `setupFiles` the code run before every file.

→ [basics](basics.en.md#configuration)

</details>

<details><summary>5. How do you add a custom matcher with types?</summary>

Register it with `expect.extend` and augment the `Matchers` interface in `declare module "vitest"`.

→ [advanced theory](advanced.en.md#custom-matchers)

</details>

<details><summary>6. How do you replace an environment variable in a test?</summary>

`vi.stubEnv`, and restore it with `vi.unstubAllEnvs` in `afterEach`.

→ [advanced theory](advanced.en.md#environment-variables)

</details>

<details><summary>7. What are `projects` for?</summary>

They split a run into named sets with their own configuration; one is run with `--project`.

→ [advanced theory](advanced.en.md#projects)

</details>

<details><summary>8. Does vitest check types?</summary>

No: types are erased during the transform; `tsc --noEmit` does the checking.

→ [advanced theory](advanced.en.md#common-mistakes)

</details>

<details><summary>9. Why is `vitest run` used in CI?</summary>

Watch mode never exits.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What silently does not run?</summary>

A test file outside the `include` patterns.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. When is `node:test` better?</summary>

When built-in functionality with no dependencies is wanted and mocks, snapshots and coverage out of the box are not needed.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [14 · Testing: vitest](../../modules/14-testing-vitest/overview.en.md)

## Sources

- [Vitest: Guide](https://vitest.dev/guide/)
- [Vitest: API](https://vitest.dev/api/)
- [Vitest: Configuring Vitest](https://vitest.dev/config/)
