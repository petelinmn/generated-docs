---
title: "Code Generation: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Code Generation: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

The solutions build on the code from the [basics](basics.en.md) and [advanced theory](advanced.en.md): run it first.

## Exercise 1 🟢. Multiplication by a power of two

Add a pattern to instruction selection: `x * 2**k` (in either operand order) is emitted as a shift `slli r, r, k`. Test it on `y = 8 * x` with `x = 5`.

<details>
<summary>Hint</summary>

A power of two: `b > 0 and b & (b - 1) == 0`, the exponent is `b.bit_length() - 1`. The simulator already knows `sll`, and therefore `slli`.

</details>

<details>
<summary>Solution</summary>

```python
def select_shifts(ir):
    """select() plus: x * 2**k becomes a shift."""
    asm = []
    for ins in ir:
        if ins[0] == "op" and ins[2] == "*":
            _, dst, _, a, b = ins
            if isinstance(a, int) and not isinstance(b, int):
                a, b = b, a
            if isinstance(b, int) and b > 0 and b & (b - 1) == 0 and not isinstance(a, int):
                asm += [("ld", "r0", a), ("slli", "r0", "r0", b.bit_length() - 1), ("st", "r0", dst)]
                continue
        asm += select([ins])
    return asm


ir1 = lower([("assign", "y", ("*", ("num", 8), ("var", "x"))), ("print", ("var", "y"))])
asm = select_shifts(ir1)
print(show(asm))
print(run(asm, {"x": 5}))
```

```text
    ld    r0, [x]
    slli  r0, r0, 3
    st    r0, [y]
    ld    r0, [y]
    out   r0
([40], {'instructions': 5, 'memory': 3})
```

</details>

## Exercise 2 🟢. How many registers are needed

Write `max_live(ir)`: the largest number of names live at the same time at any point. Compare it with the smallest `k` for which linear scan needs no spills.

<details>
<summary>Hint</summary>

Look at both `live_in[i]` and `live_out[i]`, the union of the successors' `live_in`.

</details>

<details>
<summary>Solution</summary>

```python
def max_live(ir):
    live = liveness(ir)
    succ = successors(ir)
    best = 0
    for i in range(len(ir)):
        live_out = set().union(*(live[s] for s in succ[i]))
        best = max(best, len(live[i]), len(live_out))
    return best


print("max live:", max_live(lower(loop)))
```

```text
max live: 4
```

This matches the result from [advanced theory](advanced.en.md#linear-scan): with `k=4` there are no spills. For linear scan this does not always hold: coarse intervals sometimes need more registers than the maximum of exact liveness.

</details>

## Exercise 3 🟡. Peephole optimization of target code

Write `peephole(asm)`: it removes `ld r, [x]` if the previous instruction is `st r, [x]` with the same register and slot. How many instructions and memory accesses does it save for the sum-of-squares loop after `select`?

<details>
<summary>Hint</summary>

A label between them must prevent the removal: `ld` can also be reached by a jump. The solution gets this for free: `label` is an instruction too, and it becomes the "previous" one.

</details>

<details>
<summary>Solution</summary>

```python
def peephole(asm):
    """Drop `ld r, [x]` right after `st r, [x]`: the register already holds the value."""
    result = []
    for ins in asm:
        if (ins[0] == "ld" and result and result[-1][0] == "st"
                and result[-1][1:] == ins[1:]):
            continue
        result.append(ins)
    return result


ir = lower(loop)
before, after = select(ir), peephole(select(ir))
print(len(before), "->", len(after), run(before, {"n": 10})[1], run(after, {"n": 10})[1])
print(run(after, {"n": 10})[0])
```

```text
28 -> 27 {'instructions': 193, 'memory': 127} {'instructions': 182, 'memory': 116}
[285]
```

One instruction was removed from the code: the pair `st r0, [t0]` / `ld r0, [t0]` before `bnez`. It runs on each of the 11 condition checks, so 11 fewer instructions and 11 fewer memory accesses are executed. Peephole optimization is cheap, but it does not replace register allocation.

</details>

## Exercise 4 🟡. The price of each register

Run linear scan for `k = 1…4` on the sum-of-squares loop. For each `k`, print the result, the counters and the list of spilled names.

<details>
<summary>Solution</summary>

```python
spans = intervals(ir, liveness(ir))
for k in range(1, 5):
    where = linear_scan(spans, k)
    out, cost = run(select_allocated(ir, where, inputs=("n",)), {"n": 10})
    spilled = sorted(n for n, r in where.items() if r == "mem")
    print(f"k={k} {out} {cost} spilled={spilled}")
```

```text
k=1 [285] {'instructions': 151, 'memory': 85} spilled=['i', 'n', 's']
k=2 [285] {'instructions': 99, 'memory': 33} spilled=['n', 's']
k=3 [285] {'instructions': 89, 'memory': 23} spilled=['s']
k=4 [285] {'instructions': 67, 'memory': 1} spilled=[]
```

Each register reduces memory accesses, but not equally: the second register removes 52 accesses, the third only 10. The long intervals `s` and `n` are spilled first. This is the "spill whoever lives longest" algorithm, not "spill the cheapest". A cost model based on uses inside the loop would decide differently: `n` is used once per iteration, and `s` twice: a read and a write.

</details>

## Exercise 5 🔴. Where LLVM picks `cmov`

Write a function `max(a, b)` in LLVM IR using `icmp` and `select`, and get the assembly for Linux and Windows x86-64. Which instruction was chosen for `select`, and how do the listings differ?

<details>
<summary>Hint</summary>

Use `llvm.parse_assembly`, `module.triple` and `emit_assembly` from [expert theory](expert.en.md#llvm-from-python).

</details>

<details>
<summary>Solution</summary>

```python
import llvmlite.binding as llvm

llvm.initialize_all_targets()
llvm.initialize_all_asmprinters()

IR = r"""
define i64 @max(i64 %a, i64 %b) {
  %gt = icmp sgt i64 %a, %b
  %r = select i1 %gt, i64 %a, i64 %b
  ret i64 %r
}
"""
for triple in ("x86_64-pc-linux-gnu", "x86_64-pc-windows-msvc"):
    machine = llvm.Target.from_triple(triple).create_target_machine(opt=2)
    module = llvm.parse_assembly(IR)
    module.triple = triple
    asm = machine.emit_assembly(module)
    print(triple, [l.strip().replace("\t", " ") for l in asm.splitlines() if l.startswith("\t") and not l.startswith("\t.")])
```

```text
x86_64-pc-linux-gnu ['movq %rsi, %rax', 'cmpq %rsi, %rdi', 'cmovgq %rdi, %rax', 'retq']
x86_64-pc-windows-msvc ['movq %rdx, %rax', 'cmpq %rdx, %rcx', 'cmovgq %rcx, %rax', 'retq']
```

`select` became the conditional move `cmovg`: there is no branch, so there is nothing to mispredict. The listings differ only in the argument registers: `rdi`/`rsi` versus `rcx`/`rdx`. A predictable branch is sometimes faster than `cmov`, so LLVM chooses between them with its cost model.

</details>
