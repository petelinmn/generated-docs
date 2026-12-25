---
title: "Intermediate Representation and Optimizations: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 07-intermediate-representation
part: 2
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Intermediate Representation and Optimizations: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [semantic analysis](../05-semantic-analysis-and-types/basics.en.md), [bytecode and a VM](../06-bytecode-and-vm/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 06](../06-bytecode-and-vm/basics.en.md) translated the tree straight into bytecode. Between the tree and the machine it is convenient to put one more form — an intermediate representation on which optimisations and code generation are easier. The prerequisites are semantic analysis and bytecode. By the end of the module the reader can:

- explain why an intermediate representation (IR) is needed;
- lower a tree to three-address code with labels and jumps;
- identify basic blocks and build a control-flow graph;
- apply simple optimisations: constant folding, common subexpressions, dead code elimination.

## The model: a blueprint between idea and detail

An **intermediate representation** (IR) is a form of a program tied neither to the source language nor to the target machine. The analogy is a blueprint: the customer describes a house in words (the source language), builders work with parts (machine code), and the blueprint is a common language understandable to both sides, by which the plan can be checked and improved. One part of the compiler (the **frontend**) translates the source language into IR, another (the **backend**) translates IR into target machine code; for `N` languages and `M` machines `N + M` parts are needed, not `N × M`. A popular form of IR is **three-address code**: each instruction has at most three addresses (`a = b + c`) and complex expressions are broken into temporaries. A **basic block** is a sequence of instructions without jumps in or out except at the start and end; blocks connected by jumps form a **control-flow graph** (CFG).

```mermaid
flowchart LR
  A["Python"] --> IR["IR"]
  B["C"] --> IR
  C["Rust"] --> IR
  IR --> X["x86-64"]
  IR --> Y["ARM"]
  IR --> W["WebAssembly"]
```

## Why an IR

A parse tree is tied to the source language: `for`, `switch`, lambdas and other constructs are nodes of different kinds. Optimizations and code generation need a simple form: a few kinds of instructions and explicit jumps. So the compiler **lowers** the tree to an IR: complex constructs are broken into simple ones.

In this module the input program is written with tuples, so as not to repeat the lexer and parser of the previous modules (the tree from the [parser](../03-parsing/basics.en.md) converts to this form trivially):

- expressions: `("num", n)`, `("var", name)`, `(operation, left, right)`;
- statements: `("assign", name, expression)`, `("print", expression)`, `("if", condition, then, else)`, `("while", condition, body)`.

## Three-address code

In **three-address code** (TAC) an instruction has at most three addresses: a destination and two operands. Nested expressions are broken into temporaries.

| Instruction | Meaning |
|---|---|
| `("op", dst, operation, a, b)` | `dst = a operation b` |
| `("copy", dst, src)` | `dst = src` |
| `("print", a)` | print a value |
| `("label", L)` | a label — a jump target |
| `("jump", L)` | an unconditional jump |
| `("branch", c, L1, L2)` | if `c` is true go to `L1`, otherwise to `L2` |

`if` and `while` disappear: only labels and jumps remain, as in [bytecode](../06-bytecode-and-vm/basics.en.md), but with named targets and no stack.

## Lowering a tree to IR

```python
# Source statements (tuples): ("assign", name, expr) ("print", expr) ("if", cond, then, else) ("while", cond, body)
# Expressions: ("num", n) ("var", name) (operator, left, right)
# IR instructions:
#   ("label", L) ("jump", L) ("branch", cond, L_true, L_false) ("copy", dst, src) ("op", dst, operator, a, b) ("print", a)
class Lowering:
    def __init__(self):
        self.code, self.temps, self.labels = [], 0, 0

    def temp(self):
        self.temps += 1
        return f"t{self.temps - 1}"

    def label(self, hint):
        self.labels += 1
        return f"{hint}{self.labels - 1}"

    def expression(self, node):
        """Returns an operand: an int constant or a variable/temporary name."""
        if node[0] == "num":
            return node[1]
        if node[0] == "var":
            return node[1]
        left, right = self.expression(node[1]), self.expression(node[2])
        target = self.temp()
        self.code.append(("op", target, node[0], left, right))     # one operator per instruction
        return target

    def statements(self, nodes):
        for node in nodes:
            self.statement(node)

    def statement(self, node):
        kind = node[0]
        if kind == "assign":
            value = self.expression(node[2])
            if self.code and self.code[-1][0] == "op" and self.code[-1][1] == value:
                self.code[-1] = ("op", node[1], *self.code[-1][2:])   # compute straight into the variable
                self.temps -= 1                                       # the temporary is no longer needed
            else:
                self.code.append(("copy", node[1], value))
        elif kind == "print":
            self.code.append(("print", self.expression(node[1])))
        elif kind == "if":
            condition = self.expression(node[1])
            then, otherwise, end = self.label("then"), self.label("else"), self.label("end")
            self.code += [("branch", condition, then, otherwise), ("label", then)]
            self.statements(node[2])
            self.code += [("jump", end), ("label", otherwise)]
            self.statements(node[3])
            self.code.append(("label", end))
        elif kind == "while":
            start, body, end = self.label("loop"), self.label("body"), self.label("end")
            self.code.append(("label", start))
            condition = self.expression(node[1])
            self.code += [("branch", condition, body, end), ("label", body)]
            self.statements(node[2])
            self.code += [("jump", start), ("label", end)]

def lower(program):
    lowering = Lowering()
    lowering.statements(program)
    return lowering.code

def fmt(instruction):
    kind = instruction[0]
    if kind == "label":
        return f"{instruction[1]}:"
    if kind == "jump":
        return f"    jump {instruction[1]}"
    if kind == "branch":
        return f"    if {instruction[1]} goto {instruction[2]} else {instruction[3]}"
    if kind == "copy":
        return f"    {instruction[1]} = {instruction[2]}"
    if kind == "op":
        return f"    {instruction[1]} = {instruction[3]} {instruction[2]} {instruction[4]}"
    return f"    print {instruction[1]}"

def listing(code):
    return "\n".join(fmt(instruction) for instruction in code)
```

What matters here:

- `expression` returns an **operand** — a constant, a name or a temporary — and adds `op` instructions along the way.
- In `assign` the result is computed directly into the variable if the last instruction wrote to a temporary: no extra `copy` is needed.
- `if` produces a `branch` and the labels `then`, `else`, `end`; the `then` branch ends with a `jump` to `end`.
- `while` produces a loop label, a condition check with `branch` and a `jump` back to the start.
- `fmt` and `listing` print the IR readably.

## Expressions

```python
program = [("assign", "x", ("*", ("+", ("var", "a"), ("var", "b")), ("-", ("var", "a"), ("num", 1)))),
           ("print", ("+", ("var", "x"), ("num", 2)))]
print(listing(lower(program)))
```

```text
    t0 = a + b
    t1 = a - 1
    x = t0 * t1
    t2 = x + 2
    print t2
```

The nested expression is broken into three instructions: `t0` and `t1` are temporaries, and the result is written directly into `x`. Then `x + 2` goes into `t2` for printing.

## Conditions and loops

```python
program = [("assign", "i", ("num", 0)),
           ("while", ("<", ("var", "i"), ("num", 3)),
            [("if", ("==", ("%", ("var", "i"), ("num", 2)), ("num", 0)),
              [("print", ("var", "i"))], []),
             ("assign", "i", ("+", ("var", "i"), ("num", 1)))])]
print(listing(lower(program)))
```

```text
    i = 0
loop0:
    t0 = i < 3
    if t0 goto body1 else end2
body1:
    t1 = i % 2
    t2 = t1 == 0
    if t2 goto then3 else else4
then3:
    print i
    jump end5
else4:
end5:
    i = i + 1
    jump loop0
end2:
```

The loop is the label `loop0`, the check `t0 = i < 3` with `branch`, and `jump loop0` at the end of the body. The inner `if` without `else` created an empty label `else4`, immediately followed by `end5`.

## Basic blocks

A **basic block** is a maximal sequence of instructions that control enters only at the start and leaves only at the end. The start of a block (a **leader**) is the first instruction, any label and any instruction right after a jump.

## The control-flow graph

A **CFG** is a graph whose nodes are basic blocks and whose edges show where control can go: a `jump` gives one edge, a `branch` gives two, and a block without a jump "falls through" to the next one.

```python
def basic_blocks(code):
    """Split the instruction list into basic blocks: straight-line runs with one entry and one exit."""
    leaders = {0}
    for i, instruction in enumerate(code):
        if instruction[0] == "label":
            leaders.add(i)                                   # a jump target starts a block
        if instruction[0] in ("jump", "branch") and i + 1 < len(code):
            leaders.add(i + 1)                               # the instruction after a jump starts a block
    starts = sorted(leaders)
    return [code[a:b] for a, b in zip(starts, starts[1:] + [len(code)])]

def control_flow_graph(code):
    blocks = basic_blocks(code)
    block_of = {b[0][1]: i for i, b in enumerate(blocks) if b[0][0] == "label"}
    edges = []
    for i, block in enumerate(blocks):
        last = block[-1]
        if last[0] == "jump":
            edges.append((i, block_of[last[1]]))
        elif last[0] == "branch":
            edges += [(i, block_of[last[2]]), (i, block_of[last[3]])]
        elif i + 1 < len(blocks):
            edges.append((i, i + 1))                         # falls through into the next block
    return blocks, edges
```

```python
program = [("assign", "i", ("num", 0)),
           ("while", ("<", ("var", "i"), ("num", 3)),
            [("if", ("==", ("%", ("var", "i"), ("num", 2)), ("num", 0)),
              [("print", ("var", "i"))], []),
             ("assign", "i", ("+", ("var", "i"), ("num", 1)))])]
blocks, edges = control_flow_graph(lower(program))
for i, block in enumerate(blocks):
    print(f"B{i}: size {len(block)}, first instruction: {block[0][0]} {block[0][1]}")
print(", ".join(f"B{a}->B{b}" for a, b in edges))
```

```text
B0: size 1, first instruction: copy i
B1: size 3, first instruction: label loop0
B2: size 4, first instruction: label body1
B3: size 3, first instruction: label then3
B4: size 1, first instruction: label else4
B5: size 3, first instruction: label end5
B6: size 1, first instruction: label end2
B0->B1, B1->B2, B1->B6, B2->B3, B2->B4, B3->B5, B4->B5, B5->B1
```

Seven blocks: block `B1` (the loop check) has two exits — to the body `B2` and to the end `B6`; `B5` goes back to `B1`, forming a loop. The structure of the program is visible, while in the linear list it had to be guessed.

## Common beginner mistakes

- ❌ Forgetting the label before a jump target → ✅ every target is a `label`.
- ❌ Extra copies and temporaries → ✅ compute directly into the destination.
- ❌ Assuming a block can be entered in the middle → ✅ any label starts a new block.
- ❌ Missing the fall-through edge → ✅ a block without `jump` and `branch` continues into the next one.

## Preparation for the scenario

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries.

## A scenario: optimisations on three-address code

One basic block in three-address code is processed by three classic passes. Common subexpression elimination replaces the repeated `n * 2` with a copy of the ready result. Dead code elimination scans the block from the end and drops instructions whose result is not needed after the block (only `result` is in `OUT`). Constant folding and propagation compute everything known at compile time. Each pass prints the block before and after.

`app.py`:

```python
# Three-address code for one basic block: ("op", dst, operator, a, b) and ("copy", dst, src)
BLOCK = [
    ("copy", "n", 10),
    ("op", "a", "*", "n", 2),        # a = n * 2
    ("op", "b", "+", "a", 5),        # b = a + 5
    ("op", "c", "*", "n", 2),        # c = n * 2   (same as a)
    ("op", "d", "+", "b", "c"),      # d = b + c
    ("op", "unused", "*", "d", 100), # never read
    ("op", "result", "+", "d", 0),   # d + 0
]
OUT = {"result"}                     # variables that are needed after the block

def show(title, code):
    print(f"-- {title}")
    for ins in code:
        if ins[0] == "copy":
            print(f"   {ins[1]} = {ins[2]}")
        else:
            print(f"   {ins[1]} = {ins[3]} {ins[2]} {ins[4]}")

def fold(code):
    """Constant propagation and folding: compute at compile time what is already known."""
    known, out = {}, []
    for ins in code:
        if ins[0] == "copy":
            value = known.get(ins[2], ins[2])
            if isinstance(value, int):
                known[ins[1]] = value
            out.append(("copy", ins[1], value))
        else:
            _, dst, op, a, b = ins
            a, b = known.get(a, a), known.get(b, b)
            if isinstance(a, int) and isinstance(b, int):
                value = {"+": a + b, "*": a * b}[op]
                known[dst] = value
                out.append(("copy", dst, value))
            elif op == "+" and b == 0:
                out.append(("copy", dst, a))                 # x + 0 = x
            else:
                out.append(("op", dst, op, a, b))
    return out

def common_subexpressions(code):
    """If the same operation on the same operands was already computed, reuse it."""
    seen, out = {}, []
    for ins in code:
        if ins[0] == "op":
            key = ins[2:]
            if key in seen:
                out.append(("copy", ins[1], seen[key]))
                continue
            seen[key] = ins[1]
        out.append(ins)
    return out

def operands(ins):
    return [ins[2]] if ins[0] == "copy" else [ins[3], ins[4]]

def dead_code(code, live):
    """Walk backwards: an instruction whose result is never read can be removed."""
    live, out = set(live), []
    for ins in reversed(code):
        if ins[1] in live:
            live.discard(ins[1])
            live.update(x for x in operands(ins) if isinstance(x, str))
            out.append(ins)
    return list(reversed(out))

show("source", BLOCK)
cse = common_subexpressions(BLOCK)
show("after common subexpression elimination", cse)
dce = dead_code(cse, OUT)
show("after dead code elimination", dce)

# Folding on the original block computes everything because n is a known constant
folded = dead_code(fold(BLOCK), OUT)
show("constant folding + dead code elimination", folded)
```

```text
-- source
   n = 10
   a = n * 2
   b = a + 5
   c = n * 2
   d = b + c
   unused = d * 100
   result = d + 0
-- after common subexpression elimination
   n = 10
   a = n * 2
   b = a + 5
   c = a
   d = b + c
   unused = d * 100
   result = d + 0
-- after dead code elimination
   n = 10
   a = n * 2
   b = a + 5
   c = a
   d = b + c
   result = d + 0
-- constant folding + dead code elimination
   result = 45
```

### Walkthrough

- The source block: 7 instructions computing `result = (n·2 + 5) + n·2 + 0` at `n = 10`. It has two superfluous places: `c = n * 2` repeats `a` and nobody reads `unused`.
- Common subexpression elimination replaced `c = n * 2` with `c = a`: an operation with the same operands has already been computed. The multiplication became a copy, which is cheaper.
- Dead code elimination went from the end: `result` is needed, so `d` is needed, then `b` and `c`, then `a` and `n`; `unused` is read nowhere and the instruction disappeared. The order “from the end” is needed to notice chains: removing one instruction can make the previous one dead.
- Constant folding with propagation went from the start: `n = 10` is known, so `a = 20`, `b = 25`, `c = 20`, `d = 45`, `result = 45`. After dead code elimination the single instruction `result = 45` remains: of seven instructions one is left. All computation is done at compile time.
- This is a basic block: a linear sequence without jumps. Inside it the passes are simple, and between blocks a [control-flow graph](#the-control-flow-graph) and liveness analysis are needed.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| several languages or target platforms | a common IR (LLVM IR) | a separate compiler for each pair |
| optimisations (folding, removing duplicates) | an IR with explicit operations and jumps | optimising on the source language tree |
| a language with an interpreter, no optimisations | bytecode or tree walking right away | a separate IR: excessive |
| data-flow analysis, error search | a control-flow graph | text analysis |
| debugging a compiler | a readable text dump of the IR | binary bytecode |
| JIT compilation | a compact IR with an execution profile | full recompilation of the tree |

Comparison with analogues: Industrial compilers build a chain of IRs: LLVM (used by [Rust](../../../rust/overview.en.md) and many other languages), `Go SSA`, IL in [C#](../../../csharp/overview.en.md), JVM bytecode. The SSA form of IR (static single assignment: each variable is assigned once) simplifies optimisations and is used almost everywhere. The bytecode of [module 06](../06-bytecode-and-vm/overview.en.md) is also an IR but stack-based and without names; three-address code with names is more convenient for optimisations and stack code for interpretation. The optimisations here rest on the notions of logic from the [theory of computation](../../../theory-of-computation/modules/01-logic-and-proofs/overview.en.md): replacing equivalent expressions. Further the IR turns into machine code in [code generation](../08-code-generation/overview.en.md).

## Try it yourself

1. Set `OUT = {"d"}`. Which instructions remain after dead code elimination?
2. Replace the first instruction with `("copy", "n", "k")` (the value of `k` is unknown). What does constant folding do?
3. Apply `dead_code` to the source block with `OUT = {"unused"}`. What remains?

<details>
<summary>Answers</summary>

1. `n`, `a`, `b`, `c`, `d` remain: the `result` instruction is no longer needed and `unused` is still not read. The result depends on which values are needed after the block (live variables).
2. Nothing folds except `result = d + 0` → `result = d`: the value of `n` is unknown, so `a`, `b`, `c`, `d` stay operations. Folding works only with constants; the algebraic simplification `x + 0` does not need to know `x`.
3. `n`, `a`, `b`, `c`, `d` and `unused` remain and `result` disappears: now `unused` is needed and it reads `d`. Deadness is defined relative to what is needed after the block.

</details>

## Summary

- An IR separates the frontend from the backend: `N` languages and `M` machines need `N + M` parts.
- Three-address code breaks expressions into simple instructions with temporaries; `if` and `while` turn into labels and jumps.
- Basic blocks are connected into a control-flow graph; optimisations are simplest inside a block.
- Constant folding, common subexpression elimination and dead code elimination shrink a program without changing its result.
- The result of optimisation depends on which values are needed after the block.

**Next:** how an IR turns into the instructions of a real processor is in [module 08](../08-code-generation/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Bytecode and a VM](../06-bytecode-and-vm/basics.en.md), [parsing](../03-parsing/basics.en.md)

## Sources

- [Wikipedia: Three-address code](https://en.wikipedia.org/wiki/Three-address_code)
- [Wikipedia: Basic block](https://en.wikipedia.org/wiki/Basic_block)
- [Wikipedia: Control-flow graph](https://en.wikipedia.org/wiki/Control-flow_graph)
- [LLVM Language Reference Manual](https://llvm.org/docs/LangRef.html)
