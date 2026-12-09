---
title: "Intermediate Representation and Optimizations"
lang: en
track: compilers
kind: module
doc: overview
slug: 07-intermediate-representation
part: 2
levels: [1, 2, 3, 4]
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Intermediate Representation and Optimizations

🌐 [Русский](overview.ru.md) · **English**

## In brief

An **intermediate representation** (IR) is a form of a program between the source text and the target code. An AST reflects the structure of the source language well, but it is inconvenient for optimizations and tied to the syntax of that language. An IR is simpler and more uniform: usually it is **three-address code** — a linear list of instructions like `t1 = a + b`, each with at most one operation. On top of it we build **basic blocks** (straight-line stretches of code) and a **control-flow graph** (CFG), and for analyzing values we use **SSA** — a form where each variable is assigned exactly once. One IR lets you plug in many languages at the front and many processors at the back: this is how LLVM and .NET are built.

## Key ideas

- An IR separates "what the program does" from "how it is written in the source language" and from "how it will run on a processor".
- **Three-address code**: each instruction has a destination and at most two operands; complex expressions are broken into temporaries.
- A **basic block** is a straight-line stretch: entered only at the start, left only at the end.
- A **CFG**: the nodes are basic blocks, the edges are possible transfers of control between them.
- **SSA** (static single assignment): every name is defined once; at the merge points of branches a **phi** function is inserted.
- Optimizations work on the IR: constant folding and propagation, common subexpression elimination, dead code elimination.
- An optimization must preserve observable behavior: side effects and evaluation order.

## Minimal example

The expression `(a + b) * (a - 1)` turns into three instructions, one operation each:

```python
def lower(node, code):
    """Expression tree -> three-address code: one operator per instruction, results go to temporaries."""
    if node[0] in ("num", "var"):
        return node[1]
    left, right = lower(node[1], code), lower(node[2], code)
    temp = f"t{len(code)}"
    code.append(f"{temp} = {left} {node[0]} {right}")
    return temp


code = []
result = lower(("*", ("+", ("var", "a"), ("var", "b")), ("-", ("var", "a"), ("num", 1))), code)
print("\n".join(code))
print("result in", result)
```

```text
t0 = a + b
t1 = a - 1
t2 = t0 * t1
result in t2
```

Operands come from variables, constants or the temporaries `t0`, `t1`. Such code is easier to optimize and translate than a tree. The full lowering of `if` and `while` statements to IR with labels and jumps, basic blocks and the CFG are covered in the [basics](basics.en.md).

## When to use and when not to

- ✅ When you need optimizations independent of the source language and the target platform.
- ✅ When several languages or targets are supported: a shared IR saves work.
- ❌ For a simple interpreter an [AST](../03-parsing/overview.en.md) or [bytecode](../06-bytecode-and-vm/overview.en.md) is enough.
- ❌ For small DSLs a separate IR can be excessive.

## Levels of the material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | three-address code, lowering `if` and `while`, basic blocks, the CFG |
| [2. Advanced theory](advanced.en.md) | SSA and phi functions, local optimizations |
| [3. Expert theory](expert.en.md) | reference of IRs and passes, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 07-intermediate-representation level 5` |
| 6. Tests | not generated yet — `/learn compilers 07-intermediate-representation level 6` |

## Related materials

- Prerequisites: [semantic analysis and types](../05-semantic-analysis-and-types/overview.en.md), [bytecode and a VM](../06-bytecode-and-vm/overview.en.md)
- Next: [code generation](../08-code-generation/overview.en.md), [JIT](../10-jit/overview.en.md)
- In other tracks: [theory of computation: control-flow graphs and automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)
