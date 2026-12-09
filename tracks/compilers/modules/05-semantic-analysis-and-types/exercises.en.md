---
title: "Semantic Analysis and Types: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 05-semantic-analysis-and-types
part: 4
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Semantic Analysis and Types: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

## Exercise 1 🟢. Name resolution

For a tree of nested blocks (`("block", ...)`, `("let", name)`, `("use", name)`), determine how many scopes up each used variable is declared (`None` — not declared).

<details>
<summary>Hint</summary>

Keep a stack of sets of names: entering a block pushes a set, `let` adds a name to the top one. For `use`, search from the top of the stack and count the steps.

</details>

<details>
<summary>Solution</summary>

```python
def resolve(program):
    """For every ("use", name) report how many scopes up its declaration is (None if undeclared)."""
    scopes, result = [], []

    def walk(node):
        kind = node[0]
        if kind == "block":
            scopes.append(set())
            for child in node[1:]:
                walk(child)
            scopes.pop()
        elif kind == "let":
            scopes[-1].add(node[1])
        elif kind == "use":
            hops = next((i for i, scope in enumerate(reversed(scopes)) if node[1] in scope), None)
            result.append((node[1], hops))

    walk(program)
    return result


program = ("block", ("let", "a"), ("use", "a"),
           ("block", ("let", "b"), ("use", "a"), ("use", "b")),
           ("use", "c"))
print(resolve(program))
```

```text
[('a', 0), ('a', 1), ('b', 0), ('c', None)]
```

</details>

## Exercise 2 🟡. Type checking `if`

Write a type checker for expressions with `int`, `bool`, `+`, `==` and a conditional `if` expression whose branches must have the same type.

<details>
<summary>Hint</summary>

The function returns the type of an expression or raises `TypeError`; for `if` check the condition and compare the types of both branches.

</details>

<details>
<summary>Solution</summary>

```python
def check(node):
    """Mini type checker: ints, bools, +, ==, and if-expressions whose branches must agree."""
    kind = node[0]
    if kind in ("int", "bool"):
        return kind
    if kind == "add":
        if check(node[1]) != "int" or check(node[2]) != "int":
            raise TypeError("'+' needs two ints")
        return "int"
    if kind == "eq":
        if check(node[1]) != check(node[2]):
            raise TypeError("'==' needs operands of the same type")
        return "bool"
    if kind == "if":
        if check(node[1]) != "bool":
            raise TypeError("condition must be bool")
        then, otherwise = check(node[2]), check(node[3])
        if then != otherwise:
            raise TypeError(f"branches differ: {then} vs {otherwise}")
        return then
    raise ValueError(kind)


for term in [("if", ("eq", ("int", 1), ("int", 2)), ("int", 10), ("add", ("int", 1), ("int", 2))),
             ("if", ("bool", True), ("int", 1), ("bool", False)),
             ("if", ("int", 1), ("int", 1), ("int", 2))]:
    try:
        print(check(term))
    except TypeError as error:
        print("TypeError:", error)
```

```text
int
TypeError: branches differ: int vs bool
TypeError: condition must be bool
```

</details>

## Exercise 3 🔴. Safe folding

Add the rule `x * 0` → `0` to constant folding, firing only for subexpressions without function calls.

<details>
<summary>Hint</summary>

Write a function `is_pure` that recursively looks for `call` nodes; apply the rule only if it returns `True`.

</details>

<details>
<summary>Solution</summary>

```python
def is_pure(node):
    """No function calls anywhere: dropping this subtree cannot lose a side effect."""
    if node[0] == "call":
        return False
    return all(is_pure(child) for child in node[1:] if isinstance(child, tuple))


def fold(node):
    if node[0] in ("num", "var"):
        return node
    if node[0] == "call":
        return ("call", node[1])
    op, left, right = node[0], fold(node[1]), fold(node[2])
    if left[0] == "num" and right[0] == "num" and op in "+*":
        return ("num", left[1] + right[1] if op == "+" else left[1] * right[1])
    if op == "*" and right == ("num", 0) and is_pure(left):
        return ("num", 0)                                   # x * 0 -> 0, only when x has no side effects
    return (op, left, right)


print(fold(("*", ("+", ("var", "x"), ("num", 1)), ("num", 0))))
print(fold(("*", ("call", "read_input"), ("num", 0))))
print(fold(("+", ("*", ("num", 2), ("num", 3)), ("var", "y"))))
```

```text
('num', 0)
('*', ('call', 'read_input'), ('num', 0))
('+', ('num', 6), ('var', 'y'))
```

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
