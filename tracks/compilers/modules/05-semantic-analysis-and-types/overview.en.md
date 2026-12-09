---
title: "Semantic Analysis and Types"
lang: en
track: compilers
kind: module
doc: overview
slug: 05-semantic-analysis-and-types
part: 2
levels: [1, 2, 3, 4]
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Semantic Analysis and Types

🌐 [Русский](overview.ru.md) · **English**

## In brief

**Semantic analysis** checks what a grammar cannot express: is a variable declared, do the operand types fit, is the argument count of a function right. The parser accepts `x + "a"` as a well-formed expression, while the semantic analyzer rejects it because a number and a string cannot be added. The main tools are the **symbol table** (name → information about it, with scopes) and the **type system** (which values exist and which operations are allowed). Static checking finds errors before the program runs. **Type inference** removes the need for manual annotations, and optimizations such as **constant folding** rely on the same information about the program.

## Key ideas

- Semantics is the "meaning" of a program: names, types, scopes; the grammar does not check it.
- A symbol table is a chain of scopes: when a block ends, its names disappear.
- Static typing checks types before execution, dynamic typing at run time.
- A type is computed for every expression; an operation is valid if the operand types fit it.
- One error must not cause an avalanche: a "poison" type `error` suppresses repeated messages.
- Type inference finds types from usage through **unification**.
- Knowing types enables optimization: constant folding, dead code removal.

## Minimal example

Checking names and types in one pass: the symbol table stores the type of each variable, and the errors are collected into a list.

```python
def check(program):
    """Names and types in one pass. Statements: ("let", name, expr), ("print", expr).
    Expressions: an int, ("str", text), a variable name, or ("+", left, right)."""
    symbols, errors = {}, []

    def type_of(expr):
        if isinstance(expr, int):
            return "int"
        if isinstance(expr, str):                            # a variable reference
            if expr not in symbols:
                errors.append(f"undeclared variable '{expr}'")
                return "error"
            return symbols[expr]
        if expr[0] == "str":
            return "str"
        left, right = type_of(expr[1]), type_of(expr[2])
        if "error" in (left, right):
            return "error"
        if left != right:
            errors.append(f"cannot add {left} and {right}")
            return "error"
        return left

    for statement in program:
        if statement[0] == "let":
            symbols[statement[1]] = type_of(statement[2])
        else:
            type_of(statement[1])
    return symbols, errors


program = [("let", "a", 1), ("let", "b", ("str", "x")), ("print", ("+", "a", "b")), ("print", "c"), ("print", ("+", "a", 2))]
print(check(program))
```

```text
({'a': 'int', 'b': 'str'}, ['cannot add int and str', "undeclared variable 'c'"])
```

The addition of an `int` and a `str` and the use of the undeclared `c` were found without running the program, and the last statement is correct. A full type checker for the mini-language with blocks and conditions is covered in the [basics](basics.en.md).

## When to use and when not to

- ✅ Languages with compile-time checking, linters, IDEs that highlight errors.
- ✅ DSLs where errors in configuration cost more than errors at build time.
- ❌ For small scripts, run-time type checking is simpler and sufficient.
- ❌ Full type inference (Hindley–Milner) is excessive when local inference is enough (like `var` in C#).

## Levels of the material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | symbol table, scopes, type checking of expressions and statements |
| [2. Advanced theory](advanced.en.md) | type inference and unification, constant folding |
| [3. Expert theory](expert.en.md) | reference of type systems, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 05-semantic-analysis-and-types level 5` |
| 6. Tests | not generated yet — `/learn compilers 05-semantic-analysis-and-types level 6` |

## Related materials

- Prerequisites: [parsing](../03-parsing/overview.en.md), [tree-walking interpreter](../04-tree-walking-interpreter/overview.en.md)
- Next: [bytecode and a virtual machine](../06-bytecode-and-vm/overview.en.md), [intermediate representation](../07-intermediate-representation/overview.en.md)
- In other tracks: [the C# type system](../../../csharp/overview.en.md)
