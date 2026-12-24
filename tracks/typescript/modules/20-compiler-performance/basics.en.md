---
title: "Compiler performance: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Compiler performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on TypeScript 7.0.2 and Node.js 24.15. Times and memory are removed from the output (they change from run to run), only the counters are kept. Absolute values depend on the TypeScript version and the `lib` set.

## What this module is about

Type checking is work and on large projects it takes noticeable time: the editor "thinks", CI waits. Before speeding anything up one needs to measure: to understand what the compiler is busy with — your code or someone else's declarations. The module shows basic techniques: the statistics of `--extendedDiagnostics`, reducing the set of `lib`, `skipLibCheck` and incremental checking. The running example is a project of 301 files imitating shop modules. It builds on `tsconfig.json` and the options `lib` and `types` ([module 08](../08-modules-and-tsconfig/basics.en.md)), declaration files ([module 15](../15-declaration-files/basics.en.md)) and building ([module 16](../16-build-and-monorepos/basics.en.md)).

By the end of the module the reader can:

- read the output of `--extendedDiagnostics`: files, lines, types, time;
- understand where tens of thousands of lines come from in a project of a few hundred;
- limit `lib` and `types` and turn on `skipLibCheck` knowing the price;
- turn on incremental checking and assign a `.tsbuildinfo` file;
- tell a real speedup from measurement noise.

## Measuring: --extendedDiagnostics

The `--extendedDiagnostics` flag prints checking statistics: the number of files, lines, types and instantiations, plus time and memory. For a one-file project with default settings:

```console
$ npx tsc --extendedDiagnostics
Files:              68
Lines:           57173
Types:             342
Instantiations:      0
```

Almost 57 thousand lines are not your code but the built-in `lib` declarations: by default the DOM and related libraries are included.

## Fewer files: lib and types

Limit `lib` to what is really needed (for Node.js — `es2023`), and the counters drop several times:

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

More on the options is in [module 08](../08-modules-and-tsconfig/overview.en.md): in TypeScript 7 `types` is empty by default, so `@types` packages are not picked up on their own.

## skipLibCheck

The `skipLibCheck` option skips checking `.d.ts` files (including those from `node_modules`): checking gets faster at the price of errors in declarations going unnoticed (see [module 15](../15-declaration-files/overview.en.md)). It is on in the file created by `tsc --init`.

## Incremental builds

The `incremental` option writes information about the checked files to a `.tsbuildinfo` file, and the next run checks only what changed. The file path is set by `tsBuildInfoFile`:

```console
$ npx tsc -p .
$ ls .cache
.cache/app.tsbuildinfo
```

## An analogy: a warehouse inventory

Type checking is a warehouse inventory. First look at what the work consists of: your warehouse has 300 racks with your goods and the inventory by default also recounts a huge neighboring warehouse of built-in declarations (DOM, tens of thousands of lines) although Node.js does not need it. The solutions: do not recount someone else's (`lib`, `types`), do not recheck the packaging of someone else's (`skipLibCheck`) and recount only the changed racks (`incremental`). But measure first: otherwise one can speed up something that is already fast.

```mermaid
flowchart LR
    M[tsc --extendedDiagnostics] --> A{what dominates?}
    A -->|Lines far above your code| L[lib, types]
    A -->|Check time of .d.ts| S[skipLibCheck]
    A -->|many unchanged files| I[incremental]
    A -->|your own types are slow| T[simplify types, see advanced level]
```

## A scenario: a project of 301 files: what each setting gives

A script generated 300 modules: each declares an interface and a function calling a function of a neighboring module, plus `main.ts`. The project is checked with four variants of settings; all measurements were done on one machine one after another so the order of magnitude can be compared and not the last digit. The configurations:

```json
// tsconfig.json: the baseline (300 modules m0.ts ... m299.ts plus main.ts)
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "noEmit": true,
    "allowImportingTsExtensions": true
  },
  "include": ["src"]
}

// variant 2: add to compilerOptions
"lib": ["es2023"], "types": []

// variant 3: add to variant 2 (or to the baseline for variant 3b)
"skipLibCheck": true

// variant 4: add to variant 2
"incremental": true, "tsBuildInfoFile": ".cache/app.tsbuildinfo"
```

```text
$ npx tsc -p . --extendedDiagnostics            # baseline
Files:             368
Lines:           58973
Types:           36692
Instantiations:  39859
Memory used:    77500K
Check time:     0.510s
Total time:     0.718s

$ npx tsc -p t1.json --extendedDiagnostics      # variant 2: lib es2023, types []
Files:             362
Lines:           13443
Types:           11614
Instantiations:  13988
Memory used:    28277K
Check time:     0.051s
Total time:     0.187s

$ npx tsc -p t4.json --extendedDiagnostics      # variant 3b: baseline + skipLibCheck
Files:             368
Lines:           58974
Check time:     0.027s
Total time:     0.171s

$ npx tsc -p t3.json --extendedDiagnostics      # variant 4: first run
Files:                   362
Check time:           0.080s
Total time:           0.200s
$ ls .cache
app.tsbuildinfo
$ npx tsc -p t3.json --extendedDiagnostics      # second run, nothing changed
Total time:           0.173s
$ echo "// touched" >> src/m299.ts
$ npx tsc -p t3.json --extendedDiagnostics      # one file changed
Check time:           0.101s
Total time:           0.250s
```

### Walkthrough

- The baseline check reads 368 files and almost 59 thousand lines although your own code is 301 files of a few lines each. The rest are built-in `lib` files included by default (DOM and others). Among them are 36 692 types and 39 859 instantiations: they, not your code, determine the time (0.5 s of checking).
- Variant 2 (`lib: ["es2023"]`, `types: []`) reduces lines to 13 443 and types to 11 614 and the check time from 0.510 to 0.051 s. Memory drops from 77 to 28 MB. The files did not disappear (362): the `lib` files remain but far fewer. The price: DOM types (`document`, `window`) cannot be used in this project; for Node.js this is not needed but for browser code `lib` must include `dom`.
- Variant 3b (only `skipLibCheck: true` on the baseline configuration) gives a check time of 0.027 s without losing available types: the checking of `.d.ts` is skipped while the types themselves remain. The price — errors in declarations (your own and from `node_modules`) go unnoticed ([module 15](../15-declaration-files/basics.en.md)). So a typical setting is `skipLibCheck: true` and a sensible `lib`.
- The incremental variant writes `.cache/app.tsbuildinfo`; here it gives no visible gain (0.200 s on the first run, 0.173 s on the second, 0.250 s after editing one file): the project is small and `tsc` 7 is already fast so the overhead is comparable to the gain. Incrementality pays off on large projects and together with project references (`tsc -b`, [advanced level](advanced.en.md)).
- Measurement is noisy: two runs of the baseline configuration in a row gave 0.528 s and 0.318 s of checking. One measurement proves nothing; it should be repeated 3–5 times looking at the order of magnitude and at the counters (lines, types) which do not change from run to run.

## When to use what

| Symptom | Cause | Remedy | Price |
|---|---|---|---|
| tens of thousands of lines in `Lines` | extra `lib` | `lib: ["es2023"]` | no DOM types |
| long checking of `.d.ts` | someone else's declarations | `skipLibCheck` | errors in `.d.ts` are not visible |
| unneeded `@types` included | `types` | `types: ["node"]` | list the needed ones |
| rechecking the unchanged | no cache | `incremental`, `tsc -b` | a `.tsbuildinfo` file |
| complex types in your code | recursion, large unions | simplify types | see the advanced level |
| time in the editor | a large project | project references | project structure |

Comparison: in TypeScript 7 the compiler is written in Go and works noticeably faster than before (on this project a full check took fractions of a second) so the performance settings are mostly needed for large codebases. Other ecosystems solve the same task with their own caches: incremental compilation in .NET and Rust, `mypy --cache-dir` in Python ([Python: types](../../../python/modules/01-environment/basics.en.md)). Bundlers (esbuild, Vite) do not check types at all so they are fast for a different reason ([module 16](../16-build-and-monorepos/basics.en.md)).

## Try it yourself

1. Run `tsc --extendedDiagnostics` with the `skipLibCheck: true` setting and without it. What changes in the counters `Files` and `Lines` and what in the checking time?
2. Run the baseline configuration twice in a row. Do `Check time`, `Lines`, `Types` match?
3. Replace `"lib": ["es2023"]` with `"lib": ["es2023", "dom"]`. What happens to the counters?

<details>
<summary>Answers</summary>

1. The counters `Files` (368) and `Lines` (about 59 thousand) practically do not change: the files are read as before. The check skips `.d.ts` so `Check time` drops from 0.5 s to 0.03 s (in this project). The speedup is achieved by skipping the check and not by reducing the volume.
2. The counters `Files`, `Lines`, `Types` are the same while the time differs (0.528 s and 0.318 s): the time is noisy, the counters are deterministic. So variants are compared by the counters and the measurement is repeated.
3. Lines and types return to the level of the baseline configuration (`Lines` 58 570, `Types` 36 649) and `Check time` to 0.4–0.6 s: the DOM declarations account for almost the whole gain of variant 2. Include `dom` only for browser code.

</details>

## Summary

- Before speeding up checking one measures: `--extendedDiagnostics` shows files, lines, types and time.
- The main volume in a small project is the built-in `lib`; `lib` and `types` limit the excess.
- `skipLibCheck` speeds up checking but hides errors in `.d.ts`.
- `incremental` pays off on large projects while on small ones its gain may be indistinguishable.
- Time is noisy, counters are stable: the measurement must be repeated.

**Next:** the settings speed up checking but do not answer how a production project is structured as a whole: strict options, a linter, checking in CI, dependency updates. This is the topic of the last module of the path — [TypeScript in production](../21-typescript-in-production/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [16 · Build and monorepos](../16-build-and-monorepos/overview.en.md)

## Sources

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TSConfig: incremental](https://www.typescriptlang.org/tsconfig/#incremental)
- [TSConfig: skipLibCheck](https://www.typescriptlang.org/tsconfig/#skipLibCheck)
