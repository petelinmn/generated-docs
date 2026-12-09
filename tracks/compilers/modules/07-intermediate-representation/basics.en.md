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
updated: 2026-12-09
---

# Intermediate Representation and Optimizations: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [semantic analysis](../05-semantic-analysis-and-types/basics.en.md), [bytecode and a VM](../06-bytecode-and-vm/basics.en.md) · **Time:** ~2 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Bytecode and a VM](../06-bytecode-and-vm/basics.en.md), [parsing](../03-parsing/basics.en.md)

## Sources

- [Wikipedia: Three-address code](https://en.wikipedia.org/wiki/Three-address_code)
- [Wikipedia: Basic block](https://en.wikipedia.org/wiki/Basic_block)
- [Wikipedia: Control-flow graph](https://en.wikipedia.org/wiki/Control-flow_graph)
- [LLVM Language Reference Manual](https://llvm.org/docs/LangRef.html)
