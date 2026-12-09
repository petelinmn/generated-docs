---
title: "Tree-Walking Interpreter: Expert Theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 04-tree-walking-interpreter
part: 3
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Tree-Walking Interpreter: Expert Theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference: what the interpreter does with each node

| Node | Action | Result |
|---|---|---|
| `Num`, `Str` | return the value stored in the node | a value |
| `Var` | find the environment with this name, take the value | a value or an "undefined" error |
| `Unary` | evaluate the operand, apply the operation | a value |
| `Binary` | evaluate the left, then the right operand, apply the operation | a value |
| `Call` | find the function, check the argument count, evaluate the arguments, call | a value |
| `Let` | evaluate the value, declare the name in the current environment | — |
| `Assign` | evaluate the value, update the nearest definition | — |
| `Print` | evaluate the value, append a line to the output | — |
| `If` | evaluate the condition, run the chosen branch block in a new environment | — |
| `While` | while the condition is true, run the body in a new environment | — |

## Reference: scopes in languages

| Language | What opens a new scope | Gotcha |
|---|---|---|
| Python | function, class, generator (not an `if`/`for` block) | the loop variable outlives the loop |
| JavaScript | function; `let` and `const` — a block | `var` ignores blocks and is "hoisted" |
| C# | block | a local variable cannot be shadowed in a nested block of the same method |
| The module's mini-language | block `{ ... }` | `let` in a block shadows, but redeclaring in the same scope is an error |

> ⚠️ Check: the rows about JavaScript and C# are given from the specifications from memory and were not verified by running: these runtimes are not in the sandbox. The status stays `draft`.

## Internals

- **An environment as a chain of dictionaries** is the simplest representation. A name lookup costs O(nesting depth). Faster is **variable resolution**: before execution compute for each `Var` a pair "how many scopes up, which slot" and access it by index.
- **Call frames**: a function has its own environment whose parent is the closure's environment; a call pushes a frame, a return pops it.
- **`return`, `break`, `continue`** are implemented with special exceptions (a cheap trick) or with a signal value checked after every statement.
- **Tail calls**: a tree-walking interpreter on a recursive host does not optimize them, so deep recursion exhausts the stack unless you add a trampoline or a loop.
- **Evaluation order** is set by the interpreter itself: in `eval_Binary` the left side is evaluated before the right.
- **Positions in errors**: nodes store the line and column of their token; the exception carries the node, from which the message gets its position.

## Gotchas

### Operand evaluation order

Precedence determines the shape of the tree, not the evaluation order: operands go left to right.

```python
log = []


def tick(name, value):
    log.append(name)
    return value


result = tick("a", 1) + tick("b", 2) * tick("c", 3)
print(result, log)                                        # operands go left to right; precedence only shapes the tree
```

```text
7 ['a', 'b', 'c']
```

In `a + b * c` the calls happened in the order `a`, `b`, `c`, although multiplication is performed first. The difference shows only with side effects. If the interpreter evaluated the right operand first, the trace would differ:

```python
trace = []


def operand(name, value):
    trace.append(name)
    return value


left_first = operand("left", 1) - operand("right", 10)
print(trace, left_first)

trace.clear()
right_first = operand("right", 10)
left_second = operand("left", 1)
print(trace, left_second - right_first)
```

```text
['left', 'right'] -9
['right', 'left'] -9
```

The result is the same, the call order trace is not. Languages fix the order differently: Python, Java and JavaScript go left to right; in C the order of evaluating operands is unspecified.

> ⚠️ Check: the statement about evaluation order in C, Java and JavaScript is given from the specifications from memory and was not verified by running.

### A closure in a loop

A closure keeps a reference to a variable, not its value:

```python
makers = [lambda: i for i in range(3)]                   # every lambda sees the same variable i
print([f() for f in makers])

fixed = [lambda i=i: i for i in range(3)]                # a default argument captures the value now
print([f() for f in fixed])
```

```text
[2, 2, 2]
[0, 1, 2]
```

All three lambdas see the same variable `i`, which equals 2 after the loop. A default argument fixes the current value. The same effect appears in your own interpreter if the loop environment is shared by all iterations; the fix is a new environment on every pass (as `block` does in the [basics](basics.en.md)).

### Integer division

In the [basics](basics.en.md) `6 / 2` gives `3` and `7 / 2` gives `3.5`: the result depends on the values. In Python `6 / 2` is `3.0`, in C# and Java integer division truncates. The semantics must be chosen and written in the language specification, otherwise accidental host behavior will define it.

### Truthiness of values

In the mini-language the condition uses host rules (`0` and the empty string are false). Every language has its own rules (in JavaScript `"0"` is true, in Python it is true too, but an empty list is false), so define and test it explicitly.

## Trade-offs and alternatives

| Criterion | Tree-walking | Bytecode + VM | JIT |
|---|---|---|---|
| Simplicity | maximal | medium | low |
| Speed | low | medium | high |
| Debugging and error messages | simple (the nodes are there) | position tables needed | complex |
| Examples | early Ruby (MRI before 1.9), Crafting Interpreters (jlox) | CPython, Lua, YARV | V8, HotSpot, RyuJIT |

> ⚠️ Check: the historical remark about MRI before 1.9 is given from memory.

## Interview questions

1. **What is a tree-walking interpreter?** <details><summary>Answer</summary>An interpreter that runs a program by recursively walking the AST, with no intermediate bytecode.</details>
2. **How does an environment differ from a scope?** <details><summary>Answer</summary>A scope is the rule of where a name is valid; an environment is the data structure (a name table linked to an outer one) the interpreter uses to implement that rule.</details>
3. **What is a closure?** <details><summary>Answer</summary>A function together with the environment in which it was defined.</details>
4. **Lexical vs dynamic scope: what is the difference?** <details><summary>Answer</summary>Lexical: names are resolved by where the code is defined; dynamic: along the call chain. In the example `f(2)` gives 3 and 12 respectively.</details>
5. **How do you implement `return` in a tree-walking interpreter?** <details><summary>Answer</summary>With a special exception caught by the function call, or with a returned signal checked after every statement.</details>
6. **Why is a tree-walking interpreter slow?** <details><summary>Answer</summary>A function call and a dynamic handler choice per node, lookups in environment dictionaries, poor memory locality.</details>
7. **How can you speed it up without moving to bytecode?** <details><summary>Answer</summary>Resolve variables to indices in advance, turn nodes into host closures, cache the handler choice.</details>
8. **What is the visitor pattern?** <details><summary>Answer</summary>A way to move operations over node types out of the nodes: a set of handlers per operation, chosen by node type.</details>
9. **How do you protect a sandbox from an infinite loop?** <details><summary>Answer</summary>A step counter or a timeout; for recursion, a depth limit.</details>
10. **In what order are operands evaluated?** <details><summary>Answer</summary>Defined by the language: in most, left to right; precedence does not change evaluation order.</details>
11. **Why do closures in a loop all give the same value?** <details><summary>Answer</summary>They capture one variable, not its value on each iteration; a new scope per pass is needed.</details>
12. **What is a tail call and does such an interpreter support it?** <details><summary>Answer</summary>A call that is the last operation of a function; it can run without growing the stack. A naive recursive interpreter does not do this.</details>
13. **How does a language error differ from an interpreter bug?** <details><summary>Answer</summary>A language error is a program breaking the rules (division by zero, an unknown name) and is reported to the user; a bug is a host exception inside the interpreter.</details>

## Cheat sheet

- `evaluate` is the value, `execute` is the effect; the handler is chosen by node type.
- A block is a new environment; `let` declares, `assign` finds the nearest definition.
- Lexical scope: the closure stores the definition environment.
- Operand evaluation order is left to right; precedence affects only the tree shape.
- Protection: a step counter, a depth limit, language errors instead of host exceptions.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Parsing: expert theory](../03-parsing/expert.en.md)

## Sources

- [Python: Expressions — Evaluation order](https://docs.python.org/3/reference/expressions.html#evaluation-order)
- [Python FAQ: Why do lambdas defined in a loop with different values all return the same result?](https://docs.python.org/3/faq/programming.html#why-do-lambdas-defined-in-a-loop-with-different-values-all-return-the-same-result)
- [Crafting Interpreters: Functions](https://craftinginterpreters.com/functions.html)
- [Crafting Interpreters: A Tree-Walk Interpreter](https://craftinginterpreters.com/a-tree-walk-interpreter.html)
