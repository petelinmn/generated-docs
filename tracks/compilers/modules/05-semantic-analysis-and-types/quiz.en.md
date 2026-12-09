---
title: "Semantic Analysis and Types: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 05-semantic-analysis-and-types
part: 4
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Semantic Analysis and Types: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

The code questions need the mini type inference and constant folding from the [advanced theory](advanced.en.md):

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

## Questions

### 1. 🟢 What does semantic analysis check?

- A. The shape of a program against a grammar
- B. Declarations, types and scopes
- C. Only the spelling of names
- D. Execution speed

<details>
<summary>Answer</summary>

**B.** The shape is checked by the parser (A). Semantic analysis does not deal with spelling or speed. See the [overview](overview.en.md).

</details>

### 2. 🟢 What is a symbol table?

- A. A table of tokens
- B. A mapping of names to information about them, with scopes
- C. A table of operator precedence
- D. A list of errors

<details>
<summary>Answer</summary>

**B.** For nested scopes it is a stack of dictionaries. See the [basics](basics.en.md).

</details>

### 3. 🟢 When are types checked in static typing?

- A. At run time
- B. Before the program runs
- C. Only when printing errors
- D. Never

<details>
<summary>Answer</summary>

**B.** Dynamic typing checks types at run time (A).

</details>

### 4. 🟢 What is the type of `1 / 2` in the module's mini-language?

- A. `int`
- B. `float`
- C. `bool`
- D. An error

<details>
<summary>Answer</summary>

**B.** Division in the module's static language always yields `float`, so `let ratio = count / 2` has type `float`.

</details>

### 5. 🟡 Why is there a poison type `error`?

- A. To speed up analysis
- B. So that one error does not cause an avalanche of messages
- C. To skip errors
- D. To store values

<details>
<summary>Answer</summary>

**B.** No new messages are produced for an erroneous expression, so `print bad * 2` after an error in `bad` gives no second message.

</details>

### 6. 🟡 What does the code print? Think, then check

```python
double = ("lam", "x", ("add", ("var", "x"), ("var", "x")))
call_with_one = ("lam", "f", ("app", ("var", "f"), ("int", 1)))
print(type_of(double))
print(type_of(call_with_one))
```

- A. `int -> int` and `int -> a`
- B. `int -> int` and `(int -> a) -> a`
- C. `a -> a` twice
- D. A type error

<details>
<summary>Answer</summary>

**B.**

```text
int -> int
(int -> a) -> a
```

`x + x` pins `x` to `int`. In the second term `f` is applied to `1`, so it is a function `int -> a`, and the result is `a`.

</details>

### 7. 🟡 Why is the occurs check needed?

- A. To compute faster
- B. To reject infinite types, as in `x x`
- C. To find undeclared variables
- D. To fold constants

<details>
<summary>Answer</summary>

**B.** The equation `a = a -> b` has no finite solution; without the check unification would loop.

</details>

### 8. 🔴 What does the code print?

```python
big = 2 ** 53 + 1
print(big, float(big), int(float(big)) == big)           # implicit int -> float widening can lose precision
print(float(2 ** 53) == float(2 ** 53 + 1))
```

- A. `9007199254740993 9007199254740993.0 True` and `False`
- B. `9007199254740993 9007199254740992.0 False` and `True`
- C. An error
- D. `9007199254740993 9007199254740992.0 True` and `True`

<details>
<summary>Answer</summary>

**B.**

```text
9007199254740993 9007199254740992.0 False
True
```

A double-precision float cannot store `2**53 + 1`, so implicit widening loses precision.

</details>

### 9. 🔴 What does `1 / 0` fold into?

```python
print(fold(("/", ("num", 1), ("num", 0))))
```

- A. `('num', inf)`
- B. It stays `('/', ('num', 1), ('num', 0))`
- C. The compiler crashes
- D. `('num', 0)`

<details>
<summary>Answer</summary>

**B.**

```text
('/', ('num', 1), ('num', 0))
```

The division-by-zero error must be left for run time: folding must not change the behavior of the program.

</details>

### 10. 🔴 Why can't `x * 0` always be replaced by `0`?

- A. Because multiplying by zero is forbidden
- B. Because of the side effects of `x` and `NaN` for floats
- C. Because `x` may be a string
- D. It can always be done

<details>
<summary>Answer</summary>

**B.** If `x` is a call that prints, the replacement loses the effect; for `NaN` the result is `NaN`, not `0`. See the [expert theory](expert.en.md).

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)
