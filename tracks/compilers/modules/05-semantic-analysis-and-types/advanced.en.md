---
title: "Semantic Analysis and Types: Advanced Theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 05-semantic-analysis-and-types
part: 2
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Semantic Analysis and Types: Advanced Theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Type inference and unification

In the [basics](basics.en.md) types come from declarations and literals. **Type inference** finds types from how values are used. The method is based on **unification**: every unknown type gets a **type variable**, and every operation adds equations ("the argument type equals `int`"). Unification solves the equations by substituting types for variables.

A mini type inference for lambda terms (Hindley–Milner style, without polymorphic `let`):

```python
import itertools


class TypeErr(Exception):
    pass


class TVar:
    """A type variable: an unknown type to be found by unification."""
    ids = itertools.count()

    def __init__(self):
        self.id = next(TVar.ids)


def prune(t, subst):
    while isinstance(t, TVar) and t in subst:
        t = subst[t]
    return t


def occurs(var, t, subst):
    t = prune(t, subst)
    if t is var:
        return True
    return isinstance(t, tuple) and (occurs(var, t[1], subst) or occurs(var, t[2], subst))


def unify(a, b, subst):
    a, b = prune(a, subst), prune(b, subst)
    if a is b or a == b:
        return
    if isinstance(a, TVar):
        if occurs(a, b, subst):
            raise TypeErr("infinite type (a variable occurs inside its own type)")
        subst[a] = b
    elif isinstance(b, TVar):
        unify(b, a, subst)
    elif isinstance(a, tuple) and isinstance(b, tuple):     # ("fn", argument, result)
        unify(a[1], b[1], subst)
        unify(a[2], b[2], subst)
    else:
        raise TypeErr(f"cannot unify {show(a, subst)} with {show(b, subst)}")


def infer(term, env, subst):
    """Terms: ("int", n) ("var", x) ("lam", x, body) ("app", f, arg) ("add", a, b)."""
    kind = term[0]
    if kind == "int":
        return "int"
    if kind == "var":
        if term[1] not in env:
            raise TypeErr(f"unbound variable {term[1]}")
        return env[term[1]]
    if kind == "lam":
        parameter = TVar()
        result = infer(term[2], {**env, term[1]: parameter}, subst)
        return ("fn", parameter, result)
    if kind == "app":
        function, argument, result = infer(term[1], env, subst), infer(term[2], env, subst), TVar()
        unify(function, ("fn", argument, result), subst)
        return result
    if kind == "add":
        for operand in term[1:]:
            unify(infer(operand, env, subst), "int", subst)
        return "int"
    raise ValueError(kind)


def show(t, subst):
    names = {}

    def go(t):
        t = prune(t, subst)
        if isinstance(t, TVar):
            return names.setdefault(t, chr(ord("a") + len(names)))
        if isinstance(t, tuple):
            left = go(t[1])
            if isinstance(prune(t[1], subst), tuple):
                left = f"({left})"
            return f"{left} -> {go(t[2])}"
        return t

    return go(t)


def type_of(term):
    subst = {}
    return show(infer(term, {}, subst), subst)
```

Terms: an integer, a variable, a lambda `fn x -> body`, an application and an addition. Key functions:

- `unify` equates two types; a variable gets a value, functions are compared by argument and result, incompatible types raise `TypeErr`;
- `occurs` prevents creating an infinite type;
- `infer` walks the term and adds equations; a lambda parameter gets a fresh type variable.

A run on examples:

```python
identity = ("lam", "x", ("var", "x"))
const = ("lam", "x", ("lam", "y", ("var", "x")))
apply_ = ("lam", "f", ("lam", "x", ("app", ("var", "f"), ("var", "x"))))
compose = ("lam", "f", ("lam", "g", ("lam", "x", ("app", ("var", "f"), ("app", ("var", "g"), ("var", "x"))))))
increment = ("lam", "x", ("add", ("var", "x"), ("int", 1)))
for name, term in [("identity", identity), ("const", const), ("apply", apply_), ("compose", compose),
                   ("increment", increment), ("increment 2", ("app", increment, ("int", 2)))]:
    print(f"{name:12} : {type_of(term)}")
```

```text
identity     : a -> a
const        : a -> b -> a
apply        : (a -> b) -> a -> b
compose      : (a -> b) -> (c -> a) -> c -> b
increment    : int -> int
increment 2  : int
```

The identity function gets the type `a -> a`: "anything to the same thing". The function `compose` is inferred as `(a -> b) -> (c -> a) -> c -> b` with no annotations at all. `x + 1` pins `x` to `int`.

## Type errors and the occurs check

```python
self_application = ("lam", "x", ("app", ("var", "x"), ("var", "x")))
bad_call = ("app", ("int", 1), ("int", 2))
bad_add = ("lam", "f", ("add", ("var", "f"), ("app", ("var", "f"), ("int", 1))))
for name, term in [("x x", self_application), ("1 2", bad_call), ("f + f 1", bad_add)]:
    try:
        print(type_of(term))
    except TypeErr as error:
        print(f"{name:8} -> {error}")
```

```text
x x      -> infinite type (a variable occurs inside its own type)
1 2      -> cannot unify int with int -> a
f + f 1  -> cannot unify int with int -> a
```

In `x x` the parameter is applied to itself: then the type of `x` must contain itself (`a = a -> b`), that is, be infinite; the occurs check rejects such an equation. The other errors are incompatible types: an integer is not a function.

## Constant folding

Knowing the structure of a program lets us simplify it at compile time. **Constant folding** evaluates expressions whose operands are all constants and applies identities (`x + 0` → `x`):

```python
import operator

OPS = {"+": operator.add, "-": operator.sub, "*": operator.mul, "/": operator.truediv}


def fold(node):
    """Constant folding on tuples: ("num", n), ("var", name), (op, left, right)."""
    if node[0] in ("num", "var"):
        return node
    op, left, right = node[0], fold(node[1]), fold(node[2])
    if left[0] == "num" and right[0] == "num":
        if op == "/" and right[1] == 0:
            return (op, left, right)                        # leave the runtime error for run time
        return ("num", OPS[op](left[1], right[1]))
    if op == "+" and right == ("num", 0):
        return left                                         # x + 0 -> x
    if op == "*" and right == ("num", 1):
        return left                                         # x * 1 -> x
    return (op, left, right)
```

```python
tree = ("+", ("*", ("num", 2), ("num", 3)), ("*", ("var", "x"), ("+", ("num", 1), ("num", 0))))
print(fold(tree))
print(fold(("/", ("num", 1), ("num", 0))))
print(fold(("/", ("+", ("num", 3), ("num", 4)), ("num", 2))))
```

```text
('+', ('num', 6), ('var', 'x'))
('/', ('num', 1), ('num', 0))
('num', 3.5)
```

The expression `2 * 3 + x * (1 + 0)` is simplified to `6 + x`. The division `1 / 0` is left as is, so that the error appears at run time and not at compile time. `(3 + 4) / 2` is folded to `3.5`.

## Static and dynamic typing

| Criterion | Static | Dynamic |
|---|---|---|
| When types are checked | before running | at run time |
| Errors | found early | appear on executed paths |
| Speed | faster: types are known to the compiler | overhead of checks |
| Flexibility | annotations or type inference | values without declared types |

An intermediate option is **gradual typing**: annotations are optional, as in Python with `mypy` or TypeScript.

## Best practices

- Collect all errors and show them in order.
- Store a position in nodes and show it in the message.
- Describe allowed conversions explicitly (`int` → `float`).
- Keep analysis separate from optimization: checking first, simplifications after.

## Common mistakes

- ❌ Forgetting the occurs check → ✅ otherwise infinite types and looping.
- ❌ Folding constants with different arithmetic than at run time → ✅ the same arithmetic (see the [expert theory](expert.en.md)).
- ❌ Folding a division by zero → ✅ leave the error for run time.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Tree-walking interpreter](../04-tree-walking-interpreter/advanced.en.md), [intermediate representation](../07-intermediate-representation/overview.en.md)

## Sources

- [Crafting Interpreters: A Map of the Territory](https://craftinginterpreters.com/a-map-of-the-territory.html)
- [Wikipedia: Hindley–Milner type system](https://en.wikipedia.org/wiki/Hindley%E2%80%93Milner_type_system)
- [Wikipedia: Constant folding](https://en.wikipedia.org/wiki/Constant_folding)
- [Python: PEP 484 — Type Hints](https://peps.python.org/pep-0484/)
