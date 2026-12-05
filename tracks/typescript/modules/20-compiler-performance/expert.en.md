---
title: "Compiler performance: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Compiler performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Tool | What it does | Notes |
|---|---|---|
| `--extendedDiagnostics` | counters and time | Files, Lines, Types, Instantiations, Memory, phase times |
| `--diagnostics` | brief statistics | a subset of the previous |
| `--generateTrace <dir>` | a trace of checking | for finding slow types |
| `lib` | the set of built-in declarations | includes the DOM by default; narrow to what is needed |
| `types` | which `@types` are included | empty by default in TypeScript 7 |
| `skipLibCheck` | do not check `.d.ts` | faster but hides declaration errors |
| `incremental`, `tsBuildInfoFile` | a results cache | a `.tsbuildinfo` file |
| `composite`, `tsc -b` | projects and their order | see [module 16](../16-build-and-monorepos/overview.en.md) |
| `isolatedDeclarations` | explicit types on exports | `.d.ts` generation file by file |
| `include`, `exclude`, `files` | project composition | do not include extras |
| `noCheck` | do not check types | emit only; checking runs separately |

> ⚠️ Check: the purpose and output of `--diagnostics` and `--noCheck`, and the effect of `skipLibCheck` on time — taken from the documentation, not measured in this material.

## Internals

Type checking is lazy: the compiler computes the type of an expression or declaration when it is needed and caches the result. So the cost is the sum of the number of types created (visible in the Types counter), the number of type-parameter substitutions into generic types (Instantiations) and the number of comparisons of types with each other. Recursive conditional and template types produce many intermediate types — hence hundreds of thousands of types in the `Count<900>` example. `incremental` stores file hashes and dependency information in `.tsbuildinfo` to skip unchanged files. `isolatedDeclarations` removes the dependency of `.d.ts` generation on checking other files.

> ⚠️ Check: the structure and parallelization of checking in TypeScript 7 (the Go implementation) — taken from the TypeScript team's official materials; only counters were measured in this material.

## Gotchas

- **Times are not reproducible:** the same commands give different times; compare counters (Types, Instantiations) or take several measurements.
- **`lib` includes the DOM by default** — about 57 thousand lines against 11 thousand (see the basic theory).
- **`skipLibCheck` changes more than speed:** errors in `.d.ts` become invisible.
- **Types in a public API** are checked by all users: the price of a complex type is multiplied.
- **`incremental` without `tsBuildInfoFile`** puts the file next to the output or config (depending on `outDir`) — watch your `.gitignore`.
- **`isolatedDeclarations` is a requirement on the code,** not an optimization in itself: the gain goes to tools that build `.d.ts` in parallel.

## Trade-offs and alternatives

- **Speed or type strictness:** simplifying types speeds checking up but lowers precision; decide case by case.
- **One big application or projects with references:** references speed up repeated builds but complicate configuration.
- **Checking in the editor instead of CI:** the editor checks only open files; a full check still has to run in CI.
- **Fast bundlers and transpilers** do not check types (see [module 16](../16-build-and-monorepos/overview.en.md)): separate building from checking.

## Interview questions

<details><summary>1. Where to start if `tsc` is slow?</summary>

With measuring: `tsc --extendedDiagnostics` shows files, lines, types, instantiations and time.

→ [basics](basics.en.md#measuring---extendeddiagnostics)

</details>

<details><summary>2. Why does an empty project have tens of thousands of lines?</summary>

These are the built-in `lib` declarations: by default the DOM and related libraries are included; narrowing `lib` cuts them several times.

→ [basics](basics.en.md#fewer-files-lib-and-types)

</details>

<details><summary>3. What does `skipLibCheck` do?</summary>

It skips checking `.d.ts`: faster, but errors in declarations stay invisible.

→ [basics](basics.en.md#skiplibcheck)

</details>

<details><summary>4. How does `incremental` work?</summary>

It stores information about the checked files in `.tsbuildinfo` and on the next run checks only what changed.

→ [basics](basics.en.md#incremental-builds)

</details>

<details><summary>5. Which constructs are especially expensive?</summary>

Deep recursive conditional types and template types with a large Cartesian product: Types and Instantiations grow.

→ [advanced theory](advanced.en.md#the-price-of-complex-types)

</details>

<details><summary>6. What is union explosion?</summary>

A template type of several unions gives their product (for example 10⁴ = 10,000 members).

→ [advanced theory](advanced.en.md#union-explosion)

</details>

<details><summary>7. What is `isolatedDeclarations` for?</summary>

It requires explicit types on exports so that `.d.ts` can be built file by file and in parallel.

→ [advanced theory](advanced.en.md#isolateddeclarations)

</details>

<details><summary>8. How do project references help speed?</summary>

They split the code into projects: after a change only the affected ones are rebuilt.

→ [advanced theory](advanced.en.md#project-references)

</details>

<details><summary>9. How to find a slow spot in types?</summary>

`--generateTrace` writes a trace of checking; it is used to find the files and types that cost the most.

→ [advanced theory](advanced.en.md#finding-hot-spots)

</details>

<details><summary>10. Why is comparing speed by time unreliable?</summary>

Time changes from run to run; the Types and Instantiations counters or an average of several measurements are more reliable.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. Why is a complex type in a public API especially harmful?</summary>

Every user of the library repeats its checking and evaluation.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. What do bundlers do for type-checking speed?</summary>

Nothing: they do not check types; checking is moved to a separate `tsc --noEmit` command.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [21 · TypeScript in production](../21-typescript-in-production/overview.en.md)

## Sources

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TSConfig: Compiler Options](https://www.typescriptlang.org/tsconfig/)
- [TypeScript 5.5: isolatedDeclarations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-5.html)
