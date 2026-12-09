---
title: "Tree-Walking Interpreter"
lang: en
track: compilers
kind: module
doc: overview
slug: 04-tree-walking-interpreter
part: 1
levels: [1, 2, 3, 4]
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Tree-Walking Interpreter

🌐 [Русский](overview.ru.md) · **English**

## In brief

A **tree-walking interpreter** runs a program by walking its [AST](../03-parsing/overview.en.md): every node — an expression or a statement — has a piece of code that evaluates it. It is the simplest way to get a working language: no bytecode, no machine code, and the tree from the parser is used as is. The price of simplicity is speed: each node costs a function call and a dynamic choice of the right handler. The key implementation concepts are the **environment** (a table of variables), the **scope** and the **closure**.

## Key ideas

- The value of an expression is computed recursively: first the operands, then the operation.
- Statements are executed for their effects: output, changing variables, conditional jumps and loops.
- Variables live in an **environment** — a chain of dictionaries: a block opens a new environment linked to the outer one.
- The handler for a node is chosen by its type: an `if` chain, a dictionary or the visitor pattern.
- Runtime errors (division by zero, an unknown variable) are errors of the interpreted language, not crashes of the host language.
- A closure is a function together with the environment it was created in; without it there is no lexical scope.
- Deep nesting runs into the host call stack; a step counter protects against infinite loops.

## Minimal example

A tree walk with `functools.singledispatch`: one function computes the value, another computes the depth, and the node classes stay untouched.

```python
from dataclasses import dataclass
from functools import singledispatch


@dataclass(frozen=True)
class Num:
    value: int


@dataclass(frozen=True)
class Add:
    left: object
    right: object


@dataclass(frozen=True)
class Mul:
    left: object
    right: object


@singledispatch
def evaluate(node):
    raise TypeError(f"unknown node {type(node).__name__}")


@evaluate.register
def _(node: Num):
    return node.value


@evaluate.register
def _(node: Add):
    return evaluate(node.left) + evaluate(node.right)


@evaluate.register
def _(node: Mul):
    return evaluate(node.left) * evaluate(node.right)


@singledispatch
def depth(node):                                   # a new operation: no node class was touched
    raise TypeError(f"unknown node {type(node).__name__}")


@depth.register
def _(node: Num):
    return 1


@depth.register(Add)
@depth.register(Mul)
def _(node):
    return 1 + max(depth(node.left), depth(node.right))


tree = Add(Num(1), Mul(Num(2), Add(Num(3), Num(4))))
print(evaluate(tree), depth(tree))
try:
    evaluate("oops")
except TypeError as error:
    print(error)
```

```text
15 4
unknown node str
```

Each handler is responsible for one node type and calls the dispatcher recursively for the children. A full interpreter for the mini-language from the [parser](../03-parsing/overview.en.md), with variables, blocks and errors, is covered in the [basics](basics.en.md).

## When to use and when not to

- ✅ Scripting languages, DSLs, configuration with expressions, a prototype of a new language.
- ✅ When simplicity, debuggability and fast development matter more than speed.
- ❌ When high speed is needed: use [bytecode and a virtual machine](../06-bytecode-and-vm/overview.en.md) or a JIT.
- ❌ For long compute-heavy loops a tree walk is noticeably slower than compilation.

## Levels of the material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | evaluating expressions and statements, environments and blocks, built-in functions, errors |
| [2. Advanced theory](advanced.en.md) | closures and lexical scope, deep recursion, protection against hangs |
| [3. Expert theory](expert.en.md) | reference, evaluation order, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 04-tree-walking-interpreter level 5` |
| 6. Tests | not generated yet — `/learn compilers 04-tree-walking-interpreter level 6` |

## Related materials

- Prerequisites: [parsing](../03-parsing/overview.en.md), [compiler pipeline](../01-pipeline-and-interpreters/overview.en.md)
- Next: [semantic analysis and types](../05-semantic-analysis-and-types/overview.en.md), [bytecode and a virtual machine](../06-bytecode-and-vm/overview.en.md)
- In other tracks: [recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md)
