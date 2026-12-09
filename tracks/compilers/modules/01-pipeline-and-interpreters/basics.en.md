---
title: "The compiler pipeline and interpreters: basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 01-pipeline-and-interpreters
part: 1
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# The compiler pipeline and interpreters: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** confident programming, recursion · **Time:** ~1.5 h

## What a compiler and an interpreter are

- A **compiler** reads the whole program and produces another program: machine code, bytecode or text in another language. The result is run separately.
- An **interpreter** reads the program and executes it at once, without producing a separate result.

The difference is *when* the work happens. In practice many systems combine both: CPython compiles source text into bytecode and interprets it in a virtual machine; Java compiles to bytecode, and the JVM interprets it and compiles hot spots to machine code on the fly (JIT).

## Pipeline stages

| Stage | Input → output | What it does |
|---|---|---|
| Lexical analysis (lexing) | text → tokens | splits text into words of the language: numbers, names, operators |
| Syntactic analysis (parsing) | tokens → AST | builds a tree according to the language grammar |
| Semantic analysis | AST → AST with types and names | checks meaning: whether names are declared, whether types match |
| Intermediate representation and optimisations | AST → IR | simplifies and speeds up the program independently of the target machine |
| Code generation | IR → machine code or bytecode | selects target machine instructions |
| Execution | code → result | the processor or a virtual machine |

A **token** is the smallest meaningful piece of text (the number `42`, the operator `+`, the name `x`). An **AST** (abstract syntax tree) is a tree whose nodes are operations and whose leaves are values, with parentheses and whitespace already discarded.

## A mini language: the whole pipeline in 70 lines

Further on a small arithmetic language is used: integers, `+ - * /`, parentheses and unary minus. The code below is the whole pipeline: a lexer, a parser, a tree-walking interpreter, a compiler to stack-machine bytecode and the machine itself. Its parts are covered in detail in the following modules of the track.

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

A run of the whole pipeline on the expression `2 + 3 * (4 - 1)`:

```python
source = "2 + 3 * (4 - 1)"
tokens = lex(source)
tree = parse(tokens)
code = compile_stack(tree)
print(tokens)
print(tree)
print(code)
print("interpreted:", evaluate(tree), "| on the VM:", run_vm(code))
```

```text
[('NUM', 2), ('OP', '+'), ('NUM', 3), ('OP', '*'), ('OP', '('), ('NUM', 4), ('OP', '-'), ('NUM', 1), ('OP', ')')]
('bin', '+', ('num', 2), ('bin', '*', ('num', 3), ('bin', '-', ('num', 4), ('num', 1))))
[('PUSH', 2), ('PUSH', 3), ('PUSH', 4), ('PUSH', 1), ('BIN', '-'), ('BIN', '*'), ('BIN', '+')]
interpreted: 11 | on the VM: 11
```

The tokens are a flat list; the tree shows that multiplication is nested deeper and is executed before addition; the bytecode is a tree walk "operands first, then the operation" (postfix order), and the stack machine pushes values onto a stack and applies operations to the top two. The interpreter and the virtual machine produce the same value 11.

## Precedence comes from the grammar

The parser in `mini_lib` is organised in levels: `expr` (addition and subtraction) calls `term` (multiplication and division), which calls `factor` (numbers, parentheses, minus). The deeper the level, the tighter it "binds" its operands. A naive left-to-right evaluation gets it wrong:

```python
def left_to_right(tokens):
    """A naive evaluator that ignores precedence."""
    result = tokens[0][1]
    for i in range(1, len(tokens), 2):
        result = OPS[tokens[i][1]](result, tokens[i + 1][1])
    return result


tokens = lex("2 + 3 * 4")
print("naive:", left_to_right(tokens), "| grammar-based:", evaluate(parse(tokens)))
```

```text
naive: 20 | grammar-based: 14
```

The answer 14 is correct: multiplication is evaluated inside `term`, before addition.

## Compile once, run many times

An interpreter that parses the text on every run repeats the same work. If a program is executed many times it pays to do the analysis once:

```python
parses = 0


def parse_counted(tokens):
    global parses
    parses += 1
    return parse(tokens)


source, runs = "2 + 3 * (4 - 1)", 1000

for _ in range(runs):                              # naive: analyse the source again on every run
    evaluate(parse_counted(lex(source)))
print("re-analysing every run:", parses, "parses")

parses = 0
code = compile_stack(parse_counted(lex(source)))   # compile once...
for _ in range(runs):
    run_vm(code)                                   # ...run many times
print("compile once:", parses, "parse")
```

```text
re-analysing every run: 1000 parses
compile once: 1 parse
```

Bytecode and compilation are built on this idea: expensive preparation is moved out of the hot path.

## The pipeline of a real language

Python contains the same stages and exposes them in the standard library: `tokenize` (tokens), `ast` (the tree), `compile` (code) and `exec` (execution):

```python
import ast
import io
import tokenize

source = "x = 1 + 2"
print([tokenize.tok_name[t.type] for t in tokenize.generate_tokens(io.StringIO(source).readline)])
print(ast.dump(ast.parse(source)))
code = compile(source, "<demo>", "exec")        # AST -> bytecode in a code object
namespace = {}
exec(code, namespace)                           # the bytecode runs on CPython's virtual machine
print(namespace["x"], code.co_consts)
```

```text
['NAME', 'OP', 'NUMBER', 'OP', 'NUMBER', 'NEWLINE', 'ENDMARKER']
Module(body=[Assign(targets=[Name(id='x', ctx=Store())], value=BinOp(left=Constant(value=1), op=Add(), right=Constant(value=2)))], type_ignores=[])
3 (3, None)
```

The line `x = 1 + 2` is split into a name, an operator, numbers and the end of the line. The tree shows an assignment whose right-hand side is the addition of two constants. The result of compilation, `co_consts`, already contains `3`: the compiler computed `1 + 2` in advance (constant folding, see [optimisations](../07-intermediate-representation/overview.en.md)). The output was checked on Python 3.10; the contents of bytecode and some details change from version to version.

## Common beginner mistakes

- ❌ Thinking an "interpreted language" has no compilation → ✅ almost all interpreters first build a tree or bytecode.
- ❌ Evaluating an expression left to right without a grammar → ✅ precedence is set by the structure of the parser.
- ❌ Parsing nested constructs with regular expressions → ✅ parentheses require recursion (see [context-free languages](../../../theory-of-computation/modules/07-context-free-languages/overview.en.md)).
- ❌ Mixing up "compiles fast" and "runs fast" → ✅ these are independent properties.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md), [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: the ast module](https://docs.python.org/3/library/ast.html)
- [Python: the tokenize module](https://docs.python.org/3/library/tokenize.html)
- [Python: the built-in compile function](https://docs.python.org/3/library/functions.html#compile)
