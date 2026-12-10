---
title: "JIT Compilation"
lang: en
track: compilers
kind: module
doc: overview
slug: 10-jit
part: 3
levels: [1, 2, 3, 4]
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT Compilation

🌐 [Русский](overview.ru.md) · **English**

## In short

A **JIT** (just-in-time) compiler compiles a program while it runs rather than ahead of time. At first the code runs in an interpreter or a fast compiler, and the runtime counts calls and watches types. **Hot code** is then recompiled with optimizations based on what was observed: "this is always an `int`", "this call always goes to one class". If an assumption breaks, **deoptimization** kicks in: execution returns to the slow but general version. .NET, the JVM, V8 and PyPy work this way, and since 3.13 CPython has an experimental JIT too. This module builds a small JIT in Python and generates real machine code through LLVM.

## Key ideas

- A JIT pays compilation time while the program runs, so it compiles only what runs often.
- **Tiered compilation**: an interpreter or a fast compiler for start-up, an optimizing one for hot code.
- A **profile** is what the runtime has learned about the program: counters, types, branches. An AOT compiler does not know this.
- **Speculative optimization**: code is specialized for what was observed and protected by a **guard**.
- **Deoptimization**: if a guard fails, execution moves to unoptimized code with its state restored.
- An **inline cache** remembers the result of a method lookup right at the call site: monomorphic, polymorphic and megamorphic call sites.
- The price of a JIT: warm-up, memory for code, unpredictable compilation pauses.

## Minimal example

```python
import operator

OPS = {"+": operator.add, "-": operator.sub, "*": operator.mul, "<": operator.lt}


def evaluate(node, env):
    """Tree-walking interpreter for expressions: ("num", n) ("var", name) (op, left, right)."""
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    return OPS[kind](evaluate(node[1], env), evaluate(node[2], env))


poly = ("+", ("*", ("var", "x"), ("var", "x")), ("+", ("*", ("num", 3), ("var", "x")), ("num", 1)))
print(evaluate(poly, {"x": 4}))
```

```text
29
```

The interpreter walks the tree `x*x + 3*x + 1` from scratch on every call. In the [basics](basics.en.md) the same polynomial is compiled into a Python function on its third call and becomes more than five times faster, and in [advanced theory](advanced.en.md) into machine code through LLVM.

## When to use and when not

- ✅ Dynamic languages (JavaScript, Python, Lua): types are known only at run time, and a JIT exploits them.
- ✅ Long-running server processes: warm-up pays off over hours of work.
- ✅ Code generated at run time: regular expressions, database queries, shaders.
- ❌ Short utilities and on-demand functions (serverless): warm-up never pays off; AOT is better (.NET Native AOT, GraalVM Native Image).
- ❌ Platforms that forbid writable executable memory (iOS for third-party apps, some consoles).

## Material levels

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why JIT, interpretation and run-time compilation, counters and thresholds, warm-up |
| [2. Advanced](advanced.en.md) | profiles, speculation and guards, deoptimization, inline caches, OSR, machine code through LLVM |
| [3. Expert](expert.en.md) | compilation tiers in HotSpot, .NET, V8, CPython, PyPy; specialization in CPython, pitfalls, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 10-jit level 5` |
| 6. Tests | not generated yet — `/learn compilers 10-jit level 6` |

## Related materials

- Prerequisites: [bytecode and VMs](../06-bytecode-and-vm/overview.en.md), [code generation](../08-code-generation/overview.en.md)
- Nearby: [runtime and garbage collection](../09-runtime-and-gc/overview.en.md), [the pipeline: AOT and JIT](../01-pipeline-and-interpreters/overview.en.md)
- In other tracks: [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md), [C#: performance](../../../csharp/modules/19-performance/overview.en.md), [Python: performance](../../../python/modules/18-performance/overview.en.md), [JavaScript: performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)
