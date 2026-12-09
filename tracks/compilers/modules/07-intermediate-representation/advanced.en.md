---
title: "Intermediate Representation and Optimizations: Advanced Theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 07-intermediate-representation
part: 2
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Intermediate Representation and Optimizations: Advanced Theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## SSA

In **SSA** (static single assignment) form each variable is assigned exactly once: assigning again creates a new **version** of the name (`x1`, `x2`). Then every use has exactly one definition, and many optimizations become simpler: there is no need to find out which of the assignments to `x` "reaches" the point of use.

A problem appears where branches merge: after an `if` the value of `x` depends on which branch ran. For this a **phi function** is inserted at the start of the merge block: `x4 = phi(x2, x3)` means "the value from the branch we came from".

```python
def to_ssa(statements):
    """Static single assignment for structured code: every assignment creates a new version of a variable;
    where branches meet, a phi function picks the version that arrived."""
    counters, lines = {}, []

    def use(expr, env):
        if expr[0] == "num":
            return str(expr[1])
        if expr[0] == "var":
            return env.get(expr[1], expr[1] + "0")
        return f"({use(expr[1], env)} {expr[0]} {use(expr[2], env)})"

    def new_version(name):
        counters[name] = counters.get(name, 0) + 1
        return f"{name}{counters[name]}"

    def walk(nodes, env, indent):
        pad = "    " * indent
        for node in nodes:
            if node[0] == "assign":
                value = use(node[2], env)
                env[node[1]] = new_version(node[1])
                lines.append(f"{pad}{env[node[1]]} = {value}")
            elif node[0] == "print":
                lines.append(f"{pad}print {use(node[1], env)}")
            else:                                            # ("if", cond, then, else)
                lines.append(f"{pad}if {use(node[1], env)}:")
                then_env, else_env = dict(env), dict(env)
                walk(node[2], then_env, indent + 1)
                lines.append(f"{pad}else:")
                walk(node[3], else_env, indent + 1)
                for name in sorted(set(then_env) | set(else_env)):
                    a, b = then_env.get(name, name + "0"), else_env.get(name, name + "0")
                    if a != b:
                        env[name] = new_version(name)
                        lines.append(f"{pad}{env[name]} = phi({a}, {b})")
                    else:
                        env[name] = a

    walk(statements, {}, 0)
    return "\n".join(lines)


program = [("assign", "x", ("+", ("var", "a"), ("num", 1))),
           ("assign", "x", ("*", ("var", "x"), ("num", 2))),
           ("if", ("<", ("var", "x"), ("num", 10)),
            [("assign", "y", ("var", "x"))],
            [("assign", "y", ("num", 0)), ("assign", "x", ("num", 5))]),
           ("print", ("+", ("var", "x"), ("var", "y")))]
print(to_ssa(program))
```

```text
x1 = (a0 + 1)
x2 = (x1 * 2)
if (x2 < 10):
    y1 = x2
else:
    y2 = 0
    x3 = 5
x4 = phi(x2, x3)
y3 = phi(y1, y2)
print (x4 + y3)
```

First `x` gets the versions `x1` and `x2` in sequence. In the `then` branch `y1` is created, and in `else` — `y2` and `x3`. After the `if`, phi functions choose a version: `x4 = phi(x2, x3)` and `y3 = phi(y1, y2)`. The use of `a0` is the original value of the parameter `a`, before any assignments.

A phi function is not executed by the processor: when leaving SSA it is replaced by copies at the end of the predecessor blocks.

## Local optimizations

Within a single basic block simple transformations can be made:

| Optimization | What it does |
|---|---|
| Constant folding | evaluates operations on constants at compile time |
| Constant and copy propagation | substitutes a known value for a variable |
| Common subexpression elimination (CSE) | a repeated computation is replaced by a copy of the first result |
| Dead code elimination (DCE) | removes assignments whose value nobody reads |

<details>
<summary>Setup: lowering a tree to IR from the basics</summary>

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

Three passes in one piece of code: the forward pass remembers known values (`known`) and available expressions (`available`), the backward pass removes assignments nobody reads (`live`). A run:

```python
program = [("assign", "x", ("*", ("+", ("var", "a"), ("var", "b")), ("+", ("var", "a"), ("var", "b")))),
           ("assign", "k", ("*", ("num", 2), ("num", 3))),
           ("assign", "y", ("+", ("var", "k"), ("var", "x"))),
           ("assign", "unused", ("-", ("var", "a"), ("num", 1))),
           ("print", ("var", "y"))]
block = lower(program)
print(listing(block))
print("--- optimized")
print(listing(optimize_block(block)))
```

```text
    t0 = a + b
    t1 = a + b
    x = t0 * t1
    k = 2 * 3
    y = k + x
    unused = a - 1
    print y
--- optimized
    t0 = a + b
    x = t0 * t0
    y = 6 + x
    print y
```

The expression `a + b` occurs twice, so `t1` is replaced by `t0`, and `x = t0 * t0`. The constant `2 * 3` is folded to `6` and substituted into `y = 6 + x`, and the assignment to `unused` is removed because nobody reads it.

## Data-flow analysis

Optimizations such as DCE rely on **data-flow analysis**: which variables are "live" (will still be read) at each point of the program. Liveness analysis goes backwards over blocks to a fixed point; block boundaries are handled through the CFG. In the [basics](basics.en.md) the CFG was built exactly for this.

## Best practices

- Correctness first, speed second: every optimization must preserve the behavior of the program.
- Do not remove or reorder side effects (`print`, function calls, memory writes).
- Check the IR with a separate verifier: is every variable defined, does every label exist.
- Print the IR before and after every pass: this is the best way to debug an optimizer.

## Common mistakes

- ❌ Treating `a + b` as a common subexpression after `a` has changed → ✅ reset facts on redefinition (see the [expert theory](expert.en.md)).
- ❌ Removing an instruction with a side effect as "dead" → ✅ remove only pure computations with no readers.
- ❌ Forgetting phi at a merge of branches → ✅ a phi for every variable whose versions differ.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Semantic analysis: constant folding](../05-semantic-analysis-and-types/advanced.en.md), [code generation](../08-code-generation/overview.en.md)

## Sources

- [Wikipedia: Static single-assignment form](https://en.wikipedia.org/wiki/Static_single-assignment_form)
- [LLVM Language Reference: phi Instruction](https://llvm.org/docs/LangRef.html#phi-instruction)
- [Wikipedia: Live-variable analysis](https://en.wikipedia.org/wiki/Live-variable_analysis)
- [Wikipedia: Common subexpression elimination](https://en.wikipedia.org/wiki/Common_subexpression_elimination)
