---
title: "Bytecode and a Virtual Machine: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 06-bytecode-and-vm
part: 2
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Bytecode and a Virtual Machine: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [parsing](../03-parsing/basics.en.md), [tree-walking interpreter](../04-tree-walking-interpreter/basics.en.md) · **Time:** ~2 h

## Setup

The compiler works on the tree from the [parser](../03-parsing/basics.en.md). The lexer and the parser are taken from there unchanged:

<details>
<summary>Lexer (module 02)</summary>

```python
import re
from typing import NamedTuple


class Token(NamedTuple):
    kind: str
    text: str
    line: int
    col: int


class LexError(Exception):
    pass


KEYWORDS = {"let", "if", "else", "while", "print"}
TOKEN_SPEC = [                                   # the ORDER matters: the first alternative that matches wins
    ("NUMBER", r"\d+(?:\.\d+)?"),
    ("STRING", r'"(?:[^"\\\n]|\\.)*"'),
    ("BADSTRING", r'"[^"\n]*'),                  # an opening quote without a closing one
    ("IDENT", r"[A-Za-z_]\w*"),
    ("OP", r"==|!=|<=|>=|[-+*/%<>=!(){},;]"),    # two-character operators before one-character ones
    ("COMMENT", r"#[^\n]*"),
    ("NEWLINE", r"\n"),
    ("SKIP", r"[ \t\r]+"),
    ("MISMATCH", r"."),
]
MASTER = re.compile("|".join(f"(?P<{name}>{pattern})" for name, pattern in TOKEN_SPEC))


def tokenize(source):
    """Generate tokens lazily, tracking line and column (both start at 1)."""
    line, line_start = 1, 0
    for match in MASTER.finditer(source):
        kind, text = match.lastgroup, match.group()
        col = match.start() - line_start + 1
        if kind == "NEWLINE":
            line, line_start = line + 1, match.end()
            continue
        if kind in ("SKIP", "COMMENT"):
            continue                              # whitespace and comments never reach the parser
        if kind == "BADSTRING":
            raise LexError(f"{line}:{col}: unterminated string")
        if kind == "MISMATCH":
            raise LexError(f"{line}:{col}: unexpected character {text!r}")
        if kind == "IDENT" and text in KEYWORDS:
            kind = "KEYWORD"
        yield Token(kind, text, line, col)
    yield Token("EOF", "", line, len(source) - line_start + 1)
```

</details>

<details>
<summary>Parser (module 03)</summary>

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class Num:
    value: object


@dataclass(frozen=True)
class Str:
    value: str


@dataclass(frozen=True)
class Var:
    name: str


@dataclass(frozen=True)
class Unary:
    op: str
    operand: object


@dataclass(frozen=True)
class Binary:
    op: str
    left: object
    right: object


@dataclass(frozen=True)
class Call:
    func: str
    args: tuple


@dataclass(frozen=True)
class Let:
    name: str
    value: object


@dataclass(frozen=True)
class Assign:
    name: str
    value: object


@dataclass(frozen=True)
class Print:
    value: object


@dataclass(frozen=True)
class If:
    cond: object
    then: tuple
    otherwise: tuple


@dataclass(frozen=True)
class While:
    cond: object
    body: tuple


class ParseError(Exception):
    pass


PRECEDENCE = {"==": 1, "!=": 1, "<": 1, ">": 1, "<=": 1, ">=": 1, "+": 2, "-": 2, "*": 3, "/": 3, "%": 3}
STATEMENT_START = {"let", "print", "if", "while"}


class Parser:
    """Recursive descent for statements, precedence climbing for expressions."""

    def __init__(self, source):
        self.tokens = list(tokenize(source))
        self.pos = 0

    @property
    def tok(self):
        return self.tokens[self.pos]

    def advance(self):
        token = self.tok
        if token.kind != "EOF":
            self.pos += 1
        return token

    def check(self, text):
        return self.tok.kind in ("OP", "KEYWORD") and self.tok.text == text

    def match(self, text):
        if self.check(text):
            return self.advance()
        return None

    def error(self, message):
        token = self.tok
        found = "end of input" if token.kind == "EOF" else repr(token.text)
        raise ParseError(f"{token.line}:{token.col}: {message} but found {found}")

    def expect(self, text):
        if not self.check(text):
            self.error(f"expected {text!r}")
        return self.advance()

    # ----- expressions -----
    def expression(self, min_prec=1):
        left = self.unary()
        while self.tok.kind == "OP" and PRECEDENCE.get(self.tok.text, 0) >= min_prec:
            op = self.advance().text
            right = self.expression(PRECEDENCE[op] + 1)      # +1 makes the operator left-associative
            left = Binary(op, left, right)
        return left

    def unary(self):
        if self.check("-") or self.check("!"):
            op = self.advance().text
            return Unary(op, self.unary())
        return self.primary()

    def primary(self):
        token = self.tok
        if token.kind == "NUMBER":
            self.advance()
            return Num(float(token.text) if "." in token.text else int(token.text))
        if token.kind == "STRING":
            self.advance()
            return Str(token.text[1:-1])
        if token.kind == "IDENT":
            self.advance()
            if self.match("("):
                args = []
                if not self.check(")"):
                    args.append(self.expression())
                    while self.match(","):
                        args.append(self.expression())
                self.expect(")")
                return Call(token.text, tuple(args))
            return Var(token.text)
        if self.match("("):
            inner = self.expression()
            self.expect(")")
            return inner
        self.error("expected an expression")

    # ----- statements -----
    def statement(self):
        if self.match("let"):
            name = self.name()
            self.expect("=")
            value = self.expression()
            self.expect(";")
            return Let(name, value)
        if self.match("print"):
            value = self.expression()
            self.expect(";")
            return Print(value)
        if self.match("if"):
            cond, then = self.expression(), self.block()
            return If(cond, then, self.block() if self.match("else") else ())
        if self.match("while"):
            cond = self.expression()
            return While(cond, self.block())
        if self.tok.kind == "IDENT" and self.tokens[self.pos + 1].text == "=":
            name = self.advance().text
            self.advance()
            value = self.expression()
            self.expect(";")
            return Assign(name, value)
        self.error("expected a statement")

    def name(self):
        if self.tok.kind != "IDENT":
            self.error("expected a name")
        return self.advance().text

    def block(self):
        self.expect("{")
        statements = []
        while not self.check("}") and self.tok.kind != "EOF":
            statements.append(self.statement())
        self.expect("}")
        return tuple(statements)

    def program(self, recover=False):
        statements, errors = [], []
        while self.tok.kind != "EOF":
            start = self.pos
            try:
                statements.append(self.statement())
            except ParseError as error:
                if not recover:
                    raise
                errors.append(str(error))
                self.synchronize(start)
        return (tuple(statements), errors) if recover else tuple(statements)

    def synchronize(self, start):
        """Panic mode: skip tokens until a statement boundary so that parsing can go on."""
        while self.tok.kind != "EOF":
            if self.check(";"):
                self.advance()
                return
            if self.tok.text in STATEMENT_START and self.pos > start:
                return
            self.advance()


def parse_expression(source):
    parser = Parser(source)
    expression = parser.expression()
    if parser.tok.kind != "EOF":
        parser.error("expected the end of the expression")
    return expression


def parse_program(source, recover=False):
    return Parser(source).program(recover)


def sexp(node):
    """A compact S-expression view of an AST, for printing."""
    if isinstance(node, tuple):
        return " ".join(sexp(n) for n in node)
    if isinstance(node, (Num, Str)):
        return repr(node.value)
    if isinstance(node, Var):
        return node.name
    if isinstance(node, Unary):
        return f"({node.op} {sexp(node.operand)})"
    if isinstance(node, Binary):
        return f"({node.op} {sexp(node.left)} {sexp(node.right)})"
    if isinstance(node, Call):
        return "(" + " ".join(["call", node.func] + [sexp(a) for a in node.args]) + ")"
    if isinstance(node, Let):
        return f"(let {node.name} {sexp(node.value)})"
    if isinstance(node, Assign):
        return f"(set {node.name} {sexp(node.value)})"
    if isinstance(node, Print):
        return f"(print {sexp(node.value)})"
    if isinstance(node, If):
        def group(tag, statements):
            return f"({tag} {sexp(statements)})" if statements else f"({tag})"
        return f"(if {sexp(node.cond)} {group('then', node.then)} {group('else', node.otherwise)})"
    if isinstance(node, While):
        return f"(while {sexp(node.cond)} {sexp(node.body)})"
    raise TypeError(node)
```

</details>

## From a tree to flat code

A tree-walking interpreter calls a function for every node. A bytecode compiler does the work once: it walks the tree and writes **instructions** into a list. Then the VM executes them in order, with no recursion. Each instruction is a pair `(opcode, argument)`.

## The stack machine

In a stack machine instructions have no explicit operands: they are taken from the **stack**.

| Instruction | Action |
|---|---|
| `PUSH c` | push the constant `c` |
| `LOAD n` | push the value of the variable in slot `n` |
| `STORE n` | pop a value and write it to slot `n` |
| `ADD`, `SUB`, `MUL`, `DIV`, `MOD` | pop two numbers, push the result |
| `LT`, `GT`, `LE`, `GE`, `EQ`, `NE` | pop two values, push `true` or `false` |
| `NEG`, `NOT` | replace the top of the stack |
| `PRINT` | pop a value and add it to the output |
| `JUMP a` | jump to instruction `a` |
| `JUMP_IF_FALSE a` | pop a value; if it is false, jump to `a` |
| `CALL (name, n)` | call a built-in function with `n` arguments |
| `HALT` | stop |

An expression is compiled by the walk "left operand, right operand, operation" — this gives postfix order. Variables get **slot numbers** at compile time, so names are not needed at run time.

## The compiler and the virtual machine

```python
class CompileError(Exception):
    pass


class VMError(Exception):
    pass


BINARY = {"+": "ADD", "-": "SUB", "*": "MUL", "/": "DIV", "%": "MOD",
          "<": "LT", ">": "GT", "<=": "LE", ">=": "GE", "==": "EQ", "!=": "NE"}
BUILTINS = {"abs": (1, abs), "max": (2, max), "min": (2, min), "len": (1, len)}


class Compiler:
    """AST -> flat list of (opcode, argument) for a stack machine. Variables become numbered slots."""

    def __init__(self):
        self.code = []
        self.scopes = [{}]
        self.slot_count = 0

    def emit(self, op, arg=None):
        self.code.append((op, arg))
        return len(self.code) - 1

    def patch(self, index, target):                          # back-patch a jump whose target was unknown
        self.code[index] = (self.code[index][0], target)

    def declare(self, name):
        if name in self.scopes[-1]:
            raise CompileError(f"'{name}' is already declared in this scope")
        self.scopes[-1][name] = self.slot_count
        self.slot_count += 1
        return self.scopes[-1][name]

    def resolve(self, name):
        for scope in reversed(self.scopes):
            if name in scope:
                return scope[name]
        raise CompileError(f"undefined variable '{name}'")

    def compile_program(self, statements):
        for statement in statements:
            self.statement(statement)
        self.emit("HALT")
        return self.code

    def block(self, statements):
        self.scopes.append({})
        for statement in statements:
            self.statement(statement)
        self.scopes.pop()

    def statement(self, node):
        kind = type(node).__name__
        if kind == "Let":
            self.expression(node.value)                      # compile the value before declaring the name
            self.emit("STORE", self.declare(node.name))
        elif kind == "Assign":
            self.expression(node.value)
            self.emit("STORE", self.resolve(node.name))
        elif kind == "Print":
            self.expression(node.value)
            self.emit("PRINT")
        elif kind == "If":
            self.expression(node.cond)
            skip_then = self.emit("JUMP_IF_FALSE", None)
            self.block(node.then)
            if node.otherwise:
                skip_else = self.emit("JUMP", None)
                self.patch(skip_then, len(self.code))
                self.block(node.otherwise)
                self.patch(skip_else, len(self.code))
            else:
                self.patch(skip_then, len(self.code))
        elif kind == "While":
            start = len(self.code)
            self.expression(node.cond)
            leave = self.emit("JUMP_IF_FALSE", None)
            self.block(node.body)
            self.emit("JUMP", start)
            self.patch(leave, len(self.code))

    def expression(self, node):
        kind = type(node).__name__
        if kind in ("Num", "Str"):
            self.emit("PUSH", node.value)
        elif kind == "Var":
            self.emit("LOAD", self.resolve(node.name))
        elif kind == "Unary":
            self.expression(node.operand)
            self.emit("NEG" if node.op == "-" else "NOT")
        elif kind == "Binary":
            self.expression(node.left)
            self.expression(node.right)
            self.emit(BINARY[node.op])
        elif kind == "Call":
            if node.func not in BUILTINS or len(node.args) != BUILTINS[node.func][0]:
                raise CompileError(f"bad call to '{node.func}'")
            for arg in node.args:
                self.expression(arg)
            self.emit("CALL", (node.func, len(node.args)))


def compile_source(source):
    return Compiler().compile_program(parse_program(source))


def disassemble(code):
    return "\n".join(f"{i:04d} {op:<14}{'' if arg is None else repr(arg)}".rstrip() for i, (op, arg) in enumerate(code))


def show(value):
    return {True: "true", False: "false"}.get(value, str(value)) if isinstance(value, bool) else str(value)


ARITHMETIC = {"ADD": lambda a, b: a + b, "SUB": lambda a, b: a - b, "MUL": lambda a, b: a * b,
              "LT": lambda a, b: a < b, "GT": lambda a, b: a > b, "LE": lambda a, b: a <= b,
              "GE": lambda a, b: a >= b, "EQ": lambda a, b: a == b, "NE": lambda a, b: a != b}


def run(code, max_steps=100_000):
    stack, slots, output, ip, steps = [], {}, [], 0, 0
    while True:
        op, arg = code[ip]
        ip += 1
        steps += 1
        if steps > max_steps:
            raise VMError("step limit exceeded")
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(slots[arg])
        elif op == "STORE":
            slots[arg] = stack.pop()
        elif op == "PRINT":
            output.append(show(stack.pop()))
        elif op in ARITHMETIC:
            right, left = stack.pop(), stack.pop()
            try:
                stack.append(ARITHMETIC[op](left, right))
            except TypeError:
                raise VMError(f"bad operands for {op}") from None
        elif op in ("DIV", "MOD"):
            right, left = stack.pop(), stack.pop()
            if right == 0:
                raise VMError("division by zero")
            stack.append(left % right if op == "MOD" else left // right if left % right == 0 else left / right)
        elif op == "NEG":
            stack.append(-stack.pop())
        elif op == "NOT":
            stack.append(not stack.pop())
        elif op == "JUMP":
            ip = arg
        elif op == "JUMP_IF_FALSE":
            if not stack.pop():
                ip = arg
        elif op == "CALL":
            name, count = arg
            arguments = stack[len(stack) - count:]
            del stack[len(stack) - count:]
            stack.append(BUILTINS[name][1](*arguments))
        elif op == "HALT":
            return output
        else:
            raise VMError(f"unknown opcode {op}")
```

What matters here:

- `emit` appends an instruction and returns its index; `patch` later fills in the jump address (**back-patching**).
- `declare` and `resolve` are a symbol table with scopes (as in [semantic analysis](../05-semantic-analysis-and-types/basics.en.md)): a name is replaced by a slot number.
- In `Let` the value is compiled **before** the name is declared: this way `let x = x + 1` in a block refers to the outer `x`.
- `If` and `While` use `JUMP_IF_FALSE` with an unknown address, filled in after the body is compiled.
- `run` is the "fetch, execute" loop: `ip` points to the next instruction, and jumps simply change `ip`.
- Run-time errors (`VMError`) and compile-time errors (`CompileError`) are separate: unknown names are found before running.

## Expressions and variables

```python
code = compile_source("let x = 2; let y = x * 3 + 1; print y; print x < y;")
print(disassemble(code))
print(run(code))
```

```text
0000 PUSH          2
0001 STORE         0
0002 LOAD          0
0003 PUSH          3
0004 MUL
0005 PUSH          1
0006 ADD
0007 STORE         1
0008 LOAD          1
0009 PRINT
0010 LOAD          0
0011 LOAD          1
0012 LT
0013 PRINT
0014 HALT
['7', 'true']
```

On the left is the instruction address. `x * 3 + 1` became `LOAD 0`, `PUSH 3`, `MUL`, `PUSH 1`, `ADD`: postfix order. Slots 0 and 1 are `x` and `y`; there are no names in the code.

## Conditions

```python
code = compile_source('let n = 7; if n % 2 == 0 { print "even"; } else { print "odd"; }')
print(disassemble(code))
print(run(code))
```

```text
0000 PUSH          7
0001 STORE         0
0002 LOAD          0
0003 PUSH          2
0004 MOD
0005 PUSH          0
0006 EQ
0007 JUMP_IF_FALSE 11
0008 PUSH          'even'
0009 PRINT
0010 JUMP          13
0011 PUSH          'odd'
0012 PRINT
0013 HALT
['odd']
```

`JUMP_IF_FALSE 11` skips the `then` branch to the `else` branch when the condition is false; at the end of `then` an unconditional `JUMP 13` goes around `else`. These addresses are unknown when the instruction is generated, so `patch` fills them in.

## Loops

```python
code = compile_source("let i = 1; let total = 0; while i <= 4 { total = total + i * 2; i = i + 1; } print total;")
print(disassemble(code))
print(run(code))
```

```text
0000 PUSH          1
0001 STORE         0
0002 PUSH          0
0003 STORE         1
0004 LOAD          0
0005 PUSH          4
0006 LE
0007 JUMP_IF_FALSE 19
0008 LOAD          1
0009 LOAD          0
0010 PUSH          2
0011 MUL
0012 ADD
0013 STORE         1
0014 LOAD          0
0015 PUSH          1
0016 ADD
0017 STORE         0
0018 JUMP          4
0019 LOAD          1
0020 PRINT
0021 HALT
['20']
```

A loop is a `JUMP` backwards to the start of the condition check (`JUMP 4`) and a `JUMP_IF_FALSE 19` to leave. The `while` structure of the tree is gone: only jumps remain.

## Errors

```python
for source in ["print y;", "let a = 1; let a = 2;", "print foo(1);"]:
    try:
        compile_source(source)
    except CompileError as error:
        print("compile:", error)
for source in ["print 1 / 0;", 'print "a" - 1;', "while 1 { }"]:
    try:
        run(compile_source(source), max_steps=1000)
    except VMError as error:
        print("run:", error)
```

```text
compile: undefined variable 'y'
compile: 'a' is already declared in this scope
compile: bad call to 'foo'
run: division by zero
run: bad operands for SUB
run: step limit exceeded
```

An unknown name, a duplicate declaration and a bad call are found at compile time, division by zero and wrong types at run time, and the infinite loop is stopped by the step counter.

## Common beginner mistakes

- ❌ Mixing up the operand order of `SUB` and `DIV` → ✅ the right operand is popped first.
- ❌ Forgetting the forward jump address → ✅ `patch` after compiling the body.
- ❌ An expression statement leaves a value on the stack → ✅ discard the unused value (see the [expert theory](expert.en.md)).
- ❌ Keeping variable names in bytecode → ✅ slots computed at compile time.
- ❌ Not limiting the number of steps → ✅ a counter against hangs.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Tree-walking interpreter](../04-tree-walking-interpreter/basics.en.md), [semantic analysis](../05-semantic-analysis-and-types/basics.en.md)

## Sources

- [Crafting Interpreters: A Virtual Machine](https://craftinginterpreters.com/a-virtual-machine.html)
- [Crafting Interpreters: Compiling Expressions](https://craftinginterpreters.com/compiling-expressions.html)
- [Crafting Interpreters: Jumping Back and Forth](https://craftinginterpreters.com/jumping-back-and-forth.html)
- [Python: the dis module](https://docs.python.org/3/library/dis.html)
