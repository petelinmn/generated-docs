---
title: "JIT Compilation: Expert"
lang: en
track: compilers
kind: module
doc: expert
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT Compilation: Expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference: compilation tiers in runtimes

| Runtime | Tiers | Specifics |
|---|---|---|
| HotSpot (JVM) | 0 — interpreter; 1 — C1 without profiling; 2 — C1 with basic profiling; 3 — C1 with full profiling; 4 — C2 | the usual path is 0 → 3 → 4; `-XX:TieredStopAtLevel=1` keeps only C1; Graal as an alternative JIT |
| .NET (CoreCLR, RyuJIT) | Tier 0 (fast unoptimized code), instrumented Tier 0, Tier 1 (optimized), OSR | tiered compilation by default since .NET Core 3.0; OSR since .NET 7; dynamic PGO by default since .NET 8; ReadyToRun is precompiled code in place of Tier 0; Native AOT has no JIT |
| V8 (Chrome, Node.js) | Ignition (bytecode interpreter) → Sparkplug (baseline compiler, 2021) → Maglev (fast optimizing, 2023) → TurboFan (optimizing) | Maglev and TurboFan need type feedback; hidden classes and inline caches |
| CPython 3.11+ | specializing adaptive interpreter (PEP 659) | bytecode instructions replace themselves with versions specialized for observed types |
| CPython 3.13+ | experimental copy-and-patch JIT (PEP 744) | works on traces of micro-ops (uops); in 3.14 it ships in the official Windows and macOS builds, off by default, enabled with `PYTHON_JIT=1`; not supported in the free-threaded build |
| PyPy | a meta-tracing JIT generated from an interpreter written in RPython | traces the interpreter's loops, not the source program |
| LuaJIT | a tracing JIT | very fast start-up and compilation |
| Numba | a JIT for Python functions on numbers and arrays via LLVM (llvmlite) | compiles on the first call with concrete argument types |
| GraalVM Truffle | partial evaluation of an AST interpreter | one language interpreter also yields a JIT |

## Reference: methods and traces

| | Method JIT | Tracing JIT |
|---|---|---|
| Unit of compilation | a whole function (method), with inlined calls | an execution path through a hot loop (a trace), including calls |
| Branches | all are compiled | branches not on the trace get guards with side exits |
| Strengths | predictability, good for branchy logic | aggressive loop specialization, simplicity |
| Weaknesses | a complex optimizer | trace explosion on branchy code |
| Examples | HotSpot, RyuJIT, V8 (TurboFan, Maglev) | LuaJIT, PyPy, TraceMonkey (Firefox's former JIT) |

## Internals

- **Code cache**: an area of executable memory for compiled code. In the JVM its size is limited (`-XX:ReservedCodeCacheSize`). When the cache is full, compilation stops and performance drops abruptly.
- **W^X** (write xor execute): a memory page is never writable and executable at the same time. A JIT writes code into a writable page and then switches its protection to executable (`mprotect`, `VirtualProtect`), or keeps two mappings of the same physical memory. This makes attacks that inject the attacker's instructions harder.
- **Deoptimization metadata**: for every guard the compiler records how to rebuild the interpreter frames from the registers and stack of the optimized code (frame states).
- **Hidden classes** (shapes, maps): V8 gives objects with the same set of fields in the same order a shared hidden class. An inline cache compares the hidden-class pointer in a single instruction.
- **Background compilation**: optimizing JITs compile on separate threads while the program keeps running in the slow tier.
- **Copy-and-patch**: at build time CPython uses Clang to compile machine-code templates for every micro-op. At run time the JIT copies templates back to back and writes addresses and constants into the "holes". It is fast and needs no LLVM at run time, but the code quality is lower than an optimizing compiler's.

## Specialization in CPython

Since 3.11, CPython rewrites bytecode instructions while running (PEP 659). After a few executions, a generic instruction is replaced with one specialized for the observed types. This is not a JIT to machine code, but the same profile-and-guard technique inside the interpreter:

```python
import dis


def add(a, b):
    return a + b


for _ in range(100):                                  # warm up: let the interpreter specialize
    add(1, 2)
dis.dis(add, adaptive=True)
```

```text
  4           RESUME_CHECK             0

  5           LOAD_FAST_BORROW_LOAD_FAST_BORROW 1 (a, b)
              BINARY_OP_ADD_INT        0 (+)
              RETURN_VALUE
```

`BINARY_OP` became `BINARY_OP_ADD_INT`: inside it is a check that both operands are `int`. Pass strings, and the check fails; after a few misses the instruction **despecializes** and then specializes anew:

```python
for _ in range(100):
    add("a", "b")
dis.dis(add, adaptive=True)
```

```text
  4           RESUME_CHECK             0

  5           LOAD_FAST_BORROW_LOAD_FAST_BORROW 1 (a, b)
              BINARY_OP_ADD_UNICODE    0 (+)
              RETURN_VALUE
```

The experimental JIT of 3.14 is enabled by an environment variable when the interpreter starts, so let's check it in a child process:

```python
import subprocess
import sys

code = "import sys; print(sys._jit.is_available(), sys._jit.is_enabled())"
for value in ("0", "1"):
    result = subprocess.run([sys.executable, "-c", code], env={"PYTHON_JIT": value},
                            capture_output=True, text=True)
    print(f"PYTHON_JIT={value}:", result.stdout.strip())
```

```text
PYTHON_JIT=0: True False
PYTHON_JIT=1: True True
```

The official 3.14.11 build for Windows contains the JIT (`is_available`), but enables it only with `PYTHON_JIT=1`. The `sys._jit` module appeared in 3.14. The underscore in the name means it is an internal API and may change.

## Pitfalls

### A benchmark without warm-up

The first calls run in a slow tier and include compilation time. A "single call under `time`" measurement measures the interpreter and the JIT, not your code. Benchmarking tools warm code up and check that results are stable: BenchmarkDotNet in .NET, JMH in Java, `pyperf` in Python. In .NET this is especially visible: without warm-up you see the Tier 0 version, sometimes several times slower than Tier 1.

### A deoptimization loop

If a JIT speculates and fails again and again, the program spends its time compiling and rolling back. Runtimes cap the number of repeated speculations, after which the site is marked "do not optimize". In Node.js you can see this with `--trace-deopt` and `--trace-opt`: the same function is optimized and deoptimized in circles.

### Megamorphic call sites

Generic code that sees objects of dozens of classes (an event handler, a serializer, `Array.prototype.map` with different lambdas) becomes megamorphic: the inline cache stops helping, and there is no inlining. Sometimes it helps to "duplicate" the hot code so that each call site sees one type.

### Object shapes in JavaScript

In V8 the objects `{x, y}` and `{y, x}` get different hidden classes, as does an object that had a field added later or removed with `delete`. A function processing such objects interchangeably becomes polymorphic. Create objects with one constructor and the same field order.

### Start-up time and memory

A JIT runtime keeps the compiler, profiles and code in memory. For a function that lives for seconds (serverless, a CLI utility), warm-up never pays off. Hence precompilation: ReadyToRun and Native AOT in .NET, GraalVM Native Image and the AOT cache in Java, V8 heap snapshots in Node.js.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Interpreter only | simplicity, instant start-up, portability | low peak speed |
| Specializing interpreter (CPython 3.11+) | speed-up without generating machine code | a lower ceiling than a JIT |
| Baseline JIT (Sparkplug, Tier 0) | fast compilation, no interpreter overhead | no optimizations |
| Optimizing JIT | peak speed, uses the profile | warm-up, memory, complexity, deoptimizations |
| AOT (Native AOT, GraalVM Native Image) | instant start-up, predictability | no profile-based speculation, limits on reflection and code generation |
| AOT + PGO | a profile from a training run | the profile may not match the real workload |

## Interview questions

1. **How does a JIT differ from AOT compilation?** <details><summary>Answer</summary>A JIT compiles at run time and can use the profile: real types, branch frequencies, classes at call sites. AOT compiles ahead of time: faster start-up, but more conservative optimizations.</details>
2. **What is tiered compilation, and why use it?** <details><summary>Answer</summary>Code first runs in a cheap tier (an interpreter or a fast compiler) that collects a profile, and hot code is recompiled by an optimizing tier. It is a compromise between start-up time and peak speed.</details>
3. **What is speculative optimization?** <details><summary>Answer</summary>Generating code for the observed behavior ("this is always `int`") with a guard that transfers execution to general code when the assumption is violated.</details>
4. **What is deoptimization, and what has to be stored for it?** <details><summary>Answer</summary>A transition from optimized to unoptimized code when a speculation fails. The interpreter frames have to be rebuilt: variable values, the bytecode position, inlined calls. For that the compiler stores metadata for every guard point.</details>
5. **What is an inline cache, and what states does it have?** <details><summary>Answer</summary>A cache of a method or field lookup result at the call site itself, keyed by the receiver's class or hidden class. States: uninitialized, monomorphic (1 class), polymorphic (several), megamorphic (too many, a general lookup).</details>
6. **Why do monomorphic call sites matter for performance?** <details><summary>Answer</summary>A single receiver allows inlining the method, and after inlining the other optimizations kick in: constant propagation, check elimination, register allocation across the combined code.</details>
7. **What is OSR?** <details><summary>Answer</summary>On-stack replacement: switching from an interpreted frame to a compiled one in the middle of a function's execution, usually at the back edge of a hot loop. It is needed for functions called once that run for a long time.</details>
8. **How does a tracing JIT differ from a method JIT?** <details><summary>Answer</summary>A tracing JIT compiles an execution path through a hot loop, including calls, and puts exits on branches not covered. A method JIT compiles the whole function with all its branches.</details>
9. **Why does a benchmark on a JIT platform need warm-up?** <details><summary>Answer</summary>The first calls run in a slow tier and include compilation time. Without warm-up the measurement does not reflect steady-state performance.</details>
10. **What is W^X, and why does a JIT compiler care?** <details><summary>Answer</summary>The "write or execute" policy: a page is never writable and executable at the same time. A JIT writes code, then flips the page protection or uses two mappings. This protects against code injection.</details>
11. **What does CPython's specializing interpreter do?** <details><summary>Answer</summary>It replaces generic bytecode instructions with specialized ones (`BINARY_OP_ADD_INT`, `LOAD_ATTR_INSTANCE_VALUE`) based on observed types, with guards and rollback on misses. It does not generate machine code.</details>
12. **Trick question: why is JIT code sometimes faster than AOT C++ code?** <details><summary>Answer</summary>A JIT knows the real profile: it can inline a virtual call with a single actual receiver, drop checks based on observed values, and optimize for the specific processor. AOT code must be correct for all possible inputs.</details>
13. **When is a JIT a poor fit?** <details><summary>Answer</summary>Short-lived processes (warm-up never pays off), tight memory limits, platforms without writable executable memory (iOS), and requirements for predictable latency from the very start.</details>

## Cheat sheet

- JIT = a profile + compiling hot code at run time.
- Tiers: interpreter or Tier 0 → optimizing compiler. OSR switches in the middle of a loop.
- Speculation is protected by guards; on failure, deoptimization.
- Inline cache: mono → poly → mega. A monomorphic call can be inlined.
- HotSpot 0–4, .NET Tier 0/Tier 1 + PGO, V8 Ignition → Sparkplug → Maglev → TurboFan.
- CPython: specialization since 3.11, an experimental JIT since 3.13, `PYTHON_JIT=1` in 3.14.
- Benchmark only after warm-up.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Code generation](../08-code-generation/expert.en.md) — linear scan in JITs, LLVM
- [Runtime and garbage collection](../09-runtime-and-gc/expert.en.md) — safepoints and stack maps
- [C#: performance](../../../csharp/modules/19-performance/overview.en.md), [Python: performance](../../../python/modules/18-performance/overview.en.md), [JavaScript: performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)

## Sources

- [PEP 659 – Specializing Adaptive Interpreter](https://peps.python.org/pep-0659/)
- [PEP 744 – JIT Compilation](https://peps.python.org/pep-0744/)
- [What's New In Python 3.14](https://docs.python.org/3/whatsnew/3.14.html)
- [Microsoft: How tiered compilation works in OpenJDK](https://devblogs.microsoft.com/java/how-tiered-compilation-works-in-openjdk/)
- [Microsoft: Runtime configuration options for compilation](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation)
- [V8: Sparkplug — a non-optimizing JavaScript compiler](https://v8.dev/blog/sparkplug)
- [V8: Maglev — V8's Fastest Optimizing JIT](https://v8.dev/blog/maglev)
- [Xu, Kjolstad. Copy-and-Patch Compilation (OOPSLA 2021)](https://dl.acm.org/doi/10.1145/3485513)
