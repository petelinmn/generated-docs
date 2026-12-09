---
title: "Intermediate Representation and Optimizations: Expert Theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 07-intermediate-representation
part: 2
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Intermediate Representation and Optimizations: Expert Theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Setup

The gotcha examples use the lowering and the optimizer from the [basics](basics.en.md) and the [advanced theory](advanced.en.md):

<details>
<summary>Lowering a tree to IR</summary>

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

</details>

<details>
<summary>The local optimizer</summary>

```python
import operator

FOLD = {"+": operator.add, "-": operator.sub, "*": operator.mul, "<": operator.lt, "==": operator.eq}


def uses(instruction):
    kind = instruction[0]
    operands = {"op": instruction[3:5], "copy": instruction[2:3], "print": instruction[1:2],
                "branch": instruction[1:2]}.get(kind, ())
    return {x for x in operands if isinstance(x, str)}


def defines(instruction):
    return instruction[1] if instruction[0] in ("op", "copy") else None


def optimize_block(block, live_out=frozenset()):
    """Local optimizations on one straight-line block: propagation, folding, CSE, dead-code elimination."""
    known, available, result = {}, {}, []                    # variable -> constant/alias; expression -> holder
    for instruction in block:
        kind = instruction[0]
        if kind == "op":
            _, dst, op, a, b = instruction
            a, b = known.get(a, a), known.get(b, b)
            if isinstance(a, int) and isinstance(b, int) and op in FOLD:
                instruction = ("copy", dst, int(FOLD[op](a, b)))                    # constant folding
            elif (op, a, b) in available:
                instruction = ("copy", dst, available[(op, a, b)])                   # common subexpression
            else:
                instruction = ("op", dst, op, a, b)
        elif kind == "copy":
            instruction = ("copy", instruction[1], known.get(instruction[2], instruction[2]))
        elif kind in ("print", "branch"):
            instruction = (kind, known.get(instruction[1], instruction[1]), *instruction[2:])
        dst = defines(instruction)
        if dst is not None:
            known = {k: v for k, v in known.items() if k != dst and v != dst}      # facts about dst are now stale
            available = {e: h for e, h in available.items() if h != dst and dst not in e[1:]}
            if instruction[0] == "copy":
                known[dst] = instruction[2]
            elif dst not in instruction[3:5]:
                available[instruction[2:]] = dst
        result.append(instruction)
    live, kept = set(live_out), []                           # backward pass: drop assignments nobody reads
    for instruction in reversed(result):
        dst = defines(instruction)
        if dst is not None and dst not in live:
            continue
        live.discard(dst)
        live |= uses(instruction)
        kept.append(instruction)
    return kept[::-1]
```

</details>

## Reference: kinds of IR

| Kind | Description | Examples |
|---|---|---|
| Tree (AST) | the structure of the source language | the parser's output |
| High-level IR | keeps loops and method calls | HIR in the Rust and Swift compilers |
| Three-address code | a linear list, one operation per instruction | teaching compilers |
| Control-flow graph | basic blocks and edges | almost all optimizing compilers |
| SSA | each name defined once, phi functions | LLVM IR, GCC GIMPLE, HotSpot C2 |
| Bytecode | a compact format for a VM | JVM, CPython, .NET IL |
| Graph IR (Sea of Nodes) | operation nodes and dependency edges | HotSpot C2, V8 TurboFan |

> ⚠️ Check: the list of compilers and their IRs is given from general knowledge, not checked against each project's documentation; the names of IR levels (HIR and so on) differ between compilers.

## Reference: typical passes

| Pass | Scope | Idea |
|---|---|---|
| Constant folding | block | evaluate operations on constants |
| Constant and copy propagation | block or function | substitute a known value |
| CSE (common subexpressions) | block or function | do not compute the same thing twice |
| DCE (dead code) | function | remove computations with no readers |
| Loop-invariant code motion (LICM) | loop | compute the unchanged outside the loop |
| Inlining | program | substitute a function body for a call |
| CFG simplification | function | merge blocks, remove unreachable ones |
| Strength reduction | loop | replace multiplication with addition |

## Internals

- **Building SSA**: phi functions are placed at **dominance frontiers**, then variables are renamed by a walk over the dominator tree (the algorithm of Cytron et al.). The mini implementation in the [advanced theory](advanced.en.md) works only for structured code without loops.
- **Dominators**: block A dominates B if every path from the entry to B goes through A. Dominators are needed for SSA and for hoisting invariants.
- **Loops in SSA**: phi functions sit in the loop header and choose between the value before the loop and the value from the previous iteration.
- **Leaving SSA**: before code generation phi functions are replaced by copies in the predecessor blocks; the register allocator removes the redundant copies.
- **Data-flow analysis**: solved by iteration to a fixed point over the CFG, in the forward (reaching definitions) or backward (liveness) direction.
- **An IR verifier**: checks labels, definitions before use, types; it runs between passes in debug builds.

## Gotchas

### Dead code and side effects

DCE removes only computations **without effects**. `print`, memory writes and function calls stay even if the result is unused:

```python
block = [("op", "t0", "+", "a", "b"), ("print", "t0"), ("copy", "dead", 5), ("op", "t1", "*", "a", "a")]
print(listing(optimize_block(block)))                    # print has an effect and stays; unused values go
```

```text
    t0 = a + b
    print t0
```

`print t0` is kept together with `t0`, which it reads; the assignment to `dead` and the computation of `t1` are read by nobody, so they are removed. If `t1 = a * a` could raise an exception (overflow, division), removing it would change behavior; this is why compilers distinguish "pure" operations.

### A common subexpression after an operand changes

`a + b` cannot be treated as a common subexpression if `a` changed between the two computations:

```python
block = [("op", "t0", "+", "a", "b"), ("copy", "a", 7), ("op", "t1", "+", "a", "b"), ("print", "t0"), ("print", "t1")]
print(listing(optimize_block(block)))                    # a changed in between: a + b is NOT a common subexpression
```

```text
    t0 = a + b
    t1 = 7 + b
    print t0
    print t1
```

After `a = 7` the second computation uses the new `a`, so the optimizer did not replace it with a copy of `t0` and instead propagated the constant: `t1 = 7 + b`. If the fact "`a + b` is already computed" were not reset on redefining `a`, the result would be wrong.

### Pass order and loops

Optimizations that work well inside one block do not see across block boundaries. Propagating values between blocks requires data-flow analysis over the CFG, otherwise a loop such as `while` is not optimized.

### Floating-point numbers

Algebraic transformations (`a + b + c` → `a + (b + c)`) do not preserve the result for floating-point numbers because of rounding; compilers do them only with explicit permission (for example a fast-math flag).

### Undefined behavior

In C and C++ the compiler may assume that undefined behavior does not occur (signed overflow, dereferencing `null`) and remove code that checked for it. For an IR this means that a "harmless" check can disappear.

> ⚠️ Check: the statements about fast-math flags and undefined behavior in C/C++ are given from general knowledge and were not verified by running: there are no C compilers in the sandbox.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Optimizations on the AST | simple | language-dependent, hard to reuse |
| Linear TAC + CFG | simpler for basic passes | value analyses are harder |
| SSA | simple and powerful analyses | building and leaving SSA |
| Graph IR | flexible instruction order | harder debugging and printing |

## Interview questions

1. **What is an intermediate representation and why is it needed?** <details><summary>Answer</summary>A form of a program between the source language and the target; it allows optimizations independent of language and platform.</details>
2. **What is three-address code?** <details><summary>Answer</summary>Linear code where an instruction has a destination and at most two operands.</details>
3. **What is a basic block?** <details><summary>Answer</summary>A sequence of instructions with a single entry at the start and a single exit at the end.</details>
4. **How are basic blocks found?** <details><summary>Answer</summary>By finding leaders: the first instruction, jump targets and instructions after jumps; a block runs from a leader to the next one.</details>
5. **What is a control-flow graph?** <details><summary>Answer</summary>A graph of blocks with edges for possible transfers of control.</details>
6. **What is SSA and why use it?** <details><summary>Answer</summary>A form where each variable is defined once; it simplifies analyses and optimizations.</details>
7. **What does a phi function do?** <details><summary>Answer</summary>At a merge point it selects a value depending on which block control came from.</details>
8. **What is a dominator?** <details><summary>Answer</summary>Block A dominates B if all paths from the entry to B pass through A.</details>
9. **What is liveness analysis?** <details><summary>Answer</summary>An analysis of which variables will be read later; it is used to remove dead code and allocate registers.</details>
10. **Which instructions can DCE not remove?** <details><summary>Answer</summary>Those with side effects: output, memory writes, function calls, potential exceptions.</details>
11. **When can an expression not be treated as a common subexpression?** <details><summary>Answer</summary>When an operand or the location holding the result changed between the computations.</details>
12. **What is LICM?** <details><summary>Answer</summary>Hoisting out of a loop the computations that do not depend on the iteration.</details>
13. **Why are algebraic transformations dangerous for floating-point numbers?** <details><summary>Answer</summary>Rounding is not associative: a changed order of operations can give a different result.</details>

## Cheat sheet

- AST → IR → optimizations → code: an IR depends on neither the language nor the processor.
- Block leaders: the start, labels, instructions after jumps.
- SSA: one definition per name, phi at merges.
- Forward pass: constants, copies, CSE; backward: liveness and DCE.
- Do not touch side effects; reset facts on redefinition.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Bytecode and a VM: expert theory](../06-bytecode-and-vm/expert.en.md)

## Sources

- [LLVM Language Reference Manual](https://llvm.org/docs/LangRef.html)
- [LLVM: Writing an LLVM Pass](https://llvm.org/docs/WritingAnLLVMPass.html)
- [Wikipedia: Dominator (graph theory)](https://en.wikipedia.org/wiki/Dominator_(graph_theory))
- [Wikipedia: Dead-code elimination](https://en.wikipedia.org/wiki/Dead-code_elimination)
