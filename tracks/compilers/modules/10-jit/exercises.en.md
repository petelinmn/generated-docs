---
title: "JIT Compilation: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT Compilation: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

The solutions build on code from the [basics](basics.en.md) and [advanced theory](advanced.en.md): `evaluate`, `OPS`, `poly`, `compile_expr`, `TieredFunction`, `SpeculativeFunction`, `InlineCache`, `shapes`.

## Exercise 1 🟢. Constant folding at compile time

A JIT sees the whole expression, so it can compute constant parts in advance. Write `fold(node)`: subtrees without variables are replaced with numbers. Compile `6*7 + x*(1+1)` with `compile_expr(fold(...))` and show the generated code.

<details>
<summary>Hint</summary>

Bottom-up recursion: fold the children first, then check that both became `("num", ...)`.

</details>

<details>
<summary>Solution</summary>

```python
def fold(node):
    """Constant folding at JIT time: subtrees without variables become numbers."""
    if node[0] in ("num", "var"):
        return node
    left, right = fold(node[1]), fold(node[2])
    if left[0] == "num" and right[0] == "num":
        return ("num", OPS[node[0]](left[1], right[1]))
    return (node[0], left, right)


expr = ("+", ("*", ("num", 6), ("num", 7)), ("*", ("var", "x"), ("+", ("num", 1), ("num", 1))))
fn, source = compile_expr(fold(expr), ["x"])
print(source, end="")
print(fn(10))
```

```text
def jitted(x):
    return (42 + (x * 2))
62
```

This is the same [constant folding](../07-intermediate-representation/advanced.en.md) an AOT compiler does. But a JIT can also fold values known only at run time: configuration, or `static readonly` fields in .NET once the class is initialized.

</details>

## Exercise 2 🟢. The price of the threshold

Call a `TieredFunction` 20 times with thresholds 1, 3 and 10. How many calls run in the interpreter, and how many in compiled code?

<details>
<summary>Solution</summary>

```python
for threshold in (1, 3, 10):
    f = TieredFunction(poly, ["x"], threshold=threshold)
    tiers = [f(x)[0] for x in range(20)]
    print(f"threshold={threshold:2}: interpreted {tiers.count('interpreted'):2}, compiled {tiers.count('compiled'):2}")
```

```text
threshold= 1: interpreted  1, compiled 19
threshold= 3: interpreted  3, compiled 17
threshold=10: interpreted 10, compiled 10
```

A low threshold switches to fast code sooner but also compiles code that would be called only a couple of times. A high one saves compilation but keeps hot code slow for longer. Real runtimes tune thresholds by measurement and make them configurable.

</details>

## Exercise 3 🟡. A deoptimization loop

Write `EagerSpeculation`: like `SpeculativeFunction`, but it recompiles the fast version as soon as the last three calls were with `int`, with no memory of past failures. Compare the number of deoptimizations and fast calls on the input `[1, 2, 3, 4, 0.5] * 4`.

<details>
<summary>Hint</summary>

Keep the last three types in a `recent` list and compare it with `["int", "int", "int"]`.

</details>

<details>
<summary>Solution</summary>

```python
class EagerSpeculation(SpeculativeFunction):
    """Re-speculates as soon as the last three calls were int: no memory of past failures."""
    def __init__(self, node, params):
        super().__init__(node, params)
        self.recent = []

    def __call__(self, *args):
        if self.fast:
            if all(type(a) is int for a in args):
                self.log.append("fast")
                return self.fast(*args)
            self.log.append("deopt")
            self.fast, self.deopts = None, self.deopts + 1
        self.recent = (self.recent + [type(args[0]).__name__])[-3:]
        if self.recent == ["int", "int", "int"]:
            self.fast, _ = compile_expr(self.node, self.params)
        self.log.append("generic")
        return evaluate(self.node, dict(zip(self.params, args)))


inputs = [1, 2, 3, 4, 0.5] * 4
for cls in (SpeculativeFunction, EagerSpeculation):
    f = cls(poly, ["x"])
    for x in inputs:
        f(x)
    print(f"{cls.__name__:20} deopts={f.deopts} fast={f.log.count('fast')}")
```

```text
SpeculativeFunction  deopts=1 fast=1
EagerSpeculation     deopts=4 fast=4
```

The "eager" variant compiled the fast version four times and threw it away four times for the sake of four fast calls: compilation cost more than it saved. That is why real JITs count deoptimizations and stop speculating at a site after a few failures.

</details>

## Exercise 4 🟡. The inline cache hit rate

Add hit and miss counters to `InlineCache`. Do 100 lookups of `area` at one call site for objects of 2 classes (alternating), then for 6 classes.

<details>
<summary>Solution</summary>

```python
class CountingCache(InlineCache):
    def __init__(self, attribute):
        super().__init__(attribute)
        self.hits = self.misses = 0

    def lookup(self, obj):
        if not self.megamorphic and type(obj) in self.entries:
            self.hits += 1
        else:
            self.misses += 1
        return super().lookup(obj)


for kinds in (2, 6):
    site = CountingCache("area")
    for i in range(100):
        site.lookup(shapes[i % kinds]())
    print(f"{kinds} classes: {site.state():12} hits={site.hits} misses={site.misses}")
```

```text
2 classes: polymorphic  hits=98 misses=2
6 classes: megamorphic  hits=0 misses=100
```

With two classes, misses happen only on first contact. With six, the call site became megamorphic, and every lookup takes the slow path. That is exactly why generic code that sees dozens of types gains little from a JIT.

</details>

## Exercise 5 🔴. From a tree to machine code

Write `jit_native(node, names)`: it builds LLVM IR for an expression with `llvmlite.ir`, compiles it with MCJIT, and returns a function callable from Python. Check it on `poly` against `evaluate`.

<details>
<summary>Hint</summary>

Walk the tree recursively: `num` → `ir.Constant`, `var` → a function argument, an operation → `builder.add`/`sub`/`mul`. Keep a reference to the engine together with the function, otherwise the garbage collector frees the code memory.

</details>

<details>
<summary>Solution</summary>

```python
import ctypes
import llvmlite.binding as llvm
from llvmlite import ir

llvm.initialize_native_target()
llvm.initialize_native_asmprinter()


def to_llvm(node, builder, params):
    kind = node[0]
    if kind == "num":
        return ir.Constant(ir.IntType(64), node[1])
    if kind == "var":
        return params[node[1]]
    left, right = to_llvm(node[1], builder, params), to_llvm(node[2], builder, params)
    return {"+": builder.add, "-": builder.sub, "*": builder.mul}[kind](left, right)


def jit_native(node, names):
    i64 = ir.IntType(64)
    module = ir.Module(name="jit")
    func = ir.Function(module, ir.FunctionType(i64, [i64] * len(names)), name="f")
    builder = ir.IRBuilder(func.append_basic_block("entry"))
    builder.ret(to_llvm(node, builder, dict(zip(names, func.args))))
    machine = llvm.Target.from_default_triple().create_target_machine()
    engine = llvm.create_mcjit_compiler(llvm.parse_assembly(str(module)), machine)
    engine.finalize_object()
    address = engine.get_function_address("f")
    native = ctypes.CFUNCTYPE(ctypes.c_int64, *[ctypes.c_int64] * len(names))(address)
    native.engine = engine                            # keep the code memory alive with the function
    return native


f = jit_native(poly, ["x"])
print([f(x) for x in range(5)])
print([evaluate(poly, {"x": x}) for x in range(5)])
```

```text
[1, 5, 11, 19, 29]
[1, 5, 11, 19, 29]
```

This is the full path of a JIT compiler in miniature: tree → IR → machine code in memory → a call. The limitation is 64-bit integers: unlike Python, `i64` overflows. A real JIT for Python would add an overflow check and deoptimize to arbitrary-precision arithmetic.

</details>
