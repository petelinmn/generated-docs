---
title: "Tree-Walking Interpreter: Advanced Theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 04-tree-walking-interpreter
part: 2
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Tree-Walking Interpreter: Advanced Theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Closures and lexical scope

Once functions become values, a question arises: in which environment should the function body run? **Lexical** (static) scope answers: in the one where the function is **defined**. To make that work, the environment is remembered when the function is created — the result is a **closure**: code plus a reference to an environment. **Dynamic** scope uses the environment at the place of the **call**.

A mini-interpreter over tuples with a switch between the two modes:

```python
# Tuple AST: ("num", n) ("var", name) ("add", a, b) ("fn", param, body)
#            ("call", f, arg) ("let", name, value, body)
def evaluate(node, env, lexical=True):
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    if kind == "add":
        return evaluate(node[1], env, lexical) + evaluate(node[2], env, lexical)
    if kind == "let":
        value = evaluate(node[2], env, lexical)
        return evaluate(node[3], {**env, node[1]: value}, lexical)
    if kind == "fn":
        return ("closure", node[1], node[2], env)            # capture the defining environment
    if kind == "call":
        _, param, body, captured = evaluate(node[1], env, lexical)
        argument = evaluate(node[2], env, lexical)
        base = captured if lexical else env                   # lexical: where defined; dynamic: where called
        return evaluate(body, {**base, param: argument}, lexical)
    raise ValueError(kind)


# let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)
program = ("let", "x", ("num", 1),
           ("let", "f", ("fn", "y", ("add", ("var", "x"), ("var", "y"))),
            ("let", "x", ("num", 10),
             ("call", ("var", "f"), ("num", 2)))))
```

The program `let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)`:

```python
print("lexical scope:", evaluate(program, {}, lexical=True))
print("dynamic scope:", evaluate(program, {}, lexical=False))
```

```text
lexical scope: 3
dynamic scope: 12
```

With lexical scope `f` sees `x = 1`, because that was the `x` at the time of definition, so the result is 3. With dynamic scope the function takes `x` from the call site and gets 12. Almost all modern languages are lexical: code can be understood without knowing where it will be called from.

## Visitor and dispatch

There are several ways to choose a handler for a node:

| Way | Pros | Cons |
|---|---|---|
| `if isinstance` chain | simple, everything is visible | grows, slow on long chains |
| a "type → function" dictionary | fast, extensible | must be registered by hand |
| `getattr` by class name (as in the [basics](basics.en.md)) | one method per node | a typo in a name shows up only at run time |
| `functools.singledispatch` ([overview](overview.en.md)) | operations are added outside the nodes | dispatch on the first argument |
| an `accept` method in the node itself (classic visitor) | type-safe in static languages | nodes know about all operations |

This is the "expression problem": it is easy to add either a new operation over nodes or a new node type, but not both without extra techniques.

## Deep recursion

The interpreter evaluates nested expressions recursively, so it uses the host call stack. An expression nested thousands of levels deep overflows it:

```python
def nested(depth):
    tree = ("num", 1)
    for _ in range(depth):
        tree = ("add", tree, ("num", 1))                # left-nested: ((1 + 1) + 1) + ...
    return tree


def evaluate_recursive(node):
    if node[0] == "num":
        return node[1]
    return evaluate_recursive(node[1]) + evaluate_recursive(node[2])


def evaluate_iterative(root):
    """The same evaluation with an explicit stack instead of the Python call stack."""
    values, work = [], [(root, False)]
    while work:
        node, ready = work.pop()
        if node[0] == "num":
            values.append(node[1])
        elif ready:
            right, left = values.pop(), values.pop()
            values.append(left + right)
        else:
            work += [(node, True), (node[2], False), (node[1], False)]
    return values[0]


tree = nested(5000)
try:
    evaluate_recursive(tree)
except RecursionError:
    print("recursive: RecursionError")
print("iterative:", evaluate_iterative(tree))
```

```text
recursive: RecursionError
iterative: 5001
```

The recursive variant fails with `RecursionError`, while the iterative one with an explicit stack copes with 5000 levels. In practice the depth is limited explicitly with a clear error ("nested too deeply"), or the walk is rewritten with an explicit stack (see the [exercises](exercises.en.md)).

## Performance

A tree-walking interpreter pays for every node: a function call, a dynamic choice of handler, lookups in environment dictionaries. Typical improvements, from simple to hard:

- replace name lookups with slot indices computed in advance (variable resolution);
- "compile" the tree into host-language closures: every node becomes a ready function;
- move to [bytecode and a virtual machine](../06-bytecode-and-vm/overview.en.md).

> ⚠️ Check: the relative speed of these approaches depends on the language and the implementation; the material deliberately gives no numbers.

## Best practices

- Accumulate output in a list and return it: the interpreter becomes testable.
- Language errors and interpreter bugs are different exceptions.
- Set a step limit and a recursion depth limit for code that cannot be trusted.
- Resolve names once before execution (see [semantic analysis](../05-semantic-analysis-and-types/overview.en.md)), not on every access.

## Common mistakes

- ❌ A function is evaluated in the caller's environment → ✅ remember the definition environment.
- ❌ Copying the environment when creating a closure, so later changes are invisible → ✅ keep a reference to the environment.
- ❌ Recursive walk with no depth limit → ✅ a depth counter or an explicit stack.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [Compiler pipeline](../01-pipeline-and-interpreters/advanced.en.md), [recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md)

## Sources

- [Crafting Interpreters: Closures](https://craftinginterpreters.com/closures.html)
- [Crafting Interpreters: Resolving and Binding](https://craftinginterpreters.com/resolving-and-binding.html)
- [Python: Execution model — naming and binding](https://docs.python.org/3/reference/executionmodel.html#naming-and-binding)
