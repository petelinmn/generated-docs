---
title: "The compiler pipeline and interpreters: advanced theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 01-pipeline-and-interpreters
part: 2
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# The compiler pipeline and interpreters: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Setup

The examples use the mini language code from the [basics](basics.en.md):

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

## Execution models

| Model | Idea | Examples |
|---|---|---|
| Tree-walking interpreter | walks the AST on every run | toy languages, early versions of Ruby |
| Bytecode + virtual machine | compiles to a compact instruction set and executes it in a loop | CPython, Lua |
| AOT compilation | translates to machine code before running | C, C++, Rust, Go |
| JIT compilation | compiles hot spots to machine code while running | JVM, .NET, JavaScript engines |
| Transpilation | translates to another high-level language | TypeScript → JavaScript |

Real systems combine them: the JVM and .NET compile source text to an intermediate bytecode (IL), and then the runtime interprets it and/or compiles it with a JIT; .NET also supports AOT ([the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)). More about bytecode is in the module `06-bytecode-and-vm`, about JIT in `10-jit`.

## Transpilation

A transpiler is a compiler that outputs source code in another language. The same AST from `mini_lib`, but the output is a Python expression:

```python
def to_python(node):
    """A transpiler: the same AST, but the output is source code of another language."""
    if node[0] == "num":
        return str(node[1])
    if node[0] == "neg":
        return f"(-{to_python(node[1])})"
    op = "//" if node[1] == "/" else node[1]       # the toy language divides integers
    return f"({to_python(node[2])} {op} {to_python(node[3])})"


tree = parse(lex("2 + 3 * (4 - 1)"))
source = to_python(tree)
print(source)
print(eval(source))
```

```text
(2 + (3 * (4 - 1)))
11
```

The result `11` was obtained by Python itself. All parentheses are placed explicitly to preserve the tree structure regardless of the target language's precedence. Problems of transpilation: differences in semantics (in the example division is integer, and Python needs `//` for it), mapping errors back to the source text (source maps are needed) and readability of the output.

## Front end and back end

The pipeline is divided into two parts with a shared intermediate representation (IR) between them. The front end depends on the language (lexer, parser, types), the back end on the target machine (instruction selection, registers). This lets `N` languages × `M` architectures be built from `N+M` components rather than `N×M`: this is how LLVM is organised (module `08-code-generation`).

## Errors: where and how they are found

Three different phases produce three kinds of errors:

```python
import ast

for source in ["x = ", "x = undefined_name + 1", "x = 1 / 0"]:
    try:
        tree = ast.parse(source)                    # phase 1: syntax
    except SyntaxError:
        print(f"{source!r:28} -> SyntaxError, found before running anything")
        continue
    try:
        exec(compile(tree, "<demo>", "exec"), {})   # phase 2: execution
    except Exception as error:
        print(f"{source!r:28} -> {type(error).__name__} at run time")
```

```text
'x = '                       -> SyntaxError, found before running anything
'x = undefined_name + 1'     -> NameError at run time
'x = 1 / 0'                  -> ZeroDivisionError at run time
```

The syntax error is found during parsing, before any code runs. Name errors and division by zero in Python show up only at run time. In statically typed languages many of them move into semantic analysis ([types](../05-semantic-analysis-and-types/overview.en.md)).

A good compiler reports a position (line and column), shows a fragment of the code and does not stop at the first error but recovers and continues parsing to show several errors at once.

## Best practices

- Make the stages pure "input → output" functions: they are easier to test separately.
- Keep positions in tokens and AST nodes so that error messages are precise.
- Separate the parse tree from the AST: the grammar needs the former, while later stages need only the essence of the program.
- Start with a tree-walking interpreter: it shows the language's semantics; add bytecode and a JIT when the performance task is clear.
- Test the pipeline on a table "source text → expected result or error".

## Common mistakes

- ❌ One "big" pass where lexer, parser and execution are mixed → ✅ separate the stages.
- ❌ Throwing away token positions → ✅ keep line and column.
- ❌ Optimising before the language works → ✅ correctness first.
- ❌ A transpiler that emits code without parentheses and relies on the target language's precedence → ✅ put parentheses explicitly.

## Comparison with other technologies

- Parser generators (ANTLR, yacc/bison, PEG libraries) build a parser from a grammar description; hand-written recursive descent (module `03-parsing`) is easier to debug and gives better error messages.
- Ready-made language infrastructures (Roslyn for C#, LLVM, the `ast` and `dis` modules in Python) provide ready stages that can be used to analyse and transform code.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md), [assembly and calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [Crafting Interpreters: A Map of the Territory](https://craftinginterpreters.com/a-map-of-the-territory.html)
- [LLVM: The Architecture of Open Source Applications](https://aosabook.org/en/v1/llvm.html)
- [Python: dis](https://docs.python.org/3/library/dis.html)
