---
title: "JIT Compilation: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT Compilation: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tree-walking interpreter](../04-tree-walking-interpreter/basics.en.md), [bytecode and VMs](../06-bytecode-and-vm/basics.en.md) · **Time:** ~1.5 h

## Why compile at run time

An [interpreter](../04-tree-walking-interpreter/basics.en.md) has constant overhead: at every step it figures out what to do, which tree node or bytecode instruction it is looking at. An AOT (ahead-of-time) compiler removes this overhead, but it compiles everything in advance and knows nothing about how the program will behave. A JIT compiler combines the approaches:

| | Interpreter | AOT | JIT |
|---|---|---|---|
| Start-up | instant | instant (code is ready) | fast, but code is slow until warmed up |
| Peak speed | low | high | high, sometimes above AOT |
| Knows run-time types and frequencies | yes, but does not use them | no | yes, and uses them |
| Cost | always slow | long builds, large binaries | compilation time and memory at run time |

The core idea of a JIT is **to pay for compilation only where it pays off**. Most of a program's code runs rarely, and interpreting it is cheaper. A small part, the hot loops and functions, runs almost all the time and is worth compiling properly.

## An interpreter

Take the expressions from the [intermediate representation module](../07-intermediate-representation/basics.en.md) and a tree-walking interpreter:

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

On every call the interpreter compares `kind` with strings, looks the operation up in a dictionary, recurses, and builds the `env` dictionary. The arithmetic itself is a small share of this work.

## Compiling at run time

Our "JIT" generates Python source for the expression and compiles it with the built-in `compile` into CPython bytecode. The target here is bytecode rather than machine code, but the principle is the same: translate once, run many times without walking the tree.

```python
def to_source(node):
    kind = node[0]
    if kind == "num":
        return repr(node[1])
    if kind == "var":
        return node[1]
    return f"({to_source(node[1])} {kind} {to_source(node[2])})"


def compile_expr(node, params):
    """JIT step: generate Python source, compile it to bytecode once, return a function."""
    source = f"def jitted({', '.join(params)}):\n    return {to_source(node)}\n"
    namespace = {}
    exec(compile(source, "<jit>", "exec"), namespace)
    return namespace["jitted"], source


fn, source = compile_expr(poly, ["x"])
print(source, end="")
print(fn(4))
```

```text
def jitted(x):
    return ((x * x) + ((3 * x) + 1))
29
```

Generating source text and calling `exec` is a technique real libraries use: `dataclasses` and `namedtuple` create methods this way. Template engines such as Jinja2 likewise compile templates into Python code.

## Counters and thresholds

A JIT does not compile right away: most functions are called once or twice, and compiling them would not pay off. The runtime **counts calls** and compiles a function when the counter reaches a **threshold**. This mechanism is the basis of tiered compilation:

```python
class TieredFunction:
    """Interpret until the call count reaches the threshold, then compile and switch."""
    def __init__(self, node, params, threshold=3):
        self.node, self.params, self.threshold = node, params, threshold
        self.calls, self.compiled = 0, None

    def __call__(self, *args):
        self.calls += 1
        if self.compiled:
            return "compiled", self.compiled(*args)
        if self.calls >= self.threshold:              # hot: pay the compilation cost once
            self.compiled, _ = compile_expr(self.node, self.params)
        return "interpreted", evaluate(self.node, dict(zip(self.params, args)))


f = TieredFunction(poly, ["x"])
for x in range(5):
    print(x, f(x))
```

```text
0 ('interpreted', 1)
1 ('interpreted', 5)
2 ('interpreted', 11)
3 ('compiled', 19)
4 ('compiled', 29)
```

On the third call the function became hot: it ran in the interpreter one more time, and from the next call on the compiled version is used. Real runtimes do the same: .NET first emits fast unoptimized code (Tier 0), V8 interprets Ignition bytecode, and HotSpot interprets JVM bytecode. The specific tiers and thresholds are in [expert theory](expert.en.md).

## Warm-up

Let's compare the speed:

```python
import timeit

interpreted = timeit.timeit(lambda: evaluate(poly, {"x": 4}), number=200_000)
compiled = timeit.timeit(lambda: fn(4), number=200_000)
print("compiled is more than 5x faster:", interpreted / compiled > 5)
```

```text
compiled is more than 5x faster: True
```

On the machine where the examples ran, the difference was about 13 times; your number will differ. This is **warm-up**: the first calls are slow, then the program speeds up. Two practical consequences follow:

- a **benchmark** has to warm the code up first, otherwise it measures the interpreter and the compilation itself. BenchmarkDotNet, JMH and `pyperf` do this for you;
- **start-up time** of JIT languages is worse than AOT: the first requests to a freshly started server are handled more slowly.

## Common beginner mistakes

- ❌ Thinking a JIT compiles the whole program at start-up → ✅ it compiles on demand, usually only hot functions.
- ❌ Measuring performance on the first call → ✅ warm up first, then measure.
- ❌ Thinking a JIT is always slower than AOT → ✅ it sees real types and frequencies and can optimize more aggressively.
- ❌ Confusing a JIT with a bytecode interpreter → ✅ an interpreter executes bytecode; a JIT translates it into machine code.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [The compiler pipeline: AOT and JIT](../01-pipeline-and-interpreters/advanced.en.md)
- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md) — JIT and Native AOT in .NET
- [C#: BenchmarkDotNet](../../../csharp/libraries/benchmarkdotnet/overview.en.md) — warm-up in benchmarks

## Sources

- [Wikipedia: Just-in-time compilation](https://en.wikipedia.org/wiki/Just-in-time_compilation)
- [Python: Built-in functions — compile](https://docs.python.org/3/library/functions.html#compile)
- [Microsoft: Tiered compilation (runtime configuration)](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation)
- [V8: Launching Ignition and TurboFan](https://v8.dev/blog/launching-ignition-and-turbofan)
