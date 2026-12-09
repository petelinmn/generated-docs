---
title: "Tree-Walking Interpreter: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 04-tree-walking-interpreter
part: 4
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Tree-Walking Interpreter: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

Question 8 needs the mini-interpreter with closures from the [advanced theory](advanced.en.md):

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

## Questions

### 1. 🟢 What does a tree-walking interpreter do?

- A. Translates a program into machine code
- B. Runs a program by walking the AST
- C. Turns text into tokens
- D. Checks only the syntax

<details>
<summary>Answer</summary>

**B.** Machine code is produced by a compiler (A), tokens by a lexer (C), syntax is checked by a parser (D). See the [overview](overview.en.md).

</details>

### 2. 🟢 What is an environment for?

- A. Storing variable values and their scopes
- B. Storing tokens
- C. Speeding up the lexer
- D. Printing output

<details>
<summary>Answer</summary>

**A.** An environment is a name table linked to an outer environment. The other options have nothing to do with it. See the [basics](basics.en.md).

</details>

### 3. 🟢 What opens a new environment in the mini-language?

- A. Every statement
- B. The block `{ ... }` of an `if` or `while` body
- C. Every expression
- D. Only a function

<details>
<summary>Answer</summary>

**B.** The mini-language has no functions; a block calls `Env(env)`. An inner variable can shadow an outer one.

</details>

### 4. 🟢 What does `assign` do if the name is not declared?

- A. Creates the variable
- B. Reports an `undefined variable` error
- C. Silently does nothing
- D. Creates a global variable

<details>
<summary>Answer</summary>

**B.** `assign` looks for the nearest definition through `lookup` and raises `RuntimeErr` if there is none. Only `let` creates variables.

</details>

### 5. 🟡 What does the code print? Think, then check

```python
from collections import ChainMap

outer = {"x": 1}
inner = ChainMap({}, outer)                              # a new scope in front of the outer one
inner["x"] = 2                                           # ChainMap writes only to the first map
inner["y"] = 3
print(dict(inner), outer)
```

- A. `{'x': 2, 'y': 3} {'x': 1}`
- B. `{'x': 2, 'y': 3} {'x': 2}`
- C. `{'x': 1, 'y': 3} {'x': 1}`
- D. An error

<details>
<summary>Answer</summary>

**A.**

```text
{'x': 2, 'y': 3} {'x': 1}
```

`ChainMap` writes only to the first map, so the outer one is unchanged: this is shadowing. An assignment that must change the outer variable, like `assign` in the interpreter, needs a search for the environment.

</details>

### 6. 🟡 What is a closure?

- A. A function that ends the program
- B. A function together with the environment where it is defined
- C. A loop without a condition
- D. A block of code

<details>
<summary>Answer</summary>

**B.** Without a saved environment lexical scope is impossible. See the [advanced theory](advanced.en.md).

</details>

### 7. 🟡 Why does an interpreter need a step counter?

- A. For pretty output
- B. To stop an infinite loop with an error
- C. To speed up the program
- D. To count tokens

<details>
<summary>Answer</summary>

**B.** Without a limit `while 1 { }` hangs forever; with a limit you get a `step limit exceeded` error.

</details>

### 8. 🔴 What does the example program give with lexical and with dynamic scope?

The program: `let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)`.

```python
print("lexical scope:", evaluate(program, {}, lexical=True))
print("dynamic scope:", evaluate(program, {}, lexical=False))
```

- A. 3 and 3
- B. 3 and 12
- C. 12 and 3
- D. 12 and 12

<details>
<summary>Answer</summary>

**B.**

```text
lexical scope: 3
dynamic scope: 12
```

Lexically `f` sees `x = 1`, dynamically it takes `x = 10` from the call site. See the [advanced theory](advanced.en.md).

</details>

### 9. 🔴 What does the code with lambdas in a loop print?

```python
makers = [lambda: i for i in range(3)]                   # every lambda sees the same variable i
print([f() for f in makers])

fixed = [lambda i=i: i for i in range(3)]                # a default argument captures the value now
print([f() for f in fixed])
```

- A. `[0, 1, 2]` twice
- B. `[2, 2, 2]` and `[0, 1, 2]`
- C. `[0, 1, 2]` and `[2, 2, 2]`
- D. `[2, 2, 2]` twice

<details>
<summary>Answer</summary>

**B.**

```text
[2, 2, 2]
[0, 1, 2]
```

A closure keeps a reference to the variable `i`, which equals 2 after the loop. A default argument fixes the current value.

</details>

### 10. 🔴 Does operator precedence affect the order of operand evaluation?

- A. Yes: the operand of the higher-precedence operation is evaluated first
- B. No: precedence shapes the tree, operands go left to right
- C. Only for parentheses
- D. The order is random

<details>
<summary>Answer</summary>

**B.** In `a + b * c` the calls go `a`, `b`, `c`. See the [expert theory](expert.en.md).

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)
