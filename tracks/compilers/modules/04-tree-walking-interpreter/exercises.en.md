---
title: "Tree-Walking Interpreter: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 04-tree-walking-interpreter
part: 4
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Tree-Walking Interpreter: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

## Exercise 1 🟢. An environment with a parent

Implement a class `Env` with methods `define`, `get` and `assign`: lookup walks the chain of parents, `assign` changes the nearest definition, an unknown name raises `NameError`.

<details>
<summary>Hint</summary>

`get` and `assign` first look in their own dictionary, then recurse into the parent; the root has no parent — an error.

</details>

<details>
<summary>Solution</summary>

```python
class Env:
    """A scope with a parent: lookups walk outwards, assignment updates the nearest definition."""

    def __init__(self, parent=None):
        self.vars, self.parent = {}, parent

    def define(self, name, value):
        self.vars[name] = value

    def get(self, name):
        if name in self.vars:
            return self.vars[name]
        if self.parent is None:
            raise NameError(name)
        return self.parent.get(name)

    def assign(self, name, value):
        if name in self.vars:
            self.vars[name] = value
        elif self.parent is None:
            raise NameError(name)
        else:
            self.parent.assign(name, value)


outer = Env()
outer.define("x", 1)
inner = Env(outer)
inner.define("y", 2)
inner.assign("x", 10)                                    # updates the outer variable
inner.define("x", 99)                                    # shadows it
print(inner.get("x"), outer.get("x"), inner.get("y"))
try:
    outer.get("y")
except NameError as error:
    print("NameError:", error)
```

```text
99 10 2
NameError: y
```

</details>

## Exercise 2 🟡. Lazy `and` and `or`

Add `and` and `or` with short-circuiting to the mini-evaluator: the right operand is evaluated only when needed. Show with a trace which operands were evaluated.

<details>
<summary>Hint</summary>

Evaluate the left operand; for `and` go to the right one only if the left is true, for `or` only if it is false.

</details>

<details>
<summary>Solution</summary>

```python
trace = []


def evaluate(node):
    """Mini AST: numbers, ('and', a, b), ('or', a, b). The right side is evaluated only when needed."""
    if isinstance(node, int):
        trace.append(node)
        return node
    op, left, right = node
    value = evaluate(left)
    if op == "and":
        return evaluate(right) if value else value
    return value if value else evaluate(right)           # 'or'


print(evaluate(("and", 0, ("or", 1, 2))), trace)
trace.clear()
print(evaluate(("or", 0, ("and", 3, 4))), trace)
trace.clear()
print(evaluate(("or", 5, ("and", 3, 4))), trace)
```

```text
0 [0]
4 [0, 3, 4]
5 [5]
```

</details>

## Exercise 3 🟡. A depth limit

Limit the recursion depth of the evaluator and turn an overflow into a clear `DepthError`.

<details>
<summary>Hint</summary>

Pass a depth counter as a parameter and increase it on every recursive call.

</details>

<details>
<summary>Solution</summary>

```python
class DepthError(Exception):
    pass


def evaluate(node, depth=0, limit=100):
    """Turn runaway nesting into a clear error before Python's own limit is hit."""
    if depth > limit:
        raise DepthError(f"expression nested deeper than {limit} levels")
    if node[0] == "num":
        return node[1]
    return evaluate(node[1], depth + 1, limit) + evaluate(node[2], depth + 1, limit)


def nested(depth):
    tree = ("num", 1)
    for _ in range(depth):
        tree = ("add", tree, ("num", 1))
    return tree


print(evaluate(nested(50)))
try:
    evaluate(nested(500))
except DepthError as error:
    print(error)
```

```text
51
expression nested deeper than 100 levels
```

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
