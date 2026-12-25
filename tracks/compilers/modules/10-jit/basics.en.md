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
updated: 2026-12-24
---

# JIT Compilation: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tree-walking interpreter](../04-tree-walking-interpreter/basics.en.md), [bytecode and VMs](../06-bytecode-and-vm/basics.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 06](../06-bytecode-and-vm/basics.en.md) showed a virtual machine with bytecode, and [module 09](../09-runtime-and-gc/basics.en.md) the runtime around it. The last module of the track explains how the runtime speeds up a program right while it is running. The prerequisites are the tree interpreter and the virtual machine. By the end of the module the reader can:

- explain when compilation at run time is justified;
- describe call counters, the threshold and warm-up;
- explain specialisation by types and deoptimisation;
- compare an interpreter, AOT and a JIT by startup speed and peak speed.

## The model: an interpreter who memorises frequent phrases

A **JIT compiler** (just-in-time) compiles code **while the program is running**, not in advance. The analogy is an interpreter at negotiations: rare phrases they translate from a dictionary every time, and frequent ones they learn by heart and say at once. The runtime does the same: at first everything is **interpreted**; for each function and loop a **counter** of executions is kept; when it exceeds a **threshold**, the code is considered **hot** and is compiled into machine code. After **warm-up** the hot places run fast. The main advantage over ahead-of-time compilation is knowledge of actual operation: which types really arrive, which branch of a condition is chosen almost always. The compiler makes a **guess** (for example, “here are always integers”), puts a **guard** check in front of the fast code and on its failure performs **deoptimisation**: it returns to slow but general code.

```mermaid
flowchart LR
  I["interpretation<br/>+ counters"] -->|hot code| C["compilation<br/>with a guess about types"]
  C --> F["fast code<br/>+ guard"]
  F -->|guard failed| D["deoptimisation"]
  D --> I
```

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

## Preparation for the scenario

CPython 3.13 is needed (names of specialised instructions and warm-up thresholds change between versions); the example runs with `python app.py` and needs no libraries.

## A scenario: warm-up and instruction specialisation in CPython

The CPython 3.13 interpreter is not a JIT but uses its main idea: it watches execution and adapts the code to observed types (an adaptive interpreter, quickening). The function `add(a, b)` contains one `BINARY_OP` instruction. The script uses `dis` (the parameter `adaptive=True`) to show what it turns into after warm-up: first a generic one, then one specialised for integers, then for strings.

`app.py`:

```python
import dis

def add(a, b):
    return a + b

def opnames(fn, adaptive):
    return [i.opname for i in dis.get_instructions(fn, adaptive=adaptive) if i.opname.startswith("BINARY_OP")]

print("cold, generic:  ", opnames(add, adaptive=True))

# Warm-up: the interpreter counts executions and specialises the instruction for the types it saw
for i in range(2000):
    add(i, i)
print("after int calls:", opnames(add, adaptive=True))

# The same code with other types: the specialised instruction no longer fits, it falls back and re-specialises
for i in range(2000):
    add("a", "b")
print("after str calls:", opnames(add, adaptive=True))

# adaptive=False shows the instruction as the compiler originally emitted it
print("as compiled:     ", opnames(add, adaptive=False))
```

```text
cold, generic:   ['BINARY_OP']
after int calls: ['BINARY_OP_ADD_INT']
after str calls: ['BINARY_OP_ADD_UNICODE']
as compiled:      ['BINARY_OP']
```

### Walkthrough

- A cold function contains the generic `BINARY_OP` instruction: it works for any types and so each time it works out what exactly to add.
- After 2000 calls with integers the instruction turned into `BINARY_OP_ADD_INT`: the interpreter noticed that the operands are always integers and substituted a fast path. A guard stands in front of the fast path (“are both operands `int`?”). While it passes, the expensive generic search for an implementation is not needed.
- When the same code began receiving strings, the specialisation did not fit (the guard failed), the miss counter grew and the instruction was rebuilt as `BINARY_OP_ADD_UNICODE`. Such a return to generic code and re-specialisation is called deoptimisation. This is the basis of JIT compilers: a guess about types speeds up the code, while the guard and the fallback guarantee correctness.
- `adaptive=False` shows the original instruction as the compiler emitted it: the bytecode did not change logically, only the internal implementation of the step changed.

> ⚠️ Verify: the statement about the experimental JIT in CPython (off by default, enabled at build time) is given from the CPython documentation and was not checked by running.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a long-lived server, hot loops | a JIT (JVM, .NET, V8) | a pure interpreter |
| short scripts, command-line utilities | an interpreter or AOT | a JIT: warm-up does not pay off |
| fast startup matters (cloud functions) | AOT (Native AOT, GraalVM Native Image) | a JIT with long warm-up |
| code with dynamic types | a JIT with type specialisation | AOT without knowledge of types |
| deterministic latency | AOT or a JIT with prior warm-up | a cold JIT on the critical path |
| limited memory, embedded systems | AOT, an interpreter | a JIT: stores code, profiles, the compiler |

Comparison with analogues: A JIT exists in the JVM (HotSpot), .NET (RyuJIT), JavaScript (V8), PyPy; [Go](../../../golang/overview.en.md) and [Rust](../../../rust/overview.en.md) are compiled ahead of time, and [Python](../../../python/overview.en.md) (CPython) is an adaptive interpreter with an experimental JIT. Compared: startup (an interpreter and AOT are faster), peak speed (JIT and AOT are high, a JIT is sometimes higher thanks to knowledge of types), memory (a JIT spends it on code and profiles), predictability (AOT is steadier, a JIT has warm-up and deoptimisations). Compilers are covered in the [compilers track](../../overview.en.md), and the price of type hypotheses relates to [branch prediction](../../../computer-architecture/modules/06-pipelining/overview.en.md) in the processor: both techniques bet on “usually it is so”.

## Try it yourself

1. Call `add(1.5, 2.5)` 2000 times on a new function. What instruction results?
2. Call a new function `add(i, i)` once and look at the instruction. Then twice. What happens?
3. Call `add(1, 2.5)` 2000 times on a new function. Does the instruction specialise?

<details>
<summary>Answers</summary>

1. `BINARY_OP_ADD_FLOAT`: specialisation for floating-point numbers. For each frequent combination of types the interpreter has its own fast instruction.
2. After one call the instruction stays generic `BINARY_OP`, after two it becomes `BINARY_OP_ADD_INT`: in CPython 3.13 the warm-up is very short. The threshold depends on the version; JIT compilers in the JVM and .NET warm up over thousands of calls.
3. The instruction stays generic `BINARY_OP`: for the pair `int + float` there is no specialisation in 3.13 and the interpreter runs the generic path. A mix of types with no fast version is not sped up until a JIT adds a specialisation.

</details>

## Summary

- A JIT compiles code while running and pays for compilation only where it pays off: on hot functions and loops.
- At first the code is interpreted and counters are kept; after the threshold and warm-up the hot places run fast.
- Knowledge of types and frequencies at run time allows guesses and guard checks in front of fast code.
- If a guess fails, deoptimisation returns to general code; correctness is preserved.
- A JIT wins on long-lived programs, while for short ones and fast startup an interpreter or AOT is better.

**Next:** this completes the compilers track; the next step is to apply the ideas in practice: [Python](../../../python/overview.en.md) and [Rust](../../../rust/overview.en.md) provide ready interpreters and compilers to study, and [computer architecture](../../../computer-architecture/overview.en.md) explains what the final code runs on.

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
