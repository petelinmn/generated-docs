---
title: "BenchmarkDotNet: expert"
lang: en
track: csharp
kind: library
doc: expert
slug: benchmarkdotnet
part: 2
tags: [benchmarkdotnet, toolchains, jit, tiered-compilation, statistics, interview-questions]
versions: ".NET 11, C# 15; BenchmarkDotNet 0.16.0-preview.2"
status: verified
updated: 2026-12-22
---

# BenchmarkDotNet: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) and [advanced](advanced.en.md). **Time:** ~30 min.

## Internals

BenchmarkDotNet does not measure code in your process. It:

1. finds methods with `[Benchmark]`;
2. **generates a separate project** with wrapper code for each benchmark (that is why the child build looks for the `.csproj`);
3. builds it in Release and runs it as a **separate process** (the "default" toolchain — for a specific runtime version);
4. runs the stages: *Pilot* (choosing the number of operations per iteration), *Warmup*, *Actual* (measurements); recomputes the time per operation by `OperationsPerInvoke`;
5. computes statistics (the mean, the confidence interval, the standard deviation), marks outliers;
6. supplements with diagnoser data (`MemoryDiagnoser`: GC counters and `Allocated`).

Verified indirectly: the child process in our environment really needed access to the `.csproj` (the error "Unable to find … and its subfolders" from a deep folder); the values `IterationCount`, `WarmupCount`, `LaunchCount` were printed in the report header.

The stages are visible in the run log. Verified in 0.16.0-preview.2: the lines `WorkloadJitting`, `WorkloadPilot` (choosing the number of operations: `1 op`, `16 op`, `32 op`…), `WorkloadWarmup`, `WorkloadActual`, `WorkloadResult`, and `WorkloadExtra` — one extra iteration for each benchmark with `MemoryDiagnoser` (6 lines for 6 such benchmarks). There were no `Overhead*` stages, which the documentation of the 0.15 line describes.

**In-process toolchain.** `[InProcess]` (or `--inProcess`) runs a benchmark through `InProcessEmitToolchain` right in the host process: verified — the report shows `Toolchain=InProcessEmitToolchain`, and the log has no `Benchmark Process … has exited` line for it, while for ordinary jobs there is one. It is faster to start and does not need a child build, but the benchmark shares the process (its JIT state, GC settings, loaded code) with BenchmarkDotNet itself, and you cannot compare runtimes.

## Reference

| Attribute | Purpose |
|---|---|
| `[Benchmark]`, `Baseline = true`, `OperationsPerInvoke = n` | a measured method; the comparison base; the time is divided by `n` operations |
| `[Params(…)]`, `[ParamsSource(nameof(…))]`, `[ParamsAllValues]` | values of a field/property: a list, a member that returns them, all values of `bool`/`enum` |
| `[Arguments(…)]`, `[ArgumentsSource(nameof(…))]` | arguments of the benchmark method itself |
| `[GlobalSetup]`/`[GlobalCleanup]` | once per benchmark, outside the measurement |
| `[IterationSetup]`/`[IterationCleanup]` (`Target = …`) | before every iteration; forces `InvocationCount = 1`, `UnrollFactor = 1` |
| `[BenchmarkCategory]`, `[GroupBenchmarksBy(…)]`, `[CategoriesColumn]` | grouping in the report and filtering by `--anyCategories` |
| `[SimpleJob(…)]`, `[ShortRunJob]`, `[MediumRunJob]`, `[LongRunJob]`, `[DryJob]`, `[InProcess]` | run jobs |
| `[MemoryDiagnoser]`, `[ThreadingDiagnoser]`, `[ExceptionDiagnoser]`, `[DisassemblyDiagnoser]`, `[EventPipeProfiler(…)]` | diagnosers: allocations, thread pool and locks, exceptions, JIT assembly, a trace |
| `[RankColumn]`, `[MedianColumn]`, `[MinColumn]`, `[MaxColumn]` | extra columns |

| Command-line option (`BenchmarkSwitcher`) | What it does |
|---|---|
| `--list flat` | list the benchmarks without running them |
| `--filter "*Bench.Concat*" "*Span*"` | run by masks |
| `--job dry` / `short` / `medium` / `long` | add a job of this kind |
| `--exporters json csv` | extra report formats |
| `--inProcess`, `--runtimes net10.0 net11.0`, `--memory` | toolchain, runtimes, `MemoryDiagnoser` |

Verified (0.16.0-preview.2, .NET 11) with `BenchmarkSwitcher.FromAssembly(...).Run(args)`:

- `--list flat` printed all 16 benchmarks as `Class.Method`; `--filter` with two masks ran only them;
- `[ArgumentsSource]` and `[Arguments(10), Arguments(20)]` gave a row per set (the columns `s`, `n`); `[ParamsAllValues]` on `bool` — `False` and `True`; `[ParamsSource]` — `8` and `64`;
- `[IterationSetup(Target = nameof(SortCopy))]` moved the method into a separate job with `InvocationCount = 1`, `UnrollFactor = 1`, and BenchmarkDotNet warned `MinIterationTime`: an iteration of one call is too short for an accurate measurement;
- `OperationsPerInvoke = 16` for a loop of 16 steps gave `0.96 ns` per operation;
- `[ExceptionDiagnoser]` showed `Exceptions 1.0000` for a method that throws, `[ThreadingDiagnoser]` — `Completed Work Items 1.0167` for `Task.Run`;
- by default the results are `*-report-github.md`, `*-report.csv`, `*-report.html` in `BenchmarkDotNet.Artifacts/results`; `--exporters json` added `*-report-full-compressed.json`;
- during the run BenchmarkDotNet switched the Windows power plan to "High performance" (`Setup power plan` in the log) and restored it afterwards.

## Edges and gotchas

**1. Release only.** Verified: a refusal in Debug.

**2. Absolute numbers are not portable.** Time depends on the processor, power, JIT version; compare `Ratio`.

**3. Outliers and noise.** Verified: the report says `1 outlier was removed`; with a small `iterationCount` the confidence interval is wide (`Error 4950 ns` at `Mean 48,979 ns` for `N=1000`).

**4. Allocations are more accurate than time.** `Allocated` is deterministic (verified: `12576 B` at `N=100`), time floats.

**5. Setup inside a benchmark.** It ends up in the measurement; move it into `[GlobalSetup]`.

**6. The BenchmarkDotNet version and the runtime version.** Verified: 0.15.8 did not recognize .NET 11, 0.16.0-preview.2 did.

**7. Tiered compilation and PGO.** Code is first compiled quickly and without optimizations, then recompiled; BenchmarkDotNet's warm-up exists for exactly this. "First run" results in an application may differ from steady-state ones.

**8. Dead code elimination.** An unused result could in theory be cut out; always return a value (on our loop there was no difference — do not rely on it).

**9. Micro vs macro.** A nanosecond win does not matter if the method is called rarely; profile the application first.

**10. Parallel runs.** Do not run benchmarks simultaneously with other load on the machine — noise. Verified: a re-run of the [basics](basics.en.md) example with the CPU loaded by 43% by other programs gave `Concat N=100 — 3,076.9 ns` instead of `904.1 ns` and `Error` larger than `StdDev` several times over, while `Allocated` stayed the same (`12576 B`, `768 B`, `1025976 B`, `4576 B`).

**11. `[IterationSetup]` distorts short benchmarks.** It forces one call per iteration (`InvocationCount = 1`) and a `MinIterationTime` warning (verified); for microsecond methods prepare data in `[GlobalSetup]` or make the iteration longer.

**12. `Dry` measures a cold start.** `--job dry` gave `89,100 ns` for a method whose steady time is `2.2 ns` (verified): one call without warm-up includes JIT compilation. Use it to check that benchmarks run, not for numbers.

**13. `[InProcess]` is not isolated.** The benchmark lives in the host process (verified: no child process); different runtimes and process-level settings cannot be compared that way.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| BenchmarkDotNet | reliable microbenchmarks, statistics, diagnosers | slow, micro-level only |
| `Stopwatch` by hand | quick and simple | warm-up, noise, GC — unreliable |
| Profilers (dotnet-trace, PerfView) | find bottlenecks in a real application | do not give precise comparisons of variants |
| Load tests (k6, NBomber) | real scenarios | not about a single method |
| Built-in counters and metrics | in production | indirect |

## Code review checklist

- Is the project built and run in Release, on the target runtime, with a BenchmarkDotNet version that recognizes it?
- Do benchmarks return a result or use `Consumer`, so that nothing is thrown out as dead code?
- Is preparation in `[GlobalSetup]`, and `[IterationSetup]` used only where the state really must be renewed?
- Is there a `Baseline` and `[MemoryDiagnoser]`; are conclusions drawn from `Ratio` and `Allocated` rather than absolute nanoseconds?
- Are input sizes realistic and parameterized (`[Params]`, `[Arguments]`)?
- Are shortened jobs (`SimpleJob` with small counts, `Dry`) used only for checks, not for published numbers?
- Is the comparison made on one machine without background load, and is the environment recorded with the results?

## Interview questions

<details><summary>1. Why BenchmarkDotNet if there is `Stopwatch`?</summary>

JIT warm-up, many iterations, statistics, GC accounting, process isolation — `Stopwatch` over one run gives unreliable numbers.

</details>

<details><summary>2. Why are benchmarks run in Release?</summary>

In Debug code is not optimized; BenchmarkDotNet refuses to work (verified).

</details>

<details><summary>3. What do `Mean`, `Error`, `StdDev`, `Ratio` mean?</summary>

The mean; half of the 99.9% confidence interval; the standard deviation; the ratio to the baseline benchmark.

</details>

<details><summary>4. How do you measure memory allocations?</summary>

`[MemoryDiagnoser]`: `Gen0/Gen1/Allocated` (verified: 12,576 B against 768 B).

</details>

<details><summary>5. What is `[GlobalSetup]` for?</summary>

To prepare data once, outside the measurement.

</details>

<details><summary>6. What are `Baseline` and `Ratio`?</summary>

The comparison base and the relative time (verified: `Builder` = 0.02 of `Concat` at N=1000).

</details>

<details><summary>7. How does BenchmarkDotNet isolate benchmarks?</summary>

It generates a separate project per benchmark and runs a separate process.

</details>

<details><summary>8. Why return a value from a benchmark?</summary>

So the JIT does not remove the computation as dead code.

</details>

<details><summary>9. Trick question: an optimization gives 5% in a microbenchmark but the application did not get faster. Why?</summary>

The method is not hot; the bottleneck is elsewhere (DB, network, allocations in another part). You need a profiler.

</details>

<details><summary>10. Trick question: a benchmark at `N=1000` showed a huge difference and at `N=10` almost none. What do you do?</summary>

Parameterize with `[Params]` using realistic sizes; algorithmic complexity shows on large data (verified: 5× at 100, 65× at 1000).

</details>

<details><summary>11. Trick question: on CI the same benchmark gives other numbers. Why?</summary>

A different machine/load/power; compare `Ratio` and `Allocated` in the same environment and do not use absolute thresholds.

</details>

<details><summary>12. What do `WorkloadPilot` and `WorkloadWarmup` do?</summary>

The pilot picks how many operations per iteration are needed for the iteration to last long enough (the log shows `1 op`, `16 op`, `32 op`…); the warm-up runs iterations until the JIT has finished its tiers, and only then `WorkloadActual` measures (verified in the log).

</details>

<details><summary>13. Trick question: a benchmark of `Math.Sqrt(i)` in a loop is as fast as an empty loop. Why?</summary>

The result is not used, and the JIT removed the computation as dead code (verified: `Ratio 0.92` against the empty loop and `5.59` when the sum is returned). Return the value or pass it to `Consumer.Consume`.

</details>

<details><summary>14. When is `[InProcess]` appropriate?</summary>

When a child build is impossible or too slow (restricted environments, quick checks). The price is no isolation: the benchmark runs in BenchmarkDotNet's own process (verified: `InProcessEmitToolchain`, no child process), so you cannot compare runtimes and process settings.

</details>

## Related materials

- Back: [advanced](advanced.en.md). Check yourself: [quiz](quiz.en.md) and [exercises](exercises.en.md).
- [19 · Performance](../../modules/19-performance/overview.en.md)
- [12 · Memory and GC](../../modules/12-memory-and-gc/overview.en.md)
- [22 · Observability](../../modules/22-observability/overview.en.md) — metrics in production.

## Sources

- [BenchmarkDotNet: How it works](https://benchmarkdotnet.org/articles/guides/how-it-works.html)
- [BenchmarkDotNet: Toolchains](https://benchmarkdotnet.org/articles/configs/toolchains.html)
- [.NET: Tiered compilation](https://learn.microsoft.com/dotnet/core/runtime-config/compilation)
- [BenchmarkDotNet: Parameterization](https://benchmarkdotnet.org/articles/features/parameterization.html)
- [BenchmarkDotNet: Console arguments](https://benchmarkdotnet.org/articles/guides/console-args.html)
- [BenchmarkDotNet: Diagnosers](https://benchmarkdotnet.org/articles/configs/diagnosers.html)
