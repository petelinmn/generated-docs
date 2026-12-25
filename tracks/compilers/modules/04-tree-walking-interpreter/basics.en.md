---
title: "Tree-Walking Interpreter: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 04-tree-walking-interpreter
part: 1
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Tree-Walking Interpreter: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [parsing](../03-parsing/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 03](../03-parsing/basics.en.md) built the program tree. Here this tree is executed directly: the interpreter walks the nodes and computes values. The prerequisite is parsing into a tree and recursion. By the end of the module the reader can:

- write a tree-based interpreter: expressions, variables, branching and loops;
- arrange environments (scopes) and explain closures;
- report runtime errors in terms of the language;
- protect the interpreter from an infinite loop and explain how tree walking loses to compilation.

## The model: reading a recipe step by step

A **tree-walking interpreter** executes a program by recursively evaluating AST nodes: a number gives a value, an addition evaluates both branches and adds the results, an `if` evaluates the condition and chooses a branch. The analogy is a cook who reads a recipe line by line and cooks at once, memorising nothing in advance. Variable values are stored in an **environment** — a table “name → value”; for nested scopes environments form a chain where a name lookup goes from the inner environment to the outer one. A **closure** is a function together with the environment in which it was created. Such an interpreter is the simplest way to bring a language to life, but each node is parsed anew on every execution, so it is slower than bytecode.

```mermaid
flowchart TD
  P["program (AST)"] --> E["evaluate(node, env)"]
  E -->|number| V["value"]
  E -->|name| L["lookup in the environment chain"]
  E -->|operation| R["evaluate both branches<br/>and apply"]
```

## Setup

The interpreter works on the tree from the [previous module](../03-parsing/basics.en.md). The lexer and the parser are taken from there unchanged:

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

## The idea

An interpreter is a pair of functions: `execute(statement, environment)` and `evaluate(expression, environment)`. The first performs an effect, the second returns a value. Each calls a handler chosen by the node type: `eval_Binary` for `Binary`, `exec_While` for `While`. This technique is called a **visitor** with dispatch by class name.

## Environments and scopes

Variables live in an **environment** — a dictionary with a link to the outer environment. Lookup goes from the inside out; assignment updates the nearest definition; `let` creates a new variable in the current environment, and a block `{ ... }` opens a new one. This gives scopes: an inner variable can **shadow** an outer one.

## The whole interpreter

```python
class RuntimeErr(Exception):
    pass

class Env:
    """One scope: a dict of variables plus a link to the enclosing scope."""

    def __init__(self, parent=None):
        self.vars = {}
        self.parent = parent

    def define(self, name, value):
        if name in self.vars:
            raise RuntimeErr(f"'{name}' is already declared in this scope")
        self.vars[name] = value

    def lookup(self, name):
        env = self
        while env is not None:
            if name in env.vars:
                return env
            env = env.parent
        raise RuntimeErr(f"undefined variable '{name}'")

    def get(self, name):
        return self.lookup(name).vars[name]

    def assign(self, name, value):
        self.lookup(name).vars[name] = value

BUILTINS = {"abs": (1, abs), "max": (2, max), "min": (2, min), "len": (1, len)}

def show(value):
    return {True: "true", False: "false"}.get(value, str(value)) if isinstance(value, bool) else str(value)

class Interpreter:
    def __init__(self, max_steps=100_000):
        self.globals = Env()
        self.output = []
        self.steps_left = max_steps

    def run(self, source):
        for statement in parse_program(source):
            self.execute(statement, self.globals)
        return self.output

    # ----- statements: dispatch on the node class name (visitor style) -----
    def execute(self, node, env):
        return getattr(self, "exec_" + type(node).__name__)(node, env)

    def exec_Let(self, node, env):
        env.define(node.name, self.evaluate(node.value, env))

    def exec_Assign(self, node, env):
        env.assign(node.name, self.evaluate(node.value, env))

    def exec_Print(self, node, env):
        self.output.append(show(self.evaluate(node.value, env)))

    def exec_If(self, node, env):
        branch = node.then if self.evaluate(node.cond, env) else node.otherwise
        self.block(branch, env)

    def exec_While(self, node, env):
        while self.evaluate(node.cond, env):
            self.steps_left -= 1
            if self.steps_left < 0:
                raise RuntimeErr("step limit exceeded (infinite loop?)")
            self.block(node.body, env)

    def block(self, statements, env):
        inner = Env(env)                                   # a block opens a new scope
        for statement in statements:
            self.execute(statement, inner)

    # ----- expressions -----
    def evaluate(self, node, env):
        return getattr(self, "eval_" + type(node).__name__)(node, env)

    def eval_Num(self, node, env):
        return node.value

    def eval_Str(self, node, env):
        return node.value

    def eval_Var(self, node, env):
        return env.get(node.name)

    def eval_Unary(self, node, env):
        value = self.evaluate(node.operand, env)
        if node.op == "!":
            return not value
        if isinstance(value, bool) or not isinstance(value, (int, float)):
            raise RuntimeErr("unary '-' needs a number")
        return -value

    def eval_Binary(self, node, env):
        left = self.evaluate(node.left, env)               # operands are evaluated left to right
        right = self.evaluate(node.right, env)
        return self.apply(node.op, left, right)

    def apply(self, op, left, right):
        if op in ("==", "!="):
            return (left == right) == (op == "==")
        both_numbers = all(isinstance(v, (int, float)) and not isinstance(v, bool) for v in (left, right))
        if op == "+" and isinstance(left, str) and isinstance(right, str):
            return left + right
        if not both_numbers:
            raise RuntimeErr(f"operator '{op}' needs two numbers (or two strings for '+')")
        if op == "/":
            if right == 0:
                raise RuntimeErr("division by zero")
            result = left / right
            return int(result) if isinstance(left, int) and isinstance(right, int) and result.is_integer() else result
        if op == "%" and right == 0:
            raise RuntimeErr("division by zero")
        return {"+": left + right, "-": left - right, "*": left * right,
                "<": left < right, ">": left > right, "<=": left <= right, ">=": left >= right,
                "%": left % right if right else None}[op]

    def eval_Call(self, node, env):
        if node.func not in BUILTINS:
            raise RuntimeErr(f"unknown function '{node.func}'")
        arity, function = BUILTINS[node.func]
        if len(node.args) != arity:
            raise RuntimeErr(f"{node.func}() takes {arity} argument(s), got {len(node.args)}")
        return function(*[self.evaluate(arg, env) for arg in node.args])

def run(source, **options):
    return Interpreter(**options).run(source)
```

What matters here:

- `Env` stores a dictionary and a parent; `lookup` finds the environment where the name is declared, so `assign` changes exactly the nearest definition.
- `execute` and `evaluate` choose a handler through `getattr(self, "exec_" + class_name)`. Adding a node means adding a method.
- `block` creates `Env(env)` — a new scope for the body of `if` and `while`.
- Runtime errors are `RuntimeErr` with a clear message, not host-language exceptions (`KeyError`, `ZeroDivisionError`).
- In `eval_Binary` operands are evaluated left to right; `apply` checks types and divides with a zero check.
- Integer division returns an integer when it divides evenly (`6 / 2` is `3`, not `3.0`): this is a decision of the language, not of Python.

## Running a program

```python
program = """
let total = 0;
let i = 1;
while i <= 4 {
    total = total + i * 2;
    i = i + 1;
}
print total;
print 6 / 2;
print 7 / 2;
print "total: " + "ok";
if total > 10 { print "big"; } else { print "small"; }
print abs(0 - 5) + max(2, 7);
print 3 < 4;
"""
print(run(program))
```

```text
['20', '3', '3.5', 'total: ok', 'big', '12', 'true']
```

The loop accumulated a sum, `if` picked a branch, the built-ins `abs` and `max` returned values, and the comparison printed as `true`. `run` returns a list of printed lines, so the interpreter is easy to test: output does not go to the console.

## Scopes in action

```python
program = """
let x = 1;
if 1 {
    let x = 2;          # a new variable in the inner scope
    print x;
    x = 3;              # assigns the inner one
    print x;
}
print x;
let n = 0;
while n < 2 {
    n = n + 1;          # assigns the outer variable
    let doubled = n * 2;
    print doubled;
}
"""
print(run(program))
```

```text
['2', '3', '1', '2', '4']
```

The `if` block declares a new `x`, and the assignment changed it, while the outer `x` stayed 1. In the loop `n = n + 1` changes the outer variable because there is no inner `n`; `doubled` is created anew on every iteration because the loop body is a new scope on each pass.

## Runtime errors

```python
programs = [
    "print y;",
    "let a = 1; let a = 2;",
    "z = 1;",
    "print 1 / 0;",
    'print "a" - 1;',
    "print foo(1);",
    "print abs(1, 2);",
    "print -\"x\";",
]
for source in programs:
    try:
        run(source)
    except RuntimeErr as error:
        print(f"{source:26} -> {error}")
```

```text
print y;                   -> undefined variable 'y'
let a = 1; let a = 2;      -> 'a' is already declared in this scope
z = 1;                     -> undefined variable 'z'
print 1 / 0;               -> division by zero
print "a" - 1;             -> operator '-' needs two numbers (or two strings for '+')
print foo(1);              -> unknown function 'foo'
print abs(1, 2);           -> abs() takes 1 argument(s), got 2
print -"x";                -> unary '-' needs a number
```

The interpreter distinguishes errors of the user's program from its own: the former are `RuntimeErr` with a message, the latter are real bugs. The messages have no positions yet because the tree nodes do not store them (how to fix this is in the [expert theory](expert.en.md)).

## Protection against an infinite loop

The program `while 1 { }` never terminates. A step counter turns a hang into an error:

```python
try:
    run("while 1 { }", max_steps=1000)
except RuntimeErr as error:
    print(error)
print(run("let i = 0; while i < 1000 { i = i + 1; } print i;", max_steps=1000))
```

```text
step limit exceeded (infinite loop?)
['1000']
```

The limit counts loop iterations; a program with 1000 iterations fits the limit of 1000, while the infinite loop is interrupted.

## Common beginner mistakes

- ❌ One shared environment for the whole program → ✅ a new environment for every block.
- ❌ `assign` creates a variable if it does not exist → ✅ an "undefined variable" error.
- ❌ Host-language exceptions visible to the user → ✅ catch them and turn them into language errors.
- ❌ Executing without checking operand types → ✅ check in `apply`.
- ❌ Printing directly inside `print` → ✅ accumulate the output so it can be tested.

## A scenario: tree walking and closure compilation

The same expression interpreter in two variants. Tree walking (`evaluate`) looks at the node kind again at every evaluation. Closure compilation (`compile_tree`) turns the tree into nested functions once, and evaluation comes down to calling them. The results are compared, the gain is measured, an undefined variable error and the recursion limit for a very deep tree are shown. The script is self-contained and does not use the mini-language interpreter of this module.

`app.py`:

```python
import time

# An expression tree as nested tuples: ("num", 3), ("var", "x"), ("+", left, right), ("*", left, right)
tree = ("+", ("*", ("var", "x"), ("num", 3)), ("+", ("var", "y"), ("num", 1)))

# 1. Tree walking: every evaluation re-reads the tree and dispatches on the node kind
def evaluate(node, env):
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    left, right = evaluate(node[1], env), evaluate(node[2], env)
    return left + right if kind == "+" else left * right

# 2. Closure compilation: dispatch happens once, evaluation only calls prepared functions
def compile_tree(node):
    kind = node[0]
    if kind == "num":
        value = node[1]
        return lambda env: value
    if kind == "var":
        name = node[1]
        return lambda env: env[name]
    left, right = compile_tree(node[1]), compile_tree(node[2])
    if kind == "+":
        return lambda env: left(env) + right(env)
    return lambda env: left(env) * right(env)

run = compile_tree(tree)
env = {"x": 4, "y": 10}
print("tree walk:", evaluate(tree, env), "| closures:", run(env))

# 3. A runtime error carries the failing node, not a Python traceback of the host
def safe_evaluate(node, env):
    try:
        return evaluate(node, env)
    except KeyError as error:
        return f"undefined variable {error.args[0]!r}"

print(safe_evaluate(tree, {"x": 1}))

# 4. The same program run many times: compare the two strategies
def best_time(fn, repeats=5, loops=20000):
    times = []
    for _ in range(repeats):
        start = time.perf_counter()
        for i in range(loops):
            fn(i)
        times.append(time.perf_counter() - start)
    return min(times)

walk = best_time(lambda i: evaluate(tree, {"x": i, "y": 2}))
closure = best_time(lambda i: run({"x": i, "y": 2}))
print("results agree for 1000 inputs:", all(evaluate(tree, {"x": i, "y": 2}) == run({"x": i, "y": 2}) for i in range(1000)))
print("closures at least 1.2x faster than tree walking:", walk > 1.2 * closure)

# 5. Recursion depth is the limit of a tree walker: a very deep tree fails in the host
deep = ("num", 1)
for _ in range(5000):
    deep = ("+", deep, ("num", 1))
try:
    evaluate(deep, {})
except RecursionError:
    print("depth 5000: RecursionError in the host interpreter")
```

```text
tree walk: 23 | closures: 23
undefined variable 'y'
results agree for 1000 inputs: True
closures at least 1.2x faster than tree walking: True
depth 5000: RecursionError in the host interpreter
```

### Walkthrough

- Both ways evaluate `x * 3 + (y + 1)` at `x = 4`, `y = 10` identically: 23. The whole difference is when the “node kind dispatch” happens: at every evaluation (tree walking) or once during preparation (closures).
- The results matched on 1000 inputs, and the closures were at least 1.2 times faster: the chain `if kind == ...` is executed once, at build time, and evaluation leaves only calls of prepared functions. In practice the gain can be bigger, and expression compilers to bytecode and JITs are built on this idea: work that depends only on the program is done in advance.
- An undefined variable turns into a clear message `undefined variable 'y'`: the interpreter intercepts a host error and reports it in terms of the language. Otherwise the user would see a `KeyError` and the call stack of the interpreter itself.
- For a tree of depth 5000 `evaluate` fails with `RecursionError`: the walk uses the host call stack and the depth of a program is limited by the depth of the host stack. This is the basic limitation of a recursive interpreter; a walk with an explicit stack or bytecode ([module 06](../06-bytecode-and-vm/basics.en.md)) removes it.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a rule language, configuration with expressions | a tree-walking interpreter | a compiler to machine code |
| a prototype of a new language | tree walking: the shortest solution | a virtual machine right away |
| execution speed matters | bytecode ([module 06](../06-bytecode-and-vm/overview.en.md)), JIT | tree walking |
| very deep recursion in the program | an explicit call stack | host recursion: hits the limit |
| expressions executed many times | compilation to closures | re-walking the tree |
| distrusted user code | an interpreter with a step limit | the host's `eval` |

Comparison with analogues: Tree walking is the basis of the first versions of many languages (Ruby before 1.9, early JavaScript); later they were replaced by [bytecode virtual machines](../06-bytecode-and-vm/overview.en.md) and JITs for speed. Closure compilation is an intermediate option: it keeps simplicity but removes the repeated parsing of nodes. In [Python](../../../python/overview.en.md) the built-in `eval` and `exec` compile to bytecode instead of walking a tree. Environments and closures are familiar from [JavaScript](../../../javascript/overview.en.md), where a scope is a chain of environments. The safety of an interpreter for user code (limits on steps and memory) is covered in [application security](../../../application-security/overview.en.md).

## Try it yourself

1. Replace the tree with `("+", ("num", 2), ("num", 3))`. What values do both ways return?
2. Change `loops` in `best_time` from 20000 to 200000. Does the ratio of times change?
3. Reduce the depth of `deep` to 500. What happens?

<details>
<summary>Answers</summary>

1. Both return 5: a constant expression is evaluated identically. The difference between the ways shows only on repeated evaluations and depends on the tree size.
2. The absolute time grows about 10 times and the ratio stays practically the same: both strategies scale linearly with the number of runs. A measurement should be repeated and the minimum taken so that noise does not distort the comparison.
3. No `RecursionError` occurs: depth 500 fits the Python stack limit (1000 frames by default) and `evaluate` returns 501. The limit depends on the host and its settings, so industrial interpreters keep the program's call stack separate from the host stack.

</details>

## Summary

- A tree-walking interpreter evaluates AST nodes recursively: a number gives a value, an operation evaluates operands and applies itself.
- Variables live in environments; nested scopes form a chain, a closure stores the environment where the function was created.
- Runtime errors must be intercepted and reported in terms of the language, not of the host stack.
- A loop in a program needs a step limit, otherwise the interpreter can be made to hang.
- Tree walking is simple but re-parses nodes and is bounded by the host stack; closures and bytecode remove these costs.

**Next:** how to catch errors before execution by checking names and types is in [module 05](../05-semantic-analysis-and-types/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Parsing](../03-parsing/basics.en.md), [compiler pipeline](../01-pipeline-and-interpreters/basics.en.md)

## Sources

- [Crafting Interpreters: Evaluating Expressions](https://craftinginterpreters.com/evaluating-expressions.html)
- [Crafting Interpreters: Statements and State](https://craftinginterpreters.com/statements-and-state.html)
- [Python: functools.singledispatch](https://docs.python.org/3/library/functools.html#functools.singledispatch)
