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
updated: 2026-12-24
---

# The compiler pipeline and interpreters: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** confident programming, recursion · **Time:** ~1.5 h

## What this module is about

The track is about how source text turns into a working program. This module opens it: it assumes confident programming and an understanding of recursion. By the end of the module the reader can:

- name the pipeline stages: lexer, parser, analysis, code generation, execution;
- distinguish a compiler from an interpreter, a JIT and a transpiler;
- see each stage on a real interpreter (tokens, tree, bytecode);
- tell from an error text which stage it came from.

## The model: a pipeline of transformations

A **compiler** translates a program from one form into another, and an **interpreter** executes it. The analogy is translating a book: a translator (compiler) first translates the whole book and the result is read separately, while a simultaneous interpreter (interpreter) translates speech as it goes. Between “text” and “execution” lies a chain of stages, each taking the result of the previous: the **lexer** cuts the text into **tokens** (words of the language); the **parser** assembles tokens into a **tree** (AST, abstract syntax tree) reflecting structure; **analysis** checks meaning (names, types); **code generation** turns the tree into **bytecode** (virtual machine instructions) or machine code; a **virtual machine** or the processor executes it. Almost any system combines approaches: CPython compiles to bytecode and interprets it, and Java adds a **JIT** (just-in-time compilation of hot sections into machine code on the fly).

```mermaid
flowchart LR
  S["source text"] --> L["lexer<br/>tokens"] --> P["parser<br/>AST"] --> A["analysis<br/>names, types"] --> G["generation<br/>bytecode"] --> V["virtual<br/>machine"]
```

## Preparation

CPython 3.12 or newer is needed (the output is shown for 3.13); the example runs with `python app.py` and needs no libraries. The `dis` output changes between versions.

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

## A scenario: the pipeline of real CPython on one line

The expression `total = price * 3 + 2` passes through four stages of the standard CPython 3.13 interpreter, and the script shows the result of each: tokens (`tokenize`), the abstract syntax tree (`ast`), bytecode (`dis`) and execution in the virtual machine (`exec`). Then three erroneous lines show at which stage each is detected.

`app.py`:

```python
import ast
import dis
import io
import tokenize

source = "total = price * 3 + 2"

# Stage 1: lexing -> tokens
tokens = [t.string for t in tokenize.generate_tokens(io.StringIO(source).readline) if t.string.strip()]
print("tokens:", tokens)

# Stage 2: parsing -> abstract syntax tree
tree = ast.parse(source)
print(ast.dump(tree.body[0], indent=2))

# Stage 3: code generation -> bytecode of the virtual machine
code = compile(tree, "<demo>", "exec")
dis.dis(code)

# Stage 4: execution in the virtual machine
namespace = {"price": 5}
exec(code, namespace)
print("total =", namespace["total"])

# Where an error appears tells which stage found it
for text in ("total = price * ", "total = missing + 1", "total = 1 / 0"):
    try:
        exec(compile(text, "<demo>", "exec"), {})
    except Exception as error:
        print(f"{text!r:24} -> {type(error).__name__}: {error}")
```

```text
tokens: ['total', '=', 'price', '*', '3', '+', '2']
Assign(
  targets=[
    Name(id='total', ctx=Store())],
  value=BinOp(
    left=BinOp(
      left=Name(id='price', ctx=Load()),
      op=Mult(),
      right=Constant(value=3)),
    op=Add(),
    right=Constant(value=2)))
  0           RESUME                   0

  1           LOAD_NAME                0 (price)
              LOAD_CONST               0 (3)
              BINARY_OP                5 (*)
              LOAD_CONST               1 (2)
              BINARY_OP                0 (+)
              STORE_NAME               1 (total)
              RETURN_CONST             2 (None)
total = 17
'total = price * '       -> SyntaxError: invalid syntax (<demo>, line 1)
'total = missing + 1'    -> NameError: name 'missing' is not defined
'total = 1 / 0'          -> ZeroDivisionError: division by zero
```

### Walkthrough

- The lexer split the line into 7 tokens: `total`, `=`, `price`, `*`, `3`, `+`, `2`. The spaces disappeared and each token got a type (a name, an operator, a number). From here the program is a sequence of tokens, not text.
- The tree `Assign(targets=[Name('total')], value=BinOp(BinOp(price * 3) + 2))` shows precedence: multiplication is nested inside addition because it binds tighter. There were no brackets in the text; the structure comes from the grammar.
- Bytecode is a linear list of instructions of a stack machine: `LOAD_NAME price`, `LOAD_CONST 3`, `BINARY_OP *`, `LOAD_CONST 2`, `BINARY_OP +`, `STORE_NAME total`. The tree has been “straightened” into the order of evaluation: both operands are pushed onto the stack, then the operation pops them and pushes the result. Instruction numbers and names depend on the CPython version; the idea does not change.
- The result `total = 17` for `price = 5`: `5 * 3 + 2`.
- A syntax error (`price * ` with no right operand) is found at `compile`, before anything is executed: this is the parsing stage. A `NameError` on an unknown name and a `ZeroDivisionError` appear only during execution: the compiler does not know values. The text of an error shows which stage it belongs to.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| quick iterations, scripts, a REPL | an interpreter (Python, JavaScript) | compilation with a long build |
| maximum speed and small memory | AOT compilation to machine code (Rust, Go, C) | an interpreter |
| portability between platforms | bytecode and a virtual machine (Java, C#) | machine code for each platform |
| a language on top of an existing platform | a transpiler (TypeScript → JavaScript) | your own machine-code generator |
| embedding a rule language into a product | a small tree interpreter | a full compiler |
| running user code safely | an interpreter with limits, a sandbox | `eval` in the main process |

Comparison with analogues: [Python](../../../python/overview.en.md) is an interpreter over bytecode; [Go](../../../golang/overview.en.md) and [Rust](../../../rust/overview.en.md) are compiled ahead of time (AOT) into machine code; [C#](../../../csharp/overview.en.md) and Java into bytecode with a JIT; [TypeScript](../../../typescript/overview.en.md) is translated into JavaScript. Compared by criteria: startup time (an interpreter starts faster), steady-state speed (AOT and JIT are faster), portability (bytecode wins), error diagnostics (compilation catches some errors before running). The theoretical foundations — automata and grammars in the [theory of computation](../../../theory-of-computation/modules/07-context-free-languages/overview.en.md); executing machine code — [computer architecture](../../../computer-architecture/overview.en.md).

## Try it yourself

1. Replace the source line with `total = price * (3 + 2)`. How do the tree and bytecode change?
2. Pass `exec` a namespace without `price`. At which stage does the error occur?
3. Add the line `total = price *` (without a trailing space) to the list of errors. Does the error type change?

<details>
<summary>Answers</summary>

1. The tree gets a nested `BinOp(3 + 2)` inside the multiplication, but in bytecode instead of two `LOAD_CONST` and an addition there is one constant `5`: the compiler computed `3 + 2` in advance (constant folding). The result is `LOAD_NAME price; LOAD_CONST 5; BINARY_OP *; STORE_NAME total`.
2. A `NameError` occurs during execution, not at `compile`: compilation would succeed because the syntax is correct. Names are checked when the virtual machine reaches `LOAD_NAME`.
3. The type does not change: it stays `SyntaxError`. A trailing space does not affect parsing, and the expression breaks off after `*` either way. The error is found at the parser stage and reports a position.

</details>

## Summary

- The pipeline: lexer → parser → analysis → code generation → execution; each stage takes the result of the previous.
- A compiler translates a program, an interpreter executes it; in practice systems combine both roles (bytecode, JIT).
- The AST reflects the program structure and operator precedence; bytecode is the linear order of their execution.
- Syntax errors are found before running, errors of values and names during execution.
- The choice between an interpreter, AOT and JIT is a compromise between startup speed, running speed and portability.

**Next:** how the lexer turns a stream of characters into tokens is in [module 02](../02-lexing/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md), [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: the ast module](https://docs.python.org/3/library/ast.html)
- [Python: the tokenize module](https://docs.python.org/3/library/tokenize.html)
- [Python: the built-in compile function](https://docs.python.org/3/library/functions.html#compile)
