---
title: "Intermediate Representation and Optimizations: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 07-intermediate-representation
part: 4
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Intermediate Representation and Optimizations: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

## Questions

### 1. 🟢 Why is an intermediate representation needed?

- A. To replace the lexer
- B. To optimize a program independently of the source language and the target
- C. To store the source text
- D. To print error messages

<details>
<summary>Answer</summary>

**B.** An IR separates the source language from the target platform. See the [overview](overview.en.md).

</details>

### 2. 🟢 What is three-address code?

- A. Code with three operations per instruction
- B. Instructions with a destination and at most two operands
- C. Code for three processors
- D. Code with three labels

<details>
<summary>Answer</summary>

**B.** For example `t1 = a + b`. Nested expressions are broken into temporaries. See the [basics](basics.en.md).

</details>

### 3. 🟢 What is a basic block?

- A. Any function
- B. A straight-line stretch with one entry at the start and one exit at the end
- C. A `{ ... }` block of the source text
- D. A loop

<details>
<summary>Answer</summary>

**B.** A source-text block (C) does not necessarily coincide with a basic block.

</details>

### 4. 🟡 Which instruction indices will be leaders? Think, then check

```python
code = ["a = 1", "if a < 2 goto skip", "a = 5", "skip:", "print a"]
leaders = {0}
for i, line in enumerate(code):
    if line.endswith(":"):
        leaders.add(i)
    if line.startswith(("jump", "if")) and i + 1 < len(code):
        leaders.add(i + 1)
print(sorted(leaders))
```

- A. `[0]`
- B. `[0, 2, 3]`
- C. `[0, 1, 2, 3, 4]`
- D. `[0, 3]`

<details>
<summary>Answer</summary>

**B.**

```text
[0, 2, 3]
```

The leaders are the first instruction (0), the instruction after `if ... goto` (2) and the label `skip:` (3).

</details>

### 5. 🟡 How many outgoing edges does a block ending in `branch` have?

- A. One
- B. Two
- C. None
- D. Three

<details>
<summary>Answer</summary>

**B.** One edge leads to the "true" branch, the other to the "false" branch; a `jump` gives one edge.

</details>

### 6. 🟡 What is true of SSA?

- A. Variables cannot be read
- B. Every name is defined exactly once
- C. Only one block is used
- D. Phi functions are executed by the processor

<details>
<summary>Answer</summary>

**B.** Assigning again creates a new version of a name. Phi functions are replaced by copies when leaving SSA (D is wrong).

</details>

### 7. 🟡 What is a phi function for?

- A. For output
- B. To select a value at the merge point of branches
- C. For constant folding
- D. For a jump

<details>
<summary>Answer</summary>

**B.** `x4 = phi(x2, x3)` means "the value from the branch we came from".

</details>

### 8. 🔴 What is `y` before `print`? Think, then check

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

- A. `y1`
- B. `y2`
- C. `phi(y1, y2)`, that is `y3`
- D. `y0`

<details>
<summary>Answer</summary>

**C.**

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

After the `if` the version of `y` depends on the branch, so `y3 = phi(y1, y2)` is inserted, and `print` reads `y3`.

</details>

### 9. 🔴 Which instructions does DCE keep even if the result is unused?

- A. Any assignments
- B. Output, memory writes and function calls
- C. Only copies
- D. Only constants

<details>
<summary>Answer</summary>

**B.** These are instructions with side effects. Only pure computations with no readers are removed. See the [expert theory](expert.en.md).

</details>

### 10. 🔴 When can `a + b` not be replaced by the result of a previous computation?

- A. Never
- B. If `a` or `b` changed between the computations
- C. If there is a `print`
- D. Only in loops

<details>
<summary>Answer</summary>

**B.** The fact "the expression is already computed" must be reset when an operand or the location of the result is redefined.

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)
