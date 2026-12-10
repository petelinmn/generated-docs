---
title: "Code Generation: Advanced"
lang: en
track: compilers
kind: module
doc: advanced
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Code Generation: Advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The code below continues the [basics](basics.en.md): it needs `lower`, `run`, `show`, `MNEMONIC`, `IMMEDIATE`, `COMMUTATIVE` and the `loop` program (sum of squares) from there. Run the blocks of the basics, then the blocks of this page in order.

## Liveness analysis

A value can stay in a register while it is **live**: some execution path will still read it. Once a value is dead, its register is free. Liveness is computed by a **backward** data-flow analysis over the control-flow graph. For every instruction:

- `live_in = use ∪ (live_out − def)`: live before the instruction is what it reads plus what is live after it, unless it overwrote it;
- `live_out = ∪ live_in(successor)`: live after the instruction is whatever is live at the start of any next step.

A loop carries liveness from the end of its body back to its start, so the equations are solved by **iterating to a fixed point**.

```python
def uses_defs(ins):
    kind = ins[0]
    names = lambda *xs: {x for x in xs if isinstance(x, str)}
    if kind == "op":
        return names(ins[3], ins[4]), {ins[1]}
    if kind == "copy":
        return names(ins[2]), {ins[1]}
    if kind in ("print", "branch"):
        return names(ins[1]), set()
    return set(), set()


def successors(ir):
    labels = {ins[1]: i for i, ins in enumerate(ir) if ins[0] == "label"}
    result = []
    for i, ins in enumerate(ir):
        if ins[0] == "jump":
            result.append([labels[ins[1]]])
        elif ins[0] == "branch":
            result.append([labels[ins[2]], labels[ins[3]]])
        else:
            result.append([i + 1] if i + 1 < len(ir) else [])
    return result


def liveness(ir):
    """live_in[i]: names whose current value may still be read at or after instruction i."""
    succ = successors(ir)
    live_in = [set() for _ in ir]
    changed = True
    while changed:                                    # iterate to a fixed point: loops feed back
        changed = False
        for i in reversed(range(len(ir))):
            use, define = uses_defs(ir[i])
            live_out = set().union(*(live_in[s] for s in succ[i]))
            new = use | (live_out - define)
            if new != live_in[i]:
                live_in[i], changed = new, True
    return live_in


ir = lower(loop)
live = liveness(ir)
for i, ins in enumerate(ir):
    print(f"{i:2} {str(ins):38} live-in: {sorted(live[i])}")
```

```text
 0 ('copy', 's', 0)                       live-in: ['n']
 1 ('copy', 'i', 0)                       live-in: ['n', 's']
 2 ('label', 'loop0')                     live-in: ['i', 'n', 's']
 3 ('op', 't0', '<', 'i', 'n')            live-in: ['i', 'n', 's']
 4 ('branch', 't0', 'body1', 'end2')      live-in: ['i', 'n', 's', 't0']
 5 ('label', 'body1')                     live-in: ['i', 'n', 's']
 6 ('op', 't1', '*', 'i', 'i')            live-in: ['i', 'n', 's']
 7 ('op', 's', '+', 's', 't1')            live-in: ['i', 'n', 's', 't1']
 8 ('op', 'i', '+', 'i', 1)               live-in: ['i', 'n', 's']
 9 ('jump', 'loop0')                      live-in: ['i', 'n', 's']
10 ('label', 'end2')                      live-in: ['s']
11 ('print', 's')                         live-in: ['s']
```

`n` is live from the very start: it is the program's input. After leaving the loop (line 10) only `s` is live: it will still be printed. The largest number of values live at once is 4 (lines 4 and 7). That is a lower bound: with fewer registers, spilling is unavoidable.

## Live intervals

For fast allocation, liveness is simplified to a **live interval**: from the first to the last position where a name is defined or live. An interval is coarser than exact liveness: holes inside it, where the value is actually dead, are ignored.

```python
def intervals(ir, live):
    """A name occupies [first, last] position where it is defined or live."""
    span = {}
    for i, ins in enumerate(ir):
        for name in live[i] | uses_defs(ins)[1]:
            first, last = span.get(name, (i, i))
            span[name] = (min(first, i), max(last, i))
    return span


spans = intervals(ir, live)
for name, (a, b) in sorted(spans.items(), key=lambda kv: kv[1]):
    print(f"{name:3} [{a:2}, {b:2}] " + " " * a + "#" * (b - a + 1))
```

```text
n   [ 0,  9] ##########
s   [ 0, 11] ############
i   [ 1,  9]  #########
t0  [ 3,  4]    ##
t1  [ 6,  7]       ##
```

The intervals of `t0` and `t1` do not overlap, so one register is enough for both.

## Linear scan

**Linear scan** (Poletto and Sarkar, 1999) walks the intervals in order of their start:

1. it frees the registers of intervals that ended before the current one starts;
2. if a free register exists, it hands it out;
3. if not, it **spills** to memory the interval that ends last. That may be the current interval itself.

The algorithm takes a single pass, roughly `O(n log n)`. That is why JIT compilers use it: they care about the speed of compilation itself (C1 in HotSpot, RyuJIT in .NET).

```python
def linear_scan(spans, k):
    """Poletto-Sarkar linear scan: name -> register, or 'mem' for a spilled name."""
    where, active = {}, []
    free = [f"r{i}" for i in range(k)]
    for name, (start, end) in sorted(spans.items(), key=lambda kv: kv[1]):
        for other in sorted(active, key=lambda n: spans[n][1]):
            if spans[other][1] >= start:
                break
            active.remove(other)                      # its interval is over: free the register
            free.append(where[other])
        free.sort()
        if free:
            where[name] = free.pop(0)
            active.append(name)
            continue
        victim = max(active, key=lambda n: spans[n][1])
        if spans[victim][1] > end:                    # spill whoever lives longest
            where[name], where[victim] = where[victim], "mem"
            active.remove(victim)
            active.append(name)
        else:
            where[name] = "mem"
    return where


for k in (4, 2):
    print(k, linear_scan(spans, k))
```

```text
4 {'n': 'r0', 's': 'r1', 'i': 'r2', 't0': 'r3', 't1': 'r3'}
2 {'n': 'mem', 's': 'mem', 'i': 'r1', 't0': 'r0', 't1': 'r0'}
```

With four registers everything fits, and `t0` and `t1` share `r3`. With two registers `s` and `n` are spilled: their intervals are the longest, so keeping their values in memory is the cheapest choice.

## Code with registers

Now the generator takes an operand straight from its register. Spilled names are read and written through two reserved scratch registers `s0` and `s1`. A copy between identical registers can be skipped.

```python
def select_allocated(ir, where, inputs=()):
    """Names in registers are used directly; spilled names go through scratch registers s0/s1."""
    asm = [("ld", where[name], name) for name in inputs if where.get(name, "mem") != "mem"]

    def read(operand, scratch):
        if isinstance(operand, int):
            asm.append(("li", scratch, operand))
            return scratch
        if where[operand] == "mem":
            asm.append(("ld", scratch, operand))
            return scratch
        return where[operand]

    def write(name):
        return "s0" if where[name] == "mem" else where[name]

    def flush(name):
        if where[name] == "mem":
            asm.append(("st", "s0", name))

    for ins in ir:
        kind = ins[0]
        if kind == "op":
            _, dst, op, a, b = ins
            if isinstance(a, int) and not isinstance(b, int) and op in COMMUTATIVE:
                a, b = b, a
            ra = read(a, "s0")
            if isinstance(b, int) and op in IMMEDIATE:
                asm.append((IMMEDIATE[op], write(dst), ra, b))
            else:
                asm.append((MNEMONIC[op], write(dst), ra, read(b, "s1")))
            flush(dst)
        elif kind == "copy":
            if isinstance(ins[2], int):
                asm.append(("li", write(ins[1]), ins[2]))
            elif read(ins[2], "s0") != write(ins[1]):
                asm.append(("mov", write(ins[1]), read(ins[2], "s0")))
            flush(ins[1])
        elif kind == "print":
            asm.append(("out", read(ins[1], "s0")))
        elif kind == "branch":
            asm += [("bnez", read(ins[1], "s0"), ins[2]), ("j", ins[3])]
        elif kind == "jump":
            asm.append(("j", ins[1]))
        else:
            asm.append(ins)
    return asm


for k in (4, 2):
    where = linear_scan(spans, k)
    asm = select_allocated(ir, where, inputs=("n",))
    out, cost = run(asm, {"n": 10})
    print(f"k={k} output={out} {cost}")
print(show(select_allocated(ir, linear_scan(spans, 4), inputs=("n",))))
```

```text
k=4 output=[285] {'instructions': 67, 'memory': 1}
k=2 output=[285] {'instructions': 99, 'memory': 33}
    ld    r0, [n]
    li    r1, 0
    li    r2, 0
loop0:
    slt   r3, r2, r0
    bnez  r3, body1
    j     end2
body1:
    mul   r3, r2, r2
    add   r1, r1, r3
    addi  r2, r2, 1
    j     loop0
end2:
    out   r1
```

| Variant | Instructions | Memory accesses |
|---|---|---|
| everything in memory ([basics](basics.en.md)) | 193 | 127 |
| linear scan, 2 registers | 99 | 33 |
| linear scan, 4 registers | 67 | 1 |

With four registers one memory access is left: loading the input `n`. The loop body became four instructions, much like what a human would write.

## Graph coloring

The classic approach (Chaitin, 1981) builds an **interference graph**: vertices are names, and an edge means "live at the same time, so they cannot share a register". Allocating `k` registers is coloring the graph with `k` colors so that adjacent vertices get different colors. In general the problem is NP-complete, so Chaitin's heuristic is used:

1. **simplify**: a vertex with fewer than `k` neighbors can always be colored. It is removed and pushed onto a stack;
2. if no such vertex exists, a spill is needed: one vertex is chosen by cost and sent to memory;
3. **select**: vertices are popped from the stack, and each gets a color not used by its neighbors.

```python
def interference(ir, live):
    """Two names interfere if one is defined while the other is live after that point."""
    succ = successors(ir)
    graph = {}
    for i, ins in enumerate(ir):
        for name in uses_defs(ins)[0] | uses_defs(ins)[1]:
            graph.setdefault(name, set())
        live_out = set().union(*(live[s] for s in succ[i]))
        for d in uses_defs(ins)[1]:
            for other in live_out - {d}:
                graph[d].add(other)
                graph.setdefault(other, set()).add(d)
    return graph


def color(graph, k):
    """Chaitin-style: remove nodes with < k neighbours, then colour in reverse order."""
    graph = {n: set(e) for n, e in graph.items()}
    stack, work = [], dict(graph)
    while work:
        easy = [n for n in sorted(work) if len(work[n] & work.keys()) < k]
        if not easy:
            return None                                # would need a spill
        stack.append(easy[0])
        del work[easy[0]]
    colors = {}
    for node in reversed(stack):
        taken = {colors[n] for n in graph[node] if n in colors}
        colors[node] = min(c for c in range(k) if c not in taken)
    return colors


graph = interference(ir, live)
for name in sorted(graph):
    print(f"{name}: {sorted(graph[name])}")
print("k=4", color(graph, 4))
print("k=3", color(graph, 3))
```

```text
i: ['n', 's', 't0', 't1']
n: ['i', 's', 't0', 't1']
s: ['i', 'n', 't0', 't1']
t0: ['i', 'n', 's']
t1: ['i', 'n', 's']
k=4 {'t1': 0, 's': 1, 'n': 2, 'i': 3, 't0': 0}
k=3 None
```

`t0` and `t1` have no edge between them and got the same color, just as with linear scan. With three colors, simplification gets stuck: every vertex has at least three neighbors. A spill is needed, and `color` honestly returns `None`.

Coloring sees exact liveness, not coarse intervals. It can also **coalesce** names connected by a copy `x = y`, so the copy disappears. The code is better as a result, but building the graph costs more. That is why optimizing ahead-of-time compilers usually use coloring or its successors (LLVM's greedy allocator, PBQP), while JIT compilers use linear scan.

## Calling conventions and the stack frame

Functions are compiled separately, so the caller and the callee have to agree on registers in advance. This agreement is the platform ABI's **calling convention**:

- which registers carry the first arguments and where the result goes;
- **caller-saved** (volatile) registers: the callee may clobber them, so the caller saves them itself if a value is needed after the call;
- **callee-saved** (non-volatile) registers: a function that uses them must save the old values in its prologue and restore them in its epilogue;
- stack alignment and who cleans up the stack.

For the allocator this is one more constraint. A value that is live across a call is better placed in a callee-saved register: then it does not have to be saved around every call. The concrete x86-64 registers for Linux and Windows are listed in [expert theory](expert.en.md#reference-x86-64-calling-conventions).

Local variables, spilled values and saved registers live in the function's **stack frame**. The **prologue** allocates the frame, and the **epilogue** releases it. The generator knows the frame size only after register allocation, so the prologue and epilogue are inserted last.

## Best practices

- Allocate registers in hot loops first: a spill inside a loop costs more than one outside.
- Compare the number of simultaneously live values with the number of registers: if the former is larger, a spill is inevitable.
- Do not emit `mov r, r`: coalescing copies removes instructions for free.
- For a JIT choose a fast allocator (linear scan), for AOT a high-quality one (coloring, greedy).
- Check the result in the disassembly, not the source: the optimizer may have done something other than you expected.

## Common mistakes

- ❌ Computing liveness in a forward pass only → ✅ the analysis is backward, and loops need repetition until a fixed point.
- ❌ Giving a register to a variable for the whole function → ✅ a register is busy only during the value's lifetime and can then go to someone else.
- ❌ Spilling the shortest interval → ✅ spill the one that occupies a register longest, or the cheapest by spill cost.
- ❌ Forgetting caller-saved registers around a call → ✅ a value live across a call is saved or kept in a callee-saved register.
- ❌ Reserving scratch registers without accounting for them in `k` → ✅ registers for reloading spilled values are subtracted from those available.

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [expert theory](expert.en.md)
- [Intermediate representation: data-flow analysis](../07-intermediate-representation/advanced.en.md)
- [Theory of computation: graphs](../../../theory-of-computation/modules/04-graph-theory/overview.en.md) — graph coloring
- [Computer architecture: assembly and function calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [Poletto, Sarkar. Linear Scan Register Allocation (ACM TOPLAS, 1999)](https://dl.acm.org/doi/10.1145/330249.330250)
- [Chaitin. Register allocation and spilling via graph coloring (1982)](https://dl.acm.org/doi/10.1145/872726.806984)
- [LLVM: Register Allocation (The LLVM Target-Independent Code Generator)](https://llvm.org/docs/CodeGenerator.html#register-allocator)
- [Wikipedia: Register allocation](https://en.wikipedia.org/wiki/Register_allocation)
