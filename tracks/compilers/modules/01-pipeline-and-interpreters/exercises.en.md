---
title: "The compiler pipeline and interpreters: exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 01-pipeline-and-interpreters
part: 4
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# The compiler pipeline and interpreters: exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Setup

Solutions 1 and 3 use the mini language from the [basics](basics.en.md):

```python
import re


def lex(text):
    """Source text -> list of tokens (numbers and one-character operators)."""
    tokens = []
    for number, op in re.findall(r"\s*(?:(\d+)|(.))", text):
        if number:
            tokens.append(("NUM", int(number)))
        elif op:
            tokens.append(("OP", op))
    return tokens


def parse(tokens):
    """Tokens -> AST. Precedence comes from the grammar levels: expr -> term -> factor."""
    pos = 0

    def peek():
        return tokens[pos] if pos < len(tokens) else (None, None)

    def take():
        nonlocal pos
        pos += 1
        return tokens[pos - 1]

    def expr():
        node = term()
        while peek() in (("OP", "+"), ("OP", "-")):
            node = ("bin", take()[1], node, term())
        return node

    def term():
        node = factor()
        while peek() in (("OP", "*"), ("OP", "/")):
            node = ("bin", take()[1], node, factor())
        return node

    def factor():
        kind, value = take()
        if kind == "NUM":
            return ("num", value)
        if (kind, value) == ("OP", "("):
            node = expr()
            take()                                   # the closing parenthesis
            return node
        if (kind, value) == ("OP", "-"):
            return ("neg", factor())
        raise SyntaxError(f"unexpected token {value!r}")

    return expr()


OPS = {"+": lambda a, b: a + b, "-": lambda a, b: a - b, "*": lambda a, b: a * b, "/": lambda a, b: a // b}


def evaluate(node):
    """Tree-walking interpreter: walks the AST every time it runs."""
    if node[0] == "num":
        return node[1]
    if node[0] == "neg":
        return -evaluate(node[1])
    return OPS[node[1]](evaluate(node[2]), evaluate(node[3]))


def compile_stack(node, code=None):
    """AST -> flat list of stack-machine instructions (post-order traversal)."""
    code = [] if code is None else code
    if node[0] == "num":
        code.append(("PUSH", node[1]))
    elif node[0] == "neg":
        compile_stack(node[1], code)
        code.append(("NEG", None))
    else:
        compile_stack(node[2], code)
        compile_stack(node[3], code)
        code.append(("BIN", node[1]))
    return code


def run_vm(code):
    """A stack virtual machine: one loop over the instructions."""
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "NEG":
            stack.append(-stack.pop())
        else:
            b, a = stack.pop(), stack.pop()
            stack.append(OPS[arg](a, b))
    return stack[0]
```

## Exercise 1 (🟢). Tree height

Write a function `depth(node)` that returns the height of an AST: the number of nodes in the longest chain of nested operations. Compare `1 + 2 + 3 + 4` and `(1 + 2) + (3 + 4)`.

<details>
<summary>Hint</summary>

A number has height 1. For an operation take `1 +` the maximum of the operands' heights; for unary minus, `1 +` the operand's height.
</details>

<details>
<summary>Solution</summary>

```python
def depth(node):
    """The height of the AST: the longest chain of nested operations."""
    if node[0] == "num":
        return 1
    if node[0] == "neg":
        return 1 + depth(node[1])
    return 1 + max(depth(node[2]), depth(node[3]))


print(depth(parse(lex("1 + 2 + 3 + 4"))), depth(parse(lex("(1 + 2) + (3 + 4)"))))
```

```text
4 3
```

Left associativity turns a sum of four terms into a "ladder" of height 4, while parentheses make the tree balanced (height 3).
</details>

## Exercise 2 (🟡). The shunting-yard algorithm

Implement `to_rpn(tokens)`: converting infix notation (tokens are strings) into reverse Polish notation. The result for `2 + 3 * ( 4 - 1 )` must match the order of the bytecode instructions from the [basics](basics.en.md).

<details>
<summary>Hint</summary>

Numbers go straight to the output. An operator pops operators of greater or equal precedence from the stack and is then pushed itself. A `(` is pushed onto the stack and `)` pops everything down to `(`.
</details>

<details>
<summary>Solution</summary>

```python
def to_rpn(tokens):
    """Shunting-yard: infix tokens (as strings) -> reverse Polish notation."""
    prec = {"+": 1, "-": 1, "*": 2, "/": 2}
    output, stack = [], []
    for token in tokens:
        if token.isdigit():
            output.append(token)
        elif token == "(":
            stack.append(token)
        elif token == ")":
            while stack[-1] != "(":
                output.append(stack.pop())
            stack.pop()                                   # discard the "("
        else:
            while stack and stack[-1] != "(" and prec[stack[-1]] >= prec[token]:
                output.append(stack.pop())                # operators of equal or higher precedence go first
            stack.append(token)
    return output + stack[::-1]


print(" ".join(to_rpn("2 + 3 * ( 4 - 1 )".split())))
```

```text
2 3 4 1 - * +
```

The order `2 3 4 1 - * +` matches the `PUSH`/`BIN` sequence of the bytecode: postfix notation is the linearised tree.
</details>

## Exercise 3 (🔴). The reverse transformation: from AST to text

Write `unparse(node)`, which returns source text from an AST and puts in only the necessary parentheses. `10 - (4 - 3)` must keep its parentheses, while `((7))` must become `7`.

<details>
<summary>Hint</summary>

Pass the parent's precedence down. Parentheses are needed if the node's precedence is lower. For the right operand use a precedence one higher (because of left associativity).
</details>

<details>
<summary>Solution</summary>

```python
def unparse(node, parent_prec=0):
    """AST -> source text with only the parentheses that are really needed."""
    prec = {"+": 1, "-": 1, "*": 2, "/": 2}
    if node[0] == "num":
        return str(node[1])
    if node[0] == "neg":
        return "-" + unparse(node[1], 3)
    op = node[1]
    left = unparse(node[2], prec[op])
    right = unparse(node[3], prec[op] + 1)         # the right operand binds tighter: a - (b - c) needs parentheses
    text = f"{left} {op} {right}"
    return f"({text})" if prec[op] < parent_prec else text


for source in ["2 + 3 * (4 - 1)", "(1 + 2) * 3", "10 - (4 - 3)", "((7))"]:
    print(unparse(parse(lex(source))))
```

```text
2 + 3 * (4 - 1)
(1 + 2) * 3
10 - (4 - 3)
7
```

The parentheses in `(1 + 2) * 3` and `10 - (4 - 3)` change the tree structure, so they are kept; the others are redundant and disappear.
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [quiz](quiz.en.md)
