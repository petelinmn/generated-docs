---
title: "The compiler pipeline and interpreters: expert theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 01-pipeline-and-interpreters
part: 3
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# The compiler pipeline and interpreters: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Setup

The gotcha examples use the mini language from the [basics](basics.en.md):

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

## Reference

### Pipeline terms

| Term | Meaning |
|---|---|
| Token | the smallest meaningful unit of text: a type and a value (and a position) |
| Lexeme | the concrete string a token was made from (`42`, `+`) |
| Parse tree | a tree that exactly reflects the application of grammar rules, including parentheses and punctuation |
| AST | a simplified tree: only the essence of the program |
| IR (intermediate representation) | the form of the program between front end and back end: control-flow graph, SSA, three-address code |
| Bytecode | a compact instruction set for a virtual machine |
| Front end / back end | the part that depends on the language / on the target machine |
| Bootstrapping, self-hosting | a compiler for a language written in that language itself |
| Cross-compilation | building on one platform for another |

### Implementations (per the projects' documentation)

| System | How it executes a program |
|---|---|
| CPython | compiles to bytecode and executes it in a virtual machine; bytecode is cached in `.pyc` files |
| Java (JVM) | `javac` compiles to bytecode; the JVM interprets it and compiles hot spots (JIT) |
| .NET | the compiler produces IL; the runtime compiles it with a JIT, ahead-of-time pre-compilation (ReadyToRun) and AOT are possible |
| C, C++, Rust, Go | AOT compilation to machine code |
| JavaScript (V8) | an interpreter and optimising JIT compilers at several tiers |
| TypeScript | transpilation to JavaScript |

> ⚠️ Check: Version details — the JIT tiers in V8, the experimental JIT in CPython 3.13, the IL format and AOT modes in .NET — were not run in this material and were checked only against general documentation; confirm them in the documentation of the version you need.

### Kinds of text analysis

| Approach | Description | When |
|---|---|---|
| Recursive descent | a function per grammar rule | hand-written parser, clear errors |
| Pratt parser | recursive descent with an operator precedence table | expressions |
| LL/LR generators (ANTLR, yacc/bison) | the parser is built from a grammar | large grammars |
| PEG | ordered choice of alternatives | compact grammars |

## Internals

**Order and nesting.** The expression grammar is split into levels by precedence: each level calls the next, "tighter" one. A `while` loop inside a level creates **left associativity** (`10 - 4 - 3` = `(10 - 4) - 3`), recursion to the right creates right associativity (for example, exponentiation).

**Postfix traversal.** Compiling an AST into stack bytecode is a walk "operands first, then the operation". So an expression becomes a flat list without parentheses, and a stack is enough for the virtual machine.

**What is lost along the way.** The lexer discards whitespace and comments, the parser discards parentheses and punctuation, and positions are stored separately so that error messages stay precise. The optimiser may reorder and delete code, so for debugging tables are kept that map machine code to source lines.

**Self-hosting.** A compiler written in its own language needs an initial compiler ("bootstrap"): the first version is built by another tool, and after that the language builds itself.

## Gotchas

### 1. Left and right associativity

```python
tree = parse(lex("10 - 4 - 3"))
print(tree)
print(evaluate(tree), "(left-associative: (10 - 4) - 3);", "right-associative would give", 10 - (4 - 3))
```

```text
('bin', '-', ('bin', '-', ('num', 10), ('num', 4)), ('num', 3))
3 (left-associative: (10 - 4) - 3); right-associative would give 9
```

A parser with a loop gives left associativity: `10 - 4 - 3` equals 3. Recursion "to the right" would give 9, which is wrong for subtraction.

### 2. Three kinds of errors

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

The same "error in the program" is detected at different moments, determined by the pipeline stage and not by severity.

### 3. Division semantics

```python
import math

print("toy language, -7 / 2 =", evaluate(parse(lex("0 - 7 / 2"))), "and (0 - 7) / 2 =", evaluate(parse(lex("(0 - 7) / 2"))))
print("floor division:", -7 // 2, "| truncation toward zero, as in C:", math.trunc(-7 / 2))
```

```text
toy language, -7 / 2 = -3 and (0 - 7) / 2 = -4
floor division: -4 | truncation toward zero, as in C: -3
```

Integer division of negative numbers depends on the language: Python rounds down (`//`), C truncates toward zero. The mini language inherited Python's behaviour, so `(0 - 7) / 2` equals `-4`. The semantics of operations must be fixed in the language specification.

### 4. Analysis on every run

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

If source text is parsed again and again, it is wasteful: compiling once and running repeatedly removes the overhead.

### 5. Bytecode depends on the version

The instruction set and the `.pyc` format change between CPython versions, so bytecode must not be treated as a stable interface. For the JVM and IL this holds only in the sense of extensions: their format is versioned and fixed by a specification.

### 6. A "fast compiler" ≠ "fast code"

Fast execution comes from complex optimisation that slows compilation down; JIT and AOT pick different points of this trade-off.

## Trade-offs and alternatives

- **A tree-walking interpreter:** the simplest but slower; good for a prototype and small languages.
- **Bytecode:** faster and more compact but needs a compiler and a virtual machine.
- **AOT:** fast start and predictable speed but no optimisation based on the real run profile.
- **JIT:** optimisation based on actual behaviour but warm-up, memory use and implementation complexity.
- **Transpilation:** reuses the mature runtime of the target language but inherits its limitations and complicates debugging.

## Interview questions

<details>
<summary>1. How does a compiler differ from an interpreter?</summary>

A compiler translates a program into another representation that is run separately; an interpreter executes the program at once. In practice the approaches are combined (bytecode, JIT). See the [basics](basics.en.md).
</details>

<details>
<summary>2. Name the pipeline stages.</summary>

Lexical analysis, syntactic analysis (AST), semantic analysis, intermediate representation and optimisations, code generation, execution.
</details>

<details>
<summary>3. What is an AST and how does it differ from a parse tree?</summary>

An AST stores only the essence of the program (operations and values), while a parse tree holds the full structure of grammar rule applications with parentheses and punctuation.
</details>

<details>
<summary>4. (Trick) Python is an interpreted language. Does that mean there is no compilation?</summary>

No. CPython compiles source text to bytecode and executes it in a virtual machine. "Interpreted" describes an implementation, not the language.
</details>

<details>
<summary>5. Where does operator precedence come from?</summary>

From the structure of the grammar and the parser: operators with higher precedence are parsed at a deeper level.
</details>

<details>
<summary>6. What is left associativity and how do you get it in recursive descent?</summary>

The expression `a - b - c` is read as `(a - b) - c`. In a parser it is a `while` loop that on each iteration builds a node with the accumulated left operand.
</details>

<details>
<summary>7. Why is bytecode needed?</summary>

It moves expensive parsing and analysis into a one-time compilation and makes execution a fast loop over a flat list of instructions; the code is portable between platforms that have the virtual machine.
</details>

<details>
<summary>8. How does AOT differ from JIT?</summary>

AOT compiles everything before running, JIT compiles hot spots during the run using the execution profile. AOT starts faster, JIT can optimise based on actual behaviour.
</details>

<details>
<summary>9. What is a transpiler?</summary>

A compiler whose output is source code in another high-level language, for example TypeScript to JavaScript.
</details>

<details>
<summary>10. Why split a compiler into a front end and a back end?</summary>

A shared intermediate representation allows combining `N` languages and `M` architectures by writing `N + M` components instead of `N × M` (this is how LLVM is organised).
</details>

<details>
<summary>11. (Trick) Is the statement `x = undefined_name` in Python a syntax error?</summary>

No. It is syntactically valid and parses; a `NameError` occurs only at run time.
</details>

<details>
<summary>12. What is compiler self-hosting?</summary>

A compiler written in the same language it compiles. The initial version is built by another tool.
</details>

<details>
<summary>13. Why keep positions of tokens and AST nodes?</summary>

So that error messages point to the exact place and so that a debugger can map executing code back to the source.
</details>

<details>
<summary>14. Why is evaluating expressions left to right without a grammar wrong?</summary>

It ignores precedence: `2 + 3 * 4` would give 20 instead of 14.
</details>

## Cheat sheet

- Pipeline: text → tokens → AST → checks → IR → code → execution.
- The front end depends on the language, the back end on the machine.
- Precedence and associativity are properties of the grammar/parser.
- Bytecode = compile once, run many times.
- AOT vs JIT: start and predictability against profile-based optimisation.
- Syntax errors come before running, the rest depend on the checking stage.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md), [exercises](exercises.en.md)
- [Context-free languages](../../../theory-of-computation/modules/07-context-free-languages/overview.en.md), [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: Data model and code objects](https://docs.python.org/3/reference/datamodel.html)
- [Python: Floor division](https://docs.python.org/3/reference/expressions.html#binary-arithmetic-operations)
- [LLVM Language Reference](https://llvm.org/docs/LangRef.html)
