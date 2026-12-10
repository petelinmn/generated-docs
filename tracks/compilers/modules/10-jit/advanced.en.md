---
title: "JIT Compilation: Advanced"
lang: en
track: compilers
kind: module
doc: advanced
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT Compilation: Advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The code continues the [basics](basics.en.md): it needs `evaluate`, `compile_expr` and `poly` from there. The last example requires `llvmlite` (`pip install llvmlite`), as in the [code generation module](../08-code-generation/expert.en.md#setup).

## The profile

While a function runs in a slow tier, the runtime collects a **profile**:

- how many times the function was called and how many times each loop iterated;
- which types reached each operation: was `a + b` always `int`?
- which way branches went: is this `if` almost always true?
- which classes appeared at each method call site.

The optimizing tier uses the profile to generate code **for the actual behavior** rather than for every theoretically possible case. This is the main advantage of a JIT over AOT. AOT compilers have a counterpart, **profile-guided optimization** (PGO), but there the profile is collected in advance on a training run. In .NET 8+ dynamic PGO is on by default: the profile is collected by instrumented tier-0 code inside the running program itself.

## Speculation and deoptimization

In a dynamic language, `x * x` may mean multiplying integers or floats, repeating a string, or calling a user class's `__mul__`. Code for the general case is slow. If the profile says "always `int`", the JIT generates code only for `int` and puts a **guard** in front of it. If the guard fails, **deoptimization** (a bailout) happens: a transfer back to the general code.

```python
class SpeculativeFunction:
    """Profile argument types; when all were int, compile an int-only version guarded by a type check."""
    def __init__(self, node, params, threshold=3):
        self.node, self.params, self.threshold = node, params, threshold
        self.seen, self.fast, self.deopts, self.log = set(), None, 0, []

    def __call__(self, *args):
        if self.fast:
            if all(type(a) is int for a in args):     # guard: the speculation still holds
                self.log.append("fast")
                return self.fast(*args)
            self.log.append("deopt")                  # guard failed: back to the generic tier
            self.fast, self.deopts = None, self.deopts + 1
        self.seen |= {type(a).__name__ for a in args}
        if len(self.log) + 1 >= self.threshold and self.seen == {"int"}:
            self.fast, _ = compile_expr(self.node, self.params)
        self.log.append("generic")
        return evaluate(self.node, dict(zip(self.params, args)))


f = SpeculativeFunction(poly, ["x"])
for x in [1, 2, 3, 4, 2.5, 5, 6]:
    f(x)
print(f.log)
print("types seen:", sorted(f.seen), "deopts:", f.deopts)
```

```text
['generic', 'generic', 'generic', 'fast', 'deopt', 'generic', 'generic', 'generic']
types seen: ['float', 'int'] deopts: 1
```

- The first three calls go through the general code and collect the profile. On the third, the "only `int`" profile convinces the JIT to compile the fast version.
- The fourth call passes the guard and runs fast.
- `2.5` fails the guard: deoptimization, and the call runs in the general code. The fast version is thrown away.
- The profile now contains `float`, and there is no second speculation. Real JITs also remember failed speculations; otherwise the program would get stuck in a "compile, deoptimize" loop (see [exercise 3](exercises.en.md)).

In our model deoptimization is simple because it happens at a call boundary. In a real JIT a guard can fail **in the middle** of an optimized function, where variables live in registers and some calls have been inlined. Then the runtime uses saved metadata to rebuild the interpreter frames: variable values, the position in the bytecode, the inlined calls. That is why an optimizing JIT keeps **deoptimization maps** next to the machine code, similar to the [garbage collector's stack maps](../09-runtime-and-gc/expert.en.md#roots-safepoints-and-stack-maps).

## Inline caches

A call `shape.area()` in a dynamic language needs a lookup: in the object's class, in its parents, along the MRO. An **inline cache** (IC) remembers the result of the lookup **at the call site itself**: "for class `Circle` the method lives here". On the next call it is enough to compare the object's class with the remembered one.

```python
class InlineCache:
    """A call-site cache for attribute lookup: class -> where the attribute is found."""
    LIMIT = 4                                         # beyond this the site goes megamorphic

    def __init__(self, attribute):
        self.attribute, self.entries, self.megamorphic = attribute, {}, False

    def lookup(self, obj):
        cls = type(obj)
        if not self.megamorphic:
            owner = self.entries.get(cls)
            if owner is not None:
                return getattr(owner, self.attribute)  # hit: no MRO walk
            if len(self.entries) < self.LIMIT:
                self.entries[cls] = next(c for c in cls.__mro__ if self.attribute in c.__dict__)
            else:
                self.megamorphic, self.entries = True, {}
        return getattr(cls, self.attribute)            # slow path: full lookup

    def state(self):
        if self.megamorphic:
            return "megamorphic"
        return {0: "uninitialized", 1: "monomorphic"}.get(len(self.entries), "polymorphic")


class Shape:
    def area(self):
        return 0


shapes = [type(f"Shape{i}", (Shape,), {}) for i in range(6)]
site = InlineCache("area")
for count, cls in enumerate(shapes, start=1):
    site.lookup(cls())
    print(count, "classes seen ->", site.state())
```

```text
1 classes seen -> monomorphic
2 classes seen -> polymorphic
3 classes seen -> polymorphic
4 classes seen -> polymorphic
5 classes seen -> megamorphic
6 classes seen -> megamorphic
```

| State | Classes at the call site | What the JIT does |
|---|---|---|
| Monomorphic | 1 | one class check; the method can be **inlined** |
| Polymorphic | 2–4 | a short chain of checks |
| Megamorphic | many | a general slow lookup, no inlining |

Inline caches were invented for Smalltalk-80 (Deutsch and Schiffman, 1984), and polymorphic ones for the Self language (Hölzle et al., 1991). A monomorphic call site is a JIT's best friend: knowing the single receiver, the compiler inlines the method and optimizes it together with the caller. Hence the practical advice for hot code in JavaScript, C# or Java: do not mix objects of many different classes or "shapes" at one call site.

## On-stack replacement

A call counter does not help if a function is called **once** but contains a long loop: a `main` with a billion-iteration loop would be interpreted to the end. **On-stack replacement** (OSR) solves this: a counter also sits on the loop's back edge. When the loop gets hot, the JIT compiles the function with a special entry point in the middle of the loop, moves the current variable values from the interpreter frame into the compiled frame, and continues execution there. Deoptimization is the reverse transition, so OSR and deoptimization share the machinery for translating state between frames. In .NET, OSR arrived in .NET 7. Before that, methods with loops were by default compiled straight into the optimizing tier, skipping Tier 0.

## Real machine code

Our JIT compiles into CPython bytecode. A real JIT writes machine instructions into memory, marks it executable, and transfers control there. You can do this from Python with MCJIT from [llvmlite](../08-code-generation/expert.en.md#llvm-from-python):

```python
import ctypes
import llvmlite.binding as llvm

llvm.initialize_native_target()
llvm.initialize_native_asmprinter()

SUM_SQUARES = r"""
define i64 @sum_squares(i64 %n) {
entry:
  br label %loop
loop:
  %i = phi i64 [ 0, %entry ], [ %i.next, %body ]
  %s = phi i64 [ 0, %entry ], [ %s.next, %body ]
  %cond = icmp slt i64 %i, %n
  br i1 %cond, label %body, label %done
body:
  %sq = mul i64 %i, %i
  %s.next = add i64 %s, %sq
  %i.next = add i64 %i, 1
  br label %loop
done:
  ret i64 %s
}
"""

machine = llvm.Target.from_default_triple().create_target_machine()
module = llvm.parse_assembly(SUM_SQUARES)
module.verify()
engine = llvm.create_mcjit_compiler(module, machine)
engine.finalize_object()                              # machine code now sits in executable memory
address = engine.get_function_address("sum_squares")
sum_squares = ctypes.CFUNCTYPE(ctypes.c_int64, ctypes.c_int64)(address)
print(sum_squares(10), sum_squares(1_000_000))
print(sum(i * i for i in range(1_000_000)))
```

```text
285 333332833333500000
333332833333500000
```

- `finalize_object` generates machine code for the processor the program is running on (`from_default_triple`) and places it in executable memory.
- `get_function_address` returns the address of the first instruction, and `ctypes` turns it into a callable Python function.
- The result matches the computation in Python. Numba works like this: the `@njit` decorator translates a function's bytecode into LLVM IR and compiles it through llvmlite.

## Best practices

- Keep hot call sites monomorphic: one type of object in one loop.
- In JavaScript, do not change the "shape" of objects after creation: adding fields on the fly breaks inline caches.
- Warm a service up before it takes traffic, or use AOT precompilation (ReadyToRun in .NET, CDS and the AOT cache in the JVM).
- Look at JIT logs when performance is odd: `--trace-deopt` in Node.js, `-XX:+PrintCompilation` in the JVM, `DOTNET_JitStdOutFile` and `DOTNET_JitDisasm` in .NET.

## Common mistakes

- ❌ Treating deoptimization as an error → ✅ it is a normal mechanism. Only frequent repeated deoptimizations are bad.
- ❌ Mixing types in a hot loop "because the language allows it" → ✅ every new type makes specialization worse.
- ❌ Expecting a single long loop in `main` to speed up thanks to the call counter → ✅ that needs OSR.
- ❌ Thinking JIT code lives forever → ✅ it is discarded on deoptimization, on assembly and class unloading, and sometimes when code memory runs out.

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [expert theory](expert.en.md)
- [Code generation: LLVM from Python](../08-code-generation/expert.en.md#llvm-from-python)
- [Runtime and garbage collection](../09-runtime-and-gc/overview.en.md) — stack maps and safepoints
- [JavaScript: performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md) — V8 hidden classes and deoptimizations

## Sources

- [Hölzle, Chambers, Ungar. Optimizing dynamically-typed object-oriented languages with polymorphic inline caches (ECOOP 1991)](https://doi.org/10.1007/BFb0057013)
- [Microsoft: What's new in .NET 8 runtime — Dynamic PGO](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8/runtime)
- [dotnet/runtime: On-Stack Replacement design](https://github.com/dotnet/runtime/blob/main/docs/design/features/OnStackReplacement.md)
- [llvmlite: Execution engine](https://llvmlite.readthedocs.io/en/latest/user-guide/binding/execution-engine.html)
- [Numba: A ~5 minute guide](https://numba.readthedocs.io/en/stable/user/5minguide.html)
