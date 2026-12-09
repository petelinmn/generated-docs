---
title: "Intermediate Representation and Optimizations: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 07-intermediate-representation
part: 4
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Intermediate Representation and Optimizations: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

## Exercise 1 🟢. Basic blocks

For a program written as strings, find the leaders and split the code into basic blocks.

<details>
<summary>Hint</summary>

Leaders: index 0, every label (a line ending in `:`) and every instruction right after a `jump` or an `if`.

</details>

<details>
<summary>Solution</summary>

```python
def leaders(code):
    """Indices where a basic block starts: the first instruction, every label, every instruction after a jump."""
    result = {0}
    for i, line in enumerate(code):
        if line.endswith(":"):
            result.add(i)
        if line.startswith(("jump", "if")) and i + 1 < len(code):
            result.add(i + 1)
    return sorted(result)


code = ["i = 0",
        "loop:",
        "if i >= 3 goto done",
        "print i",
        "i = i + 1",
        "jump loop",
        "done:",
        "print 99"]
starts = leaders(code)
print(starts)
for a, b in zip(starts, starts[1:] + [len(code)]):
    print(code[a:b])
```

```text
[0, 1, 3, 6]
['i = 0']
['loop:', 'if i >= 3 goto done']
['print i', 'i = i + 1', 'jump loop']
['done:', 'print 99']
```

</details>

## Exercise 2 🟡. Variable liveness

For a straight-line block compute the set of live variables before each instruction, going from the end. At the exit of the block `x` is live.

<details>
<summary>Hint</summary>

Go backwards: remove the instruction's destination from the set, then add its operands.

</details>

<details>
<summary>Solution</summary>

```python
def live_before(block, live_out):
    """Backward liveness for a straight-line block of (dst, operands) pairs; returns the live set before each line."""
    live, result = set(live_out), []
    for dst, operands in reversed(block):
        live.discard(dst)                                    # the old value of dst is overwritten here
        live |= set(operands)                                # the operands are read here
        result.append(sorted(live))
    return result[::-1]


block = [("t0", ["a", "b"]),            # t0 = a + b
         ("t1", ["t0", "c"]),           # t1 = t0 * c
         ("x", ["t1"]),                 # x = t1
         ("y", ["a"])]                  # y = a
for line, live in zip(block, live_before(block, {"x"})):
    print(line[0], "<-", line[1], "| live before:", live)
```

```text
t0 <- ['a', 'b'] | live before: ['a', 'b', 'c']
t1 <- ['t0', 'c'] | live before: ['a', 'c', 't0']
x <- ['t1'] | live before: ['a', 't1']
y <- ['a'] | live before: ['a', 'x']
```

The variable `y` is never read, so the instruction `y = a` is a candidate for removal, while `a` and `x` stay live.

</details>

## Exercise 3 🔴. Common subexpressions

Implement local common subexpression elimination: a repeated computation is replaced by a copy, but only while the operands and the location of the result have not been redefined.

<details>
<summary>Hint</summary>

Keep a dictionary "expression → variable". On an assignment to `dst`, remove the entries where `dst` is an operand or the holder.

</details>

<details>
<summary>Solution</summary>

```python
def cse(block):
    """Local value numbering over (dst, op, a, b): reuse an earlier result while its operands and holder are intact."""
    available, result = {}, []
    for dst, op, a, b in block:
        key = (op, a, b)
        if key in available:
            result.append((dst, "copy", available[key], None))
        else:
            result.append((dst, op, a, b))
        # dst is redefined: forget expressions that read it or are held in it
        available = {k: h for k, h in available.items() if h != dst and dst not in k[1:]}
        if key not in available and dst not in (a, b):
            available[key] = dst
    return result


block = [("t0", "+", "a", "b"), ("t1", "+", "a", "b"), ("a", "+", "a", "1"), ("t2", "+", "a", "b")]
for instruction in cse(block):
    print(instruction)
```

```text
('t0', '+', 'a', 'b')
('t1', 'copy', 't0', None)
('a', '+', 'a', '1')
('t2', '+', 'a', 'b')
```

The second sum is replaced by a copy of `t0`; after `a = a + 1` the entry for `a + b` is reset, so `t2` is computed again.

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
